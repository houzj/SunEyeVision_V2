using System.Windows.Input;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Behavior interface implemented by elements to handle the mouse down event
/// on them.
/// </summary>
public interface IHandlePointerToolMouseDown
{
	/// <summary>
	/// Called to handle the mouse down event.
	/// </summary>
	void HandleSelectionMouseDown(IDesignPanel designPanel, MouseButtonEventArgs e, DesignPanelHitTestResult result);
}
