using SunEyeVision.ModuleControl;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 灰度匹配（非 VA）的模板配置面板数据（原厂
/// <c>GrayMatchConfigPanalData : GrayMatchVAConfigPanalData</c>）。
/// 证据：artifacts/decompile/Location-GrayMatchControl/Apps.XmlParser.ParamTab/GrayMatchConfigPanalData.cs:7-35
/// —— 只换导出扩展名（*.gmxml）、数据类（GrayMatchDialogData）、训练窗（GrayMatchDialogUI）
/// 与旧模型根节点名（Apps.XmlParser.ParamTab.GrayMatchDialogData）。
///
/// <see cref="DisplayType"/> 返回基类名：参数页按 DisplayType 取 DataTemplate，
/// 模板键是 <c>FeaturepatMatchConfigPanalData</c>（DataTemplate/ParamUserControlDataTemplate.xaml:21）。
/// </summary>
public class GrayMatchConfigPanalData : GrayMatchVAConfigPanalData
{
	public override string DisplayType
	{
		get
		{
			return GetType().BaseType.BaseType.Name;
		}
		set
		{
		}
	}

	protected override string OpenFileDialogFilter => "(*.gmxml)|*.gmxml";

	protected override FeaturepatMatchDialogDataBase GetModelData()
	{
		return new GrayMatchDialogData();
	}

	protected override HPFeaturepatMatchDialogUI GetFeaturepatMatchDialogUI()
	{
		return new GrayMatchDialogUI();
	}

	protected override string GetOldModelRootNodeName()
	{
		return "Apps.XmlParser.ParamTab.GrayMatchDialogData";
	}
}
