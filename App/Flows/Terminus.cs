using Apparition.Routing;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Flows;

/// <summary>
/// A terminus of a branch of flows. At the end if it, it will return to whatever it was branched from.
/// </summary>
public class Terminus<TIn>(CreateScene<TIn, Unit> createScene) : IFlow<TIn>
	where TIn : notnull
{
	ISceneInput<TIn> IFlow<TIn>.PlugInto(RoutingGraph graph, ISceneInput<Unit> parent)
	{
		var scene = graph.AddScene(createScene);
		graph.Connect(scene, parent);
		return scene;
	}
}
