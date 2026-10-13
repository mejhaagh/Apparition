using Apparition.Types;
using System.Reactive;

namespace Apparition.Sample.Demos.Menu;

internal sealed class MenuDemo : IFlow<Unit>
{
	public FlowWiring<Unit> Create(Application app)
	{
		var result = app.AddScene(_ => Scene.MenuSelection(
			"Selection menus — pick a style",
			new Dictionary<Key, string>
			{
				[Key.MenuStyle] = "Menu style projector",
				[Key.PanelStyle] = "Panel style projector",
				[Key.Back] = "Back",
			}));

		app.AddBranch(Key.MenuStyle, result, MenuStyleDemo.Create());
		app.AddBranch(Key.PanelStyle, result, PanelStyleDemo.Create());

		return FlowWiring.ReturnOn(Key.Back, result);
	}

	private enum Key
	{
		MenuStyle,
		PanelStyle,
		Back
	}
}
