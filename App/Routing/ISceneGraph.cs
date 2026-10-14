using Apparition.Types;
using System.Reactive;

namespace Apparition.Routing;

/// <summary>
/// Receives the scenes of an application and the connections between them.
/// </summary>
internal interface ISceneGraph
{
	/// <summary>
	/// The input that exits the application when it is led into.
	/// </summary>
	static ISceneInput<Unit> ExitNode { get; } = SceneHandle.CreateNew<Unit, Unit>();

	/// <summary>
	/// Registers a scene.
	/// A new scene instance is created with a given input every time it is entered.
	/// </summary>
	SceneHandle<TIn, TOut> AddScene<TIn, TOut>(CreateScene<TIn, TOut> factory)
		where TIn : notnull
		where TOut : notnull;

	void Connect<T>(ISceneOutput<T> from, ISceneInput<T> to)
		where T : notnull;

	void ConnectKeyed<TKey>(TKey key, ISceneOutput<TKey> from, ISceneInput<Unit> to)
		where TKey : struct;
}
