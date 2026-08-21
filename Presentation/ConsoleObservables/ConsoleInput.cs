namespace Apparition.Presentation.ConsoleObservables;

internal sealed class ConsoleInput : ConsoleObservable<ConsoleKeyInfo>
{
	protected override void Poll()
	{
		if (Console.KeyAvailable)
			Emit(Console.ReadKey(true));
		else
			Thread.Sleep(1);
	}
}
