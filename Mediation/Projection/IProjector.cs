using Spectre.Console.Rendering;

namespace Apparition.Mediation.Projection;

public interface IProjector<in T>
	where T : notnull
{
	IRenderable PresentInitial();
	IRenderable PresentUpdate(T item);
}
