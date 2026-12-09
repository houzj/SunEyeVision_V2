using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.EdgeWidthFind;

/// <summary>
/// 间距检测参数对象（原厂 IMVSEdgeWidthFindModuCs 的 <c>EdgeWidthFindParam : CModuleParamBase</c>，
/// 见包内 IMVSEdgeWidthFindModuCs.xml:61 的 ModuRoiManager 与 IMVSEdgeWidthFindModuCs.xml:35-55 的
/// <c>EdgeWidthFindRoiManager</c>：RoiRectangle / RoiAnnulus）。
///
/// ROI 形状集合取自参数页声明：IMVSEdgeWidthFindModuAlgorithmTab.xml:21 ROISelection=<c>Box SectorRing Sector</c>、
/// :19 FullScreenEnable=False（不允许全屏，故 roiType 串不含 "Full"）。
/// 屏蔽区参数 <c>ExternRoiType</c> 由 Group.xml 的 InheritWayGroup（ROISelecter_Extern）写入。
/// </summary>
public class EdgeWidthFindParam : CModuleParamBase
{
	/// <summary>ROI 二进制头长度：[ROIType(:byte)][条目数(:byte)]。</summary>
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public EdgeWidthFindParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "Box SectorRing Sector");
	}

	/// <summary>
	/// 写「屏蔽区为空」的默认值：头部 <c>[0][0]</c>（0 = ROIType.Avoid，无 ROI）。
	/// 不写这个 2 字节头，参数页屏蔽区控件会读到「参数不存在」并显示读取失败。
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
