using SunEyeVision.ModuleControl;
using SunEyeVision.Tool.ContourMatch.UI;
using SunEyeVision.ModuleControl;
using SunEyeVision.Tool.ContourMatch.UI;

namespace SunEyeVision.XmlParser.ParamTab;

public class PyramidFeaturepatMatchConfigPanalData : FeaturepatMatchConfigPanalData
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

	protected override string OpenFileDialogFilter => "(*.contourmxml)|*.contourmxml";

	protected override FeaturepatMatchDialogDataBase GetModelData()
	{
		return (FeaturepatMatchDialogDataBase)(object)new HPPyramidFeaturepatMatchDialogData();
	}

	protected override HPFeaturepatMatchDialogUI GetFeaturepatMatchDialogUI()
	{
		return (HPFeaturepatMatchDialogUI)(object)new HPPyramidFeaturepatMatchDialogUI();
	}

	protected override string GetOldModelRootNodeName()
	{
		return "Apps.XmlParser.ParamTab.HPPyramidFeaturepatMatchDialogData";
	}
}
