using Apparition.Mapping;
using Apparition.Tests.Mocking;
using NUnit.Framework;
using System.Reactive;

namespace Apparition.Tests.Mapping;

[TestFixture]
internal sealed class FlowMapExportTests
{
	[Test]
	public void StartWritesFlowchartOfRootToFile()
	{
		var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.mmd");
		var export = CreateExport(path);
		var root = new TrackingScene<Unit, Unit>();

		try
		{
			export.Start(root.AsReturningFlow());

			Assert.That(File.ReadAllText(path), Does.StartWith("flowchart TD\n\tn0([\"Start\"])\n"));
		}
		finally
		{
			File.Delete(path);
		}
	}

	private static FlowMapExport CreateExport(string path) => new(path);
}
