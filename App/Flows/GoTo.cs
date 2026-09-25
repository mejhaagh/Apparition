using Apparition.Types;

namespace Apparition.Flows;

/// <summary>
/// A flow that leads straight into the already registered <paramref name="target"/>, e.g. an ancestor hub.
/// It never returns, so the flow it is wired into does not continue past it.
/// </summary>
public sealed class GoTo<TIn>(ISceneInput<TIn> target) : IFlow<TIn>
	where TIn : notnull
{
	public FlowWiring<TIn> Create(Application app) => FlowWiring.GoTo(target);
}
