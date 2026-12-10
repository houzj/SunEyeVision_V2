using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class GridBlockRender : DrawingVisual
{
	private Grid parent;

	public GridBlockRender(Grid subRoot)
	{
		parent = subRoot;
	}

	internal void UpdateRenderBounds(Size boundsSize, List<GridBlockInfo> infos)
	{
		using DrawingContext drawingContext = RenderOpen();
		for (int i = 0; i < infos.Count; i++)
		{
			GridBlockInfo gridBlockInfo = infos[i];
			double x = ((parent.ColumnDefinitions.Count == 0) ? 0.0 : parent.ColumnDefinitions[gridBlockInfo.col].Offset);
			double y = ((parent.RowDefinitions.Count == 0) ? 0.0 : parent.RowDefinitions[gridBlockInfo.row].Offset);
			double num = ((parent.ColumnDefinitions.Count == 0) ? boundsSize.Width : parent.ColumnDefinitions[gridBlockInfo.col].ActualWidth);
			double num2 = ((parent.RowDefinitions.Count == 0) ? boundsSize.Height : parent.RowDefinitions[gridBlockInfo.row].ActualHeight);
			num += 0.5;
			num2 += 0.5;
			if (num < 0.0)
			{
				num = 0.0;
			}
			if (num2 < 0.0)
			{
				num2 = 0.0;
			}
			DrawGridBlock(drawingContext, new Rect(x, y, num, num2), gridBlockInfo.color);
		}
	}

	private void DrawGridBlock(DrawingContext drawingContext, Rect rect, Brush brush)
	{
		drawingContext.DrawRectangle(brush, null, rect);
	}
}
