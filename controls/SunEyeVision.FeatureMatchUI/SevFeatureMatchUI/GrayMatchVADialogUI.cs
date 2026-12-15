using System;
using System.Globalization;
using System.Windows;  // 原厂 GrayMatchVADialogUI.cs:1 照搬
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 灰度匹配（VA）训练窗（原厂 <c>GrayMatchVADialogUI : HPFeaturepatMatchDialogUI</c>）。
/// 证据：IMVSGrayMatchModuVAControl/IMVSGrayMatchModuVAControl/GrayMatchVADialogUI.cs:7-41。
/// 本类只换导出扩展名、数据类与建模入口（CreateGrayPatEVA），其余沿用 HP 训练窗。
/// VA 专属样式见 <c>GrayMatchVADialogUIStyle.xaml</c>（金字塔层数、建模角度三项训练设置）。
/// </summary>
public class GrayMatchVADialogUI : HPFeaturepatMatchDialogUI
{
	static GrayMatchVADialogUI()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(GrayMatchVADialogUI), new FrameworkPropertyMetadata(typeof(GrayMatchVADialogUI)));
	}

	protected override string FilterName => "xml files(*.gmvaxml)|*.gmvaxml";

	/// <summary>原厂 GrayMatchVA 的初始化钩子为空实现。</summary>
	protected override void CustomInitSign()
	{
	}

	protected override HPFeaturepatMatchDialogData GetFeaturepatMatchDialogData()
	{
		return new GrayMatchVADialogData();
	}

	/// <summary>原厂 GrayMatchVADialogUI.RefreshByModelData（原件 :27-34）：VA 数据无 HP 的金字塔/阈值字段，刷新时重绘当前图。</summary>
	public override void RefreshByModelData()
	{
		((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).NotifyPropertyChanged("ItemsData");
		((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).NotifyPropertyChanged("FixPointX");
		((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).NotifyPropertyChanged("FixPointY");
		CurImage = ((FeaturepatMatchDialogDataBase)featurepatMatchDialogData).CurImageDataA;
		ShowImage();
		FreshOtherMask();
		RefreshPoints();
	}

	/// <summary>原厂 CreateGrayPatEVA 对应 NCC 建模分支。</summary>
	protected override FeatureMatchPatternMode PatternMode => FeatureMatchPatternMode.GrayVA;

	/// <summary>
	/// 灰度匹配的建模参数：金字塔自动/手动、建模角度起止与步长、匹配极性。
	/// 前三项来自训练窗数据；匹配极性是运行页参数（原厂 MatchingPolarity），
	/// 训练时从模块参数表读取，读不到就按声明默认值 1（考虑极性）。
	/// </summary>
	protected override FeatureMatchTrainOptions CreateTrainOptions()
	{
		GrayMatchVADialogData data = featurepatMatchDialogData as GrayMatchVADialogData;
		if (data == null)
		{
			throw new InvalidOperationException("灰度匹配训练数据不是 GrayMatchVADialogData");
		}
		FeatureMatchTrainOptions options = new FeatureMatchTrainOptions
		{
			MatchingPolarity = ReadMatchingPolarity(),
			NccAutoPyramidLevel = data.PyramidNumLevelFlag != 0,
			NccPyramidLevel = data.PyramidNumLevel,
			NccAutoAngleStep = data.AngleStepFlag != 0,
			NccAngleStartDegrees = data.ModelAngleStart,
			NccAngleEndDegrees = data.ModelAngleEnd,
			AngleStepDegrees = data.ModelAngleStep
		};
		return options;
	}

	/// <summary>运行页匹配极性（0/1）；参数表未初始化时取声明默认值 1。</summary>
	private int ReadMatchingPolarity()
	{
		string text = (OwnerModuleParam as IUserStringData)?["MatchingPolarity"];
		if (string.IsNullOrWhiteSpace(text))
		{
			return 1;
		}
		if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			throw new InvalidOperationException($"匹配极性参数值无效：\"{text}\"");
		}
		return value;
	}
}
