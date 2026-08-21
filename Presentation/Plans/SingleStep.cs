using Apparition.Presentation.Rendering;
using Apparition.Presentation.Widgets;
using Spectre.Console;
using System.Reactive.Concurrency;
using System.Reactive.Disposables;

namespace Apparition.Presentation.Plans;

public sealed class SingleStep<T>(ILayoutElement layout, Input<T> input, IReadOnlyList<Widget<T>> widgets)
	: IPlan<T>
	where T : notnull
{
	public async Task<T> Run(LiveDisplayContext display, IObservable<ConsoleKeyInfo> userInput, IScheduler scheduler)
	{
		using var _ = new CompositeDisposable(
			input.Activate(userInput, scheduler),
			widgets.ActivateAll(input));
		display.UpdateTarget(layout.Present());
		return await input.Run(display);
	}
}