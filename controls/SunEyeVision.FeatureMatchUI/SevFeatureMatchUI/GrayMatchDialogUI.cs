using System;
using System.Collections.Specialized;
using System.Globalization;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.RenderInterface;
using SunEyeVision.Localization;
using SunEyeVision.ModuleControl;
using SunEyeVision.PcUi.ImageView;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 灰度匹配（非 VA）训练窗（原厂 <c>GrayMatchDialogUI : HPFeaturepatMatchDialogUI</c>）。
/// 证据：artifacts/decompile/Location-GrayMatchControl/IMVSGrayMatchModuControl/GrayMatchDialogUI.cs
/// —— 导出扩展名 *.gmxml（:22）、数据类 GrayMatchDialogData（:39-42）、
/// 签名页为空（:44-46）、新增 ROI 时不再自动重训（:29-37）、
/// 建模前 ROI 必须是单个无角度矩形（:195-212）、训练入口 CreateGrayPatE（:214-217）。
///
/// 本实现不覆写 <c>DefaultStyleKeyProperty</c>：原厂 GrayMatch 没有独立模板，
/// 直接复用 HP 模板（与 VA 版同一取舍）；NumLevel 由数据类默认值 5 生效。
/// </summary>
public class GrayMatchDialogUI : HPFeaturepatMatchDialogUI
{
	protected override string FilterName => "xml files(*.gmxml)|*.gmxml";

	/// <summary>原厂 GrayMatch 的签名页为空实现（只保留基类的默认项）。</summary>
	protected override void InitSign()
	{
	}

	protected override HPFeaturepatMatchDialogData GetFeaturepatMatchDialogData()
	{
		return new GrayMatchDialogData();
	}

	/// <summary>原厂 CreateGrayPatE 对应 NCC 建模分支。</summary>
	protected override FeatureMatchPatternMode PatternMode => FeatureMatchPatternMode.GrayVA;

	/// <summary>
	/// 原厂 GrayMatch 新增 ROI 时只在「首块」触发重训（反编译 :29-37）：
	/// 追加第二块 ROI 不重训，等用户按训练按钮。
	/// </summary>
	protected override void ItemsData_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		featurepatMatchDialogData.AutoSetFixPoint();
		if (e.Action != NotifyCollectionChangedAction.Add
			|| featurepatMatchDialogData.ItemsData.Count <= 1)
		{
			RecordHistory();
			MatchSelfExecute();
		}
	}

	/// <summary>
	/// 建模前校验（反编译 :195-212）：必须恰好一块矩形 ROI、无负向、角度为 0；
	/// 屏蔽区（otherMask）单独存在时允许无 ROI。
	/// </summary>
	protected override void CustomShowPoints(HPFeaturepatMatchDialogData featurepatMatchData, ref int ret)
	{
		bool noRoi = featurepatMatchData.ItemsData == null || featurepatMatchData.ItemsData.Count == 0;
		if (noRoi && featurepatMatchData.otherMask == null)
		{
			ret = -2;
			throw new Exception(AppLocalizationService.GetLang("Lang_NoROIRegion"));
		}
		if (featurepatMatchData.ItemsData != null && featurepatMatchData.ItemsData.Count > 1)
		{
			ret = -2;
			throw new Exception(AppLocalizationService.GetLang("Lang_MaskNumErr"));
		}
		if (featurepatMatchData.ItemsData != null && featurepatMatchData.ItemsData.Count == 1)
		{
			if (!(featurepatMatchData.ItemsData[0] is SevCoverRoiParameter box)
				|| (box.Sign.HasValue && !box.Sign.Value)
				|| box.Angle != 0.0)
			{
				ret = -2;
				throw new Exception(AppLocalizationService.GetLang("Lang_MaskInfoErr"));
			}
		}
	}

	/// <summary>
	/// 灰度匹配的建模参数：层数来自训练窗数据（NumLevel，默认 5），
	/// 角度范围/步长与匹配极性是运行页参数（AngleStart/AngleEnd/AngleStep/Polarity，
	/// IMVSGrayMatchModuAlgorithm.xml:72-74/:48-50/:52-54/:68-70），训练时从模块参数表读取。
	/// 原厂 GrayMatch 没有「金字塔自动」标志，故按手动层数建模。
	/// </summary>
	protected override FeatureMatchTrainOptions CreateTrainOptions()
	{
		GrayMatchDialogData data = featurepatMatchDialogData as GrayMatchDialogData;
		if (data == null)
		{
			throw new InvalidOperationException("灰度匹配训练数据不是 GrayMatchDialogData");
		}
		return new FeatureMatchTrainOptions
		{
			MatchingPolarity = ReadModuleInt("Polarity", 1),
			NccAutoPyramidLevel = false,
			NccPyramidLevel = data.NumLevel,
			NccAngleStartDegrees = ReadModuleInt("AngleStart", -45),
			NccAngleEndDegrees = ReadModuleInt("AngleEnd", 45),
			AngleStepDegrees = ReadModuleInt("AngleStep", 8)
		};
	}

	/// <summary>读运行页整数参数；参数表未初始化时取 Algorithm.xml 的声明默认值。</summary>
	private int ReadModuleInt(string key, int fallback)
	{
		string text = (OwnerModuleParam as IUserStringData)?[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			return fallback;
		}
		if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			throw new InvalidOperationException($"参数 {key} 的值无效：\"{text}\"");
		}
		return value;
	}
}
