using SunEyeVision.ModuleControl;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 快速特征匹配的模板配置面板数据（原厂 <c>FastFeaturepatMatchConfigPanalData : FeaturepatMatchConfigPanalData</c>）。
/// 证据：legacy/docs/07-工具逆向/decompiled/ModuleControls/IMVSFastFeatureMatchModuControl/
/// Apps.XmlParser.ParamTab/FastFeaturepatMatchConfigPanalData.cs:7-35 —— 只换导出扩展名、数据类、
/// 训练窗与旧模型根节点名。
///
/// <see cref="DisplayType"/> 必须返回基类名：参数页按 DisplayType 取 DataTemplate，
/// 模板键是 <c>FeaturepatMatchConfigPanalData</c>（DataTemplate/ParamUserControlDataTemplate.xaml:18）。
/// </summary>
public class FastFeaturepatMatchConfigPanalData : FeaturepatMatchConfigPanalData
{
	public override string DisplayType
	{
		get
		{
			return GetType().BaseType.Name;
		}
		set
		{
		}
	}

	protected override string OpenFileDialogFilter => "(*.fmxml)|*.fmxml";

	protected override FeaturepatMatchDialogDataBase GetModelData()
	{
		return new FastFeaturepatMatchDialogData();
	}

	protected override HPFeaturepatMatchDialogUI GetFeaturepatMatchDialogUI()
	{
		return new FastFeaturepatMatchDialogUI();
	}

	protected override string GetOldModelRootNodeName()
	{
		return "Apps.XmlParser.ParamTab.FastFeaturepatMatchDialogData";
	}
}
