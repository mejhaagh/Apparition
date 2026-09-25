using Apparition.Flows;
using Apparition.Mediation.Actuation.Actuators;
using Apparition.Mediation.Projection.Projectors;
using Apparition.Presentation;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Sample.Demos.SteppedWizard;

internal sealed class SteppedWizardDemo : IFlow<Unit>
{
	private static readonly IReadOnlyList<string> Sizes = ["Small", "Medium", "Large"];
	private static readonly IReadOnlyList<string> Toppings = ["Cheese", "Pepperoni", "Veggie"];

	public FlowWiring<Unit> Create(Application app)
	{
		var wizard = new Continuation<Unit, MealOrder>(
			_ => CreateSteps(),
			new WizardResultDemo());
		return wizard.Create(app);
	}

	private static IScene<MealOrder> CreateSteps() => Scene.Stepped<string, MealOrder>(
		"Stepped wizard — build a pizza",
		[
			Step(Sizes),
			Step(Toppings)
		],
		results => new MealOrder(results[0], results[1]));

	private static PlanningStepComponents<string> Step(IReadOnlyList<string> options)
		=> new(new Input<string>(new UpDownKeysSelector<string>(options)), [new MenuProjector<string>(options, option => option)]);
}
