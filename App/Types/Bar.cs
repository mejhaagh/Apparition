namespace Apparition.Types;

/// <summary>
/// A labelled bar of a bar graph. Its value is never negative.
/// </summary>
public sealed record Bar(string Label, int Value)
{
	public static Bar Of(string label, int value)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(value);
		return new Bar(label, value);
	}
}
