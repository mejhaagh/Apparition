namespace Apparition.Mediation.Forms;

/// <summary>
/// A value collected by a form, edited as text. A field identifies its own value in the form's result.
/// </summary>
public interface IField
{
	/// <summary>
	/// Whether <paramref name="text"/> may be held while editing, possibly before it is complete.
	/// </summary>
	internal bool Accepts(string text);

	internal bool CanParse(string text);

	/// <summary>
	/// The text and caret that result from typing <paramref name="character"/> at the caret of <paramref name="text"/>.
	/// </summary>
	internal FieldText InsertBefore(FieldText text, char character);

	/// <summary>
	/// The text and caret that result from typing <paramref name="character"/> over the character at the caret of
	/// <paramref name="text"/>.
	/// </summary>
	internal FieldText InsertAt(FieldText text, char character);

	/// <summary>
	/// The text and caret that result from erasing the character at <paramref name="index"/> of <paramref name="text"/>.
	/// The index may lie outside the text.
	/// </summary>
	internal FieldText Erase(string text, int index);

	/// <summary>
	/// <paramref name="text"/> with its caret moved to the nearest position the caret can take.
	/// </summary>
	internal FieldText PlaceCaret(FieldText text);

	/// <summary>
	/// How <paramref name="text"/> is shown to the user, with the caret at the matching position.
	/// </summary>
	internal FieldText Display(FieldText text);
}

public interface IField<T> : IField
{
	internal bool TryParse(string text, out T value);
	internal string Format(T value);

	bool IField.CanParse(string text) => TryParse(text, out _);
}
