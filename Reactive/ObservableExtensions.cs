using System.Reactive.Linq;

namespace Apparition.Reactive;

internal static class ObservableExtensions
{
	extension<T>(IObservable<T> source)
	{
		public IObservable<TResult> SelectManyAsync<TResult>(Func<T, Task<IEnumerable<TResult>>> selector) => source
			.SelectAsync(selector)
			.SelectMany(item => item);

		public IObservable<TResult> SelectAsync<TResult>(Func<T, Task<TResult>> selector) => source
			.Select(item => Observable.FromAsync(() => selector(item)))
			.Concat();
	}
}
