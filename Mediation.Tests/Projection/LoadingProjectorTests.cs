using Apparition.Mediation.Loading;
using Apparition.Mediation.Projection.Projectors;
using NUnit.Framework;
using Spectre.Console.Testing;

namespace Apparition.Mediation.Tests.Projection;

[TestFixture]
internal sealed class LoadingProjectorTests
{
	[Test]
	public void InitiallyBarIsEmpty()
	{
		var console = new TestConsole().Width(100);

		console.Write(CreateProjector().PresentInitial());

		Assert.That(console.Lines[1], Does.Contain(new string('─', 80)));
	}

	[Test]
	public void CurrentPhaseIsShown()
	{
		var second = Phase.Of("Aggregating");
		var progress = LoadingProgress
			.Start([Phase.Of("Simulating"), second])
			.Update(PhaseProgress.Of(second, 0, 1));

		var lines = Render(progress);

		Assert.That(lines[0], Does.StartWith("Aggregating"));
	}

	[Test]
	public void PhaseNameIsShownLiterally()
	{
		var progress = LoadingProgress.Start([Phase.Of("[red]")]);

		var lines = Render(progress);

		Assert.That(lines[0], Does.Contain("[red]"));
	}

	[Test]
	public void DonePartOfCurrentPhaseIsShown()
	{
		var phase = Phase.Of("Simulating");
		var progress = LoadingProgress
			.Start([phase])
			.Update(PhaseProgress.Of(phase, 3, 4));

		var lines = Render(progress);

		Assert.That(lines[0], Does.Contain("3 / 4"));
	}

	[Test]
	public void DonePartIsAlignedWithEndOfBar()
	{
		var phase = Phase.Of("Simulating");
		var progress = LoadingProgress
			.Start([phase])
			.Update(PhaseProgress.Of(phase, 3, 4));

		var lines = Render(progress);

		Assert.That(lines[0].TrimEnd(), Has.Length.EqualTo(lines[1].TrimEnd().Length));
	}

	[Test]
	public void BarIsFilledForProgressOfAllWork()
	{
		var second = Phase.Of("Aggregating");
		var progress = LoadingProgress
			.Start([Phase.Of("Simulating"), second])
			.Update(PhaseProgress.Of(second, 0, 1));

		var lines = Render(progress);

		Assert.That(lines[1], Does.Contain(new string('━', 40) + new string('─', 40)));
	}

	[Test]
	public void OddHalfCellIsShownAsTip()
	{
		var phase = Phase.Of("Simulating");
		var progress = LoadingProgress
			.Start([phase])
			.Update(PhaseProgress.Of(phase, 1, 160));

		var lines = Render(progress);

		Assert.That(lines[1], Does.Contain("╸" + new string('─', 79)));
	}

	private static IReadOnlyList<string> Render(LoadingProgress progress)
	{
		var console = new TestConsole().Width(100);
		console.Write(CreateProjector().PresentUpdate(progress));
		return console.Lines;
	}

	private static LoadingProjector CreateProjector() => new();
}
