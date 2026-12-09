using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.RectFind;

/// <summary>
/// 矩形检测参数对象（原厂 IMVSRectFindModuCs 的 <c>RectFindParam : CModuleParamBase</c>）。
///
/// 原件构造时建立 <c>new RectFindRoiManager(this, "RoiType", "Full Box")</c>
/// （artifacts/decompile/Location-RectFind/IMVSRectFindModuCs.decompiled.cs:822）。
/// 其余 28 项参数由包内 IMVSRectFindModuAlgorithm.xml 提供默认值，代码统一从 <c>Params</c> 读取。
/// </summary>
public class RectFindParam : CModuleParamBase
{
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public RectFindParam(uint moduleId)
		: base(moduleId)
	{
		// 原厂 RectFindParam 构造函数（decompiled.cs:822）。
		RoiManager = new RoiManager(this, "RoiType", "Full Box");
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
