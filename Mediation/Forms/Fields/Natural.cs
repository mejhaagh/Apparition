namespace Apparition.Mediation.Forms.Fields;

internal sealed class Natural : IField<int>
{
	private readonly IField<int> _integer = new Integer();

	bool IField.Accepts(string text) => IsDigits(text) && _integer.Accepts(text);
	string IField.Edit(string text, char character) => Typing.Append(text, character);
	string IField.Display(string text) => Displaying.Verbatim(text);

	bool IField<int>.TryParse(string text, out int value)
	{
		value = 0;
		return IsDigits(text) && _integer.TryParse(text, out value);
	}

	string IField<int>.Format(int value) => _integer.Format(value);

	private static bool IsDigits(string text) => text.All(char.IsAsciiDigit);
}
