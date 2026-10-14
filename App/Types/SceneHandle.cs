using System.Reactive;

namespace Apparition.Types;

internal sealed record SceneHandle<TIn, TOut> : ISceneInput<TIn>, ISceneOutput<TOut>
	where TIn : notnull
	where TOut : notnull
{
	private readonly NodeKey _node;
	private readonly TraversalKey _toNext;

	internal SceneHandle(NodeKey node, TraversalKey toNext)
	{
		_node = node;
		_toNext = toNext;
	}

	NodeKey ISceneInput<TIn>.Node => _node;
	TraversalKey ISceneOutput<TOut>.ToNext => _toNext;
}

internal static class SceneHandle
{
	/// <summary>
	/// The input that exits the application when it is led into.
	/// </summary>
	public static ISceneInput<Unit> ExitNode { get; } = CreateNew<Unit, Unit>();

	public static SceneHandle<TIn, TOut> CreateNew<TIn, TOut>()
		where TIn : notnull
		where TOut : notnull
	{
		var id = Guid.NewGuid();
		return new SceneHandle<TIn, TOut>(new NodeKey(id), new TraversalKey(id));
	}

	extension<TIn>(ISceneInput<TIn> sceneHandle)
		where TIn : notnull
	{
		public NodeKey Node => sceneHandle.Node;
	}

	extension<TOut>(ISceneOutput<TOut> sceneHandle)
		where TOut : notnull
	{
		public TraversalKey ToNext => sceneHandle.ToNext;
	}
}
