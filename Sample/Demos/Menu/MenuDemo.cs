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

		app.AddBranch(Key.MenuStyle, result, new MenuStyleDemo());
		app.AddBranch(Key.PanelStyle, result, new PanelStyleDemo());

		return new FlowWiring<Unit>(result, [ReturnRule.On(Key.Back, result)]);
	}

	private enum Key
	{
		MenuStyle,
		PanelStyle,
		Back
	}
}
