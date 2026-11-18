using System.Collections.Immutable;

namespace Apparition.Mediation.Loading;

/// <summary>
/// The progress of work that runs through its phases in order: the latest progress of the current phase,
/// with every earlier phase counted as complete.
/// </summary>
public sealed record LoadingProgress(ImmutableList<Phase> Phases, PhaseProgress Current)
{
    public static LoadingProgress Start(IReadOnlyList<Phase> phases) => phases.Count == 0
        ? throw new ArgumentException("Work needs at least one phase.", nameof(phases))
        : new LoadingProgress([.. phases], PhaseProgress.Of(phases[0], 0, 1));
}

public static class ProgressReporting
{
    extension(LoadingProgress progress)
    {
        /// <summary>
        /// Updates the progress according to an updated phase from <paramref name="update"/>.
        /// </summary>
        /// <exception cref="ArgumentException">The phase of <paramref name="update"/> was not declared.</exception>
        public LoadingProgress Update(PhaseProgress update)
        {
            int phase = progress.Phases.IndexOf(update.Phase);
            if (phase < 0)
                throw new ArgumentException($"Phase '{update.Phase.Name}' was not declared.", nameof(update));
            int current = progress.Phases.IndexOf(progress.Current.Phase);
            bool isNextPhase = phase > current;
            bool isUpdated = phase == current &&
                             update.GetProgress() >= progress.Current.GetProgress();
            return isNextPhase || isUpdated
                ? progress with { Current = update }
                : progress;
        }

        /// <summary>
        /// The fraction of all work that is done, from 0 to 1, with each phase counting by its weight.
        /// </summary>
        public double GetProgress()
        {
            double completed = progress.Phases
                .TakeWhile(phase => phase != progress.Current.Phase)
                .Sum(phase => phase.Weight);
            return (completed + progress.Current.Phase.Weight * progress.Current.GetProgress())
                / progress.Phases.Sum(phase => phase.Weight);
        }
    }

    extension(PhaseProgress phaseProgress)
    {
        private double GetProgress() => (double)phaseProgress.Done / phaseProgress.Total;
    }
}
