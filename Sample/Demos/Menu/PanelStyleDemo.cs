using Apparition.Mediation.Actuation.Actuators;
using Apparition.Mediation.Projection.Projectors;
using Apparition.Presentation;
using Apparition.Presentation.LayoutElements;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Sample.Demos.Menu;

internal static class PanelStyleDemo
{
	private static readonly IReadOnlyList<string> Colors = ["Red", "Green", "Blue"];

	extension(Application app)
	{
		public ISceneInput<Unit> CreatePanelStyleDemo(ISceneInput<Unit> parent)
		{
			var result = app.AddScene(_ => Create());
			app.AddRoute(result, parent);
			return result;
		}
	}

	private static IScene<Unit> Create()
	{
		var input = new Input<string>(new UpDownKeysSelector<string>(Colors));
		var widget = new Widget<string>(new LabelledSelectionProjector<string>("Panel style — pick a color", Colors, color => color));
		var layout = widget.ToCenteredLayout();
		return Scene.SingleStep(layout, input, [widget]);
	}

	private sealed class LabelledSelectionProjector<T>(string selectionTitle, IReadOnlyList<T> items, Func<T, string> labelOf)
		: SelectionProjector<T>(selectionTitle, items)
		where T : notnull
	{
		public override string LabelFor(T item) => labelOf(item);
	}
}
