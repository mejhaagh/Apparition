using Apparition.Mediation.Forms;
using Apparition.Mediation.Forms.Fields;
using NUnit.Framework;

namespace Apparition.Mediation.Tests.Forms;

[TestFixture]
internal sealed class FormStateTests
{
	[Test]
	public void FieldsStartEmpty()
	{
		var field = new FreeText();
		var state = CreateState(field);

		Assert.That(state.Collect().Read(field), Is.Empty);
	}

	[Test]
	public void TypingInitiallyEditsFirstField()
	{
		var first = new FreeText();
		var state = CreateState(first, new FreeText());

		var typed = state.Type('x');

		Assert.That(typed.Collect().Read(first), Is.EqualTo("x"));
	}

	[Test]
	public void MovingDownSelectsNextField()
	{
		var second = new FreeText();
		var state = CreateState(new FreeText(), second);

		var typed = state.MoveDown().Type('x');

		Assert.That(typed.Collect().Read(second), Is.EqualTo("x"));
	}

	[Test]
	public void MovingUpSelectsPreviousField()
	{
		var first = new FreeText();
		var state = CreateState(first, new FreeText());

		var typed = state.MoveDown().MoveUp().Type('x');

		Assert.That(typed.Collect().Read(first), Is.EqualTo("x"));
	}

	[Test]
	public void MovingUpFromFirstFieldKeepsItSelected()
	{
		var first = new FreeText();
		var state = CreateState(first, new FreeText());

		var typed = state.MoveUp().Type('x');

		Assert.That(typed.Collect().Read(first), Is.EqualTo("x"));
	}

	[Test]
	public void MovingDownFromLastFieldSelectsSubmit()
	{
		var field = new FreeText();
		var state = CreateState(field);

		var typed = state.MoveDown().Type('x');

		Assert.That(typed.Collect().Read(field), Is.Empty);
	}

	[Test]
	public void MovingDownFromSubmitKeepsSubmitSelected()
	{
		var last = new FreeText();
		var state = CreateState(new FreeText(), last);

		var typed = state.MoveDown().MoveDown().MoveDown().MoveUp().Type('x');

		Assert.That(typed.Collect().Read(last), Is.EqualTo("x"));
	}

	[Test]
	public void TypingAppendsToText()
	{
		var field = new FreeText();
		var state = CreateState(field);

		var typed = state.Type('a').Type('b');

		Assert.That(typed.Collect().Read(field), Is.EqualTo("ab"));
	}

	[Test]
	public void TypingCharacterTheFieldRejectsKeepsText()
	{
		var field = new Integer();
		var state = CreateState(field);

		var typed = state.Type('4').Type('x');

		Assert.That(typed.Collect().Read(field), Is.EqualTo(4));
	}

	[Test]
	public void BackspaceRemovesLastCharacter()
	{
		var field = new FreeText();
		var state = CreateState(field);

		var erased = state.Type('a').Type('b').Backspace();

		Assert.That(erased.Collect().Read(field), Is.EqualTo("a"));
	}

	[Test]
	public void BackspaceOnEmptyFieldKeepsItEmpty()
	{
		var field = new FreeText();
		var state = CreateState(field);

		var erased = state.Backspace();

		Assert.That(erased.Collect().Read(field), Is.Empty);
	}

	[Test]
	public void SubmitIsPossibleWhenEveryFieldCanBeParsed()
	{
		var state = CreateState(new FreeText(), new Integer());

		var filled = state.MoveDown().Type('1');

		Assert.That(filled.CanSubmit(), Is.True);
	}

	[Test]
	public void SubmitIsNotPossibleWhenAFieldCannotBeParsed()
	{
		var state = CreateState(new Integer());

		var filled = state.Type('-');

		Assert.That(filled.CanSubmit(), Is.False);
	}

	private static FormState CreateState(params IField[] fields)
		=> FormState.Start([.. fields.Select(field => new FormEntry(field, string.Empty))]);
}
