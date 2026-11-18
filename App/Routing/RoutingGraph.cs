using Apparition.Presentation.Types;
using Apparition.Routing.Nodes;
using Apparition.Routing.Traversals;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Routing;

/// <summary>
/// The scenes of an application and the routes between them, as registered by its flows.
/// </summary>
internal sealed class RoutingGraph : ISceneGraph
{
	private readonly Dictionary<NodeKey, ISceneNode> _nodes = new();
	private readonly Dictionary<TraversalKey, ITraversal> _traversals = new();
	private readonly Dictionary<NodeKey, TraversalKey> _outgoing = new();

	public SceneHandle<TIn, TOut> AddScene<TIn, TOut>(CreateScene<TIn, TOut> factory)
		where TIn : notnull
		where TOut : notnull
	{
		var handle = SceneHandle.CreateNew<TIn, TOut>();
		_nodes[handle.Node] = new SceneNode<TIn, TOut>(factory);
		_traversals[handle.ToNext] = new DeadEnd();
		_outgoing[handle.Node] = handle.ToNext;
		return handle;
	}

	public void Connect<T>(ISceneOutput<T> from, ISceneInput<T> to)
		where T : notnull
		=> ConnectUnique(from.ToNext, Route.To(to));

	public void ConnectKeyed<TKey>(TKey key, ISceneOutput<TKey> from, ISceneInput<Unit> to)
		where TKey : struct
		=> _traversals[from.ToNext] = KeyedRoute.To(key, to, _traversals[from.ToNext]);

	public void ConnectAbortable<T>(ISceneOutput<Outcome<T>> from, ISceneInput<T> to, ISceneInput<Unit> abort)
		where T : notnull
		=> ConnectUnique(from.ToNext, new AbortableRoute<T>(to.Node, abort.Node));

	/// <summary>
	/// Runs the scene of <paramref name="state"/> and follows its route to the next scene.
	/// </summary>
	public RoutingState Traverse(RoutingState state)
		=> _traversals[_outgoing[state.Node]]
			.ToNext(_nodes[state.Node]
				.Run(state.Result));

	private void ConnectUnique(TraversalKey output, ITraversal route)
	{
		if (_traversals[output] is not DeadEnd)
			throw new InvalidOperationException("Scene output is already connected; connecting it again would silently replace its route.");

		_traversals[output] = route;
	}
}
