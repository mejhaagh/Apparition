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

var menuLabels = new Dictionary<DemoKey, string>
{
	[DemoKey.Selection] = "Selection menus",
	[DemoKey.Layouts] = "Layout composition",
	[DemoKey.SteppedWizard] = "Stepped wizard",
	[DemoKey.Exit] = "Exit",
};
var branches = new Dictionary<DemoKey, IFlow<Unit>>
{
	[DemoKey.Selection] = MenuDemo.Create(),
	[DemoKey.Layouts] = LayoutsDemo.Create(),
	[DemoKey.SteppedWizard] = SteppedWizardDemo.Create(),
};
var root = new Hub<DemoKey>(_ =>
		MenuSelection(
			"Apparition Sample — pick a demo type",
			menuLabels),
	branches,
	DemoKey.Exit);
app.Start(root);

internal enum DemoKey
{
	Selection,
	Layouts,
	SteppedWizard,
	Exit
}
