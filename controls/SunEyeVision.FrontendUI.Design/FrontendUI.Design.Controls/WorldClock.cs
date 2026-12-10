using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;

namespace SunEyeVision.FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("世界时钟", "其他", IndexGroup = 2)]
[ShowInGroupGrid("Lang_TimeSetting", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Font", DisplayNameA = "Font", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ForeColor", DisplayNameA = "Foreground", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_TimeSetting", PropertyNameA = "DisplayTypeSelect", DisplayNameA = "格式", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_TimeSetting", PropertyNameA = "TimeZoneSelect", DisplayNameA = "Lang_TimeZone", SortNumberA = 1)]
public class WorldClock : BaseControl
{
	public enum TimeZone
	{
		[EnumDisplay("(UTC-12:00) 国际日期变更线西", true)]
		DatelineStandard,
		[EnumDisplay("(UTC-10:00) 夏威夷", true)]
		HawaiianStandard,
		[EnumDisplay("(UTC-09:00) 阿拉斯加", true)]
		AlaskanStandard,
		[EnumDisplay("(UTC-08:00) 太平洋时间(美国和加拿大)", true)]
		PacificStandard,
		[EnumDisplay("(UTC-07:00) 亚利桑那", true)]
		USMountainStandard,
		[EnumDisplay("(UTC-07:00) 山地时间(美国和加拿大)", true)]
		MountainStandard,
		[EnumDisplay("(UTC-07:00) 奇瓦瓦，拉巴斯，马萨特兰", true)]
		MexicoStandard2,
		[EnumDisplay("(UTC-06:00) 瓜达拉哈拉，墨西哥城，蒙特雷", true)]
		MexicoStandard,
		[EnumDisplay("(UTC-06:00) 中美洲", true)]
		CentralAmericaStandard,
		[EnumDisplay("(UTC-06:00) 中部时间(美国和加拿大)", true)]
		CentralStandard,
		[EnumDisplay("(UTC-06:00) 萨斯喀彻温", true)]
		CanadaCentralStandard,
		[EnumDisplay("(UTC-05:00) 东部时间(美国和加拿大)", true)]
		EasternStandard,
		[EnumDisplay("(UTC-05:00) 印地安那州(东部)", true)]
		USEasternStandard,
		[EnumDisplay("(UTC-05:00) 波哥大，利马，基多，里奥布朗库", true)]
		SAPacificStandard,
		[EnumDisplay("(UTC-04:00) 加拉加斯", true)]
		SAWesternStandard,
		[EnumDisplay("(UTC-04:00) 圣地亚哥", true)]
		PacificSAStandard,
		[EnumDisplay("(UTC-04:00) 大西洋时间(加拿大)", true)]
		AtlanticStandard,
		[EnumDisplay("(UTC-03:30) 纽芬兰", true)]
		NewfoundlandStandard,
		[EnumDisplay("(UTC-03:00) 巴西利亚", true)]
		ESouthAmericaStandard,
		[EnumDisplay("(UTC-03:00) 布宜诺斯艾利斯", true)]
		SAEasternStandard,
		[EnumDisplay("(UTC-03:00) 格陵兰", true)]
		GreenlandStandard,
		[EnumDisplay("(UTC-02:00) 中大西洋", true)]
		MidAtlanticStandard,
		[EnumDisplay("(UTC-01:00) 亚速尔群岛", true)]
		AzoresStandard,
		[EnumDisplay("(UTC-01:00) 佛得角群岛", true)]
		CapeVerdeStandard,
		[EnumDisplay("(UTC+00:00) 蒙罗维亚，雷克雅未克", true)]
		GreenwichStandard,
		[EnumDisplay("(UTC+00:00) 都柏林，爱丁堡，里斯本，伦敦", true)]
		GMTStandard,
		[EnumDisplay("(UTC+01:00) 中非西部", true)]
		WCentralAfricaStandard,
		[EnumDisplay("(UTC+01:00) 布鲁塞尔，哥本哈根，马德里，巴黎", true)]
		RomanceStandard,
		[EnumDisplay("(UTC+01:00) 萨拉热窝，斯科普里，华沙，萨格勒布", true)]
		CentralEuropeanStandard,
		[EnumDisplay("(UTC+01:00) 贝尔格莱德，布拉迪斯拉发，布达佩斯，卢布尔雅那，布拉格", true)]
		CentralEuropeStandard,
		[EnumDisplay("(UTC+01:00) 阿姆斯特丹，柏林，伯尔尼，罗马，斯德哥尔摩，维也纳", true)]
		WEuropeStandard,
		[EnumDisplay("(UTC+02:00) 哈拉雷，比勒陀利亚", true)]
		SouthAfricaStandard,
		[EnumDisplay("(UTC+02:00) 布加勒斯特", true)]
		EEuropeStandard,
		[EnumDisplay("(UTC+02:00) 开罗", true)]
		EgyptStandard,
		[EnumDisplay("(UTC+02:00) 耶路撒冷", true)]
		IsraelStandard,
		[EnumDisplay("(UTC+02:00) 赫尔辛基，基辅，里加，索非亚，塔林，维尔纽斯", true)]
		FLEStandard,
		[EnumDisplay("(UTC+02:00) 雅典，布加勒斯特", true)]
		GTBStandard,
		[EnumDisplay("(UTC+03:00) 内罗毕", true)]
		EAfricaStandard,
		[EnumDisplay("(UTC+03:00) 巴格达", true)]
		ArabicStandard,
		[EnumDisplay("(UTC+03:00) 科威特，利雅得", true)]
		ArabStandard,
		[EnumDisplay("(UTC+03:00) 莫斯科，圣彼得堡", true)]
		RussianStandard,
		[EnumDisplay("(UTC+03:30) 德黑兰", true)]
		IranStandard,
		[EnumDisplay("(UTC+04:00) 埃里温", true)]
		CaucasusStandard,
		[EnumDisplay("(UTC+04:00) 阿布扎比，马斯喀特", true)]
		ArabianStandard,
		[EnumDisplay("(UTC+04:30) 喀布尔", true)]
		AfghanistanStandard,
		[EnumDisplay("(UTC+05:00) 阿什哈巴德，塔什干", true)]
		WestAsiaStandard,
		[EnumDisplay("(UTC+05:00) 叶卡捷琳堡", true)]
		EkaterinburgStandard,
		[EnumDisplay("(UTC+05:30) 钦奈，加尔各答，孟买，新德里", true)]
		IndiaStandard,
		[EnumDisplay("(UTC+05:30) 斯里加亚渥登普拉", true)]
		SriLankaStandard,
		[EnumDisplay("(UTC+05:45) 加德满都", true)]
		NepalStandard,
		[EnumDisplay("(UTC+06:00) 阿斯塔纳", true)]
		CentralAsiaStandard,
		[EnumDisplay("(UTC+06:30) 仰光", true)]
		MyanmarStandard,
		[EnumDisplay("(UTC+07:00) 新西伯利亚", true)]
		NCentralAsiaStandard,
		[EnumDisplay("(UTC+07:00) 克拉斯诺亚尔斯克", true)]
		NorthAsiaStandard,
		[EnumDisplay("(UTC+07:00) 曼谷，河内，雅加达", true)]
		SEAsiaStandard,
		[EnumDisplay("(UTC+08:00) 伊尔库茨克", true)]
		NorthAsiaEastStandard,
		[EnumDisplay("(UTC+08:00) 北京，重庆，香港特别行政区，乌鲁木齐", true)]
		ChinaStandard,
		[EnumDisplay("(UTC+08:00) 台北", true)]
		TaipeiStandard,
		[EnumDisplay("(UTC+08:00) 吉隆坡，新加坡", true)]
		SingaporeStandard,
		[EnumDisplay("(UTC+08:00) 珀斯", true)]
		WAustraliaStandard,
		[EnumDisplay("(UTC+08:45) 尤克拉", true)]
		AUSCentralStandard,
		[EnumDisplay("(UTC+09:00) 大阪，札幌，东京", true)]
		TokyoStandard,
		[EnumDisplay("(UTC+09:00) 首尔", true)]
		KoreaStandard,
		[EnumDisplay("(UTC+09:00) 雅库茨克", true)]
		YakutskStandard,
		[EnumDisplay("(UTC+09:30) 阿德莱德", true)]
		CenAustraliaStandard,
		[EnumDisplay("(UTC+10:00) 关岛，莫尔兹比港", true)]
		WestPacificStandard,
		[EnumDisplay("(UTC+10:00) 堪培拉，墨尔本，悉尼", true)]
		AUSEasternStandard,
		[EnumDisplay("(UTC+10:00) 布里斯班", true)]
		EAustraliaStandard,
		[EnumDisplay("(UTC+10:00) 符拉迪沃斯托克", true)]
		VladivostokStandard,
		[EnumDisplay("(UTC+10:00) 霍巴特", true)]
		TasmaniaStandard,
		[EnumDisplay("(UTC+11:00) 所罗门群岛，新喀里多尼亚", true)]
		CentralPacific,
		[EnumDisplay("(UTC+12:00) 奥克兰，惠灵顿", true)]
		NewZealand,
		[EnumDisplay("(UTC+12:00) 斐济", true)]
		FijiStandard,
		[EnumDisplay("(UTC+13:00) 努库阿洛法", true)]
		TongaStandardKD,
		[EnumDisplay("(UTC+13:00) 萨摩亚群岛", true)]
		SamoaStandard
	}

	public enum DisplayType
	{
		[EnumDisplay("YYYY/MM/DD HH:mm:SS", false)]
		Slash,
		[EnumDisplay("YYYY-MM-DD HH:mm:SS", false)]
		Hypen
	}

	private const string displaySlash = "yyyy/MM/dd HH:mm:ss";

	private const string displayHypen = "yyyy-MM-dd HH:mm:ss";

	private DispatcherTimer showtimer = new DispatcherTimer();

	private Brush _foreColor = new SolidColorBrush(Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue));

	public static readonly DependencyProperty TimeZoneProperty;

	public static readonly DependencyProperty DisplayTypeProperty;

	public static readonly DependencyProperty DisplayTypeSelectSourceProperty;

	public static readonly DependencyProperty TimeZoneSelectSourceProperty;

	private string textContent;

	public Brush ForeColor
	{
		get
		{
			return _foreColor;
		}
		set
		{
			_foreColor = value;
			OnPropertyChanged("ForeColor");
		}
	}

	public TimeZone TimeZoneSelect
	{
		get
		{
			return (TimeZone)GetValue(TimeZoneProperty);
		}
		set
		{
			SetValue(TimeZoneProperty, value);
		}
	}

	public DisplayType DisplayTypeSelect
	{
		get
		{
			return (DisplayType)GetValue(DisplayTypeProperty);
		}
		set
		{
			SetValue(DisplayTypeProperty, value);
		}
	}

	public object DisplayTypeSelectSource
	{
		get
		{
			return GetValue(DisplayTypeSelectSourceProperty);
		}
		set
		{
			SetValue(DisplayTypeSelectSourceProperty, value);
		}
	}

	public object TimeZoneSelectSource
	{
		get
		{
			return GetValue(TimeZoneSelectSourceProperty);
		}
		set
		{
			SetValue(TimeZoneSelectSourceProperty, value);
		}
	}

	public string TextContent
	{
		get
		{
			return textContent;
		}
		set
		{
			if (textContent != value)
			{
				textContent = value;
				OnPropertyChanged("TextContent");
			}
		}
	}

	static WorldClock()
	{
		TimeZoneProperty = DependencyProperty.Register("TimeZoneSelect", typeof(TimeZone), typeof(WorldClock), new PropertyMetadata(TimeZone.ChinaStandard));
		DisplayTypeProperty = DependencyProperty.Register("DisplayTypeSelect", typeof(DisplayType), typeof(WorldClock), new PropertyMetadata(DisplayType.Slash));
		DisplayTypeSelectSourceProperty = DependencyProperty.Register("DisplayTypeSelectSource", typeof(object), typeof(WorldClock), new PropertyMetadata(null, OnDisplayTypeSelectSourceChanged));
		TimeZoneSelectSourceProperty = DependencyProperty.Register("TimeZoneSelectSource", typeof(object), typeof(WorldClock), new PropertyMetadata(null, OnTimeZoneSelectSourceChanged));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(WorldClock));
	}

	public WorldClock()
	{
		HidePropertyLstA.Add(new FilterProperty("Size", "Size", "Layout"));
		HidePropertyLstA.Add(new FilterProperty("AutoStrechA", "", ""));
		AddTimer(showtimer);
	}

	~WorldClock()
	{
		showtimer.Stop();
		showtimer.Tick -= ShowTimer_Tick;
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		showtimer.Stop();
		showtimer.Tick -= ShowTimer_Tick;
	}

	private static void OnDisplayTypeSelectSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		WorldClock worldClock = (WorldClock)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (e.OldValue != null)
		{
		}
		if (e.NewValue != null)
		{
			string text = newValue.ToString();
			if (!(text == "Slash"))
			{
				if (text == "Hypen")
				{
					worldClock.DisplayTypeSelect = DisplayType.Hypen;
				}
				else
				{
					worldClock.DisplayTypeSelect = DisplayType.Slash;
				}
			}
			else
			{
				worldClock.DisplayTypeSelect = DisplayType.Slash;
			}
		}
		else
		{
			worldClock.DisplayTypeSelect = DisplayType.Slash;
		}
	}

	private static void OnTimeZoneSelectSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		WorldClock worldClock = (WorldClock)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (e.OldValue != null)
		{
		}
		if (e.NewValue != null)
		{
			switch (newValue.ToString())
			{
			case "DatelineStandard":
				worldClock.TimeZoneSelect = TimeZone.DatelineStandard;
				break;
			case "HawaiianStandard":
				worldClock.TimeZoneSelect = TimeZone.HawaiianStandard;
				break;
			case "AlaskanStandard":
				worldClock.TimeZoneSelect = TimeZone.AlaskanStandard;
				break;
			case "PacificStandard":
				worldClock.TimeZoneSelect = TimeZone.PacificStandard;
				break;
			case "USMountainStandard":
				worldClock.TimeZoneSelect = TimeZone.USMountainStandard;
				break;
			case "MountainStandard":
				worldClock.TimeZoneSelect = TimeZone.MountainStandard;
				break;
			case "MexicoStandard2":
				worldClock.TimeZoneSelect = TimeZone.MexicoStandard2;
				break;
			case "MexicoStandard":
				worldClock.TimeZoneSelect = TimeZone.MexicoStandard;
				break;
			case "CentralAmericaStandard":
				worldClock.TimeZoneSelect = TimeZone.CentralAmericaStandard;
				break;
			case "CentralStandard":
				worldClock.TimeZoneSelect = TimeZone.CentralStandard;
				break;
			case "CanadaCentralStandard":
				worldClock.TimeZoneSelect = TimeZone.CanadaCentralStandard;
				break;
			case "EasternStandard":
				worldClock.TimeZoneSelect = TimeZone.EasternStandard;
				break;
			case "USEasternStandard":
				worldClock.TimeZoneSelect = TimeZone.USEasternStandard;
				break;
			case "SAPacificStandard":
				worldClock.TimeZoneSelect = TimeZone.SAPacificStandard;
				break;
			case "SAWesternStandard":
				worldClock.TimeZoneSelect = TimeZone.SAWesternStandard;
				break;
			case "PacificSAStandard":
				worldClock.TimeZoneSelect = TimeZone.PacificSAStandard;
				break;
			case "AtlanticStandard":
				worldClock.TimeZoneSelect = TimeZone.AtlanticStandard;
				break;
			case "NewfoundlandStandard":
				worldClock.TimeZoneSelect = TimeZone.NewfoundlandStandard;
				break;
			case "ESouthAmericaStandard":
				worldClock.TimeZoneSelect = TimeZone.ESouthAmericaStandard;
				break;
			case "SAEasternStandard":
				worldClock.TimeZoneSelect = TimeZone.SAEasternStandard;
				break;
			case "GreenlandStandard":
				worldClock.TimeZoneSelect = TimeZone.GreenlandStandard;
				break;
			case "MidAtlanticStandard":
				worldClock.TimeZoneSelect = TimeZone.MidAtlanticStandard;
				break;
			case "AzoresStandard":
				worldClock.TimeZoneSelect = TimeZone.AzoresStandard;
				break;
			case "CapeVerdeStandard":
				worldClock.TimeZoneSelect = TimeZone.CapeVerdeStandard;
				break;
			case "GreenwichStandard":
				worldClock.TimeZoneSelect = TimeZone.GreenwichStandard;
				break;
			case "GMTStandard":
				worldClock.TimeZoneSelect = TimeZone.GMTStandard;
				break;
			case "WCentralAfricaStandard":
				worldClock.TimeZoneSelect = TimeZone.WCentralAfricaStandard;
				break;
			case "RomanceStandard":
				worldClock.TimeZoneSelect = TimeZone.RomanceStandard;
				break;
			case "CentralEuropeanStandard":
				worldClock.TimeZoneSelect = TimeZone.CentralEuropeanStandard;
				break;
			case "CentralEuropeStandard":
				worldClock.TimeZoneSelect = TimeZone.CentralEuropeStandard;
				break;
			case "WEuropeStandard":
				worldClock.TimeZoneSelect = TimeZone.WEuropeStandard;
				break;
			case "SouthAfricaStandard":
				worldClock.TimeZoneSelect = TimeZone.SouthAfricaStandard;
				break;
			case "EEuropeStandard":
				worldClock.TimeZoneSelect = TimeZone.EEuropeStandard;
				break;
			case "EgyptStandard":
				worldClock.TimeZoneSelect = TimeZone.EgyptStandard;
				break;
			case "IsraelStandard":
				worldClock.TimeZoneSelect = TimeZone.IsraelStandard;
				break;
			case "FLEStandard":
				worldClock.TimeZoneSelect = TimeZone.FLEStandard;
				break;
			case "GTBStandard":
				worldClock.TimeZoneSelect = TimeZone.GTBStandard;
				break;
			case "EAfricaStandard":
				worldClock.TimeZoneSelect = TimeZone.EAfricaStandard;
				break;
			case "ArabicStandard":
				worldClock.TimeZoneSelect = TimeZone.ArabicStandard;
				break;
			case "ArabStandard":
				worldClock.TimeZoneSelect = TimeZone.ArabStandard;
				break;
			case "RussianStandard":
				worldClock.TimeZoneSelect = TimeZone.RussianStandard;
				break;
			case "IranStandard":
				worldClock.TimeZoneSelect = TimeZone.IranStandard;
				break;
			case "CaucasusStandard":
				worldClock.TimeZoneSelect = TimeZone.CaucasusStandard;
				break;
			case "ArabianStandard":
				worldClock.TimeZoneSelect = TimeZone.ArabianStandard;
				break;
			case "AfghanistanStandard":
				worldClock.TimeZoneSelect = TimeZone.AfghanistanStandard;
				break;
			case "WestAsiaStandard":
				worldClock.TimeZoneSelect = TimeZone.WestAsiaStandard;
				break;
			case "EkaterinburgStandard":
				worldClock.TimeZoneSelect = TimeZone.EkaterinburgStandard;
				break;
			case "IndiaStandard":
				worldClock.TimeZoneSelect = TimeZone.IndiaStandard;
				break;
			case "SriLankaStandard":
				worldClock.TimeZoneSelect = TimeZone.SriLankaStandard;
				break;
			case "NepalStandard":
				worldClock.TimeZoneSelect = TimeZone.NepalStandard;
				break;
			case "CentralAsiaStandard":
				worldClock.TimeZoneSelect = TimeZone.CentralAsiaStandard;
				break;
			case "MyanmarStandard":
				worldClock.TimeZoneSelect = TimeZone.MyanmarStandard;
				break;
			case "NCentralAsiaStandard":
				worldClock.TimeZoneSelect = TimeZone.NCentralAsiaStandard;
				break;
			case "NorthAsiaStandard":
				worldClock.TimeZoneSelect = TimeZone.NorthAsiaStandard;
				break;
			case "SEAsiaStandard":
				worldClock.TimeZoneSelect = TimeZone.SEAsiaStandard;
				break;
			case "NorthAsiaEastStandard":
				worldClock.TimeZoneSelect = TimeZone.NorthAsiaEastStandard;
				break;
			case "ChinaStandard":
				worldClock.TimeZoneSelect = TimeZone.ChinaStandard;
				break;
			case "TaipeiStandard":
				worldClock.TimeZoneSelect = TimeZone.TaipeiStandard;
				break;
			case "SingaporeStandard":
				worldClock.TimeZoneSelect = TimeZone.SingaporeStandard;
				break;
			case "WAustraliaStandard":
				worldClock.TimeZoneSelect = TimeZone.WAustraliaStandard;
				break;
			case "AUSCentralStandard":
				worldClock.TimeZoneSelect = TimeZone.AUSCentralStandard;
				break;
			case "TokyoStandard":
				worldClock.TimeZoneSelect = TimeZone.TokyoStandard;
				break;
			case "KoreaStandard":
				worldClock.TimeZoneSelect = TimeZone.KoreaStandard;
				break;
			case "YakutskStandard":
				worldClock.TimeZoneSelect = TimeZone.YakutskStandard;
				break;
			case "CenAustraliaStandard":
				worldClock.TimeZoneSelect = TimeZone.CenAustraliaStandard;
				break;
			case "WestPacificStandard":
				worldClock.TimeZoneSelect = TimeZone.WestPacificStandard;
				break;
			case "AUSEasternStandard":
				worldClock.TimeZoneSelect = TimeZone.AUSEasternStandard;
				break;
			case "EAustraliaStandard":
				worldClock.TimeZoneSelect = TimeZone.EAustraliaStandard;
				break;
			case "VladivostokStandard":
				worldClock.TimeZoneSelect = TimeZone.VladivostokStandard;
				break;
			case "TasmaniaStandard":
				worldClock.TimeZoneSelect = TimeZone.TasmaniaStandard;
				break;
			case "CentralPacific":
				worldClock.TimeZoneSelect = TimeZone.CentralPacific;
				break;
			case "NewZealand":
				worldClock.TimeZoneSelect = TimeZone.NewZealand;
				break;
			case "FijiStandard":
				worldClock.TimeZoneSelect = TimeZone.FijiStandard;
				break;
			case "TongaStandardKD":
				worldClock.TimeZoneSelect = TimeZone.TongaStandardKD;
				break;
			case "SamoaStandard":
				worldClock.TimeZoneSelect = TimeZone.SamoaStandard;
				break;
			default:
				worldClock.TimeZoneSelect = TimeZone.ChinaStandard;
				break;
			}
		}
		else
		{
			worldClock.TimeZoneSelect = TimeZone.ChinaStandard;
		}
	}

	public DateTime GetZoneTime(string placeKey)
	{
		return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.Now, placeKey);
	}

	public void TypeSelct(string displayType)
	{
		switch (TimeZoneSelect)
		{
		case TimeZone.DatelineStandard:
			TextContent = GetZoneTime("Dateline Standard Time").ToString(displayType);
			break;
		case TimeZone.SamoaStandard:
			TextContent = GetZoneTime("Samoa Standard Time").ToString(displayType);
			break;
		case TimeZone.HawaiianStandard:
			TextContent = GetZoneTime("Hawaiian Standard Time").ToString(displayType);
			break;
		case TimeZone.AlaskanStandard:
			TextContent = GetZoneTime("Alaskan Standard Time").ToString(displayType);
			break;
		case TimeZone.PacificStandard:
			TextContent = GetZoneTime("Pacific Standard Time").ToString(displayType);
			break;
		case TimeZone.USMountainStandard:
			TextContent = GetZoneTime("US Mountain Standard Time").ToString(displayType);
			break;
		case TimeZone.MountainStandard:
			TextContent = GetZoneTime("Mountain Standard Time").ToString(displayType);
			break;
		case TimeZone.MexicoStandard2:
			TextContent = GetZoneTime("Mexico Standard Time 2").ToString(displayType);
			break;
		case TimeZone.CentralAmericaStandard:
			TextContent = GetZoneTime("Central America Standard Time").ToString(displayType);
			break;
		case TimeZone.CentralStandard:
			TextContent = GetZoneTime("Central Standard Time").ToString(displayType);
			break;
		case TimeZone.CanadaCentralStandard:
			TextContent = GetZoneTime("Canada Central Standard Time").ToString(displayType);
			break;
		case TimeZone.MexicoStandard:
			TextContent = GetZoneTime("Mexico Standard Time").ToString(displayType);
			break;
		case TimeZone.EasternStandard:
			TextContent = GetZoneTime("Eastern Standard Time").ToString(displayType);
			break;
		case TimeZone.USEasternStandard:
			TextContent = GetZoneTime("US Eastern Standard Time").ToString(displayType);
			break;
		case TimeZone.SAPacificStandard:
			TextContent = GetZoneTime("SA Pacific Standard Time").ToString(displayType);
			break;
		case TimeZone.SAWesternStandard:
			TextContent = GetZoneTime("SA Western Standard Time").ToString(displayType);
			break;
		case TimeZone.PacificSAStandard:
			TextContent = GetZoneTime("Pacific SA Standard Time").ToString(displayType);
			break;
		case TimeZone.AtlanticStandard:
			TextContent = GetZoneTime("Atlantic Standard Time").ToString(displayType);
			break;
		case TimeZone.NewfoundlandStandard:
			TextContent = GetZoneTime("Newfoundland Standard Time").ToString(displayType);
			break;
		case TimeZone.ESouthAmericaStandard:
			TextContent = GetZoneTime("E. South America Standard Time").ToString(displayType);
			break;
		case TimeZone.SAEasternStandard:
			TextContent = GetZoneTime("SA Eastern Standard Time").ToString(displayType);
			break;
		case TimeZone.GreenlandStandard:
			TextContent = GetZoneTime("Greenland Standard Time").ToString(displayType);
			break;
		case TimeZone.MidAtlanticStandard:
			TextContent = GetZoneTime("Mid-Atlantic Standard Time").ToString(displayType);
			break;
		case TimeZone.AzoresStandard:
			TextContent = GetZoneTime("Azores Standard Time").ToString(displayType);
			break;
		case TimeZone.CapeVerdeStandard:
			TextContent = GetZoneTime("Cape Verde Standard Time").ToString(displayType);
			break;
		case TimeZone.GreenwichStandard:
			TextContent = GetZoneTime("Greenwich Standard Time").ToString(displayType);
			break;
		case TimeZone.GMTStandard:
			TextContent = GetZoneTime("GMT Standard Time").ToString(displayType);
			break;
		case TimeZone.WCentralAfricaStandard:
			TextContent = GetZoneTime("W. Central Africa Standard Time").ToString(displayType);
			break;
		case TimeZone.RomanceStandard:
			TextContent = GetZoneTime("Romance Standard Time").ToString(displayType);
			break;
		case TimeZone.CentralEuropeanStandard:
			TextContent = GetZoneTime("Central European Standard Time").ToString(displayType);
			break;
		case TimeZone.CentralEuropeStandard:
			TextContent = GetZoneTime("Central Europe Standard Time").ToString(displayType);
			break;
		case TimeZone.WEuropeStandard:
			TextContent = GetZoneTime("W. Europe Standard Time").ToString(displayType);
			break;
		case TimeZone.SouthAfricaStandard:
			TextContent = GetZoneTime("South Africa Standard Time").ToString(displayType);
			break;
		case TimeZone.EEuropeStandard:
			TextContent = GetZoneTime("E. Europe Standard Time").ToString(displayType);
			break;
		case TimeZone.EgyptStandard:
			TextContent = GetZoneTime("Egypt Standard Time").ToString(displayType);
			break;
		case TimeZone.IsraelStandard:
			TextContent = GetZoneTime("Israel Standard Time").ToString(displayType);
			break;
		case TimeZone.FLEStandard:
			TextContent = GetZoneTime("FLE Standard Time").ToString(displayType);
			break;
		case TimeZone.GTBStandard:
			TextContent = GetZoneTime("GTB Standard Time").ToString(displayType);
			break;
		case TimeZone.EAfricaStandard:
			TextContent = GetZoneTime("E. Africa Standard Time").ToString(displayType);
			break;
		case TimeZone.ArabicStandard:
			TextContent = GetZoneTime("Arabic Standard Time").ToString(displayType);
			break;
		case TimeZone.ArabStandard:
			TextContent = GetZoneTime("Arab Standard Time").ToString(displayType);
			break;
		case TimeZone.RussianStandard:
			TextContent = GetZoneTime("Russian Standard Time").ToString(displayType);
			break;
		case TimeZone.IranStandard:
			TextContent = GetZoneTime("Iran Standard Time").ToString(displayType);
			break;
		case TimeZone.CaucasusStandard:
			TextContent = GetZoneTime("Caucasus Standard Time").ToString(displayType);
			break;
		case TimeZone.ArabianStandard:
			TextContent = GetZoneTime("Arabian Standard Time").ToString(displayType);
			break;
		case TimeZone.AfghanistanStandard:
			TextContent = GetZoneTime("Afghanistan Standard Time").ToString(displayType);
			break;
		case TimeZone.WestAsiaStandard:
			TextContent = GetZoneTime("West Asia Standard Time").ToString(displayType);
			break;
		case TimeZone.EkaterinburgStandard:
			TextContent = GetZoneTime("Ekaterinburg Standard Time").ToString(displayType);
			break;
		case TimeZone.IndiaStandard:
			TextContent = GetZoneTime("India Standard Time").ToString(displayType);
			break;
		case TimeZone.NepalStandard:
			TextContent = GetZoneTime("Nepal Standard Time").ToString(displayType);
			break;
		case TimeZone.SriLankaStandard:
			TextContent = GetZoneTime("Sri Lanka Standard Time").ToString(displayType);
			break;
		case TimeZone.NCentralAsiaStandard:
			TextContent = GetZoneTime("N. Central Asia Standard Time").ToString(displayType);
			break;
		case TimeZone.CentralAsiaStandard:
			TextContent = GetZoneTime("Central Asia Standard Time").ToString(displayType);
			break;
		case TimeZone.MyanmarStandard:
			TextContent = GetZoneTime("Myanmar Standard Time").ToString(displayType);
			break;
		case TimeZone.NorthAsiaStandard:
			TextContent = GetZoneTime("North Asia Standard Time").ToString(displayType);
			break;
		case TimeZone.SEAsiaStandard:
			TextContent = GetZoneTime("SE Asia Standard Time").ToString(displayType);
			break;
		case TimeZone.NorthAsiaEastStandard:
			TextContent = GetZoneTime("North Asia East Standard Time").ToString(displayType);
			break;
		case TimeZone.ChinaStandard:
			TextContent = GetZoneTime("China Standard Time").ToString(displayType);
			break;
		case TimeZone.TaipeiStandard:
			TextContent = GetZoneTime("Taipei Standard Time").ToString(displayType);
			break;
		case TimeZone.SingaporeStandard:
			TextContent = GetZoneTime("Singapore Standard Time").ToString(displayType);
			break;
		case TimeZone.WAustraliaStandard:
			TextContent = GetZoneTime("W. Australia Standard Time").ToString(displayType);
			break;
		case TimeZone.TokyoStandard:
			TextContent = GetZoneTime("Tokyo Standard Time").ToString(displayType);
			break;
		case TimeZone.KoreaStandard:
			TextContent = GetZoneTime("Korea Standard Time").ToString(displayType);
			break;
		case TimeZone.YakutskStandard:
			TextContent = GetZoneTime("Yakutsk Standard Time").ToString(displayType);
			break;
		case TimeZone.AUSCentralStandard:
			TextContent = GetZoneTime("AUS Central Standard Time").ToString(displayType);
			break;
		case TimeZone.CenAustraliaStandard:
			TextContent = GetZoneTime("Cen. Australia Standard Time").ToString(displayType);
			break;
		case TimeZone.WestPacificStandard:
			TextContent = GetZoneTime("West Pacific Standard Time").ToString(displayType);
			break;
		case TimeZone.AUSEasternStandard:
			TextContent = GetZoneTime("AUS Eastern Standard Time").ToString(displayType);
			break;
		case TimeZone.EAustraliaStandard:
			TextContent = GetZoneTime("E. Australia Standard Time").ToString(displayType);
			break;
		case TimeZone.VladivostokStandard:
			TextContent = GetZoneTime("Vladivostok Standard Time").ToString(displayType);
			break;
		case TimeZone.TasmaniaStandard:
			TextContent = GetZoneTime("Tasmania Standard Time").ToString(displayType);
			break;
		case TimeZone.CentralPacific:
			TextContent = GetZoneTime("Central Pacific Standard Time").ToString(displayType);
			break;
		case TimeZone.NewZealand:
			TextContent = GetZoneTime("New Zealand Standard Time").ToString(displayType);
			break;
		case TimeZone.FijiStandard:
			TextContent = GetZoneTime("Fiji Standard Time").ToString(displayType);
			break;
		case TimeZone.TongaStandardKD:
			TextContent = GetZoneTime("Tonga Standard Time").ToString(displayType);
			break;
		default:
			TextContent = GetZoneTime("China Standard Time").ToString(displayType);
			break;
		}
	}

	private void ShowTimer_Tick(object sender, EventArgs e)
	{
		switch (DisplayTypeSelect)
		{
		case DisplayType.Slash:
			TypeSelct("yyyy/MM/dd HH:mm:ss");
			break;
		case DisplayType.Hypen:
			TypeSelct("yyyy-MM-dd HH:mm:ss");
			break;
		}
	}

	public void AddTimer(DispatcherTimer timer)
	{
		timer.Interval = new TimeSpan(0, 0, 0, 1);
		timer.Tick += ShowTimer_Tick;
		timer.Start();
	}
}
