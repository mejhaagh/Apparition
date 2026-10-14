using Apparition.Flows;
using Apparition.Mediation.Actuation.Actuators;
using Apparition.Mediation.Projection.Projectors;
using Apparition.Presentation;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Sample.Demos;

internal static class SteppedWizardDemo
{
	private static readonly IReadOnlyList<string> Sizes = ["Small", "Medium", "Large"];
	private static readonly IReadOnlyList<string> Toppings = ["Cheese", "Pepperoni", "Veggie"];

	public static IFlow<Unit> Create() => new Continuation<Unit, MealOrder>(_ => CreateSteps(), Result());

	private static IScene<MealOrder> CreateSteps() => Scene.Stepped<string, MealOrder>(
		"Stepped wizard — build a pizza",
		[
			Step(Sizes),
			Step(Toppings)
		],
		results => new MealOrder(results[0], results[1]));

	private static Terminus<MealOrder> Result() => new(order =>
		Scene.Message("Stepped wizard — your order", $"You ordered a {order.Size} pizza with {order.Topping}."));

	private static PlanningStepComponents<string> Step(IReadOnlyList<string> options) => new(
		new Input<string>(new UpDownKeysSelector<string>(options)),
		[new MenuProjector<string>(options, option => option)]);

	private sealed record MealOrder(string Size, string Topping);
}
