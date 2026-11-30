using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using VMControls.RenderInterface;

namespace VMBaseControls.Base.ImageView.Shape;

public class LineShape : ShapeControlBase
{
	public static ShapeControlBase GetLineGeometry(ILine line, int ImageSourceWidth, int ImageSourceHeight, double ControlToImageRadio, double ThicknessScale)
	{
		if (ImageSourceWidth == 0 || ImageSourceHeight == 0)
		{
			return null;
		}
		LineShape lineShape = new LineShape();
		Point startPoint = new Point(0.0, 0.0);
		Point endPoint = new Point(0.0, 0.0);
		bool flag = false;
		if (line.IsThroughLine)
		{
			flag = CalBoderPoint(new Point(line.StartPoint.X, line.StartPoint.Y), new Point(line.EndPoint.X, line.EndPoint.Y), ImageSourceWidth, ImageSourceHeight, out var borderPoint, out var borderPoint2);
			if (flag)
			{
				startPoint.X = (borderPoint.X + 0.5) * ControlToImageRadio;
				startPoint.Y = (borderPoint.Y + 0.5) * ControlToImageRadio;
				endPoint.X = (borderPoint2.X + 0.5) * ControlToImageRadio;
				endPoint.Y = (borderPoint2.Y + 0.5) * ControlToImageRadio;
			}
		}
		if (!flag)
		{
			startPoint.X = (line.StartPoint.X + 0.5) * ControlToImageRadio;
			startPoint.Y = (line.StartPoint.Y + 0.5) * ControlToImageRadio;
			endPoint.X = (line.EndPoint.X + 0.5) * ControlToImageRadio;
			endPoint.Y = (line.EndPoint.Y + 0.5) * ControlToImageRadio;
		}
		lineShape.geometry.AddGeometry(new LineGeometry
		{
			StartPoint = startPoint,
			EndPoint = endPoint
		});
		lineShape.Stroke = DrawShapeHelper.GetBrushByString(line.Stroke);
		lineShape.ToolTip = new ToolTip
		{
			Content = line.ToolTip,
			StaysOpen = true
		};
		lineShape.Opacity = line.Opacity;
		lineShape.Fill = DrawShapeHelper.GetBrushByString(line.Fill);
		lineShape.IsHitTestVisible = !string.IsNullOrEmpty(line.ToolTip);
		lineShape.StrokeThickness = line.StrokeThickness / ThicknessScale;
		lineShape.BaseStrokeThickness = line.StrokeThickness;
		return lineShape;
	}

	private static bool CalBoderPoint(Point pt1, Point pt2, int Width, int Height, out Point borderPoint1, out Point borderPoint2)
	{
		borderPoint1 = default;
		borderPoint2 = default;
		if (pt1.X == pt2.X && pt1.Y == pt2.Y)
		{
			return false;
		}
		if (pt1.X == pt2.X)
		{
			borderPoint1.X = pt1.X;
			borderPoint1.Y = 0.0;
			borderPoint2.X = pt1.X;
			borderPoint2.Y = Height;
		}
		else if (pt1.Y == pt2.Y)
		{
			borderPoint1.X = 0.0;
			borderPoint1.Y = pt1.Y;
			borderPoint2.X = Width;
			borderPoint2.Y = pt1.Y;
		}
		else
		{
			Point[] array = new Point[4];
			int[] array2 = new int[4] { 1, 1, 1, 1 };
			double num = 0.0;
			double num2 = 0.0;
			num = (pt1.Y - pt2.Y) / (pt1.X - pt2.X);
			num2 = pt2.Y - num * pt2.X;
			array[0].X = 0.0;
			array[0].Y = num2;
			if (array[0].Y < 0.0 || array[0].Y > (double)Height)
			{
				array2[0] = 0;
			}
			array[1].X = Width;
			array[1].Y = num * array[1].X + num2;
			if (array[1].Y < 0.0 || array[1].Y > (double)Height)
			{
				array2[1] = 0;
			}
			array[2].Y = 0.0;
			array[2].X = (array[2].Y - num2) / num;
			if (array[2].X < 0.0 || array[2].X > (double)Width)
			{
				array2[2] = 0;
			}
			array[3].Y = Height;
			array[3].X = (array[3].Y - num2) / num;
			if (array[3].X < 0.0 || array[3].X > (double)Width)
			{
				array2[3] = 0;
			}
			int num3 = 0;
			for (int i = 0; i < 4; i++)
			{
				if (array2[i] == 1)
				{
					switch (num3)
					{
					case 0:
						borderPoint1.X = array[i].X;
						borderPoint1.Y = array[i].Y;
						num3++;
						break;
					case 1:
						borderPoint2.X = array[i].X;
						borderPoint2.Y = array[i].Y;
						break;
					}
				}
			}
		}
		return true;
	}

	static LineShape()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(LineShape), new FrameworkPropertyMetadata(typeof(LineShape)));
	}
}
