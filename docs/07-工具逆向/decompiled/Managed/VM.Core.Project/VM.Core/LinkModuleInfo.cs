using System.Collections.Generic;
using VM.PlatformSDKCS;

namespace VM.Core;

public struct LinkModuleInfo
{
	public uint RootID;

	public uint ID;

	public uint ParentID;

	public List<ImvsSdkDefine.IMVS_MODULE_INFO> astStackModuleInfo;
}
