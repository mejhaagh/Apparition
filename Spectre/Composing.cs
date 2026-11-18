using Spectre.Console;
using Spectre.Console.Rendering;
using Apparition.Spectre.Renderables;

namespace Apparition.Spectre;

public static class Composing
{
	public static Layout HeaderPage(string title, Layout content) => StackVertically(Header(title), content);

	public static Layout StackHorizontally(params Layout[] contents) =>
		new Layout().SplitColumns(contents);

	public static Layout StackVertically(params Layout[] contents) =>
		new Layout().SplitRows(contents);

	public static Layout Header(string title) => new Layout(
		new Rule($"[bold red]{title}[/]").Centered()).Size(2);

	public static Layout FooterPage(Layout content, string hint) => StackVertically(content, Footer(hint));

	public static Layout Footer(string hint) => new Layout(
		new Text(hint, new Style(decoration: Decoration.Dim)).Centered()).Size(1);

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

		/// <summary>
		/// Pads every line to the width of the widest, so aligning the result moves the lines together
		/// instead of aligning each line on its own.
		/// </summary>
		public Grid AsBlock() => new Grid()
			.AddColumn(new GridColumn { Padding = new Padding(0) })
			.AddRow(renderable);
	}

	extension(IEnumerable<IRenderable> renderables)
	{
		public Rows ToRows() => new(renderables);
	}
}
