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
	public void AlwaysReturnLeadsBackToParent()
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
	public void KeyedReturnLeadsBackOnlyOnItsKey()
	{
		var app = CreateApplication();
		var hub = new TrackingScene<Unit, int>(1, 0);
		var menu = new TrackingScene<Unit, int>(5, 9);
		var item = new TrackingScene<Unit, Unit>(Default);
		var hubScene = hub.Register(app);
		var menuScene = menu.Register(app);
		var wiring = new FlowWiring<Unit>(menuScene, [ReturnRule.On(9, menuScene)]);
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
	public void ContinuationPassesOutputIntoFlowEntry()
	{
		var app = CreateApplication();
		var start = new TrackingScene<Unit, int>(42);
		var next = new TrackingScene<int, Unit>(Default);
		var startScene = start.Register(app);
		_ = app.AddContinuation(startScene, next.AsExitingFlow());

		app.Start(startScene);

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
		var continuationScene = continuation.Register(app);
		var returns = app.AddContinuation(continuationScene, result.AsReturningFlow());
		var wiring = new FlowWiring<Unit>(continuationScene, returns);
		app.AddBranch(1, hubScene, new StubFlow<Unit>(wiring));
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
	public void SeedIsPassedToStartScene()
	{
		var app = CreateApplication();
		var start = new TrackingScene<int, Unit>(Default);
		var startScene = start.Register(app);
		_ = app.AddContinuation(startScene, new Exit());

		app.Start(startScene, 42);

		Assert.That(start.ReceivedInputs, Is.EqualTo([42]));
	}

	private static Application CreateApplication() => new();
}
