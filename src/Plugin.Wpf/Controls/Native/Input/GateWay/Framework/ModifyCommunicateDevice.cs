using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class ModifyCommunicateDevice : NotifyPropertyChangedBaseNode
{
	private string deviceName;

	private string oldName;

	private DelegateCommand<object> _ConfirmOKCommand;

	private DelegateCommand<object> _ConfirmCancelCommand;

	public string DeviceName
	{
		get
		{
			return deviceName;
		}
		set
		{
			if (deviceName != value)
			{
				oldName = deviceName;
				deviceName = value;
				OnPropertyChanged("DeviceName");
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

	public void ConfirmOKExecute(object obj)
	{
		if (string.IsNullOrEmpty(DeviceName))
		{
			DeviceName = oldName;
			HikMessageBox.Show(AppLocalizationService.GetLang("In_NonameEmpty"), MessageButtons.Normal, MessageIcons.Error);
		}
		else if (Encoding.UTF8.GetByteCount(DeviceName) >= 128)
		{
			DeviceName = oldName;
			HikMessageBox.Show(AppLocalizationService.GetLang("Lang_NameLong"), MessageButtons.Normal, MessageIcons.Error);
		}
		else
		{
			if (obj == null || !(obj is Window window))
			{
				return;
			}
			if (CommunicationDeviceMgr.Instance.CurCommDeviceA != null)
			{
				if (CommunicationDeviceMgr.Instance.CurCommDeviceA is CommunicationDevice communicationDevice)
				{
					if (GatewaySdkManager.Instance.GW_UpdateModule(communicationDevice.nNodeID, DeviceName) != 0)
					{
						HikMessageBox.Show(AppLocalizationService.GetLang("Lang_NameError"), MessageButtons.Normal, MessageIcons.Error);
						return;
					}
					string displayNameA = communicationDevice.DisplayNameA;
					communicationDevice.Name = DeviceName;
					communicationDevice.OnPropertyChanged("DisplayNameA");
					communicationDevice.OnPropertyChanged("DisplayName");
					CommunicationDeviceMgr.Instance.UpdateEventBindAddress(communicationDevice.nNodeID, 0, communicationDevice.Name);
					CommunicationDeviceMgr.Instance.UpdataHeartBind(displayNameA, isDelete: false, communicationDevice.DisplayNameA, null, hasAddress: true);
				}
				else
				{
					object curCommDeviceA = CommunicationDeviceMgr.Instance.CurCommDeviceA;
					CommunicationAddress address = curCommDeviceA as CommunicationAddress;
					if (address != null)
					{
						if (GatewaySdkManager.Instance.GW_SetModuleParam((address.Parent as CommunicationDevice).nNodeID, "AddressName", DeviceName, address.nNodeID) != 0)
						{
							HikMessageBox.Show(AppLocalizationService.GetLang("Lang_NameError"), MessageButtons.Normal, MessageIcons.Error);
							return;
						}
						string displayName = address.DisplayName;
						address.Name = DeviceName;
						address.OnPropertyChanged("DisplayName");
						if ((address.Parent as CommunicationDevice).style == CommunicationDevice.AddressStyle.LIST_STYLE)
						{
							AddressObject addressObject = (address.Parent as CommunicationDevice).AddressParams.FirstOrDefault((AddressObject p) => p.nNodeID == address.nNodeID);
							if (addressObject != null)
							{
								addressObject.NameA = address.DisplayName;
							}
						}
						CommunicationDeviceMgr.Instance.UpdateEventBindAddress((address.Parent as CommunicationDevice).nNodeID, address.nNodeID, address.Name);
						CommunicationDeviceMgr.Instance.UpdataHeartBind(displayName, isDelete: false, address.DisplayNameA, (address.Parent as CommunicationDevice).DisplayName);
					}
				}
			}
			window.Close();
		}
	}

	public void ConfirmCancelExecute(object obj)
	{
		if (obj != null && obj is Window window)
		{
			DeviceName = oldName;
			window.Close();
		}
	}
}
