using Spectre.Console;
using Spectre.Console.Rendering;
using Apparition.Mediation.Projection;
using Apparition.Presentation.Types;
using Apparition.Spectre;

namespace Apparition.Presentation;

public sealed class Widget<T>(IProjector<T> projector) : ILayoutElement, IObserver<T>, IRenderable
	where T : notnull
{
	private IRenderable _inner = projector.PresentInitial();

	private WidgetState State { get; set; } = new();

	internal IDisposable Activate(IObservable<T> source) => source.Subscribe(this);

	internal void SetState(WidgetState state)
	{
		State = state;
		if (!state.Enabled)
			_inner = _inner.Dim();
	}

	Layout ILayoutElement.Present() => new(this);

	void IObserver<T>.OnNext(T value) => _inner = projector.PresentUpdate(value);
	void IObserver<T>.OnCompleted() => SetState(State with { Enabled = false });
	void IObserver<T>.OnError(Exception error) => throw error;

	Measurement IRenderable.Measure(RenderOptions options, int maxWidth) => _inner.Measure(options, maxWidth);
	IEnumerable<Segment> IRenderable.Render(RenderOptions options, int maxWidth) => _inner.Render(options, maxWidth);
}