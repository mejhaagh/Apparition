using Spectre.Console;
using Spectre.Console.Rendering;

namespace Apparition.Spectre.Renderables;

/// <summary>
/// A horizontal bar of <paramref name="width"/> cells, filled for <paramref name="fraction"/> (0 to 1) in half cells.
/// </summary>
internal sealed class LoadingBar(double fraction, int width) : IRenderable
{
	private static readonly Style DoneStyle = new(Color.Yellow);
	private static readonly Style RemainingStyle = new(Color.Grey);

	public Measurement Measure(RenderOptions options, int maxWidth)
		=> new(Math.Min(width, maxWidth), Math.Min(width, maxWidth));

	public IEnumerable<Segment> Render(RenderOptions options, int maxWidth)
	{
		int cells = Math.Min(width, maxWidth);
		int halves = (int)Math.Round(fraction * cells * 2);
		string tip = halves % 2 == 1
			? "╸"
			: string.Empty;
		int done = halves / 2;
		return
		[
			new Segment(new string('━', done), DoneStyle),
			new Segment(tip, DoneStyle),
			new Segment(new string('─', cells - done - tip.Length), RemainingStyle)
		];
	}
}
