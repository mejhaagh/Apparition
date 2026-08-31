using Apparition.Mediation.Actuation.Actuators;
using Apparition.Mediation.Types;
using NUnit.Framework;
using static System.ConsoleKey;

namespace Apparition.Mediation.Tests.Actuation;

[TestFixture]
internal sealed class UpDownKeysSelectorTests
{
	[Test]
	public void InitialOutputContainsOnlyFirstItem()
	{
		var selector = CreateSelector(1, 2, 3);

		Assert.That(selector.InitialOutput(), Is.EqualTo([1]));
	}

	[Test]
	public async Task DownArrowWhenNotAtLastItemEmitsNextItem()
	{
		var selector = CreateSelector(1, 2, 3);

		var events = await selector.Handle(KeyPress(DownArrow));

		Assert.That(events, Is.EqualTo(new InputEvent[] { new InputEvent.Emit<int>(2) }));
	}

	[Test]
	public async Task UpArrowWhenNotAtFirstItemEmitsPreviousItem()
	{
		var selector = CreateSelector(1, 2, 3);
		await selector.Handle(KeyPress(DownArrow));
		await selector.Handle(KeyPress(DownArrow));

		var events = await selector.Handle(KeyPress(UpArrow));

		Assert.That(events, Is.EqualTo(new InputEvent[] { new InputEvent.Emit<int>(2) }));
	}

	[Test]
	public async Task DownArrowAtLastItemProducesNoOutput()
	{
		var selector = CreateSelector(1, 2);
		await selector.Handle(KeyPress(DownArrow));

		var events = await selector.Handle(KeyPress(DownArrow));

		Assert.That(events, Is.Empty);
	}

	[Test]
	public async Task UpArrowAtFirstItemProducesNoOutput()
	{
		var selector = CreateSelector(1, 2);

		var events = await selector.Handle(KeyPress(UpArrow));

		Assert.That(events, Is.Empty);
	}

	[Test]
	public async Task EnterCompletesSequence()
	{
		var selector = CreateSelector(1, 2);

		var events = await selector.Handle(KeyPress(Enter));

		Assert.That(events, Is.EqualTo(new InputEvent[] { new InputEvent.Complete() }));
	}

	[Test]
	public async Task OtherKeyProducesNoOutput()
	{
		var selector = CreateSelector(1, 2);

		var events = await selector.Handle(KeyPress(Spacebar));

		Assert.That(events, Is.Empty);
	}

	private static UpDownKeysSelector<int> CreateSelector(params int[] items) => new(items);

	private static ConsoleKeyInfo KeyPress(ConsoleKey key) => new('\0', key, shift: false, alt: false, control: false);
}
