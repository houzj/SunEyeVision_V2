using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.CaliperEdge;

/// <summary>
/// 卡尺测边参数对象（原厂 IMVSCaliperEdgeModuCs 的 <c>CaliperEdgeParam : CModuleParamBase</c>）。
///
/// 原件构造时建立 <c>new CaliperEdgeRoiManager(this, "RoiType", "Full Box")</c>
/// （CaliperEdgeParam.cs:402；托管反编译证据根：artifacts/decompile/Location-CaliperEdge/IMVSCaliperEdgeModuCs/），允许整幅图与矩形两种 ROI；本类同口径，框架按 "Full"/"Box" 解析允许类型
/// （framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/RoiManager.cs:44-58）。
/// 其余 17 项参数由包内 IMVSCaliperEdgeModuAlgorithm.xml 提供默认值，运行期统一从 <c>Params</c> 读取，
/// 代码里不再重复声明一套默认值。
/// 本工具无屏蔽区参数：原厂 AlgorithmTab 只有 ROI 选择组与继承方式组，没有 ExternROITypeGroup
/// （IMVSCaliperEdgeModuAlgorithmTab.xml:11-28），因此不写 ExternRoiType 二进制默认值。
/// </summary>
public class CaliperEdgeParam : CModuleParamBase
{
	public RoiManager RoiManager { get; }

	public CaliperEdgeParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "Full Box");
	}
}
