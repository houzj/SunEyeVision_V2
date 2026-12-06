using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.UIExtensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// Description of UserControlPointsObjectExtension.
/// </summary>
public abstract class UserControlPointsObjectExtension : LineExtensionBase
{
	private double CurrentX2;

	private double CurrentY2;

	private double CurrentLeft;

	private double CurrentTop;

	private IEnumerable<DependencyProperty> _thumbProperties;

	private ZoomControl zoom;

	public DragListener DragListener { get; private set; }

	protected UserControlPointsObjectThumb CreateThumb(PlacementAlignment alignment, Cursor cursor, DependencyProperty property)
	{
		UserControlPointsObjectThumb userControlPointsObjectThumb = new UserControlPointsObjectThumb
		{
			Alignment = alignment,
			Cursor = cursor,
			IsPrimarySelection = true,
			DependencyProperty = property
		};
		AdornerPanel.SetPlacement(userControlPointsObjectThumb, Place(userControlPointsObjectThumb, alignment));
		adornerPanel.Children.Add(userControlPointsObjectThumb);
		DragListener = new DragListener(userControlPointsObjectThumb);
		DragListener.Started += drag_Started;
		DragListener.Changed += drag_Changed;
		DragListener.Completed += drag_Completed;
		return userControlPointsObjectThumb;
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
		(drag.Target as UserControlPointsObjectThumb).IsPrimarySelection = false;
	}

	protected virtual void drag_Changed(DragListener drag)
	{
		Line line = ExtendedItem.View as Line;
		UserControlPointsObjectThumb userControlPointsObjectThumb = drag.Target as UserControlPointsObjectThumb;
		PlacementAlignment alignment = userControlPointsObjectThumb.Alignment;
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
		if (alignment == PlacementAlignment.TopLeft)
		{
			x = CurrentX2 - num;
			y = CurrentY2 - num2;
			double num3 = CurrentTop + num2;
			double num4 = CurrentLeft + num;
			double num5 = CurrentTop + CurrentY2;
			double num6 = CurrentLeft + CurrentX2;
		}
		else
		{
			x = CurrentX2 + num;
			y = CurrentY2 + num2;
			double num5 = CurrentTop;
			double num6 = CurrentLeft;
		}
		ExtendedItem.Properties.GetProperty(userControlPointsObjectThumb.DependencyProperty).SetValue(new Point(x, y));
		(drag.Target as UserControlPointsObjectThumb).InvalidateArrange();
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
		(drag.Target as UserControlPointsObjectThumb).IsPrimarySelection = true;
		HideSizeAndShowHandles();
	}

	/// <summary>
	/// is invoked whenever a line is selected on the canvas, remember that the adorners are created for each line object and never destroyed
	/// </summary>
	protected override void OnInitialized()
	{
		base.OnInitialized();
		_thumbProperties = FillThumbProperties();
		List<UserControlPointsObjectThumb> list = new List<UserControlPointsObjectThumb>();
		foreach (DependencyProperty thumbProperty in _thumbProperties)
		{
			list.Add(CreateThumb(PlacementAlignment.Center, Cursors.Cross, thumbProperty));
		}
		resizeThumbs = list;
		extendedItemArray[0] = ExtendedItem;
		Invalidate();
		ExtendedItem.PropertyChanged += OnPropertyChanged;
		resizeBehavior = PlacementOperation.GetPlacementBehavior(extendedItemArray);
		UpdateAdornerVisibility();
	}

	protected abstract IEnumerable<DependencyProperty> FillThumbProperties();

	protected virtual Bounds CalculateDrawing(double x, double y, double left, double top, double xleft, double xtop)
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
}
