namespace Apparition.Mediation.Forms;

/// <summary>
/// The values collected by a form, read per field.
/// </summary>
public sealed class FormFields(IReadOnlyDictionary<IField, string> texts)
{
	public T Read<T>(IField<T> field)
	{
		if (!texts.TryGetValue(field, out string? text))
			throw new ArgumentException("The field is not part of this form.", nameof(field));

		return field.TryParse(text, out T value)
			? value
			: throw new InvalidOperationException($"The text '{text}' is not a valid value for its field.");
	}
}
