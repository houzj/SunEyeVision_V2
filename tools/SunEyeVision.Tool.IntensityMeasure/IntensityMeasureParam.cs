using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.IntensityMeasure;

/// <summary>
/// 亮度测量参数对象（原厂 IMVSIntensityMeasureModuCs 的 <c>IntensityMeasureParam : CModuleParamBase</c>，
/// 见包内 IMVSIntensityMeasureModuCs.xml:62 的 ModuRoiManager 与 IMVSIntensityMeasureModuCs.xml:35-55 的
/// <c>IntensityMeasureRoiManager</c>：RoiRectangle / RoiAnnulus / MaskImage）。
///
/// ROI 形状集合取自参数页声明：IMVSIntensityMeasureModuAlgorithmTab.xml:26 FullScreenEnable=True、
/// :29 ROISelection=<c>Box SectorRing Polygon Sector</c>，故 roiType 串为
/// <c>"Full Box SectorRing Polygon Sector"</c>。判据 15 项默认值由包内 Algorithm.xml 提供。
/// </summary>
public class IntensityMeasureParam : CModuleParamBase
{
	public RoiManager RoiManager { get; }

	public IntensityMeasureParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "Full Box SectorRing Polygon Sector");
	}
}
