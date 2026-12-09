using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.Caliper;

/// <summary>
/// 卡尺工具参数对象（原厂 IMVSCaliperModuCs 的 <c>CaliperParam : CModuleParamBase</c>）。
///
/// 原件构造建立 <c>new CaliperRoiManager(this, "RoiType", "Full Box Sector")</c>
/// （artifacts/decompile/Location-Caliper/IMVSCaliperModuCs/CaliperParam.cs:1940），
/// 即整幅图 / 矩形 / 扇环三种检测区域；参数页 ROISelecter 的 ROISelection 同为 "Box Sector"
/// （IMVSCaliperModuAlgorithmTab.xml:14-23，FullScreenEnable=True）。
/// 其余 98 项参数由包内 IMVSCaliperModuAlgorithm.xml 提供默认值，运行期统一从 <c>Params</c> 读取，
/// 代码里不再重复声明一套默认值。
/// 本工具无屏蔽区参数：AlgorithmTab 只有 ROI 选择组与继承方式组，没有 ExternROITypeGroup
/// （IMVSCaliperModuAlgorithmTab.xml:9-30），因此不写 ExternRoiType 二进制默认值。
/// </summary>
public class CaliperParam : CModuleParamBase
{
	public RoiManager RoiManager { get; }

	public CaliperParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "Full Box Sector");
	}
}
