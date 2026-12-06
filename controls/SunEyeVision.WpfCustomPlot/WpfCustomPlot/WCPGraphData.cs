namespace SunEyeVision.WpfCustomPlot;

public class WCPGraphData
{
	public double key;

	public double value;

	public int seq;

	public string shapeGroupID;

	public double shapeHeight;

	public double shapeWidth;

	public double shapeAngle;

	public string shapeColor;

	public string shapeFillColor;

	public double shapeOpacity;

	public double shapeStrokeThickness;

	public string shapeTip;

	public double shapeFontsize;

	public string shapeShowText;

	public PlotShapeTypeEnum plotShapeType;

	public WCPGraphData(double _key, double _value)
	{
		key = _key;
		value = _value;
	}

	public WCPGraphData(double _key, double _value, int _seq)
	{
		key = _key;
		value = _value;
		seq = _seq;
	}
}
