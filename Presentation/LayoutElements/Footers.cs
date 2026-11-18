namespace Apparition.Presentation.LayoutElements;

/// <summary>
/// The standard footers that tell the user which key does what.
/// </summary>
public static class Footers
{
	extension(ILayoutElement element)
	{
		public ILayoutElement WithPressEnterToContinue() => element.WithFooter("Press Enter to continue");

		public ILayoutElement WithPressEscapeToCancel() => element.WithFooter("Press Escape to cancel");
	}
}
