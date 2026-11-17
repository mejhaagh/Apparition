using System.Globalization;

namespace Apparition.Mediation.Forms.Fields;

internal sealed class Integer(CultureInfo culture) : IField<int>
{
	bool IField.Accepts(string text) => text is "" or "-" || IsCanonical(text);
	FieldText IField.Edit(FieldText text, char character) => WithoutLeadingZeros(text.Insert(character));
	FieldText IField.Erase(string text, int index) => WithoutLeadingZeros(FieldText.EraseAt(text, index));
	FieldText IField.PlaceCaret(FieldText text) => text.ClampCaret(0, text.Value.Length);

	string IField.Display(string text) => TryParse(text, out int value)
		? value.ToString("N0", culture)
		: Displaying.Verbatim(text);

	bool IField<int>.TryParse(string text, out int value) => TryParse(text, out value);
	string IField<int>.Format(int value) => value.ToString(CultureInfo.InvariantCulture);

	private static bool IsCanonical(string text)
		=> TryParse(text, out int value) && text == value.ToString(CultureInfo.InvariantCulture);

	/// <summary>
	/// Removes the zeros in front of the first significant digit, and the minus of a zero.
	/// </summary>
	private static FieldText WithoutLeadingZeros(FieldText edited)
	{
		string text = edited.Value;
		int signLength = text.StartsWith('-') ? 1 : 0;
		string digits = text[signLength..];
		if (!digits.All(char.IsAsciiDigit))
			return edited;

		int zeros = digits
			.TakeWhile(digit => digit == '0')
			.Count();
		bool isZero = zeros > 0 && zeros == digits.Length;
		int start = isZero ? 0 : signLength;
		int removed = isZero ? text.Length - 1 : zeros;
		int caret = edited.Caret <= start
			? edited.Caret
			: Math.Max(start, edited.Caret - removed);
		return new(text.Remove(start, removed), caret);
	}

	private static bool TryParse(string text, out int value)
		=> int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
}
