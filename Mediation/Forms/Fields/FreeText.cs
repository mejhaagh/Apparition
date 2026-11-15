namespace Apparition.Mediation.Forms.Fields;

internal sealed class FreeText : IField<string>
{
	bool IField.Accepts(string text) => true;

	bool IField<string>.TryParse(string text, out string value)
	{
		value = text;
		return true;
	}
}
