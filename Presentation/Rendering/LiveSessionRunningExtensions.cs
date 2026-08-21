using Spectre.Console;
using System.Reactive;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Threading.Tasks;
using Apparition.Presentation.Types;

namespace Apparition.Presentation.Rendering;

internal static class LiveSessionRunningExtensions
{
	extension<T>(IObservable<T> stream)
	{
		public Task<T> Run(LiveDisplayContext display) => stream
			.Do(_ => display.Refresh())
			.LastAsync()
			.ToTask();
	}

	extension(IObservable<Unit> stream)
	{
		public Task<Unit> RunToCompletion(LiveDisplayContext display) => stream
			.Do(_ => display.Refresh())
			.LastOrDefaultAsync()
			.ToTask();
	}

	extension(IObservable<ViewSize> stream)
	{
		public IDisposable RefreshOnResize(LiveDisplayContext display, IScheduler scheduler) => stream
			.DistinctUntilChanged()
			.Throttle(TimeSpan.FromMilliseconds(50), scheduler)
			.Subscribe(_ => display.Refresh());
	}
}