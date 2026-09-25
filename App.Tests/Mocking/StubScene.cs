using Apparition.Presentation;

namespace Apparition.Tests.Mocking;

internal sealed class StubScene<T>(T output) : IScene<T>
	where T : notnull
{
	public T Run() => output;
}
