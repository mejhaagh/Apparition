using Apparition.Routing;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Flows;

/// <summary>
/// A flow that enters <paramref name="scene"/> and continues into <paramref name="next"/> with its output.
/// Returning from <paramref name="next"/> returns from this flow.
/// </summary>
public sealed class Continuation<TIn, TOut>(CreateScene<TIn, TOut> scene, IFlow<TOut> next) : IFlow<TIn>
	where TIn : notnull
	where TOut : notnull
{
	ISceneInput<TIn> IFlow<TIn>.PlugInto(RoutingGraph graph, ISceneInput<Unit> parent)
	{
		var first = graph.AddScene(scene);
		graph.Connect(first, next.PlugInto(graph, parent));
		return first;
	}
}
