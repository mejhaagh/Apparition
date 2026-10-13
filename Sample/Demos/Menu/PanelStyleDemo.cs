using Apparition.Flows;
using Apparition.Mediation.Projection.Projectors;
using Apparition.Presentation.LayoutElements;
using Apparition.Sample.Components;
using System.Reactive;

namespace Apparition.Sample.Demos.Menu;

internal static class PanelStyleDemo
{
	public static IFlow<Unit> Create() => new Terminus<Unit>(_ => Picker.Create(
		["Red", "Green", "Blue"],
		colors => new LabelledSelectionProjector<string>("Panel style — pick a color", colors, color => color),
		widget => widget.ToCenteredLayout()));

	private sealed class LabelledSelectionProjector<T>(string selectionTitle, IReadOnlyList<T> items, Func<T, string> labelOf)
		: SelectionProjector<T>(selectionTitle, items)
		where T : notnull
	{
		public override string LabelFor(T item) => labelOf(item);
	}
}
