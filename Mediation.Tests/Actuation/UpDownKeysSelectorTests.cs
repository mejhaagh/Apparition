using NUnit.Framework;

namespace Apparition.Mediation.Tests.Actuation;

[TestFixture]
internal sealed class UpDownKeysSelectorTests
{
	/*
	 * the initial output contains only the first item in the collection
	 * pressing the down arrow key when not at the last item emits the next item in the collection
	 * pressing the up arrow key when not at the first item emits the previous item in the collection
	 * pressing the down arrow key while already at the last item produces no output events
	 * pressing the up arrow key while already at the first item produces no output events
	 * pressing enter completes the sequence without emitting an item
	 * pressing a key other than enter, up arrow, or down arrow produces no output events
	 * after moving to the next item and then back to the previous item, the emitted item matches the original first item
	 * moving through multiple items in sequence emits each item in the order visited
	 */
}
