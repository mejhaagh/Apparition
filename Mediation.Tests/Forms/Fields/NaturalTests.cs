using Apparition.Mediation.Forms;
using Apparition.Mediation.Forms.Fields;
using NUnit.Framework;

namespace Apparition.Mediation.Tests.Forms.Fields;

[TestFixture]
internal sealed class NaturalTests
{
	[TestCase("")]
	[TestCase("0")]
	[TestCase("123")]
	public void EmptyOrDigitsAreAccepted(string text)
	{
		var field = CreateField();

		Assert.That(field.Accepts(text), Is.True);
	}

	[TestCase("-")]
	[TestCase("-1")]
	public void MinusSignIsRejected(string text)
	{
		var field = CreateField();

		Assert.That(field.Accepts(text), Is.False);
	}

	[TestCase("1a")]
	[TestCase("+")]
	[TestCase(" ")]
	public void NonDigitsAreRejected(string text)
	{
		var field = CreateField();

		Assert.That(field.Accepts(text), Is.False);
	}

	[Test]
	public void NumberAboveIntRangeIsRejected()
	{
		var field = CreateField();

		Assert.That(field.Accepts("2147483648"), Is.False);
	}

	[Test]
	public void EmptyTextCannotBeParsed()
	{
		var field = CreateField();

		Assert.That(field.TryParse("", out _), Is.False);
	}

	[Test]
	public void DigitsParseAsInt()
	{
		var field = CreateField();

		field.TryParse("42", out int value);

		Assert.That(value, Is.EqualTo(42));
	}

	[Test]
	public void NumberFormatsAsDigits()
	{
		var field = CreateField();

		Assert.That(field.Format(12), Is.EqualTo("12"));
	}

	private static IField<int> CreateField() => new Natural();
}
