using System.Reactive;

namespace Apparition;

/// <summary>
/// Consumes the navigation of an application, described by its root flow.
/// </summary>
public interface IHost
{
	/// <summary>
	/// Starts consuming the navigation that begins at <paramref name="root"/>.
	/// Returning from <paramref name="root"/> exits the application.
	/// </summary>
	void Start(IFlow<Unit> root);
}
