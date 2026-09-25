using Spectre.Console;
using Spectre.Console.Testing;
using System.Reactive.Concurrency;
using System.Reactive.Linq;

namespace Apparition.Presentation.Tests.Mocking;

public sealed class PlanRunner
{
	private readonly TestConsole _console = new();

	public string Output => _console.Output;

	public Task<TResult> Run<TResult>(IPlan<TResult> plan)
		where TResult : notnull
		=> Run(plan, Observable.Empty<ConsoleKeyInfo>());

	public Task<TResult> Run<TResult>(IPlan<TResult> plan, IObservable<ConsoleKeyInfo> userInput)
		where TResult : notnull
		=> _console
			.Live(new Markup("x"))
			.StartAsync(display => plan.Run(display, userInput, Scheduler.Immediate));
}