using System;
using System.Globalization;
using System.Windows;
using SunEyeVision.Controls.BaseInterface;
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

	/// <summary>
	/// 建模参数快照：从运行页取极向与高级建模项。
	///
	/// 轮廓匹配用标准 <c>create_shape_model</c>，不做缩放搜索；能调的只有建模期参数：
	/// 极向（HALCON metric，建模后不可改）与高级项（角度步长／优化档／最小对比度，0 = auto）。
	/// 训练窗保持原厂 7 项不放精细参数，高级项统一在运行页「高级参数」折叠区。
	/// </summary>
	protected override FeatureMatchTrainOptions CreateTrainOptions()
	{
		if (OwnerModuleParam == null)
		{
			throw new InvalidOperationException("训练窗未绑定模块参数，无法读取极向（OwnerModuleParam 为空）");
		}
		FeatureMatchTrainOptions options = new FeatureMatchTrainOptions();
		options.Polarity = ReadInt("Polarity");

		// 高级参数：0 表示「自动」（HALCON 自行按模板尺寸选择），非 0 才传给建模算子。
		double angleStep = ReadDouble("AngleStep");
		options.AngleStepDegrees = angleStep > 0 ? angleStep : (double?)null;
		options.Optimization = ReadInt("Optimization");
		int minContrast = ReadInt("MinContrast");
		options.MinContrast = minContrast > 0 ? minContrast : (int?)null;
		return options;
	}

	/// <summary>读运行页参数：直接取模块参数，缺项即报错（不静默给默认值）。</summary>
	private double ReadDouble(string key)
	{
		return double.Parse(((IUserStringData)OwnerModuleParam)[key], NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	/// <summary>读运行页整数参数：缺项即报错。</summary>
	private int ReadInt(string key)
	{
		return int.Parse(((IUserStringData)OwnerModuleParam)[key], NumberStyles.Integer, CultureInfo.InvariantCulture);
	}
}
