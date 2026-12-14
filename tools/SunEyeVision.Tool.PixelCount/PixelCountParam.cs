using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.PixelCount;

/// <summary>
/// 像素统计参数对象（原厂 IMVSPixelCountModu 的 PixelCountParams : CModuParamsBase）。
/// 非 VA 变体的 ROI 类型由 IVmPixelCount.h PixelCountRoiManager 给出
/// （SetRoiRectangle / SetRoiAnnulus / SetMaskImage）；
/// 参数页 IMVSPixelCountModuAlgorithmTab.xml 的 ROISelecter 声明
/// <c>ROISelection = Box SectorRing Polygon Sector</c>、<c>FullScreenEnable=True</c>（:27-30）。
/// 低/高阈值、数量/比率判据、BinaryEnable 的默认值由 IMVSPixelCountModuAlgorithm.xml 提供。
/// 允许整幅图时由 SetDefaultRoi() 写全屏头 [1][0]。
/// </summary>
public class PixelCountParam : CModuleParamBase
{
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public PixelCountParam(uint moduleId)
		: base(moduleId)
	{
		// 原厂 ROISelection（Box SectorRing Polygon Sector）+ FullScreenEnable=True。
		RoiManager = new RoiManager(this, "RoiType", "Full Box SectorRing Polygon Sector");
	}

	/// <summary>写「外部屏蔽区为空」的默认值：[0][0]（0 = ROIType.Avoid）。</summary>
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
