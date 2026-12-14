using System;
using System.Globalization;
using System.Windows;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.XmlParser.ParamTab;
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

	/// <summary>
	/// 建模参数快照：以 HALCON 能力为中心，只保留真正有效的参数。
	///
	/// 极向（Polarity）是原厂运行页已有项、HALCON 有对应 metric，读取；
	/// 最小对比度（MinContrast）按原厂阈值类型三态读取（自动/模板=auto，手动=界面数值）。
	/// 角度步长/优化档在 HALCON 侧取默认 auto（原厂无对应项，模块 XML 也没有这些 key）。
	/// </summary>
	protected override FeatureMatchTrainOptions CreateTrainOptions()
	{
		FeatureMatchTrainOptions options = new FeatureMatchTrainOptions();
		// 建模角度/极向是 Halcon create_shape_model 必要参数，从训练窗数据对象读（随模板保存）。
		// 本方法在 UI 线程调用（ShowPoints 启动后台线程之前），读数据对象安全。
		if (featurepatMatchDialogData is HPPyramidFeaturepatMatchDialogData pyramidData)
		{
			options.ModelAngleStartDeg = pyramidData.ModelAngleStartDeg;
			options.ModelAngleEndDeg = pyramidData.ModelAngleEndDeg;
			options.Polarity = pyramidData.MatchingPolarity;
		}
		// angleStep/optimization/minContrast 保持默认 = HALCON auto（原厂无对应项，不读）
		return options;
	}

	/// <summary>
	/// 读运行页参数：对照原厂行为——原厂 CreatePatE 只调 CreateDipolePyramid(featurepatMatchData)，
	/// 不读任何高级建模项，全部交给算法默认（HALCON auto）。本仓高级项（AngleStep/Optimization/MinContrast）
	/// 是跨后端合理增量，模块 XML 未必含这些 key（实测只有 Polarity/EdgeThreshold）。
	/// 因此缺项/值非法时一律降级为「未设置」，绝不因读参数失败阻断建模（原厂从不会因这些项失败）。
	/// </summary>
	private bool TryReadString(string key, out string value)
	{
		value = null;
		try
		{
			if (OwnerModuleParam == null) return false;
			value = ((IUserStringData)OwnerModuleParam)[key];
			return value != null;
		}
		catch
		{
			return false; // GetParamValue 对不存在的 key 抛 SevCoreException，视为「未设置」
		}
	}

	private double? ReadDoubleOrNull(string key)
	{
		return TryReadString(key, out string s)
			&& double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v)
			? v : (double?)null;
	}

	private int? ReadIntOrNull(string key)
	{
		return TryReadString(key, out string s)
			&& int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v)
			? (int?)v : null;
	}
}
