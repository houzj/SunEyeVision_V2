using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using VMControls.RenderInterface;

namespace VMBaseControls.Base.ImageView.Shape;

public class PointShape : ShapeControlBase
{
	private const double WIDTH_BASE = 3.0;

	public Point CenterPoint { get; set; }

	public static System.Windows.Shapes.Shape GetPointGeometry(IPoint point, int ImageSourceWidth, int ImageSourceHeight, double ControlToImageRadio, double ThicknessScale)
	{
		PointShape pointShape = new PointShape();
		double num = 1.0;
		if (ImageSourceWidth == 0 || ImageSourceHeight == 0)
		{
			return null;
		}
		if (ThicknessScale != 0.0)
		{
			num = ThicknessScale;
		}
		pointShape.geometry.AddGeometry(new LineGeometry
		{
			StartPoint = new Point((point.Point.X + 0.5) * ControlToImageRadio, (point.Point.Y + 0.5) * ControlToImageRadio - point.StrokeThickness * 3.0 / num),
			EndPoint = new Point((point.Point.X + 0.5) * ControlToImageRadio, (point.Point.Y + 0.5) * ControlToImageRadio + point.StrokeThickness * 3.0 / num)
		});
		pointShape.geometry.AddGeometry(new LineGeometry
		{
			StartPoint = new Point((point.Point.X + 0.5) * ControlToImageRadio - point.StrokeThickness * 3.0 / num, (point.Point.Y + 0.5) * ControlToImageRadio),
			EndPoint = new Point((point.Point.X + 0.5) * ControlToImageRadio + point.StrokeThickness * 3.0 / num, (point.Point.Y + 0.5) * ControlToImageRadio)
		});
		pointShape.Stroke = DrawShapeHelper.GetBrushByString(point.Stroke);
		ToolTip toolTip = new ToolTip();
		toolTip.Content = point.ToolTip;
		toolTip.StaysOpen = true;
		pointShape.ToolTip = toolTip;
		pointShape.Opacity = point.Opacity;
		pointShape.Fill = DrawShapeHelper.GetBrushByString(point.Fill);
		pointShape.IsHitTestVisible = !string.IsNullOrEmpty(point.ToolTip);
		pointShape.StrokeThickness = point.StrokeThickness / num;
		pointShape.BaseStrokeThickness = point.StrokeThickness;
		pointShape.ControlToImageRadio = ControlToImageRadio;
		pointShape.ImageSourceWidth = ImageSourceWidth;
		pointShape.ImageSourceHeight = ImageSourceHeight;
		pointShape.CenterPoint = point.Point;
		return pointShape;
	}

	protected override void ChangeThickness()
	{
		base.ChangeThickness();
		SetLineGeometry();
	}

	private void SetLineGeometry()
	{
		double num = 1.0;
		if (ImageSourceWidth != 0 && ImageSourceHeight != 0)
		{
			if (ThicknessScale != 0.0)
			{
				num = ThicknessScale;
			}
			geometry.Clear();
			geometry.AddGeometry(new LineGeometry
			{
				StartPoint = new Point((CenterPoint.X + 0.5) * ControlToImageRadio, (CenterPoint.Y + 0.5) * ControlToImageRadio - BaseStrokeThickness * 3.0 / num),
				EndPoint = new Point((CenterPoint.X + 0.5) * ControlToImageRadio, (CenterPoint.Y + 0.5) * ControlToImageRadio + BaseStrokeThickness * 3.0 / num)
			});
			geometry.AddGeometry(new LineGeometry
			{
				StartPoint = new Point((CenterPoint.X + 0.5) * ControlToImageRadio - BaseStrokeThickness * 3.0 / num, (CenterPoint.Y + 0.5) * ControlToImageRadio),
				EndPoint = new Point((CenterPoint.X + 0.5) * ControlToImageRadio + BaseStrokeThickness * 3.0 / num, (CenterPoint.Y + 0.5) * ControlToImageRadio)
			});
		}
	}

	static PointShape()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(PointShape), new FrameworkPropertyMetadata(typeof(PointShape)));
	}
}
