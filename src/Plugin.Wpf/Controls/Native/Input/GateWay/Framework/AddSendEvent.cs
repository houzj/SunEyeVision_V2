using System;
using System.Collections.ObjectModel;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class AddSendEvent : AddEvent
{
	private Enumeration _dealWay;

	private Enumeration _eventType;

	public override Enumeration DealWay
	{
		get
		{
			if (_dealWay == null)
			{
				_dealWay = new Enumeration
				{
					DisplayNameA = AppLocalizationService.GetLang("Lang_DealMethod"),
					DescriptionA = AppLocalizationService.GetLang("Lang_DealMethod"),
					AccessModeA = "O",
					CurValueA = 0
				};
				_dealWay.EnumEntrysA = new ObservableCollection<object>
				{
					new EnumEntryStr
					{
						Description = AppLocalizationService.GetLang("Lang_Text"),
						DisplayName = AppLocalizationService.GetLang("Lang_Text"),
						Value = 0.ToString()
					},
					new EnumEntryStr
					{
						Description = AppLocalizationService.GetLang("Lang_Script"),
						DisplayName = AppLocalizationService.GetLang("Lang_Script"),
						Value = 2.ToString()
					}
				};
				_dealWay.OnCurValueChanged += _dealWay_OnCurValueChanged;
			}
			return _dealWay;
		}
	}

	public override Enumeration EventType
	{
		get
		{
			if (_eventType == null)
			{
				_eventType = new Enumeration
				{
					DisplayNameA = AppLocalizationService.GetLang("Lang_EventType"),
					DescriptionA = AppLocalizationService.GetLang("Lang_EventType"),
					AccessModeA = "O",
					CurValueA = -1
				};
				_eventType.EnumEntrysA = new ObservableCollection<object>
				{
					new EnumEntryStr
					{
						Description = AppLocalizationService.GetLang("Lang_DirctOutput"),
						DisplayName = AppLocalizationService.GetLang("Lang_DirctOutput"),
						Value = 2.ToString()
					},
					new EnumEntryStr
					{
						Description = AppLocalizationService.GetLang("Lang_AssemblyOutput"),
						DisplayName = AppLocalizationService.GetLang("Lang_AssemblyOutput"),
						Value = 3.ToString()
					}
				};
				_eventType.OnCurValueChanged += _eventType_OnCurValueChanged;
				_eventType.CurValueA = 2;
			}
			return _eventType;
		}
	}

	private void _dealWay_OnCurValueChanged(object sender, EventArgs e)
	{
		if (sender != null && sender is Enumeration { CurValue: var curValue })
		{
			switch (curValue)
			{
			case 0:
				EventType.EnumEntrysA = new ObservableCollection<object>
				{
					new EnumEntryStr
					{
						Description = AppLocalizationService.GetLang("Lang_DirctOutput"),
						DisplayName = AppLocalizationService.GetLang("Lang_DirctOutput"),
						Value = 2.ToString()
					},
					new EnumEntryStr
					{
						Description = AppLocalizationService.GetLang("Lang_AssemblyOutput"),
						DisplayName = AppLocalizationService.GetLang("Lang_AssemblyOutput"),
						Value = 3.ToString()
					}
				};
				EventType.CurValueA = -1;
				EventType.CurValueA = 2;
				IsEventType = true;
				break;
			case 2:
				IsEventType = false;
				break;
			}
			SetEventExplain();
		}
	}

	private void _eventType_OnCurValueChanged(object sender, EventArgs e)
	{
		SetEventExplain();
	}
}
