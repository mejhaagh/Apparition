using Apparition.Mediation.Projection.Projectors;
using NUnit.Framework;
using Spectre.Console.Testing;

namespace Apparition.Mediation.Tests.Projection;

[TestFixture]
internal sealed class MenuProjectorTests
{
	[Test]
	public void AllItemsShownAsRows()
	{
		var projector = CreateProjector(1, 2, 3);

		var lines = Render(projector, 1);

		using (Assert.EnterMultipleScope())
		{
			Assert.That(lines, Has.Count.EqualTo(3));
			Assert.That(lines[0], Does.Contain("Item 1"));
			Assert.That(lines[1], Does.Contain("Item 2"));
			Assert.That(lines[2], Does.Contain("Item 3"));
		}
	}

	[Test]
	public void SelectedItemIsMarkedSelected()
	{
		var projector = CreateProjector(1, 2);

		var lines = Render(projector, 2);

		Assert.That(lines[1], Does.Contain("🖛").And.Contain("🖚"));
	}

	[Test]
	public void UnselectedItemIsNotMarkedSelected()
	{
		var projector = CreateProjector(1, 2);

		var lines = Render(projector, 2);

		Assert.That(lines[0], Does.Not.Contain("🖛").And.Not.Contain("🖚"));
	}

	private static MenuProjector<int> CreateProjector(params int[] options)
		=> new(options, value => $"Item {value}");

	private static IReadOnlyList<string> Render(MenuProjector<int> projector, int current)
	{
		var console = new TestConsole().Width(100);
		console.Write(projector.PresentUpdate(current));
		return console.Lines;
	}
}
