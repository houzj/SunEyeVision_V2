using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class GridCellLineRender : DrawingVisual
{
	private Grid parent;

	private Comparison<Rect> comparison;

	private Comparison<Rect> comparison1;

	public GridCellLineRender(Grid subRoot)
	{
		parent = subRoot;
		comparison = (Rect p1, Rect p2) => (p1.X != p2.X) ? ((!(p1.X < p2.X)) ? 1 : (-1)) : 0;
		comparison1 = (Rect p1, Rect p2) => (p1.Y != p2.Y) ? ((!(p1.Y < p2.Y)) ? 1 : (-1)) : 0;
	}

	private void DrawCellLine(bool isRow, DrawingContext drawingContext, double boundsWidth, int i, Rect[] infos, Pen pen)
	{
		double num = (isRow ? parent.RowDefinitions[i].Offset : parent.ColumnDefinitions[i].Offset);
		List<Rect> list = (isRow ? infos.Where((Rect p) => p.Y < (double)i && p.Y + p.Height > (double)i).ToList() : infos.Where((Rect p) => p.X < (double)i && p.X + p.Width > (double)i).ToList());
		if (Enumerable.Count(list) > 0)
		{
			list.Sort(isRow ? comparison : comparison1);
			int num2 = 0;
			int num3 = 0;
			foreach (Rect item in list)
			{
				num3 = (isRow ? ((int)item.X) : ((int)item.Y));
				if (num3 > num2)
				{
					double num4 = (isRow ? parent.ColumnDefinitions[num2].Offset : parent.RowDefinitions[num2].Offset);
					double num5 = (isRow ? parent.ColumnDefinitions[num3].Offset : parent.RowDefinitions[num3].Offset);
					if (isRow)
					{
						DrawGridLine(drawingContext, new Point(num4, num), new Point(num5, num), pen);
					}
					else
					{
						DrawGridLine(drawingContext, new Point(num, num4), new Point(num, num5), pen);
					}
				}
				num2 = (isRow ? ((int)item.Right) : ((int)item.Bottom));
			}
			if (isRow ? (parent.ColumnDefinitions.Count > num2) : (parent.RowDefinitions.Count > num2))
			{
				double num6 = (isRow ? parent.ColumnDefinitions[num2].Offset : parent.RowDefinitions[num2].Offset);
				if (isRow)
				{
					DrawGridLine(drawingContext, new Point(num6, num), new Point(boundsWidth, num), pen);
				}
				else
				{
					DrawGridLine(drawingContext, new Point(num, num6), new Point(num, boundsWidth), pen);
				}
			}
		}
		else if (isRow)
		{
			DrawGridLine(drawingContext, new Point(0.0, num), new Point(boundsWidth, num), pen);
		}
		else
		{
			DrawGridLine(drawingContext, new Point(num, 0.0), new Point(num, boundsWidth), pen);
		}
	}

	internal void UpdateRenderBounds(Size boundsSize, Rect[] infos, Brush brush)
	{
		Pen pen = new Pen
		{
			Thickness = 1.0,
			Brush = brush
		};
		pen.Freeze();
		using DrawingContext drawingContext = RenderOpen();
		for (int i = 1; i < parent.RowDefinitions.Count; i++)
		{
			DrawCellLine(isRow: true, drawingContext, boundsSize.Width, i, infos, pen);
		}
		for (int j = 1; j < parent.ColumnDefinitions.Count; j++)
		{
			DrawCellLine(isRow: false, drawingContext, boundsSize.Height, j, infos, pen);
		}
	}

	private void DrawGridLine(DrawingContext drawingContext, Point p1, Point p2, Pen pen)
	{
		drawingContext.DrawLine(pen, p1, p2);
	}

	internal void Clear()
	{
		using (RenderOpen())
		{
		}
	}
}
