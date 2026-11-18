using Apparition.Presentation.Types;
using Spectre.Console;
using System.Reactive.Concurrency;
using System.Reactive.Linq;

namespace Apparition.Presentation.Plans;

/// <summary>
/// Runs the plan that <paramref name="createPlan"/> creates for a cancellation token, and continues with its result.
/// Pressing Escape while it runs cancels the token and presents that it is cancelling; once the plan stops, this aborts.
/// Only suits plans that stop when their token is cancelled, such as plans awaiting work that honours it.
/// </summary>
public sealed class Cancellable<T>(Func<CancellationToken, IPlan<T>> createPlan) : IPlan<Outcome<T>>
    where T : notnull
{
    public async Task<Outcome<T>> Run(LiveDisplayContext display, IObservable<ConsoleKeyInfo> userInput, IScheduler scheduler)
    {
        using var cancelling = new CancellationTokenSource();
        try
        {
            T result = await RunCancellable(cancelling, display, userInput, scheduler);
            return cancelling.IsCancellationRequested
                ? Outcome<T>.Abort
                : Outcome<T>.Continue(result);
        }
        catch (Exception) when (cancelling.IsCancellationRequested)
        {
            return Outcome<T>.Abort;
        }
    }

    private async Task<T> RunCancellable(
        CancellationTokenSource cancelling, LiveDisplayContext display,
        IObservable<ConsoleKeyInfo> userInput, IScheduler scheduler)
    {
        using var escapeSubscription = userInput
            .Where(keyPress => keyPress.Key == ConsoleKey.Escape)
            .Take(1)
            .ObserveOn(scheduler)
            .Subscribe(_ => Cancel(cancelling, display));
        return await createPlan(cancelling.Token).Run(display, userInput, scheduler);
    }

    private static void Cancel(CancellationTokenSource cancelling, LiveDisplayContext display)
    {
        cancelling.Cancel();
        display.UpdateTarget(new Layout(Align.Center(new Text("Cancelling…"), VerticalAlignment.Middle)));
        display.Refresh();
    }
}
