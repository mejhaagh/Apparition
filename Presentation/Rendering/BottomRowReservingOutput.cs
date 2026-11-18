using Spectre.Console;
using System.Text;

namespace Apparition.Presentation.Rendering;

/// <summary>
/// Passes everything through to <paramref name="output"/>, but reports one row less, so a live display that fills
/// the reported height ends above the bottom row, and the line break it writes when it completes does not scroll.
/// </summary>
internal sealed class BottomRowReservingOutput(IAnsiConsoleOutput output) : IAnsiConsoleOutput
{
	public TextWriter Writer => output.Writer;
	public bool IsTerminal => output.IsTerminal;
	public int Width => output.Width;
	public int Height => Math.Max(1, output.Height - 1);

	public void SetEncoding(Encoding encoding) => output.SetEncoding(encoding);
}
