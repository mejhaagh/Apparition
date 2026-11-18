using Apparition.Flows;
using Apparition.Mediation.Forms;
using Apparition.Mediation.Loading;
using Apparition.Presentation;
using Apparition.Presentation.Types;
using Apparition.Types;
using Spectre.Console;
using System.Collections.Immutable;
using System.Reactive;
using System.Reactive.Subjects;

namespace Apparition.Sample.Demos;

internal static class FormDemo
{
    private static readonly IReadOnlyDictionary<char, string> Fruits = new Dictionary<char, string>
    {
        ['A'] = "Apple",
        ['B'] = "Banana",
        ['C'] = "Cantaloupe"
    };

    private static readonly Phase Downloading = Phase.Of("Downloading fruit", 10);
    private static readonly Phase Tallying = Phase.Of("Tallying fruit", 3);
    private static readonly Phase Highlighting = Phase.Of("Highlighting the favourite");

    public static IFlow<Unit> Create() => new Continuation<Unit, FruitSurvey>(
        _ => CreateForm(),
        new AbortableContinuation<FruitSurvey, ImmutableArray<Bar>>(Analyse, Result()));

    private static IScene<FruitSurvey> CreateForm()
    {
        var bars = Fruits.Values
            .Select(category => (Category: Field.Text(), Value: Field.Natural(), Default: category))
            .ToList();
        var favourite = Field.Choice(Fruits);
        var entries = bars
            .SelectMany((bar, index) => new[]
            {
                FormEntry.Of($"Category {index + 1}", bar.Category, bar.Default),
                FormEntry.Of($"Value {index + 1}", bar.Value)
            })
            .Append(FormEntry.Of("Favourite fruit [A]pple/[B]anana/[C]antaloupe", favourite))
            .ToList();
        return Scene.Form(
            "Form — enter fruit data",
            entries,
            fields => new FruitSurvey(
                [.. bars.Select(bar => Bar.Of(fields.Read(bar.Category), fields.Read(bar.Value)))],
                fields.Read(favourite)));
    }

    private static IScene<Outcome<ImmutableArray<Bar>>> Analyse(FruitSurvey survey)
    {
        var progress = new Subject<PhaseProgress>();
        return Scene.Loading(
            "Form — analysing fruit data",
            [Downloading, Tallying, Highlighting],
            progress,
            cancellation => AnalyseSlowly(survey, progress, cancellation));
    }

    /// <summary>
    /// Pretends that analysing the survey is heavy work, so the loading screen has something to show.
    /// </summary>
    private static async Task<ImmutableArray<Bar>> AnalyseSlowly(
        FruitSurvey survey, IObserver<PhaseProgress> progress, CancellationToken cancellation)
    {
        for (int i = 0; i < 100; i++)
        {
            progress.OnNext(PhaseProgress.Of(Downloading, i, 100));
            await Task.Delay(TimeSpan.FromMilliseconds(10), cancellation);
        }
        for (int i = 0; i < survey.Bars.Length; i++)
        {
            progress.OnNext(PhaseProgress.Of(Tallying, i, survey.Bars.Length));
            TimeSpan tallyDuration = TimeSpan.FromMilliseconds(500 + survey.Bars[i].Value * 10);
            await Task.Delay(tallyDuration, cancellation);
        }
        progress.OnNext(PhaseProgress.Of(Highlighting, 0, 1));
        await Task.Delay(TimeSpan.FromMilliseconds(1000), cancellation);
        progress.OnNext(PhaseProgress.Of(Highlighting, 1, 1));
        return HighlightFavourite(survey.Bars, survey.Favourite);
    }

    private static ImmutableArray<Bar> HighlightFavourite(IReadOnlyList<Bar> bars, string favourite)
        => bars.Any(bar => bar.Label == favourite)
            ?
            [
                .. bars.Select(bar => bar.Label == favourite
                    ? bar with { Color = Color.LightGoldenrod1 }
                    : bar)
            ]
            :
            [
                .. bars, Bar.Of(favourite, 0, Color.LightGoldenrod1)
            ];

    private static Terminus<ImmutableArray<Bar>> Result() => new(bars => Scene.BarGraph("Form - important fruit statistics", bars));

    private sealed record FruitSurvey(ImmutableArray<Bar> Bars, string Favourite);
}
