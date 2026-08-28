using NUnit.Framework;

namespace Apparition.Presentation.Tests.Plans;

[TestFixture]
internal sealed class SequenceTests
{
	/*
	 * with exactly one step, the result equals the seed combined with that step's result via the accumulator
	 * with multiple steps, the result reflects folding the seed with each step's result in the order the steps were provided
	 * a step does not start running until the previous step has finished running
	 * the same display, user input source, and scheduler are passed through to every step in the sequence
	 */
}
