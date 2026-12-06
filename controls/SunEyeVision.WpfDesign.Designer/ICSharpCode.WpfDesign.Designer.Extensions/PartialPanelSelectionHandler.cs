using System.Windows.Input;
using ICSharpCode.WpfDesign.Designer.Services;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

public class PartialPanelSelectionHandler : BehaviorExtension, IHandlePointerToolMouseDown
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
			new PartialRangeSelectionGesture(result.ModelHit).Start(designPanel, e);
		}
	}
}
