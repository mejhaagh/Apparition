using Spectre.Console;
using System.Reactive.Concurrency;

namespace Apparition.Presentation.Tests.Mocking;

public sealed class MockedPlan<T>(T result) : IPlan<T>
	where T : notnull
{
	public static MockedPlan<T> Completed(T result)
	{
		var plan = new MockedPlan<T>(result);
		plan.Complete();
		return plan;
	}

	private readonly TaskCompletionSource _gate = new();

	public bool Started { get; private set; }
	public IObservable<ConsoleKeyInfo>? ReceivedUserInput { get; private set; }
	public IScheduler? ReceivedScheduler { get; private set; }

	public void Complete() => _gate.SetResult();

	public async Task<T> Run(LiveDisplayContext display, IObservable<ConsoleKeyInfo> userInput, IScheduler scheduler)
	{
		Started = true;
		ReceivedUserInput = userInput;
		ReceivedScheduler = scheduler;
		await _gate.Task;
		return result;
	}
}