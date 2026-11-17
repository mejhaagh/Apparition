namespace Apparition.Mediation.Forms.Fields;

/// <summary>
/// One option out of a fixed set, selected by typing its key. A lower-case letter selects the option of its upper-case key.
/// </summary>
internal sealed class Choice<TOption>(IReadOnlyDictionary<char, TOption> options) : IField<TOption>
{
	bool IField.Accepts(string text) => text is "" || TryParse(text, out _);
	FieldText IField.InsertBefore(FieldText text, char character) => KeyOf(character);
	FieldText IField.InsertAt(FieldText text, char character) => KeyOf(character);
	FieldText IField.Erase(string text, int index) => new(string.Empty, 0);
	FieldText IField.PlaceCaret(FieldText text) => text.ClampCaret(0, 0);
	FieldText IField.Display(FieldText text) => text;

	bool IField<TOption>.TryParse(string text, out TOption value) => TryParse(text, out value);

	string IField<TOption>.Format(TOption value)
		=> options
			.Where(option => EqualityComparer<TOption>.Default.Equals(option.Value, value))
			.Select(option => option.Key.ToString())
			.FirstOrDefault()
		?? throw new ArgumentException("The value is not one of the options of this field.", nameof(value));

	private static FieldText KeyOf(char character) => new(char.ToUpperInvariant(character).ToString(), 0);

	private bool TryParse(string text, out TOption value)
	{
		value = default!;
		return text.Length == 1 && options.TryGetValue(text[0], out value!);
	}
}
