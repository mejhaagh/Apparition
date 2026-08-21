using System.Reactive.Disposables;

namespace Apparition.Presentation.Widgets;

internal static class WidgetExtensions
{
	extension<T>(IEnumerable<Widget<T>> widgets)
		where T : notnull
	{
		public IDisposable ActivateAll(IObservable<T> source)
		{
			var disposer = new CompositeDisposable();
			foreach (var widget in widgets)
				disposer.Add(widget.Activate(source));
			return disposer;
		}
	}
}
