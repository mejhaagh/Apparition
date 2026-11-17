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
	internal FieldText Edit(FieldText text, char character);

	/// <summary>
	/// How <paramref name="text"/> is shown to the user.
	/// </summary>
	internal string Display(string text);
}

public interface IField<T> : IField
{
	internal bool TryParse(string text, out T value);
	internal string Format(T value);

	bool IField.CanParse(string text) => TryParse(text, out _);
}
