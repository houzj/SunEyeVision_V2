using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.UIExtensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// Description of LineHandlerExtension.
/// </summary>
[ExtensionFor(typeof(Line), OverrideExtensions = new Type[]
{
	typeof(ResizeThumbExtension),
	typeof(SelectedElementRectangleExtension),
	typeof(CanvasPositionExtension),
	typeof(QuickOperationMenuExtension),
	typeof(RotateThumbExtension),
	typeof(RenderTransformOriginExtension),
	typeof(SkewThumbExtension)
})]
public class LineHandlerExtension : LineExtensionBase
{
	private double CurrentX2;

	private double CurrentY2;

	private double CurrentLeft;

	private double CurrentTop;

	private ZoomControl zoom;

	public DragListener DragListener { get; private set; }

	protected DesignerThumb CreateThumb(PlacementAlignment alignment, Cursor cursor)
	{
		DesignerThumb designerThumb = new DesignerThumb
		{
			Alignment = alignment,
			Cursor = cursor,
			IsPrimarySelection = true
		};
		AdornerPanel.SetPlacement(designerThumb, Place(designerThumb, alignment));
		adornerPanel.Children.Add(designerThumb);
		DragListener = new DragListener(designerThumb);
		DragListener.Started += drag_Started;
		DragListener.Changed += drag_Changed;
		DragListener.Completed += drag_Completed;
		return designerThumb;
	}

	private Bounds CalculateDrawing(double x, double y, double left, double top, double xleft, double xtop)
	{
		double value = 180.0 / Math.PI * Math.Atan2(y, x);
		double num = Math.Abs(90.0 - Math.Abs(value));
		if (Keyboard.IsKeyDown(Key.LeftAlt) || Keyboard.IsKeyDown(Key.RightAlt))
		{
			if (Math.Abs(value) < 45.0 || Math.Abs(value) > 135.0)
			{
				y = 0.0;
				top = xtop;
			}
			else if (num < 45.0)
			{
				x = 0.0;
				left = xleft;
			}
		}
		else if (Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift))
		{
			if (num < 10.0)
			{
				x = 0.0;
				left = xleft;
			}
			else if (Math.Abs(value) < 10.0 || Math.Abs(value) > 170.0)
			{
				y = 0.0;
				top = xtop;
			}
		}
		SetSurfaceInfo(0, 3, Math.Round(180.0 / Math.PI * Math.Atan2(y, x), 0).ToString());
		return new Bounds
		{
			X = Math.Round(x, 1),
			Y = Math.Round(y, 1),
			Left = Math.Round(left, 1),
			Top = Math.Round(top, 1)
		};
	}

	protected virtual void drag_Started(DragListener drag)
	{
		Line line = ExtendedItem.View as Line;
		CurrentX2 = line.X2;
		CurrentY2 = line.Y2;
		CurrentLeft = (double)line.GetValue(Canvas.LeftProperty);
		CurrentTop = (double)line.GetValue(Canvas.TopProperty);
		DesignPanel child = ExtendedItem.Services.DesignPanel as DesignPanel;
		zoom = child.TryFindParent<ZoomControl>();
		if (resizeBehavior != null)
		{
			operation = PlacementOperation.Start(extendedItemArray, PlacementType.Resize);
		}
		else
		{
			changeGroup = ExtendedItem.Context.OpenGroup("Resize", extendedItemArray);
		}
		_isResizing = true;
		(drag.Target as DesignerThumb).IsPrimarySelection = false;
	}

	protected virtual void drag_Changed(DragListener drag)
	{
		Line line = ExtendedItem.View as Line;
		PlacementAlignment alignment = (drag.Target as DesignerThumb).Alignment;
		if (operation != null)
		{
			PlacementInformation placementInformation = operation.PlacedItems[0];
			double num = 0.0;
			double num2 = 0.0;
			if (zoom != null)
			{
				num = drag.Delta.X * (1.0 / zoom.CurrentZoom);
				num2 = drag.Delta.Y * (1.0 / zoom.CurrentZoom);
			}
			double x;
			double y;
			double top;
			double left;
			double xtop;
			double xleft;
			if (alignment == PlacementAlignment.TopLeft)
			{
				x = CurrentX2 - num;
				y = CurrentY2 - num2;
				top = CurrentTop + num2;
				left = CurrentLeft + num;
				xtop = CurrentTop + CurrentY2;
				xleft = CurrentLeft + CurrentX2;
			}
			else
			{
				x = CurrentX2 + num;
				y = CurrentY2 + num2;
				top = (xtop = CurrentTop);
				left = (xleft = CurrentLeft);
			}
			Bounds bounds = CalculateDrawing(x, y, left, top, xleft, xtop);
			ExtendedItem.Properties.GetProperty(Line.X1Property).SetValue(0);
			ExtendedItem.Properties.GetProperty(Line.Y1Property).SetValue(0);
			ExtendedItem.Properties.GetProperty(Line.X2Property).SetValue(bounds.X);
			ExtendedItem.Properties.GetProperty(Line.Y2Property).SetValue(bounds.Y);
			Rect originalBounds = placementInformation.OriginalBounds;
			originalBounds.X = bounds.Left;
			originalBounds.Y = bounds.Top;
			originalBounds.Width = Math.Abs(bounds.X);
			originalBounds.Height = Math.Abs(bounds.Y);
			placementInformation.Bounds = originalBounds.Round();
			operation.CurrentContainerBehavior.BeforeSetPosition(operation);
			operation.CurrentContainerBehavior.SetPosition(placementInformation);
		}
		(drag.Target as DesignerThumb).InvalidateArrange();
		ResetWidthHeightProperties();
	}

	protected virtual void drag_Completed(DragListener drag)
	{
		if (operation != null)
		{
			if (drag.IsCanceled)
			{
				operation.Abort();
			}
			else
			{
				ResetWidthHeightProperties();
				operation.Commit();
			}
			operation = null;
		}
		else
		{
			if (drag.IsCanceled)
			{
				changeGroup.Abort();
			}
			else
			{
				changeGroup.Commit();
			}
			changeGroup = null;
		}
		_isResizing = false;
		(drag.Target as DesignerThumb).IsPrimarySelection = true;
		HideSizeAndShowHandles();
	}

	/// <summary>
	/// is invoked whenever a line is selected on the canvas, remember that the adorners are created for each line object and never destroyed
	/// </summary>
	protected override void OnInitialized()
	{
		base.OnInitialized();
		resizeThumbs = new DesignerThumb[2]
		{
			CreateThumb(PlacementAlignment.TopLeft, Cursors.Cross),
			CreateThumb(PlacementAlignment.BottomRight, Cursors.Cross)
		};
		extendedItemArray[0] = ExtendedItem;
		Invalidate();
		ExtendedItem.PropertyChanged += OnPropertyChanged;
		resizeBehavior = PlacementOperation.GetPlacementBehavior(extendedItemArray);
		UpdateAdornerVisibility();
	}
}
