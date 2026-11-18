using Apparition.Mediation.Projection.Projectors;
using NUnit.Framework;
using Spectre.Console.Rendering;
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

	[Test]
	public void InitiallyAllItemsShownAsRows()
	{
		var projector = CreateProjector(1, 2, 3);

		var lines = Render(projector.PresentInitial());

		Assert.That(lines, Has.Count.EqualTo(3));
	}

	[Test]
	public void InitiallyNoItemIsMarkedSelected()
	{
		var projector = CreateProjector(1, 2);

		var lines = Render(projector.PresentInitial());

		Assert.That(lines, Has.None.Contain("🖛"));
	}

	private static MenuProjector<int> CreateProjector(params int[] options)
		=> new(options, value => $"Item {value}");

	private static IReadOnlyList<string> Render(MenuProjector<int> projector, int current)
		=> Render(projector.PresentUpdate(current));

	private static IReadOnlyList<string> Render(IRenderable presentation)
	{
		var console = new TestConsole().Width(100);
		console.Write(presentation);
		return console.Lines;
	}
}
