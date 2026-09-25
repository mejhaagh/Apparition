using Apparition.Types;

namespace Apparition;

/// <summary>
/// Describes one or more connected scenes, and how they are wired into existing scenes.
/// </summary>
public interface IFlow<TIn>
	where TIn : notnull
{
	FlowWiring<TIn> Create(Application app);
}
