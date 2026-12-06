namespace SunEyeVision.WpfCustomPlot;

public class LinePoint : BasePlotPoint
{
	public PlotShapeTypeEnum plotShapeType;

	public string lineSeqID;

	public string LineID => lineSeqID.Substring(0, lineSeqID.Length - 1);

	public string LineSeq => lineSeqID.Substring(lineSeqID.Length - 1);

	public LinePoint(double _x, double _y, PlotShapeTypeEnum _plotShapeType, string _lineSeqID)
		: base(_x, _y)
	{
		plotShapeType = _plotShapeType;
		lineSeqID = _lineSeqID;
	}

	public static string CreateLineID(double x, double y, double x1, double y1, double lineseq)
	{
		return $"{x}-{y}-{x1}-{y1}-{lineseq}";
	}
}
