using Apparition.Flows;
using Apparition.Mediation.Forms;
using Apparition.Presentation;
using System.Reactive;

namespace Apparition.Sample.Demos;

internal static class FormDemo
{
	private static readonly IReadOnlyList<string> DefaultCategories = ["Apples", "Pears", "Plums"];

	public static IFlow<Unit> Create() => new Continuation<Unit, ChartData>(_ => CreateForm(), Result());

	private static IScene<ChartData> CreateForm()
	{
		var bars = DefaultCategories
			.Select(category => (Category: Field.Text(), Value: Field.Number(), Default: category))
			.ToList();
		var entries = bars
			.SelectMany((bar, index) => new[]
			{
				FormEntry.Of($"Category {index + 1}", bar.Category, bar.Default),
				FormEntry.Of($"Value {index + 1}", bar.Value)
			})
			.ToList();
		return Scene.Form(
			"Form — enter the bars of a chart",
			entries,
			fields => new ChartData([.. bars.Select(bar => new Bar(fields.Read(bar.Category), fields.Read(bar.Value)))]));
	}

	private static Terminus<ChartData> Result() => new(chart => Scene.Message(
		"Form — your chart data",
		string.Join(Environment.NewLine, chart.Bars.Select(bar => $"{bar.Category}: {bar.Value}"))));

	private sealed record ChartData(IReadOnlyList<Bar> Bars);

	private sealed record Bar(string Category, int Value);
}
