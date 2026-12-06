namespace SunEyeVision.WpfCustomPlot;

public class TextPoint : BasePlotPoint
{
	public PlotShapeTypeEnum plotShapeType;

	public string showText;

	public TextPoint(double _x, double _y, PlotShapeTypeEnum _plotShapeType)
		: base(_x, _y)
	{
		plotShapeType = _plotShapeType;
	}

	public static string CreateTextPointID(double x, double y)
	{
		return $"{x}-{y}";
	}
}
