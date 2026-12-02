using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Frontend.Base;

public class IMVS_MODULE_RESULT_INFO
{
	public uint nProcessID { get; internal set; }

	public string strParamName { get; internal set; }

	public int nParamType { get; internal set; }

	public int nValueNum { get; internal set; }

	public int nValueStatus { get; internal set; }

	public int[] pIntValue { get; internal set; }

	public float[] pFloatValue { get; internal set; }

	public ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[] pStringValue { get; internal set; }

	public ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[] pImageValue { get; internal set; }

	public ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[] pChunkValue { get; internal set; }
}
