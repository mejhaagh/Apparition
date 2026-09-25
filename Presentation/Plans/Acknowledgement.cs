using Spectre.Console;
using System.Reactive;
using System.Reactive.Concurrency;
using System.Reactive.Linq;

namespace Apparition.Presentation.Plans;

/// <summary>
/// Presents <paramref name="layout"/> without any selection, and completes once the user presses Enter.
/// </summary>
public sealed class Acknowledgement(ILayoutElement layout) : IPlan<Unit>
{
	public async Task<Unit> Run(LiveDisplayContext display, IObservable<ConsoleKeyInfo> userInput, IScheduler scheduler)
	{
		display.UpdateTarget(layout.Present());
		await userInput.FirstAsync(keyPress => keyPress.Key == ConsoleKey.Enter);
		return Unit.Default;
	}
}
