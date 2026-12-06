namespace SunEyeVision.WpfCustomPlot;

public class CirclePoint : BasePlotPoint
{
	public PlotShapeTypeEnum plotShapeType;

	public string circleSeqID;

	public string CircleID => circleSeqID.Substring(0, circleSeqID.Length - 1);

	public string CircleSeq => circleSeqID.Substring(circleSeqID.Length - 1);

	public CirclePoint(double _x, double _y, PlotShapeTypeEnum _plotShapeType, string _seqID)
		: base(_x, _y)
	{
		plotShapeType = _plotShapeType;
		circleSeqID = _seqID;
	}

	public static string CreateShapeID(double x, double y, double height, double width, double angle, double rectseq)
	{
		return $"{x}-{y}-{height}-{width}-{angle}-{rectseq}";
	}
}
