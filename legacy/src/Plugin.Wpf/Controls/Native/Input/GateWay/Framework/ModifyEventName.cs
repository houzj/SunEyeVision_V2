using System;
using System.Text;
using System.Windows;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class ModifyEventName : NotifyPropertyChangedBaseNode
{
	private bool isReceiveType;

	private string eventName;

	private string oldName;

	private DelegateCommand<object> _ConfirmOKCommand;

	private DelegateCommand<object> _ConfirmCancelCommand;

	public string EventName
	{
		get
		{
			return eventName;
		}
		set
		{
			if (eventName != value)
			{
				oldName = eventName;
				eventName = value;
				OnPropertyChanged("EventName");
			}
		}
	}

	public ICommand ConfirmOKCommand
	{
		get
		{
			if (_ConfirmOKCommand == null)
			{
				_ConfirmOKCommand = new DelegateCommand<object>((Action<object>)ConfirmOKExecute);
			}
			return (ICommand)_ConfirmOKCommand;
		}
	}

	public ICommand ConfirmCancelCommand
	{
		get
		{
			if (_ConfirmCancelCommand == null)
			{
				_ConfirmCancelCommand = new DelegateCommand<object>((Action<object>)ConfirmCancelExecute);
			}
			return (ICommand)_ConfirmCancelCommand;
		}
	}

	public ModifyEventName(bool isreceiveType)
	{
		isReceiveType = isreceiveType;
	}

	private void ConfirmOKExecute(object obj)
	{
		if (string.IsNullOrEmpty(EventName))
		{
			EventName = oldName;
			HikMessageBox.Show("In_NonameEmpty", MessageButtons.Normal, MessageIcons.Error);
		}
		else if (Encoding.UTF8.GetByteCount(EventName) >= 128)
		{
			EventName = oldName;
			HikMessageBox.Show("Lang_NameLong", MessageButtons.Normal, MessageIcons.Error);
		}
		else
		{
			if (obj == null || !(obj is Window window))
			{
				return;
			}
			EventDataItem eventDataItem = null;
			eventDataItem = (EventDataItem)(isReceiveType ? ReceiveDataItemMgr.Instance.CurEventItemA : SendDataItemMgr.Instance.CurEventItemA);
			if (eventDataItem != null)
			{
				int nodeID = eventDataItem.NodeID;
				int num = -1;
				if (GatewaySdkManager.Instance.GW_SetEventSingleParam(nodeID, "EventName", EventName) == 0)
				{
					eventDataItem.NameA = EventName;
					eventDataItem.OnPropertyChanged("DisplayName");
				}
			}
			window.Close();
		}
	}

	public void ConfirmCancelExecute(object obj)
	{
		if (obj != null && obj is Window window)
		{
			EventName = oldName;
			window.Close();
		}
	}
}
