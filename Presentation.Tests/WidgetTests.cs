using NUnit.Framework;

namespace Apparition.Presentation.Tests;

[TestFixture]
internal sealed class WidgetTests
{
	/*
	 * before receiving any value, the widget's rendered content matches the projector's initial presentation
	 * receiving a value causes the widget's rendered content to reflect that value via the projector's update presentation
	 * each new value received replaces the previously rendered content with the projection of that new value
	 * once the underlying source signals completion, the widget's rendered content is dimmed compared to its un-dimmed state
	 * re-enabling a widget after it was disabled restores its un-dimmed appearance
	 * if the underlying source reports an error, that error is thrown when observed
	 * the widget's measured size matches the measured size of its currently rendered content
	 */
}
