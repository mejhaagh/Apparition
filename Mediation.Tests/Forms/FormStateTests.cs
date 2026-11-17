using System.Globalization;
using Apparition.Mediation.Forms;
using Apparition.Mediation.Forms.Fields;
using NUnit.Framework;

namespace Apparition.Mediation.Tests.Forms;

[TestFixture]
internal sealed class FormStateTests
{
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
		var field = new Integer(CultureInfo.InvariantCulture);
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
	public void BackspaceErasesTheCharacterBeforeTheCaret()
	{
		var field = new FreeText();
		var state = CreateState(field);

		var erased = state.Type('a').Type('b').Type('c').MoveLeft().Backspace();

		Assert.That(erased.Collect().Read(field), Is.EqualTo("ac"));
	}

	[Test]
	public void BackspaceAtTheStartKeepsText()
	{
		var field = new FreeText();
		var state = CreateState(field);

		var erased = state.Type('a').MoveHome().Backspace();

		Assert.That(erased.Collect().Read(field), Is.EqualTo("a"));
	}

	[Test]
	public void TypingWhileOverwritingReplacesTheCharacterAtTheCaret()
	{
		var field = new FreeText();
		var state = CreateState(field);

		var typed = state.Type('a').Type('b').MoveHome().ToggleOverwrite().Type('x');

		Assert.That(typed.Collect().Read(field), Is.EqualTo("xb"));
	}

	[Test]
	public void TogglingOverwriteTwiceInsertsAgain()
	{
		var field = new FreeText();
		var state = CreateState(field);

		var typed = state.Type('a').Type('b').MoveHome().ToggleOverwrite().ToggleOverwrite().Type('x');

		Assert.That(typed.Collect().Read(field), Is.EqualTo("xab"));
	}

	[Test]
	public void OverwritingStaysOnWhenAnotherFieldIsSelected()
	{
		var second = new FreeText();
		var state = CreateState(new FreeText(), second);

		var typed = state.ToggleOverwrite().MoveDown().Type('a').Type('b').MoveHome().Type('x');

		Assert.That(typed.Collect().Read(second), Is.EqualTo("xb"));
	}

	[Test]
	public void DeleteErasesTheCharacterAtTheCaret()
	{
		var field = new FreeText();
		var state = CreateState(field);

		var erased = state.Type('a').Type('b').Type('c').MoveHome().MoveRight().Delete();

		Assert.That(erased.Collect().Read(field), Is.EqualTo("ac"));
	}

	[Test]
	public void DeleteAtTheEndReturnsSameState()
	{
		var state = CreateState(new FreeText()).Type('a');

		Assert.That(state.Delete(), Is.SameAs(state));
	}

	[Test]
	public void MovingLeftTypesBeforeTheLastCharacter()
	{
		var field = new FreeText();
		var state = CreateState(field);

		var typed = state.Type('a').Type('b').MoveLeft().Type('x');

		Assert.That(typed.Collect().Read(field), Is.EqualTo("axb"));
	}

	[Test]
	public void MovingLeftAtTheStartReturnsSameState()
	{
		var state = CreateState(new FreeText()).Type('a').MoveHome();

		Assert.That(state.MoveLeft(), Is.SameAs(state));
	}

	[Test]
	public void MovingRightTypesAfterTheNextCharacter()
	{
		var field = new FreeText();
		var state = CreateState(field);

		var typed = state.Type('a').Type('b').MoveHome().MoveRight().Type('x');

		Assert.That(typed.Collect().Read(field), Is.EqualTo("axb"));
	}

	[Test]
	public void MovingRightAtTheEndReturnsSameState()
	{
		var state = CreateState(new FreeText()).Type('a');

		Assert.That(state.MoveRight(), Is.SameAs(state));
	}

	[Test]
	public void MovingHomeTypesAtTheStart()
	{
		var field = new FreeText();
		var state = CreateState(field);

		var typed = state.Type('a').Type('b').MoveHome().Type('x');

		Assert.That(typed.Collect().Read(field), Is.EqualTo("xab"));
	}

	[Test]
	public void MovingEndTypesAtTheEnd()
	{
		var field = new FreeText();
		var state = CreateState(field);

		var typed = state.Type('a').Type('b').MoveHome().MoveEnd().Type('x');

		Assert.That(typed.Collect().Read(field), Is.EqualTo("abx"));
	}

	[Test]
	public void SelectingFieldPutsTheCaretAtTheEndOfItsText()
	{
		var first = new FreeText();
		var state = CreateState(first, new FreeText());

		var typed = state.Type('a').Type('b').MoveHome().MoveDown().MoveUp().Type('x');

		Assert.That(typed.Collect().Read(first), Is.EqualTo("abx"));
	}

	private static FormState CreateState(params IField[] fields)
		=> FormState.Start([.. fields.Select(field => FormEntry.Of("Title", field))]);
}
