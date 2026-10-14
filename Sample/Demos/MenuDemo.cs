using Apparition.Flows;
using Apparition.Mediation.Projection.Projectors;
using Apparition.Presentation.LayoutElements;
using Apparition.Sample.Components;
using System.Reactive;

namespace Apparition.Sample.Demos;

internal static class MenuDemo
{
	public static IFlow<Unit> Create() => new Hub<Key>(
		_ => Scene.MenuSelection(
			"Selection menus — pick a style",
			new Dictionary<Key, string>
			{
				[Key.MenuStyle] = "Menu style projector",
				[Key.PanelStyle] = "Panel style projector",
				[Key.Back] = "Back",
			}),
		new Dictionary<Key, IFlow<Unit>>
		{
			[Key.MenuStyle] = MenuStyle(),
			[Key.PanelStyle] = PanelStyle(),
		},
		Key.Back);

	private static Terminus<Unit> MenuStyle() => new(_ => Picker.Create(
		["Vanilla", "Chocolate", "Strawberry"],
		flavors => new MenuProjector<string>(flavors, flavor => flavor),
		widget => widget
			.ToCenteredLayout()
			.WithHeader("Menu style — pick a flavor")));

	private static Terminus<Unit> PanelStyle() => new(_ => Picker.Create(
		["Red", "Green", "Blue"],
		colors => new LabelledSelectionProjector<string>("Panel style — pick a color", colors, color => color),
		widget => widget.ToCenteredLayout()));

	private enum Key
	{
		MenuStyle,
		PanelStyle,
		Back
	}

	private sealed class LabelledSelectionProjector<T>(string selectionTitle, IReadOnlyList<T> items, Func<T, string> labelOf)
		: SelectionProjector<T>(selectionTitle, items)
		where T : notnull
	{
		public override string LabelFor(T item) => labelOf(item);
	}
}
