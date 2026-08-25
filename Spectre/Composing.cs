using Spectre.Console;
using Spectre.Console.Rendering;
using Apparition.Spectre.Renderables;

namespace Apparition.Spectre;

internal static class Composing
{
	public static Layout HeaderPage(string title, Layout content) => StackVertically(Header(title), content);

	public static Layout StackHorizontally(params Layout[] contents) =>
		new Layout().SplitColumns(contents);

	public static Layout StackVertically(params Layout[] contents) =>
		new Layout().SplitRows(contents);

	public static Layout Header(string title) => new Layout(
		new Rule($"[bold red]{title}[/]").Centered()).Size(2);

	extension(IRenderable renderable)
	{
		public Panel InPanel(string markupTitle)
		{
			const int borderWidth = 2;
			const int headerPadding = 4;
			var renderOptions = new RenderOptions(AnsiConsole.Console.Profile.Capabilities, new Size(int.MaxValue, int.MaxValue));
			int contentWidth = renderable.Measure(renderOptions, int.MaxValue).Max + borderWidth;
			int headerWidth = Markup.Remove(markupTitle).Length + headerPadding;
			return new Panel(renderable) { Width = Math.Max(contentWidth, headerWidth) }
				.Header(markupTitle);
		}

		public Panel InStretchPanel(string markupTitle) => new Panel(renderable) { Expand = true }.Header(markupTitle);

		public IRenderable Dim() => new Decorated(renderable, Decoration.Dim);
	}

	extension(IEnumerable<IRenderable> renderables)
	{
		public Rows ToRows() => new(renderables);
	}
}
