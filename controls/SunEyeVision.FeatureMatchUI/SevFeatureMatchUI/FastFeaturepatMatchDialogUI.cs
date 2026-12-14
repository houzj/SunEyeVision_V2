using System.Windows;
using SunEyeVision.ModuleControl;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 快速特征匹配训练窗（原厂 <c>FastFeaturepatMatchDialogUI : HPFeaturepatMatchDialogUI</c>）。
/// 证据：legacy/docs/07-工具逆向/decompiled/ModuleControls/IMVSFastFeatureMatchModuControl/
/// IMVSFastFeatureMatchModuControl/FastFeaturepatMatchDialogUI.cs:8-38 —— 只换导出文件扩展名、数据类
/// 与训练入口。
///
/// DefaultStyleKey 覆写对应原厂 FastFeaturepatMatchDialogUI.cs:12-15：Fast 有独立建模窗样式
/// （FastFeaturepatMatchDialogUIStyle.xaml，Label/4 行 10*/专属文案与绑定），不复用 HP 模板。
/// </summary>
public class FastFeaturepatMatchDialogUI : HPFeaturepatMatchDialogUI
{
	static FastFeaturepatMatchDialogUI()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FastFeaturepatMatchDialogUI), new FrameworkPropertyMetadata(typeof(FastFeaturepatMatchDialogUI)));
	}

	protected override string FilterName => "xml files(*.fmxml)|*.fmxml";

	/// <summary>原厂 Fast 的初始化/刷新钩子为空实现。</summary>
	protected override void CustomInitSign()
	{
	}

	/// <summary>原厂 Fast 的初始化/刷新钩子为空实现。</summary>
	protected override void CustomRefreshByModelData()
	{
	}

	protected override HPFeaturepatMatchDialogData GetFeaturepatMatchDialogData()
	{
		return new FastFeaturepatMatchDialogData();
	}

	/// <summary>原厂 CreateFastPatE 对应「常规特征模板」建模分支（与 PatE 同一 HALCON 形状模型）。</summary>
	protected override FeatureMatchPatternMode PatternMode => FeatureMatchPatternMode.Fast;
}
