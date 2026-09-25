using Apparition.Types;

namespace Apparition;

/// <summary>
/// Describes a part of the application's navigation: the connected scenes it consists of, where it starts, and how it returns.
/// A flow may consist of no scenes of its own, and instead lead into an existing one.
/// </summary>
public interface IFlow<TIn>
	where TIn : notnull
{
	/// <summary>
	/// Registers the scenes of this flow and their connections in <paramref name="app"/>.
	/// The returned wiring tells the caller where the flow starts and how it returns, so the caller can connect it to its own scenes.
	/// </summary>
	FlowWiring<TIn> Create(Application app);
}
