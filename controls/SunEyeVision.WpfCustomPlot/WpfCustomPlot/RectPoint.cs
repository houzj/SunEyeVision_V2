namespace SunEyeVision.WpfCustomPlot;

public class RectPoint : BasePlotPoint
{
	public PlotShapeTypeEnum plotShapeType;

	public string rectSeqID;

	public double angle;

	public double height;

	public double width;

	public string RectID => rectSeqID.Substring(0, rectSeqID.Length - 1);

	public string RectSeq => rectSeqID.Substring(rectSeqID.Length - 1);

	public RectPoint(double _x, double _y, PlotShapeTypeEnum _plotShapeType, string _rectSeqID)
		: base(_x, _y)
	{
		plotShapeType = _plotShapeType;
		rectSeqID = _rectSeqID;
	}

	public static string CreatRectID(double x, double y, double height, double width, double angle, double rectseq)
	{
		return $"{x}-{y}-{height}-{width}-{angle}-{rectseq}";
	}
}
