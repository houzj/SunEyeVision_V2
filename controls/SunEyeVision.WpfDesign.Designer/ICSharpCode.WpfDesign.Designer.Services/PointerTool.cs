using System.Windows.Controls;
using System.Windows.Input;
using ICSharpCode.WpfDesign.XamlDom;

namespace ICSharpCode.WpfDesign.Designer.Services;

public sealed class PointerTool : ITool
{
	internal static readonly PointerTool Instance = new PointerTool();

	public Cursor Cursor => null;

	public event MouseButtonEventHandler PointerMouseUp;

	public event MouseButtonEventHandler PointerDoubleMouseDown;

	public event MouseButtonEventHandler PointerGridRailAdornerMouseDown;

	public void Activate(IDesignPanel designPanel)
	{
		designPanel.MouseDown += OnMouseDown;
	}

	public void Deactivate(IDesignPanel designPanel)
	{
		designPanel.MouseDown -= OnMouseDown;
	}

	public void OnPointerMouseUp(object sender, MouseButtonEventArgs e)
	{
		if (PointerMouseUp != null)
		{
			PointerMouseUp(sender, e);
		}
	}

	public void OnPointerDoulbeMouseDown(object sender, MouseButtonEventArgs e)
	{
		if (PointerDoubleMouseDown != null)
		{
			PointerDoubleMouseDown(sender, e);
		}
	}

	public void OnPointerGridRailAdornerMouseDown(object sender, MouseButtonEventArgs e)
	{
		if (PointerGridRailAdornerMouseDown != null)
		{
			PointerGridRailAdornerMouseDown(sender, e);
		}
	}

	private void OnMouseDown(object sender, MouseButtonEventArgs e)
	{
		IDesignPanel designPanel = (IDesignPanel)sender;
		DesignPanelHitTestResult result = designPanel.HitTest(e.GetPosition(designPanel), testAdorners: false, testDesignSurface: true, HitTestType.ElementSelection);
		DesignItem designItem = result.ModelHit;
		DesignItem designItem2 = designItem;
		if (designItem != null && (designItem.View is Canvas || designItem.View is Grid))
		{
			DesignItem iContainerDesignItem = ModelTools.GetIContainerDesignItem(result.ModelHit);
			if (iContainerDesignItem != null)
			{
				designItem = iContainerDesignItem;
			}
		}
		if (designItem == null)
		{
			return;
		}
		ISelectionService selection = designPanel.Context.Services.Selection;
		IHandlePointerToolMouseDown behavior = designItem.GetBehavior<IHandlePointerToolMouseDown>();
		if (Keyboard.Modifiers == ModifierKeys.Control && behavior == null)
		{
			DesignItem iContainerDesignItem2 = ModelTools.GetIContainerDesignItem(result.ModelHit);
			if (iContainerDesignItem2?.View is ISubPanelRoot)
			{
				behavior = iContainerDesignItem2.GetBehavior<IHandlePointerToolMouseDown>();
				result.ModelHit = iContainerDesignItem2;
				e.Handled = true;
			}
		}
		behavior?.HandleSelectionMouseDown(designPanel, e, result);
		if (!e.Handled && e.ChangedButton == MouseButton.Left && MouseGestureBase.IsOnlyButtonPressed(e, MouseButton.Left))
		{
			e.Handled = true;
			bool setSelectionIfNotMoving = false;
			if (selection.IsComponentSelected(designItem))
			{
				setSelectionIfNotMoving = true;
			}
			else
			{
				selection.SetSelectedComponents(new DesignItem[1] { designItem }, SelectionTypes.Auto);
			}
			if (selection.IsComponentSelected(designItem))
			{
				new DragMoveMouseGesture(designItem, e.ClickCount == 2, setSelectionIfNotMoving).Start(designPanel, e);
			}
		}
	}
}
