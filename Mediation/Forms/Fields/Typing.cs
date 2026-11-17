namespace Apparition.Mediation.Forms.Fields;

internal static class Typing
{
    extension(FieldText text)
    {
        public FieldText Insert(char character)
            => new(
                text.Text.Insert(text.Caret, character.ToString()), 
                text.Caret + 1);
    }

    extension(FieldText)
    {
        public static FieldText EraseAt(string text, int index) => index >= 0 && index < text.Length
            ? new FieldText(text.Remove(index, 1), index)
            : new FieldText(text, Math.Clamp(index, 0, text.Length));
    }
}
