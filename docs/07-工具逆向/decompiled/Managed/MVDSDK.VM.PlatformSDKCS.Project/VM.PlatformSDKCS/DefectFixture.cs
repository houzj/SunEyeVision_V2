namespace VM.PlatformSDKCS;

public class DefectFixture : IBaseData
{
	public float MinWidth { get; set; }

	public float MaxWidth { get; set; }

	public float AverageWidth { get; set; }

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
}
