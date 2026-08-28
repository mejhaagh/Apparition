using NUnit.Framework;

namespace Apparition.Presentation.Tests.LayoutElements;

[TestFixture]
internal sealed class GridTests
{
	/*
	 * presenting a grid produces a layout with the configured number of rows and columns
	 * placing an element at a given cell causes that element's presented content to appear at that cell in the resulting layout
	 * registering an element returns the same grid so registrations can be chained
	 * registering an element at a cell that already has one replaces the previously registered element at that cell
	 * cells with no registered element remain unpopulated in the resulting layout
	 */
}
