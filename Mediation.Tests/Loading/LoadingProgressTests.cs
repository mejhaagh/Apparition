using Apparition.Mediation.Loading;
using NUnit.Framework;

namespace Apparition.Mediation.Tests.Loading;

[TestFixture]
internal sealed class LoadingProgressTests
{
	[Test]
	public void InitiallyNothingIsDone()
	{
		var progress = CreateProgress(Phase.Of("A"), Phase.Of("B"));

		Assert.That(progress.GetProgress(), Is.Zero);
	}

	[Test]
	public void ReportingCurrentPhaseCountsItsDonePart()
	{
		var first = Phase.Of("A");
		var progress = CreateProgress(first, Phase.Of("B"));

		var reported = progress.Update(PhaseProgress.Of(first, 1, 2));

		Assert.That(reported.GetProgress(), Is.EqualTo(0.25));
	}

	[Test]
	public void StartingLaterPhaseCountsEarlierPhasesComplete()
	{
		var last = Phase.Of("C");
		var progress = CreateProgress(Phase.Of("A"), Phase.Of("B"), last);

		var reported = progress.Update(PhaseProgress.Of(last, 0, 4));

		Assert.That(reported.GetProgress(), Is.EqualTo(2.0 / 3));
	}

	[Test]
	public void PhasesCountByWeight()
	{
		var second = Phase.Of("B");
		var progress = CreateProgress(Phase.Of("A", 3), second);

		var reported = progress.Update(PhaseProgress.Of(second, 0, 1));

		Assert.That(reported.GetProgress(), Is.EqualTo(0.75));
	}

	[Test]
	public void CompletingLastPhaseCompletesAllWork()
	{
		var last = Phase.Of("B");
		var progress = CreateProgress(Phase.Of("A"), last);

		var reported = progress.Update(PhaseProgress.Of(last, 3, 3));

		Assert.That(reported.GetProgress(), Is.EqualTo(1));
	}

	[Test]
	public void ReportOfEarlierPhaseIsIgnored()
	{
		var first = Phase.Of("A");
		var second = Phase.Of("B");
		var progress = CreateProgress(first, second);

		var reported = progress
			.Update(PhaseProgress.Of(second, 1, 2))
			.Update(PhaseProgress.Of(first, 1, 2));

		Assert.That(reported.GetProgress(), Is.EqualTo(0.75));
	}

	[Test]
	public void LessDoneReportOfCurrentPhaseIsIgnored()
	{
		var first = Phase.Of("A");
		var progress = CreateProgress(first, Phase.Of("B"));

		var reported = progress
			.Update(PhaseProgress.Of(first, 3, 4))
			.Update(PhaseProgress.Of(first, 1, 4));

		Assert.That(reported.GetProgress(), Is.EqualTo(0.375));
	}

	[Test]
	public void ReportOfUndeclaredPhaseIsIgnored()
	{
		var progress = CreateProgress(Phase.Of("A"), Phase.Of("B"));

		var reported = progress.Update(PhaseProgress.Of(Phase.Of("X"), 1, 1));

		Assert.That(reported.GetProgress(), Is.Zero);
	}

	private static LoadingProgress CreateProgress(params Phase[] phases) => LoadingProgress.Start(phases);
}
