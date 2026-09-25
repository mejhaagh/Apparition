using Apparition.Types;

namespace Apparition.Flows;

/// <summary>
/// A flow that enters <paramref name="scene"/> and continues into <paramref name="next"/> with its output.
/// Returning from <paramref name="next"/> returns from this flow.
/// </summary>
public sealed class Continuation<TIn, TOut>(CreateScene<TIn, TOut> scene, IFlow<TOut> next) : IFlow<TIn>
	where TIn : notnull
	where TOut : notnull
{
	public FlowWiring<TIn> Create(Application app)
	{
		var entry = app.AddScene<TIn, TOut>(scene);
		var wiring = next.Create(app);
		app.Connect(entry, wiring.Entry);
		return new FlowWiring<TIn>(entry, wiring.Returns);
	}
}
