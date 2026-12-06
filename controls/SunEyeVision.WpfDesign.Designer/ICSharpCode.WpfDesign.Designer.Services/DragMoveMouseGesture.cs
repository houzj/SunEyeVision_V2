using System.Windows.Input;
using ICSharpCode.WpfDesign.Designer.ShowActiveArea;

namespace ICSharpCode.WpfDesign.Designer.Services;

/// <summary>
/// Mouse gesture for moving elements inside a container or between containers.
/// Belongs to the PointerTool.
/// </summary>
public sealed class DragMoveMouseGesture : ClickOrDragMouseGesture
{
	private bool isDoubleClick;

	private bool setSelectionIfNotMoving;

	private MoveLogic moveLogic;

	private GridDragDropHelper gridDragDropHelper = new GridDragDropHelper();

	public DragMoveMouseGesture(DesignItem clickedOn, bool isDoubleClick, bool setSelectionIfNotMoving = false)
	{
		this.isDoubleClick = isDoubleClick;
		this.setSelectionIfNotMoving = setSelectionIfNotMoving;
		positionRelativeTo = clickedOn.Services.DesignPanel;
		moveLogic = new MoveLogic(clickedOn);
	}

	protected override void OnDragStarted(MouseEventArgs e)
	{
		moveLogic.Start(startPoint);
		designPanel.MouseMove += gridDragDropHelper.designPanel_DragOver;
		designPanel.MouseUp += gridDragDropHelper.designPanel_Drop;
	}

	protected override void OnMouseMove(object sender, MouseEventArgs e)
	{
		base.OnMouseMove(sender, e);
		moveLogic.Move(e.GetPosition(positionRelativeTo));
	}

	protected override void OnMouseUp(object sender, MouseButtonEventArgs e)
	{
		if (!hasDragStarted)
		{
			if (isDoubleClick)
			{
				moveLogic.HandleDoubleClick();
			}
			else if (setSelectionIfNotMoving)
			{
				services.Selection.SetSelectedComponents(new DesignItem[1] { moveLogic.ClickedOn }, SelectionTypes.Auto);
			}
		}
		moveLogic.Stop();
		Stop();
	}

	protected override void OnStopped()
	{
		moveLogic.Cancel();
		designPanel.MouseMove -= gridDragDropHelper.designPanel_DragOver;
		designPanel.MouseUp -= gridDragDropHelper.designPanel_Drop;
	}
}
