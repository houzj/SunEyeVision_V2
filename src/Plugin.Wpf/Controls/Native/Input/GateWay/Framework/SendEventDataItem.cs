using System;
using System.Collections.ObjectModel;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class SendEventDataItem : EventDataItem
{
	public ComboxEdit delimiter;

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
				delimiter.OnCurValueChanged += DelimiterChanged;
			}
			delimiter.DisplayNameA = AppLocalizationService.GetLang("Lang_Delimiter");
			delimiter.DescriptionA = AppLocalizationService.GetLang("Lang_Delimiter");
			return delimiter;
		}
	}

	public void DelimiterChanged(object sender, EventArgs e)
	{
		GatewaySdkManager.Instance.GW_SetEventSingleParam(NodeID, "Separator", Delimiter.Value);
	}

	public override bool SetEventInfo()
	{
		GatewaySdkDefine.SEND_EVENT_PARAM eventInfo = new GatewaySdkDefine.SEND_EVENT_PARAM
		{
			bySendEventName = CommonTool.GetBytes_UTF8(128u, NameA),
			eSendEventType = SendEventWayDict[EventType],
			eHandleType = HandleWayDict[EventHandleWay],
			nModuleId = CurBindDeviceId,
			nAddressId = CurBindAddressId,
			nEventId = NodeID
		};
		int num = GatewaySdkManager.Instance.GW_SetSendInfo(NodeID, eventInfo);
		num = GatewaySdkManager.Instance.GW_SetEventSingleParam(NodeID, "Separator", Delimiter.Value);
		if (num != 0)
		{
			HikMessageBox.Show(AppLocalizationService.GetLang("Lang_WrongParam") + num);
		}
		return num == 0;
	}
}
