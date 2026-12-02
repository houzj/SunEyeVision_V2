using System.Windows;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.ModuleControl;
using SunEyeVision.ModuleControl;

namespace SunEyeVision.Tool.ContourMatch.UI;

public class HPPyramidFeaturepatMatchDialogUI : HPFeaturepatMatchDialogUI
{
	protected override string FilterName => "xml files(*.contourmxml)|*.contourmxml";

	static HPPyramidFeaturepatMatchDialogUI()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(HPPyramidFeaturepatMatchDialogUI), new FrameworkPropertyMetadata(typeof(HPPyramidFeaturepatMatchDialogUI)));
	}

	protected override void CustomInitSign()
	{
	}

	protected override void CustomRefreshByModelData()
	{
	}

	protected override HPFeaturepatMatchDialogData GetFeaturepatMatchDialogData()
	{
		return (HPFeaturepatMatchDialogData)(object)new HPPyramidFeaturepatMatchDialogData();
	}

	protected override SDKFeatureMatchUIData GetUIData()
	{
		return (SDKFeatureMatchUIData)(object)new SDKPyramidFeatureMatchUIData();
	}

	/// <summary>轮廓匹配使用金字塔建模（原厂 CreateDipolePyramid）。</summary>
	protected override FeatureMatchPatternMode PatternMode => FeatureMatchPatternMode.Pyramid;
}
