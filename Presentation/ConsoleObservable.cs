using System.Reactive.Subjects;

namespace Apparition.Presentation;

internal abstract class ConsoleObservable<T> : IObservable<T>, IAsyncDisposable
{
	private readonly Subject<T> _subject = new();
	private readonly CancellationTokenSource _cancellation = new();
	private readonly Task _task;

	protected ConsoleObservable() => _task = Task.Run(Run);

	IDisposable IObservable<T>.Subscribe(IObserver<T> observer) => _subject.Subscribe(observer);

	protected void Emit(T value) => _subject.OnNext(value);

	private void Run()
	{
		while (!_cancellation.IsCancellationRequested)
			Poll();
	}

	protected abstract void Poll();

	public async ValueTask DisposeAsync()
	{
		GC.SuppressFinalize(this);
		await _cancellation.CancelAsync();
		await _task;
		_subject.OnCompleted();
		_cancellation.Dispose();
	}
}
