using Apparition.Routing;
using Apparition.Types;
using System.Reactive;

namespace Apparition;

/// <summary>
/// Describes a part of the application's navigation: the connected scenes it consists of, where it starts, and how it returns.
/// A flow may consist of no scenes of its own, and instead lead into an existing one.
/// </summary>
public interface IFlow<in TIn>
	where TIn : notnull
{
	/// <summary>
	/// Registers the scenes of this flow and their connections in <paramref name="graph"/>, so that returning from it leads into <paramref name="parent"/>.
	/// The returned input is where the flow starts, so the caller can lead into it from its own scenes.
	/// </summary>
	internal ISceneInput<TIn> PlugInto(RoutingGraph graph, ISceneInput<Unit> parent);
}
