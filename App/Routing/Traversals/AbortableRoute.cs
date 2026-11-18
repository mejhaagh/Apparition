using Apparition.Presentation.Types;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Routing.Traversals;

internal sealed class AbortableRoute<T>(NodeKey proceed, NodeKey abort) : ITraversal
	where T : notnull
{
	public RoutingState ToNext(object data) => ((Outcome<T>)data).PlanNext(
		value => new RoutingState(proceed, value),
		() => new RoutingState(abort, Unit.Default));
}
