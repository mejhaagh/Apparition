namespace Apparition.Presentation.Plans;

public delegate TResult CombineResults<in T, out TResult>(IReadOnlyList<T> results);
