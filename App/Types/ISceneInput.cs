namespace Apparition.Types;

// ReSharper disable once UnusedTypeParameter
public interface ISceneInput<in T> where T : notnull
{
	internal NodeKey Node { get; }
}
