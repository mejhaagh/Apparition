using Apparition.Routing;
using Apparition.Routing.Nodes;
using Apparition.Routing.Traversals;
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
	private readonly Dictionary<NodeKey, TraversalKey> _outgoing = new();

	internal static ISceneInput<Unit> ExitNode { get; } = SceneHandle.CreateNew<Unit, Unit>();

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
	/// Registers a scene that takes no input.
	/// A new scene instance is created every time it is entered.
	/// </summary>
	public SceneHandle<Unit, TOut> AddScene<TOut>(CreateScene<Unit, TOut> factory)
		where TOut : notnull
		=> AddScene<Unit, TOut>(factory);

	/// <summary>
	/// Continues from <paramref name="from"/> into <paramref name="flow"/>.
	/// The flow's returns are returned and need to be forwarded to a target manually.
	/// </summary>
	[MustUseReturnValue("The flow's return rules must be forwarded to a parent")]
	public IReadOnlyList<ReturnRule> AddContinuation<T>(ISceneOutput<T> from, IFlow<T> flow)
		where T : notnull
	{
		var wiring = flow.Create(this);
		Connect(from, wiring.Entry);
		return wiring.Returns;
	}

	/// <summary>
	/// Branches from <paramref name="parent"/> into <paramref name="flow"/> when it outputs <paramref name="key"/>.
	/// The flow's return is forwarded back into <paramref name="parent"/>.
	/// </summary>
	public void AddBranch<TKey>(TKey key, SceneHandle<Unit, TKey> parent, IFlow<Unit> flow)
		where TKey : struct
	{
		var wiring = flow.Create(this);
		ConnectKeyed(key, parent, wiring.Entry);
		foreach (var rule in wiring.Returns)
			rule.ConnectTo(this, parent);
	}

	/// <summary>
	/// Runs the application from <paramref name="start"/> until an exit is reached.
	/// </summary>
	public void Start(ISceneInput<Unit> start) => Start(start, Unit.Default);

	/// <summary>
	/// Runs the application from <paramref name="start"/>, entered with <paramref name="seed"/>, until an exit is reached.
	/// </summary>
	public void Start<T>(ISceneInput<T> start, T seed)
		where T : notnull
	{
		var state = new RoutingState(start.Node, seed);
		while (state.Node != ExitNode.Node)
		{
			AnsiConsole.Clear();
			state = Traverse(state);
		}
	}

	internal void Connect<T>(ISceneOutput<T> from, ISceneInput<T> to)
		where T : notnull
		=> _traversals[from.ToNext] = Route.To(to);

	internal void ConnectKeyed<TKey>(TKey key, ISceneOutput<TKey> from, ISceneInput<Unit> to)
		where TKey : struct
		=> _traversals[from.ToNext] = KeyedRoute.To(key, to, _traversals[from.ToNext]);

	private RoutingState Traverse(RoutingState state)
		=> ToNext(state, _outgoing[state.Node]);

	private RoutingState ToNext(RoutingState current, TraversalKey traversal)
		=> _traversals[traversal]
			.ToNext(_nodes[current.Node]
				.Run(current.Result));
}
