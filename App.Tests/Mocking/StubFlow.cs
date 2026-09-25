using Apparition.Types;

namespace Apparition.Tests.Mocking;

internal sealed class StubFlow<TIn>(FlowWiring<TIn> wiring) : IFlow<TIn>
	where TIn : notnull
{
	public FlowWiring<TIn> Create(Application app) => wiring;
}
