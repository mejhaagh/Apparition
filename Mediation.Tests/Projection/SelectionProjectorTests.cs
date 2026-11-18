using Apparition.Mediation.Projection.Projectors;
using NUnit.Framework;
using Spectre.Console.Rendering;
using Spectre.Console.Testing;

namespace Apparition.Mediation.Tests.Projection;

[TestFixture]
internal sealed class SelectionProjectorTests
{
	[Test]
	public void AllItemsShownAsRowsInOrder()
	{
		var projector = CreateProjector("Selection", 1, 2, 3);

		var lines = Render(projector.PresentUpdate(1));

		var rowOrder = new[] { "#1", "#2", "#3" }.Select(label => RowIndexOf(lines, label));
		Assert.That(rowOrder, Is.Ordered);
	}

	[Test]
	public void SelectedItemIsMarkedSelected()
	{
		var projector = CreateProjector("Selection", 1, 2);

		var lines = Render(projector.PresentUpdate(2));

		Assert.That(lines.Single(line => line.Contains("#2")), Does.Contain(">"));
	}

	[Test]
	public void UnselectedItemIsNotMarkedSelected()
	{
		var projector = CreateProjector("Selection", 1, 2);

		var lines = Render(projector.PresentUpdate(2));

		Assert.That(lines.Single(line => line.Contains("#1")), Does.Not.Contain(">"));
	}

	[Test]
	public void RenderedOutputIsTitledWithSelectionTitle()
	{
		var projector = CreateProjector("Colors", 1, 2);

		var lines = Render(projector.PresentUpdate(1));

		Assert.That(lines, Has.Some.Contains("Colors"));
	}

	[Test]
	public void InitiallyAllItemsShownAsRowsInOrder()
	{
		var projector = CreateProjector("Selection", 1, 2, 3);

		var lines = Render(projector.PresentInitial());

		var rowOrder = new[] { "#1", "#2", "#3" }.Select(label => RowIndexOf(lines, label));
		Assert.That(rowOrder, Is.Ordered);
	}

	[Test]
	public void InitiallyNoItemIsMarkedSelected()
	{
		var projector = CreateProjector("Selection", 1, 2);

		var lines = Render(projector.PresentInitial());

		Assert.That(lines, Has.None.Contain(">"));
	}

	private static TestSelectionProjector CreateProjector(string selectionTitle, params int[] items)
		=> new(selectionTitle, items);

	private static IReadOnlyList<string> Render(IRenderable renderable)
	{
		var console = new TestConsole().Width(100);
		console.Write(renderable);
		return console.Lines;
	}

	private static int RowIndexOf(IReadOnlyList<string> lines, string label)
		=> lines.Select((line, index) => (line, index)).First(entry => entry.line.Contains(label)).index;

	private sealed class TestSelectionProjector(string selectionTitle, IReadOnlyList<int> items)
		: SelectionProjector<int>(selectionTitle, items)
	{
		public override string LabelFor(int item) => $"#{item}";
	}
}
