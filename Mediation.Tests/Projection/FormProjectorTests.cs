using System.Globalization;
using Apparition.Mediation.Forms;
using Apparition.Mediation.Forms.Fields;
using Apparition.Mediation.Projection.Projectors;
using NUnit.Framework;
using Spectre.Console;
using Spectre.Console.Rendering;
using Spectre.Console.Testing;

namespace Apparition.Mediation.Tests.Projection;

[TestFixture]
internal sealed class FormProjectorTests
{
	[Test]
	public void EachFieldShowsItsTextBelowItsTitle()
	{
		FormEntry[] entries = [FormEntry.Of("Name", new FreeText(), "Bob"), FormEntry.Of("Age", new Integer(CultureInfo.InvariantCulture), 30)];

		var lines = Render(entries, FormState.Start(entries));

		using (Assert.EnterMultipleScope())
		{
			Assert.That(lines[0], Does.Contain("Name"));
			Assert.That(lines[1], Does.Contain("Bob"));
			Assert.That(lines[2], Is.Empty.Or.Matches(@"^\s*$"));
			Assert.That(lines[3], Does.Contain("Age"));
			Assert.That(lines[4], Does.Contain("30"));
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

		Assert.That(lines[1], Does.Contain("> Bob"));
	}

	[Test]
	public void UnselectedFieldIsNotMarked()
	{
		FormEntry[] entries = [FormEntry.Of("Name", new FreeText(), "Bob"), FormEntry.Of("City", new FreeText())];

		var lines = Render(entries, FormState.Start(entries).MoveDown());

		Assert.That(lines[1], Does.Not.Contain(">").And.Not.Contain("_"));
	}

	[Test]
	public void SubmitIsDimmedWhenFormCannotBeSubmitted()
	{
		FormEntry[] entries = [FormEntry.Of("Age", new Integer(CultureInfo.InvariantCulture))];

		string output = RenderAnsi(entries, FormState.Start(entries));

		Assert.That(output, Does.Contain("\e[2m"));
	}

	[Test]
	public void SubmitIsNotDimmedWhenFormCanBeSubmitted()
	{
		FormEntry[] entries = [FormEntry.Of("Age", new Integer(CultureInfo.InvariantCulture), 30)];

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

	[Test]
	public void FieldTextIsShownAsTheFieldDisplaysIt()
	{
		FormEntry[] entries = [FormEntry.Of("Amount", new Integer(CultureInfo.GetCultureInfo("en-US")), 10000)];

		var lines = Render(entries, FormState.Start(entries));

		Assert.That(lines[1], Does.Contain("10,000"));
	}

	[Test]
	public void CaretAtTheEndIsShownAsUnderlinedSpace()
	{
		FormEntry[] entries = [FormEntry.Of("Name", new FreeText(), "Bob")];

		string output = RenderAnsi(entries, FormState.Start(entries));

		Assert.That(output, Does.Contain("b\e[4m \e[0m"));
	}

	[Test]
	public void CharacterAtTheCaretIsUnderlined()
	{
		FormEntry[] entries = [FormEntry.Of("Name", new FreeText(), "Bob")];

		string output = RenderAnsi(entries, FormState.Start(entries).MoveLeft());

		Assert.That(output, Does.Contain("\e[4mb\e[0m"));
	}

	[Test]
	public void CharacterAtTheCaretIsInvertedWhileOverwriting()
	{
		FormEntry[] entries = [FormEntry.Of("Name", new FreeText(), "Bob")];

		string output = RenderAnsi(entries, FormState.Start(entries).MoveLeft().ToggleOverwrite());

		Assert.That(output, Does.Contain("\e[7mb\e[0m"));
	}

	[Test]
	public void UnselectedFieldShowsNoCaret()
	{
		FormEntry[] entries = [FormEntry.Of("Name", new FreeText(), "Bob")];

		string output = RenderAnsi(entries, FormState.Start(entries).MoveDown());

		Assert.That(output, Does.Not.Contain("\e[4m"));
	}

	[Test]
	public void InitiallyEachFieldShowsItsStartingText()
	{
		FormEntry[] entries = [FormEntry.Of("Name", new FreeText(), "Bob"), FormEntry.Of("Age", new Integer(CultureInfo.InvariantCulture), 30)];

		var lines = RenderInitial(entries);

		using (Assert.EnterMultipleScope())
		{
			Assert.That(lines[1], Does.Contain("Bob"));
			Assert.That(lines[4], Does.Contain("30"));
		}
	}

	private static IReadOnlyList<string> Render(IReadOnlyList<FormEntry> entries, FormState form)
		=> Render(new FormProjector(entries).PresentUpdate(form));

	private static IReadOnlyList<string> RenderInitial(IReadOnlyList<FormEntry> entries)
		=> Render(new FormProjector(entries).PresentInitial());

	private static IReadOnlyList<string> Render(IRenderable presentation)
	{
		var console = new TestConsole().Width(100);
		console.Write(presentation);
		return console.Lines;
	}

	private static string RenderAnsi(IReadOnlyList<FormEntry> entries, FormState form)
	{
		var console = new TestConsole().Width(100).EmitAnsiSequences();
		console.Write(new FormProjector(entries).PresentUpdate(form));
		return console.Output;
	}
}
