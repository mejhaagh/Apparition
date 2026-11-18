using Spectre.Console;

namespace Apparition.Types;

/// <summary>
/// A labelled, coloured bar of a bar graph. Its value is never negative.
/// </summary>
public sealed record Bar(string Label, double Value, Color Color)
{
	public static Bar Of(string label, double value) => Of(label, value, Color.Default);

	public static Bar Of(string label, double value, Color color)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(value);
		return new Bar(label, value, color);
	}
}
