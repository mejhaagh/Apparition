using Apparition.Mediation.Forms;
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

        protected override IRenderable Build() => new Rows(entries
            .SelectMany((entry, index) => RenderEntry(entry.Title, index))
            .Append(RenderSubmit()));

        private IEnumerable<Markup> RenderEntry(string title, int index)
        {
            bool selected = _form.Selected == index;
            string text = Markup.Escape(_form.Texts[index]);
            string marker = _form.Fields[index].CanParse(_form.Texts[index])
                ? string.Empty
                : " [red](incomplete)[/]";
            yield return new Markup(selected 
                ? $"[bold]{Markup.Escape(title)}[/]" 
                : Markup.Escape(title));
            yield return new Markup(selected 
                ? $"> {text}_{marker}" 
                : $"  {text}{marker}");
        }

        private Markup RenderSubmit()
        {
            string label = _form.IsSubmitSelected ? "[bold]> Submit[/]" : "  Submit";
            return new Markup(_form.CanSubmit() ? label : $"[dim]{label}[/]");
        }
    }
}
