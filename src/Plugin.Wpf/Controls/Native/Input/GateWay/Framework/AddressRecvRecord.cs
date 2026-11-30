using System;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.Mvvm.Commands;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class AddressRecvRecord : NotifyPropertyChangedBaseNode
{
	private CommunicationAddress CurrentAddress;

	private bool isHexShow;

	private DelegateCommand<object> _clearCommand;

	public bool IsHexShow
	{
		get
		{
			return isHexShow;
		}
		set
		{
			if (isHexShow != value)
			{
				isHexShow = value;
				OnPropertyChanged("IsHexShow");
				UpdateShowText();
			}
		}
	}

	public string RecvMsgRecord => CurrentAddress.RecvMsgRecord;

	public ICommand ClearCommand => (ICommand)(_clearCommand ?? (_clearCommand = new DelegateCommand<object>((Action<object>)ClearCmdExecute)));

	public AddressRecvRecord(CommunicationAddress currentAddress)
	{
		CurrentAddress = currentAddress;
		CurrentAddress.OnRecvMsgRecordChanged += RecvMsgRecordChanged;
	}

	private void UpdateShowText()
	{
		if (CurrentAddress != null)
		{
			CommunicationDeviceMgr.Instance.IsHexShow = IsHexShow;
			CurrentAddress.ShowTypeChanged(IsHexShow);
		}
	}

	public void RecvMsgRecordChanged()
	{
		OnPropertyChanged("RecvMsgRecord");
	}

	private void ClearCmdExecute(object obj)
	{
		lock (CommunicationDeviceMgr.lockObj)
		{
			if (obj != null && CurrentAddress != null)
			{
				CurrentAddress.ChszRecvRecord?.Clear();
				CurrentAddress.ChszRecvTime?.Clear();
				CurrentAddress.RecvMsgRecord = "";
				CurrentAddress.RecvLen = 0;
				CurrentAddress.RecvMsgRecordLen = 0;
				CurrentAddress.updataIndex = 0;
			}
		}
	}
}
