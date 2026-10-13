using Apparition.Types;
using System.Reactive;

namespace Apparition.Flows;

public sealed class Exit : IFlow<Unit>
{
	public ISceneInput<Unit> PlugInto(Application app, ISceneInput<Unit> parent) => Application.ExitNode;
}
