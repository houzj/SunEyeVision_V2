using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.PairLine;

/// <summary>
/// 平行线查找参数对象（原厂 IMVSPairLineModuCs 的 <c>PairLineParam : CModuleParamBase</c>）。
///
/// 原件构造时建立 <c>new PairLineRoiManager(this, "RoiType", "Box")</c>
/// （artifacts/decompile/Location-PairLine/IMVSPairLineModuCs.decompiled.cs:648）。
/// 其余 23 项参数由包内 IMVSPairLineModuAlgorithm.xml 提供默认值，代码统一从 <c>Params</c> 读取。
/// </summary>
public class PairLineParam : CModuleParamBase
{
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public PairLineParam(uint moduleId)
		: base(moduleId)
	{
		// 原厂 PairLineParam 构造函数（decompiled.cs:648）。
		RoiManager = new RoiManager(this, "RoiType", "Box");
	}

	/// <summary>
	/// 写「外部屏蔽区为空」的默认值：头部 <c>[0][0]</c>，其中 0 = <c>ROIType.Avoid</c>（无 ROI）。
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
