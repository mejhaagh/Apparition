using System.Collections.Immutable;

namespace Apparition.Mediation.Forms;

/// <summary>
/// A form being filled in: the text of each field and the selected entry. The entry after the last field is Submit.
/// </summary>
public sealed record FormState(ImmutableList<IField> Fields, ImmutableList<string> Texts, int Selected)
{
    internal int SubmitIndex => Fields.Count;
    internal bool IsSubmitSelected => Selected == SubmitIndex;
    internal IField SelectedField => Fields[Selected];
    internal string SelectedText => Texts[Selected];

    public static FormState Start(IReadOnlyList<FormEntry> entries) => new(
        [.. entries.Select(entry => entry.Field)],
        [.. entries.Select(entry => entry.InitialText)],
        0);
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
        /// <summary>
        /// Selects the previous entry. Returns the same state when the first field is selected.
        /// </summary>
        public FormState MoveUp() => state.Select(state.Selected - 1);

        /// <summary>
        /// Selects the next entry. Returns the same state when Submit is selected.
        /// </summary>
        public FormState MoveDown() => state.Select(state.Selected + 1);

        /// <summary>
        /// Types <paramref name="character"/> into the selected field. Returns the same state when Submit is selected
        /// or the field does not accept the resulting text.
        /// </summary>
        public FormState Type(char character) => state.IsSubmitSelected
            ? state
            : state.SetSelectedText(state.EditSelected(character).Text);

        /// <summary>
        /// Erases backward in the selected field. Returns the same state when Submit is selected
        /// or the text does not change.
        /// </summary>
        public FormState Backspace() => state.IsSubmitSelected
            ? state
            : state.SetSelectedText(state.EraseInSelected(state.SelectedText.Length - 1).Text);

        private FormState Select(int index)
        {
            int selected = Math.Clamp(index, 0, state.SubmitIndex);
            return selected == state.Selected
                ? state
                : state with { Selected = selected };
        }

        private FormState SetSelectedText(string text) => text != state.SelectedText && state.SelectedField.Accepts(text)
            ? state with { Texts = state.Texts.SetItem(state.Selected, text) }
            : state;

        private FieldText EditSelected(char character)
            => state.SelectedField.Edit(FieldText.Of(state.SelectedText), character);

        private FieldText EraseInSelected(int index)
            => state.SelectedField.Erase(state.SelectedText, index);
    }
}
