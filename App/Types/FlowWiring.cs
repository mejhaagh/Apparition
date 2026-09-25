namespace Apparition.Types;

public sealed record FlowWiring<TIn>(ISceneInput<TIn> Start, IReadOnlyList<ReturnRule> Returns)
	where TIn : notnull;

public static class FlowWiring
{
	public static FlowWiring<TIn> GoTo<TIn>(ISceneInput<TIn> target)
		where TIn : notnull
		=> new(target, []);
}
