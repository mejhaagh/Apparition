using Apparition.Flows;
using Apparition.Mediation.Projection.Projectors;
using Apparition.Presentation.LayoutElements;
using Apparition.Sample.Components;
using System.Reactive;

namespace Apparition.Sample.Demos.Menu;

internal static class MenuStyleDemo
{
	public static IFlow<Unit> Create() => new Terminus<Unit>(_ => Picker.Create(
		["Vanilla", "Chocolate", "Strawberry"],
		flavors => new MenuProjector<string>(flavors, flavor => flavor),
		widget => widget
			.ToCenteredLayout()
			.WithHeader("Menu style — pick a flavor")));
}
