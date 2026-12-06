using System;
using System.Collections.Generic;
using System.Windows;
using ICSharpCode.WpfDesign.Designer.Xaml;

namespace ICSharpCode.WpfDesign.Designer.Services;

internal class MoveLogic
{
	private DesignItem clickedOn;

	private PlacementOperation operation;

	private ICollection<DesignItem> selectedItems;

	private Point startPoint;

	public DesignItem ClickedOn => clickedOn;

	public PlacementOperation Operation => operation;

	public IDesignPanel DesignPanel => clickedOn.Services.DesignPanel;

	public MoveLogic(DesignItem clickedOn)
	{
		this.clickedOn = clickedOn;
		selectedItems = clickedOn.Services.Selection.SelectedItems;
		if (!selectedItems.Contains(clickedOn))
		{
			selectedItems = SharedInstances.EmptyDesignItemArray;
		}
	}

	public void Start(Point p)
	{
		startPoint = p;
		IPlacementBehavior placementBehavior = PlacementOperation.GetPlacementBehavior(selectedItems);
		if (placementBehavior != null && placementBehavior.CanPlace(selectedItems, PlacementType.Move, PlacementAlignment.TopLeft))
		{
			List<DesignItem> list = new List<DesignItem>(selectedItems);
			list.Sort(ModelTools.ComparePositionInModelFile);
			selectedItems = list;
			operation = PlacementOperation.Start(selectedItems, PlacementType.Move);
		}
	}

	public void Move(Point p)
	{
		if (operation == null)
		{
			return;
		}
		if (operation.CurrentContainerBehavior.CanLeaveContainer(operation))
		{
			ChangeContainerIfPossible(p);
		}
		UIElement uIElement = DesignPanel as UIElement;
		Vector vector = ((operation.CurrentContainer.View == null || uIElement == null) ? (p - startPoint) : (uIElement.TranslatePoint(p, operation.CurrentContainer.View) - uIElement.TranslatePoint(startPoint, operation.CurrentContainer.View)));
		foreach (PlacementInformation placedItem in operation.PlacedItems)
		{
			placedItem.Bounds = new Rect(placedItem.OriginalBounds.Left + Math.Round(vector.X, 0), placedItem.OriginalBounds.Top + Math.Round(vector.Y, 0), placedItem.OriginalBounds.Width, placedItem.OriginalBounds.Height);
			if (uIElement != null)
			{
				placedItem.CurCursorPos = uIElement.TranslatePoint(p, operation.CurrentContainer.View);
			}
		}
		operation.CurrentContainerBehavior.BeforeSetPosition(operation);
		foreach (PlacementInformation placedItem2 in operation.PlacedItems)
		{
			operation.CurrentContainerBehavior.SetPosition(placedItem2);
		}
	}

	public void Stop()
	{
		if (operation != null)
		{
			operation.Commit();
			operation = null;
		}
	}

	public void Cancel()
	{
		if (operation != null)
		{
			operation.Abort();
			operation = null;
		}
	}

	private DesignPanelHitTestResult HitTestUnselectedModel(Point p)
	{
		DesignPanelHitTestResult result = DesignPanelHitTestResult.NoHit;
		ISelectionService selection = clickedOn.Services.Selection;
		DesignPanel.HitTest(p, testAdorners: false, testDesignSurface: true, (DesignPanelHitTestResult r) =>
		{
			if (r.ModelHit == null)
			{
				return true;
			}
			if (selection.IsComponentSelected(r.ModelHit))
			{
				return true;
			}
			XamlDesignItem obj = r.ModelHit as XamlDesignItem;
			if (obj != null && !obj.XamlObject.CanBeContained)
			{
				return true;
			}
			result = r;
			return false;
		}, HitTestType.Default);
		return result;
	}

	private bool ChangeContainerIfPossible(Point p)
	{
		DesignPanelHitTestResult designPanelHitTestResult = HitTestUnselectedModel(p);
		if (designPanelHitTestResult.ModelHit == null)
		{
			return false;
		}
		if (designPanelHitTestResult.ModelHit == operation.CurrentContainer)
		{
			return false;
		}
		for (DesignItem designItem = designPanelHitTestResult.ModelHit; designItem != null; designItem = designItem.Parent)
		{
			if (designItem == clickedOn)
			{
				return false;
			}
		}
		DesignItem designItem2 = designPanelHitTestResult.ModelHit;
		DesignItem controlContainerDesignItem = ModelTools.GetControlContainerDesignItem(designItem2);
		if (controlContainerDesignItem != null)
		{
			designItem2 = controlContainerDesignItem;
		}
		IPlacementBehavior behavior = designItem2.GetBehavior<IPlacementBehavior>();
		if (behavior != null && behavior.CanEnterContainer(operation, shouldAlwaysEnter: true))
		{
			operation.ChangeContainer(designItem2);
			return true;
		}
		return false;
	}

	public void HandleDoubleClick()
	{
		if (selectedItems.Count != 1)
		{
			return;
		}
		IEventHandlerService service = clickedOn.Services.GetService<IEventHandlerService>();
		if (service != null)
		{
			DesignItemProperty defaultEvent = service.GetDefaultEvent(clickedOn);
			if (defaultEvent != null)
			{
				service.CreateEventHandler(defaultEvent);
			}
		}
	}
}
