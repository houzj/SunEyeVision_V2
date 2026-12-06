using System.Collections.Generic;
using System.Windows;

namespace SunEyeVision.WpfCustomPlot.PlotBaseData;

public class WCustomPolt
{
	public List<WCPGraph> wCPGraphs = new List<WCPGraph>();

	internal WCPAxisRect defaultAxisRect;

	internal WCPAxis xAxis;

	internal WCPAxis yAxis;

	internal double _lbWidth_left;

	internal WCustomPlotControl wCustomPlotControl;

	public PlotPoint _SelectPoint;

	public PlotPoint SelectPoint
	{
		get
		{
			return _SelectPoint;
		}
		set
		{
			if (value != null && _SelectPoint != null)
			{
				if (value.x != _SelectPoint.x || value.y != _SelectPoint.y)
				{
					_SelectPoint = value;
					wCustomPlotControl?.TriggerOnSelectPointChange(_SelectPoint.x, _SelectPoint.y);
				}
			}
			else
			{
				_SelectPoint = value;
			}
		}
	}

	public WCustomPolt()
	{
		defaultAxisRect = new WCPAxisRect(this, setupDefaultAxes: true);
		xAxis = defaultAxisRect.Axis(WCPAxis.AxisType.atBottom);
		yAxis = defaultAxisRect.Axis(WCPAxis.AxisType.atLeft);
	}

	internal void Update()
	{
		defaultAxisRect.Update();
	}

	internal void Update_iRect(Size newSize)
	{
		defaultAxisRect.SetiRect(newSize);
	}

	internal void Update_mRect()
	{
		Size size = new Size
		{
			Width = defaultAxisRect.iRect.Width - _lbWidth_left,
			Height = defaultAxisRect.iRect.Height
		};
		defaultAxisRect.SetmRect(size);
	}

	public WCPGraph AddGraph()
	{
		WCPGraph wCPGraph = new WCPGraph(xAxis, yAxis, this);
		wCPGraphs.Add(wCPGraph);
		GraphSelected(wCPGraph);
		return wCPGraph;
	}

	public void GraphSelected(WCPGraph graph)
	{
		foreach (WCPGraph wCPGraph in wCPGraphs)
		{
			if (graph == wCPGraph)
			{
				wCPGraph.isSelected = true;
			}
			else
			{
				wCPGraph.isSelected = false;
			}
		}
	}

	public WCPGraph GraphNearest(PlotPoint curMovePoint)
	{
		WCPGraph wCPGraph = null;
		double num = double.MaxValue;
		foreach (WCPGraph wCPGraph2 in wCPGraphs)
		{
			wCPGraph2.isNearest = false;
			if (wCPGraph2.nearestData != null && wCPGraph2.nearestData.x != double.MaxValue && wCPGraph2.nearestData.y != double.MaxValue)
			{
				double num2 = xAxis.CoordToPixel(wCPGraph2.nearestData.x);
				double num3 = yAxis.CoordToPixel(wCPGraph2.nearestData.y);
				double num4 = (curMovePoint.x - num2) * (curMovePoint.x - num2) + (curMovePoint.y - num3) * (curMovePoint.y - num3);
				if (num4 < num)
				{
					wCPGraph = wCPGraph2;
					num = num4;
				}
			}
		}
		if (wCPGraph != null)
		{
			wCPGraph.isNearest = true;
		}
		return wCPGraph;
	}

	public void ChangeSelected()
	{
		foreach (WCPGraph wCPGraph in wCPGraphs)
		{
			if (wCPGraph.isNearest)
			{
				wCPGraph.isSelected = true;
			}
			else
			{
				wCPGraph.isSelected = false;
			}
		}
	}
}
