using SunEyeVision.SourceCommon.Data;
using SunEyeVision.SourceCommon.Localization;

namespace SunEyeVision.SourceCommon.GateWay.CommonLib;

public class ApplicationWidth : NotifyPropertyChangedBaseNode
{
	private static readonly ApplicationWidth instance;

	private double _childLeftWidth = 100.0;

	private double _childWidth = 300.0;

	private double CustomParamCHWidth = 100.0;

	private double CustomParamENWidth = 170.0;

	private double CustomParamCHAllWidth = 300.0;

	private double CustomParamENAllWidth = 370.0;

	public static ApplicationWidth Instance => instance;

	public double ChildLeftWidth
	{
		get
		{
			return _childLeftWidth;
		}
		set
		{
			_childLeftWidth = value;
			OnPropertyChanged("ChildLeftWidth");
		}
	}

	public double ChildWidth
	{
		get
		{
			return _childWidth;
		}
		set
		{
			_childWidth = value;
			OnPropertyChanged("ChildWidth");
		}
	}

	static ApplicationWidth()
	{
		instance = new ApplicationWidth();
	}

	public void UpdateWidth()
	{
		UpdateControlWidth();
		UpdateControlLeftWidth();
	}

	public void UpdateControlLeftWidth()
	{
		ChildLeftWidth = ((AppLocalizationService.GetLang("Language") == "English") ? CustomParamENWidth : CustomParamCHWidth);
	}

	public void UpdateControlWidth()
	{
		ChildWidth = ((AppLocalizationService.GetLang("Language") == "English") ? CustomParamENAllWidth : CustomParamCHAllWidth);
	}
}
