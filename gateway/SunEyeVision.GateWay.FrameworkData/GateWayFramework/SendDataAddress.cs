using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows.Input;
using SunEyeVision.GateWay.Data;
using SunEyeVision.GateWay.Localization;
using SunEyeVision.GateWay.Server;
using SunEyeVision.Wpf.Controls;
using Mvvm.Commands;

namespace GateWayFramework;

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
				// OPC UA 的发送类型由地址的 ValueType 决定，换地址后提示要跟着变。
				OnPropertyChanged("IsOpcUaDevice");
				OnPropertyChanged("CanSelectSendType");
				OnPropertyChanged("OpcUaTypeHint");
			}
		}
	}

	/// <summary>当前地址所属设备是否为 OPC UA（决定发送类型是手选还是由地址决定）。</summary>
	public bool IsOpcUaDevice
	{
		get
		{
			return (_selectedAddress?.Parent as CommunicationDevice)?.ModuleName == "OpcUaModule";
		}
	}

	/// <summary>OPC UA 设备的「发送数据类型」不可手选：类型由地址参数 ValueType 决定。</summary>
	public bool CanSelectSendType => !IsOpcUaDevice;

	/// <summary>OPC UA 地址的类型提示，显示在类型下拉旁，说明实际写入类型。</summary>
	public string OpcUaTypeHint
	{
		get
		{
			if (!IsOpcUaDevice || _selectedAddress == null)
			{
				return string.Empty;
			}
			if (!(_selectedAddress.Parent is CommunicationDevice device))
			{
				return string.Empty;
			}
			string text = "";
			if (GatewaySdkManager.Instance.GW_GetModuleParam(device.nNodeID, "ValueType", ref text, _selectedAddress.nNodeID) != 0
				|| !int.TryParse(text, out int valueType))
			{
				return "类型由地址决定";
			}
			return "类型由地址决定：" + DescribeOpcUaType(valueType);
		}
	}

	private static string DescribeOpcUaType(int valueType)
	{
		switch (valueType)
		{
			case 1:
				return "Bool（true/false/1/0）";
			case 2:
				return "Int16";
			case 3:
				return "UInt16";
			case 4:
				return "Int32";
			case 5:
				return "UInt32";
			case 6:
				return "Float";
			case 7:
				return "Double";
			case 8:
				return "String";
			case 9:
				return "ByteString（十六进制）";
			default:
				return "未知类型";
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
			SevMessageBox.Show("Lang_InfoTips", AppLocalizationService.GetLang("Lang_SentEmpty"), MessageButtons.Normal, MessageIcons.Error);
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
				SevMessageBox.Show("Lang_InfoTips", "Lang_OpenCommDev", MessageButtons.Normal, MessageIcons.Error);
				return;
			}
			if (IsOpcUaDevice)
			{
				// OPC UA：类型由地址的 ValueType 决定，这里统一传文本，由服务端按类型解析后写节点。
				// 走字符串通道（type=2），内容原样传递，支持 Bool/Double/数组等。
				num = GatewaySdkManager.Instance.GW_SendData(communicationDevice.nNodeID, SendText, 2, 0, selectedAddress.nNodeID);
			}
			else if (SelectedType == 0)
			{
				if (!CheckSendText(SendType.Int))
				{
					SevMessageBox.Show("Lang_SendTextIllegal", MessageButtons.Normal, MessageIcons.Error);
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
					SevMessageBox.Show("Lang_SendTextIllegal", MessageButtons.Normal, MessageIcons.Error);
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
				SevMessageBox.Show("Lang_InfoTips", AppLocalizationService.GetLang("发送失败"), MessageButtons.Normal, MessageIcons.Error);
			}
			else
			{
				SevMessageBox.Show("Lang_InfoTips", AppLocalizationService.GetLang("Lang_SendSucceed"), MessageButtons.Normal, MessageIcons.Ok);
			}
		}
		else
		{
			SevMessageBox.Show("Lang_InfoTips", AppLocalizationService.GetLang("Lang_AddressError"), MessageButtons.Normal, MessageIcons.Error);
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
