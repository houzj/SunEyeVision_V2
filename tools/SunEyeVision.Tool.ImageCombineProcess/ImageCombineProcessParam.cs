using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageCombineProcess;

/// <summary>
/// 图像组合参数对象。原厂构造建立 ImageCombineProcessRoiManager(this, "RoiType", "Full Box SectorRing Polygon")
/// （原厂 AlgorithmTab：FullScreenEnable=True、ROISelection=Box SectorRing Polygon）；
/// 本类承载 ROI 默认与空屏蔽区写入，防参数页黄框（台账 A2/A8）。
/// </summary>
public class ImageCombineProcessParam : CModuleParamBase
{
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public ImageCombineProcessParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "Full Box SectorRing Polygon");
	}

	/// <summary>写「外部屏蔽区为空」默认值：头部 [0][0]。</summary>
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
