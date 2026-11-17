namespace Apparition.Mediation.Forms;

/// <summary>
/// The text of a field being edited, with the caret before the character at index <see cref="Caret"/>.
/// </summary>
public sealed record FieldText(string Value, int Caret);
