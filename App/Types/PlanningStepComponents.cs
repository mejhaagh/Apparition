using Apparition.Mediation.Projection;
using Apparition.Presentation;

namespace Apparition.Types;

public sealed record PlanningStepComponents<T>(Input<T> Input, IReadOnlyList<IProjector<T>> Widgets) where T : notnull;
