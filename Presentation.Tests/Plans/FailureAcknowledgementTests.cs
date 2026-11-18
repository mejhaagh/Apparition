using Apparition.Presentation.Plans;
using Apparition.Presentation.Tests.Mocking;
using Apparition.Presentation.Types;
using NUnit.Framework;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using static System.ConsoleKey;

namespace Apparition.Presentation.Tests.Plans;

[TestFixture]
internal sealed class FailureAcknowledgementTests
{
	[Test]
	public async Task OutcomeOfPlanIsPassedOn()
	{
		var runner = new PlanRunner();
		var acknowledgement = CreateAcknowledgement(Task.FromResult(Outcome<int>.Continue(42)));

		var outcome = await runner.Run(acknowledgement);

		Assert.That(outcome, Is.EqualTo(Outcome<int>.Continue(42)));
	}

	[Test]
	public void FailureIsPresented()
	{
		var runner = new PlanRunner();
		var acknowledgement = CreateAcknowledgement(Failing("Simulation diverged"));

		runner.Run(acknowledgement, Observable.Never<ConsoleKeyInfo>());

		Assert.That(runner.Output, Does.Contain("Simulation diverged"));
	}

	[Test]
	public void FailureWaitsForEnter()
	{
		var runner = new PlanRunner();
		var acknowledgement = CreateAcknowledgement(Failing("Simulation diverged"));

		var run = runner.Run(acknowledgement, Observable.Never<ConsoleKeyInfo>());

		Assert.That(run.Wait(TimeSpan.FromMilliseconds(100)), Is.False);
	}

	[Test]
	public async Task FailureAbortsOnceEnterIsPressed()
	{
		var runner = new PlanRunner();
		var userInput = new Subject<ConsoleKeyInfo>();
		var acknowledgement = CreateAcknowledgement(Failing("Simulation diverged"));
		var run = runner.Run(acknowledgement, userInput);

		userInput.OnNext(KeyPress(Enter));

		Assert.That(await run, Is.EqualTo(Outcome<int>.Abort));
	}

	private static FailureAcknowledgement<int> CreateAcknowledgement(Task<Outcome<int>> outcome)
		=> new(new TaskPlan<Outcome<int>>(outcome));

	private static Task<Outcome<int>> Failing(string message)
		=> Task.FromException<Outcome<int>>(new InvalidOperationException(message));

	private static ConsoleKeyInfo KeyPress(ConsoleKey key) => new('\0', key, shift: false, alt: false, control: false);
}
