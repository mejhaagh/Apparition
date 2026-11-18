using Apparition.Mediation.Loading;
using Apparition.Mediation.Projection.Projectors;
using Apparition.Presentation.LayoutElements;
using Apparition.Presentation.Plans;
using Apparition.Presentation.Tests.Mocking;
using Apparition.Presentation.Types;
using NUnit.Framework;
using Spectre.Console;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using static System.ConsoleKey;

namespace Apparition.Presentation.Tests.Plans;

[TestFixture]
internal sealed class LoadingStepTests
{
	private static readonly Phase Simulating = Phase.Of("Simulating");
	private static readonly Phase Aggregating = Phase.Of("Aggregating");

	[Test]
	public async Task SucceedingWorkContinuesWithItsResult()
	{
		var runner = new PlanRunner();
		var step = CreateStep(Task.FromResult(42));

		var outcome = await runner.Run(step, Observable.Never<ConsoleKeyInfo>(), Scheduler.Default);

		Assert.That(outcome, Is.EqualTo(Outcome<int>.Continue(42)));
	}

	[Test]
	public void ReportedProgressIsPresented()
	{
		var runner = new PlanRunner();
		var progress = new Subject<PhaseProgress>();
		var step = CreateStep(progress, new TaskCompletionSource<int>().Task);

		runner.Run(step, Observable.Never<ConsoleKeyInfo>(), Scheduler.Default);
		progress.OnNext(PhaseProgress.Of(Aggregating, 3, 4));

		Assert.That(() => runner.Output, Does.Contain("Aggregating").After(1000, 10));
	}

	[Test]
	public async Task FailingToReportProgressStillContinuesWithResult()
	{
		var runner = new PlanRunner();
		var step = CreateStep(Observable.Throw<PhaseProgress>(new InvalidOperationException()), Task.FromResult(42));

		var outcome = await runner.Run(step, Observable.Never<ConsoleKeyInfo>(), Scheduler.Default);

		Assert.That(outcome, Is.EqualTo(Outcome<int>.Continue(42)));
	}

	[Test]
	public void FailureIsPresented()
	{
		var runner = new PlanRunner();
		var step = CreateStep(Task.FromException<int>(new InvalidOperationException("Simulation diverged")));

		runner.Run(step, Observable.Never<ConsoleKeyInfo>(), Scheduler.Default);

		Assert.That(() => runner.Output, Does.Contain("Simulation diverged").After(1000, 10));
	}

	[Test]
	public void FailingWorkWaitsForEnter()
	{
		var runner = new PlanRunner();
		var step = CreateStep(Task.FromException<int>(new InvalidOperationException()));

		var run = runner.Run(step, Observable.Never<ConsoleKeyInfo>(), Scheduler.Default);

		Assert.That(run.Wait(TimeSpan.FromMilliseconds(100)), Is.False);
	}

	[Test]
	public async Task FailingWorkAbortsOnceEnterIsPressed()
	{
		var runner = new PlanRunner();
		var step = CreateStep(Task.FromException<int>(new InvalidOperationException()));

		var outcome = await runner.Run(step, Observable.Return(KeyPress(Enter)).Delay(TimeSpan.FromMilliseconds(50)), Scheduler.Default);

		Assert.That(outcome, Is.EqualTo(Outcome<int>.Abort));
	}

	private static LoadingStep<int> CreateStep(Task<int> work) => CreateStep(Observable.Never<PhaseProgress>(), work);

	private static LoadingStep<int> CreateStep(IObservable<PhaseProgress> progress, Task<int> work)
	{
		var widget = new Widget<LoadingProgress>(new LoadingProjector());
		return new LoadingStep<int>(widget, widget, work, progress, LoadingProgress.Start([Simulating, Aggregating]));
	}

	private static ConsoleKeyInfo KeyPress(ConsoleKey key) => new('\0', key, shift: false, alt: false, control: false);
}
