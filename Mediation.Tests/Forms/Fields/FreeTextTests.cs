using Apparition.Mediation.Forms;
using Apparition.Mediation.Forms.Fields;
using NUnit.Framework;

namespace Apparition.Mediation.Tests.Forms.Fields;

[TestFixture]
internal sealed class FreeTextTests
{
	[TestCase("")]
	[TestCase("a b!")]
	public void AnyTextIsAccepted(string text)
	{
		var field = CreateField();

		Assert.That(field.Accepts(text), Is.True);
	}

	[Test]
	public void EmptyTextCanBeParsed()
	{
		var field = CreateField();

		Assert.That(field.TryParse(string.Empty, out _), Is.True);
	}

	[Test]
	public void TextParsesUnchanged()
	{
		var field = CreateField();

		field.TryParse("Bob", out string value);

		Assert.That(value, Is.EqualTo("Bob"));
	}

	[Test]
	public void TextFormatsUnchanged()
	{
		var field = CreateField();

		Assert.That(field.Format("Bob"), Is.EqualTo("Bob"));
	}

	[Test]
	public void TypingInsertsTheCharacterAtTheCaret()
	{
		var field = CreateField();

		Assert.That(field.InsertBefore(new FieldText("ac", 1), 'b'), Is.EqualTo(new FieldText("abc", 2)));
	}

	[Test]
	public void OverwritingReplacesTheCharacterAtTheCaret()
	{
		var field = CreateField();

		Assert.That(field.InsertAt(new FieldText("abc", 1), 'x'), Is.EqualTo(new FieldText("axc", 2)));
	}

	[Test]
	public void OverwritingAtTheEndAppends()
	{
		var field = CreateField();

		Assert.That(field.InsertAt(new FieldText("ab", 2), 'c'), Is.EqualTo(new FieldText("abc", 3)));
	}

	[Test]
	public void ErasingRemovesTheCharacterAtTheIndexAndPutsTheCaretThere()
	{
		var field = CreateField();

		Assert.That(field.Erase("abc", 1), Is.EqualTo(new FieldText("ac", 1)));
	}

	[Test]
	public void ErasingBeforeTheStartKeepsTheTextWithTheCaretAtTheStart()
	{
		var field = CreateField();

		Assert.That(field.Erase("abc", -1), Is.EqualTo(new FieldText("abc", 0)));
	}

	[Test]
	public void ErasingAtTheEndKeepsTheTextWithTheCaretAtTheEnd()
	{
		var field = CreateField();

		Assert.That(field.Erase("abc", 3), Is.EqualTo(new FieldText("abc", 3)));
	}

	[Test]
	public void PlacingTheCaretBeyondTheEndPutsItAtTheEnd()
	{
		var field = CreateField();

		Assert.That(field.PlaceCaret(new FieldText("abc", 5)), Is.EqualTo(new FieldText("abc", 3)));
	}

	private static IField<string> CreateField() => new FreeText();
}
