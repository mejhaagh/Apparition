using Apparition.Types;

namespace Apparition.Configuration.Traversals;

internal static class Route
{
	public static Route<T, T> To<T>(ISceneInput<T> to)
		where T : notnull
		=> new(to.Node, RouteTransform.None);
}

internal sealed class Route<TOut, TIn>(NodeKey destination, RouteTransform<TOut, TIn> transform) : ITraversal
	where TOut : notnull
	where TIn : notnull
{
	public RoutingState ToNext(object data) => new(destination, transform((TOut)data));
}