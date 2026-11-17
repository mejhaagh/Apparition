using System.Globalization;

namespace Apparition.Mediation.Forms.Fields;

internal sealed class Integer(CultureInfo culture) : IField<int>
{
	bool IField.Accepts(string text) => text is "" or "-" || IsCanonical(text);
	string IField.Edit(string text, char character) => WithoutLeadingZero(Typing.Append(text, character));

	string IField.Display(string text) => TryParse(text, out int value)
		? value.ToString("N0", culture)
		: Displaying.Verbatim(text);

	bool IField<int>.TryParse(string text, out int value) => TryParse(text, out value);
	string IField<int>.Format(int value) => value.ToString(CultureInfo.InvariantCulture);

	private static bool IsCanonical(string text)
		=> TryParse(text, out int value) && text == value.ToString(CultureInfo.InvariantCulture);

	private static string WithoutLeadingZero(string text) => text switch
	{
		"-0" => "0",
		['0', var digit] when char.IsAsciiDigit(digit) => digit.ToString(),
		_ => text
	};

	private static bool TryParse(string text, out int value)
		=> int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
}
