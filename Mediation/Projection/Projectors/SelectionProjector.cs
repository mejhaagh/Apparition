using JetBrains.Annotations;
using Apparition.Spectre;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Apparition.Mediation.Projection.Projectors;

[UsedImplicitly]
public abstract class SelectionProjector<T>(string selectionTitle, IReadOnlyList<T> items) : IProjector<T>
	where T : notnull
{
	public string SelectionTitle { get; } = selectionTitle;
	public IReadOnlyList<T> Items { get; } = items;

	private Dictionary<T, string> Labels => field ??= Items.ToDictionary(item => item, LabelFor);

	public abstract string LabelFor(T item);

	public IRenderable PresentInitial() => new Markup(string.Empty);

	public IRenderable PresentUpdate(T item)
	{
		var rows = Items.Select(each => each.Equals(item)
			? new Markup($"[bold]> {Labels[each]}[/]")
			: new Markup($"  {Labels[each]}"));
		return rows
			.ToRows()
			.InPanel(($"[bold]{SelectionTitle}[/]"));
	}
}
