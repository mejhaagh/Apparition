using Apparition.Presentation.Tests.Mocking;
using Apparition.Presentation.Types;
using NUnit.Framework;
using Spectre.Console;
using Spectre.Console.Rendering;
using Spectre.Console.Testing;

namespace Apparition.Presentation.Tests;

[TestFixture]
internal sealed class WidgetTests
{
	[Test]
	public void BeforeReceivingValueRenderedContentMatchesProjectorInitialPresentation()
	{
		var projector = new StubProjector<int> { InitialPresentation = new Markup("Initial") };
		var widget = new Widget<int>(projector);

		Assert.That(Render(widget), Is.EqualTo(Render(projector.InitialPresentation)));
	}

	[Test]
	public void ReceivingValueRendersProjectorsUpdatePresentationForThatValue()
	{
		var projector = new StubProjector<int> { UpdatePresentation = value => new Markup($"Value {value}") };
		var widget = new Widget<int>(projector);
		IObserver<int> presenter = widget;

		presenter.OnNext(5);

		Assert.That(Render(widget), Is.EqualTo(Render(new Markup("Value 5"))));
	}

	[Test]
	public void EachNewValueReplacesPreviouslyRenderedContentWithProjectionOfThatValue()
	{
		var projector = new StubProjector<int> { UpdatePresentation = value => new Markup($"Value {value}") };
		var widget = new Widget<int>(projector);
		IObserver<int> presenter = widget;
		presenter.OnNext(1);

		presenter.OnNext(2);

		Assert.That(Render(widget), Is.EqualTo(Render(new Markup("Value 2"))));
	}

	[Test]
	public void CompletionDimsRenderedContentComparedToUnDimmedState()
	{
		var widget = new Widget<int>(new StubProjector<int>());
		IObserver<int> presenter = widget;
		var unDimmedSegments = RenderSegments(widget);

		presenter.OnCompleted();

		var dimmedSegments = RenderSegments(widget);
		using (Assert.EnterMultipleScope())
		{
			Assert.That(NonWhitespace(unDimmedSegments), Has.None.Matches<Segment>(IsDimmed));
			Assert.That(NonWhitespace(dimmedSegments), Has.All.Matches<Segment>(IsDimmed));
		}
	}

	[Test]
	public void ReEnablingWidgetAfterDisabledRestoresUnDimmedAppearance()
	{
		var widget = new Widget<int>(new StubProjector<int>());
		IObserver<int> presenter = widget;
		presenter.OnCompleted();

		widget.SetState(new WidgetState(Enabled: true));

		Assert.That(NonWhitespace(RenderSegments(widget)), Has.None.Matches<Segment>(IsDimmed));
	}

	[Test]
	public void ErrorReportedBySourceIsThrownWhenObserved()
	{
		var widget = new Widget<int>(new StubProjector<int>());
		IObserver<int> presenter = widget;
		var error = new InvalidOperationException("boom");

		Assert.That(() => presenter.OnError(error), Throws.Exception.SameAs(error));
	}

	[Test]
	public void MeasuredSizeMatchesMeasuredSizeOfCurrentlyRenderedContent()
	{
		var projector = new StubProjector<int> { UpdatePresentation = value => new Markup($"Value {value}") };
		var widget = new Widget<int>(projector);
		IObserver<int> presenter = widget;
		presenter.OnNext(1);
		var options = RenderOptionsFor(maxWidth: 100);

		var measurement = ((IRenderable)widget).Measure(options, maxWidth: 100);

		Assert.That(measurement, Is.EqualTo(((IRenderable)new Markup("Value 1")).Measure(options, maxWidth: 100)));
	}

	private static IReadOnlyList<string> Render(IRenderable renderable)
	{
		var console = new TestConsole().Width(100);
		console.Write(renderable);
		return console.Lines;
	}

	private static List<Segment> RenderSegments(IRenderable renderable)
		=> renderable
			.Render(RenderOptionsFor(maxWidth: 100), maxWidth: 100)
			.ToList();

	private static RenderOptions RenderOptionsFor(int maxWidth)
		=> new(AnsiConsole.Console.Profile.Capabilities, new Size(maxWidth, int.MaxValue));

	private static IEnumerable<Segment> NonWhitespace(IEnumerable<Segment> segments)
		=> segments.Where(segment => !segment.IsWhiteSpace);

	private static bool IsDimmed(Segment segment) => segment.Style.Decoration.HasFlag(Decoration.Dim);
}
