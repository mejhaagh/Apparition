using System.Reactive;

namespace Apparition.Configuration;

internal delegate TIn RouteTransform<in TOut, out TIn>(TOut data)
	where TIn : notnull
	where TOut : notnull;

internal static class RouteTransform
{
	public static T None<T>(T x) => x;
	public static Unit Unit<TIn>(TIn x) => System.Reactive.Unit.Default;
}