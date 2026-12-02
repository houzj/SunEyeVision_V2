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
	public RoiManager RoiManager { get; }

	public ContourMatchParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "Full Box Polygon");
	}
}
