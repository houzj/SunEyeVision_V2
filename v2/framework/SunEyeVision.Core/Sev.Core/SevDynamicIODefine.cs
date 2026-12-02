using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Core;

public class SevDynamicIODefine
{
	public struct IoNameInfo(string aName, IMVS_MODULE_BASE_DATA_TYPE aTypeName)
	{
		public string Name = aName;

		public IMVS_MODULE_BASE_DATA_TYPE TypeName = aTypeName;
	}
}
