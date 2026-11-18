using Apparition.Presentation.Types;
using Apparition.Routing;
using Apparition.Types;
using System.Reactive;
using System.Text;

namespace Apparition.Mapping;

/// <summary>
/// Records the scenes of an application and the connections between them, without ever creating a scene,
/// and renders them as a Mermaid flowchart.
/// </summary>
/// <remarks>
/// Flows register a scene before the flows it leads into, so a connection into a later registered scene leads forward
/// and names that scene, while a connection into an earlier registered scene returns.
/// </remarks>
internal sealed class FlowMap : ISceneGraph
{
    private const string ExitId = "exit";

    private readonly List<NodeKey> _scenes = [];
    private readonly Dictionary<TraversalKey, NodeKey> _sources = new();
    private readonly List<Connection> _connections = [];

    public SceneHandle<TIn, TOut> AddScene<TIn, TOut>(CreateScene<TIn, TOut> factory)
        where TIn : notnull
        where TOut : notnull
    {
        var handle = SceneHandle.CreateNew<TIn, TOut>();
        _scenes.Add(handle.Node);
        _sources[handle.ToNext] = handle.Node;
        return handle;
    }

    public void Connect<T>(ISceneOutput<T> from, ISceneInput<T> to)
        where T : notnull
        => _connections.Add(new Connection(_sources[from.ToNext], to.Node, TypeLabel<T>()));

    public void ConnectKeyed<TKey>(TKey key, ISceneOutput<TKey> from, ISceneInput<Unit> to)
        where TKey : struct
        => _connections.Add(new Connection(_sources[from.ToNext], to.Node, key.ToString() ?? string.Empty));

    public void ConnectAbortable<T>(ISceneOutput<Outcome<T>> from, ISceneInput<T> to, ISceneInput<Unit> abort)
        where T : notnull
    {
        _connections.Add(new Connection(_sources[from.ToNext], to.Node, TypeLabel<T>()));
        _connections.Add(new Connection(_sources[from.ToNext], abort.Node, "Abort"));
    }

    /// <summary>
    /// Renders the recorded scenes as a Mermaid flowchart that begins at <paramref name="start"/>.
    /// </summary>
    public string ToMermaid(ISceneInput<Unit> start)
    {
        var mermaid = new StringBuilder("flowchart TD\n");
        foreach (var scene in _scenes)
            mermaid.Append($"\t{Id(scene)}{Shape(scene, start)}\n");
        mermaid.Append($"\t{ExitId}([\"Exit\"])\n");
        foreach (var connection in _connections)
            mermaid.Append($"\t{Id(connection.From)} -->{EdgeLabel(connection)} {Id(connection.To)}\n");
        return mermaid.ToString();
    }

    private static string TypeLabel<T>() => typeof(T) == typeof(Unit) 
        ? string.Empty 
        : typeof(T).Name;

    private string Id(NodeKey node)
        => node == SceneHandle.ExitNode.Node
            ? ExitId
            : $"n{_scenes.IndexOf(node)}";

    private string Shape(NodeKey scene, ISceneInput<Unit> start)
        => scene == start.Node
            ? "([\"Start\"])"
            : $"[\"{Escape(SceneLabel(scene))}\"]";

    private string SceneLabel(NodeKey scene)
        => _connections
            .Where(connection => connection.To == scene && LeadsForward(connection))
            .Select(connection => connection.Label)
            .FirstOrDefault(label => label.Length > 0, "Scene");

    private string EdgeLabel(Connection connection)
        => LeadsForward(connection) || connection.Label.Length == 0
            ? string.Empty
            : $"|\"{Escape(connection.Label)}\"|";

    private bool LeadsForward(Connection connection)
        => _scenes.IndexOf(connection.To) > _scenes.IndexOf(connection.From);

    private static string Escape(string label) => label.Replace("\"", "#quot;");

    private sealed record Connection(NodeKey From, NodeKey To, string Label);
}
