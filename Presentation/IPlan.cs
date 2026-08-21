using Spectre.Console;
using System.Reactive.Concurrency;

namespace Apparition.Presentation;

public interface IPlan<T> where T : notnull
{
	Task<T> Run(LiveDisplayContext display, IObservable<ConsoleKeyInfo> userInput, IScheduler scheduler);
}
