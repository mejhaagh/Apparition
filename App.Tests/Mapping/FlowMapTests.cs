using Apparition.Flows;
using Apparition.Mapping;
using Apparition.Presentation.Types;
using Apparition.Tests.Mocking;
using Apparition.Types;
using NUnit.Framework;
using System.Reactive;

namespace Apparition.Tests.Mapping;

[TestFixture]
internal sealed class FlowMapTests
{
	[Test]
	public void HubBranchIsLabelledByItsKey()
	{
		var hub = new TrackingScene<Unit, int>();
		var child = new TrackingScene<Unit, Unit>();

		var mermaid = Map(CreateHub(hub, 0, (1, child.AsReturningFlow())));

		Assert.That(mermaid, Is.EqualTo(Lines(
			"flowchart TD",
			"\tn0([\"Start\"])",
			"\tn1[\"1\"]",
			"\texit([\"Exit\"])",
			"\tn1 --> n0",
			"\tn0 --> n1",
			"\tn0 -->|\"0\"| exit")));
	}

	[Test]
	public void NestedHubBackKeyLabelsReturnInsteadOfParent()
	{
		var root = new TrackingScene<Unit, int>();
		var menu = new TrackingScene<Unit, int>();

		var mermaid = Map(CreateHub(root, 0, (1, CreateHub(menu, 9))));

		Assert.That(mermaid, Is.EqualTo(Lines(
			"flowchart TD",
			"\tn0([\"Start\"])",
			"\tn1[\"1\"]",
			"\texit([\"Exit\"])",
			"\tn1 -->|\"9\"| n0",
			"\tn0 --> n1",
			"\tn0 -->|\"0\"| exit")));
	}

	[Test]
	public void ContinuationTargetIsLabelledByPassedType()
	{
		var start = new TrackingScene<Unit, int>();
		var next = new TrackingScene<int, Unit>();

		var mermaid = Map(new Continuation<Unit, int>(start.Create, next.AsReturningFlow()));

		Assert.That(mermaid, Is.EqualTo(Lines(
			"flowchart TD",
			"\tn0([\"Start\"])",
			"\tn1[\"Int32\"]",
			"\texit([\"Exit\"])",
			"\tn1 --> exit",
			"\tn0 --> n1")));
	}

	[Test]
	public void CancellableContinuationAbortIsLabelledAbort()
	{
		var start = new TrackingScene<Unit, Outcome<int>>();
		var next = new TrackingScene<int, Unit>();

		var mermaid = Map(new AbortableContinuation<Unit, int>(start.Create, next.AsReturningFlow()));

		Assert.That(mermaid, Is.EqualTo(Lines(
			"flowchart TD",
			"\tn0([\"Start\"])",
			"\tn1[\"Int32\"]",
			"\texit([\"Exit\"])",
			"\tn1 --> exit",
			"\tn0 --> n1",
			"\tn0 -->|\"Abort\"| exit")));
	}

	[Test]
	public void SceneEnteredWithoutDataIsLabelledScene()
	{
		var start = new TrackingScene<Unit, Unit>();
		var next = new TrackingScene<Unit, Unit>();

		var mermaid = Map(new Continuation<Unit, Unit>(start.Create, next.AsReturningFlow()));

		Assert.That(mermaid, Does.Contain("\tn1[\"Scene\"]\n"));
	}

	[Test]
	public void MappingNeverCreatesScenes()
	{
		var hub = new TrackingScene<Unit, int>();
		var child = new TrackingScene<Unit, Unit>();

		Map(CreateHub(hub, 0, (1, child.AsReturningFlow())));

		using (Assert.EnterMultipleScope())
		{
			Assert.That(hub.ReceivedInputs, Is.Empty, "hub");
			Assert.That(child.ReceivedInputs, Is.Empty, "child");
		}
	}

	private static string Map(IFlow<Unit> root)
	{
		var map = new FlowMap();
		return map.ToMermaid(root.PlugInto(map, SceneHandle.ExitNode));
	}

	private static Hub<int> CreateHub(TrackingScene<Unit, int> scene, int back, params (int Key, IFlow<Unit> Flow)[] branches)
		=> new(scene.Create, branches.ToDictionary(branch => branch.Key, branch => branch.Flow), back);

	private static string Lines(params string[] lines) => string.Join("\n", lines) + "\n";
}
