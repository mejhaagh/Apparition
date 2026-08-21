using JetBrains.Annotations;
using static Apparition.Mediation.Actuation.InputEvents;
using static System.ConsoleKey;

namespace Apparition.Mediation.Actuation.Actuators;

[UsedImplicitly]
public sealed class UpDownKeysSelector<T>(IReadOnlyList<T> items) : IActuator<T>
	where T : notnull
{
	private int _index;

	public IEnumerable<T> InitialOutput() => [items[0]];

	public Task<InputEvents> Handle(ConsoleKeyInfo keyPress) => keyPress.Key switch
	{
		Enter => End(),
		UpArrow => Move(-1),
		DownArrow => Move(+1),
		_ => DoNothing()
	};

	private Task<InputEvents> Move(int delta)
	{
		int newIndex = Math.Clamp(_index + delta, 0, items.Count - 1);
		if (newIndex == _index)
			return DoNothing();

		_index = newIndex;
		return EmitSingle(items[_index]);
	}
}
