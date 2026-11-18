using Spectre.Console;
using System.Reactive.Concurrency;

namespace Apparition.Presentation.Tests.Mocking;

/// <summary>
/// A plan that completes as <c>work</c> does.
/// </summary>
internal sealed class TaskPlan<T>(Task<T> work) : IPlan<T>
	where T : notnull
{
	public Task<T> Run(LiveDisplayContext display, IObservable<ConsoleKeyInfo> userInput, IScheduler scheduler) => work;
}
