using Apparition.Types;
using System.Reactive;

namespace Apparition.Sample.Demos.SteppedWizard;

internal sealed class WizardResultDemo : IFlow<MealOrder>
{
	public FlowWiring<MealOrder> Create(Application app)
	{
		var result = app.AddScene<MealOrder, Unit>(order =>
			Scene.Message("Stepped wizard — your order", $"You ordered a {order.Size} pizza with {order.Topping}."));
		return FlowWiring.ReturnAfter(result);
	}
}
