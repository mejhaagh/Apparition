using Apparition.Presentation.LayoutElements;
using Apparition.Presentation.Types;
using NUnit.Framework;
using Spectre.Console;
using Spectre.Console.Testing;
using Grid = Apparition.Presentation.LayoutElements.Grid;

namespace Apparition.Presentation.Tests.LayoutElements;

[TestFixture]
internal sealed class GridTests
{
	[Test]
	public void ThrowWhenContentOutOfRowBounds()
	{
		var grid = CreateGrid(rows: 2, columns: 3).At(new GridCell(2, 0), Content("Content"));

		Assert.That(() => Render(grid), Throws.InvalidOperationException);
	}

	[Test]
	public void ThrowWhenContentOutOfColumnBounds()
	{
		var grid = CreateGrid(rows: 2, columns: 3).At(new GridCell(0, 3), Content("Content"));

		Assert.That(() => Render(grid), Throws.InvalidOperationException);
	}

	[Test]
	public void PlacedElementAppearsInRegisteredCell()
	{
		var grid = CreateGrid(rows: 2, columns: 2).At(new GridCell(1, 1), Content("Target"));

		var lines = Render(grid);

		int rowIndex = RowIndexOf(lines, "Target");
		int columnIndex = ColumnIndexOf(lines, rowIndex, "Target");
		using (Assert.EnterMultipleScope())
		{
			Assert.That(rowIndex, Is.GreaterThanOrEqualTo(lines.Count / 2), "expected in the bottom row");
			Assert.That(columnIndex, Is.GreaterThanOrEqualTo(lines[rowIndex].Length / 2), "expected in the right column");
		}
	}

	[Test]
	public void RegisteringAtOccupiedCellReplacesPreviousElement()
	{
		var grid = CreateGrid(rows: 1, columns: 1)
			.At(new GridCell(0, 0), Content("First"))
			.At(new GridCell(0, 0), Content("Second"));

		var lines = Render(grid);

		using (Assert.EnterMultipleScope())
		{
			Assert.That(lines, Has.None.Contains("First"));
			Assert.That(lines, Has.Some.Contains("Second"));
		}
	}

	[Test]
	public void UnregisteredCellDoesNotContainOtherCellsContent()
	{
		var grid = CreateGrid(rows: 1, columns: 2).At(new GridCell(0, 0), Content("Filled"));

		var lines = Render(grid);

		var unregisteredCellText = lines.Select(line => line[(line.Length / 2)..]);
		Assert.That(unregisteredCellText, Has.None.Contains("Filled"));
	}

	private static Grid CreateGrid(int rows, int columns) => new(rows, columns);

	private static ILayoutElement Content(string text) => new Markup(text).ToCenteredLayout();

	private static IReadOnlyList<string> Render(Grid grid)
	{
		var console = new TestConsole().Width(40);
		console.Write(grid.Present());
		return console.Lines;
	}

	private static int RowIndexOf(IReadOnlyList<string> lines, string text)
		=> lines
			.Select((line, index) => (Line: line, Index: index))
			.First(entry => entry.Line.Contains(text))
			.Index;

	private static int ColumnIndexOf(IReadOnlyList<string> lines, int rowIndex, string text)
		=> lines[rowIndex].IndexOf(text, StringComparison.Ordinal);
}
