namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public interface IBaseData
{
	IMVS_MODULE_BASE_DATA_TYPE BaseDataType { get; }

	byte[] GetDataForMVDConvert();

	void SetDataForMVDConvert(byte[] inputCommon);
}
