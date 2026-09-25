using Apparition.Types;
using System.Reactive;

namespace Apparition.Sample.Demos.SteppedWizard;

internal static class WizardResultDemo
{
	private static readonly IReadOnlyDictionary<ContinueKey, string> Options = new Dictionary<ContinueKey, string>
	{
		[ContinueKey.Continue] = "Continue",
	};

	extension(Application app)
	{
		public ISceneInput<MealOrder> CreateWizardResultDemo(ISceneInput<Unit> parent)
		{
			var result = app.AddScene<MealOrder, ContinueKey>(order => 
				Scene.MenuSelection(
						$"You ordered a {order.Size} pizza with {order.Topping} — continue?",
						Options)
					.Invoke(Unit.Default));
			app.AddOptionalRoute(ContinueKey.Continue, result, parent);
			return result;
		}
	}

	private enum ContinueKey
	{
		Continue
	}
}
