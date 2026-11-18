using Apparition.Mediation.Types;
using JetBrains.Annotations;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Apparition.Mediation.Projection.Projectors;

[UsedImplicitly]
public sealed class MenuProjector<T>(IReadOnlyList<T> options, Func<T, string> nameOf) : IProjector<T>
	where T : notnull
{
	private Highlight<T> _highlight = Highlight<T>.None;

	public IRenderable PresentInitial() => Present();

	public IRenderable PresentUpdate(T current)
	{
		_highlight = Highlight<T>.On(current);
		return Present();
	}

	private Rows Present() => new(options.Select(RenderRow));

	private Markup RenderRow(T item) => new Markup(
		_highlight.Marks(item)
			? $"[bold]🖛  {Markup.Escape(nameOf(item))}  🖚[/]"
			: $"   {Markup.Escape(nameOf(item))}   ")
		.Centered();
}
