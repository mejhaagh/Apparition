using Apparition.Presentation.LayoutElements;
using Apparition.Presentation.Types;
using Spectre.Console;
using System.Reactive.Concurrency;

namespace Apparition.Presentation.Plans;

/// <summary>
/// Runs <paramref name="inner"/> and passes on its outcome. When it fails, presents the message of the failure instead,
/// and aborts once the user presses Enter.
/// </summary>
public sealed class FailureAcknowledgement<T>(IPlan<Outcome<T>> inner) : IPlan<Outcome<T>>
    where T : notnull
{
    public async Task<Outcome<T>> Run(LiveDisplayContext display, IObservable<ConsoleKeyInfo> userInput, IScheduler scheduler)
    {
        try
        {
            return await inner.Run(display, userInput, scheduler);
        }
        catch (Exception failure)
        {
            await new Acknowledgement(FailureLayout(failure)).Run(display, userInput, scheduler);
            return Outcome<T>.Abort;
        }
    }

    private static ILayoutElement FailureLayout(Exception failure)
        => new Text(failure.Message, new Style(Color.Red))
            .ToCenteredLayout()
            .WithPressEnterToContinue();
}
