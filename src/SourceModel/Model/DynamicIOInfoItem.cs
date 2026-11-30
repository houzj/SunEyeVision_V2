using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// CH: 单个动态IO信息结构 | EN: Dynamic IO Information Item
/// </summary>
[Serializable]
public struct DynamicIOInfoItem
{
	/// <param name="nIOType">CH: 动态IO类型 | EN: Dynamic IO Type</param>
	public ObjectIODataType nIOType;

	/// <param name="strIOName">CH: 动态IO名称 | EN: Dynamic IO Name</param>
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
	public string strIOName;
}
