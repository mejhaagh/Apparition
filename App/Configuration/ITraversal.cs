namespace Apparition.Configuration;

internal interface ITraversal
{
	RoutingState ToNext(object data);
}
