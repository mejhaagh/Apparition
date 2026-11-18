using Apparition.Presentation.Rendering;
using Apparition.Presentation.Widgets;
using Spectre.Console;
using System.Reactive;
using System.Reactive.Concurrency;
using System.Reactive.Linq;

namespace Apparition.Presentation.Plans;

public sealed class UnitStep<T>(ILayoutElement layout, Input<T> input, IReadOnlyList<Widget<T>> widgets)
	: IPlan<Unit>
	where T : notnull
{
	public async Task<Unit> Run(LiveDisplayContext display, IObservable<ConsoleKeyInfo> userInput, IScheduler scheduler)
	{
		using var inputActivation = input.Activate(userInput, scheduler);
		using var widgetsActivation = widgets.ActivateAll(input);
		display.UpdateTarget(layout.Present());
		return await input
			.Select(_ => Unit.Default)
			.RunToCompletion(display);
	}
}
