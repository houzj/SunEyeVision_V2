using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceModel.Model;

public class VmDynamicIODefine
{
	public struct IoNameInfo(string aName, IMVS_MODULE_BASE_DATA_TYPE aTypeName)
	{
		public string Name = aName;

		public IMVS_MODULE_BASE_DATA_TYPE TypeName = aTypeName;
	}
}
