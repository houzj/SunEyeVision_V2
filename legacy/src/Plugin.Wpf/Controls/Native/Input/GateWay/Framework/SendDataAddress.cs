using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class SendDataAddress : NotifyPropertyChangedBaseNode
{
	public enum SendType
	{
		Int,
		Float,
		String
	}

	private const string DefaultsSendText = "TestData";

	private static readonly SendDataAddress instance;

	private object CurrentDevice;

	public static object CurrentWindows;

	private CommunicationAddress _selectedAddress;

	private int _selectType = 2;

	private string _sendText = "TestData";

	private DelegateCommand<object> _clearCommand;

	private DelegateCommand _sendDataCommand;

	public static SendDataAddress Instance => instance;

	public IList EnumEntrysA
	{
		get
		{
			ObservableCollection<CommunicationAddress> enumEntrysA = (CurrentDevice as CommunicationDevice).EnumEntrysA;
			if (enumEntrysA != null && ((ICollection)enumEntrysA).Count > 0)
			{
				SelectedAddress = (CurrentDevice as CommunicationDevice).EnumEntrysA[0];
			}
			return enumEntrysA;
		}
	}

	public CommunicationAddress SelectedAddress
	{
		get
		{
			return _selectedAddress;
		}
		set
		{
			if (_selectedAddress != value)
			{
				_selectedAddress = value;
				OnPropertyChanged("SelectedAddress");
			}
		}
	}

	public int SelectedType
	{
		get
		{
			return _selectType;
		}
		set
		{
			if (_selectType != value)
			{
				_selectType = value;
				OnPropertyChanged("SelectedType");
			}
		}
	}

	public string SendText
	{
		get
		{
			return _sendText;
		}
		set
		{
			if (value != _sendText)
			{
				_sendText = value;
				OnPropertyChanged("SendText");
			}
		}
	}

	public ICommand ClearCommand => (ICommand)(_clearCommand ?? (_clearCommand = new DelegateCommand<object>((Action<object>)ClearCmdExecute)));

	public ICommand SendDataCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = _sendDataCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)SendCmdExecute);
				DelegateCommand val3 = val2;
				_sendDataCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	static SendDataAddress()
	{
		instance = new SendDataAddress();
	}

	public void Show(object obj)
	{
		CurrentDevice = obj;
		Close();
		SendText = "TestData";
		SelectedType = 2;
		CurrentWindows = WindowManager.Show("AddressSendDataDlg", this);
	}

	public void Close()
	{
		(CurrentWindows as BaseWindow)?.Close();
	}

	private void ClearCmdExecute(object obj)
	{
		SendText = "";
	}

	public void SendCmdExecute()
	{
		if (CurrentDevice == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(SendText))
		{
			HikMessageBox.Show("Lang_InfoTips", AppLocalizationService.GetLang("Lang_SentEmpty"), MessageButtons.Normal, MessageIcons.Error);
			return;
		}
		int num = 0;
		CommunicationAddress selectedAddress = SelectedAddress;
		if (selectedAddress != null)
		{
			if (!(selectedAddress.Parent is CommunicationDevice communicationDevice))
			{
				return;
			}
			if (!communicationDevice.IsConnected)
			{
				HikMessageBox.Show("Lang_InfoTips", "Lang_OpenCommDev", MessageButtons.Normal, MessageIcons.Error);
				return;
			}
			if (SelectedType == 0)
			{
				if (!CheckSendText(SendType.Int))
				{
					HikMessageBox.Show("Lang_SendTextIllegal", MessageButtons.Normal, MessageIcons.Error);
					return;
				}
				int length = SendText.Split(';').Length;
				string msg = SendText + ";";
				num = GatewaySdkManager.Instance.GW_SendData(communicationDevice.nNodeID, msg, SelectedType, length, selectedAddress.nNodeID);
			}
			else if (SelectedType == 1)
			{
				if (!CheckSendText(SendType.Float))
				{
					HikMessageBox.Show("Lang_SendTextIllegal", MessageButtons.Normal, MessageIcons.Error);
					return;
				}
				int length2 = SendText.Split(';').Length;
				string msg2 = SendText + ";";
				num = GatewaySdkManager.Instance.GW_SendData(communicationDevice.nNodeID, msg2, SelectedType, length2, selectedAddress.nNodeID);
			}
			else if (SelectedType == 2)
			{
				num = GatewaySdkManager.Instance.GW_SendData(communicationDevice.nNodeID, SendText, SelectedType, 0, selectedAddress.nNodeID);
			}
			if (num != 0)
			{
				HikMessageBox.Show("Lang_InfoTips", AppLocalizationService.GetLang("发送失败"), MessageButtons.Normal, MessageIcons.Error);
			}
			else
			{
				HikMessageBox.Show("Lang_InfoTips", AppLocalizationService.GetLang("Lang_SendSucceed"), MessageButtons.Normal, MessageIcons.Ok);
			}
		}
		else
		{
			HikMessageBox.Show("Lang_InfoTips", AppLocalizationService.GetLang("Lang_AddressError"), MessageButtons.Normal, MessageIcons.Error);
		}
	}

	public bool CheckSendText(SendType type)
	{
		bool result = true;
		string[] array = SendText.Split(';');
		switch (type)
		{
		case SendType.Int:
		{
			string[] array2 = array;
			foreach (string strNumber in array2)
			{
				if (!IsIntNumber(strNumber))
				{
					result = false;
				}
			}
			break;
		}
		case SendType.Float:
		{
			string[] array2 = array;
			foreach (string message in array2)
			{
				if (!IsFloatNumber(message))
				{
					result = false;
				}
			}
			break;
		}
		}
		return result;
	}

	public bool IsIntNumber(string strNumber)
	{
		if (strNumber.Contains("."))
		{
			return false;
		}
		Regex regex = new Regex("[^0-9.-]");
		Regex regex2 = new Regex("[0-9]*[.][0-9]*[.][0-9]*");
		Regex regex3 = new Regex("[0-9]*[-][0-9]*[-][0-9]*");
		string text = "^([-]|[.]|[-.]|[0-9])[0-9]*[.]*[0-9]+$";
		string text2 = "^([-]|[0-9])[0-9]*$";
		Regex regex4 = new Regex("(" + text + ")|(" + text2 + ")");
		if (!regex.IsMatch(strNumber) && !regex2.IsMatch(strNumber) && !regex3.IsMatch(strNumber))
		{
			return regex4.IsMatch(strNumber);
		}
		return false;
	}

	protected bool IsFloatNumber(string message)
	{
		try
		{
			float.Parse(message);
			return true;
		}
		catch
		{
			return false;
		}
	}
}
