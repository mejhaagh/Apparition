using JetBrains.Annotations;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Apparition.Mediation.Projection.Projectors;

[UsedImplicitly]
public sealed class MenuProjector<T>(IReadOnlyList<T> options, Func<T, string> nameOf) : IProjector<T>
	where T : notnull
{
	public IRenderable PresentInitial() => new Markup(string.Empty);

	public IRenderable PresentUpdate(T current)
		=> new Rows(options.Select(item => RenderRow(current, item)));

	private Markup RenderRow(T current, T item) => new Markup(
		item.Equals(current)
			? $"[bold]🖛  {Markup.Escape(nameOf(item))}  🖚[/]"
			: $"   {Markup.Escape(nameOf(item))}   ")
		.Centered();
}
