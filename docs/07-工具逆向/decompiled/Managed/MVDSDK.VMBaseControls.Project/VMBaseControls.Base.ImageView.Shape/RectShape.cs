using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using VMControls.RenderInterface;

namespace VMBaseControls.Base.ImageView.Shape;

public class RectShape : ShapeControlBase
{
	public static ShapeControlBase GetRectGeometry(IRectangle Rect, int ImageSourceWidth, int ImageSourceHeight, double ControlToImageRadio, double ThicknessScale)
	{
		if (ImageSourceWidth == 0 || ImageSourceHeight == 0)
		{
			return null;
		}
		RectShape rectShape = new RectShape();
		double num = (Rect.CenterPoint.X - Rect.Width / 2.0 + 0.5) * ControlToImageRadio;
		double num2 = (Rect.CenterPoint.Y - Rect.Height / 2.0 + 0.5) * ControlToImageRadio;
		double num3 = Rect.Width * ControlToImageRadio;
		double num4 = Rect.Height * ControlToImageRadio;
		rectShape.geometry.AddGeometry(new RectangleGeometry
		{
			Rect = new Rect(num, num2, num3, num4)
		});
		rectShape.Stroke = DrawShapeHelper.GetBrushByString(Rect.Stroke);
		ToolTip toolTip = new ToolTip
		{
			Content = Rect.ToolTip,
			StaysOpen = true
		};
		rectShape.Opacity = Rect.Opacity;
		rectShape.ToolTip = toolTip;
		rectShape.StrokeThickness = Rect.StrokeThickness / ThicknessScale;
		rectShape.BaseStrokeThickness = Rect.StrokeThickness;
		TransformGroup renderTransform = new TransformGroup
		{
			Children = new TransformCollection
			{
				new SkewTransform
				{
					AngleX = Rect.SkewAngleX,
					AngleY = Rect.SkewAngleY,
					CenterX = num + num3 / 2.0,
					CenterY = num2 + num4 / 2.0
				},
				new RotateTransform
				{
					Angle = Rect.Angle,
					CenterX = num + num3 / 2.0,
					CenterY = num2 + num4 / 2.0
				}
			}
		};
		rectShape.RenderTransform = renderTransform;
		rectShape.IsHitTestVisible = !string.IsNullOrEmpty(Rect.ToolTip);
		rectShape.Fill = DrawShapeHelper.GetBrushByString(Rect.Fill);
		return rectShape;
	}

	static RectShape()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(RectShape), new FrameworkPropertyMetadata(typeof(RectShape)));
	}
}
