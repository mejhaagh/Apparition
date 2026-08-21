using System.Collections;
using Apparition.Mediation.Types;

namespace Apparition.Mediation.Actuation;

public sealed class InputEvents : IEnumerable<InputEvent>
{
	private readonly List<InputEvent> _items = [];

	public static Task<InputEvents> DoNothing() => Task.FromResult(new InputEvents());

	public static Task<InputEvents> End()
	{
		var result = new InputEvents();
		result.AppendCompleted();
		return Task.FromResult(result);
	}

	public static Task<InputEvents> EmitSingle<T>(T item)
	{
		var result = new InputEvents();
		result.AppendEmit(item);
		return Task.FromResult(result);
	}

	public void AppendEmit<T>(T item) => _items.Add(new InputEvent.Emit<T>(item));
	public void AppendCompleted() => _items.Add(new InputEvent.Complete());

	public IEnumerator<InputEvent> GetEnumerator() => _items.GetEnumerator();
	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}