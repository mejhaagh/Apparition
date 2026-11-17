namespace Apparition.Mediation.Forms.Fields;

internal static class Typing
{
    extension(FieldText text)
    {
        public FieldText InsertBefore(char character)
            => new(
                text.Value.Insert(text.Caret, character.ToString()),
                text.Caret + 1);

        public FieldText InsertAt(char character) => text.Caret == text.Value.Length
            ? text.InsertBefore(character)
            : new(
                text.Value.Remove(text.Caret, 1).Insert(text.Caret, character.ToString()),
                text.Caret + 1);

        public FieldText ClampCaret(int first, int last) => text with
        {
            Caret = Math.Clamp(text.Caret, first, last)
        };
    }

    extension(FieldText)
    {
        public static FieldText EraseAt(string text, int index) => index >= 0 && index < text.Length
            ? new FieldText(text.Remove(index, 1), index)
            : new FieldText(text, Math.Clamp(index, 0, text.Length));
    }
}
