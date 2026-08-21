using Spectre.Console;

namespace Apparition.Spectre;

internal static class Styling
{
	extension(Style style)
	{
		public Style Decorate(Decoration decoration) => style with { Decoration = style.Decoration | decoration };
	}
}
