using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.UIExtensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// Description of PolyLineHandlerExtension.
/// </summary>
[ExtensionFor(typeof(Polyline))]
[ExtensionFor(typeof(Polygon))]
public class PolyLineHandlerExtension : LineExtensionBase, IKeyDown, IKeyUp
{
	private readonly Dictionary<int, Point> _selectedPoints = new Dictionary<int, Point>();

	private bool _isDragging;

	private ZoomControl _zoom;

	private int _movingDistance;

	public bool InvokeDefaultAction => _selectedPoints.Count == 0 || _selectedPoints.Count == GetPointCollection().Count - 1;

	protected DesignerThumb CreateThumb(PlacementAlignment alignment, Cursor cursor, int index)
	{
		DesignerThumb designerThumb = new MultiPointThumb
		{
			Index = index,
			Alignment = alignment,
			Cursor = cursor,
			IsPrimarySelection = true
		};
		AdornerPlacement placement = ((designerThumb as MultiPointThumb).AdornerPlacement = Place(designerThumb, alignment, index));
		AdornerPanel.SetPlacement(designerThumb, placement);
		adornerPanel.Children.Add(designerThumb);
		DragListener dragListener = new DragListener(designerThumb);
		WeakEventManager<DesignerThumb, MouseButtonEventArgs>.AddHandler(designerThumb, "PreviewMouseLeftButtonDown", ResizeThumbOnMouseLeftButtonUp);
		dragListener.Started += drag_Started;
		dragListener.Changed += drag_Changed;
		dragListener.Completed += drag_Completed;
		return designerThumb;
	}

	private void ResetThumbs()
	{
		foreach (FrameworkElement child in adornerPanel.Children)
		{
			if (child is DesignerThumb)
			{
				(child as DesignerThumb).IsPrimarySelection = true;
			}
		}
		_selectedPoints.Clear();
	}

	private void SelectThumb(MultiPointThumb mprt)
	{
		PointCollection pointCollection = GetPointCollection();
		Point value = pointCollection[mprt.Index];
		_selectedPoints.Add(mprt.Index, value);
		mprt.IsPrimarySelection = false;
	}

	private void ResizeThumbOnMouseLeftButtonUp(object sender, MouseButtonEventArgs mouseButtonEventArgs)
	{
		if (!(sender is MultiPointThumb multiPointThumb))
		{
			return;
		}
		if ((Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift)) && (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl)))
		{
			ResetThumbs();
			PointCollection pointCollection = GetPointCollection();
			foreach (MultiPointThumb child in adornerPanel.Children)
			{
				if (child.Index > multiPointThumb.Index)
				{
					child.Index--;
				}
			}
			pointCollection.RemoveAt(multiPointThumb.Index);
			adornerPanel.Children.Remove(multiPointThumb);
			Invalidate();
		}
		else
		{
			if (!_selectedPoints.ContainsKey(multiPointThumb.Index) & !Keyboard.IsKeyDown(Key.LeftCtrl) & !Keyboard.IsKeyDown(Key.RightCtrl))
			{
				ResetThumbs();
			}
			if (!_selectedPoints.ContainsKey(multiPointThumb.Index))
			{
				SelectThumb(multiPointThumb);
			}
			_isDragging = false;
		}
	}

	protected void drag_Started(DragListener drag)
	{
		if (drag.Target is MultiPointThumb)
		{
			SetOperation();
		}
	}

	private void SetOperation()
	{
		DesignPanel child = ExtendedItem.Services.DesignPanel as DesignPanel;
		_zoom = child.TryFindParent<ZoomControl>();
		if (resizeBehavior != null)
		{
			operation = PlacementOperation.Start(extendedItemArray, PlacementType.Resize);
		}
		else
		{
			changeGroup = ExtendedItem.Context.OpenGroup("Resize", extendedItemArray);
		}
		_isResizing = true;
	}

	private void CommitOperation()
	{
		if (operation != null)
		{
			Polygon polygon = ExtendedItem.View as Polygon;
			Polyline polyline = ExtendedItem.View as Polyline;
			PointCollection pointCollection = ((polyline != null) ? polyline.Points : polygon.Points);
			foreach (int item in _selectedPoints.Keys.ToList())
			{
				_selectedPoints[item] = pointCollection[item];
			}
			ExtendedItem.Properties.GetProperty((polyline != null) ? Polyline.PointsProperty : Polygon.PointsProperty).SetValue(pointCollection);
			operation.Commit();
			operation = null;
		}
		else
		{
			if (changeGroup != null)
			{
				changeGroup.Commit();
			}
			changeGroup = null;
		}
		_isResizing = false;
		Invalidate();
	}

	protected void drag_Changed(DragListener drag)
	{
		PointCollection pointCollection = GetPointCollection();
		if (drag.Target is MultiPointThumb multiPointThumb)
		{
			double num = 0.0;
			double num2 = 0.0;
			if (_zoom != null)
			{
				num = drag.Delta.X * (1.0 / _zoom.CurrentZoom);
				num2 = drag.Delta.Y * (1.0 / _zoom.CurrentZoom);
			}
			double theta = ((_selectedPoints.Count != 1 || multiPointThumb.Index <= 0) ? (180.0 / Math.PI * Math.Atan2(num2, num)) : (180.0 / Math.PI * Math.Atan2(_selectedPoints[multiPointThumb.Index].Y + num2 - pointCollection[multiPointThumb.Index - 1].Y, _selectedPoints[multiPointThumb.Index].X + num - pointCollection[multiPointThumb.Index - 1].X)));
			int? snapangle = null;
			if ((Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift)) && (Keyboard.IsKeyDown(Key.LeftAlt) || Keyboard.IsKeyDown(Key.RightAlt)))
			{
				if (!_isDragging && _selectedPoints.Count == 1 && (Math.Abs(num) > 0.0 || Math.Abs(num2) > 0.0))
				{
					Point value = pointCollection[multiPointThumb.Index];
					pointCollection.Insert(multiPointThumb.Index, value);
					CreateThumb(PlacementAlignment.BottomRight, Cursors.Cross, multiPointThumb.Index);
					foreach (FrameworkElement child in adornerPanel.Children)
					{
						if (child is MultiPointThumb)
						{
							MultiPointThumb multiPointThumb2 = child as MultiPointThumb;
							if (multiPointThumb2.Index > multiPointThumb.Index)
							{
								multiPointThumb2.Index++;
							}
						}
					}
					multiPointThumb.Index++;
					ResetThumbs();
					SelectThumb(multiPointThumb);
				}
				snapangle = 10;
			}
			else if (Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift))
			{
				snapangle = 10;
			}
			else if (Keyboard.IsKeyDown(Key.LeftAlt) || Keyboard.IsKeyDown(Key.RightAlt))
			{
				snapangle = 45;
			}
			_isDragging = true;
			pointCollection = MovePoints(pointCollection, num, num2, theta, snapangle);
		}
		(drag.Target as DesignerThumb).InvalidateArrange();
	}

	protected void drag_Completed(DragListener drag)
	{
		if (drag.Target is MultiPointThumb)
		{
			if (operation != null && drag.IsCanceled)
			{
				operation.Abort();
			}
			else if (drag.IsCanceled)
			{
				changeGroup.Abort();
			}
			CommitOperation();
		}
	}

	protected override void OnInitialized()
	{
		base.OnInitialized();
		PointCollection pointCollection = GetPointCollection();
		resizeThumbs = new List<DesignerThumb>();
		for (int i = 0; i < pointCollection.Count; i++)
		{
			CreateThumb(PlacementAlignment.BottomRight, Cursors.Cross, i);
		}
		Invalidate();
		ResetThumbs();
		_isDragging = false;
		extendedItemArray[0] = ExtendedItem;
		ExtendedItem.PropertyChanged += OnPropertyChanged;
		resizeBehavior = PlacementOperation.GetPlacementBehavior(extendedItemArray);
		UpdateAdornerVisibility();
	}

	private PointCollection GetPointCollection()
	{
		Polygon polygon = ExtendedItem.View as Polygon;
		return (!(ExtendedItem.View is Polyline polyline)) ? polygon.Points : polyline.Points;
	}

	private PointCollection MovePoints(PointCollection pc, double displacementX, double displacementY, double theta, int? snapangle)
	{
		foreach (int key in _selectedPoints.Keys)
		{
			Point value = pc[key];
			double num = _selectedPoints[key].X + displacementX;
			double num2 = _selectedPoints[key].Y + displacementY;
			if (snapangle.HasValue && _selectedPoints.Count > 0)
			{
				if (Math.Abs(theta) < (double?)snapangle || 180.0 - Math.Abs(theta) < (double?)snapangle)
				{
					num2 = ((_selectedPoints.Count == 1) ? pc[key - 1].Y : (num2 - displacementY));
				}
				else if (Math.Abs(90.0 - Math.Abs(theta)) < (double?)snapangle)
				{
					num = ((_selectedPoints.Count == 1) ? pc[key - 1].X : (num - displacementX));
				}
			}
			value.X = num;
			value.Y = num2;
			pc[key] = value;
		}
		return pc;
	}

	public void KeyDownAction(object sender, KeyEventArgs e)
	{
		if (IsArrowKey(e.Key) && operation == null)
		{
			SetOperation();
			_movingDistance = 0;
		}
		int num = ((e.Key == Key.Left) ? (Keyboard.IsKeyDown(Key.LeftShift) ? (_movingDistance - 10) : (_movingDistance - 1)) : 0);
		int num2 = ((e.Key == Key.Up) ? (Keyboard.IsKeyDown(Key.LeftShift) ? (_movingDistance - 10) : (_movingDistance - 1)) : 0);
		int num3 = ((e.Key == Key.Right) ? (Keyboard.IsKeyDown(Key.LeftShift) ? (_movingDistance + 10) : (_movingDistance + 1)) : 0);
		int num4 = ((e.Key == Key.Down) ? (Keyboard.IsKeyDown(Key.LeftShift) ? (_movingDistance + 10) : (_movingDistance + 1)) : 0);
		_movingDistance = num + num3 + num2 + num4;
	}

	public void KeyUpAction(object sender, KeyEventArgs e)
	{
		if (IsArrowKey(e.Key))
		{
			CommitOperation();
		}
	}

	private bool IsArrowKey(Key key)
	{
		return key == Key.Left || key == Key.Right || key == Key.Up || key == Key.Down;
	}
}
