using Spectre.Console;
using Spectre.Console.Rendering;

namespace Apparition.Presentation.LayoutElements.Frames;

internal sealed class ContentFraming(IRenderable content, FrameContent frame) : ILayoutElement
{
	public Layout Present() => frame(content);
}