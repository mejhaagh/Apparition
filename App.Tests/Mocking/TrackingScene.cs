using Apparition.Flows;
using Apparition.Presentation;
using Apparition.Types;
using System.Reactive;

namespace Apparition.Tests.Mocking;

/// <summary>
/// Scripts a scene: each visit records its input and outputs the next of <c>outputs</c>.
/// </summary>
internal sealed class TrackingScene<TIn, TOut>(params TOut[] outputs)
	where TIn : notnull
	where TOut : notnull
{
	private readonly Queue<TOut> _outputs = new(outputs);
	private readonly List<TIn> _receivedInputs = [];

	public IReadOnlyList<TIn> ReceivedInputs => _receivedInputs;

	public SceneHandle<TIn, TOut> Register(Application app) => app.AddScene<TIn, TOut>(Create);

	private IScene<TOut> Create(TIn input)
	{
		_receivedInputs.Add(input);
		return new StubScene<TOut>(_outputs.Dequeue());
	}
}

internal static class TrackingScene
{
	extension<TIn>(TrackingScene<TIn, Unit> scene)
		where TIn : notnull
	{
		/// <summary>
		/// A flow that enters this scene and then exits the application.
		/// </summary>
		public IFlow<TIn> AsExitingFlow() => new ExitingFlow<TIn>(scene);

		/// <summary>
		/// A flow that enters this scene and then returns to its parent.
		/// </summary>
		public IFlow<TIn> AsReturningFlow() => new ReturningFlow<TIn>(scene);
	}

	private sealed class ExitingFlow<TIn>(TrackingScene<TIn, Unit> scene) : IFlow<TIn>
		where TIn : notnull
	{
		public FlowWiring<TIn> Create(Application app)
		{
			var handle = scene.Register(app);
			return new FlowWiring<TIn>(handle, app.AddContinuation(handle, new Exit()));
		}
	}

	private sealed class ReturningFlow<TIn>(TrackingScene<TIn, Unit> scene) : IFlow<TIn>
		where TIn : notnull
	{
		public FlowWiring<TIn> Create(Application app)
		{
			var handle = scene.Register(app);
			return new FlowWiring<TIn>(handle, [ReturnRule.Always(handle)]);
		}
	}
}
