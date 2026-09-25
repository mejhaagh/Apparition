using Apparition.Mediation.Projection;

namespace Apparition.Sample.Components;

internal delegate IProjector<string> CreateProjector(IReadOnlyList<string> options);
