namespace Apparition.Mediation.Forms;

/// <summary>
/// The text of a field being edited, with the caret before the character at index <see cref="Caret"/>.
/// </summary>
public sealed record FieldText(string Value, int Caret);

internal static class FieldTextReading
{
    extension(FieldText text)
    {
        public string BeforeCaret => text.Value[..text.Caret];

        public string AfterCaret => text.IsCaretAtEnd ? string.Empty : text.Value[(text.Caret + 1)..];

        /// <summary>
        /// The character at the caret, or <paramref name="fallback"/> when the caret is not on any character.
        /// </summary>
        public string AtCaretOrDefault(string fallback) => text.IsCaretAtEnd
            ? fallback
            : text.Value[text.Caret].ToString();

        private bool IsCaretAtEnd => text.Caret == text.Value.Length;
    }
}
