namespace Apparition.Types;

// ReSharper disable once UnusedTypeParameter
internal interface ISceneOutput<out T> where T : notnull
{
	internal TraversalKey ToNext { get; }
}
