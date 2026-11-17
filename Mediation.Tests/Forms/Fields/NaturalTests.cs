using Apparition.Mediation.Forms;
using Apparition.Mediation.Forms.Fields;
using NUnit.Framework;
using System.Globalization;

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
	public void NumberWithLeadingZeroIsRejected()
	{
		var field = CreateField();

		Assert.That(field.Accepts("07"), Is.False);
	}

	[Test]
	public void TypingDigitAfterZeroReplacesTheZero()
	{
		var field = CreateField();

		Assert.That(field.InsertBefore(new FieldText("0", 1), '7'), Is.EqualTo(new FieldText("7", 1)));
	}

	[Test]
	public void OverwritingReplacesTheDigitAtTheCaret()
	{
		var field = CreateField();

		Assert.That(field.InsertAt(new FieldText("12", 0), '3'), Is.EqualTo(new FieldText("32", 1)));
	}

	[Test]
	public void ErasingTheFirstDigitRemovesTheZerosBehindIt()
	{
		var field = CreateField();

		Assert.That(field.Erase("105", 0), Is.EqualTo(new FieldText("5", 0)));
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

	[Test]
	public void NumberIsDisplayedWithGroupSeparatorOfCulture()
	{
		var field = CreateField(CultureInfo.GetCultureInfo("nl-NL"));

		Assert.That(field.Display(new FieldText("10000", 5)).Value, Is.EqualTo("10.000"));
	}

	private static IField<int> CreateField() => CreateField(CultureInfo.InvariantCulture);
	private static IField<int> CreateField(CultureInfo culture) => new Natural(culture);
}
