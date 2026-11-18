using Apparition.Presentation.Types;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Routing;

/// <summary>
/// Receives the scenes of an application and the connections between them.
/// </summary>
internal interface ISceneGraph
{
	/// <summary>
	/// Registers a scene.
	/// A new scene instance is created with a given input every time it is entered.
	/// </summary>
	SceneHandle<TIn, TOut> AddScene<TIn, TOut>(CreateScene<TIn, TOut> factory)
		where TIn : notnull
		where TOut : notnull;

	/// <summary>
	/// Connects the output of a scene to <paramref name="to"/>, which is entered with that output.
	/// </summary>
	void Connect<T>(ISceneOutput<T> from, ISceneInput<T> to)
		where T : notnull;

	/// <summary>
	/// Connects the output of a scene to <paramref name="to"/> when it equals <paramref name="key"/>.
	/// Connecting further keys of the same output adds routes alongside it.
	/// </summary>
	void ConnectKeyed<TKey>(TKey key, ISceneOutput<TKey> from, ISceneInput<Unit> to)
		where TKey : struct;

	/// <summary>
	/// Connects a scene that may abort: continuing leads into <paramref name="to"/> with its value,
	/// aborting leads into <paramref name="abort"/>.
	/// </summary>
	void ConnectAbortable<T>(ISceneOutput<Outcome<T>> from, ISceneInput<T> to, ISceneInput<Unit> abort)
		where T : notnull;
}
