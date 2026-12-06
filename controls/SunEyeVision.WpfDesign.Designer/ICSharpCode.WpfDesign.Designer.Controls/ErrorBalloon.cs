using System.Windows;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// An ErrorBalloon window.
/// </summary>
public class ErrorBalloon : Window
{
	static ErrorBalloon()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ErrorBalloon), new FrameworkPropertyMetadata(typeof(ErrorBalloon)));
	}
}
