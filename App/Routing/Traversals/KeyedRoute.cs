using System.Reactive;
using Apparition.Types;

namespace Apparition.Routing.Traversals;

internal sealed class KeyedRoute<TOut, TKey, TIn>(
	TKey key, NodeKey destination,
	RouteTransform<TOut, TKey> getKey, RouteTransform<TOut, TIn> getInput,
	ITraversal toExtend) : ITraversal
	where TOut : notnull
	where TKey : notnull
	where TIn : notnull
{
	public RoutingState ToNext(object data) => ToNext((TOut)data);

	private RoutingState ToNext(TOut data)
		=> getKey(data).Equals(key)
			? new RoutingState(destination, getInput(data))
			: toExtend.ToNext(data);
}

internal static class KeyedRoute
{
	public static KeyedRoute<TKey, TKey, Unit> To<TKey>(TKey key, ISceneInput<Unit> to, ITraversal toExtend)
		where TKey : notnull
		=> new(key, to.Node, RouteTransform.Identity, RouteTransform.Unit, toExtend);
}
