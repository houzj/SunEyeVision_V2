namespace SunEyeVision.WpfCustomPlot;

public class PolygonPoint : BasePlotPoint
{
	public PlotShapeTypeEnum plotShapeType;

	public string polygonSeqID;

	public string PolygonID => polygonSeqID.Substring(0, polygonSeqID.Length - 1);

	public string PolygonSeq => polygonSeqID.Substring(polygonSeqID.Length - 1);

	public PolygonPoint(double _x, double _y, PlotShapeTypeEnum _plotShapeType, string _polygonSeqID)
		: base(_x, _y)
	{
		plotShapeType = _plotShapeType;
		polygonSeqID = _polygonSeqID;
	}

	public static string CreatePolygonID(double x, double y, double x1, double y1, double x2, double y2, double count, double polygonseq)
	{
		return $"{x}-{y}-{x1}-{y1}-{x2}-{y2}-{count}-{polygonseq}";
	}
}
