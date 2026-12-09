using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.FeatureMatch;

/// <summary>
/// 特征匹配参数对象（原厂 <c>HPFeatureMatchParam : CModuleParamBase</c> /
/// <c>FastFeatureMatchParam : CModuleParamBase</c>）。
///
/// 原件构造时建立 <c>new HPFeatureMatchRoiManager(this, "RoiType", "Box Polygon")</c>
/// （HP）与 <c>"Full Box Polygon"</c>（Fast）——证据：
/// artifacts/decompile/Location-HPFeatureMatch/IMVSHPFeatureMatchModuCs.decompiled.cs:1197-1204（构造）
/// 与 artifacts/decompile/Location-FastFeatureMatch/IMVSFastFeatureMatchModuCs.decompiled.cs:899。
/// 其余运行页参数由包内 <c>*Algorithm.xml</c> 提供默认值。
/// </summary>
public class FeatureMatchParam : CModuleParamBase
{
	/// <summary>各 ROI 参数的二进制格式：[ROIType(:byte)][条目数(:byte)] + 各条目数据。</summary>
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public FeatureMatchParam(uint moduleId, string roiType)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", roiType);
	}

	/// <summary>
	/// 写「外部屏蔽区为空」的默认值：头部 <c>[0][0]</c>（0 = 无 ROI，条目数 0）。
	/// 不写这 2 字节头，参数页读 ExternRoiType 会得到「参数不存在」。
	/// </summary>
	public void EnsureEmptyExternRoi()
	{
		IntPtr buffer = Marshal.AllocHGlobal(RoiHeaderLength);
		try
		{
			Marshal.WriteByte(buffer, 0, 0);
			Marshal.WriteByte(buffer, 1, 0);
			SetBinaryData("ExternRoiType", buffer, RoiHeaderLength);
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}
}
