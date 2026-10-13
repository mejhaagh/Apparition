using Apparition.Flows;
using Apparition.Tests.Mocking;
using NUnit.Framework;
using System.Reactive;
using static System.Reactive.Unit;

namespace Apparition.Tests;

[TestFixture]
internal sealed class ApplicationTests
{
	[Test]
	public void BranchKeyLeadsIntoMatchingFlow()
	{
		var app = CreateApplication();
		var hub = new TrackingScene<Unit, int>(1);
		var child = new TrackingScene<Unit, Unit>(Default);

		app.Start(CreateHub(hub, 0, (1, child.AsExitingFlow())));

		Assert.That(child.ReceivedInputs, Is.EqualTo([Default]));
	}

	[Test]
	public void EarlierBranchIsStillReachableAfterMoreBranchesAreAdded()
	{
		var app = CreateApplication();
		var hub = new TrackingScene<Unit, int>(1);
		var first = new TrackingScene<Unit, Unit>(Default);
		var second = new TrackingScene<Unit, Unit>(Default);

		app.Start(CreateHub(hub, 0, (1, first.AsExitingFlow()), (2, second.AsExitingFlow())));

		using (Assert.EnterMultipleScope())
		{
			Assert.That(first.ReceivedInputs, Is.EqualTo([Default]), "first");
			Assert.That(second.ReceivedInputs, Is.Empty, "second");
		}
	}

	[Test]
	public void OutputWithoutMatchingRouteThrows()
	{
		var app = CreateApplication();
		var hub = new TrackingScene<Unit, int>(3);

		Assert.That(() => app.Start(CreateHub(hub, 0, (1, new Exit()))), Throws.InvalidOperationException.With.Message.Contains("Dead end"));
	}

	[Test]
	public void TerminusLeadsBackToParent()
	{
		var app = CreateApplication();
		var hub = new TrackingScene<Unit, int>(1, 0);
		var child = new TrackingScene<Unit, Unit>(Default);

		app.Start(CreateHub(hub, 0, (1, child.AsReturningFlow())));

		using (Assert.EnterMultipleScope())
		{
			Assert.That(hub.ReceivedInputs, Is.EqualTo([Default, Default]), "hub");
			Assert.That(child.ReceivedInputs, Is.EqualTo([Default]), "child");
		}
	}

	[Test]
	public void ContinuationPassesOutputIntoFlowStart()
	{
		var app = CreateApplication();
		var hub = new TrackingScene<Unit, int>(1);
		var start = new TrackingScene<Unit, int>(42);
		var next = new TrackingScene<int, Unit>(Default);

		app.Start(CreateHub(hub, 0, (1, new Continuation<Unit, int>(start.Create, next.AsExitingFlow()))));

		Assert.That(next.ReceivedInputs, Is.EqualTo([42]));
	}

	[Test]
	public void ForwardedContinuationReturnsLeadBackToOuterParent()
	{
		var app = CreateApplication();
		var hub = new TrackingScene<Unit, int>(1, 0);
		var continuation = new TrackingScene<Unit, int>(7);
		var result = new TrackingScene<int, Unit>(Default);

		app.Start(CreateHub(hub, 0, (1, new Continuation<Unit, int>(continuation.Create, result.AsReturningFlow()))));

		using (Assert.EnterMultipleScope())
		{
			Assert.That(hub.ReceivedInputs, Is.EqualTo([Default, Default]), "hub");
			Assert.That(continuation.ReceivedInputs, Is.EqualTo([Default]), "continuation");
			Assert.That(result.ReceivedInputs, Is.EqualTo([7]), "result");
		}
	}

	[Test]
	public void KeyedGoToLeadsToAncestorPastParent()
	{
		var app = CreateApplication();
		var hub = new TrackingScene<Unit, int>(1, 0);
		var menu = new TrackingScene<Unit, int>(5);
		var item = new TrackingScene<Unit, int>(9);
		var hubScene = hub.Register(app);
		app.AddBranch(1, hubScene, CreateHub(menu, 8, (5, CreateHub(item, 8, (9, new GoTo<Unit>(hubScene))))));
		app.AddBranch(0, hubScene, new Exit());

		app.Start(new GoTo<Unit>(hubScene));

		using (Assert.EnterMultipleScope())
		{
			Assert.That(hub.ReceivedInputs, Is.EqualTo([Default, Default]), "hub");
			Assert.That(menu.ReceivedInputs, Is.EqualTo([Default]), "menu");
		}
	}

	[Test]
	public void ContinuationIntoGoToLeadsToAncestorPastParent()
	{
		var app = CreateApplication();
		var hub = new TrackingScene<Unit, int>(1, 0);
		var menu = new TrackingScene<Unit, int>(5);
		var item = new TrackingScene<Unit, Unit>(Default);
		var hubScene = hub.Register(app);
		app.AddBranch(1, hubScene, CreateHub(menu, 8, (5, new Continuation<Unit, Unit>(item.Create, new GoTo<Unit>(hubScene)))));
		app.AddBranch(0, hubScene, new Exit());

		app.Start(new GoTo<Unit>(hubScene));

		using (Assert.EnterMultipleScope())
		{
			Assert.That(hub.ReceivedInputs, Is.EqualTo([Default, Default]), "hub");
			Assert.That(menu.ReceivedInputs, Is.EqualTo([Default]), "menu");
		}
	}

	[Test]
	public void GoToPassesOutputIntoTarget()
	{
		var app = CreateApplication();
		var hub = new TrackingScene<Unit, int>(1);
		var start = new TrackingScene<Unit, int>(42);
		var target = new TrackingScene<int, Unit>(Default);
		var hubScene = hub.Register(app);
		var targetStart = target.AsExitingFlow().PlugInto(app, hubScene);
		app.AddBranch(1, hubScene, new Continuation<Unit, int>(start.Create, new GoTo<int>(targetStart)));

		app.Start(new GoTo<Unit>(hubScene));

		Assert.That(target.ReceivedInputs, Is.EqualTo([42]));
	}

	[Test]
	public void HubBranchReturnsBackToHub()
	{
		var app = CreateApplication();
		var root = new TrackingScene<Unit, int>(1, 0);
		var menu = new TrackingScene<Unit, int>(5, 9);
		var item = new TrackingScene<Unit, Unit>(Default);

		app.Start(CreateHub(root, 0, (1, CreateHub(menu, 9, (5, item.AsReturningFlow())))));

		Assert.That(menu.ReceivedInputs, Is.EqualTo([Default, Default]));
	}

	[Test]
	public void HubBackKeyReturnsToParent()
	{
		var app = CreateApplication();
		var root = new TrackingScene<Unit, int>(1, 0);
		var menu = new TrackingScene<Unit, int>(9);

		app.Start(CreateHub(root, 0, (1, CreateHub(menu, 9))));

		Assert.That(root.ReceivedInputs, Is.EqualTo([Default, Default]));
	}

	[Test]
	public void ReturningFromRootFlowExits()
	{
		var app = CreateApplication();
		var root = new TrackingScene<Unit, int>(9);

		app.Start(CreateHub(root, 9));

		Assert.That(root.ReceivedInputs, Is.EqualTo([Default]));
	}

	private static Application CreateApplication() => new();

	private static Hub<int> CreateHub(TrackingScene<Unit, int> scene, int back, params (int Key, IFlow<Unit> Flow)[] branches)
		=> new(scene.Create, branches.ToDictionary(branch => branch.Key, branch => branch.Flow), back);
}
