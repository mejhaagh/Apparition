using System.Reactive.Concurrency;
using Spectre.Console;

namespace Apparition.Presentation.Plans;

internal sealed class Mapped<TFrom, TTo>(IPlan<TFrom> inner, Func<TFrom, TTo> map) : IPlan<TTo>
	where TFrom : notnull
	where TTo : notnull
{
	public async Task<TTo> Run(LiveDisplayContext display, IObservable<ConsoleKeyInfo> userInput, IScheduler scheduler)
		=> map(await inner.Run(display, userInput, scheduler));
}
