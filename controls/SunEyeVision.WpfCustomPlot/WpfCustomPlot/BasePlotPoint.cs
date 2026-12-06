namespace SunEyeVision.WpfCustomPlot;

public class BasePlotPoint
{
	public double x;

	public double y;

	public string color = "";

	public string fillColor;

	public double opacity;

	public double strokeThickness;

	public string tip;

	public double fontSize;

	public bool isRangePoint;

	public double rangeSourcePointX;

	public double rangeSourcePointY;

	public double sorceX
	{
		get
		{
			if (isRangePoint)
			{
				return rangeSourcePointX;
			}
			return x;
		}
	}

	public double sorceY
	{
		get
		{
			if (isRangePoint)
			{
				return rangeSourcePointY;
			}
			return y;
		}
	}

	public BasePlotPoint(double _x, double _y)
	{
		x = _x;
		y = _y;
	}
}
