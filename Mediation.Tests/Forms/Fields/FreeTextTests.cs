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

		Assert.That(field.Edit(new FieldText("ac", 1), 'b'), Is.EqualTo(new FieldText("abc", 2)));
	}

	private static IField<string> CreateField() => new FreeText();
}
