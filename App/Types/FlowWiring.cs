using System.Reactive;

namespace Apparition.Types;

public sealed record FlowWiring<TIn>(ISceneInput<TIn> Start, IReadOnlyList<ReturnRule> Returns)
	where TIn : notnull;

public static class FlowWiring
{
	public static FlowWiring<TIn> GoTo<TIn>(ISceneInput<TIn> target)
		where TIn : notnull
		=> new(target, []);

	/// <summary>
	/// Wiring of a single-scene flow that starts at <paramref name="scene"/> and returns once it is done.
	/// </summary>
	public static FlowWiring<TIn> ReturnAfter<TIn>(SceneHandle<TIn, Unit> scene)
		where TIn : notnull
		=> new(scene, [ReturnRule.After(scene)]);

	/// <summary>
	/// Wiring of a single-scene flow that starts at <paramref name="scene"/> and returns when it outputs <paramref name="key"/>.
	/// </summary>
	public static FlowWiring<TIn> ReturnOn<TIn, TKey>(TKey key, SceneHandle<TIn, TKey> scene)
		where TIn : notnull
		where TKey : struct
		=> new(scene, [ReturnRule.On(key, scene)]);
}
