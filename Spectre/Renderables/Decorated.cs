using Spectre.Console;
using Spectre.Console.Rendering;

namespace Apparition.Spectre.Renderables;

internal sealed class Decorated(IRenderable inner, Decoration decoration) : IRenderable
{
	public Measurement Measure(RenderOptions options, int maxWidth)
		=> inner.Measure(options, maxWidth);

	public IEnumerable<Segment> Render(RenderOptions options, int maxWidth)
		=> inner.Render(options, maxWidth)
			.Select(segment => segment.IsWhiteSpace
				? segment
				: new Segment(segment.Text, segment.Style.Decorate(decoration)));
}
