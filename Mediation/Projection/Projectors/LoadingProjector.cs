using Apparition.Mediation.Loading;
using Apparition.Spectre.Renderables;
using JetBrains.Annotations;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Apparition.Mediation.Projection.Projectors;

/// <summary>
/// Shows the current phase, a bar filled for the progress of all work, and how much of the current phase is done.
/// </summary>
[UsedImplicitly]
public sealed class LoadingProjector : IProjector<LoadingProgress>
{
	private const int BarWidth = 80;

	private LoadingProgress _progress = LoadingProgress.Start([Phase.Of(string.Empty)]);

	public IRenderable PresentInitial() => Present();

	public IRenderable PresentUpdate(LoadingProgress progress)
	{
		_progress = progress;
		return Present();
	}

	private Rows Present() => new(
		new Grid { Width = BarWidth }
			.AddColumn(new GridColumn { Padding = new Padding(0) })
			.AddColumn(new GridColumn { Padding = new Padding(0) }.RightAligned())
			.AddRow(
				new Text(_progress.Current.Phase.Name),
				new Text($"{_progress.Current.Done} / {_progress.Current.Total}")),
		new LoadingBar(_progress.GetProgress(), BarWidth));
}
