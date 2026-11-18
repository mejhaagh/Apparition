using Apparition.Presentation.Plans;
using Apparition.Presentation.Tests.Mocking;
using Apparition.Presentation.Types;
using NUnit.Framework;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using static System.ConsoleKey;

namespace Apparition.Presentation.Tests.Plans;

[TestFixture]
internal sealed class CancellableTests
{
	[Test]
	public async Task CompletingPlanContinuesWithItsResult()
	{
		var runner = new PlanRunner();
		var cancellable = CreateCancellable(_ => Task.FromResult(42));

		var outcome = await runner.Run(cancellable, Observable.Never<ConsoleKeyInfo>(), Scheduler.Default);

		Assert.That(outcome, Is.EqualTo(Outcome<int>.Continue(42)));
	}

	[Test]
	public async Task PressingEscapeAbortsOncePlanStops()
	{
		var runner = new PlanRunner();
		var userInput = new Subject<ConsoleKeyInfo>();
		var cancellable = CreateCancellable(UntilCancelled);
		var run = runner.Run(cancellable, userInput, Scheduler.Default);

		userInput.OnNext(KeyPress(Escape));

		Assert.That(await run, Is.EqualTo(Outcome<int>.Abort));
	}

	[Test]
	public void CancellingIsPresentedUntilPlanStops()
	{
		var runner = new PlanRunner();
		var userInput = new Subject<ConsoleKeyInfo>();
		var cancellable = CreateCancellable(_ => new TaskCompletionSource<int>().Task);
		runner.Run(cancellable, userInput, Scheduler.Default);

		userInput.OnNext(KeyPress(Escape));

		Assert.That(() => runner.Output, Does.Contain("Cancelling").After(1000, 10));
	}

	[Test]
	public async Task PlanCompletingAfterCancellingStillAborts()
	{
		var runner = new PlanRunner();
		var userInput = new Subject<ConsoleKeyInfo>();
		var work = new TaskCompletionSource<int>();
		var cancellable = CreateCancellable(_ => work.Task);
		var run = runner.Run(cancellable, userInput, Scheduler.Default);

		userInput.OnNext(KeyPress(Escape));
		Assert.That(() => runner.Output, Does.Contain("Cancelling").After(1000, 10));
		work.SetResult(42);

		Assert.That(await run, Is.EqualTo(Outcome<int>.Abort));
	}

	[Test]
	public void FailureWithoutCancellingPropagates()
	{
		var runner = new PlanRunner();
		var cancellable = CreateCancellable(_ => Task.FromException<int>(new InvalidOperationException()));

		Assert.That(
			async () => await runner.Run(cancellable, Observable.Never<ConsoleKeyInfo>(), Scheduler.Default),
			Throws.InvalidOperationException);
	}

	private static Cancellable<int> CreateCancellable(Func<CancellationToken, Task<int>> work)
		=> new(cancellation => new TaskPlan<int>(work(cancellation)));

	private static async Task<int> UntilCancelled(CancellationToken cancellation)
	{
		await Task.Delay(Timeout.Infinite, cancellation);
		return 0;
	}

	private static ConsoleKeyInfo KeyPress(ConsoleKey key) => new('\0', key, shift: false, alt: false, control: false);
}
