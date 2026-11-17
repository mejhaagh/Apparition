using Apparition.Mediation.Forms;
using JetBrains.Annotations;
using static Apparition.Mediation.Actuation.InputEvents;
using static System.ConsoleKey;

namespace Apparition.Mediation.Actuation.Actuators;

[UsedImplicitly]
public sealed class FormEditor(FormState form) : IActuator<FormState>
{
    private FormState _form = form;

    public IEnumerable<FormState> InitialOutput() => [_form];

    public Task<InputEvents> Handle(ConsoleKeyInfo keyPress) => keyPress.Key switch
    {
        Enter when _form.IsSubmitSelected => Submit(),
        Enter or DownArrow => Update(_form.MoveDown()),
        UpArrow => Update(_form.MoveUp()),
        LeftArrow => Update(_form.MoveLeft()),
        RightArrow => Update(_form.MoveRight()),
        Home => Update(_form.MoveHome()),
        ConsoleKey.End => Update(_form.MoveEnd()),
        Backspace => Update(_form.Backspace()),
        ConsoleKey.Delete => Update(_form.Delete()),
        Insert => Update(_form.ToggleOverwrite()),
        _ when char.IsControl(keyPress.KeyChar) => DoNothing(),
        _ => Update(_form.Type(keyPress.KeyChar))
    };

    private Task<InputEvents> Submit() => _form.CanSubmit()
        ? End()
        : DoNothing();

    private Task<InputEvents> Update(FormState next)
    {
        if (ReferenceEquals(next, _form))
            return DoNothing();

        _form = next;
        return EmitSingle(_form);
    }
}
