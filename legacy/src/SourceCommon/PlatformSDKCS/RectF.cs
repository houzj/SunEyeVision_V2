namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 浮点型矩形框
/// </summary>
public class RectF : IBaseData
{
	private byte[] m_ptRectFCommon = new byte[128];

	/// <param name="RectPoint">中心点</param>
	public PointF RectPoint { get; set; }

	/// <param name="RectWidth">宽</param>
	public float RectWidth { get; set; }

	/// <param name="RectHeight">高</param>
	public float RectHeight { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_RECT_F;

	public RectF()
	{
		RectPoint = new PointF();
		RectWidth = 0f;
		RectHeight = 0f;
	}

	public RectF(PointF rectPoint, float rectWidth, float rectHeight)
	{
		RectPoint = rectPoint;
		RectWidth = rectWidth;
		RectHeight = rectHeight;
	}

	/// <summary>
	/// 该数据类型不支持该互换接口
	/// </summary>
	public byte[] GetDataForMVDConvert()
	{
		return null;
	}

	/// <summary>
	/// 该数据类型不支持该互换接口
	/// </summary>
	public void SetDataForMVDConvert(byte[] inputRectFCommon)
	{
	}
}
