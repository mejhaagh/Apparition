using Spectre.Console;
using System.Reactive;
using System.Reactive.Concurrency;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using Apparition.Presentation.Rendering;
using Apparition.Presentation.Widgets;

namespace Apparition.Presentation.Plans;

public sealed class UnitStep<T>(ILayoutElement layout, Input<T> input, IReadOnlyList<Widget<T>> widgets)
	: IPlan<Unit>
	where T : notnull
{
	public async Task<Unit> Run(LiveDisplayContext display, IObservable<ConsoleKeyInfo> userInput, IScheduler scheduler)
	{
		using var _ = new CompositeDisposable(
			input.Activate(userInput, scheduler),
			widgets.ActivateAll(input));
		display.UpdateTarget(layout.Present());
		return await input
			.Select(_ => Unit.Default)
			.RunToCompletion(display);
	}
}
