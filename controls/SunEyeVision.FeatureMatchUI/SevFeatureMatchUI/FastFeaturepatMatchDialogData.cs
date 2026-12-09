using SunEyeVision.ModuleControl;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 快速特征匹配的模板数据（原厂 <c>FastFeaturepatMatchDialogData : HPFeaturepatMatchDialogData</c>）。
/// 证据：legacy/docs/07-工具逆向/decompiled/ModuleControls/IMVSFastFeatureMatchModuControl/
/// Apps.XmlParser.ParamTab/FastFeaturepatMatchDialogData.cs:6-46 —— 只换模块名、临时数据类与训练入口
/// （CreateFastPatE），其余完全继承 HP。
/// </summary>
public class FastFeaturepatMatchDialogData : HPFeaturepatMatchDialogData
{
	protected override void Init()
	{
		FeatureMatchName = "IMVSFastFeatureMatchModu";
	}

	/// <summary>原厂 Fast 的 CopyParam 为空实现（不复制金字塔细尺度）。</summary>
	protected override void CopyParam(HPFeaturepatMatchDialogData data, HPFeaturepatMatchDialogData curData)
	{
	}

	protected override HPFeaturepatMatchDialogData GetTempData()
	{
		return new FastFeaturepatMatchDialogData();
	}

	/// <summary>原厂训练入口：<c>dynamicObject.CreateFastPatE(this)</c>。</summary>
	protected override int CreatePatE(dynamic dynamicObject)
	{
		return dynamicObject.CreateFastPatE(this);
	}
}
