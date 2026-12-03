using System.Collections.Generic;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Core;

public struct LinkModuleInfo
{
	public uint RootID;

	public uint ID;

	public uint ParentID;

	public List<ImvsSdkDefine.IMVS_MODULE_INFO> astStackModuleInfo;
}
