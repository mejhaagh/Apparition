using NUnit.Framework;
using Spectre.Console;
using Spectre.Console.Testing;

namespace Apparition.Tests;

/// <summary>
/// Replaces the real console for every test in this namespace, so no test ever writes to the terminal.
/// </summary>
[SetUpFixture]
internal sealed class ConsoleSetup
{
	public ConsoleSetup()
		=> AnsiConsole.Console = new TestConsole();
}
