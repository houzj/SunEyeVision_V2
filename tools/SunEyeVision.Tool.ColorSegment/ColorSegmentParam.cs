using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ColorSegment;

/// <summary>
/// 颜色分割参数对象（原厂 IMVSColorSegmentModuCs 的 <c>ColorSegmentParam : CModuleParamBase</c>）。
///
/// 原件 ROI 管理器按 <c>SetROI</c> 支持四种形状，原生库导出串为
/// <c>"Full Box SectorRing Sector"</c>（IMVSColorSegmentModuCpp.dll 字符串表），
/// 参数页 <c>ROISelection</c> 为 <c>Box SectorRing Sector</c> 且 <c>FullScreenEnable=True</c>
/// （IMVSColorSegmentModuAlgorithmTab.xml:21-24），因此默认 ROI 写全屏头。
/// 颜色范围 / 孔洞 / 杂斑 / 面积判据默认值由包内 IMVSColorSegmentModuAlgorithm.xml 提供。
/// </summary>
public class ColorSegmentParam : CModuleParamBase
{
	public RoiManager RoiManager { get; }

	public ColorSegmentParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "Full Box SectorRing Sector");
	}
}
