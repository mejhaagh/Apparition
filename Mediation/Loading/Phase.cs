namespace Apparition.Mediation.Loading;

/// <summary>
/// A named phase of work, weighted against the other phases of the same work.
/// </summary>
public sealed record Phase(string Name, double Weight)
{
	public static Phase Of(string name) => Of(name, 1);

	public static Phase Of(string name, double weight)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weight);
		return new Phase(name, weight);
	}
}
