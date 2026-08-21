using Apparition.Mediation.Actuation;
using Apparition.Mediation.Types;
using Apparition.Reactive;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;

namespace Apparition.Presentation;

public sealed class Input<T>(IActuator<T> actuator) : IObservable<T>
	where T : notnull
{
	private readonly Subject<T> _subject = new();

	internal IDisposable Activate(IObservable<ConsoleKeyInfo> keyboardInput, IScheduler scheduler) => keyboardInput
		.SelectManyAsync(GetEvents)
		.ObserveOn(scheduler)
		.TakeUntil(inputEvent => inputEvent is InputEvent.Complete)
		.OfType<InputEvent.Emit<T>>()
		.Select(item => item.Value)
		.Subscribe(_subject);

	IDisposable IObservable<T>.Subscribe(IObserver<T> observer)
	{
		foreach (var value in actuator.InitialOutput())
			observer.OnNext(value);
		return _subject.Subscribe(observer);
	}

	private async Task<IEnumerable<InputEvent>> GetEvents(ConsoleKeyInfo keyPress) => await actuator.Handle(keyPress);
}
