namespace Apparition.Mediation.Forms.Fields;

internal sealed class FreeText : IField<string>
{
	bool IField.Accepts(string text) => true;
	FieldText IField.Edit(FieldText text, char character) => Typing.Insert(text, character);
	string IField.Display(string text) => Displaying.Verbatim(text);

	string IField<string>.Format(string value) => value;

	bool IField<string>.TryParse(string text, out string value)
	{
		value = text;
		return true;
	}
}
