using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.CaliperCorner;

/// <summary>
/// 边缘交点参数对象（原厂 IMVSCaliperCornerModuCs 的 <c>CaliperCornerParam : CModuleParamBase</c>）。
///
/// 原件构造时建立 <c>new CaliperCornerRoiManager(this, "RoiType", "Full Box")</c>
/// （artifacts/decompile/Location-CaliperCorner/IMVSCaliperCornerModuCs.decompiled.cs:587）。
/// 检测区域在参数页由 <c>ROISelecter</c> 写回两条 Box 条目（DoubleBox 形态，见 <see cref="CaliperCornerModule"/>），
/// 其余 21 项参数由包内 IMVSCaliperCornerModuAlgorithm.xml 提供默认值，代码统一从 <c>Params</c> 读取。
/// </summary>
public class CaliperCornerParam : CModuleParamBase
{
	/// <summary>ROI 二进制头长度（ROIType + 条目数）。</summary>
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public CaliperCornerParam(uint moduleId)
		: base(moduleId)
	{
		// 原厂 CaliperCornerParam 构造函数（decompiled.cs:587）。
		RoiManager = new RoiManager(this, "RoiType", "Full Box");
	}

	/// <summary>
	/// 写「外部屏蔽区为空」的默认值：头部 <c>[0][0]</c>，其中 0 = <c>ROIType.Avoid</c>（无 ROI）。
	/// 不写这个 2 字节头，参数页屏蔽区控件会得到「参数不存在」并显示读取失败。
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
