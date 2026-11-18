namespace Apparition.Presentation.Types;

/// <summary>
/// The output of a scene that either continues with a value or aborts.
/// </summary>
public abstract record Outcome<T>
	where T : notnull
{
	private Outcome() { }

	public static Outcome<T> Abort { get; } = new AbortCase();

	public static Outcome<T> Continue(T value) => new ContinueCase(value);

	public abstract TResult PlanNext<TResult>(Func<T, TResult> onContinue, Func<TResult> onAbort);

	private sealed record ContinueCase(T Value) : Outcome<T>
	{
		public override TResult PlanNext<TResult>(Func<T, TResult> onContinue, Func<TResult> onAbort) => onContinue(Value);
	}

	private sealed record AbortCase : Outcome<T>
	{
		public override TResult PlanNext<TResult>(Func<T, TResult> onContinue, Func<TResult> onAbort) => onAbort();
	}
}
