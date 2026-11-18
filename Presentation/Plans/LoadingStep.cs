using Apparition.Mediation.Loading;
using Apparition.Presentation.LayoutElements;
using Apparition.Presentation.Types;
using Spectre.Console;
using System.Reactive.Concurrency;
using System.Reactive.Linq;

namespace Apparition.Presentation.Plans;

/// <summary>
/// Presents <paramref name="layout"/> while <paramref name="work"/> runs, with <paramref name="widget"/> showing its
/// progress from <paramref name="start"/> through its <paramref name="updates"/>, and continues with its result.
/// When the work fails, presents the message of the failure instead, and aborts once the user presses Enter.
/// </summary>
public sealed class LoadingStep<TOut>(
    ILayoutElement layout, Widget<LoadingProgress> widget,
    Task<TOut> work, IObservable<PhaseProgress> updates, 
    LoadingProgress start)
    : IPlan<Outcome<TOut>>
    where TOut : notnull
{
    private const int RefreshMilliseconds = 50;

    public async Task<Outcome<TOut>> Run(LiveDisplayContext display, IObservable<ConsoleKeyInfo> userInput, IScheduler scheduler)
    {
        try
        {
            TOut result = await Load(display, scheduler);
            return Outcome<TOut>.Continue(result);
        }
        catch (Exception failure)
        {
            await new Acknowledgement(FailureLayout(failure)).Run(display, userInput, scheduler);
            return Outcome<TOut>.Abort;
        }
    }

    private static ILayoutElement FailureLayout(Exception failure)
        => new Rows(
                new Text(failure.Message, new Style(Color.Red)),
                new Text(string.Empty),
                new Markup("[dim]Press Enter to continue[/]"))
            .ToCenteredLayout();

    private async Task<TOut> Load(LiveDisplayContext display, IScheduler scheduler)
    {
        var progress = ReportedProgress(scheduler).Publish();
        using var widgetSubscription = widget.Activate(progress);
        using var refreshSubscription = progress.Subscribe(_ => display.Refresh());
        using var connection = progress.Connect();
        display.UpdateTarget(layout.Present());
        return await work;
    }

    /// <summary>
    /// The progress of the work, sampled so that parallel work reporting every unit does not flood the display.
    /// A failure to report is ignored: a failure of the work itself surfaces when awaiting it.
    /// </summary>
    private IObservable<LoadingProgress> ReportedProgress(IScheduler scheduler)
        => updates
            .Synchronize()
            .Scan(start, (current, update) => current.Update(update))
            .StartWith(start)
            .Sample(TimeSpan.FromMilliseconds(RefreshMilliseconds), scheduler)
            .Catch((Exception _) => Observable.Empty<LoadingProgress>());
}
