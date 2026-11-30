using System;
using System.Collections.ObjectModel;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class ReceiveEventDataItem : EventDataItem
{
	private ComboxEdit delimiter;

	public GateWay.XmlParser.ParamTab.Boolean isCompareLen;

	public Integer compareLen;

	private GateWay.XmlParser.ParamTab.Boolean isReply;

	private ComboxEdit returndlimiter;

	public ComboxEdit Delimiter
	{
		get
		{
			if (delimiter == null)
			{
				delimiter = new ComboxEdit
				{
					AccessModeA = "O",
					CurValueA = ";",
					RejectType = ComboxEdit.InputLimitType.Ch
				};
				delimiter.EnumEntrysA = new ObservableCollection<object>
				{
					new EnumEntryStr
					{
						Description = ",",
						DisplayName = ",",
						Value = ","
					},
					new EnumEntryStr
					{
						Description = ";",
						DisplayName = ";",
						Value = ";"
					},
					new EnumEntryStr
					{
						Description = "_",
						DisplayName = "_",
						Value = "_"
					},
					new EnumEntryStr
					{
						Description = "\\r",
						DisplayName = "\\r",
						Value = "\\r"
					},
					new EnumEntryStr
					{
						Description = "\\n",
						DisplayName = "\\n",
						Value = "\\n"
					},
					new EnumEntryStr
					{
						Description = "\\r\\n",
						DisplayName = "\\r\\n",
						Value = "\\r\\n"
					}
				};
				delimiter.OnCurValueChanged += Params_OnCurValueChanged;
			}
			delimiter.DisplayNameA = AppLocalizationService.GetLang("Lang_Delimiter");
			delimiter.DescriptionA = AppLocalizationService.GetLang("Lang_Delimiter");
			return delimiter;
		}
	}

	public virtual GateWay.XmlParser.ParamTab.Boolean IsCompareLen
	{
		get
		{
			if (isCompareLen == null)
			{
				isCompareLen = new GateWay.XmlParser.ParamTab.Boolean
				{
					CurValueA = false
				};
				isCompareLen.OnCurValueChanged += IsCompareLen_OnCurValueChanged;
			}
			isCompareLen.DisplayNameA = AppLocalizationService.GetLang("Lang_StringCompare");
			isCompareLen.DescriptionA = AppLocalizationService.GetLang("Lang_StringCompare");
			return isCompareLen;
		}
	}

	public virtual Integer CompareLen
	{
		get
		{
			if (compareLen == null)
			{
				compareLen = new Integer
				{
					DisplayNameA = AppLocalizationService.GetLang("Lang_StringLength"),
					DescriptionA = AppLocalizationService.GetLang("Lang_StringLength"),
					CurValueA = 0,
					MinValueA = 0,
					MaxValueA = 512,
					IncValueA = 1
				};
				compareLen.OnCurValueChanged += Params_OnCurValueChanged;
			}
			return compareLen;
		}
	}

	public bool IsVisibleCompareLen => IsCompareLen.CurValueA;

	public bool IsVisibleReply => IsReply.CurValueA;

	public GateWay.XmlParser.ParamTab.Boolean IsReply
	{
		get
		{
			if (isReply == null)
			{
				isReply = new GateWay.XmlParser.ParamTab.Boolean
				{
					CurValueA = false
				};
				isReply.OnCurValueChanged += IsCompareLen_OnCurValueChanged;
			}
			isReply.DisplayNameA = AppLocalizationService.GetLang("Lang_ReplyDevice");
			isReply.DescriptionA = AppLocalizationService.GetLang("Lang_ReplyDeviceDescript");
			return isReply;
		}
	}

	public ComboxEdit ReturnDelimiter
	{
		get
		{
			if (returndlimiter == null)
			{
				returndlimiter = new ComboxEdit
				{
					AccessModeA = "O",
					CurValueA = ";",
					RejectType = ComboxEdit.InputLimitType.Ch
				};
				returndlimiter.EnumEntrysA = new ObservableCollection<object>
				{
					new EnumEntryStr
					{
						Description = ",",
						DisplayName = ",",
						Value = ","
					},
					new EnumEntryStr
					{
						Description = ";",
						DisplayName = ";",
						Value = ";"
					},
					new EnumEntryStr
					{
						Description = "_",
						DisplayName = "_",
						Value = "_"
					},
					new EnumEntryStr
					{
						Description = "\\r",
						DisplayName = "\\r",
						Value = "\\r"
					},
					new EnumEntryStr
					{
						Description = "\\n",
						DisplayName = "\\n",
						Value = "\\n"
					},
					new EnumEntryStr
					{
						Description = "\\r\\n",
						DisplayName = "\\r\\n",
						Value = "\\r\\n"
					}
				};
				returndlimiter.OnCurValueChanged += Params_OnCurValueChanged;
			}
			returndlimiter.DisplayNameA = AppLocalizationService.GetLang("Lang_Delimiter");
			returndlimiter.DescriptionA = AppLocalizationService.GetLang("Lang_Delimiter");
			return returndlimiter;
		}
	}

	private void Params_OnCurValueChanged(object sender, EventArgs e)
	{
		SetEventInfo();
	}

	private void IsCompareLen_OnCurValueChanged(object sender, EventArgs e)
	{
		if (sender != null && sender is GateWay.XmlParser.ParamTab.Boolean)
		{
			OnPropertyChanged("IsVisibleCompareLen");
			OnPropertyChanged("IsVisibleReply");
			SetEventInfo();
		}
	}

	public override bool SetEventInfo()
	{
		GatewaySdkDefine.RECV_EVENT_PARAM eventInfo = new GatewaySdkDefine.RECV_EVENT_PARAM
		{
			byEventName = CommonTool.GetBytes_UTF8(128u, NameA),
			byEventType = CommonTool.GetBytes_UTF8(128u, EventMark.CurValueA),
			eRecvEventType = RecvEventWayDict[EventType],
			eHandleType = HandleWayDict[EventHandleWay],
			bySeparator = CommonTool.GetBytes_UTF8(128u, Delimiter.Value),
			nModuleId = CurBindDeviceId
		};
		if (IsCompareLen.CurValueA)
		{
			eventInfo.nCompareSize = CompareLen.CurValueA;
		}
		else
		{
			eventInfo.nCompareSize = 0;
		}
		eventInfo.nAddressId = CurBindAddressId;
		eventInfo.nRecvEventId = NodeID;
		int num = GatewaySdkManager.Instance.GW_SetRecvInfo(NodeID, eventInfo, IsReply.CurValueA ? 1 : 0, ReturnDelimiter.Value);
		if (num != 0)
		{
			HikMessageBox.Show(AppLocalizationService.GetLang("Lang_WrongParam") + num);
		}
		return num == 0;
	}
}
