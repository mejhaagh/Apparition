using Apparition.Types;
using System.Reactive;

namespace Apparition.Sample.Demos.Menu;

internal static class MenuDemo
{
	extension(Application app)
	{
		public ISceneInput<Unit> CreateMenuDemo(ISceneInput<Unit> parent)
		{
			var result = app.AddScene(Scene.MenuSelection(
				"Selection menus — pick a style",
				new Dictionary<Key, string>
				{
					[Key.MenuStyle] = "Menu style projector",
					[Key.PanelStyle] = "Panel style projector",
					[Key.Back] = "Back",
				}));

			app.AddOptionalRoute(Key.MenuStyle, result, app.CreateMenuStyleDemo(result));
			app.AddOptionalRoute(Key.PanelStyle, result, app.CreatePanelStyleDemo(result));
			app.AddOptionalRoute(Key.Back, result, parent);

			return result;
		}
	}

	private enum Key
	{
		MenuStyle,
		PanelStyle,
		Back
	}
}