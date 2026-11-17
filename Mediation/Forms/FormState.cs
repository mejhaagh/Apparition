using System.Collections.Immutable;

namespace Apparition.Mediation.Forms;

/// <summary>
/// A form being filled in: the text and caret of each field, the selected entry, and whether typing overwrites.
/// The entry after the last field is Submit.
/// </summary>
public sealed record FormState(
    ImmutableList<IField> Fields, ImmutableList<FieldText> Texts,
    int Selected, bool IsOverwriting)
{
    internal int SubmitIndex => Fields.Count;
    internal bool IsSubmitSelected => Selected == SubmitIndex;
    internal IField SelectedField => Fields[Selected];
    internal FieldText SelectedText => Texts[Selected];

    public static FormState Start(IReadOnlyList<FormEntry> entries) => entries.Count == 0
        ? throw new ArgumentException("A form needs at least one entry.", nameof(entries))
        : new FormState(
            [.. entries.Select(entry => entry.Field)],
            [.. entries.Select(entry => entry.InitialText)],
            Selected: 0,
            IsOverwriting: false);
}

public static class FormSubmission
{
    extension(FormState state)
    {
        public FormFields Collect() => new(state.Fields
            .Zip(state.Texts)
            .ToDictionary(pair => pair.First, pair => pair.Second.Value));

        internal bool CanSubmit() => state.Fields
            .Zip(state.Texts)
            .All(pair => pair.First.CanParse(pair.Second.Value));
    }
}

internal static class FormEditing
{
    extension(FormState state)
    {
        /// <summary>
        /// Selects the previous entry, with the caret at the end of its text. Returns the same state when the first
        /// field is selected.
        /// </summary>
        public FormState MoveUp() => state.Select(state.Selected - 1);

        /// <summary>
        /// Selects the next entry, with the caret at the end of its text. Returns the same state when Submit is
        /// selected.
        /// </summary>
        public FormState MoveDown() => state.Select(state.Selected + 1);

        /// <summary>
        /// Moves the caret one position back. Returns the same state when it is at the start.
        /// </summary>
        public FormState MoveLeft() => state.PlaceCaret(state.SelectedText.Caret - 1);

        /// <summary>
        /// Moves the caret one position forward. Returns the same state when it is at the end.
        /// </summary>
        public FormState MoveRight() => state.PlaceCaret(state.SelectedText.Caret + 1);

        /// <summary>
        /// Moves the caret to the start. Returns the same state when it is already there.
        /// </summary>
        public FormState MoveHome() => state.PlaceCaret(0);

        /// <summary>
        /// Moves the caret to the end. Returns the same state when it is already there.
        /// </summary>
        public FormState MoveEnd() => state.PlaceCaret(int.MaxValue);

        /// <summary>
        /// Switches between inserting typed characters and overwriting the character at the caret, for every field.
        /// </summary>
        public FormState ToggleOverwrite() => state with { IsOverwriting = !state.IsOverwriting };

        /// <summary>
        /// Types <paramref name="character"/> at the caret of the selected field, before or over the character there.
        /// Returns the same state when Submit is selected or the field does not accept the resulting text.
        /// </summary>
        public FormState Type(char character) => state.IsSubmitSelected
            ? state
            : state.Write(state.EditSelected(character));

        /// <summary>
        /// Erases the character before the caret in the selected field. Returns the same state when Submit is
        /// selected or the text does not change.
        /// </summary>
        public FormState Backspace() => state.IsSubmitSelected
            ? state
            : state.Write(state.EraseInSelected(state.SelectedText.Caret - 1));

        /// <summary>
        /// Erases the character at the caret in the selected field. Returns the same state when Submit is selected
        /// or the text does not change.
        /// </summary>
        public FormState Delete() => state.IsSubmitSelected
            ? state
            : state.Write(state.EraseInSelected(state.SelectedText.Caret));

        private FormState Select(int index)
        {
            int selected = Math.Clamp(index, 0, state.SubmitIndex);
            return selected == state.Selected 
                ? state 
                : (state with { Selected = selected }).MoveEnd();
        }

        private FormState PlaceCaret(int caret) => state.IsSubmitSelected
            ? state
            : state.Write(state.PlaceCaretInSelected(caret));

        private FormState Write(FieldText edited)
            => edited != state.SelectedText &&
               state.SelectedField.Accepts(edited.Value)
                ? state with { Texts = state.Texts.SetItem(state.Selected, edited) }
                : state;

        private FieldText EditSelected(char character) => state.IsOverwriting
            ? state.SelectedField.InsertAt(state.SelectedText, character)
            : state.SelectedField.InsertBefore(state.SelectedText, character);

        private FieldText EraseInSelected(int index)
            => state.SelectedField.Erase(state.SelectedText.Value, index);

        private FieldText PlaceCaretInSelected(int caret)
            => state.SelectedField.PlaceCaret(
                state.SelectedText with
                {
                    Caret = caret
                });
    }
}
