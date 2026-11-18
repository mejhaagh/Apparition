using Apparition.Presentation.Types;
using Apparition.Routing;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Flows;

/// <summary>
/// A flow that enters <paramref name="scene"/> and continues into <paramref name="next"/> with its output,
/// unless the scene aborts, which returns from this flow like a <see cref="Terminus{TIn}"/>.
/// Returning from <paramref name="next"/> returns from this flow.
/// </summary>
public sealed class AbortableContinuation<TIn, TOut>(CreateScene<TIn, Outcome<TOut>> scene, IFlow<TOut> next) : IFlow<TIn>
	where TIn : notnull
	where TOut : notnull
{
	ISceneInput<TIn> IFlow<TIn>.PlugInto(ISceneGraph graph, ISceneInput<Unit> parent)
	{
		var first = graph.AddScene(scene);
		graph.ConnectAbortable(first, next.PlugInto(graph, parent), parent);
		return first;
	}
}
