using Apparition.Mediation.Projection;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Apparition.Presentation.Tests.Mocking;

internal sealed class StubProjector<T> : IProjector<T>
	where T : notnull
{
	public IRenderable InitialPresentation { get; set; } = new Markup("Initial");
	public Func<T, IRenderable> UpdatePresentation { get; set; } = value => new Markup($"{value}");

	public IRenderable PresentInitial() => InitialPresentation;

	public IRenderable PresentUpdate(T item) => UpdatePresentation(item);
}
