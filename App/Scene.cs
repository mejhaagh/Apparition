using Apparition.Types;
using JetBrains.Annotations;
using Apparition.Mediation.Actuation.Actuators;
using Apparition.Mediation.Projection.Projectors;
using Apparition.Presentation;
using Apparition.Presentation.LayoutElements;
using Apparition.Presentation.Plans;
using Apparition.Presentation.Scenes;
using System.Reactive;

namespace Apparition;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public static class Scene
{
	public static CreateScene<Unit, TKey> MenuSelection<TKey>(string title, IReadOnlyDictionary<TKey, string> options)
		where TKey : notnull
		=> _ => new Interactive<TKey>(MenuSelectionPlan(title, options));

	public static IScene<TResult> Stepped<T, TResult>(string title, IReadOnlyList<PlanningStepComponents<T>> steps, CombineResults<T, TResult> combine)
		where T : notnull
		where TResult : notnull
		=> new Interactive<TResult>(SteppedPlan(title, steps, combine));

	public static IScene<Unit> SingleStep<T>(ILayoutElement layout, Input<T> input, IReadOnlyList<Widget<T>> widgets)
		where T : notnull
		=> new Interactive<Unit>(new UnitStep<T>(layout, input, widgets));

	private static SingleStep<TKey> MenuSelectionPlan<TKey>(string title, IReadOnlyDictionary<TKey, string> options)
		where TKey : notnull
	{
		var keys = options.Keys.ToList();
		var input = new Input<TKey>(new UpDownKeysSelector<TKey>(keys));
		var widget = new Widget<TKey>(new MenuProjector<TKey>(keys, key => options[key]));
		var layout = widget.ToCenteredLayout().WithHeader(title);
		return new SingleStep<TKey>(layout, input, [widget]);
	}

	private static IPlan<TResult> SteppedPlan<T, TResult>(string title, IReadOnlyList<PlanningStepComponents<T>> stepsComponents, CombineResults<T, TResult> combine)
		where T : notnull
		where TResult : notnull
	{
		var steps = new List<IPlan<T>>();
		var allRows = new List<ILayoutElement>();
		foreach (var step in stepsComponents)
		{
			var widgets = step.Widgets
				.Select(projector => new Widget<T>(projector))
				.ToArray();
			allRows.Add(new HorizontalStack([.. widgets]));
			var layout = new VerticalStack([.. allRows]).WithHeader(title);
			steps.Add(new SingleStep<T>(layout, step.Input, widgets));
		}
		return steps.ToSequence(combine);
	}
}
