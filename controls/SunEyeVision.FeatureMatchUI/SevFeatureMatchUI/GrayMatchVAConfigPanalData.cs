using SunEyeVision.ModuleControl;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 灰度匹配（VA）的模板配置面板数据（原厂 <c>GrayMatchVAConfigPanalData : FeaturepatMatchConfigPanalData</c>）。
/// 证据：artifacts/decompile/Location-GrayMatchModuVAControl/IMVSGrayMatchModuVAControl.decompiled.cs:48-77。
///
/// <see cref="DisplayType"/> 返回基类名：参数页按 DisplayType 取 DataTemplate，
/// 模板键是 <c>FeaturepatMatchConfigPanalData</c>（DataTemplate/ParamUserControlDataTemplate.xaml:18）。
/// </summary>
public class GrayMatchVAConfigPanalData : FeaturepatMatchConfigPanalData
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

	protected override string OpenFileDialogFilter => "(*.gmvaxml)|*.gmvaxml";

	protected override FeaturepatMatchDialogDataBase GetModelData()
	{
		return new GrayMatchVADialogData();
	}

	protected override HPFeaturepatMatchDialogUI GetFeaturepatMatchDialogUI()
	{
		return new GrayMatchVADialogUI();
	}

	protected override string GetOldModelRootNodeName()
	{
		return "Apps.XmlParser.ParamTab.GrayMatchVADialogData";
	}
}
