using Apparition.Types;
using System.Reactive;

namespace Apparition.Flows;

/// <summary>
/// A flow that enters <paramref name="scene"/> and continues into <paramref name="next"/> with its output.
/// Returning from <paramref name="next"/> returns from this flow.
/// </summary>
public sealed class Continuation<TIn, TOut>(CreateScene<TIn, TOut> scene, IFlow<TOut> next) : IFlow<TIn>
	where TIn : notnull
	where TOut : notnull
{
	public ISceneInput<TIn> PlugInto(Application app, ISceneInput<Unit> parent)
	{
		var first = app.AddScene(scene);
		app.Connect(first, next.PlugInto(app, parent));
		return first;
	}
}
