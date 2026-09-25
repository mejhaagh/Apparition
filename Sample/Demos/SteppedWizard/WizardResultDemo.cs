using Apparition.Types;

namespace Apparition.Sample.Demos.SteppedWizard;

internal sealed class WizardResultDemo : IFlow<MealOrder>
{
	private static readonly IReadOnlyDictionary<Key, string> Options = new Dictionary<Key, string>
	{
		[Key.Continue] = "Continue",
	};

	public FlowWiring<MealOrder> Create(Application app)
	{
		var result = app.AddScene<MealOrder, Key>(order =>
			Scene.MenuSelection($"You ordered a {order.Size} pizza with {order.Topping} — continue?", Options));
		return new FlowWiring<MealOrder>(result, [ReturnRule.On(Key.Continue, result)]);
	}

	private enum Key
	{
		Continue
	}
}
