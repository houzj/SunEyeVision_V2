using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using ICSharpCode.WpfDesign.Designer.themes;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// PathContextMenu
/// </summary>
public partial class PathContextMenu : ContextMenu, IComponentConnector
{
	private DesignItem designItem;

	public PathContextMenu(DesignItem designItem)
	{
		this.designItem = designItem;
		SpecialInitializeComponent();
	}

	/// <summary>
	/// Fixes InitializeComponent with multiple Versions of same Assembly loaded
	/// </summary>
	public void SpecialInitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri(VersionedAssemblyResourceDictionary.GetXamlNameForType(GetType()), UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
		InitializeComponent();
	}

	private void Click_ConvertToFigures(object sender, RoutedEventArgs e)
	{
		Path path = this.designItem.Component as Path;
		if (path.Data is StreamGeometry)
		{
			StreamGeometry streamGeometry = path.Data as StreamGeometry;
			PathGeometry flattenedPathGeometry = streamGeometry.GetFlattenedPathGeometry();
			DesignItem value = this.designItem.Services.Component.RegisterComponentForDesigner(flattenedPathGeometry);
			this.designItem.Properties[Path.DataProperty].SetValue(value);
		}
		else
		{
			if (!(path.Data is PathGeometry))
			{
				return;
			}
			PathGeometry pathGeometry = path.Data as PathGeometry;
			PathFigureCollection figures = pathGeometry.Figures;
			PathGeometry pathGeometry2 = new PathGeometry();
			DesignItem designItem = this.designItem.Services.Component.RegisterComponentForDesigner(pathGeometry2);
			foreach (PathFigure item in figures)
			{
				designItem.Properties[PathGeometry.FiguresProperty].CollectionElements.Add(FigureToDesignItem(item));
			}
			this.designItem.Properties[Path.DataProperty].SetValue(pathGeometry2);
		}
	}

	private DesignItem FigureToDesignItem(PathFigure pf)
	{
		DesignItem designItem = this.designItem.Services.Component.RegisterComponentForDesigner(new PathFigure());
		designItem.Properties[PathFigure.StartPointProperty].SetValue(pf.StartPoint);
		designItem.Properties[PathFigure.IsClosedProperty].SetValue(pf.IsClosed);
		foreach (PathSegment segment in pf.Segments)
		{
			designItem.Properties[PathFigure.SegmentsProperty].CollectionElements.Add(SegmentToDesignItem(segment));
		}
		return designItem;
	}

	private DesignItem SegmentToDesignItem(PathSegment s)
	{
		DesignItem designItem = this.designItem.Services.Component.RegisterComponentForDesigner(s.Clone());
		if (!s.IsStroked)
		{
			designItem.Properties[PathSegment.IsStrokedProperty].SetValue(s.IsStroked);
		}
		if (s.IsSmoothJoin)
		{
			designItem.Properties[PathSegment.IsSmoothJoinProperty].SetValue(s.IsSmoothJoin);
		}
		if (s is LineSegment)
		{
			designItem.Properties[LineSegment.PointProperty].SetValue(((LineSegment)s).Point);
		}
		else if (s is QuadraticBezierSegment)
		{
			designItem.Properties[QuadraticBezierSegment.Point1Property].SetValue(((QuadraticBezierSegment)s).Point1);
			designItem.Properties[QuadraticBezierSegment.Point2Property].SetValue(((QuadraticBezierSegment)s).Point2);
		}
		else if (s is BezierSegment)
		{
			designItem.Properties[BezierSegment.Point1Property].SetValue(((BezierSegment)s).Point1);
			designItem.Properties[BezierSegment.Point2Property].SetValue(((BezierSegment)s).Point2);
			designItem.Properties[BezierSegment.Point3Property].SetValue(((BezierSegment)s).Point3);
		}
		else if (s is ArcSegment)
		{
			designItem.Properties[ArcSegment.PointProperty].SetValue(((ArcSegment)s).Point);
			designItem.Properties[ArcSegment.IsLargeArcProperty].SetValue(((ArcSegment)s).IsLargeArc);
			designItem.Properties[ArcSegment.RotationAngleProperty].SetValue(((ArcSegment)s).RotationAngle);
			designItem.Properties[ArcSegment.SizeProperty].SetValue(((ArcSegment)s).Size);
			designItem.Properties[ArcSegment.SweepDirectionProperty].SetValue(((ArcSegment)s).SweepDirection);
		}
		else if (s is PolyLineSegment)
		{
			designItem.Properties[PolyLineSegment.PointsProperty].SetValue(((PolyLineSegment)s).Points);
		}
		else if (s is PolyQuadraticBezierSegment)
		{
			designItem.Properties[PolyQuadraticBezierSegment.PointsProperty].SetValue(((PolyQuadraticBezierSegment)s).Points);
		}
		else if (s is PolyBezierSegment)
		{
			designItem.Properties[PolyBezierSegment.PointsProperty].SetValue(((PolyBezierSegment)s).Points);
		}
		return designItem;
	}
}
