namespace Apparition.Types;

// ReSharper disable once UnusedTypeParameter
public interface ISceneOutput<out T> where T : notnull
{
	internal TraversalKey ToNext { get; }
}
