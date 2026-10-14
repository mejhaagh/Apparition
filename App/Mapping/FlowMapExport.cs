using Apparition.Types;
using JetBrains.Annotations;
using System.Reactive;

namespace Apparition.Mapping;

/// <summary>
/// Writes the navigation of an application as a Mermaid flowchart to a file, instead of running it.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public sealed class FlowMapExport(string path) : IHost
{
	/// <summary>
	/// Writes the flowchart of the navigation that begins at <paramref name="root"/>, without creating any scene.
	/// </summary>
	public void Start(IFlow<Unit> root)
	{
		var map = new FlowMap();
		var start = root.PlugInto(map, SceneHandle.ExitNode);
		File.WriteAllText(path, map.ToMermaid(start));
	}
}
