using Apparition.Flows;

namespace Apparition.Sample.Demos.SteppedWizard;

internal static class WizardResultDemo
{
	public static IFlow<MealOrder> Create() => new Terminus<MealOrder>(order =>
		Scene.Message("Stepped wizard — your order", $"You ordered a {order.Size} pizza with {order.Topping}."));
}
