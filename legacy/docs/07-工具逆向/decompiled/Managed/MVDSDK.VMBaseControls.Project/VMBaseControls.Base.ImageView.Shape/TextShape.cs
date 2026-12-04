using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using VMControls.RenderInterface;

namespace VMBaseControls.Base.ImageView.Shape;

[ShapeDisplayForInterfaceType(typeof(IMultiText))]
public class TextShape
{
	public static void AddMultiText(IMultiText multiText, int ImageSourceWidth, int ImageSourceHeight, double ControlToImageRadio, Canvas container)
	{
		if (multiText.Texts == null || ImageSourceWidth == 0 || ImageSourceHeight == 0)
		{
			return;
		}
		foreach (IGrouping<Point, IText> item in (from p in multiText.Texts
			group p by p.Position).ToList())
		{
			double addPos = 0.0;
			foreach (IText item2 in item)
			{
				addPos = AddTextBlock(item2, addPos, ImageSourceWidth, ControlToImageRadio, container);
			}
		}
	}

	private static double AddTextBlock(IText text, double addPos, int ImageSourceWidth, double ControlToImageRadio, Canvas container)
	{
		TextBlock textBlock = new TextBlock();
		textBlock.IsHitTestVisible = false;
		textBlock.TextWrapping = TextWrapping.Wrap;
		textBlock.SetValue(Canvas.TopProperty, (text.Position.Y + addPos) * ControlToImageRadio);
		textBlock.SetValue(Canvas.LeftProperty, text.Position.X * ControlToImageRadio);
		textBlock.Text = text.Content;
		textBlock.MaxWidth = (double)ImageSourceWidth * ControlToImageRadio;
		textBlock.FontSize = Math.Max(6, text.FontSize);
		textBlock.Foreground = DrawShapeHelper.GetBrushByString(text.Stroke);
		textBlock.Opacity = text.Opacity;
		Size textDisplayWidth = DrawShapeHelper.GetTextDisplayWidth(textBlock.Text, textBlock.FontFamily, textBlock.FontStyle, textBlock.FontWeight, textBlock.FontStretch, textBlock.FontSize);
		container.Children.Add(textBlock);
		return textDisplayWidth.Height / ControlToImageRadio + addPos + 0.5;
	}
}
