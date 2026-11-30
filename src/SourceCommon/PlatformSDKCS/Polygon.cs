namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class Polygon : IBaseData
{
	public PointF[] VertexPoints { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_POLYGON;

	public Polygon()
	{
	}

	public Polygon(PointF[] vertexPoints)
	{
		VertexPoints = vertexPoints;
	}
}
