using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.GateWay.Data.Common;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.SourceCommon.GateWay.CommonLib;
using SunEyeVision.SourceCommon.Mvvm.Commands;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class DeviceSelector : NotifyPropertyChangedBaseNode
{
	public string none = AppLocalizationService.GetLang("无");

	public string CurValue = "";

	private CommunicationDevice curDevice;

	private CommunicationAddress curAddress;

	private bool isDropDownOpen;

	private HeartParams heartObject;

	private bool ReadOnly = true;

	private ICommand _DropDownCommand;

	private DelegateCommand<ObjectEventArgs> _ClickCommand;

	public string CurValueA
	{
		get
		{
			return CurValue;
		}
		set
		{
			if (CurValue != value)
			{
				if (SetBind(CurrHeartObject.CurDeviceID, CurrHeartObject.CurAddressId) == 0)
				{
					CurrHeartObject.DeleteRelation(CurValueA);
					CurValue = value;
					CurrHeartObject.AddRelation(value);
				}
				ResetContent();
				CurValue = value;
			}
			OnPropertyChanged("CurValueA");
		}
	}

	public CommunicationDevice CurDevice
	{
		get
		{
			return curDevice;
		}
		set
		{
			if (curDevice != value)
			{
				curDevice = value;
				OnPropertyChanged("CurDevice");
			}
		}
	}

	public CommunicationAddress CurAddress
	{
		get
		{
			return curAddress;
		}
		set
		{
			if (curAddress != value)
			{
				curAddress = value;
				OnPropertyChanged("CurAddress");
			}
		}
	}

	public bool IsDropDownOpen
	{
		get
		{
			return isDropDownOpen;
		}
		set
		{
			if (isDropDownOpen != value)
			{
				isDropDownOpen = value;
				OnPropertyChanged("IsDropDownOpen");
			}
		}
	}

	public HeartParams CurrHeartObject
	{
		get
		{
			if (heartObject == null)
			{
				heartObject = GetParentNode<HeartParams>();
			}
			return heartObject;
		}
	}

	public bool ReadOnlyA
	{
		get
		{
			return ReadOnly;
		}
		set
		{
			ReadOnly = value;
			OnPropertyChanged("ReadOnlyA");
		}
	}

	public object EnumEntrysA
	{
		get
		{
			List<object> list = new List<object>();
			if (CurrHeartObject != null)
			{
				foreach (object item in CommunicationDeviceMgr.Instance.ItemsA)
				{
					if (!(item is CommunicationDevice { ComunicateType: not ComunicateType.Controller } communicationDevice))
					{
						continue;
					}
					bool flag = true;
					CommunicationDevice communicationDevice2 = new CommunicationDevice();
					communicationDevice2.nNodeID = communicationDevice.nNodeID;
					communicationDevice2.Name = communicationDevice.Name;
					communicationDevice2.ModuleName = communicationDevice.ModuleName;
					if (communicationDevice.EnumEntrysA.Count > 0 && HeartBeatMgr.Instance.OnlyInt(communicationDevice2.ModuleName))
					{
						foreach (CommunicationAddress item2 in communicationDevice.EnumEntrysA)
						{
							if (!HeartBeatMgr.BindDeviceItems.Contains(item2.DisplayNameB))
							{
								communicationDevice2.EnumEntrysA.Add(item2);
							}
						}
					}
					if (HeartBeatMgr.Instance.OnlyInt(communicationDevice2.ModuleName) && communicationDevice2.EnumEntrysA.Count == 0)
					{
						flag = false;
					}
					if (!HeartBeatMgr.BindDeviceItems.Contains(communicationDevice2.DisplayNameA) & flag)
					{
						list.Add(communicationDevice2);
					}
				}
			}
			return list;
		}
	}

	public ICommand DropDownCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			ICommand command = _DropDownCommand;
			if (command == null)
			{
				DelegateCommand val = new DelegateCommand((Action)DropDownCommandCmdExecute);
				ICommand command2 = (ICommand)val;
				_DropDownCommand = (ICommand)val;
				command = command2;
			}
			return command;
		}
	}

	public ICommand ClickCommand => (ICommand)(_ClickCommand ?? (_ClickCommand = new DelegateCommand<ObjectEventArgs>((Action<ObjectEventArgs>)ClickCommandCmdExecute)));

	public int SetBind(int deviceId, int addressId)
	{
		int num = 0;
		try
		{
			num = CurrHeartObject.SetSingleHeartParam("SelectDeviceID", deviceId.ToString());
			num = CurrHeartObject.SetSingleHeartParam("SelectAddressID", addressId.ToString());
			if (num == 0)
			{
				if (deviceId > 0)
				{
					object obj = CommunicationDeviceMgr.Instance.ItemsA.FirstOrDefault((object p) => (p as CommunicationDevice).nNodeID == deviceId);
					CurDevice = obj as CommunicationDevice;
					if (addressId > 0)
					{
						CurAddress = CurDevice.EnumEntrysA.FirstOrDefault((CommunicationAddress p) => p.nNodeID == addressId);
					}
					else
					{
						CurAddress = null;
					}
				}
				else
				{
					CurDevice = null;
					CurAddress = null;
				}
			}
			else
			{
				CurValueA = "";
				CurDevice = null;
				CurAddress = null;
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("SetBind is exception," + ex.ToString());
			num = -1;
			throw ex;
		}
		return num;
	}

	public void ResetContent()
	{
		if (CurDevice != null && HeartBeatMgr.Instance.OnlyInt(CurDevice.ModuleName))
		{
			if (CurrHeartObject.HeartTypeA == AppLocalizationService.GetLang("SingleData"))
			{
				if (!CurrHeartObject.IsNumber(CurrHeartObject.HeartStrValue.CurValueA))
				{
					CurrHeartObject.HeartStrValue.CurValueA = "0";
				}
			}
			else if (CurrHeartObject.HeartTypeA == AppLocalizationService.GetLang("MultiData") && (!CurrHeartObject.IsNumber(CurrHeartObject.HeartStrValueA.CurValueA) || !CurrHeartObject.IsNumber(CurrHeartObject.HeartStrValueB.CurValueA)))
			{
				CurrHeartObject.HeartStrValueA.CurValueA = "0";
				CurrHeartObject.HeartStrValueB.CurValueA = "1";
			}
		}
		else if (CurDevice != null && !HeartBeatMgr.Instance.OnlyInt(CurDevice.ModuleName))
		{
			CurrHeartObject.HeartStrValue.CurValueA = "HeartBeat0";
			CurrHeartObject.HeartStrValueA.CurValueA = "HeartBeat0";
			CurrHeartObject.HeartStrValueB.CurValueA = "HeartBeat1";
		}
	}

	private void DropDownCommandCmdExecute()
	{
		OnPropertyChanged("EnumEntrysA");
	}

	private void ClickCommandCmdExecute(ObjectEventArgs e)
	{
		if (e.Param is CommunicationDevice communicationDevice)
		{
			CurrHeartObject.CurDeviceID = communicationDevice.nNodeID;
			CurValueA = communicationDevice.DisplayNameA;
		}
		else if (e.Param is CommunicationAddress communicationAddress)
		{
			CurrHeartObject.CurDeviceID = (communicationAddress.Parent as CommunicationDevice).nNodeID;
			CurrHeartObject.CurAddressId = communicationAddress.nNodeID;
			CurValueA = communicationAddress.DisplayNameB;
		}
		else if (e.Param is HeartParams heartParams)
		{
			CurrHeartObject.CurDeviceID = -1;
			CurrHeartObject.CurAddressId = -1;
			CurValueA = heartParams.DisplayNameA;
		}
		IsDropDownOpen = false;
	}
}
