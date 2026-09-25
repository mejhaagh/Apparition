using Apparition.Mediation.Actuation.Actuators;
using Apparition.Mediation.Projection.Projectors;
using Apparition.Presentation;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Sample.Components;

internal sealed class Picker(IReadOnlyList<string> options, CreateProjector createProjector)
{
	public Picker(IReadOnlyList<string> options)
		: this(options, choices => new MenuProjector<string>(choices, choice => choice))
	{
	}

	public FlowWiring<Unit> Build(Application app, ArrangeLayout arrange)
	{
		var scene = app.AddScene(_ => CreateScene(arrange));
		return new FlowWiring<Unit>(scene, [ReturnRule.Always(scene)]);
	}

	private IScene<Unit> CreateScene(ArrangeLayout arrange)
	{
		var input = new Input<string>(new UpDownKeysSelector<string>(options));
		var widget = new Widget<string>(createProjector(options));
		return Scene.SingleStep(arrange(widget), input, [widget]);
	}
}
