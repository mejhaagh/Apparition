namespace Apparition.Routing;

internal interface ITraversal
{
	RoutingState ToNext(object data);
}
