using Apparition.Mediation.Projection.Projectors;
using Apparition.Presentation;
using Apparition.Presentation.LayoutElements;
using Apparition.Sample.Components;
using Apparition.Types;
using Spectre.Console;
using System.Reactive;

namespace Apparition.Sample.Demos;

internal sealed class LayoutsDemo : IFlow<Unit>
{
	private readonly Picker _picker = new(
		["Cheese", "Pepperoni", "Veggie"],
		toppings => new MenuProjector<string>(toppings, topping => topping),
		Arrange);

	public FlowWiring<Unit> Create(Application app) => _picker.Create(app);

	private static ILayoutElement Arrange(Widget<string> widget)
	{
		var help = new Panel(new Markup("Use the arrow keys to move, Enter to select"))
			.Header("Help")
			.ToCenteredLayout();
		return new HorizontalStack(widget.ToCenteredLayout(), help)
			.WithHeader("Layout composition — pick a topping");
	}
}
