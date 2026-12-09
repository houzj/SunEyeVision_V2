using SunEyeVision.ModuleControl;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 快速特征匹配训练窗（原厂 <c>FastFeaturepatMatchDialogUI : HPFeaturepatMatchDialogUI</c>）。
/// 证据：legacy/docs/07-工具逆向/decompiled/ModuleControls/IMVSFastFeatureMatchModuControl/
/// IMVSFastFeatureMatchModuControl/FastFeaturepatMatchDialogUI.cs:8-38 —— 只换导出文件扩展名、数据类
/// 与训练入口，界面模板完全沿用 HP。
///
/// 本实现刻意不覆写 <c>DefaultStyleKeyProperty</c>：原厂给 Fast 单独准备了一份同名样式，
/// 本仓只有 HP 样式（HPFeaturepatMatchDialogUIStyle.xaml），Fast 复用同一套模板即可，
/// 控件树与绑定路径与 HP 完全一致。
/// </summary>
public class FastFeaturepatMatchDialogUI : HPFeaturepatMatchDialogUI
{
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
