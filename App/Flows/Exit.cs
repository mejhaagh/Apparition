using Apparition.Routing;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Flows;

public sealed class Exit : IFlow<Unit>
{
	ISceneInput<Unit> IFlow<Unit>.PlugInto(ISceneGraph graph, ISceneInput<Unit> parent) => RoutingGraph.ExitNode;
}
