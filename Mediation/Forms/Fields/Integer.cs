using System.Globalization;

namespace Apparition.Mediation.Forms.Fields;

internal sealed class Integer(CultureInfo culture) : IField<int>
{
	bool IField.Accepts(string text) => text is "" or "-" || TryParse(text, out _);
	string IField.Edit(string text, char character) => Typing.Append(text, character);

	string IField.Display(string text) => TryParse(text, out int value)
		? value.ToString("N0", culture)
		: Displaying.Verbatim(text);

	bool IField<int>.TryParse(string text, out int value) => TryParse(text, out value);
	string IField<int>.Format(int value) => value.ToString(CultureInfo.InvariantCulture);

	private static bool TryParse(string text, out int value)
		=> int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
}
