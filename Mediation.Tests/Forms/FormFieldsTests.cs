using System.Globalization;
using Apparition.Mediation.Forms;
using Apparition.Mediation.Forms.Fields;
using NUnit.Framework;

namespace Apparition.Mediation.Tests.Forms;

[TestFixture]
internal sealed class FormFieldsTests
{
	[Test]
	public void ValueOfFieldIsParsedFromItsText()
	{
		var field = new Integer(CultureInfo.InvariantCulture);
		var fields = CreateFields(new() { [field] = "42" });

		Assert.That(fields.Read(field), Is.EqualTo(42));
	}

	[Test]
	public void ValueIsReadFromTheRequestedField()
	{
		var first = new Integer(CultureInfo.InvariantCulture);
		var second = new Integer(CultureInfo.InvariantCulture);
		var fields = CreateFields(new() { [first] = "1", [second] = "2" });

		Assert.That(fields.Read(second), Is.EqualTo(2));
	}

	[Test]
	public void ReadingFieldNotInFormThrows()
	{
		var fields = CreateFields(new() { [new Integer(CultureInfo.InvariantCulture)] = "1" });

		Assert.That(() => fields.Read(new Integer(CultureInfo.InvariantCulture)), Throws.ArgumentException);
	}

	private static FormFields CreateFields(Dictionary<IField, string> texts) => new(texts);
}
