using Apparition.Presentation.Types;

namespace Apparition.Presentation.ConsoleObservables;

internal sealed class ConsoleResize : ConsoleObservable<ViewSize>
{
	protected override void Poll()
	{
		Thread.Sleep(25);
		Emit(new ViewSize(Console.WindowWidth, Console.WindowHeight));
	}
}
