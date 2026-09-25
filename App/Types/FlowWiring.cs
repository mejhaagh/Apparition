namespace Apparition.Types;

public sealed record FlowWiring<TIn>(ISceneInput<TIn> Entry, IReadOnlyList<ReturnRule> Returns)
	where TIn : notnull;
