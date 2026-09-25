using Apparition.Presentation.LayoutElements;
using Apparition.Sample.Components;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Sample.Demos.Menu;

internal sealed class MenuStyleDemo : IFlow<Unit>
{
	private readonly Picker _picker = new(["Vanilla", "Chocolate", "Strawberry"]);

	public FlowWiring<Unit> Create(Application app)
		=> _picker.Build(app, widget => widget
			.ToCenteredLayout()
			.WithHeader("Menu style — pick a flavor"));
}
