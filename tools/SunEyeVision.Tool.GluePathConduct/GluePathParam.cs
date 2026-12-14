using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.GluePathConduct;

/// <summary>
/// 路径提取参数对象（原厂 Location/IMVSGluePathConductModu 的 GluePathConductParams : CModuParamsBase）。
/// 运行参数照搬 IVmGluePathConduct.h:52-63 与 IMVSGluePathConductModuAlgorithmTab.xml：
///   ModPointMode   Best=0x0 等间隔取点 / First=0x1 查找边缘点（IVmGluePathConduct.h:24-32）
///   ArcParamEnable 输出圆弧信息（:59）
/// 训练参数（路径模型内嵌）照搬 SDKPathModelData.cs:7-22：
///   ModEdgePointFindMode / ModEdgePointPolarity / ModEdgeStrength / ModCaliperHeight /
///   ModCaliperWidth / ModHalfKernelSize / ModMaxPointNum / ModPointOffsetLen
/// 模型轨迹二进制 ModelTranj 的结构照搬 PathDrawAlgorithmDef.cs EDGEINSP_TRAJ_LIST。
/// </summary>
public class GluePathParam : CModuleParamBase
{
	public GluePathParam(uint moduleId)
		: base(moduleId)
	{
	}

	/// <summary>边点状态静态值（MVD_AlgoParamDefine.h:108-114）。</summary>
	public const int EdgePointStatusUsed = 0x0001;
	public const int EdgePointStatusNoUsed = 0x0002;
	public const int EdgePointStatusNoFind = 0x0003;
}
