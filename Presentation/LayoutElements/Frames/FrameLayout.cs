using Apparition.Spectre;
using Spectre.Console;

namespace Apparition.Presentation.LayoutElements.Frames;

internal delegate Layout FrameLayout(Layout layout);

internal static class FrameLayoutExtensions
{
	extension(FrameLayout)
	{
		public static FrameLayout WithHeader(string title)
			=> layout => Composing.HeaderPage(title, layout);

		public static FrameLayout WithFooter(string hint)
			=> layout => Composing.FooterPage(layout, hint);
	}
}
