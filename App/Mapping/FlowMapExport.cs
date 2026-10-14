using Apparition.Routing;
using JetBrains.Annotations;
using System.Reactive;

namespace Apparition.Mapping;

/// <summary>
/// Writes the navigation of an application as a Mermaid flowchart to a file, instead of running it.
/// </summary>
[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public sealed class FlowMapExport : IHost
{
	private readonly string _path;

	/// <summary>
	/// Exports to <c>flow-map.mmd</c> in the application's output folder.
	/// </summary>
	public FlowMapExport()
		: this(Path.Combine(AppContext.BaseDirectory, "flow-map.mmd"))
	{
	}

	public FlowMapExport(string path) => _path = path;

	/// <summary>
	/// Writes the flowchart of the navigation that begins at <paramref name="root"/>, without creating any scene.
	/// </summary>
	public void Start(IFlow<Unit> root)
	{
		var map = new FlowMap();
		var start = root.PlugInto(map, ISceneGraph.ExitNode);
		File.WriteAllText(_path, map.ToMermaid(start));
	}
}
