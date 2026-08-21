using System.Collections.Immutable;

namespace Apparition.Presentation.Plans;

public static class PlanExtensions
{
	extension<T>(IPlan<T> plan)
		where T : notnull
	{
		public IPlan<TResult> Select<TResult>(Func<T, TResult> map)
			where TResult : notnull
			=> new Mapped<T, TResult>(plan, map);
	}

	extension<T>(IReadOnlyList<IPlan<T>> steps)
		where T : notnull
	{
		public IPlan<TResult> ToSequence<TResult>(CombineResults<T, TResult> combine)
			where TResult : notnull
			=> steps.ToAggregate(
				ImmutableList<T>.Empty,
				(list, result) => list.Add(result),
				combine.Invoke);

		public IPlan<TResult> ToAggregate<TIntermediate, TResult>(TIntermediate seed, Func<TIntermediate, T, TIntermediate> accumulate, Func<TIntermediate, TResult> resultSelector)
			where TIntermediate : notnull
			where TResult : notnull
			=> new Sequence<T, TIntermediate>(steps, seed, accumulate).Select(resultSelector);
	}
}