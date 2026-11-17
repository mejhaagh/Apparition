using System.Globalization;
using Apparition.Mediation.Actuation;
using Apparition.Mediation.Actuation.Actuators;
using Apparition.Mediation.Forms;
using Apparition.Mediation.Forms.Fields;
using Apparition.Mediation.Types;
using NUnit.Framework;
using static System.ConsoleKey;

namespace Apparition.Mediation.Tests.Actuation;

[TestFixture]
internal sealed class FormEditorTests
{
	[Test]
	public void InitialOutputContainsOnlyStartState()
	{
		var start = CreateState([new FreeText()], [""], selected: 0);
		var editor = CreateEditor(start);

		Assert.That(editor.InitialOutput(), Is.EqualTo([start]));
	}

	[Test]
	public async Task DownArrowEmitsStateWithNextEntrySelected()
	{
		var start = CreateState([new FreeText(), new FreeText()], ["", ""], selected: 0);
		var editor = CreateEditor(start);

		var events = await editor.Handle(KeyPress(DownArrow));

		Assert.That(events, Is.EqualTo(Emitted(start with { Selected = 1 })));
	}

	[Test]
	public async Task DownArrowOnSubmitProducesNoOutput()
	{
		var editor = CreateEditor(CreateState([new FreeText()], [""], selected: 1));

		var events = await editor.Handle(KeyPress(DownArrow));

		Assert.That(events, Is.Empty);
	}

	[Test]
	public async Task UpArrowEmitsStateWithPreviousEntrySelected()
	{
		var start = CreateState([new FreeText()], [""], selected: 1);
		var editor = CreateEditor(start);

		var events = await editor.Handle(KeyPress(UpArrow));

		Assert.That(events, Is.EqualTo(Emitted(start with { Selected = 0 })));
	}

	[Test]
	public async Task UpArrowOnFirstFieldProducesNoOutput()
	{
		var editor = CreateEditor(CreateState([new FreeText()], [""], selected: 0));

		var events = await editor.Handle(KeyPress(UpArrow));

		Assert.That(events, Is.Empty);
	}

	[Test]
	public async Task EnterOnFieldEmitsStateWithNextEntrySelected()
	{
		var start = CreateState([new FreeText()], [""], selected: 0);
		var editor = CreateEditor(start);

		var events = await editor.Handle(KeyPress(Enter));

		Assert.That(events, Is.EqualTo(Emitted(start with { Selected = 1 })));
	}

	[Test]
	public async Task EnterOnSubmitCompletesWhenEveryFieldCanBeParsed()
	{
		var editor = CreateEditor(CreateState([new Integer(CultureInfo.InvariantCulture)], ["1"], selected: 1));

		var events = await editor.Handle(KeyPress(Enter));

		Assert.That(events, Is.EqualTo(new InputEvent[] { new InputEvent.Complete() }));
	}

	[Test]
	public async Task EnterOnSubmitProducesNoOutputWhenAFieldCannotBeParsed()
	{
		var editor = CreateEditor(CreateState([new Integer(CultureInfo.InvariantCulture)], ["-"], selected: 1));

		var events = await editor.Handle(KeyPress(Enter));

		Assert.That(events, Is.Empty);
	}

	[Test]
	public async Task CharacterIsTypedIntoSelectedField()
	{
		var field = new FreeText();
		var editor = CreateEditor(CreateState([field], ["a"], selected: 0));

		var events = await editor.Handle(KeyPress('b'));

		Assert.That(EmittedState(events).Collect().Read(field), Is.EqualTo("ab"));
	}

	[Test]
	public async Task CharacterTheFieldRejectsProducesNoOutput()
	{
		var editor = CreateEditor(CreateState([new Integer(CultureInfo.InvariantCulture)], ["1"], selected: 0));

		var events = await editor.Handle(KeyPress('x'));

		Assert.That(events, Is.Empty);
	}

	[Test]
	public async Task BackspaceRemovesLastCharacterOfSelectedField()
	{
		var field = new FreeText();
		var editor = CreateEditor(CreateState([field], ["ab"], selected: 0));

		var events = await editor.Handle(KeyPress(Backspace, '\b'));

		Assert.That(EmittedState(events).Collect().Read(field), Is.EqualTo("a"));
	}

	[Test]
	public async Task BackspaceOnEmptyFieldProducesNoOutput()
	{
		var editor = CreateEditor(CreateState([new FreeText()], [""], selected: 0));

		var events = await editor.Handle(KeyPress(Backspace, '\b'));

		Assert.That(events, Is.Empty);
	}

	[Test]
	public async Task DeleteRemovesTheCharacterAtTheCaret()
	{
		var field = new FreeText();
		var editor = CreateEditor(CreateState([field], ["ab"], selected: 0));

		await editor.Handle(KeyPress(Home));
		var events = await editor.Handle(KeyPress(Delete));

		Assert.That(EmittedState(events).Collect().Read(field), Is.EqualTo("b"));
	}

	[Test]
	public async Task InsertMakesTypingOverwrite()
	{
		var field = new FreeText();
		var editor = CreateEditor(CreateState([field], ["ab"], selected: 0));

		await editor.Handle(KeyPress(Home));
		await editor.Handle(KeyPress(Insert));
		var events = await editor.Handle(KeyPress('x'));

		Assert.That(EmittedState(events).Collect().Read(field), Is.EqualTo("xb"));
	}

	[Test]
	public async Task LeftArrowMovesTheCaretBack()
	{
		var field = new FreeText();
		var editor = CreateEditor(CreateState([field], ["ab"], selected: 0));

		await editor.Handle(KeyPress(LeftArrow));
		var events = await editor.Handle(KeyPress('x'));

		Assert.That(EmittedState(events).Collect().Read(field), Is.EqualTo("axb"));
	}

	[Test]
	public async Task RightArrowMovesTheCaretForward()
	{
		var field = new FreeText();
		var editor = CreateEditor(CreateState([field], ["ab"], selected: 0));

		await editor.Handle(KeyPress(Home));
		await editor.Handle(KeyPress(RightArrow));
		var events = await editor.Handle(KeyPress('x'));

		Assert.That(EmittedState(events).Collect().Read(field), Is.EqualTo("axb"));
	}

	[Test]
	public async Task HomeMovesTheCaretToTheStart()
	{
		var field = new FreeText();
		var editor = CreateEditor(CreateState([field], ["ab"], selected: 0));

		await editor.Handle(KeyPress(Home));
		var events = await editor.Handle(KeyPress('x'));

		Assert.That(EmittedState(events).Collect().Read(field), Is.EqualTo("xab"));
	}

	[Test]
	public async Task EndMovesTheCaretToTheEnd()
	{
		var field = new FreeText();
		var editor = CreateEditor(CreateState([field], ["ab"], selected: 0));

		await editor.Handle(KeyPress(Home));
		await editor.Handle(KeyPress(End));
		var events = await editor.Handle(KeyPress('x'));

		Assert.That(EmittedState(events).Collect().Read(field), Is.EqualTo("abx"));
	}

	[Test]
	public async Task RightArrowAtTheEndProducesNoOutput()
	{
		var editor = CreateEditor(CreateState([new FreeText()], ["ab"], selected: 0));

		var events = await editor.Handle(KeyPress(RightArrow));

		Assert.That(events, Is.Empty);
	}

	[Test]
	public async Task ControlCharacterProducesNoOutput()
	{
		var editor = CreateEditor(CreateState([new FreeText()], [""], selected: 0));

		var events = await editor.Handle(KeyPress(Tab, '\t'));

		Assert.That(events, Is.Empty);
	}

	private static FormEditor CreateEditor(FormState start) => new(start);

	private static FormState CreateState(IField[] fields, string[] texts, int selected)
		=> new([.. fields], [.. texts.Select(text => new FieldText(text, text.Length))], selected, IsOverwriting: false);

	private static InputEvent[] Emitted(FormState state) => [new InputEvent.Emit<FormState>(state)];

	private static FormState EmittedState(InputEvents events) => ((InputEvent.Emit<FormState>)events.Single()).Value;

	private static ConsoleKeyInfo KeyPress(ConsoleKey key) => KeyPress(key, '\0');

	private static ConsoleKeyInfo KeyPress(char character) => KeyPress(default, character);

	private static ConsoleKeyInfo KeyPress(ConsoleKey key, char character) => new(character, key, shift: false, alt: false, control: false);
}
