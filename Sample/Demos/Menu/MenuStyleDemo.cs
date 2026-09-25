using Apparition.Mediation.Actuation.Actuators;
using Apparition.Mediation.Projection.Projectors;
using Apparition.Presentation;
using Apparition.Presentation.LayoutElements;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Sample.Demos.Menu;

internal static class MenuStyleDemo
{
	private static readonly IReadOnlyList<string> Flavors = ["Vanilla", "Chocolate", "Strawberry"];

	extension(Application app)
	{
		public ISceneInput<Unit> CreateMenuStyleDemo(ISceneInput<Unit> parent)
		{
			var result = app.AddScene(_ => Create());
			app.AddRoute(result, parent);
			return result;
		}
	}

	private static IScene<Unit> Create()
	{
		var input = new Input<string>(new UpDownKeysSelector<string>(Flavors));
		var widget = new Widget<string>(new MenuProjector<string>(Flavors, flavor => flavor));
		var layout = widget.ToCenteredLayout().WithHeader("Menu style — pick a flavor");
		return Scene.SingleStep(layout, input, [widget]);
	}
}
