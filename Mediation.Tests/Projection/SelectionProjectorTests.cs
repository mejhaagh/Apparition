using NUnit.Framework;

namespace Apparition.Mediation.Tests.Projection;

[TestFixture]
internal sealed class SelectionProjectorTests
{
	/*
	 * presenting the initial state produces no visible content
	 * presenting an update renders one row for every item, in the order given at construction
	 * the row for the item matching the current selection is visually marked as selected
	 * rows for items other than the current selection are rendered without the selection marking
	 * an item equal in value to the current selection is marked as selected even when it is a distinct object instance
	 * the rendered output is titled with the selection title provided at construction
	 */
}
