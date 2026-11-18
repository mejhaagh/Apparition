namespace Apparition.Mediation.Types;

internal abstract record Highlight<T>
	where T : notnull
{
	public static Highlight<T> None { get; } = new NoneCase();

	public static Highlight<T> On(T item) => new OnCase(item);

	public abstract bool Marks(T item);

	private sealed record NoneCase : Highlight<T>
	{
		public override bool Marks(T item) => false;
	}

	private sealed record OnCase(T Item) : Highlight<T>
	{
		public override bool Marks(T item) => Item.Equals(item);
	}
}
