using Apparition.Routing;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Flows;

/// <summary>
/// A flow that enters <paramref name="scene"/> and branches into the flow of <paramref name="branches"/> matching its output.
/// Returning from a branch leads back into <paramref name="scene"/>; outputting <paramref name="back"/> returns from this flow.
/// </summary>
public sealed class Hub<TKey>(CreateScene<Unit, TKey> scene, IReadOnlyDictionary<TKey, IFlow<Unit>> branches, TKey back)
	: IFlow<Unit>
	where TKey : struct
{
	ISceneInput<Unit> IFlow<Unit>.PlugInto(ISceneGraph graph, ISceneInput<Unit> parent)
	{
		var hub = graph.AddScene(scene);
		foreach ((TKey key, var branch) in branches)
			graph.ConnectKeyed(key, hub, branch.PlugInto(graph, hub));
		graph.ConnectKeyed(back, hub, parent);
		return hub;
	}
}
