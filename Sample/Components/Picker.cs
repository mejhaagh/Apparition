using Apparition.Mediation.Actuation.Actuators;
using Apparition.Presentation;
using System.Reactive;

namespace Apparition.Sample.Components;

internal static class Picker
{
	/// <summary>
	/// A scene where the user picks one of <paramref name="options"/>.
	/// </summary>
	public static IScene<Unit> Create(IReadOnlyList<string> options, CreateProjector createProjector, ArrangeLayout arrange)
	{
		var input = new Input<string>(new UpDownKeysSelector<string>(options));
		var widget = new Widget<string>(createProjector(options));
		return Scene.SingleStep(arrange(widget), input, [widget]);
	}
}
