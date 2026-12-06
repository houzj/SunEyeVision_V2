namespace SunEyeVision.WpfCustomPlot;

public class CrossPoint : BasePlotPoint
{
	public int len = 5;

	public CrossPoint(double _x, double _y, int _len)
		: base(_x, _y)
	{
		len = _len;
	}
}
