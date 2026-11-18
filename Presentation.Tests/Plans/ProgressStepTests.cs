using Apparition.Mediation.Loading;
using Apparition.Mediation.Projection.Projectors;
using Apparition.Presentation.Plans;
using Apparition.Presentation.Tests.Mocking;
using NUnit.Framework;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;

namespace Apparition.Presentation.Tests.Plans;

[TestFixture]
internal sealed class ProgressStepTests
{
	private static readonly Phase Simulating = Phase.Of("Simulating");
	private static readonly Phase Aggregating = Phase.Of("Aggregating");

	[Test]
	public async Task CompletesWithResultOfWork()
	{
		var runner = new PlanRunner();
		var step = CreateStep(Observable.Never<PhaseProgress>(), Task.FromResult(42));

		int result = await runner.Run(step, Observable.Never<ConsoleKeyInfo>(), Scheduler.Default);

		Assert.That(result, Is.EqualTo(42));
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
	public void ProgressReportedAsWorkStartsIsPresented()
	{
		var runner = new PlanRunner();
		var progress = new Subject<PhaseProgress>();
		var step = CreateStep(progress, () =>
		{
			progress.OnNext(PhaseProgress.Of(Aggregating, 3, 4));
			return new TaskCompletionSource<int>().Task;
		});

		runner.Run(step, Observable.Never<ConsoleKeyInfo>(), Scheduler.Default);

		Assert.That(() => runner.Output, Does.Contain("Aggregating").After(1000, 10));
	}

	[Test]
	public void FailureToReportProgressPropagates()
	{
		var runner = new PlanRunner();
		var step = CreateStep(
			Observable.Throw<PhaseProgress>(new InvalidOperationException()),
			new TaskCompletionSource<int>().Task);

		Assert.That(
			async () => await runner.Run(step, Observable.Never<ConsoleKeyInfo>(), Scheduler.Default),
			Throws.InvalidOperationException);
	}

	[Test]
	public void FailureOfWorkPropagates()
	{
		var runner = new PlanRunner();
		var step = CreateStep(Observable.Never<PhaseProgress>(), Task.FromException<int>(new InvalidOperationException()));

		Assert.That(
			async () => await runner.Run(step, Observable.Never<ConsoleKeyInfo>(), Scheduler.Default),
			Throws.InvalidOperationException);
	}

	private static ProgressStep<int> CreateStep(IObservable<PhaseProgress> progress, Task<int> work)
		=> CreateStep(progress, () => work);

	private static ProgressStep<int> CreateStep(IObservable<PhaseProgress> progress, Func<Task<int>> startWork)
	{
		var widget = new Widget<LoadingProgress>(new LoadingProjector());
		return new ProgressStep<int>(widget, widget, startWork, progress, LoadingProgress.Start([Simulating, Aggregating]));
	}
}
