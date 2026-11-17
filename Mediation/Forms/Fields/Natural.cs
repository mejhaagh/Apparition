using System.Globalization;

namespace Apparition.Mediation.Forms.Fields;

internal sealed class Natural(CultureInfo culture) : IField<int>
{
	private readonly IField<int> _integer = new Integer(culture);

	bool IField.Accepts(string text) => IsDigits(text) && _integer.Accepts(text);
	FieldText IField.InsertBefore(FieldText text, char character) => _integer.InsertBefore(text, character);
	FieldText IField.InsertAt(FieldText text, char character) => _integer.InsertAt(text, character);
	FieldText IField.Erase(string text, int index) => _integer.Erase(text, index);
	FieldText IField.PlaceCaret(FieldText text) => _integer.PlaceCaret(text);
	FieldText IField.Display(FieldText text) => _integer.Display(text);

	bool IField<int>.TryParse(string text, out int value)
	{
		value = 0;
		return IsDigits(text) && _integer.TryParse(text, out value);
	}

	string IField<int>.Format(int value) => _integer.Format(value);

	private static bool IsDigits(string text) => text.All(char.IsAsciiDigit);
}
