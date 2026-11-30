using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;
using SunEyeVision.SourceCommon.GateWay.CommonLib;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class AddEvent : NotifyPropertyChangedBaseNode
{
	private bool isEventType = true;

	private string _strExplain = "";

	private DelegateCommand<object> _AddCommand;

	public virtual Enumeration DealWay { get; set; }

	public virtual Enumeration EventType { get; set; }

	public EventSendOrRec SendOrRec { get; set; }

	public bool IsEventType
	{
		get
		{
			return isEventType;
		}
		set
		{
			if (isEventType != value)
			{
				isEventType = value;
				OnPropertyChanged("IsEventType");
			}
		}
	}

	public string StrExplain
	{
		get
		{
			return _strExplain;
		}
		set
		{
			if (_strExplain != value)
			{
				_strExplain = value;
				OnPropertyChanged("StrExplain");
			}
		}
	}

	public ICommand AddCommand
	{
		get
		{
			if (_AddCommand == null)
			{
				_AddCommand = new DelegateCommand<object>((Action<object>)AddCmdExecute);
			}
			return (ICommand)_AddCommand;
		}
	}

	public void SetEventExplain()
	{
		ProcessType processType = (ProcessType)Enum.Parse(typeof(ProcessType), DealWay.CurValueA.ToString());
		ProcessMethod processMethod = (ProcessMethod)Enum.Parse(typeof(ProcessMethod), EventType.CurValueA.ToString());
		string strExplain = "";
		switch (processType)
		{
		case ProcessType.String:
			switch (processMethod)
			{
			case ProcessMethod.ProtocolPrase:
				strExplain = AppLocalizationService.GetLang("Lang_EventProtocolPrase");
				break;
			case ProcessMethod.ProtocolAssembly:
				strExplain = AppLocalizationService.GetLang("Lang_EventProtocolAssembly");
				break;
			case ProcessMethod.DirectOutput:
				strExplain = AppLocalizationService.GetLang("Lang_EventDirectOutput");
				break;
			case ProcessMethod.AssemblyOutput:
				strExplain = AppLocalizationService.GetLang("Lang_EventAssemblyOutput");
				break;
			}
			break;
		case ProcessType.Byte:
			strExplain = AppLocalizationService.GetLang("Lang_EventByte");
			break;
		case ProcessType.Script:
			strExplain = AppLocalizationService.GetLang("Lang_EventShell");
			break;
		}
		StrExplain = strExplain;
	}

	private bool JudgeNameRepeat(string eventname, bool isRecvive)
	{
		try
		{
			if (string.IsNullOrEmpty(eventname))
			{
				return false;
			}
			if (isRecvive)
			{
				if (ReceiveDataItemMgr.Instance.ItemsA.FirstOrDefault((object x) => (x as EventDataItem).NameA == eventname) != null)
				{
					return true;
				}
				return false;
			}
			if (SendDataItemMgr.Instance.ItemsA.FirstOrDefault((object x) => (x as EventDataItem).NameA == eventname) != null)
			{
				return true;
			}
			return false;
		}
		catch (Exception)
		{
			return true;
		}
	}

	private void AddCmdExecute(object obj)
	{
		if (obj == null || !(obj is Window window))
		{
			return;
		}
		string text = "";
		EventDataItem eventDataItem = null;
		ProcessType processType = (ProcessType)Enum.Parse(typeof(ProcessType), DealWay.CurValueA.ToString());
		ProcessMethod processMethod = (ProcessMethod)Enum.Parse(typeof(ProcessMethod), EventType.CurValueA.ToString());
		switch (SendOrRec)
		{
		case EventSendOrRec.EventSend:
			if (processType == ProcessType.String)
			{
				switch (processMethod)
				{
				case ProcessMethod.DirectOutput:
					eventDataItem = new SendText();
					break;
				case ProcessMethod.AssemblyOutput:
					eventDataItem = new SendTextAssembly();
					break;
				}
			}
			else
			{
				eventDataItem = new SendScript();
			}
			break;
		case EventSendOrRec.EventReceive:
			switch (processType)
			{
			case ProcessType.String:
				switch (processMethod)
				{
				case ProcessMethod.ProtocolPrase:
					eventDataItem = new ReceiveText();
					break;
				case ProcessMethod.ProtocolAssembly:
					eventDataItem = new ReceiveTextAssembly();
					break;
				}
				break;
			case ProcessType.Byte:
				eventDataItem = new ReceiveByte();
				break;
			case ProcessType.Script:
				eventDataItem = new ReceiveScript();
				break;
			}
			break;
		}
		if (eventDataItem != null)
		{
			EnumEntryStr enumEntryStr = (EnumEntryStr)DealWay.EnumEntrysA.FirstOrDefault((object x) => (x as EnumEntryStr).Value == DealWay.CurValueA.ToString());
			EnumEntryStr enumEntryStr2 = (EnumEntryStr)EventType.EnumEntrysA.FirstOrDefault((object x) => (x as EnumEntryStr).Value == EventType.CurValueA.ToString());
			if (IsEventType)
			{
				_ = SendOrRec;
				text = enumEntryStr?.DisplayNameA + "-" + enumEntryStr2?.DisplayNameA;
				eventDataItem.NameA = text;
			}
			else
			{
				_ = SendOrRec;
				text = enumEntryStr?.DisplayNameA;
				eventDataItem.NameA = text;
			}
			eventDataItem.EventHandleWay = processType;
			eventDataItem.EventType = processMethod;
			if (SendOrRec == EventSendOrRec.EventSend)
			{
				if (!SendDataItemMgr.Instance.CheckItemNum())
				{
					return;
				}
				uint nSendEventId = 0u;
				int num = GatewaySdkManager.Instance.GW_AddSendEvent(eventDataItem.NameA, ref nSendEventId);
				if (num != 0)
				{
					HikMessageBox.Show("添加发送事件失败,ErrorCode:" + ErrorCodeInfo.GetErrorInfo(num), MessageButtons.Normal, MessageIcons.Error);
					return;
				}
				eventDataItem.NodeID = (int)nSendEventId;
				eventDataItem.IsReceiveType = false;
				SendDataItemMgr.Instance.AddEventItem(eventDataItem);
				eventDataItem.SetEventInfo();
			}
			else
			{
				if (!ReceiveDataItemMgr.Instance.CheckItemNum())
				{
					return;
				}
				uint nRecvEventId = 0u;
				int num2 = GatewaySdkManager.Instance.GW_AddRecvEvent(eventDataItem.NameA, ref nRecvEventId);
				if (num2 != 0)
				{
					HikMessageBox.Show("添加接收事件失败,ErrorCode:" + ErrorCodeInfo.GetErrorInfo(num2), MessageButtons.Normal, MessageIcons.Error);
					return;
				}
				eventDataItem.NodeID = (int)nRecvEventId;
				eventDataItem.IsReceiveType = true;
				ReceiveDataItemMgr.Instance.AddEventItem(eventDataItem);
				eventDataItem.SetEventInfo();
			}
		}
		window.Close();
	}
}
