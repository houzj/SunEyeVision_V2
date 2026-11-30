using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class AddCommunicateAddress : NotifyPropertyChangedBaseNode
{
	private bool isClose = true;

	private string addressName = "Address";

	private int softElementAddress;

	private bool isAdd = true;

	private AlgorithmTabRoot deviceAddressAlgorithmTabItems;

	private DelegateCommand<object> _AddCommand;

	private DelegateCommand<object> _ModifyCommand;

	public int oldAddressP { get; set; } = -1;

	public int oldAddressNum { get; set; } = -1;

	public string AddressName
	{
		get
		{
			return addressName;
		}
		set
		{
			if (AddressID != -1)
			{
				CommunicationAddress communicationAddress = (CommunicationDeviceMgr.Instance.CurCommDeviceA as CommunicationDevice).EnumEntrysA.FirstOrDefault((CommunicationAddress p) => p.nNodeID == AddressID);
				if (value != communicationAddress.Name)
				{
					string displayName = communicationAddress.DisplayName;
					communicationAddress.Name = value;
					communicationAddress.OnPropertyChanged("DisplayName");
					if (GatewaySdkManager.Instance.GW_SetModuleParam((communicationAddress.Parent as CommunicationDevice).nNodeID, "AddressName", value, communicationAddress.nNodeID) == 0)
					{
						CommunicationDeviceMgr.Instance.UpdateEventBindAddress((communicationAddress.Parent as CommunicationDevice).nNodeID, communicationAddress.nNodeID, communicationAddress.Name);
						CommunicationDeviceMgr.Instance.UpdataHeartBind(displayName, isDelete: false, communicationAddress.DisplayNameA, (communicationAddress.Parent as CommunicationDevice).DisplayName);
						AddressObject addressObject = (CommunicationDeviceMgr.Instance.CurCommDeviceA as CommunicationDevice).AddressParams.FirstOrDefault((AddressObject p) => p.nNodeID == AddressID);
						if (addressObject != null)
						{
							addressObject.NameA = communicationAddress.DisplayName;
						}
					}
				}
			}
			addressName = value;
			OnPropertyChanged("AddressName");
		}
	}

	public int SoftElementAddress
	{
		get
		{
			return softElementAddress;
		}
		set
		{
			if (softElementAddress != value)
			{
				softElementAddress = value;
				OnPropertyChanged("SoftElementAddress");
			}
		}
	}

	public bool IsAdd
	{
		get
		{
			return isAdd;
		}
		set
		{
			if (isAdd != value)
			{
				isAdd = value;
				if (IsModify != !value)
				{
					IsModify = !value;
				}
				OnPropertyChanged("IsAdd");
			}
		}
	}

	public bool IsModify { get; set; }

	public int AddressID { get; set; } = -1;

	public AlgorithmTabRoot DeviceAddressAlgorithmTabItems
	{
		get
		{
			return deviceAddressAlgorithmTabItems;
		}
		set
		{
			deviceAddressAlgorithmTabItems = value;
			OnPropertyChanged("DeviceAddressAlgorithmTabItems");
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

	public ICommand ModifyCommand
	{
		get
		{
			if (_ModifyCommand == null)
			{
				_ModifyCommand = new DelegateCommand<object>((Action<object>)ModifyCmdExecute);
			}
			return (ICommand)_ModifyCommand;
		}
	}

	public bool SetSoftElementAddress()
	{
		Category category = (Category)((DeviceAddressAlgorithmTabItems.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_Com Param" || (x as Category).NameA == "通信参数"));
		if (category == null)
		{
			return false;
		}
		foreach (object item in category.ItemsA)
		{
			if (!(item is NameValueItem nameValueItem))
			{
				continue;
			}
			if (nameValueItem.Name == "SoftElementAddress")
			{
				if (SoftElementAddress > 65535)
				{
					return false;
				}
				(nameValueItem as Integer).CurValueA = SoftElementAddress;
				return true;
			}
			if (nameValueItem.Name == "RegisterAddress")
			{
				if (SoftElementAddress > 65535)
				{
					return false;
				}
				(nameValueItem as Integer).CurValueA = SoftElementAddress;
				return true;
			}
		}
		return false;
	}

	public int GetSoftElementAddress()
	{
		Category category = (Category)((DeviceAddressAlgorithmTabItems.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_Com Param" || (x as Category).NameA == "通信参数"));
		if (category == null)
		{
			return -1;
		}
		foreach (object item in category.ItemsA)
		{
			if (item is NameValueItem nameValueItem)
			{
				if (nameValueItem.Name == "SoftElementAddress")
				{
					return (nameValueItem as Integer).CurValueA;
				}
				if (nameValueItem.Name == "RegisterAddress")
				{
					return (nameValueItem as Integer).CurValueA;
				}
			}
		}
		(CommunicationDeviceMgr.Instance.CurCommDeviceA as CommunicationDevice).style = CommunicationDevice.AddressStyle.LIST_STYLE;
		return -1;
	}

	public int GetSoftElementNum()
	{
		Category category = (Category)((DeviceAddressAlgorithmTabItems.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_Com Param" || (x as Category).NameA == "通信参数"));
		if (category == null)
		{
			return -1;
		}
		foreach (object item in category.ItemsA)
		{
			if (item is NameValueItem nameValueItem)
			{
				if (nameValueItem.Name == "SoftElementNum")
				{
					return (nameValueItem as Integer).CurValueA;
				}
				if (nameValueItem.Name == "RegisterNum")
				{
					return (nameValueItem as Integer).CurValueA;
				}
				if (nameValueItem.Name == "DataLen")
				{
					return (nameValueItem as Integer).CurValueA;
				}
			}
		}
		(CommunicationDeviceMgr.Instance.CurCommDeviceA as CommunicationDevice).style = CommunicationDevice.AddressStyle.LIST_STYLE;
		return 5;
	}

	public int SetSoftElementNum(int value)
	{
		Category category = (Category)((DeviceAddressAlgorithmTabItems.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_Com Param" || (x as Category).NameA == "通信参数"));
		if (category == null)
		{
			return -1;
		}
		foreach (object item in category.ItemsA)
		{
			if (!(item is NameValueItem nameValueItem))
			{
				continue;
			}
			if (nameValueItem.Name == "SoftElementNum")
			{
				if (value <= 0)
				{
					return -1;
				}
				(nameValueItem as Integer).CurValueA = value;
				return 0;
			}
			if (nameValueItem.Name == "RegisterNum")
			{
				if (value <= 0)
				{
					return -1;
				}
				(nameValueItem as Integer).CurValueA = value;
				return 0;
			}
		}
		return 0;
	}

	public void GetValue(int moduleId, int addrssId)
	{
		Category category = (Category)((DeviceAddressAlgorithmTabItems.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_Com Param" || (x as Category).NameA == "通信参数"));
		if (category == null)
		{
			return;
		}
		foreach (object item in category.ItemsA)
		{
			if (item is NameValueItem { AccessMode: not "O" } nameValueItem)
			{
				string paramValue = "";
				GatewaySdkManager.Instance.GW_GetModuleParam(moduleId, nameValueItem.Name, ref paramValue, addrssId);
				nameValueItem.Value = paramValue;
			}
		}
	}

	private void AddCmdExecute(object obj)
	{
		if (string.IsNullOrEmpty(AddressName))
		{
			HikMessageBox.Show("In_NonameEmpty", MessageButtons.Normal, MessageIcons.Error);
		}
		else if (Encoding.UTF8.GetByteCount(AddressName) >= 128)
		{
			HikMessageBox.Show("Lang_NameLong", MessageButtons.Normal, MessageIcons.Error);
		}
		else
		{
			if (obj == null || !(obj is Window window) || CommunicationDeviceMgr.Instance.CurCommDeviceA == null)
			{
				return;
			}
			AddressInfo info = new AddressInfo
			{
				AddressNum = GetSoftElementNum(),
				AddressName = AddressName
			};
			int num = (CommunicationDeviceMgr.Instance.CurCommDeviceA as CommunicationDevice).CheckGridVisible(info, GetSoftElementNum(), GetSoftElementAddress());
			switch (num)
			{
			case 0:
			{
				CommunicationAddress communicationAddress = new CommunicationAddress
				{
					Name = AddressName,
					AlgorithmItems = DeviceAddressAlgorithmTabItems,
					IsAddAddress = false,
					SoftElementNum = GetSoftElementNum()
				};
				if ((CommunicationDeviceMgr.Instance.CurCommDeviceA as CommunicationDevice).AddAddress(communicationAddress, GetSoftElementNum(), GetSoftElementAddress()) == 0)
				{
					window.Close();
				}
				return;
			}
			case 1:
				HikMessageBox.Show(AppLocalizationService.GetLang("Lang_AddressConflict"), MessageButtons.Normal, MessageIcons.Error);
				break;
			}
			if (num == 2)
			{
				HikMessageBox.Show(AppLocalizationService.GetLang("Lang_AddressError"), MessageButtons.Normal, MessageIcons.Error);
			}
		}
	}

	private void ModifyCmdExecute(object obj)
	{
		if (obj == null || !(obj is Window window) || CommunicationDeviceMgr.Instance.CurCommDeviceA == null || AddressID == -1)
		{
			return;
		}
		int softAddress = GetSoftElementAddress();
		if ((CommunicationDeviceMgr.Instance.CurCommDeviceA as CommunicationDevice).ModifyAddressInfo(AddressID, GetSoftElementNum(), softAddress, oldAddressNum, oldAddressP))
		{
			if (isClose)
			{
				IsModify = false;
				window.Close();
			}
		}
		else
		{
			SetSoftElementNum(oldAddressNum);
			SoftElementAddress = oldAddressP;
			SetSoftElementAddress();
		}
	}

	public void Close(object obj)
	{
		UnSubcribeAssociationAdr();
		if (IsModify)
		{
			isClose = false;
			ModifyCmdExecute(obj);
		}
	}

	public void UnSubcribeAssociationAdr()
	{
		if (DeviceAddressAlgorithmTabItems == null)
		{
			return;
		}
		Category category = (Category)((DeviceAddressAlgorithmTabItems.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_Com Param"));
		if (category != null)
		{
			object obj = category.ItemsA.FirstOrDefault((object p) => p is NameValueItem && (p as NameValueItem).Name == "AssociatedAddress");
			if (obj != null && obj is EnumEntryAdr enumEntryAdr)
			{
				enumEntryAdr.OnValueChanged -= CommunicationDeviceMgr.Instance.AssociatedList_OnValueChanged;
			}
			object obj2 = category.ItemsA.FirstOrDefault((object p) => p is NameValueItem && (p as NameValueItem).Name == "PollEnable");
			if (obj2 != null && obj2 is GateWay.XmlParser.ParamTab.Boolean boolean)
			{
				boolean.OnValueChanged -= CommunicationDeviceMgr.Instance.PollStatus_OnValueChanged;
			}
		}
	}
}
