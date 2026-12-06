using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.LineFind;

/// <summary>
/// 直线查找参数对象（原厂 IMVSLineFindModuCs 的 <c>LineFindParam : CModuleParamBase</c>）。
///
/// 原件构造时建立 <c>new LineFindRoiManager(this, "RoiType", "LineCaliper")</c>
/// （LineFindParam.cs:517）与图像输入项；其余 24 项参数由包内 LineFindAlgorithm.xml 提供默认值，
/// 代码统一从 <c>Params</c> 读取，不再重复声明一套默认值。
/// 原厂无 "Full"：创建时的默认直线卡尺 ROI 由 <c>RoiManager.SetDefaultRoi()</c> 写（创建钩子里调用）。
/// </summary>
public class LineFindParam : CModuleParamBase
{
	/// <summary>各 ROI 参数的二进制格式：[ROIType(:byte)][条目数(:byte)] + 各条目数据。</summary>
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public LineFindParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "LineCaliper");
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
