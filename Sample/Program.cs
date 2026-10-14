using Apparition;
using Apparition.Flows;
using Apparition.Mapping;
using Apparition.Sample.Demos;
using Apparition.Sample.Demos.Menu;
using Apparition.Sample.Demos.SteppedWizard;
using System.Reactive;
using System.Text;
using static Apparition.Scene;

Console.OutputEncoding = Encoding.UTF8;

IHost host = args.Contains("--map")
	? new FlowMapExport(Path.Combine(AppContext.BaseDirectory, "flow-map.mmd"))
	: new Application();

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
	[DemoKey.Exit] = new Exit(),
};
var root = new RootHub<DemoKey>(_ =>
		MenuSelection(
			"Apparition Sample — pick a demo type",
			menuLabels),
	branches);
host.Start(root);

internal enum DemoKey
{
	Selection,
	Layouts,
	SteppedWizard,
	Exit
}
