using Apparition.Flows;
using Apparition.Mediation.Forms;
using Apparition.Presentation;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Sample.Demos;

internal static class FormDemo
{
	private static readonly IReadOnlyList<string> DefaultCategories = ["Apples", "Pears", "Plums"];

	public static IFlow<Unit> Create() => new Continuation<Unit, ChartData>(_ => CreateForm(), Result());

	private static IScene<ChartData> CreateForm()
	{
		var bars = DefaultCategories
			.Select(category => (Category: Field.Text(), Value: Field.Natural(), Default: category))
			.ToList();
		var favourite = Field.Choice(new Dictionary<char, string> { ['A'] = "Apple", ['B'] = "Banana", ['C'] = "Cantaloupe" });
		var entries = bars
			.SelectMany((bar, index) => new[]
			{
				FormEntry.Of($"Category {index + 1}", bar.Category, bar.Default),
				FormEntry.Of($"Value {index + 1}", bar.Value)
			})
			.Append(FormEntry.Of("Favourite fruit [A]pple/[B]anana/[C]antaloupe", favourite))
			.ToList();
		return Scene.Form(
			"Form — enter the bars of a chart",
			entries,
			fields => new ChartData(
				[.. bars.Select(bar => Bar.Of(fields.Read(bar.Category), fields.Read(bar.Value)))],
				fields.Read(favourite)));
	}

	private static Terminus<ChartData> Result() => new(chart => Scene.BarGraph($"Form — your chart, favourite fruit: {chart.FavouriteFruit}", chart.Bars));

	private sealed record ChartData(IReadOnlyList<Bar> Bars, string FavouriteFruit);
}
