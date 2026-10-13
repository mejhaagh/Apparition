using Apparition;
using Apparition.Flows;
using Apparition.Sample.Demos;
using Apparition.Sample.Demos.Menu;
using Apparition.Sample.Demos.SteppedWizard;
using System.Text;
using static Apparition.Scene;

Console.OutputEncoding = Encoding.UTF8;

var app = new Application();

var hub = app.AddScene(_ => MenuSelection(
	"Apparition Sample — pick a demo type",
	new Dictionary<DemoKey, string>
	{
		[DemoKey.Selection] = "Selection menus",
		[DemoKey.Layouts] = "Layout composition",
		[DemoKey.SteppedWizard] = "Stepped wizard",
		[DemoKey.Exit] = "Exit",
	}));
app.AddBranch(DemoKey.Selection, hub, new MenuDemo());
app.AddBranch(DemoKey.Layouts, hub, LayoutsDemo.Create());
app.AddBranch(DemoKey.SteppedWizard, hub, new SteppedWizardDemo());
app.AddBranch(DemoKey.Exit, hub, new Exit());

app.Start(hub);

internal enum DemoKey
{
	Selection,
	Layouts,
	SteppedWizard,
	Exit
}