using Apparition.Presentation;

namespace Apparition;

public delegate IScene<TOut> CreateScene<in TIn, out TOut>(TIn input)
	where TIn : notnull
	where TOut : notnull;