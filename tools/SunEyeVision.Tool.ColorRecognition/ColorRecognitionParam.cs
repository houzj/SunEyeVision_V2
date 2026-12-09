using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ColorRecognition;

/// <summary>
/// 颜色识别参数对象（原厂 IMVSColorRecognitionModuCs 的 <c>ColorRecognitionParam : CModuleParamBase</c>）。
///
/// 原件构造 <c>new ColorRecognitionRoiManager(this, "RoiType", …)</c>（IMVSColorRecognitionModuCs.xml:45-62），
/// 参数页 <c>ROISelection</c> 为 <c>Box Polygon</c> 且 <c>FullScreenEnable=True</c>
/// （IMVSColorRecognitionModuAlgorithmTab.xml:14-22），因此默认 ROI 写全屏头。
/// 另有屏蔽区参数 <c>ExternRoiType</c>（AlgorithmTab.xml:26-28 ExternROITypeGroup、
/// Xml 输入 <c>InputBlindPolygonString</c>），未绘制时写 [0][0] 空头，避免屏蔽区控件读取失败。
/// </summary>
public class ColorRecognitionParam : CModuleParamBase
{
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public ColorRecognitionParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "Full Box Polygon");
	}

	/// <summary>
	/// 写「外部屏蔽区为空」的默认值：头部 <c>[0][0]</c>（0 = ROIType.Avoid，无 ROI）。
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
