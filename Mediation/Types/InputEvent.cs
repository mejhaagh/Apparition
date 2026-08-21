namespace Apparition.Mediation.Types;

public abstract record InputEvent
{
	public record Emit<T>(T Value) : InputEvent;
	public record Complete : InputEvent;
}