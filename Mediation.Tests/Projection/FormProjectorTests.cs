using Apparition.Mediation.Forms;
using Apparition.Mediation.Forms.Fields;
using Apparition.Mediation.Projection.Projectors;
using NUnit.Framework;
using Spectre.Console.Testing;

namespace Apparition.Mediation.Tests.Projection;

[TestFixture]
internal sealed class FormProjectorTests
{
	[Test]
	public void EachFieldShowsItsTextBelowItsTitle()
	{
		FormEntry[] entries = [FormEntry.Of("Name", new FreeText(), "Bob"), FormEntry.Of("Age", new Integer(), 30)];

		var lines = Render(entries, FormState.Start(entries));

		using (Assert.EnterMultipleScope())
		{
			Assert.That(lines[0], Does.Contain("Name"));
			Assert.That(lines[1], Does.Contain("Bob"));
			Assert.That(lines[2], Does.Contain("Age"));
			Assert.That(lines[3], Does.Contain("30"));
		}
	}

	[Test]
	public void SubmitIsShownLast()
	{
		FormEntry[] entries = [FormEntry.Of("Name", new FreeText())];

		var lines = Render(entries, FormState.Start(entries));

		Assert.That(lines[^1], Does.Contain("Submit"));
	}

	[Test]
	public void SelectedFieldIsMarkedWithCaret()
	{
		FormEntry[] entries = [FormEntry.Of("Name", new FreeText(), "Bob")];

		var lines = Render(entries, FormState.Start(entries));

		Assert.That(lines[1], Does.Contain("> Bob_"));
	}

	[Test]
	public void UnselectedFieldIsNotMarked()
	{
		FormEntry[] entries = [FormEntry.Of("Name", new FreeText(), "Bob"), FormEntry.Of("City", new FreeText())];

		var lines = Render(entries, FormState.Start(entries).MoveDown());

		Assert.That(lines[1], Does.Not.Contain(">").And.Not.Contain("_"));
	}

	[Test]
	public void SelectedSubmitIsMarked()
	{
		FormEntry[] entries = [FormEntry.Of("Name", new FreeText())];

		var lines = Render(entries, FormState.Start(entries).MoveDown());

		Assert.That(lines[^1], Does.Contain("> Submit"));
	}

	[Test]
	public void FieldThatCannotBeParsedIsMarkedIncomplete()
	{
		FormEntry[] entries = [FormEntry.Of("Age", new Integer())];

		var lines = Render(entries, FormState.Start(entries));

		Assert.That(lines[1], Does.Contain("incomplete"));
	}

	[Test]
	public void FieldThatCanBeParsedIsNotMarkedIncomplete()
	{
		FormEntry[] entries = [FormEntry.Of("Age", new Integer(), 30)];

		var lines = Render(entries, FormState.Start(entries));

		Assert.That(lines[1], Does.Not.Contain("incomplete"));
	}

	[Test]
	public void SubmitIsDimmedWhenFormCannotBeSubmitted()
	{
		FormEntry[] entries = [FormEntry.Of("Age", new Integer())];

		string output = RenderAnsi(entries, FormState.Start(entries));

		Assert.That(output, Does.Contain("\e[2m  Submit"));
	}

	[Test]
	public void SubmitIsNotDimmedWhenFormCanBeSubmitted()
	{
		FormEntry[] entries = [FormEntry.Of("Age", new Integer(), 30)];

		string output = RenderAnsi(entries, FormState.Start(entries));

		Assert.That(output, Does.Not.Contain("\e[2m"));
	}

	[Test]
	public void MarkupInTextIsShownLiterally()
	{
		FormEntry[] entries = [FormEntry.Of("[Name]", new FreeText(), "[red]")];

		var lines = Render(entries, FormState.Start(entries));

		using (Assert.EnterMultipleScope())
		{
			Assert.That(lines[0], Does.Contain("[Name]"));
			Assert.That(lines[1], Does.Contain("[red]"));
		}
	}

	private static IReadOnlyList<string> Render(IReadOnlyList<FormEntry> entries, FormState form)
	{
		var console = new TestConsole().Width(100);
		console.Write(new FormProjector(entries).PresentUpdate(form));
		return console.Lines;
	}

	private static string RenderAnsi(IReadOnlyList<FormEntry> entries, FormState form)
	{
		var console = new TestConsole().Width(100).EmitAnsiSequences();
		console.Write(new FormProjector(entries).PresentUpdate(form));
		return console.Output;
	}
}
