namespace Apparition.Mediation.Forms;

/// <summary>
/// The text of a field being edited, with the caret before the character at index <see cref="Caret"/>.
/// </summary>
internal sealed record FieldText(string Text, int Caret)
{
    /// <summary>
    /// Initial field text of the given string.
    /// </summary>
    public static FieldText Of(string text) => new(text, text.Length);
}
