using SunEyeVision.Core;

namespace SunEyeVision.Tool.ContourMatch;

/// <summary>
/// 轮廓匹配模块（原厂 Location/IMVSContourMatchModu）。
///
/// 原件模块类 IMVSContourMatchModuTool 带模型数据（IsContainsModel=true，模型上限 16），
/// 端口 31 入 / 58 出，参数 56 项；本类先承载「可建节点、出端口、参数页可开」的骨架，
/// 建模、算法与结果在后续批次接入，未实现前由基类保持「未实现执行入口」的明确报错。
/// </summary>
public class ContourMatchModule : SevModule
{
	public ContourMatchModule(object param, string typeName = null)
		: base(param, typeName ?? "ContourMatch")
	{
	}

	/// <summary>
	/// 模块创建完成后建立参数对象：原厂 <c>ContourMatchParam</c> 构造时即建立 ROI 管理器，
	/// 首次创建时把默认 ROI（全图）写进 <c>RoiType</c>、把「无屏蔽区」写进 <c>ExternRoiType</c>，
	/// 参数页的 ROI 区域才有可读数据。已存在（重开方案）时保持原值，不覆盖用户设置。
	/// </summary>
	protected override void OnModuleCreated()
	{
		ContourMatchParam contourParam = new ContourMatchParam(ID);
		if (!HasBinaryParam(contourParam.RoiManager.RoiName))
		{
			contourParam.RoiManager.SetDrawRoi();
		}
		if (!HasBinaryParam("ExternRoiType"))
		{
			contourParam.EnsureEmptyExternRoi();
		}
	}
}
