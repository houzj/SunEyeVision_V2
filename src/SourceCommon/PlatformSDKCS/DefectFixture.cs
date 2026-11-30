namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 缺陷综合信息
/// </summary>
public class DefectFixture : IBaseData
{
	/// <param name="MinWidth">最小宽度</param>
	public float MinWidth { get; set; }

	/// <param name="MaxWidth">最大宽度</param>
	public float MaxWidth { get; set; }

	/// <param name="AverageWidth">平均宽度</param>
	public float AverageWidth { get; set; }

	/// <param name="ApproximateArea">近似面积</param>
	public float ApproximateArea { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_DEFECT_FIXTURE;

	public DefectFixture()
	{
		MinWidth = 0f;
		MaxWidth = 0f;
		AverageWidth = 0f;
		ApproximateArea = 0f;
	}

	public DefectFixture(float minWidth, float maxWidth, float averageWidth, float approximateArea)
	{
		MinWidth = minWidth;
		MaxWidth = maxWidth;
		AverageWidth = averageWidth;
		ApproximateArea = approximateArea;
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
	public void SetDataForMVDConvert(byte[] inputDefectFixtureCommon)
	{
	}
}
