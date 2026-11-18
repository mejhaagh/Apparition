namespace Apparition.Mediation.Loading;

/// <summary>
/// How many of the <see cref="Total"/> units of work of <see cref="Phase"/> are done.
/// </summary>
public sealed record PhaseProgress(Phase Phase, int Done, int Total)
{
	public static PhaseProgress Of(Phase phase, int done, int total)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(total);
		ArgumentOutOfRangeException.ThrowIfNegative(done);
		ArgumentOutOfRangeException.ThrowIfGreaterThan(done, total);
		return new PhaseProgress(phase, done, total);
	}
}
