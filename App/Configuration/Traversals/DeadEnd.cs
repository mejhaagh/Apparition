namespace Apparition.Configuration.Traversals;

internal sealed class DeadEnd : ITraversal
{
	public RoutingState ToNext(object data)
		=> throw new InvalidOperationException("Dead end reached in the application.");
}
