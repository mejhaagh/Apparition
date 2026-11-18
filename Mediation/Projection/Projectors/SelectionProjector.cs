using Apparition.Mediation.Types;
using JetBrains.Annotations;
using Apparition.Spectre;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Apparition.Mediation.Projection.Projectors;

[UsedImplicitly]
public abstract class SelectionProjector<T>(string selectionTitle, IReadOnlyList<T> items) : IProjector<T>
	where T : notnull
{
	private Highlight<T> _highlight = Highlight<T>.None;

	public string SelectionTitle { get; } = selectionTitle;
	public IReadOnlyList<T> Items { get; } = items;

	private Dictionary<T, string> Labels => field ??= Items.ToDictionary(item => item, LabelFor);

	public abstract string LabelFor(T item);

	public IRenderable PresentInitial() => Present();

	public IRenderable PresentUpdate(T item)
	{
		_highlight = Highlight<T>.On(item);
		return Present();
	}

	private IRenderable Present()
	{
		var rows = Items.Select(each => _highlight.Marks(each)
			? new Markup($"[bold]> {Labels[each]}[/]")
			: new Markup($"  {Labels[each]}"));
		return rows
			.ToRows()
			.InPanel(($"[bold]{SelectionTitle}[/]"));
	}
}
