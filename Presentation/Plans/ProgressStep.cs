using Apparition.Mediation.Loading;
using Spectre.Console;
using System.Reactive.Concurrency;
using System.Reactive.Linq;

namespace Apparition.Presentation.Plans;

/// <summary>
/// Presents <paramref name="layout"/> until <paramref name="work"/> completes, with <paramref name="widget"/> showing
/// its progress from <paramref name="initialProgress"/> through its <paramref name="liveProgress"/>, and completes with
/// its result. A failure of the work propagates.
/// </summary>
public sealed class ProgressStep<T>(
    ILayoutElement layout, Widget<LoadingProgress> widget,
    Task<T> work, IObservable<PhaseProgress> liveProgress, LoadingProgress initialProgress)
    : IPlan<T>
    where T : notnull
{
    private const int RefreshMilliseconds = 50;

    public async Task<T> Run(LiveDisplayContext display, IObservable<ConsoleKeyInfo> userInput, IScheduler scheduler)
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
        => liveProgress
            .Synchronize()
            .Scan(initialProgress, (current, update) => current.Update(update))
            .StartWith(initialProgress)
            .Sample(TimeSpan.FromMilliseconds(RefreshMilliseconds), scheduler)
            .Catch((Exception _) => Observable.Empty<LoadingProgress>());
}
