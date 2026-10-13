using Apparition.Flows;
using Apparition.Mediation.Projection.Projectors;
using Apparition.Presentation;
using Apparition.Presentation.LayoutElements;
using Apparition.Sample.Components;
using Spectre.Console;
using System.Reactive;

namespace Apparition.Sample.Demos;

internal static class LayoutsDemo
{
	public static IFlow<Unit> Create() => new Terminus<Unit>(_ => Picker.Create(
		["Cheese", "Pepperoni", "Veggie"],
		toppings => new MenuProjector<string>(toppings, topping => topping),
		Arrange));

	private static ILayoutElement Arrange(Widget<string> widget)
	{
		var help = new Panel(new Markup("Use the arrow keys to move, Enter to select"))
			.Header("Help")
			.ToCenteredLayout();
		return new HorizontalStack(widget.ToCenteredLayout(), help)
			.WithHeader("Layout composition — pick a topping");
	}
}
