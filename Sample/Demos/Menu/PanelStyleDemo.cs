using Apparition.Mediation.Projection.Projectors;
using Apparition.Presentation.LayoutElements;
using Apparition.Sample.Components;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Sample.Demos.Menu;

internal sealed class PanelStyleDemo : IFlow<Unit>
{
	private readonly Picker _picker = new(
		["Red", "Green", "Blue"],
		colors => new LabelledSelectionProjector<string>("Panel style — pick a color", colors, color => color),
		widget => widget.ToCenteredLayout());

	public FlowWiring<Unit> Create(Application app) => _picker.Create(app);

	private sealed class LabelledSelectionProjector<T>(string selectionTitle, IReadOnlyList<T> items, Func<T, string> labelOf)
		: SelectionProjector<T>(selectionTitle, items)
		where T : notnull
	{
		public override string LabelFor(T item) => labelOf(item);
	}
}
