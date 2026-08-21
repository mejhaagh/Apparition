namespace Apparition.Presentation;

public interface IScene<out TOut> where TOut : notnull
{
	TOut Run();
}
