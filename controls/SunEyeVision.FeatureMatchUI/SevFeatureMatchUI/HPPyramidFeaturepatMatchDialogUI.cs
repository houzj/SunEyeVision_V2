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
	/// 建模参数快照：从运行页取当前缩放范围与极向。
	///
	/// HALCON 的缩放范围是<b>建模时</b>给定的搜索范围（CreateAnisoShapeModel 的 scaleMin/scaleMax），
	/// 运行期不能再改，所以训练这一刻按运行页的值定下来；训练后运行页若改了范围，
	/// 执行期按模型记录校验并报错，不自动重训。
	/// 极向（原厂 Polarity）同理，它对应 HALCON 的 metric，也是建模期参数。
	///
	/// 训练窗保持原厂 7 项不放精细参数；角度步长／缩放步长／优化档／最小对比度放在运行页「高级参数」，
	/// 值为 0（或优化档为 auto）时按 HALCON 的 "auto"，与不暴露这些参数时行为一致。
	/// </summary>
	protected override FeatureMatchTrainOptions CreateTrainOptions()
	{
		if (OwnerModuleParam == null)
		{
			throw new InvalidOperationException("训练窗未绑定模块参数，无法读取缩放范围与极向（OwnerModuleParam 为空）");
		}
		FeatureMatchTrainOptions options = new FeatureMatchTrainOptions();
		options.RangeScaleType = ReadInt("RangeScaleType");
		if (options.RangeScaleType == 0)
		{
			options.ScaleStart = ReadDouble("ScaleStart");
			options.ScaleEnd = ReadDouble("ScaleEnd");
		}
		else
		{
			options.ScaleXStart = ReadDouble("ScaleXStart");
			options.ScaleXEnd = ReadDouble("ScaleXEnd");
			options.ScaleYStart = ReadDouble("ScaleYStart");
			options.ScaleYEnd = ReadDouble("ScaleYEnd");
		}
		options.Polarity = ReadInt("Polarity");

		// 高级参数：0 表示「自动」（HALCON 自行按模板尺寸选择），非 0 才传给建模算子。
		double angleStep = ReadDouble("AngleStep");
		options.AngleStepDegrees = angleStep > 0 ? angleStep : (double?)null;
		double scaleXStep = ReadDouble("ScaleXStep");
		options.ScaleXStep = scaleXStep > 0 ? scaleXStep / 100.0 : (double?)null;
		double scaleYStep = ReadDouble("ScaleYStep");
		options.ScaleYStep = scaleYStep > 0 ? scaleYStep / 100.0 : (double?)null;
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
