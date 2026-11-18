using Apparition.Routing;
using Apparition.Types;
using JetBrains.Annotations;
using Spectre.Console;
using System.Reactive;

namespace Apparition;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public sealed class Application : IHost
{
	private readonly RoutingGraph _graph = new();

	/// <summary>
	/// Runs the application from <paramref name="root"/> until an exit is reached.
	/// Returning from <paramref name="root"/> exits the application.
	/// </summary>
	public void Start(IFlow<Unit> root)
	{
		var state = new RoutingState(root.PlugInto(_graph, SceneHandle.ExitNode).Node, Unit.Default);
		AnsiConsole.AlternateScreen(() =>
		{
			while (state.Node != SceneHandle.ExitNode.Node)
				state = _graph.Traverse(state);
		});
	}
}
