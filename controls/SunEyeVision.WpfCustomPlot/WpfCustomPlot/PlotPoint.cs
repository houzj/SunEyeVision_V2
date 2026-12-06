namespace SunEyeVision.WpfCustomPlot;

public class PlotPoint : BasePlotPoint
{
	public bool isOverRange = false;

	public PlotPoint(double _x, double _y)
		: base(_x, _y)
	{
	}

	public PlotPoint(double _x, double _y, bool _isOverRange)
		: base(_x, _y)
	{
		isOverRange = _isOverRange;
	}
}
