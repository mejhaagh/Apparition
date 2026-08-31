using Spectre.Console;
using Spectre.Console.Testing;
using System.Reactive.Concurrency;
using System.Reactive.Linq;

namespace Apparition.Presentation.Tests.Mocking;

public sealed class PlanRunner
{
	private readonly TestConsole _console = new();

	public Task<TResult> Run<TResult>(IPlan<TResult> plan)
		where TResult : notnull
	{
		LiveDisplayContext context = null!;
		_console.Live(new Markup("x")).Start(captured => context = captured);
		return plan.Run(context, Observable.Empty<ConsoleKeyInfo>(), Scheduler.Immediate);
	}
}