using SunEyeVision.Localization;

namespace ICSharpCode.WpfDesign.Designer;

/// <summary>
/// Description of Translations.
/// </summary>
public class Translations
{
	private static Translations _instance;

	public static Translations Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new Translations();
			}
			return _instance;
		}
		protected set
		{
			_instance = value;
		}
	}

	public virtual string PressAltText => "Press \"Alt\" to Enter Container";

	public virtual string WrapInCanvas => "Wrap in Canvas";

	public virtual string WrapInGrid => "Wrap in Grid";

	public virtual string WrapInBorder => "Wrap in Border";

	public virtual string WrapInViewbox => "Wrap in Viewbox";

	public virtual string FormatedTextEditor => "Formated Text Editor";

	public virtual string ArrangeLeft => (AppLocalizationService.GetLang("Lang_LeftAlg") ?? "左对齐").ToString();

	public virtual string ArrangeHorizontalMiddle => (AppLocalizationService.GetLang("Lang_HorMid") ?? "水平居中").ToString();

	public virtual string ArrangeRight => (AppLocalizationService.GetLang("Lang_RightAlg") ?? "右对齐").ToString();

	public virtual string ArrangeTop => (AppLocalizationService.GetLang("Lang_TopAlg") ?? "顶部对齐").ToString();

	public virtual string ArrangeVerticalMiddle => (AppLocalizationService.GetLang("Lang_VerMid") ?? "垂直居中").ToString();

	public virtual string ArrangeBottom => (AppLocalizationService.GetLang("Lang_BtmAlg") ?? "底部对齐").ToString();

	public virtual string HorizSpaceMakeEqual => (AppLocalizationService.GetLang("Lang_HorLay") ?? "水平分布").ToString();

	public virtual string VertSpaceMakeEqual => (AppLocalizationService.GetLang("Lang_VerLay") ?? "垂直分布").ToString();

	public virtual string EditStyle => "Edit Style";
}
