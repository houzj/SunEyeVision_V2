using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using VMControls.RenderInterface;

namespace VMBaseControls.Base.ImageView.Shape;

public static class DrawShapeHelper
{
	private struct MultiText : IMultiText, IShape, IShapeBase
	{
		public List<IText> Texts { get; set; }

		public double Opacity { get; set; }

		public string Stroke { get; set; }

		public string Fill { get; set; }

		public double StrokeThickness { get; set; }

		public string ToolTip { get; set; }
	}

	private static BrushConverter brushConverter = new BrushConverter();

	public static void DrawShapes(List<object> shapes, IList<object> itemsource, ImageViewBox imageView, bool isLowQuality = false)
	{
		try
		{
			if (shapes == null || shapes.Count < 1 || itemsource == null)
			{
				return;
			}
			Type type = shapes.FirstOrDefault().GetType();
			Type type2 = type.GetInterfaces().SingleOrDefault((Type p) => typeof(IShape).IsAssignableFrom(p) && p != typeof(IShape));
			if (type2 == null)
			{
				type2 = type.GetInterfaces().SingleOrDefault((Type p) => typeof(IShapeBase).IsAssignableFrom(p) && p != typeof(IShapeBase) && p != typeof(IShape));
				if (type2 == null)
				{
					return;
				}
			}
			if (type2 == typeof(IText))
			{
				MultiText multiText = (MultiText)PretreatTexts(shapes);
				itemsource.Add(multiText);
				return;
			}
			if (type2 == typeof(IOutlinePoint))
			{
				foreach (object shape in shapes)
				{
					IOutlinePoint item = shape as IOutlinePoint;
					if (itemsource.FirstOrDefault((object p) => p is IMultiPoint) is IMultiPoint multiPoint)
					{
						multiPoint.OutlinePoints.Add(item);
					}
				}
				return;
			}
			if (type2 == typeof(IMicroPoint))
			{
				int count = shapes.Count;
				for (int num = 0; num < count; num++)
				{
					IMicroPoint item2 = shapes[num] as IMicroPoint;
					if (itemsource.FirstOrDefault((object p) => p is IMultiPoint) is IMultiPoint multiPoint2)
					{
						multiPoint2.MicroPoints.Add(item2);
					}
				}
				return;
			}
			if (((type2 == typeof(IRectangle)) & isLowQuality) && shapes.Count > 100)
			{
				int count2 = shapes.Count;
				for (int num2 = 0; num2 < count2; num2++)
				{
					IRectangle item3 = shapes[num2] as IRectangle;
					if (itemsource.FirstOrDefault((object p) => p is IMultiPoint) is IMultiPoint multiPoint3)
					{
						multiPoint3.Rectangles.Add(item3);
					}
				}
				return;
			}
			foreach (object shape2 in shapes)
			{
				itemsource.Add(shape2);
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	public static object PretreatTexts(List<object> texts)
	{
		MultiText multiText = new MultiText
		{
			Texts = new List<IText>()
		};
		foreach (object text2 in texts)
		{
			IText text = text2 as IText;
			multiText.Texts.Add(text);
			multiText.Opacity = text.Opacity;
		}
		return multiText;
	}

	public static int XmlColorToInt(string xmlString)
	{
		if (xmlString != "")
		{
			return ColorTranslator.FromHtml(xmlString).ToArgb();
		}
		return 0;
	}

	public static System.Windows.Media.Brush GetBrushByString(string color)
	{
		if (!string.IsNullOrWhiteSpace(color))
		{
			try
			{
				return brushConverter.ConvertFromString(color) as System.Windows.Media.Brush;
			}
			catch
			{
			}
		}
		return null;
	}

	private static FormattedText MeasureText(string str, System.Windows.Media.FontFamily fontFamily, System.Windows.FontStyle fontStyle, FontWeight fontWeight, FontStretch fontStretch, double FontSize)
	{
		return new FormattedText(str, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, new Typeface(fontFamily, fontStyle, fontWeight, fontStretch), FontSize, System.Windows.Media.Brushes.Black);
	}

	public static System.Windows.Size GetTextDisplayWidth(string str, System.Windows.Media.FontFamily fontFamily, System.Windows.FontStyle fontStyle, FontWeight fontWeight, FontStretch fontStretch, double FontSize)
	{
		FormattedText formattedText = MeasureText(str, fontFamily, fontStyle, fontWeight, fontStretch, FontSize);
		return new System.Windows.Size(formattedText.Width, formattedText.Height);
	}
}
