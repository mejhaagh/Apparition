using Apparition.Routing;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Flows.Helpers;

internal static class SceneGraphExtensions
{
	extension(ISceneGraph graph)
	{
		/// <summary>
		/// Registers <paramref name="scene"/> and branches into the flow of <paramref name="branches"/> matching its output.
		/// Returning from a branch leads back into <paramref name="scene"/>.
		/// </summary>
		public SceneHandle<Unit, TKey> AddHub<TKey>(CreateScene<Unit, TKey> scene, IReadOnlyDictionary<TKey, IFlow<Unit>> branches)
			where TKey : struct
		{
			var hub = graph.AddScene(scene);
			foreach ((TKey key, var branch) in branches)
				graph.ConnectKeyed(key, hub, branch.PlugInto(graph, hub));
			return hub;
		}
	}
}
