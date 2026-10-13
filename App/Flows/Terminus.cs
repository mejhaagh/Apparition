using Apparition.Types;
using System.Reactive;

namespace Apparition.Flows;

/// <summary>
/// A terminus of a branch of flows. At the end if it, it will return to whatever it was branched from.
/// </summary>
public class Terminus<TIn>(CreateScene<TIn, Unit> createScene) : IFlow<TIn>
	where TIn : notnull
{
	public ISceneInput<TIn> PlugInto(Application app, ISceneInput<Unit> parent)
	{
		var scene = app.AddScene(createScene);
		app.Connect(scene, parent);
		return scene;
	}
}
