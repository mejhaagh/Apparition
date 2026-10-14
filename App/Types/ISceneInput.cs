namespace Apparition.Types;

// ReSharper disable once UnusedTypeParameter
internal interface ISceneInput<in T> where T : notnull
{
	internal NodeKey Node { get; }
}
