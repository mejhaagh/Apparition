using NUnit.Framework;

namespace Apparition.Mediation.Tests.Projection;

[TestFixture]
internal sealed class MenuProjectorTests
{
	/*
	 * presenting an update renders exactly one row per option, in the order the options were given
	 * the row matching the current value is visually marked as selected
	 * rows not matching the current value are rendered without the selection marking
	 * an option equal in value to the current selection is marked as selected even when it is a distinct object instance
	 * option names containing markup-special characters are displayed literally rather than interpreted as formatting instructions
	 */
}
