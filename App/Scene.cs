using Apparition.Mediation.Actuation.Actuators;
using Apparition.Mediation.Forms;
using Apparition.Mediation.Loading;
using Apparition.Mediation.Projection.Projectors;
using Apparition.Presentation;
using Apparition.Presentation.LayoutElements;
using Apparition.Presentation.Plans;
using Apparition.Presentation.Scenes;
using Apparition.Presentation.Types;
using Apparition.Types;
using JetBrains.Annotations;
using Spectre.Console;
using System.Globalization;
using System.Reactive;

namespace Apparition;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public static class Scene
{
    public static IScene<TKey> MenuSelection<TKey>(string title, IReadOnlyDictionary<TKey, string> options)
        where TKey : notnull
        => new Interactive<TKey>(MenuSelectionPlan(title, options));

    public static IScene<TResult> Stepped<T, TResult>(string title, IReadOnlyList<PlanningStepComponents<T>> steps, CombineResults<T, TResult> combine)
        where T : notnull
        where TResult : notnull
        => new Interactive<TResult>(SteppedPlan(title, steps, combine));

    public static IScene<Unit> SingleStep<T>(ILayoutElement layout, Input<T> input, IReadOnlyList<Widget<T>> widgets)
        where T : notnull
        => new Interactive<Unit>(new UnitStep<T>(layout, input, widgets));

    /// <summary>
    /// A scene that lets the user fill in <paramref name="entries"/> and completes with the result of
    /// <paramref name="combine"/> once the user submits.
    /// </summary>
    public static IScene<TResult> Form<TResult>(string title, IReadOnlyList<FormEntry> entries, Func<FormFields, TResult> combine)
        where TResult : notnull
        => new Interactive<TResult>(FormPlan(title, entries).Select(form => combine(form.Collect())));

    /// <summary>
    /// A scene that shows <paramref name="message"/> and completes once the user presses Enter.
    /// </summary>
    public static IScene<Unit> Message(string title, string message)
        => new Interactive<Unit>(new Acknowledgement(MessageLayout(title, message)));

    /// <summary>
    /// A scene that shows <paramref name="bars"/> as a horizontal bar graph, with values formatted by
    /// <paramref name="valueFormat"/> (defaults to integers), and completes once the user presses Enter.
    /// </summary>
    public static IScene<Unit> BarGraph(string title, IReadOnlyList<Bar> bars, string valueFormat = "N0")
        => BarGraph(title, bars, CultureInfo.CurrentCulture);

    /// <summary>
    /// A scene that shows <paramref name="bars"/> as a horizontal bar graph, with values formatted by
    /// <paramref name="valueFormat"/> for <paramref name="culture"/>, and completes once the user presses Enter.
    /// </summary>
    public static IScene<Unit> BarGraph(string title, IReadOnlyList<Bar> bars, CultureInfo culture, string valueFormat = "N0")
        => new Interactive<Unit>(new Acknowledgement(BarGraphLayout(title, bars, culture, valueFormat)));

    /// <summary>
    /// A scene that starts <paramref name="work"/> and shows its progress through <paramref name="phases"/>, as reported by
    /// <paramref name="updates"/>, and continues with its result. When the work fails, it shows the failure and aborts
    /// once the user presses Enter.
    /// </summary>
    public static IScene<Outcome<TOut>> Loading<TOut>(
        string title, IReadOnlyList<Phase> phases, IObservable<PhaseProgress> updates, Func<Task<TOut>> work)
        where TOut : notnull
    {
        var widget = new Widget<LoadingProgress>(new LoadingProjector());
        var layout = widget
            .ToCenteredLayout()
            .WithHeader(title);
        return new Interactive<Outcome<TOut>>(new FailureAcknowledgement<TOut>(
            new ProgressStep<TOut>(layout, widget, work, updates, LoadingProgress.Start(phases))
                .Select(Outcome<TOut>.Continue)));
    }

    /// <summary>
    /// A scene that starts <paramref name="work"/> and shows its progress through <paramref name="phases"/>, as reported
    /// by <paramref name="updates"/>, and continues with its result. When the work fails, it shows the failure and aborts
    /// once the user presses Enter. Pressing Escape cancels the work and aborts once it stops.
    /// </summary>
    public static IScene<Outcome<TOut>> Loading<TOut>(
        string title, IReadOnlyList<Phase> phases, IObservable<PhaseProgress> updates,
        Func<CancellationToken, Task<TOut>> work)
        where TOut : notnull
    {
        var widget = new Widget<LoadingProgress>(new LoadingProjector());
        var layout = widget
            .ToCenteredLayout()
            .WithHeader(title)
            .WithPressEscapeToCancel();
        return new Interactive<Outcome<TOut>>(new FailureAcknowledgement<TOut>(
            new Cancellable<TOut>(cancellation =>
                new ProgressStep<TOut>(layout, widget, () => work(cancellation), updates, LoadingProgress.Start(phases)))));
    }

    private static SingleStep<TKey> MenuSelectionPlan<TKey>(string title, IReadOnlyDictionary<TKey, string> options)
        where TKey : notnull
    {
        var keys = options.Keys.ToList();
        var input = new Input<TKey>(new UpDownKeysSelector<TKey>(keys));
        var widget = new Widget<TKey>(new MenuProjector<TKey>(keys, key => options[key]));
        var layout = widget
            .ToCenteredLayout()
            .WithHeader(title);
        return new SingleStep<TKey>(layout, input, [widget]);
    }

    private static SingleStep<FormState> FormPlan(string title, IReadOnlyList<FormEntry> entries)
    {
        var input = new Input<FormState>(new FormEditor(FormState.Start(entries)));
        var widget = new Widget<FormState>(new FormProjector(entries));
        var layout = widget
            .ToCenteredLayout()
            .WithHeader(title);
        return new SingleStep<FormState>(layout, input, [widget]);
    }

    private static ILayoutElement MessageLayout(string title, string message)
        => new Text(message)
            .ToCenteredLayout()
            .WithHeader(title)
            .WithPressEnterToContinue();

    private static ILayoutElement BarGraphLayout(string title, IReadOnlyList<Bar> bars, CultureInfo culture, string valueFormat)
    {
        const int graphWidth = 60;
        var graph = bars.Aggregate(
            new BarChart { Culture = culture }
                .Width(graphWidth)
                .UseValueFormatter((value, valueCulture) => value.ToString(valueFormat, valueCulture)),
            (chart, bar) => chart.AddItem(Markup.Escape(bar.Label), bar.Value, bar.Color));
        return graph
            .ToCenteredLayout()
            .WithHeader(title)
            .WithPressEnterToContinue();
    }

    private static IPlan<TResult> SteppedPlan<T, TResult>(string title, IReadOnlyList<PlanningStepComponents<T>> stepsComponents, CombineResults<T, TResult> combine)
        where T : notnull
        where TResult : notnull
    {
        var steps = new List<IPlan<T>>();
        var allRows = new List<ILayoutElement>();
        foreach (var step in stepsComponents)
        {
            var widgets = step.Projectors
                .Select(projector => new Widget<T>(projector))
                .ToArray();
            allRows.Add(new HorizontalStack([.. widgets]));
            var layout = new VerticalStack([.. allRows]).WithHeader(title);
            steps.Add(new SingleStep<T>(layout, step.Input, widgets));
        }
        return steps.ToSequence(combine);
    }
}
