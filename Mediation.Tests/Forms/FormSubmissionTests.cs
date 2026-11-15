using Apparition.Mediation.Forms;
using Apparition.Mediation.Forms.Fields;
using NUnit.Framework;

namespace Apparition.Mediation.Tests.Forms;

[TestFixture]
internal sealed class FormSubmissionTests
{
	[Test]
	public void CollectedFieldsHoldTheTextOfEachField()
	{
		var field = new Integer();
		var state = CreateState([new FreeText(), field], ["a", "42"]);

		Assert.That(state.Collect().Read(field), Is.EqualTo(42));
	}

	[Test]
	public void SubmitIsPossibleWhenEveryFieldCanBeParsed()
	{
		var state = CreateState([new FreeText(), new Integer()], ["", "1"]);

		Assert.That(state.CanSubmit(), Is.True);
	}

	[Test]
	public void SubmitIsNotPossibleWhenAFieldCannotBeParsed()
	{
		var state = CreateState([new FreeText(), new Integer()], ["", "-"]);

		Assert.That(state.CanSubmit(), Is.False);
	}

	private static FormState CreateState(IField[] fields, string[] texts) => new([.. fields], [.. texts], 0);
}
