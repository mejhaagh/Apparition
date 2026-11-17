using Apparition.Mediation.Forms;
using Apparition.Mediation.Forms.Fields;
using NUnit.Framework;

namespace Apparition.Mediation.Tests.Forms.Fields;

[TestFixture]
internal sealed class ChoiceTests
{
	[Test]
	public void TypingLowerCaseLetterGivesItsUpperCaseKey()
	{
		var field = CreateField();

		Assert.That(field.InsertBefore(new FieldText("", 0), 'a'), Is.EqualTo(new FieldText("A", 0)));
	}

	[Test]
	public void TypingLetterReplacesTheCurrentKey()
	{
		var field = CreateField();

		Assert.That(field.InsertBefore(new FieldText("A", 0), 'B'), Is.EqualTo(new FieldText("B", 0)));
	}

	[Test]
	public void OverwritingReplacesTheCurrentKey()
	{
		var field = CreateField();

		Assert.That(field.InsertAt(new FieldText("A", 0), 'b'), Is.EqualTo(new FieldText("B", 0)));
	}

	[Test]
	public void ErasingBeforeTheKeyClearsIt()
	{
		var field = CreateField();

		Assert.That(field.Erase("A", -1), Is.EqualTo(new FieldText("", 0)));
	}

	[Test]
	public void PlacingTheCaretAfterTheKeyPutsItOnTheKey()
	{
		var field = CreateField();

		Assert.That(field.PlaceCaret(new FieldText("A", 1)), Is.EqualTo(new FieldText("A", 0)));
	}

	[TestCase("")]
	[TestCase("A")]
	public void EmptyTextOrKeyIsAccepted(string text)
	{
		var field = CreateField();

		Assert.That(field.Accepts(text), Is.True);
	}

	[Test]
	public void LetterThatIsNoKeyIsRejected()
	{
		var field = CreateField();

		Assert.That(field.Accepts("C"), Is.False);
	}

	[Test]
	public void EmptyTextCannotBeParsed()
	{
		var field = CreateField();

		Assert.That(field.TryParse("", out _), Is.False);
	}

	[Test]
	public void KeyParsesAsItsOption()
	{
		var field = CreateField();

		field.TryParse("B", out int value);

		Assert.That(value, Is.EqualTo(2));
	}

	[Test]
	public void OptionFormatsAsItsKey()
	{
		var field = CreateField();

		Assert.That(field.Format(2), Is.EqualTo("B"));
	}

	[Test]
	public void FormattingValueThatIsNoOptionThrows()
	{
		var field = CreateField();

		Assert.That(() => field.Format(3), Throws.ArgumentException);
	}

	private static IField<int> CreateField() => new Choice<int>(new Dictionary<char, int> { ['A'] = 1, ['B'] = 2 });
}
