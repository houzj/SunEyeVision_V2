using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using VMControls.RenderInterface;

namespace VMBaseControls.Base.ImageView.Shape;

public class CircelShape : ShapeControlBase
{
	public static ShapeControlBase GetCircleGeometry(ICircle Circle, int ImageSourceWidth, int ImageSourceHeight, double ControlToImageRadio, double ThicknessScale)
	{
		if (ImageSourceWidth == 0 || ImageSourceHeight == 0)
		{
			return null;
		}
		CircelShape circelShape = new CircelShape();
		double num = Circle.Radius * ControlToImageRadio;
		double x = (Circle.CenterPoint.X + 0.5) * ControlToImageRadio;
		double y = (Circle.CenterPoint.Y + 0.5) * ControlToImageRadio;
		circelShape.geometry.AddGeometry(new EllipseGeometry
		{
			RadiusX = num,
			RadiusY = num,
			Center = new Point(x, y)
		});
		circelShape.Stroke = DrawShapeHelper.GetBrushByString(Circle.Stroke);
		circelShape.ToolTip = new ToolTip
		{
			Content = Circle.ToolTip,
			StaysOpen = true
		};
		circelShape.Opacity = Circle.Opacity;
		circelShape.Fill = DrawShapeHelper.GetBrushByString(Circle.Fill);
		circelShape.IsHitTestVisible = !string.IsNullOrEmpty(Circle.ToolTip);
		circelShape.StrokeThickness = Circle.StrokeThickness / ThicknessScale;
		circelShape.BaseStrokeThickness = Circle.StrokeThickness;
		return circelShape;
	}

	static CircelShape()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(CircelShape), new FrameworkPropertyMetadata(typeof(CircelShape)));
	}
}
