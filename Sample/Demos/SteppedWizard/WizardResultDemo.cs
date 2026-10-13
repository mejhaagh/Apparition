using Apparition.Flows;
using Apparition.Types;

namespace Apparition.Sample.Demos.SteppedWizard;

internal sealed class WizardResultDemo : IFlow<MealOrder>
{
	private readonly Terminus<MealOrder> _terminus = new(order =>
		Scene.Message("Stepped wizard — your order", $"You ordered a {order.Size} pizza with {order.Topping}."));

	public FlowWiring<MealOrder> Create(Application app) => _terminus.Create(app);
}
