using Apparition.Routing;
using Apparition.Types;
using JetBrains.Annotations;
using Spectre.Console;
using System.Reactive;

namespace Apparition;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public sealed class Application
{
	private readonly RoutingGraph _graph;

	public Application()
		: this(new RoutingGraph())
	{
	}

	internal Application(RoutingGraph graph) => _graph = graph;

	/// <summary>
	/// Registers a scene.
	/// A new scene instance is created with a given input every time it is entered.
	/// </summary>
	public SceneHandle<TIn, TOut> AddScene<TIn, TOut>(CreateScene<TIn, TOut> factory)
		where TIn : notnull
		where TOut : notnull
		=> _graph.AddScene(factory);

	/// <summary>
	/// Registers a scene that takes no input.
	/// A new scene instance is created every time it is entered.
	/// </summary>
	public SceneHandle<Unit, TOut> AddScene<TOut>(CreateScene<Unit, TOut> factory)
		where TOut : notnull
		=> AddScene<Unit, TOut>(factory);

	/// <summary>
	/// Branches from <paramref name="parent"/> into <paramref name="flow"/> when it outputs <paramref name="key"/>.
	/// The flow's return is forwarded back into <paramref name="parent"/>.
	/// </summary>
	public void AddBranch<TKey>(TKey key, SceneHandle<Unit, TKey> parent, IFlow<Unit> flow)
		where TKey : struct
		=> _graph.AddBranch(key, parent, flow);

	/// <summary>
	/// Runs the application from <paramref name="root"/> until an exit is reached.
	/// Returning from <paramref name="root"/> exits the application.
	/// </summary>
	public void Start(IFlow<Unit> root)
	{
		var state = new RoutingState(root.PlugInto(_graph, RoutingGraph.ExitNode).Node, Unit.Default);
		while (state.Node != RoutingGraph.ExitNode.Node)
		{
			AnsiConsole.Clear();
			state = _graph.Traverse(state);
		}
	}
}
