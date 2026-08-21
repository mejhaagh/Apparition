using Apparition.Spectre;
using Spectre.Console;

namespace Apparition.Presentation.LayoutElements;

public sealed class VerticalStack(params ILayoutElement[] children) : ILayoutElement
{
    public Layout Present() => Composing.StackVertically(
        children.Select(child => child.Present()).ToArray());
}
