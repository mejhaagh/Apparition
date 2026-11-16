namespace Apparition.Mediation.Forms;

/// <summary>
/// A field as it appears in a form: its title and the text it starts with.
/// </summary>
public sealed record FormEntry(string Title, IField Field, string InitialText)
{
	public static FormEntry Of(string title, IField field) => new(title, field, string.Empty);
	public static FormEntry Of<T>(string title, IField<T> field, T defaultValue) => new(title, field, field.Format(defaultValue));
}
