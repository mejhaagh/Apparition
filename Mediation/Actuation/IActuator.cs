namespace Apparition.Mediation.Actuation;

public interface IActuator<out T>
	where T : notnull
{
	Task<InputEvents> Handle(ConsoleKeyInfo keyPress);
	IEnumerable<T> InitialOutput() => [];
}
