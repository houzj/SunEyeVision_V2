using System;
using System.Net;
using System.Net.Sockets;
using System.Windows.Input;
using SunEyeVision.SourceCommon.Mvvm.Commands;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class IPString : NameValueItem
{
	public string CurValue;

	public string DefaultValue;

	private bool isModfied;

	public bool IsHostIP;

	private DelegateCommand _ValueChangedCommand;

	public bool IsHostIPA
	{
		get
		{
			return IsHostIP;
		}
		set
		{
			IsHostIP = value;
		}
	}

	public string CurValueA
	{
		get
		{
			if (IsHostIP && !isModfied)
			{
				string hostIP = GetHostIP();
				if (!string.IsNullOrEmpty(hostIP))
				{
					CurValue = hostIP;
				}
			}
			return CurValue;
		}
		set
		{
			if (CurValue != value)
			{
				isModfied = true;
				CurValue = value;
				OnPropertyChanged("CurValueA");
			}
		}
	}

	public string DefaultValueA
	{
		get
		{
			return DefaultValue;
		}
		set
		{
			DefaultValue = value;
		}
	}

	public override string Value
	{
		get
		{
			return CurValueA;
		}
		set
		{
			CurValueA = value;
		}
	}

	public ICommand ValueChangedCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (_ValueChangedCommand == null)
			{
				_ValueChangedCommand = new DelegateCommand((Action)ValueChangedCmdExecute);
			}
			return (ICommand)_ValueChangedCommand;
		}
	}

	private void ValueChangedCmdExecute()
	{
		if (!IsUnConnect() && OldValue != Value)
		{
			SetParamUnit();
			OldValue = Value;
		}
	}

	private string GetHostIP()
	{
		string result = "";
		string hostName = Dns.GetHostName();
		IPAddress[] hostAddresses = Dns.GetHostAddresses(hostName);
		IPAddress[] array = hostAddresses;
		foreach (IPAddress iPAddress in array)
		{
			if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
			{
				return iPAddress.ToString();
			}
		}
		return result;
	}
}
