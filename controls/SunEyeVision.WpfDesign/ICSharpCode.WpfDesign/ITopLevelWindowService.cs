using System.Windows;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Provides a method to get the top-level-window of any UIElement.
/// If the WPF Designer is hosted inside a Windows.Forms application, the hosting environment
/// should specify a ITopLevelWindowService implementation that works with <b>both</b> WPF and Windows.Forms
/// top-level-windows.
/// </summary>
public interface ITopLevelWindowService
{
	/// <summary>
	/// Gets the top level window that contains the specified element.
	/// </summary>
	ITopLevelWindow GetTopLevelWindow(UIElement element);
}
