using Apparition.Mediation.Loading;
using Spectre.Console;
using System.Reactive.Concurrency;
using System.Reactive.Linq;

namespace Apparition.Presentation.Plans;

/// <summary>
/// Presents <paramref name="layout"/> with <paramref name="widget"/> showing progress from
/// <paramref name="initialProgress"/> through <paramref name="liveProgress"/>, then starts the work of
/// <paramref name="startWork"/>, so no progress it reports is missed, and completes with its result.
/// A failure of the work or of reporting its progress propagates.
/// </summary>
public sealed class ProgressStep<T>(
    ILayoutElement layout, Widget<LoadingProgress> widget,
    Func<Task<T>> startWork, IObservable<PhaseProgress> liveProgress, LoadingProgress initialProgress)
    : IPlan<T>
    where T : notnull
{
    private const int RefreshMilliseconds = 50;

    public async Task<T> Run(LiveDisplayContext display, IObservable<ConsoleKeyInfo> userInput, IScheduler scheduler)
    {
        var reportingFailure = new TaskCompletionSource<T>();
        var progress = ReportedProgress(scheduler, reportingFailure).Publish();
        using var widgetSubscription = widget.Activate(progress);
        using var refreshSubscription = progress.Subscribe(_ => display.Refresh());
        using var connection = progress.Connect();
        display.UpdateTarget(layout.Present());
        return await await Task.WhenAny(startWork(), reportingFailure.Task);
    }

    /// <summary>
    /// The progress of the work, sampled so that parallel work reporting every unit does not flood the display.
    /// A failure to report ends the progress and is passed to <paramref name="reportingFailure"/> instead of to the
    /// widget, which cannot show it.
    /// </summary>
    private IObservable<LoadingProgress> ReportedProgress(IScheduler scheduler, TaskCompletionSource<T> reportingFailure)
        => liveProgress
            .Synchronize()
            .Scan(initialProgress, (current, update) => current.Update(update))
            .StartWith(initialProgress)
            .Sample(TimeSpan.FromMilliseconds(RefreshMilliseconds), scheduler)
            .Catch((Exception error) =>
            {
                reportingFailure.TrySetException(error);
                return Observable.Empty<LoadingProgress>();
            });
}
