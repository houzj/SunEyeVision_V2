using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.UIExtensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// Description of PathHandlerExtension.
/// </summary>
[ExtensionFor(typeof(Path))]
public class PathHandlerExtension : LineExtensionBase, IKeyDown, IKeyUp
{
	private enum PathPartConvertType
	{
		insertPoint,
		ToLineSegment,
		ToBezierSegment,
		ToQuadricBezierSegment,
		ToArcSegment
	}

	protected class PathPoint : INotifyPropertyChanged
	{
		private Point _point;

		private Action<Point> _setLambda;

		private Action _save;

		private Shape _shape;

		public Point Point
		{
			get
			{
				return _point;
			}
			set
			{
				if (_setLambda != null)
				{
					_point = value;
					_setLambda(value);
					if (PropertyChanged != null)
					{
						PropertyChanged(this, new PropertyChangedEventArgs("Point"));
						PropertyChanged(this, new PropertyChangedEventArgs("TranslatedPoint"));
					}
				}
			}
		}

		public Point TranslatedPoint
		{
			get
			{
				if (_shape.RenderedGeometry.Transform == null)
				{
					return Point;
				}
				return _shape.RenderedGeometry.Transform.Transform(Point);
			}
			set
			{
				if (_shape.RenderedGeometry.Transform == null)
				{
					Point = value;
				}
				else
				{
					Point = _shape.RenderedGeometry.Transform.Inverse.Transform(value);
				}
			}
		}

		public PathPoint ParentPathPoint { get; set; }

		public Point ReferencePoint { get; private set; }

		public object Object { get; private set; }

		public object ParentObject { get; private set; }

		public int PolyLineIndex { get; set; }

		public PathPoint TargetPathPoint { get; set; }

		public event PropertyChangedEventHandler PropertyChanged;

		public PathPoint(Point point, object @object, object parentObject, Action<Point> setLambda, Action save, Shape shape)
		{
			_point = point;
			_setLambda = setLambda;
			Object = @object;
			ParentObject = parentObject;
			_shape = shape;
			_save = save;
		}

		public void Commit()
		{
			_save();
		}
	}

	protected class PathThumb : PointThumb
	{
		public int Index { get; set; }

		public PathPoint PathPoint { get; set; }

		public PathThumb(int index, PathPoint pathpoint)
		{
			Index = index;
			PathPoint = pathpoint;
			Binding binding = new Binding("TranslatedPoint")
			{
				Source = PathPoint,
				Mode = BindingMode.OneWay
			};
			SetBinding(PointThumb.PointProperty, binding);
		}
	}

	protected class RelativeToPointConverter : IValueConverter
	{
		private PathPoint pathPoint;

		public RelativeToPointConverter(PathPoint pathPoint)
		{
			this.pathPoint = pathPoint;
		}

		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			Point point = (Point)value;
			return point - new Vector(pathPoint.TranslatedPoint.X, pathPoint.TranslatedPoint.Y);
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}

	private readonly Dictionary<int, Point> _selectedPoints = new Dictionary<int, Point>();

	private bool _isDragging;

	private ZoomControl _zoom;

	private List<PathPoint> pathPoints = null;

	private bool _isKeyboardMoveing;

	private int _movingDistanceX;

	private int _movingDistanceY;

	public bool InvokeDefaultAction => _selectedPoints.Count == 0 || _selectedPoints.Count == pathPoints.Count - 1;

	protected virtual Control[] BuildMenu(PathPoint pathpoint)
	{
		List<Control> list = new List<Control>();
		MenuItem menuItem = null;
		if (pathpoint.TargetPathPoint == null && (pathpoint.Object is LineSegment || pathpoint.Object is PolyLineSegment || pathpoint.Object is BezierSegment || pathpoint.Object is QuadraticBezierSegment || pathpoint.Object is ArcSegment))
		{
			menuItem = new MenuItem
			{
				Header = "insert Point",
				HorizontalContentAlignment = HorizontalAlignment.Left,
				VerticalContentAlignment = VerticalAlignment.Center
			};
			menuItem.Click += (object s, RoutedEventArgs e) =>
			{
				ConvertPart(((DependencyObject)s).TryFindParent<PathThumb>(), PathPartConvertType.insertPoint);
			};
			list.Add(menuItem);
			menuItem = new MenuItem
			{
				Header = "to Line Segment",
				HorizontalContentAlignment = HorizontalAlignment.Left,
				VerticalContentAlignment = VerticalAlignment.Center
			};
			menuItem.Click += (object s, RoutedEventArgs e) =>
			{
				ConvertPart(((DependencyObject)s).TryFindParent<PathThumb>(), PathPartConvertType.ToLineSegment);
			};
			list.Add(menuItem);
			menuItem = new MenuItem
			{
				Header = "to Bezier Segment",
				HorizontalContentAlignment = HorizontalAlignment.Left,
				VerticalContentAlignment = VerticalAlignment.Center
			};
			menuItem.Click += (object s, RoutedEventArgs e) =>
			{
				ConvertPart(((DependencyObject)s).TryFindParent<PathThumb>(), PathPartConvertType.ToBezierSegment);
			};
			list.Add(menuItem);
			menuItem = new MenuItem
			{
				Header = "to Quadric Bezier Segment",
				HorizontalContentAlignment = HorizontalAlignment.Left,
				VerticalContentAlignment = VerticalAlignment.Center
			};
			menuItem.Click += (object s, RoutedEventArgs e) =>
			{
				ConvertPart(((DependencyObject)s).TryFindParent<PathThumb>(), PathPartConvertType.ToQuadricBezierSegment);
			};
			list.Add(menuItem);
			menuItem = new MenuItem
			{
				Header = "to Arc Segment",
				HorizontalContentAlignment = HorizontalAlignment.Left,
				VerticalContentAlignment = VerticalAlignment.Center
			};
			menuItem.Click += (object s, RoutedEventArgs e) =>
			{
				ConvertPart(((DependencyObject)s).TryFindParent<PathThumb>(), PathPartConvertType.ToArcSegment);
			};
			list.Add(menuItem);
			list.Add(new Separator());
			menuItem = new MenuItem
			{
				Header = "is Stroked",
				IsChecked = ((PathSegment)pathpoint.Object).IsStroked,
				HorizontalContentAlignment = HorizontalAlignment.Left,
				VerticalContentAlignment = VerticalAlignment.Center
			};
			menuItem.Click += (object s, RoutedEventArgs e) =>
			{
				ChangeIsStroked(((DependencyObject)s).TryFindParent<PathThumb>(), (MenuItem)s);
			};
			list.Add(menuItem);
			menuItem = new MenuItem
			{
				Header = "is Smooth Join",
				IsChecked = ((PathSegment)pathpoint.Object).IsSmoothJoin,
				HorizontalContentAlignment = HorizontalAlignment.Left,
				VerticalContentAlignment = VerticalAlignment.Center
			};
			list.Add(menuItem);
		}
		if (pathpoint.Object is ArcSegment)
		{
			menuItem = new MenuItem
			{
				Header = "is large Arc",
				IsChecked = ((ArcSegment)pathpoint.Object).IsLargeArc,
				HorizontalContentAlignment = HorizontalAlignment.Left,
				VerticalContentAlignment = VerticalAlignment.Center
			};
			list.Add(menuItem);
			menuItem = new MenuItem
			{
				Header = "Rotation Angle",
				IsChecked = true,
				HorizontalContentAlignment = HorizontalAlignment.Left,
				VerticalContentAlignment = VerticalAlignment.Center
			};
			list.Add(menuItem);
			menuItem = new MenuItem
			{
				Header = "Clockwise SweepDirection",
				IsChecked = (((ArcSegment)pathpoint.Object).SweepDirection == SweepDirection.Clockwise),
				HorizontalContentAlignment = HorizontalAlignment.Left,
				VerticalContentAlignment = VerticalAlignment.Center
			};
			list.Add(menuItem);
		}
		if (pathpoint.Object is PathFigure)
		{
			menuItem = new MenuItem
			{
				Header = "is Closed",
				IsChecked = ((PathFigure)pathpoint.Object).IsClosed,
				HorizontalContentAlignment = HorizontalAlignment.Left,
				VerticalContentAlignment = VerticalAlignment.Center
			};
			menuItem.Click += (object s, RoutedEventArgs e) =>
			{
				ChangeIsClosed(((DependencyObject)s).TryFindParent<PathThumb>(), (MenuItem)s);
			};
			list.Add(menuItem);
		}
		if (!list.Any())
		{
			return null;
		}
		return list.ToArray();
	}

	protected virtual PathThumb CreateThumb(PlacementAlignment alignment, Cursor cursor, int index, PathPoint pathpoint, Transform transform)
	{
		PathThumb pathThumb = new PathThumb(index, pathpoint)
		{
			Cursor = cursor
		};
		pathThumb.OperationMenu = BuildMenu(pathpoint);
		pathThumb.InnerRenderTransform = (Transform)transform.Inverse;
		if (pathpoint.TargetPathPoint != null)
		{
			pathThumb.IsEllipse = true;
			pathThumb.Foreground = Brushes.Blue;
			Binding binding = new Binding("TranslatedPoint")
			{
				Source = pathpoint.TargetPathPoint,
				Mode = BindingMode.OneWay,
				Converter = new RelativeToPointConverter(pathpoint)
			};
			pathThumb.SetBinding(PointThumb.RelativeToPointProperty, binding);
		}
		AdornerPanel.SetPlacement(pathThumb, pathThumb.AdornerPlacement);
		adornerPanel.Children.Add(pathThumb);
		DragListener dragListener = new DragListener(pathThumb);
		dragListener.Transform = transform;
		WeakEventManager<DesignerThumb, MouseButtonEventArgs>.AddHandler(pathThumb, "PreviewMouseLeftButtonDown", ResizeThumbOnMouseLeftButtonUp);
		dragListener.Started += drag_Started;
		dragListener.Changed += drag_Changed;
		dragListener.Completed += drag_Completed;
		return pathThumb;
	}

	private void ConvertPart(PathThumb senderThumb, PathPartConvertType convertType)
	{
		if (senderThumb != null && senderThumb.PathPoint != null && senderThumb.PathPoint.ParentObject is PathFigure)
		{
			PathFigure pathFigure = senderThumb.PathPoint.ParentObject as PathFigure;
			PathSegment pathSegment = senderThumb.PathPoint.Object as PathSegment;
			int num = pathFigure.Segments.IndexOf(pathSegment);
			Point point = senderThumb.PathPoint.Point;
			if (pathSegment is PolyLineSegment)
			{
				PolyLineSegment polyLineSegment = pathSegment as PolyLineSegment;
				IEnumerable<Point> items = polyLineSegment.Points.Take(senderThumb.PathPoint.PolyLineIndex);
				IEnumerable<Point> items2 = polyLineSegment.Points.Skip(senderThumb.PathPoint.PolyLineIndex + 1);
				Point point2 = polyLineSegment.Points[senderThumb.PathPoint.PolyLineIndex];
				pathFigure.Segments.RemoveAt(num);
				PolyLineSegment polyLineSegment2 = new PolyLineSegment();
				polyLineSegment2.Points.AddRange(items);
				pathFigure.Segments.Insert(num, polyLineSegment2);
				pathSegment = new LineSegment
				{
					Point = point2
				};
				pathFigure.Segments.Insert(num + 1, pathSegment);
				PolyLineSegment polyLineSegment3 = new PolyLineSegment();
				polyLineSegment3.Points.AddRange(items2);
				pathFigure.Segments.Insert(num + 2, polyLineSegment3);
				num++;
			}
			else if (!(pathSegment is PolyBezierSegment) && !(pathSegment is PolyQuadraticBezierSegment))
			{
			}
			pathFigure.Segments.RemoveAt(num);
			Point point3 = senderThumb.PathPoint.ParentPathPoint.Point - (senderThumb.PathPoint.ParentPathPoint.Point - point) / 2.0;
			PathSegment pathSegment2 = null;
			switch (convertType)
			{
			case PathPartConvertType.ToBezierSegment:
				pathSegment2 = new BezierSegment
				{
					Point1 = point3 - new Vector(40.0, 40.0),
					Point2 = point3 + new Vector(-40.0, 40.0),
					Point3 = point
				};
				break;
			case PathPartConvertType.ToQuadricBezierSegment:
				pathSegment2 = new QuadraticBezierSegment
				{
					Point1 = point - new Vector(40.0, 40.0),
					Point2 = point
				};
				break;
			case PathPartConvertType.ToArcSegment:
				pathSegment2 = new ArcSegment
				{
					Point = point,
					Size = new Size(20.0, 20.0)
				};
				break;
			case PathPartConvertType.insertPoint:
				pathFigure.Segments.Insert(num, pathSegment);
				pathSegment2 = new LineSegment
				{
					Point = point3
				};
				break;
			default:
				pathSegment2 = new LineSegment
				{
					Point = point
				};
				break;
			}
			pathFigure.Segments.Insert(num, pathSegment2);
			operation = PlacementOperation.Start(extendedItemArray, PlacementType.MovePoint);
			CommitOperation();
		}
		ExtendedItem.ReapplyAllExtensions();
	}

	private void ChangeIsClosed(PathThumb senderThumb, MenuItem menuItem)
	{
		if (senderThumb != null && senderThumb.PathPoint != null)
		{
			PathFigure pathFigure = senderThumb.PathPoint.Object as PathFigure;
			pathFigure.IsClosed = !pathFigure.IsClosed;
			menuItem.IsChecked = pathFigure.IsClosed;
		}
	}

	private void ChangeIsStroked(PathThumb senderThumb, MenuItem menuItem)
	{
		if (senderThumb != null && senderThumb.PathPoint != null && senderThumb.PathPoint.Object is PathSegment pathSegment)
		{
			pathSegment.IsStroked = !pathSegment.IsStroked;
			menuItem.IsChecked = pathSegment.IsStroked;
		}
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

	private void SelectThumb(PathThumb mprt)
	{
		CommitOrAbortKeyboardOperation();
		List<PathPoint> points = GetPoints();
		Point translatedPoint = points[mprt.Index].TranslatedPoint;
		_selectedPoints.Add(mprt.Index, translatedPoint);
		mprt.IsPrimarySelection = false;
	}

	private void ResizeThumbOnMouseLeftButtonUp(object sender, MouseButtonEventArgs mouseButtonEventArgs)
	{
		if (sender is PathThumb pathThumb)
		{
			if (!_selectedPoints.ContainsKey(pathThumb.Index) & !Keyboard.IsKeyDown(Key.LeftCtrl) & !Keyboard.IsKeyDown(Key.RightCtrl))
			{
				ResetThumbs();
			}
			if (!_selectedPoints.ContainsKey(pathThumb.Index))
			{
				SelectThumb(pathThumb);
			}
			_isDragging = false;
		}
	}

	protected void drag_Started(DragListener drag)
	{
		if (drag.Target is PathThumb)
		{
			SetOperation();
		}
	}

	private void SetOperation()
	{
		DesignPanel child = ExtendedItem.Services.DesignPanel as DesignPanel;
		_zoom = child.TryFindParent<ZoomControl>();
		CommitOrAbortKeyboardOperation();
		operation = PlacementOperation.Start(extendedItemArray, PlacementType.MovePoint);
		_isResizing = true;
	}

	private void CommitOrAbortKeyboardOperation()
	{
		if (operation != null)
		{
			if (!_isKeyboardMoveing)
			{
				PlacementOperation placementOperation = operation;
				operation = null;
				placementOperation.Abort();
			}
			else
			{
				CommitOperation();
			}
		}
		_isKeyboardMoveing = false;
	}

	private void CommitOperation()
	{
		if (operation != null)
		{
			foreach (int key in _selectedPoints.Keys)
			{
				pathPoints[key].Commit();
			}
			PlacementOperation placementOperation = operation;
			operation = null;
			placementOperation.Commit();
			_isKeyboardMoveing = false;
			ExtendedItem.ReapplyExtension(typeof(PathHandlerExtension));
		}
		_isResizing = false;
	}

	protected void drag_Changed(DragListener drag)
	{
		if (drag.Target is PathThumb)
		{
			_isDragging = true;
			MovePoints(drag.Delta.X, drag.Delta.Y);
		}
	}

	protected void drag_Completed(DragListener drag)
	{
		if (drag.Target is PathThumb)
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
		pathPoints = GetPoints();
		resizeThumbs = new List<DesignerThumb>();
		Transform completeAppliedTransformationToView = ExtendedItem.GetCompleteAppliedTransformationToView();
		for (int i = 0; i < pathPoints.Count; i++)
		{
			CreateThumb(PlacementAlignment.BottomRight, Cursors.Cross, i, pathPoints[i], completeAppliedTransformationToView);
		}
		Invalidate();
		ResetThumbs();
		_isDragging = false;
		extendedItemArray[0] = ExtendedItem;
		ExtendedItem.PropertyChanged += OnPropertyChanged;
		resizeBehavior = PlacementOperation.GetPlacementBehavior(extendedItemArray);
		UpdateAdornerVisibility();
		ExtendedItem.Services.Selection.PrimarySelectionChanged += ExtendedItem_Services_Selection_PrimarySelectionChanged;
	}

	protected override void OnRemove()
	{
		ExtendedItem.Services.Selection.PrimarySelectionChanged -= ExtendedItem_Services_Selection_PrimarySelectionChanged;
		base.OnRemove();
	}

	private void ExtendedItem_Services_Selection_PrimarySelectionChanged(object sender, EventArgs e)
	{
		if (operation != null && _isKeyboardMoveing)
		{
			List<DesignItem> selectedComponents = ExtendedItem.Services.Selection.SelectedItems.ToList();
			CommitOrAbortKeyboardOperation();
			ExtendedItem.Services.Selection.SetSelectedComponents(selectedComponents);
		}
	}

	private List<PathPoint> GetPoints()
	{
		return GetPoints(ExtendedItem);
	}

	protected List<PathPoint> GetPoints(DesignItem designItem)
	{
		List<PathPoint> list = new List<PathPoint>();
		Path path = (Path)designItem.View;
		if (path == null)
		{
			return list;
		}
		Geometry data = path.Data;
		if (data == null)
		{
			return list;
		}
		AddGeometryPoints(list, data, path, () =>
		{
			designItem.Properties["Data"].SetValue(data.ToString());
		});
		return list;
	}

	protected void AddGeometryPoints(List<PathPoint> list, Geometry geometry, Shape shape, Action saveDesignItem)
	{
		if (geometry == null)
		{
			return;
		}
		if (geometry is CombinedGeometry)
		{
			CombinedGeometry combinedGeometry = geometry as CombinedGeometry;
			DesignItem designItem = ExtendedItem.Services.Component.GetDesignItem(combinedGeometry);
			if (designItem != null)
			{
				DesignItem dClosure = designItem;
				saveDesignItem = () =>
				{
					dClosure.Properties["Geometry1"].SetValue(((CombinedGeometry)dClosure.Component).Geometry1);
					dClosure.Properties["Geometry2"].SetValue(((CombinedGeometry)dClosure.Component).Geometry2);
				};
			}
			AddGeometryPoints(list, combinedGeometry.Geometry1, shape, saveDesignItem);
			AddGeometryPoints(list, combinedGeometry.Geometry2, shape, saveDesignItem);
			return;
		}
		if (geometry is GeometryGroup)
		{
			GeometryGroup geometryGroup = geometry as GeometryGroup;
			{
				foreach (Geometry item in geometryGroup.Children.ToList())
				{
					AddGeometryPoints(list, item, shape, saveDesignItem);
				}
				return;
			}
		}
		if (geometry is StreamGeometry)
		{
			StreamGeometry streamGeometry = geometry as StreamGeometry;
			PathGeometry pg = streamGeometry.GetFlattenedPathGeometry().Clone();
			DesignItem designItem2 = ExtendedItem.Services.Component.GetDesignItem(streamGeometry);
			if (designItem2 != null)
			{
				DesignItem dClosure2 = designItem2;
				saveDesignItem = () =>
				{
					dClosure2.ParentProperty.SetValue(Geometry.Parse(new GeometryConverter().ConvertToInvariantString(pg)));
				};
			}
			if (designItem2 != null)
			{
				if (!designItem2.ParentProperty.IsCollection)
				{
					((DependencyObject)designItem2.ParentProperty.DesignItem.Component).SetValue(designItem2.ParentProperty.DependencyProperty, pg);
				}
				else
				{
					GeometryGroup geometryGroup2 = ((DependencyObject)designItem2.ParentProperty.DesignItem.Component) as GeometryGroup;
					int index = geometryGroup2.Children.IndexOf(geometry);
					geometryGroup2.Children.RemoveAt(index);
					geometryGroup2.Children.Insert(index, pg);
				}
			}
			else
			{
				((Path)shape).Data = pg;
			}
			AddGeometryPoints(list, pg, shape, saveDesignItem);
		}
		else
		{
			if (geometry is PathGeometry)
			{
				PathGeometry pathGeometry = geometry as PathGeometry;
				DesignItem designItem3 = ExtendedItem.Services.Component.GetDesignItem(pathGeometry);
				if (designItem3 != null)
				{
					DesignItem dClosure3 = designItem3;
					saveDesignItem = () =>
					{
						dClosure3.Properties["Figures"].SetValue(((PathGeometry)dClosure3.Component).Figures);
					};
				}
				if (geometry == null)
				{
					return;
				}
				{
					foreach (PathFigure figure in pathGeometry.Figures)
					{
						DesignItem designItem4 = ExtendedItem.Services.Component.GetDesignItem(figure);
						if (designItem4 != null)
						{
							DesignItem ddClosure = designItem4;
							saveDesignItem = () =>
							{
								ddClosure.Properties["StartPoint"].SetValue(((PathFigure)ddClosure.Component).StartPoint);
							};
						}
						list.Add(new PathPoint(figure.StartPoint, figure, null, (Point p) =>
						{
							figure.StartPoint = p;
						}, saveDesignItem, shape));
						foreach (PathSegment s in figure.Segments)
						{
							PathPoint parentPathPoint = list.Last();
							if (s is LineSegment)
							{
								DesignItem designItem5 = ExtendedItem.Services.Component.GetDesignItem(s);
								if (designItem5 != null)
								{
									DesignItem dsClosure = designItem5;
									saveDesignItem = () =>
									{
										dsClosure.Properties["Point"].SetValue(((LineSegment)dsClosure.Component).Point);
									};
								}
								list.Add(new PathPoint(((LineSegment)s).Point, s, figure, (Point p) =>
								{
									((LineSegment)s).Point = p;
								}, saveDesignItem, shape)
								{
									ParentPathPoint = parentPathPoint
								});
							}
							else if (s is PolyLineSegment)
							{
								DesignItem designItem6 = ExtendedItem.Services.Component.GetDesignItem(s);
								if (designItem6 != null)
								{
									DesignItem dsClosure2 = designItem6;
									saveDesignItem = () =>
									{
										dsClosure2.Properties["Points"].SetValue(((PolyLineSegment)dsClosure2.Component).Points);
									};
								}
								PolyLineSegment poly = s as PolyLineSegment;
								for (int num = 0; num < poly.Points.Count; num++)
								{
									int closure_n = num;
									list.Add(new PathPoint(poly.Points[closure_n], s, figure, (Point p) =>
									{
										poly.Points[closure_n] = p;
									}, saveDesignItem, shape)
									{
										PolyLineIndex = closure_n,
										ParentPathPoint = parentPathPoint
									});
									parentPathPoint = list.Last();
								}
							}
							else if (s is BezierSegment)
							{
								DesignItem designItem7 = ExtendedItem.Services.Component.GetDesignItem(s);
								if (designItem7 != null)
								{
									DesignItem dsClosure3 = designItem7;
									saveDesignItem = () =>
									{
										dsClosure3.Properties["Point1"].SetValue(((BezierSegment)dsClosure3.Component).Point1);
										dsClosure3.Properties["Point2"].SetValue(((BezierSegment)dsClosure3.Component).Point2);
										dsClosure3.Properties["Point3"].SetValue(((BezierSegment)dsClosure3.Component).Point3);
									};
								}
								PathPoint pathPoint = new PathPoint(((BezierSegment)s).Point3, s, figure, (Point p) =>
								{
									((BezierSegment)s).Point3 = p;
								}, saveDesignItem, shape)
								{
									ParentPathPoint = parentPathPoint
								};
								PathPoint targetPathPoint = list.Last();
								list.Add(new PathPoint(((BezierSegment)s).Point1, s, figure, (Point p) =>
								{
									((BezierSegment)s).Point1 = p;
								}, saveDesignItem, shape)
								{
									TargetPathPoint = targetPathPoint
								});
								list.Add(new PathPoint(((BezierSegment)s).Point2, s, figure, (Point p) =>
								{
									((BezierSegment)s).Point2 = p;
								}, saveDesignItem, shape)
								{
									TargetPathPoint = pathPoint
								});
								list.Add(pathPoint);
							}
							else if (s is PolyBezierSegment)
							{
								DesignItem designItem8 = ExtendedItem.Services.Component.GetDesignItem(s);
								if (designItem8 != null)
								{
									DesignItem dsClosure4 = designItem8;
									saveDesignItem = () =>
									{
										dsClosure4.Properties["Points"].SetValue(((PolyBezierSegment)dsClosure4.Component).Points);
									};
								}
								PolyBezierSegment poly2 = s as PolyBezierSegment;
								for (int num2 = 0; num2 < poly2.Points.Count; num2 += 3)
								{
									int closure_n2 = num2;
									PathPoint targetPathPoint2 = list.Last();
									PathPoint pathPoint2 = new PathPoint(poly2.Points[closure_n2 + 2], s, figure, (Point p) =>
									{
										poly2.Points[closure_n2 + 2] = p;
									}, saveDesignItem, shape)
									{
										PolyLineIndex = closure_n2 + 2,
										ParentPathPoint = parentPathPoint
									};
									list.Add(new PathPoint(poly2.Points[closure_n2], s, figure, (Point p) =>
									{
										poly2.Points[closure_n2] = p;
									}, saveDesignItem, shape)
									{
										PolyLineIndex = closure_n2,
										TargetPathPoint = targetPathPoint2
									});
									list.Add(new PathPoint(poly2.Points[closure_n2 + 1], s, figure, (Point p) =>
									{
										poly2.Points[closure_n2 + 1] = p;
									}, saveDesignItem, shape)
									{
										PolyLineIndex = closure_n2 + 1,
										TargetPathPoint = pathPoint2
									});
									list.Add(pathPoint2);
									parentPathPoint = pathPoint2;
								}
							}
							else if (s is QuadraticBezierSegment)
							{
								DesignItem designItem9 = ExtendedItem.Services.Component.GetDesignItem(s);
								if (designItem9 != null)
								{
									DesignItem dsClosure5 = designItem9;
									saveDesignItem = () =>
									{
										dsClosure5.Properties["Point1"].SetValue(((QuadraticBezierSegment)dsClosure5.Component).Point1);
										dsClosure5.Properties["Point2"].SetValue(((QuadraticBezierSegment)dsClosure5.Component).Point2);
									};
								}
								PathPoint pathPoint3 = new PathPoint(((QuadraticBezierSegment)s).Point2, s, figure, (Point p) =>
								{
									((QuadraticBezierSegment)s).Point2 = p;
								}, saveDesignItem, shape)
								{
									ParentPathPoint = parentPathPoint
								};
								list.Add(new PathPoint(((QuadraticBezierSegment)s).Point1, s, figure, (Point p) =>
								{
									((QuadraticBezierSegment)s).Point1 = p;
								}, saveDesignItem, shape)
								{
									TargetPathPoint = pathPoint3
								});
								list.Add(pathPoint3);
							}
							else if (s is PolyQuadraticBezierSegment)
							{
								DesignItem designItem10 = ExtendedItem.Services.Component.GetDesignItem(s);
								if (designItem10 != null)
								{
									DesignItem dsClosure6 = designItem10;
									saveDesignItem = () =>
									{
										dsClosure6.Properties["Points"].SetValue(((PolyQuadraticBezierSegment)dsClosure6.Component).Points);
									};
								}
								PolyQuadraticBezierSegment poly3 = s as PolyQuadraticBezierSegment;
								for (int num3 = 0; num3 < poly3.Points.Count; num3 += 2)
								{
									int closure_n3 = num3;
									PathPoint pathPoint4 = new PathPoint(poly3.Points[closure_n3 + 1], s, figure, (Point p) =>
									{
										poly3.Points[closure_n3 + 1] = p;
									}, saveDesignItem, shape)
									{
										PolyLineIndex = closure_n3 + 1,
										ParentPathPoint = parentPathPoint
									};
									list.Add(new PathPoint(poly3.Points[closure_n3], s, figure, (Point p) =>
									{
										poly3.Points[closure_n3] = p;
									}, saveDesignItem, shape)
									{
										PolyLineIndex = closure_n3,
										TargetPathPoint = pathPoint4
									});
									list.Add(pathPoint4);
									parentPathPoint = pathPoint4;
								}
							}
							else
							{
								if (!(s is ArcSegment))
								{
									continue;
								}
								DesignItem designItem11 = ExtendedItem.Services.Component.GetDesignItem(s);
								if (designItem11 != null)
								{
									DesignItem dsClosure7 = designItem11;
									saveDesignItem = () =>
									{
										dsClosure7.Properties["Size"].SetValue(((ArcSegment)dsClosure7.Component).Size);
									};
								}
								ArcSegment arc = (ArcSegment)s;
								PathPoint pathPoint5 = new PathPoint(arc.Point, s, figure, (Point p) =>
								{
									arc.Point = p;
								}, saveDesignItem, shape)
								{
									ParentPathPoint = parentPathPoint
								};
								list.Add(new PathPoint(arc.Point - new Vector(arc.Size.Width, arc.Size.Height), s, figure, (Point p) =>
								{
									arc.Size = new Size(Math.Abs(arc.Point.X - p.X), Math.Abs(arc.Point.Y - p.Y));
								}, saveDesignItem, shape)
								{
									TargetPathPoint = pathPoint5
								});
								list.Add(pathPoint5);
							}
						}
					}
					return;
				}
			}
			if (geometry is RectangleGeometry)
			{
				RectangleGeometry rectangleGeometry = geometry as RectangleGeometry;
				list.Add(new PathPoint(rectangleGeometry.Rect.TopLeft, geometry, null, null, saveDesignItem, shape));
				list.Add(new PathPoint(rectangleGeometry.Rect.TopRight, geometry, null, null, saveDesignItem, shape));
				list.Add(new PathPoint(rectangleGeometry.Rect.BottomLeft, geometry, null, null, saveDesignItem, shape));
				list.Add(new PathPoint(rectangleGeometry.Rect.BottomRight, geometry, null, null, saveDesignItem, shape));
			}
			else if (geometry is EllipseGeometry)
			{
				EllipseGeometry g = geometry as EllipseGeometry;
				DesignItem designItem12 = ExtendedItem.Services.Component.GetDesignItem(g);
				if (designItem12 != null)
				{
					DesignItem dClosure4 = designItem12;
					saveDesignItem = () =>
					{
						dClosure4.Properties["Center"].SetValue(((EllipseGeometry)dClosure4.Component).Center);
					};
				}
				list.Add(new PathPoint(g.Center, geometry, null, (Point p) =>
				{
					g.Center = p;
				}, saveDesignItem, shape));
			}
			else
			{
				if (!(geometry is LineGeometry))
				{
					return;
				}
				LineGeometry g2 = geometry as LineGeometry;
				DesignItem designItem13 = ExtendedItem.Services.Component.GetDesignItem(g2);
				if (designItem13 != null)
				{
					DesignItem dClosure5 = designItem13;
					saveDesignItem = () =>
					{
						dClosure5.Properties["StartPoint"].SetValue(((LineGeometry)dClosure5.Component).StartPoint);
						dClosure5.Properties["EndPoint"].SetValue(((LineGeometry)dClosure5.Component).EndPoint);
					};
				}
				list.Add(new PathPoint(g2.StartPoint, geometry, null, (Point p) =>
				{
					g2.StartPoint = p;
				}, saveDesignItem, shape));
				list.Add(new PathPoint(g2.EndPoint, geometry, null, (Point p) =>
				{
					g2.EndPoint = p;
				}, saveDesignItem, shape));
			}
		}
	}

	private void MovePoints(double displacementX, double displacementY, bool useContainerBehavior = true)
	{
		Vector vector = new Vector(operation.PlacedItems[0].Bounds.TopLeft.X, operation.PlacedItems[0].Bounds.TopLeft.Y);
		foreach (int key in _selectedPoints.Keys)
		{
			Point point = pathPoints[key].TranslatedPoint;
			double x = _selectedPoints[key].X + displacementX;
			double y = _selectedPoints[key].Y + displacementY;
			point.X = x;
			point.Y = y;
			if (useContainerBehavior)
			{
				point = operation.CurrentContainerBehavior.PlacePoint(point + vector) - vector;
			}
			pathPoints[key].TranslatedPoint = point;
		}
	}

	public void KeyDownAction(object sender, KeyEventArgs e)
	{
		if (_selectedPoints.Count > 0)
		{
			if (IsArrowKey(e.Key) && operation == null)
			{
				SetOperation();
				_isKeyboardMoveing = true;
				_movingDistanceX = 0;
				_movingDistanceY = 0;
			}
			int num = ((e.Key == Key.Left) ? (Keyboard.IsKeyDown(Key.LeftShift) ? (-10) : (-1)) : 0);
			int num2 = ((e.Key == Key.Up) ? (Keyboard.IsKeyDown(Key.LeftShift) ? (-10) : (-1)) : 0);
			int num3 = ((e.Key == Key.Right) ? ((!Keyboard.IsKeyDown(Key.LeftShift)) ? 1 : 10) : 0);
			int num4 = ((e.Key == Key.Down) ? ((!Keyboard.IsKeyDown(Key.LeftShift)) ? 1 : 10) : 0);
			_movingDistanceX += num + num3;
			_movingDistanceY += num2 + num4;
			if (operation != null)
			{
				MovePoints(_movingDistanceX, _movingDistanceY, useContainerBehavior: false);
			}
		}
	}

	public void KeyUpAction(object sender, KeyEventArgs e)
	{
	}

	private bool IsArrowKey(Key key)
	{
		return key == Key.Left || key == Key.Right || key == Key.Up || key == Key.Down;
	}
}
