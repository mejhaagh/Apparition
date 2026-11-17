namespace Apparition.Mediation.Forms;

/// <summary>
/// A field as it appears in a form: its title and the text it starts with, with the caret at its end.
/// </summary>
public sealed record FormEntry(string Title, IField Field, FieldText InitialText)
{
    public static FormEntry Of(string title, IField field) 
        => new(title, field, AtEnd(field, string.Empty));

    public static FormEntry Of<T>(string title, IField<T> field, T defaultValue)
        => new(title, field, AtEnd(field, field.Format(defaultValue)));

    private static FieldText AtEnd(IField field, string text) => field.PlaceCaret(new FieldText(text, int.MaxValue));
}
