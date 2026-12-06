using System;
using System.Windows;
using System.Windows.Input;
using ICSharpCode.WpfDesign.Designer.Xaml;

namespace ICSharpCode.WpfDesign.Designer.Services;

internal sealed class CreateComponentMouseGesture : ClickOrDragMouseGesture
{
	private DesignItem createdItem;

	private PlacementOperation operation;

	private DesignItem container;

	private ChangeGroup changeGroup;

	private CreateComponentTool _cct;

	public CreateComponentMouseGesture(CreateComponentTool cct, DesignItem clickedOn, DesignItem createdItem, ChangeGroup changeGroup)
	{
		container = clickedOn;
		this.createdItem = createdItem;
		positionRelativeTo = clickedOn.View;
		this.changeGroup = changeGroup;
		_cct = cct;
	}

	private Rect GetStartToEndRect(MouseEventArgs e)
	{
		Point position = e.GetPosition(positionRelativeTo);
		if (position.X < startPoint.X || position.Y < startPoint.Y)
		{
			return new Rect(startPoint.X, startPoint.Y, 0.0, 0.0);
		}
		return new Rect(Math.Min(startPoint.X, position.X), Math.Min(startPoint.Y, position.Y), Math.Abs(startPoint.X - position.X), Math.Abs(startPoint.Y - position.Y));
	}

	protected override void OnDragStarted(MouseEventArgs e)
	{
		operation = PlacementOperation.TryStartInsertNewComponents(container, new DesignItem[1] { createdItem }, new Rect[1] { GetStartToEndRect(e).Round() }, PlacementType.Resize);
		if (operation != null)
		{
			services.Selection.SetSelectedComponents(new DesignItem[1] { createdItem });
		}
	}

	protected override void OnMouseMove(object sender, MouseEventArgs e)
	{
		base.OnMouseMove(sender, e);
		if (operation == null)
		{
			return;
		}
		foreach (PlacementInformation placedItem in operation.PlacedItems)
		{
			placedItem.Bounds = GetStartToEndRect(e).Round();
			operation.CurrentContainerBehavior.SetPosition(placedItem);
		}
	}

	protected override void OnMouseUp(object sender, MouseButtonEventArgs e)
	{
		if (hasDragStarted)
		{
			if (operation != null)
			{
				operation.Commit();
				operation = null;
			}
		}
		else
		{
			CreateComponentTool.AddItemWithDefaultSize(container, createdItem, e.GetPosition(positionRelativeTo));
		}
		if (changeGroup != null)
		{
			changeGroup.Commit();
			changeGroup = null;
		}
		if (designPanel.Context.Services.Component is XamlComponentService)
		{
			((XamlComponentService)designPanel.Context.Services.Component).RaiseComponentRegisteredAndAddedToContainer(createdItem);
		}
		_cct?.OnAfterCreateComponent(_cct, createdItem);
		base.OnMouseUp(sender, e);
	}

	protected override void OnStopped()
	{
		if (operation != null)
		{
			operation.Abort();
			operation = null;
		}
		if (changeGroup != null)
		{
			changeGroup.Abort();
			changeGroup = null;
		}
		if (services.Tool.CurrentTool is CreateComponentTool)
		{
			services.Tool.CurrentTool = services.Tool.PointerTool;
		}
		base.OnStopped();
	}
}
