using Spectre.Console;

namespace Apparition.Presentation.LayoutElements.Frames;

internal sealed class LayoutFraming(ILayoutElement inner, FrameLayout frame) : ILayoutElement
{
	public Layout Present() => frame(inner.Present());
}
