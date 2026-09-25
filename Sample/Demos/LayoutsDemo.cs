using System.Reactive;
using Apparition.Mediation.Actuation.Actuators;
using Apparition.Mediation.Projection.Projectors;
using Apparition.Presentation;
using Apparition.Presentation.LayoutElements;
using Apparition.Types;
using Spectre.Console;

namespace Apparition.Sample.Demos;

internal static class LayoutsDemo
{
	private static readonly IReadOnlyList<string> Toppings = ["Cheese", "Pepperoni", "Veggie"];

	extension(Application app)
	{
		public ISceneInput<Unit> CreateLayoutsDemo(ISceneInput<Unit> parent)
		{
			var result = app.AddScene(_ => Create());
			app.AddRoute(result, parent);
			return result;
		}
	}

	private static IScene<Unit> Create()
	{
		var input = new Input<string>(new UpDownKeysSelector<string>(Toppings));
		var widget = new Widget<string>(new MenuProjector<string>(Toppings, topping => topping));
		var help = new Panel(new Markup("Use the arrow keys to move, Enter to select")).Header("Help").ToCenteredLayout();
		var layout = new HorizontalStack(widget.ToCenteredLayout(), help).WithHeader("Layout composition — pick a topping");
		return Scene.SingleStep(layout, input, [widget]);
	}
}
