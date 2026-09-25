using Apparition.Mediation.Actuation.Actuators;
using Apparition.Presentation;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Sample.Components;

/// <summary>
/// A flow of a single scene where the user picks one of <paramref name="options"/>, then returns to the parent.
/// </summary>
internal sealed class Picker(IReadOnlyList<string> options, CreateProjector createProjector, ArrangeLayout arrange) : IFlow<Unit>
{
	public FlowWiring<Unit> Create(Application app)
	{
		var scene = app.AddScene(_ => CreateScene());
		return new FlowWiring<Unit>(scene, [ReturnRule.Always(scene)]);
	}

	private IScene<Unit> CreateScene()
	{
		var input = new Input<string>(new UpDownKeysSelector<string>(options));
		var widget = new Widget<string>(createProjector(options));
		return Scene.SingleStep(arrange(widget), input, [widget]);
	}
}
