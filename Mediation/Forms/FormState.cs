using System.Collections.Immutable;

namespace Apparition.Mediation.Forms;

/// <summary>
/// A form being filled in: the text of each field and the selected entry. The entry after the last field is Submit.
/// </summary>
public sealed record FormState(ImmutableList<IField> Fields, ImmutableList<string> Texts, int Selected)
{
	internal int SubmitIndex => Fields.Count;
	internal bool IsSubmitSelected => Selected == SubmitIndex;
	internal string SelectedText => Texts[Selected];

	public static FormState Start(IReadOnlyList<FormEntry> entries)
		=> new([.. entries.Select(entry => entry.Field)], [.. entries.Select(entry => entry.InitialText)], 0);
}

public static class FormSubmission
{
	extension(FormState state)
	{
		public FormFields Collect() => new(state.Fields
			.Zip(state.Texts)
			.ToDictionary(pair => pair.First, pair => pair.Second));

		internal bool CanSubmit() => state.Fields
			.Zip(state.Texts)
			.All(pair => pair.First.CanParse(pair.Second));
	}
}

internal static class FormEditing
{
	extension(FormState state)
	{
		public FormState MoveUp() => state.Select(state.Selected - 1);
		public FormState MoveDown() => state.Select(state.Selected + 1);

		public FormState Type(char character) => state.IsSubmitSelected
			? state
			: state.Edit(state.SelectedText + character);

		public FormState Backspace() => state.IsSubmitSelected || state.SelectedText is ""
			? state
			: state.Edit(state.SelectedText[..^1]);

		private FormState Select(int index) => state with { Selected = Math.Clamp(index, 0, state.SubmitIndex) };

		private FormState Edit(string text) => state.Fields[state.Selected].Accepts(text)
			? state with { Texts = state.Texts.SetItem(state.Selected, text) }
			: state;
	}
}
