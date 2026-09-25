using Apparition.Types;
using System.Reactive;

namespace Apparition.Flows;

public sealed class Exit : IFlow<Unit>
{
	public FlowWiring<Unit> Create(Application app) => FlowWiring.GoTo(Application.ExitNode);
}
