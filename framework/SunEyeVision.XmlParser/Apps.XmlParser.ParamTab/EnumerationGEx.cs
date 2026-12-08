using SunEyeVision.Localization;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 图像来源列表里每一行的「输入源」下拉框：显示名带序号（%InImage1%）。
///
/// 原厂：<c>Apps.XmlParser.ParamTab.EnumerationGEx</c>
/// （artifacts/decomp/stitch/control/Apps.XmlParser.ParamTab/EnumerationGEx.cs:5-23）。
/// 只在代码里构造（ImgStitchDynamicIO.CombinationSelecter），不从声明 XML 反序列化。
/// </summary>
public class EnumerationGEx : EnumerationG
{
	public override string DisplayNameA
	{
		get
		{
			return $"%{AppLocalizationService.GetLang(DisplayName)}{IndexA}%";
		}
		set
		{
			if (DisplayName != value)
			{
				DisplayName = value;
				OnPropertyChanged("DisplayNameA");
			}
		}
	}

	public string IndexA { get; set; }
}
