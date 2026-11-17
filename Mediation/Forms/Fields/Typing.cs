namespace Apparition.Mediation.Forms.Fields;

internal static class Typing
{
	public static FieldText Insert(FieldText text, char character)
		=> new(text.Text.Insert(text.Caret, character.ToString()), text.Caret + 1);
}
