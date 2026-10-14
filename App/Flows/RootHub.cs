using Apparition.Flows.Helpers;
using Apparition.Routing;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Flows;

/// <summary>
/// A flow that enters <paramref name="scene"/> and branches into the flow of <paramref name="branches"/> matching its output.
/// Returning from a branch leads back into <paramref name="scene"/>; this flow itself never returns, e.g. as the root of an application.
/// Leaving it is configured as a branch, e.g. into <see cref="Exit"/>.
/// </summary>
public sealed class RootHub<TKey>(CreateScene<Unit, TKey> scene, IReadOnlyDictionary<TKey, IFlow<Unit>> branches)
	: IFlow<Unit>
	where TKey : struct
{
	ISceneInput<Unit> IFlow<Unit>.PlugInto(ISceneGraph graph, ISceneInput<Unit> parent)
		=> graph.AddHub(scene, branches);
}
