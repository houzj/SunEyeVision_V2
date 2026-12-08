using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ColorExtract;

/// <summary>
/// 颜色抽取参数对象（原厂 IMVSColorExtractModuCs 的 <c>ColorExtractParam : CModuleParamBase</c>）。
///
/// 原件构造时建立 <c>new ColorExtractRoiManager(this, "RoiType", "Full Box SectorRing Sector")</c>
/// （ColorExtractParam.cs:80-88）；参数页 ROI 形状为 Box/SectorRing/Sector
/// 且 FullScreenEnable=True（IMVSColorExtractModuAlgorithmTab.xml），因此默认 ROI 写全屏头 [1][0]。
/// 面积判据与颜色范围默认值由包内 IMVSColorExtractModuAlgorithm.xml 提供。
/// </summary>
public class ColorExtractParam : CModuleParamBase
{
	/// <summary>各 ROI 参数的二进制格式：[ROIType(:byte)][条目数(:byte)] + 各条目数据。</summary>
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public ColorExtractParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "Full Box SectorRing Sector");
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
