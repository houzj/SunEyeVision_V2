using System.Runtime.InteropServices;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 阵列圆ROI(归一化数据)。
///
/// 字段顺序证据（写侧与读侧两条独立来源，逐字段对齐）：
/// - 写侧：<c>RoiParamExtern.GetNormalizeParseBytes(IMatrixCircleROI)</c>
///   （framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/RoiParamExtern.cs:143-159）
///   依次写 type=11、version=0、CenterX、CenterY、Width、Height、Angle、M(4B)、N(4B)、Radius、MinRadius。
/// - 读侧：<c>ROIMatrixCircle</c>（framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/ROIMatrixCircle.cs:9-25）
///   同序 9 个字段，且 <c>GetIROI</c> 把 CenterX/Width/Radius/MinRadius 乘图宽、CenterY/Height 乘图高（:31-36）。
/// - 长度：条目流载荷 0x24 = 36 字节 = 7×float + 2×uint
///   （framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/SevRoiCodec.cs:58，
///   条目全长 0x26，证据 ModuleFrame/01649_18008c540:359-379）。
/// struct 因 bRoiType + bVersion 共 38 字节（Marshal.SizeOf）。
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct RoiMatrixCircle
{
	public byte bRoiType;

	public byte bVersion;

	/// <summary>矩形检测区中心 X（归一化，×图宽得像素）。</summary>
	public float fCenterX;

	/// <summary>矩形检测区中心 Y（归一化，×图高得像素）。</summary>
	public float fCenterY;

	/// <summary>矩形检测区宽（归一化，×图宽得像素）。</summary>
	public float fWidth;

	/// <summary>矩形检测区高（归一化，×图高得像素）。</summary>
	public float fHeight;

	/// <summary>矩形检测区角度（度，顺时针为正）。</summary>
	public float fAngle;

	/// <summary>横向圆个数 M（手册 .tools/vm-manual.txt:2725「横向圆个数M」）。</summary>
	public uint nM;

	/// <summary>纵向圆个数 N（手册 .tools/vm-manual.txt:2725「纵向圆个数N」）。</summary>
	public uint nN;

	/// <summary>单个圆的外径（归一化，×图宽得像素；模型里的 Radius/MaxRadius，MatrixCircleROIModel.cs:48-87）。</summary>
	public float fRadius;

	/// <summary>单个圆的内径（归一化，×图宽得像素；模型里的 MinRadius，MatrixCircleROIModel.cs:89-107）。</summary>
	public float fMinRadius;
}
