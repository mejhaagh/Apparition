using System.Reactive;

namespace Apparition.Routing;

internal delegate TIn RouteTransform<in TOut, out TIn>(TOut data)
	where TIn : notnull
	where TOut : notnull;

internal static class RouteTransform
{
	public static T Identity<T>(T x) => x;
	public static Unit Unit<TIn>(TIn x) => System.Reactive.Unit.Default;
}