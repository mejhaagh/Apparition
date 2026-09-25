using Apparition.Types;

namespace Apparition.Sample.Demos.SteppedWizard;

internal sealed class WizardResultDemo : IFlow<MealOrder>
{
	private static readonly IReadOnlyDictionary<ContinueKey, string> Options = new Dictionary<ContinueKey, string>
	{
		[ContinueKey.Continue] = "Continue",
	};

	public FlowWiring<MealOrder> Create(Application app)
	{
		var result = app.AddScene<MealOrder, ContinueKey>(order =>
			Scene.MenuSelection($"You ordered a {order.Size} pizza with {order.Topping} — continue?", Options));
		return new FlowWiring<MealOrder>(result, [ReturnRule.On(ContinueKey.Continue, result)]);
	}

	private enum ContinueKey
	{
		Continue
	}
}
