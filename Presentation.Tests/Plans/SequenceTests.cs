using Apparition.Presentation.Plans;
using Apparition.Presentation.Tests.Mocking;
using NUnit.Framework;

namespace Apparition.Presentation.Tests.Plans;

[TestFixture]
internal sealed class SequenceTests
{
	[Test]
	public async Task SingleStepResultCombinesSeedWithStepResultViaAccumulator()
	{
		var runner = new PlanRunner();
		var sequence = CreateSequence([MockedPlan<int>.Completed(5)], seed: 10);

		int result = await runner.Run(sequence);

		Assert.That(result, Is.EqualTo(15));
	}

	[Test]
	public async Task MultipleStepsFoldSeedWithEachStepResultInOrderProvided()
	{
		var runner = new PlanRunner();
		var sequence = new Sequence<string, string>(
		[
			MockedPlan<string>.Completed("A"),
			MockedPlan<string>.Completed("B"),
			MockedPlan<string>.Completed("C")
		], "S", (acc, item) => acc + item);

		string result = await runner.Run(sequence);

		Assert.That(result, Is.EqualTo("SABC"));
	}

	[Test]
	public async Task StepDoesNotStartUntilPreviousStepFinishes()
	{
		var runner = new PlanRunner();
		var first = new MockedPlan<int>(1);
		var second = new MockedPlan<int>(2);
		var sequence = CreateSequence([first, second], seed: 0);
		var run = runner.Run(sequence);

		Assert.That(second.Started, Is.False);

		first.Complete();
		second.Complete();
		await run;
	}

	[Test]
	[CancelAfter(100)]
	public async Task StepStartsAfterPreviousStepFinishes(CancellationToken cancellationToken)
	{
		var runner = new PlanRunner();
		var first = new MockedPlan<int>(1);
		var second = new MockedPlan<int>(2);
		var sequence = CreateSequence([first, second], seed: 0);
		var run = runner.Run(sequence);
		first.Complete();

		while (!second.Started)
			cancellationToken.ThrowIfCancellationRequested();

		second.Complete();
		await run;
	}

	[Test]
	public async Task SameDisplayUserInputAndSchedulerPassedToEveryStep()
	{
		var runner = new PlanRunner();
		var first = MockedPlan<int>.Completed(1);
		var second = MockedPlan<int>.Completed(2);
		var sequence = CreateSequence([first, second], seed: 0);

		await runner.Run(sequence);

		using (Assert.EnterMultipleScope())
		{
			Assert.That(first.ReceivedUserInput, Is.SameAs(second.ReceivedUserInput));
			Assert.That(first.ReceivedScheduler, Is.SameAs(second.ReceivedScheduler));
		}
	}

	private static Sequence<int, int> CreateSequence(IReadOnlyList<IPlan<int>> steps, int seed)
		=> new(steps, seed, (acc, item) => acc + item);
}