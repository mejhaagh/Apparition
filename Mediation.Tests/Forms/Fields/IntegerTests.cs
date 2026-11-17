using Apparition.Mediation.Forms;
using Apparition.Mediation.Forms.Fields;
using NUnit.Framework;
using System.Globalization;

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

	[TestCase("00")]
	[TestCase("07")]
	[TestCase("-0")]
	[TestCase("-07")]
	public void NumberWithLeadingZeroIsRejected(string text)
	{
		var field = CreateField();

		Assert.That(field.Accepts(text), Is.False);
	}

	[Test]
	public void TypingDigitAppendsIt()
	{
		var field = CreateField();

		Assert.That(field.InsertBefore(new FieldText("-1", 2), '0'), Is.EqualTo(new FieldText("-10", 3)));
	}

	[Test]
	public void TypingDigitInsertsItAtTheCaret()
	{
		var field = CreateField();

		Assert.That(field.InsertBefore(new FieldText("15", 1), '0'), Is.EqualTo(new FieldText("105", 2)));
	}

	[Test]
	public void TypingZeroBeforeTheDigitsIsUndone()
	{
		var field = CreateField();

		Assert.That(field.InsertBefore(new FieldText("-5", 1), '0'), Is.EqualTo(new FieldText("-5", 1)));
	}

	[Test]
	public void TypingMinusAfterZeroIsLeftForAcceptsToReject()
	{
		var field = CreateField();

		Assert.That(field.InsertBefore(new FieldText("0", 1), '-'), Is.EqualTo(new FieldText("0-", 2)));
	}

	[Test]
	public void TypingZeroAfterZeroKeepsSingleZero()
	{
		var field = CreateField();

		Assert.That(field.InsertBefore(new FieldText("0", 1), '0'), Is.EqualTo(new FieldText("0", 1)));
	}

	[Test]
	public void TypingDigitAfterZeroReplacesTheZero()
	{
		var field = CreateField();

		Assert.That(field.InsertBefore(new FieldText("0", 1), '7'), Is.EqualTo(new FieldText("7", 1)));
	}

	[Test]
	public void TypingZeroAfterMinusGivesZero()
	{
		var field = CreateField();

		Assert.That(field.InsertBefore(new FieldText("-", 1), '0'), Is.EqualTo(new FieldText("0", 1)));
	}

	[Test]
	public void OverwritingReplacesTheDigitAtTheCaret()
	{
		var field = CreateField();

		Assert.That(field.InsertAt(new FieldText("105", 0), '2'), Is.EqualTo(new FieldText("205", 1)));
	}

	[Test]
	public void OverwritingTheFirstDigitWithZeroRemovesTheZeros()
	{
		var field = CreateField();

		Assert.That(field.InsertAt(new FieldText("105", 0), '0'), Is.EqualTo(new FieldText("5", 0)));
	}

	[Test]
	public void OverwritingTheMinusWithDigitMakesTheNumberPositive()
	{
		var field = CreateField();

		Assert.That(field.InsertAt(new FieldText("-5", 0), '3'), Is.EqualTo(new FieldText("35", 1)));
	}

	[Test]
	public void ErasingRemovesTheDigitAtTheIndex()
	{
		var field = CreateField();

		Assert.That(field.Erase("123", 1), Is.EqualTo(new FieldText("13", 1)));
	}

	[Test]
	public void ErasingTheFirstDigitRemovesTheZerosBehindIt()
	{
		var field = CreateField();

		Assert.That(field.Erase("1005", 0), Is.EqualTo(new FieldText("5", 0)));
	}

	[Test]
	public void ErasingTheFirstDigitOfZerosLeavesOneZero()
	{
		var field = CreateField();

		Assert.That(field.Erase("-100", 1), Is.EqualTo(new FieldText("0", 0)));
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

	[TestCase("en-US", "10,000")]
	[TestCase("nl-NL", "10.000")]
	public void NumberIsDisplayedWithGroupSeparatorOfCulture(string cultureName, string expected)
	{
		var field = CreateField(CultureInfo.GetCultureInfo(cultureName));

		Assert.That(field.Display(new FieldText("10000", 5)).Value, Is.EqualTo(expected));
	}

	[Test]
	public void NegativeNumberIsDisplayedWithGroupSeparator()
	{
		var field = CreateField(CultureInfo.GetCultureInfo("en-US"));

		Assert.That(field.Display(new FieldText("-12345", 6)).Value, Is.EqualTo("-12,345"));
	}

	[TestCase("")]
	[TestCase("-")]
	public void TextWithoutDigitsIsDisplayedUnchanged(string text)
	{
		var field = CreateField(CultureInfo.GetCultureInfo("en-US"));
		var shown = new FieldText(text, text.Length);

		Assert.That(field.Display(shown), Is.EqualTo(shown));
	}

	[Test]
	public void DisplayedCaretStaysBeforeTheSameDigits()
	{
		var field = CreateField(CultureInfo.GetCultureInfo("en-US"));

		Assert.That(field.Display(new FieldText("12345", 2)), Is.EqualTo(new FieldText("12,345", 3)));
	}

	[Test]
	public void DisplayedCaretAtTheEndStaysAtTheEnd()
	{
		var field = CreateField(CultureInfo.GetCultureInfo("en-US"));

		Assert.That(field.Display(new FieldText("12345", 5)), Is.EqualTo(new FieldText("12,345", 6)));
	}

	[Test]
	public void DisplayedCaretBeforeTheMinusStaysAtTheStart()
	{
		var field = CreateField(CultureInfo.GetCultureInfo("en-US"));

		Assert.That(field.Display(new FieldText("-12345", 0)), Is.EqualTo(new FieldText("-12,345", 0)));
	}

	[Test]
	public void DisplayedCaretAfterTheMinusStaysBeforeTheFirstDigit()
	{
		var field = CreateField(CultureInfo.GetCultureInfo("en-US"));

		Assert.That(field.Display(new FieldText("-12345", 1)), Is.EqualTo(new FieldText("-12,345", 1)));
	}

	private static IField<int> CreateField() => CreateField(CultureInfo.InvariantCulture);
	private static IField<int> CreateField(CultureInfo culture) => new Integer(culture);
}
