using JetBrains.Annotations;
using Apparition.Presentation.ConsoleObservables;
using Apparition.Presentation.Rendering;
using Spectre.Console;
using System.Reactive.Concurrency;
using System.Reactive.Linq;

namespace Apparition.Presentation.Scenes;

[UsedImplicitly]
public sealed class FullScreen<TOut>(IPlan<TOut> plan) : IScene<TOut>
	where TOut : notnull
{
	public TOut Run()
	{
		var output = AnsiConsole.Profile.Out;
		AnsiConsole.Profile.Out = new BottomRowReservingOutput(output);
		try
		{
			AnsiConsole.Cursor.SetPosition(0, 0);
			return AnsiConsole
				.Live(new Text(string.Empty))
				.StartAsync(RunPlan)
				.Result;
		}
		finally
		{
			AnsiConsole.Profile.Out = output;
		}
	}

	private async Task<TOut> RunPlan(LiveDisplayContext display)
	{
		using var scheduler = new EventLoopScheduler();
		await using var resize = new ConsoleResize();
		await using var keyboard = new ConsoleInput();
		using var _ = resize.RefreshOnResize(display, scheduler);
		var userInput = keyboard.ObserveOn(scheduler);
		return await plan.Run(display, userInput, scheduler);
	}
}
