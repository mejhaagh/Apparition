using Apparition.Mediation.Projection;
using Apparition.Presentation.Types;
using Apparition.Spectre;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Apparition.Presentation;

public sealed class Widget<T>(IProjector<T> projector) : ILayoutElement, IObserver<T>, IRenderable
	where T : notnull
{
	private IRenderable _content = projector.PresentInitial();
	private WidgetState _state = new(Enabled: true);

	private IRenderable Presented => _state.Enabled ? _content : _content.Dim();

	internal IDisposable Activate(IObservable<T> source) => source.Subscribe(this);

	internal void SetState(WidgetState state) => _state = state;

	Layout ILayoutElement.Present() => new(this);

	void IObserver<T>.OnNext(T value) => _content = projector.PresentUpdate(value);
	void IObserver<T>.OnCompleted() => SetState(_state with { Enabled = false });
	void IObserver<T>.OnError(Exception error) => throw error;

	Measurement IRenderable.Measure(RenderOptions options, int maxWidth) => Presented.Measure(options, maxWidth);
	IEnumerable<Segment> IRenderable.Render(RenderOptions options, int maxWidth) => Presented.Render(options, maxWidth);
}