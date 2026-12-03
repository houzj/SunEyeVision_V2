using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageBinarization;

/// <summary>
/// 图像二值化参数对象（原厂 IMVSBinaryModuCs 的 <c>ImageImageBinarizationParam : CModuleParamBase</c>）。
///
/// 原件构造：<c>new ImageBinaryRoiManager(this, "RoiType", "Full Box SectorRing Polygon Sector")</c>，
/// ROI 支持矩形/扇环/多边形/扇形四种；其余 15 项参数由包内 ImageBinarizationAlgorithm.xml 提供默认值。
/// </summary>
public class ImageBinarizationParam : CModuleParamBase
{
	/// <summary>各 ROI 参数的二进制格式：[ROIType(:byte)][条目数(:byte)] + 各条目数据。</summary>
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public ImageBinarizationParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "Full Box SectorRing Polygon Sector");
	}

	/// <summary>
	/// 写「外部屏蔽区为空」的默认值：头部 <c>[0][0]</c>（0 = ROIType.Avoid，条目数 0）。
	/// 不写这个 2 字节头，参数页读 ExternRoiType 会得到「参数不存在」，屏蔽区控件显示读取失败。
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
