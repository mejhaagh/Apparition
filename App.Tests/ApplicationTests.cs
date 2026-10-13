using Apparition.Flows;
using Apparition.Tests.Mocking;
using Apparition.Types;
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
		var hubScene = hub.Register(app);
		app.AddBranch(1, hubScene, child.AsExitingFlow());

		app.Start(hubScene);

		Assert.That(child.ReceivedInputs, Is.EqualTo([Default]));
	}

	[Test]
	public void EarlierBranchIsStillReachableAfterMoreBranchesAreAdded()
	{
		var app = CreateApplication();
		var hub = new TrackingScene<Unit, int>(1);
		var first = new TrackingScene<Unit, Unit>(Default);
		var second = new TrackingScene<Unit, Unit>(Default);
		var hubScene = hub.Register(app);
		app.AddBranch(1, hubScene, first.AsExitingFlow());
		app.AddBranch(2, hubScene, second.AsExitingFlow());

		app.Start(hubScene);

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
		var hubScene = hub.Register(app);
		app.AddBranch(1, hubScene, new Exit());

		Assert.That(() => app.Start(hubScene), Throws.InvalidOperationException.With.Message.Contains("Dead end"));
	}

	[Test]
	public void ReturnAfterSceneLeadsBackToParent()
	{
		var app = CreateApplication();
		var hub = new TrackingScene<Unit, int>(1, 0);
		var child = new TrackingScene<Unit, Unit>(Default);
		var hubScene = hub.Register(app);
		app.AddBranch(1, hubScene, child.AsReturningFlow());
		app.AddBranch(0, hubScene, new Exit());

		app.Start(hubScene);

		using (Assert.EnterMultipleScope())
		{
			Assert.That(hub.ReceivedInputs, Is.EqualTo([Default, Default]), "hub");
			Assert.That(child.ReceivedInputs, Is.EqualTo([Default]), "child");
		}
	}

	[Test]
	public void ReturningFromAlreadyConnectedSceneThrows()
	{
		var app = CreateApplication();
		var hub = new TrackingScene<Unit, int>();
		var child = new TrackingScene<Unit, Unit>();
		var hubScene = hub.Register(app);
		var childScene = child.Register(app);
		var flow = new StubFlow<Unit>(FlowWiring.ReturnAfter(childScene));
		app.AddBranch(1, hubScene, flow);

		Assert.That(() => app.AddBranch(2, hubScene, flow), Throws.InvalidOperationException.With.Message.Contains("already connected"));
	}

	[Test]
	public void KeyedReturnLeadsBackOnlyOnItsKey()
	{
		var app = CreateApplication();
		var hub = new TrackingScene<Unit, int>(1, 0);
		var menu = new TrackingScene<Unit, int>(5, 9);
		var item = new TrackingScene<Unit, Unit>(Default);
		var hubScene = hub.Register(app);
		var menuScene = menu.Register(app);
		var wiring = FlowWiring.ReturnOn(9, menuScene);
		app.AddBranch(5, menuScene, item.AsReturningFlow());
		app.AddBranch(1, hubScene, new StubFlow<Unit>(wiring));
		app.AddBranch(0, hubScene, new Exit());

		app.Start(hubScene);

		using (Assert.EnterMultipleScope())
		{
			Assert.That(hub.ReceivedInputs, Is.EqualTo([Default, Default]), "hub");
			Assert.That(menu.ReceivedInputs, Is.EqualTo([Default, Default]), "menu");
			Assert.That(item.ReceivedInputs, Is.EqualTo([Default]), "item");
		}
	}

	[Test]
	public void ContinuationPassesOutputIntoFlowStart()
	{
		var app = CreateApplication();
		var hub = new TrackingScene<Unit, int>(1);
		var start = new TrackingScene<Unit, int>(42);
		var next = new TrackingScene<int, Unit>(Default);
		var hubScene = hub.Register(app);
		app.AddBranch(1, hubScene, new Continuation<Unit, int>(start.Create, next.AsExitingFlow()));

		app.Start(hubScene);

		Assert.That(next.ReceivedInputs, Is.EqualTo([42]));
	}

	[Test]
	public void ForwardedContinuationReturnsLeadBackToOuterParent()
	{
		var app = CreateApplication();
		var hub = new TrackingScene<Unit, int>(1, 0);
		var continuation = new TrackingScene<Unit, int>(7);
		var result = new TrackingScene<int, Unit>(Default);
		var hubScene = hub.Register(app);
		app.AddBranch(1, hubScene, new Continuation<Unit, int>(continuation.Create, result.AsReturningFlow()));
		app.AddBranch(0, hubScene, new Exit());

		app.Start(hubScene);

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
		var menuScene = menu.Register(app);
		var itemScene = item.Register(app);
		app.AddBranch(9, itemScene, new GoTo<Unit>(hubScene));
		app.AddBranch(5, menuScene, new StubFlow<Unit>(FlowWiring.ReturnOn(8, itemScene)));
		app.AddBranch(1, hubScene, new StubFlow<Unit>(FlowWiring.ReturnOn(8, menuScene)));
		app.AddBranch(0, hubScene, new Exit());

		app.Start(hubScene);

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
		var menuScene = menu.Register(app);
		app.AddBranch(5, menuScene, new Continuation<Unit, Unit>(item.Create, new GoTo<Unit>(hubScene)));
		app.AddBranch(1, hubScene, new StubFlow<Unit>(FlowWiring.ReturnOn(8, menuScene)));
		app.AddBranch(0, hubScene, new Exit());

		app.Start(hubScene);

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
		var targetWiring = target.AsExitingFlow().Create(app);
		app.AddBranch(1, hubScene, new Continuation<Unit, int>(start.Create, new GoTo<int>(targetWiring.Start)));

		app.Start(hubScene);

		Assert.That(target.ReceivedInputs, Is.EqualTo([42]));
	}

	[Test]
	public void HubBranchReturnsBackToHub()
	{
		var app = CreateApplication();
		var root = new TrackingScene<Unit, int>(1, 0);
		var menu = new TrackingScene<Unit, int>(5, 9);
		var item = new TrackingScene<Unit, Unit>(Default);
		var rootScene = root.Register(app);
		app.AddBranch(1, rootScene, CreateHub(menu, 9, (5, item.AsReturningFlow())));
		app.AddBranch(0, rootScene, new Exit());

		app.Start(rootScene);

		Assert.That(menu.ReceivedInputs, Is.EqualTo([Default, Default]));
	}

	[Test]
	public void HubBackKeyReturnsToParent()
	{
		var app = CreateApplication();
		var root = new TrackingScene<Unit, int>(1, 0);
		var menu = new TrackingScene<Unit, int>(9);
		var rootScene = root.Register(app);
		app.AddBranch(1, rootScene, CreateHub(menu, 9));
		app.AddBranch(0, rootScene, new Exit());

		app.Start(rootScene);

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
