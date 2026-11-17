namespace Apparition.Mediation.Forms.Fields;

internal sealed class FreeText : IField<string>
{
	bool IField.Accepts(string text) => true;
	FieldText IField.InsertBefore(FieldText text, char character) => text.InsertBefore(character);
	FieldText IField.InsertAt(FieldText text, char character) => text.InsertAt(character);
	FieldText IField.Erase(string text, int index) => FieldText.EraseAt(text, index);
	FieldText IField.PlaceCaret(FieldText text) => text.ClampCaret(0, text.Value.Length);
	FieldText IField.Display(FieldText text) => text;

	string IField<string>.Format(string value) => value;

	bool IField<string>.TryParse(string text, out string value)
	{
		value = text;
		return true;
	}
}
