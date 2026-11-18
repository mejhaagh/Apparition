using Apparition.Presentation.LayoutElements.Frames;
using Spectre.Console.Rendering;

namespace Apparition.Presentation.LayoutElements;

public static class Framing
{
	extension(ILayoutElement element)
	{
		public ILayoutElement WithHeader(string title) => new LayoutFraming(element, FrameLayout.WithHeader(title));

		public ILayoutElement WithFooter(string hint) => new LayoutFraming(element, FrameLayout.WithFooter(hint));
	}

	extension(IRenderable content)
	{
		public ILayoutElement ToLayout() => new ContentFraming(content, FrameContent.Fill);

		public ILayoutElement ToCenteredLayout() => new ContentFraming(content, FrameContent.Center);
	}
}
