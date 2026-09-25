using System.Reactive;

namespace Apparition.Types;

public abstract record ReturnRule
{
	private ReturnRule() { }

	public static ReturnRule Always(ISceneOutput<Unit> from) => new AlwaysCase(from);

	public static ReturnRule On<TKey>(TKey key, ISceneOutput<TKey> from)
		where TKey : struct
		=> new OnKeyCase<TKey>(key, from);

	internal abstract void ConnectTo(Application app, ISceneInput<Unit> parent);

	private sealed record AlwaysCase(ISceneOutput<Unit> From) : ReturnRule
	{
		internal override void ConnectTo(Application app, ISceneInput<Unit> parent) => app.Connect(From, parent);
	}

	private sealed record OnKeyCase<TKey>(TKey Key, ISceneOutput<TKey> From) : ReturnRule
		where TKey : struct
	{
		internal override void ConnectTo(Application app, ISceneInput<Unit> parent) => app.ConnectKeyed(Key, From, parent);
	}
}
