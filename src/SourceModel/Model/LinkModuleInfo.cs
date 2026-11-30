using System.Collections.Generic;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceModel.Model;

public struct LinkModuleInfo
{
	public uint RootID;

	public uint ID;

	public uint ParentID;

	public List<ImvsSdkDefine.IMVS_MODULE_INFO> astStackModuleInfo;
}
