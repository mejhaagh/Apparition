using Apparition.Mediation.Projection.Projectors;
using Apparition.Presentation.LayoutElements;
using Apparition.Sample.Components;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Sample.Demos.Menu;

internal sealed class MenuStyleDemo : IFlow<Unit>
{
	private readonly Picker _picker = new(
		["Vanilla", "Chocolate", "Strawberry"],
		flavors => new MenuProjector<string>(flavors, flavor => flavor),
		widget => widget
			.ToCenteredLayout()
			.WithHeader("Menu style — pick a flavor"));

	public FlowWiring<Unit> Create(Application app) => _picker.Create(app);
}
