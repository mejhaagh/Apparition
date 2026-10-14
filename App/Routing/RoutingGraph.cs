using Apparition.Routing.Nodes;
using Apparition.Routing.Traversals;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Routing;

/// <summary>
/// The scenes of an application and the routes between them, as registered by its flows.
/// </summary>
internal sealed class RoutingGraph
{
	private readonly Dictionary<NodeKey, ISceneNode> _nodes = new();
	private readonly Dictionary<TraversalKey, ITraversal> _traversals = new();
	private readonly Dictionary<NodeKey, TraversalKey> _outgoing = new();

	public static ISceneInput<Unit> ExitNode { get; } = SceneHandle.CreateNew<Unit, Unit>();

	/// <summary>
	/// Registers a scene.
	/// A new scene instance is created with a given input every time it is entered.
	/// </summary>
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

	/// <summary>
	/// Branches from <paramref name="parent"/> into <paramref name="flow"/> when it outputs <paramref name="key"/>.
	/// The flow's return is forwarded back into <paramref name="parent"/>.
	/// </summary>
	public void AddBranch<TKey>(TKey key, SceneHandle<Unit, TKey> parent, IFlow<Unit> flow)
		where TKey : struct
		=> ConnectKeyed(key, parent, flow.PlugInto(this, parent));

	public void Connect<T>(ISceneOutput<T> from, ISceneInput<T> to)
		where T : notnull
	{
		if (_traversals[from.ToNext] is not DeadEnd)
			throw new InvalidOperationException("Scene output is already connected; connecting it again would silently replace its route.");

		_traversals[from.ToNext] = Route.To(to);
	}

	public void ConnectKeyed<TKey>(TKey key, ISceneOutput<TKey> from, ISceneInput<Unit> to)
		where TKey : struct
		=> _traversals[from.ToNext] = KeyedRoute.To(key, to, _traversals[from.ToNext]);

	/// <summary>
	/// Runs the scene of <paramref name="state"/> and follows its route to the next scene.
	/// </summary>
	public RoutingState Traverse(RoutingState state)
		=> _traversals[_outgoing[state.Node]]
			.ToNext(_nodes[state.Node]
				.Run(state.Result));
}
