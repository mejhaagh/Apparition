namespace Apparition.Mediation.Forms;

/// <summary>
/// A field as it appears in a form, with the text it starts with.
/// </summary>
public sealed record FormEntry(IField Field, string InitialText)
{
	public static FormEntry Of(IField field) => new(field, string.Empty);
	public static FormEntry Of<T>(IField<T> field, T defaultValue) => new(field, field.Format(defaultValue));
}
