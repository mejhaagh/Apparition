using System.Reactive.Concurrency;
using Spectre.Console;

namespace Apparition.Presentation;

public interface IPlan<T> where T : notnull
{
	Task<T> Run(LiveDisplayContext display, IObservable<ConsoleKeyInfo> userInput, IScheduler scheduler);
}
