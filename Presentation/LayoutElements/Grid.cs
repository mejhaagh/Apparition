using Apparition.Presentation.Types;
using Spectre.Console;

namespace Apparition.Presentation.LayoutElements;

public sealed class Grid(int rows, int columns) : ILayoutElement
{
	private readonly Dictionary<GridCell, ILayoutElement> _cells = [];

	public Grid At(GridCell cell, ILayoutElement element)
	{
		_cells[cell] = element;
		return this;
	}

	public Layout Present()
	{
		var grid = BuildGrid();
		foreach (var (cell, node) in _cells)
			grid[CellId(cell)].Update(node.Present());
		return grid;
	}

	private Layout BuildGrid() => new Layout()
		.SplitRows(Enumerable
			.Range(0, rows)
			.Select(row => new Layout()
				.SplitColumns(Enumerable
					.Range(0, columns)
					.Select(column => new Layout(CellId(new GridCell(row, column))))
					.ToArray()))
			.ToArray());

	private static string CellId(GridCell cell) => $"{cell.Row}_{cell.Column}";
}
