using Apparition.Mediation.Forms;
using Apparition.Mediation.Forms.Fields;
using NUnit.Framework;

namespace Apparition.Mediation.Tests.Forms.Fields;

[TestFixture]
internal sealed class IntegerTests
{
	[TestCase("")]
	[TestCase("-")]
	[TestCase("123")]
	[TestCase("-123")]
	public void PartialOrWholeNumberIsAccepted(string text)
	{
		var field = CreateField();

		Assert.That(field.Accepts(text), Is.True);
	}

	[TestCase("1a")]
	[TestCase("1-")]
	[TestCase("--")]
	[TestCase("+")]
	[TestCase(" ")]
	public void NonDigitsAreRejected(string text)
	{
		var field = CreateField();

		Assert.That(field.Accepts(text), Is.False);
	}

	[TestCase("2147483648")]
	[TestCase("-2147483649")]
	public void NumberOutsideIntRangeIsRejected(string text)
	{
		var field = CreateField();

		Assert.That(field.Accepts(text), Is.False);
	}

	[TestCase("")]
	[TestCase("-")]
	public void TextWithoutDigitsCannotBeParsed(string text)
	{
		var field = CreateField();

		Assert.That(field.TryParse(text, out _), Is.False);
	}

	[Test]
	public void TextWithDigitsCanBeParsed()
	{
		var field = CreateField();

		Assert.That(field.TryParse("-7", out _), Is.True);
	}

	[Test]
	public void DigitsParseAsInt()
	{
		var field = CreateField();

		field.TryParse("-42", out int value);

		Assert.That(value, Is.EqualTo(-42));
	}

	[Test]
	public void NegativeNumberFormatsAsDigitsWithLeadingMinus()
	{
		var field = CreateField();

		Assert.That(field.Format(-12), Is.EqualTo("-12"));
	}

	private static IField<int> CreateField() => new Integer();
}
