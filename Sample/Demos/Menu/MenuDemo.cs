using Apparition.Flows;
using System.Reactive;

namespace Apparition.Sample.Demos.Menu;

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
			[Key.MenuStyle] = MenuStyleDemo.Create(),
			[Key.PanelStyle] = PanelStyleDemo.Create(),
		},
		Key.Back);

	private enum Key
	{
		MenuStyle,
		PanelStyle,
		Back
	}
}
