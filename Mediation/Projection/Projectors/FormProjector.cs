using Apparition.Mediation.Forms;
using Apparition.Spectre;
using JetBrains.Annotations;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Apparition.Mediation.Projection.Projectors;

[UsedImplicitly]
public sealed class FormProjector(IReadOnlyList<FormEntry> entries) : IProjector<FormState>
{
    private readonly FormView _view = new(entries);

    public IRenderable PresentInitial() => new Markup(string.Empty);

    public IRenderable PresentUpdate(FormState form) => _view.Show(form);

    private sealed class FormView(IReadOnlyList<FormEntry> entries) : JustInTimeRenderable
    {
        private FormState _form = FormState.Start(entries);

        public FormView Show(FormState form)
        {
            if (form == _form)
                return this;

            _form = form;
            MarkAsDirty();
            return this;
        }

        protected override IRenderable Build()
            => new Rows(entries
                    .Select((entry, index) => RenderEntry(entry.Title, index))
                    .Append(RenderSubmit()))
                .AsBlock();

        private Padder RenderEntry(string title, int index)
        {
            bool selected = _form.Selected == index;
            bool canParse = _form.Fields[index].CanParse(_form.Texts[index].Value);
            Style headerStyle = (selected, canParse) switch
                                {
                                    (true, true) => new Style(decoration: Decoration.Bold),
                                    (true, false) => new Style(foreground: Color.Red, decoration: Decoration.Bold),
                                    (false, true) => new Style(),
                                    (false, false) => new Style(foreground: Color.Red)
                                };
            FieldText shown = _form.Fields[index].Display(_form.Texts[index]);
            var rows = new Rows(
                new Markup($"──{Markup.Escape(title)}──", headerStyle),
                new Markup(selected
                    ? $"> {WithCaret(shown)}"
                    : $"  {Markup.Escape(shown.Value)}"));
            return new Padder(rows, new Padding(0, 0, 0, 1));
        }

        /// <summary>
        /// Markup of the text with the character at the caret, or a space when the caret is at the end, underlined
        /// while inserting and inverted while overwriting.
        /// </summary>
        private string WithCaret(FieldText shown)
        {
            string caretStyle = _form.IsOverwriting 
                ? "invert" 
                : "underline";
            return $"{Markup.Escape(shown.BeforeCaret)}" +
                   $"[{caretStyle}]{Markup.Escape(shown.AtCaretOrDefault(" "))}[/]" +
                   $"{Markup.Escape(shown.AfterCaret)}";
        }

        private IRenderable RenderSubmit()
        {
            Style style = (_form.IsSubmitSelected, _form.CanSubmit()) switch
                                {
                                    (true, true) => new Style(decoration: Decoration.Bold),
                                    (true, false) => new Style(decoration: Decoration.Bold | Decoration.Dim),
                                    (false, true) => new Style(),
                                    (false, false) => new Style(decoration: Decoration.Dim)
                                };
            return new Markup("Submit", style);
        }
    }
}
