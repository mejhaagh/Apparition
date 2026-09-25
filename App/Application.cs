using Apparition.Configuration;
using Apparition.Configuration.Nodes;
using Apparition.Configuration.Traversals;
using Apparition.Types;
using JetBrains.Annotations;
using Spectre.Console;
using System.Reactive;

namespace Apparition;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public sealed class Application
{
	private readonly Dictionary<NodeKey, ISceneNode> _nodes = new();
	private readonly Dictionary<TraversalKey, ITraversal> _traversals = new();
	private readonly Dictionary<NodeKey, TraversalKey> _keyMapping = new();

	public static ISceneInput<Unit> Exit { get; } = SceneHandle.CreateNew<Unit, Unit>();

	public SceneHandle<TIn, TOut> AddScene<TIn, TOut>(CreateScene<TIn, TOut> factory)
		where TIn : notnull
		where TOut : notnull
	{
		var handle = SceneHandle.CreateNew<TIn, TOut>();
		_nodes[handle.Node] = new SceneNode<TIn, TOut>(factory);
		_traversals[handle.ToNext] = new DeadEnd();
		_keyMapping[handle.Node] = handle.ToNext;
		return handle;
	}

	public SceneHandle<Unit, Unit> AddScene(CreateScene<Unit, Unit> factory) => AddScene<Unit, Unit>(factory);

	public void AddRoute<T>(ISceneOutput<T> from, ISceneInput<T> to)
		where T : notnull
		=> _traversals[from.ToNext] = Route.To(to);

	public void AddOptionalRoute<TKey>(TKey key, ISceneOutput<TKey> from, ISceneInput<Unit> to)
		where TKey : struct
		=> _traversals[from.ToNext] = OptionalRoute.ToKeyed(key, to, _traversals[from.ToNext]);

	public void Start(ISceneInput<Unit> start) => Start(start, Unit.Default);

	public void Start<T>(ISceneInput<T> start, T seed)
		where T : notnull
	{
		var state = new RoutingState(start.Node, seed);
		while (state.Node != Exit.Node)
		{
			AnsiConsole.Clear();
			state = Traverse(state);
		}
	}

	private RoutingState Traverse(RoutingState state)
		=> ToNext(state, _keyMapping[state.Node]);

	private RoutingState ToNext(RoutingState current, TraversalKey traversal)
		=> _traversals[traversal]
			.ToNext(_nodes[current.Node]
				.Run(current.Result));
}
