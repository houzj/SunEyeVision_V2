using System.Windows.Controls;
using System.Windows.Input;
using ICSharpCode.WpfDesign.Designer.Services;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// Handles selection multiple controls inside a Panel.
/// </summary>
[ExtensionFor(typeof(Panel))]
public class PanelSelectionHandler : BehaviorExtension, IHandlePointerToolMouseDown
{
	protected override void OnInitialized()
	{
		base.OnInitialized();
		ExtendedItem.AddBehavior(typeof(IHandlePointerToolMouseDown), this);
	}

	public void HandleSelectionMouseDown(IDesignPanel designPanel, MouseButtonEventArgs e, DesignPanelHitTestResult result)
	{
		if (e.ChangedButton == MouseButton.Left && MouseGestureBase.IsOnlyButtonPressed(e, MouseButton.Left))
		{
			e.Handled = true;
			new RangeSelectionGesture(result.ModelHit).Start(designPanel, e);
		}
	}
}
