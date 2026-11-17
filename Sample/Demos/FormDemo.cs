using Apparition.Flows;
using Apparition.Mediation.Forms;
using Apparition.Presentation;
using Apparition.Types;
using Spectre.Console;
using System.Collections.Immutable;
using System.Reactive;

namespace Apparition.Sample.Demos;

internal static class FormDemo
{
    private static readonly IReadOnlyDictionary<char, string> Fruits = new Dictionary<char, string>
    {
        ['A'] = "Apple",
        ['B'] = "Banana",
        ['C'] = "Cantaloupe"
    };

    public static IFlow<Unit> Create() => new Continuation<Unit, ImmutableArray<Bar>>(_ => CreateForm(), Result());

    private static IScene<ImmutableArray<Bar>> CreateForm()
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
            fields => HighlightFavourite(
                [.. bars.Select(bar => Bar.Of(fields.Read(bar.Category), fields.Read(bar.Value)))],
                fields.Read(favourite)));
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
}
