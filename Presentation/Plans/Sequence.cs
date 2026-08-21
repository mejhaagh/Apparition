using Spectre.Console;
using System.Reactive.Concurrency;

namespace Apparition.Presentation.Plans;

internal sealed class Sequence<T, TResult>(IReadOnlyList<IPlan<T>> steps, TResult seed, Func<TResult, T, TResult> accumulate) : IPlan<TResult>
	where T : notnull
	where TResult : notnull
{
	public async Task<TResult> Run(LiveDisplayContext display, IObservable<ConsoleKeyInfo> userInput, IScheduler scheduler)
	{
		return await steps.Aggregate(Task.FromResult(seed), Accumulate);

		async Task<TResult> Accumulate(Task<TResult> current, IPlan<T> step) => accumulate(
			await current,
			await step.Run(display, userInput, scheduler));
	}
}
