using Apparition;
using Apparition.Sample.Demos;
using Apparition.Sample.Demos.Menu;
using Apparition.Sample.Demos.SteppedWizard;
using System.Text;
using static Apparition.Scene;

Console.OutputEncoding = Encoding.UTF8;

var app = new Application();

var hub = app.AddScene(MenuSelection(
	"Apparition Sample — pick a demo type",
	new Dictionary<DemoKey, string>
	{
		[DemoKey.Selection] = "Selection menus",
		[DemoKey.Layouts] = "Layout composition",
		[DemoKey.SteppedWizard] = "Stepped wizard",
		[DemoKey.Exit] = "Exit",
	}));
app.AddOptionalRoute(DemoKey.Selection, hub, app.CreateMenuDemo(hub));
app.AddOptionalRoute(DemoKey.Layouts, hub, app.CreateLayoutsDemo(hub));
app.AddOptionalRoute(DemoKey.SteppedWizard, hub, app.CreateSteppedWizardDemo(hub));
app.AddOptionalRoute(DemoKey.Exit, hub, Application.Exit);

app.Start(hub);

internal enum DemoKey
{
	Selection,
	Layouts,
	SteppedWizard,
	Exit
}