using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ContourMatch;

/// <summary>
/// 轮廓匹配参数对象（原厂 IMVSContourMatchModuCs 里的 <c>ContourMatchParam : CModuleParamBase</c>）。
///
/// 原件构造时声明全部参数项并建立
/// <c>new ContourMatchRoiManager(this, "RoiType", "Full Box Polygon")</c>；
/// 本类先承载 ROI 管理（其余参数由包内 ContourMatchAlgorithm.xml 提供默认值，
/// 待算法接入时再按原厂清单补 ParamItem 声明）。
/// </summary>
public class ContourMatchParam : CModuleParamBase
{
	/// <summary>各 ROI 参数的二进制格式：[ROIType(:byte)][条目数(:byte)] + 各条目数据。</summary>
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public ContourMatchParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "Full Box Polygon");
	}

	/// <summary>
	/// 写「外部屏蔽区为空」的默认值：头部 <c>[0][0]</c>，其中 0 = <c>ROIType.Avoid</c>（无 ROI），
	/// 条目数为 0。原厂参数由原生模块在创建时建立；不写这个 2 字节头，
	/// 参数页读 ExternRoiType 会得到「参数不存在」，屏蔽区控件显示成读取失败。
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
