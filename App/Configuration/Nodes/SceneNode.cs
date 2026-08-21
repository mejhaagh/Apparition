namespace Apparition.Configuration.Nodes;

internal sealed class SceneNode<TIn, TOut>(CreateScene<TIn, TOut> factory) : ISceneNode
	where TIn : notnull
	where TOut : notnull
{
	public object Run(object input) => factory((TIn)input).Run();
}
