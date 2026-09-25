using Apparition.Presentation.LayoutElements;
using Apparition.Presentation.Plans;
using Apparition.Presentation.Tests.Mocking;
using NUnit.Framework;
using Spectre.Console;
using System.Reactive.Subjects;
using static System.ConsoleKey;

namespace Apparition.Presentation.Tests.Plans;

[TestFixture]
internal sealed class AcknowledgementTests
{
	[Test]
	public void PressingEnterCompletes()
	{
		var runner = new PlanRunner();
		var acknowledgement = CreateAcknowledgement();
		var userInput = new Subject<ConsoleKeyInfo>();
		var run = runner.Run(acknowledgement, userInput);

		userInput.OnNext(KeyPress(Enter));

		Assert.That(run.Wait(TimeSpan.FromSeconds(1)), Is.True);
	}

	[Test]
	public void PressingOtherKeyDoesNotComplete()
	{
		var runner = new PlanRunner();
		var acknowledgement = CreateAcknowledgement();
		var userInput = new Subject<ConsoleKeyInfo>();
		var run = runner.Run(acknowledgement, userInput);

		userInput.OnNext(KeyPress(Spacebar));

		Assert.That(run.Wait(TimeSpan.FromMilliseconds(100)), Is.False);
	}

	[Test]
	public void LayoutIsPresentedWhileWaitingForEnter()
	{
		var runner = new PlanRunner();
		var acknowledgement = CreateAcknowledgement();
		var userInput = new Subject<ConsoleKeyInfo>();

		runner.Run(acknowledgement, userInput);

		Assert.That(runner.Output, Does.Contain("Message"));
	}

	private static Acknowledgement CreateAcknowledgement() => new(new Text("Message").ToCenteredLayout());

	private static ConsoleKeyInfo KeyPress(ConsoleKey key) => new('\0', key, shift: false, alt: false, control: false);
}
