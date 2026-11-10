using Spectre.Console;
using Spectre.Console.Rendering;

namespace Apparition.Presentation.LayoutElements.Frames;

internal delegate Layout FrameContent(IRenderable content);

internal static class FrameContentExtensions
{
	extension(FrameContent)
	{
		public static Layout Fill(IRenderable renderable) => new(renderable);

		public static Layout Center(IRenderable renderable)
			=> FrameContent.Align(renderable, HorizontalAlignment.Center, VerticalAlignment.Middle);

		public static Layout Align(IRenderable renderable, HorizontalAlignment horizontal, VerticalAlignment vertical)
			=> new(new Align(renderable, horizontal, vertical));
	}
}
