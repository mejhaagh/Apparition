using Apparition;
using Apparition.Flows;
using Apparition.Sample.Demos;
using Apparition.Sample.Demos.Menu;
using Apparition.Sample.Demos.SteppedWizard;
using System.Reactive;
using System.Text;
using static Apparition.Scene;

Console.OutputEncoding = Encoding.UTF8;

var app = new Application();

app.Start(new Hub<DemoKey>(
	_ => MenuSelection(
		"Apparition Sample — pick a demo type",
		new Dictionary<DemoKey, string>
		{
			[DemoKey.Selection] = "Selection menus",
			[DemoKey.Layouts] = "Layout composition",
			[DemoKey.SteppedWizard] = "Stepped wizard",
			[DemoKey.Exit] = "Exit",
		}),
	new Dictionary<DemoKey, IFlow<Unit>>
	{
		[DemoKey.Selection] = MenuDemo.Create(),
		[DemoKey.Layouts] = LayoutsDemo.Create(),
		[DemoKey.SteppedWizard] = SteppedWizardDemo.Create(),
	},
	DemoKey.Exit));

internal enum DemoKey
{
	Selection,
	Layouts,
	SteppedWizard,
	Exit
}
