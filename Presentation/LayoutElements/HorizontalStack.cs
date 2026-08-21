using Spectre.Console;
using Apparition.Spectre;

namespace Apparition.Presentation.LayoutElements;

public sealed class HorizontalStack(params ILayoutElement[] children) : ILayoutElement
{
	public Layout Present() => Composing.StackHorizontally(
		children.Select(child => child.Present()).ToArray());
}