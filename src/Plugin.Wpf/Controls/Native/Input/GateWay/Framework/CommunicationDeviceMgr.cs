using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml.Serialization;
using SunEyeVision.SourceCommon.GateWay.BaseXml;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;
using SunEyeVision.SourceCommon.GateWay.CommonLib;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;

using SunEyeVision.SourceCommon.VMUtility.SingleInstance;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class CommunicationDeviceMgr : GwModule
{
	public enum PollStatus
	{
		RW,
		Poll,
		Associated
	}

	public enum AssociateDicType
	{
		AddAdr,
		DeleteAdr,
		PollChange,
		AssociateChange
	}

	public static bool IsShowMsg;

	public static bool IsVM;

	public static bool IsRemoteMode;

	public bool IsGetParamComplete;

	internal static readonly object lockObj;

	private static readonly CommunicationDeviceMgr instance;

	private const int MAX_DEVICE_COUNT = 990;

	public const int RECV_MAX = 8192;

	public const int RECV_MAX_PACK = 200;

	public const int PORT_MAX = 65535;

	private ObservableCollection<object> Items = new ObservableCollection<object>();

	private object CurCommDevice;

	private bool moveDownEnable;

	private bool moveUpEnable;

	private string isSendButtonVisiable = "Collapsed";

	private string isReceiveButtonVisiable = "Visible";

	private string strNoChoice = AppLocalizationService.GetLang("Lang_PlzChoose");

	public string strDllName = CurrentPathHelper.Instance.GetCurrentPath();

	private bool isHexShow;

	private bool isHexSend;

	private ObservableCollection<object> _deviceList;

	private ObservableCollection<object> _controllerList;

	private Visibility controllerVisiable;

	private string _sendText = "TestData";

	private string selectSerialType = "485";

	private DelegateCommand moveUpCommand;

	private DelegateCommand moveDownCommand;

	private DelegateCommand<object> _AddCommand;

	private DelegateCommand _AddAddressCommand;

	private DelegateCommand _ModifyDeviceCommand;

	private DelegateCommand _deleteDeviceCommand;

	private DelegateCommand<object> _selectedChangedCommand;

	private DelegateCommand<object> _clearCommand;

	private DelegateCommand<object> _tabChangedCommand;

	private DelegateCommand _sendDataCommand;

	private bool isDoChecked = true;

	public static CommunicationDeviceMgr Instance => instance;

	public string IsSendButtonVisiable
	{
		get
		{
			return isSendButtonVisiable;
		}
		set
		{
			if (isSendButtonVisiable == null)
			{
				isSendButtonVisiable = value;
			}
			if (value != isSendButtonVisiable)
			{
				isSendButtonVisiable = value;
				OnPropertyChanged("IsSendButtonVisiable");
			}
		}
	}

	public string IsReceiveButtonVisiable
	{
		get
		{
			return isReceiveButtonVisiable;
		}
		set
		{
			if (isReceiveButtonVisiable == null)
			{
				isReceiveButtonVisiable = value;
			}
			if (value != isReceiveButtonVisiable)
			{
				isReceiveButtonVisiable = value;
				OnPropertyChanged("IsReceiveButtonVisiable");
			}
		}
	}

	public int MaxDevCount => 990;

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

	public bool IsHexSend
	{
		get
		{
			return isHexSend;
		}
		set
		{
			if (isHexSend != value)
			{
				isHexSend = value;
				OnPropertyChanged("IsHexSend");
				UpdateSendText(isHexSend);
			}
		}
	}

	public ObservableCollection<object> ItemsA
	{
		get
		{
			return Items;
		}
		set
		{
			Items = value;
			OnPropertyChanged("ItemsA");
		}
	}

	public ObservableCollection<object> DeviceList
	{
		get
		{
			return _deviceList;
		}
		set
		{
			SetProperty(ref _deviceList, value, "DeviceList");
		}
	}

	public ObservableCollection<object> ControllerList
	{
		get
		{
			return _controllerList;
		}
		set
		{
			SetProperty(ref _controllerList, value, "ControllerList");
		}
	}

	public Visibility ControllerVisiable
	{
		get
		{
			return controllerVisiable;
		}
		set
		{
			if (controllerVisiable != value)
			{
				controllerVisiable = value;
				OnPropertyChanged("ControllerVisiable");
			}
		}
	}

	public object CurCommDeviceA
	{
		get
		{
			return CurCommDevice;
		}
		set
		{
			SetProperty(ref CurCommDevice, value, "CurCommDeviceA");
		}
	}

	public bool MoveUpEnable
	{
		get
		{
			return moveUpEnable;
		}
		set
		{
			if (value != moveUpEnable)
			{
				moveUpEnable = value;
			}
		}
	}

	public bool MoveDownEnable
	{
		get
		{
			return moveDownEnable;
		}
		set
		{
			if (value != moveDownEnable)
			{
				moveDownEnable = value;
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

	public bool IsShowSerialType => IsRemoteMode;

	public List<string> SerialTyps => new List<string> { "485", "232", "422" };

	public string SelectSerialType
	{
		get
		{
			return selectSerialType;
		}
		set
		{
			if (selectSerialType != value && GatewaySdkManager.Instance.GW_SetSvcSerialMode(value) == 0)
			{
				selectSerialType = value;
			}
			OnPropertyChanged("SelectSerialType");
		}
	}

	public ICommand MoveUpCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = moveUpCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)MoveUpCommandExecute);
				DelegateCommand val3 = val2;
				moveUpCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	public ICommand MoveDownCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = moveDownCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)MoveDownCommandExecute);
				DelegateCommand val3 = val2;
				moveDownCommand = val2;
				val = val3;
			}
			return (ICommand)val;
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

	public ICommand AddAddressCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (_AddAddressCommand == null)
			{
				_AddAddressCommand = new DelegateCommand((Action)AddAddressCmdExecute);
			}
			return (ICommand)_AddAddressCommand;
		}
	}

	public ICommand ModifyDeviceCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (_ModifyDeviceCommand == null)
			{
				_ModifyDeviceCommand = new DelegateCommand((Action)ModifyDeviceCmdExecute);
			}
			return (ICommand)_ModifyDeviceCommand;
		}
	}

	public ICommand DeleteDeviceCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (_deleteDeviceCommand == null)
			{
				_deleteDeviceCommand = new DelegateCommand((Action)DeleteDeviceCmdExecute);
			}
			return (ICommand)_deleteDeviceCommand;
		}
	}

	public ICommand SelectedChangedCommand
	{
		get
		{
			if (_selectedChangedCommand == null)
			{
				_selectedChangedCommand = new DelegateCommand<object>((Action<object>)SelectChangedExecute);
			}
			return (ICommand)_selectedChangedCommand;
		}
	}

	public ICommand ClearCommand => (ICommand)(_clearCommand ?? (_clearCommand = new DelegateCommand<object>((Action<object>)ClearCmdExecute)));

	public ICommand TabChangedCommand => (ICommand)(_tabChangedCommand ?? (_tabChangedCommand = new DelegateCommand<object>((Action<object>)TabChangedExecute)));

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

	public event UpdateCommDeviceDelegate UpdateCommDeviceDlg;

	public event Action<bool> OnLoading;

	static CommunicationDeviceMgr()
	{
		IsShowMsg = false;
		IsVM = false;
		IsRemoteMode = false;
		lockObj = new object();
		instance = new CommunicationDeviceMgr();
	}

	public CommunicationDeviceMgr()
	{
		DeviceList = new ObservableCollection<object>();
		ControllerList = new ObservableCollection<object>();
		GatewaySdkManager.Instance.DeviceReceiveDataEevnt += DeviceReceiveDataExecute;
		ItemsA.CollectionChanged += ItemsA_CollectionChanged;
	}

	private void ItemsA_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		IList newItems = e.NewItems;
		if (newItems != null && newItems[0] is CommunicationDevice communicationDevice && e.Action == NotifyCollectionChangedAction.Add)
		{
			if (communicationDevice.ComunicateType == ComunicateType.Device)
			{
				DeviceList.Add(communicationDevice);
			}
			else if (communicationDevice.ComunicateType == ComunicateType.Controller)
			{
				ControllerList.Add(communicationDevice);
			}
		}
		IList oldItems = e.OldItems;
		if (oldItems != null && oldItems[0] is CommunicationDevice communicationDevice2 && e.Action == NotifyCollectionChangedAction.Remove)
		{
			if (communicationDevice2.ComunicateType == ComunicateType.Device)
			{
				DeviceList.Remove(communicationDevice2);
			}
			else if (communicationDevice2.ComunicateType == ComunicateType.Controller)
			{
				ControllerList.Remove(communicationDevice2);
			}
		}
		if (e.Action == NotifyCollectionChangedAction.Reset)
		{
			DeviceList.Clear();
			ControllerList.Clear();
		}
	}

	public void ShowLoading()
	{
		OnLoading?.Invoke(obj: true);
	}

	public void CloseLoading()
	{
		OnLoading?.Invoke(obj: false);
	}

	public void MoveUpCommandExecute()
	{
	}

	public void MoveDownCommandExecute()
	{
	}

	private void SetIsSelectedOfItemsA()
	{
		foreach (object item in ItemsA)
		{
			if (item is CommunicationDevice communicationDevice)
			{
				communicationDevice.IsSelected = false;
			}
			else if (item is CommunicationAddress communicationAddress)
			{
				communicationAddress.IsSelected = false;
			}
		}
	}

	private void AddCmdExecute(object type)
	{
		if (Items.Count >= MaxDevCount)
		{
			HikMessageBox.Show(AppLocalizationService.GetLang("最多添加") + " :" + MaxDevCount, MessageButtons.Normal, MessageIcons.Warning);
			return;
		}
		int count = ItemsA.Count;
		AddComunicateDevice addComunicateDevice = new AddComunicateDevice();
		addComunicateDevice.Type = (ComunicateType)type;
		WindowManager.ShowDialog("AddCommunicationDeviceDlg", addComunicateDevice);
		int count2 = ItemsA.Count;
		if (ItemsA.Count > 0 && count != count2)
		{
			SetIsSelectedOfItemsA();
			CurCommDeviceA = ItemsA[ItemsA.Count - 1];
			(CurCommDeviceA as CommunicationDevice).IsSelected = true;
		}
	}

	public int AddCommunicateDevice(CommunicationDevice device)
	{
		uint nModuleID = 0u;
		int num = GatewaySdkManager.Instance.GW_AddModule(device.ModuleName, device.Name, ref nModuleID);
		if (num == 0)
		{
			device.nNodeID = (int)nModuleID;
			Instance.ItemsA.Add(device);
			device.Index = Instance.ItemsA.Count - 1;
			CurCommDeviceA = device;
			Instance.UpdateEventBindAddress(device.nNodeID, 0, null, CommDeviceOperate.AddDevice);
			if (device.ComunicateType == ComunicateType.Controller)
			{
				device.AlgorithmItems.GetInitameValueItems();
			}
			else
			{
				device.AlgorithmItems.InitItemsValueUnit();
			}
			string paramValue = "";
			if (GatewaySdkManager.Instance.GW_GetModuleParam(device.nNodeID, "ConnectState", ref paramValue) == 0)
			{
				device.IsConnected = paramValue.ToLower() == "true";
			}
		}
		return num;
	}

	private void AddAddressCmdExecute()
	{
		if (CurCommDeviceA == null)
		{
			return;
		}
		if ((CurCommDeviceA as CommunicationDevice).EnumEntrysA.Count >= MaxDevCount)
		{
			HikMessageBox.Show(AppLocalizationService.GetLang("最多添加") + " :" + MaxDevCount, MessageButtons.Normal, MessageIcons.Warning);
			return;
		}
		AddCommunicateAddress addCommunicateAddress = new AddCommunicateAddress();
		string moduleName = (CurCommDeviceA as CommunicationDevice).ModuleName;
		string path = strDllName + "\\Module\\" + moduleName + "\\" + moduleName + "AddressAlgorithmTab.xml";
		if (!File.Exists(path))
		{
			path = strDllName + "\\GateWay\\Module\\" + moduleName + "\\" + moduleName + "AddressAlgorithmTab.xml";
			if (!File.Exists(path))
			{
				return;
			}
		}
		addCommunicateAddress.AddressName = "Address";
		addCommunicateAddress.DeviceAddressAlgorithmTabItems = AlgorithmTabRoot.GetInstance(path);
		WindowManager.ShowDialog("AddCommunicationAddressDlg", addCommunicateAddress);
	}

	internal void SetAddressEvent(AlgorithmTabRoot root)
	{
		if (root == null || CurCommDevice == null)
		{
			return;
		}
		object curCommDevice = CurCommDevice;
		CommunicationDevice device = curCommDevice as CommunicationDevice;
		if (device == null)
		{
			return;
		}
		Category category = (Category)((root.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_Com Param"));
		if (category == null)
		{
			return;
		}
		object obj = category.ItemsA.FirstOrDefault((object p) => p is NameValueItem && (p as NameValueItem).Name == "AssociatedAddress");
		List<NameValueItem> addressAssociateAddressRule = CommunicationAddress.GetAssociateAddressRule(root);
		if (obj != null)
		{
			EnumEntryAdr adr = obj as EnumEntryAdr;
			if (adr != null)
			{
				List<NameValueItem> list = addressAssociateAddressRule;
				if (list != null && Enumerable.Count(list) > 0)
				{
					foreach (NameValueItem item in addressAssociateAddressRule)
					{
						item.OnCurValueChanged += (object sender, EventArgs e) =>
						{
							device.UpdateRecoverAssociatedAdr(root, adr, addressAssociateAddressRule);
						};
					}
				}
				adr.EnumEntrysA = device.GetCurrentAddress(0, addressAssociateAddressRule);
				adr.OnValueChanged -= AssociatedList_OnValueChanged;
				adr.OnValueChanged += AssociatedList_OnValueChanged;
			}
		}
		object obj2 = category.ItemsA.FirstOrDefault((object p) => p is NameValueItem && (p as NameValueItem).Name == "PollEnable");
		if (obj2 != null && obj2 is GateWay.XmlParser.ParamTab.Boolean boolean)
		{
			boolean.OnValueChanged -= PollStatus_OnValueChanged;
			boolean.OnValueChanged += PollStatus_OnValueChanged;
		}
	}

	public void AssociatedList_OnValueChanged(int value, int oldVlue, BaseNode node)
	{
		if (CurCommDevice == null || !(CurCommDevice is CommunicationDevice) || node == null || !(node is Category { ItemsA: var itemsA } category))
		{
			return;
		}
		object obj = itemsA.FirstOrDefault((object p) => p is NameValueItem && (p as NameValueItem).Name == "PollEnable");
		if (obj != null && obj is GateWay.XmlParser.ParamTab.Boolean boolean)
		{
			boolean.CustomVisibleA = value == 0;
			boolean.CurValueA = false;
		}
		if (category.GetTopBaseNode() is AlgorithmTabRoot { Owner: not null, Owner: CommunicationAddress owner })
		{
			string paramValue = "";
			GatewaySdkManager.Instance.GW_GetModuleParam((owner.Parent as CommunicationDevice).nNodeID, "AssociatedAddress", ref paramValue, owner.nNodeID);
			int result = -1;
			if (int.TryParse(paramValue, out result) && result >= 0)
			{
				UpdateAssociationDic(result, oldVlue, owner.nNodeID, AssociateDicType.AssociateChange);
			}
		}
	}

	public void PollStatus_OnValueChanged(bool value, BaseNode node)
	{
		if (CurCommDevice != null && CurCommDevice is CommunicationDevice && node != null && node is Category category && category.GetTopBaseNode() is AlgorithmTabRoot { Owner: not null, Owner: CommunicationAddress owner })
		{
			string paramValue = "";
			if (GatewaySdkManager.Instance.GW_GetModuleParam((owner.Parent as CommunicationDevice).nNodeID, "PollEnable", ref paramValue, owner.nNodeID) == 0)
			{
				int keyId = ((paramValue.ToLower() == "true") ? 1 : 0);
				UpdateAssociationDic(keyId, 0, owner.nNodeID, AssociateDicType.PollChange);
			}
		}
	}

	private void ModifyDeviceCmdExecute()
	{
		if (CurCommDeviceA != null)
		{
			ModifyCommunicateDevice modifyCommunicateDevice = new ModifyCommunicateDevice();
			string deviceName = "";
			if (CurCommDeviceA is CommunicationDevice communicationDevice)
			{
				deviceName = communicationDevice.Name;
			}
			else if (CurCommDeviceA is CommunicationAddress communicationAddress)
			{
				deviceName = communicationAddress.Name;
			}
			modifyCommunicateDevice.DeviceName = deviceName;
			WindowManager.ShowDialog("ModifyCommunicationDeviceDlg", modifyCommunicateDevice);
		}
	}

	private void DeleteDeviceCmdExecute()
	{
		if (CurCommDeviceA == null)
		{
			return;
		}
		if (CurCommDeviceA is CommunicationDevice communicationDevice)
		{
			_ = communicationDevice.NodeID;
			int index = communicationDevice.Index;
			if (RemoveDevice() != 0)
			{
				HikMessageBox.Show("Lang_InfoTips", "Lang_DeleteFail", MessageButtons.Normal, MessageIcons.Error);
				return;
			}
			if (ItemsA.Count > 0)
			{
				SetIsSelectedOfItemsA();
				int index2 = ((ItemsA.Count > index) ? index : 0);
				CurCommDeviceA = ItemsA[index2];
				(CurCommDeviceA as CommunicationDevice).IsSelected = true;
			}
			Instance.UpdateEventBindAddress(communicationDevice.nNodeID, 0, null, CommDeviceOperate.DeleteDevice);
		}
		else if (CurCommDeviceA is CommunicationAddress communicationAddress)
		{
			_ = communicationAddress.Index;
			if ((communicationAddress.Parent as CommunicationDevice).RemoveAddress(communicationAddress.NodeID) != 0)
			{
				HikMessageBox.Show("Lang_InfoTips", "Lang_DeleteFail", MessageButtons.Normal, MessageIcons.Error);
			}
			else if (ItemsA.Count > 0)
			{
				CurCommDeviceA = ItemsA[0];
				SetIsSelectedOfItemsA();
				(CurCommDeviceA as CommunicationDevice).IsSelected = true;
			}
		}
	}

	private void SelectChangedExecute(object obj)
	{
		if (!(obj is CommunicationDevice { IsSelected: not false } communicationDevice))
		{
			return;
		}
		CurCommDeviceA = communicationDevice;
		foreach (CommunicationDevice item in ItemsA)
		{
			if (item != communicationDevice)
			{
				item.IsSelected = false;
			}
		}
	}

	private void ClearCmdExecute(object obj)
	{
		lock (lockObj)
		{
			if (obj == null)
			{
				return;
			}
			string text = obj.ToString();
			if (text == "receive")
			{
				if (instance.CurCommDeviceA != null)
				{
					if (instance.CurCommDeviceA is CommunicationDevice { ChszRecvRecord: var chszRecvRecord } communicationDevice)
					{
						chszRecvRecord?.Clear();
						communicationDevice.ChszRecvTime?.Clear();
						communicationDevice.RecvLen = 0;
						communicationDevice.RecvMsgRecord = "";
						communicationDevice.RecvMsgRecordLen = 0;
						communicationDevice.updataIndex = 0;
					}
					else if (instance.CurCommDeviceA is CommunicationAddress { ChszRecvRecord: var chszRecvRecord2 } communicationAddress)
					{
						chszRecvRecord2?.Clear();
						communicationAddress.ChszRecvTime?.Clear();
						communicationAddress.RecvMsgRecord = "";
						communicationAddress.RecvLen = 0;
						communicationAddress.RecvMsgRecordLen = 0;
						communicationAddress.updataIndex = 0;
					}
				}
			}
			else if (text == "send")
			{
				SendText = "";
			}
		}
	}

	public void TabChangedExecute(object obj)
	{
		if (obj != null)
		{
			if (((obj as TabControl).SelectedItem as TabItem).Name == "ReceiveTab")
			{
				IsSendButtonVisiable = "Collapsed";
				IsReceiveButtonVisiable = "Visible";
			}
			else if (((obj as TabControl).SelectedItem as TabItem).Name == "SendTab")
			{
				IsSendButtonVisiable = "Visible";
				IsReceiveButtonVisiable = "Collapsed";
			}
		}
	}

	public void SendCmdExecute()
	{
		if (instance.CurCommDeviceA == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(SendText))
		{
			HikMessageBox.Show("Lang_InfoTips", "Lang_PmNameEmpty", MessageButtons.Normal, MessageIcons.Error);
		}
		else if (isHexSend && !CommonTool.CheckHexStr(SendText))
		{
			HikMessageBox.Show("Lang_InfoTips", "Lang_StringHexErr", MessageButtons.Normal, MessageIcons.Error);
		}
		else if (instance.CurCommDeviceA is CommunicationDevice communicationDevice)
		{
			if (!communicationDevice.IsConnected)
			{
				HikMessageBox.Show("Lang_InfoTips", "Lang_OpenCommDev", MessageButtons.Normal, MessageIcons.Error);
			}
			else if (isHexSend)
			{
				byte[] tempBytes = CommonTool.HexStrToByte(SendText);
				GatewaySdkManager.Instance.GW_SendByteData(communicationDevice.nNodeID, tempBytes);
			}
			else
			{
				GatewaySdkManager.Instance.GW_SendData(communicationDevice.nNodeID, SendText);
			}
		}
		else if (instance.CurCommDeviceA is CommunicationAddress { Parent: CommunicationDevice parent } communicationAddress)
		{
			if (!parent.IsConnected)
			{
				HikMessageBox.Show("Lang_InfoTips", "Lang_OpenCommDev", MessageButtons.Normal, MessageIcons.Error);
			}
			else if (isHexSend)
			{
				byte[] tempBytes2 = CommonTool.HexStrToByte(SendText);
				GatewaySdkManager.Instance.GW_SendByteData(parent.nNodeID, tempBytes2, communicationAddress.nNodeID);
			}
			else
			{
				GatewaySdkManager.Instance.GW_SendData(parent.nNodeID, SendText, 2, 0, communicationAddress.nNodeID);
			}
		}
	}

	private void DeviceReceiveDataExecute(int nModuleId, int nAddressId, byte[] resultData)
	{
		if (nModuleId < 0 || resultData == null || !IsGetParamComplete)
		{
			return;
		}
		try
		{
			object obj = Instance.ItemsA.FirstOrDefault((object x) => (x as CommunicationDevice).nNodeID == nModuleId);
			if (obj == null)
			{
				return;
			}
			if (nAddressId > 0)
			{
				(obj as CommunicationDevice).EnumEntrysA.FirstOrDefault((CommunicationAddress x) => x.nNodeID == nAddressId)?.ShowRecvMsg(resultData);
			}
			else
			{
				(obj as CommunicationDevice).ShowRecvMsg(resultData);
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("DeviceReceiveDataExecute error:" + ex.ToString());
		}
	}

	public void UpdateMoveEnable()
	{
		if (instance != null && instance.CurCommDeviceA != null)
		{
			if (instance.CurCommDeviceA is CommunicationDevice)
			{
				if ((instance.CurCommDeviceA as CommunicationDevice).Index == instance.ItemsA.Count - 1)
				{
					instance.MoveDownEnable = false;
				}
				else
				{
					instance.MoveDownEnable = true;
				}
				if ((instance.CurCommDeviceA as CommunicationDevice).Index == 0)
				{
					instance.MoveUpEnable = false;
				}
				else
				{
					instance.MoveUpEnable = true;
				}
			}
			else if (instance.CurCommDeviceA is CommunicationAddress)
			{
				if ((instance.CurCommDeviceA as CommunicationAddress).Index == ((instance.CurCommDeviceA as CommunicationAddress).Parent as CommunicationDevice).CurAddressCount - 1)
				{
					instance.MoveDownEnable = false;
				}
				else
				{
					instance.MoveDownEnable = true;
				}
				if ((instance.CurCommDeviceA as CommunicationAddress).Index == 0)
				{
					instance.MoveUpEnable = false;
				}
				else
				{
					instance.MoveUpEnable = true;
				}
			}
		}
		OnPropertyChanged("MoveUpEnable");
		OnPropertyChanged("MoveDownEnable");
	}

	public void DisableMove()
	{
		instance.MoveUpEnable = false;
		instance.MoveDownEnable = false;
		OnPropertyChanged("MoveUpEnable");
		OnPropertyChanged("MoveDownEnable");
	}

	private int RemoveDevice()
	{
		if (CurCommDeviceA == null)
		{
			return 0;
		}
		if (GatewaySdkManager.Instance.GW_DeleteModule((CurCommDeviceA as CommunicationDevice).nNodeID) != 0)
		{
			return -1;
		}
		_ = (CurCommDeviceA as CommunicationDevice).EnumEntrysA.Count;
		Instance.UpdataHeartBind((instance.CurCommDeviceA as CommunicationDevice).DisplayNameA, isDelete: true, null, null, hasAddress: true);
		ItemsA.Remove(instance.CurCommDeviceA);
		for (int i = 0; i < ItemsA.Count; i++)
		{
			(ItemsA[i] as CommunicationDevice).Index = i;
		}
		if (ItemsA.Count == 0)
		{
			instance.CurCommDeviceA = null;
		}
		return 0;
	}

	private void UpdateSendText(bool bcheck)
	{
		if (bcheck)
		{
			if (isDoChecked)
			{
				string sendText = SendText;
				SendText = CommonTool.StrToHexStr(sendText);
			}
			return;
		}
		string sendText2 = SendText;
		if (!CommonTool.CheckHexStr(sendText2))
		{
			HikMessageBox.Show("Lang_InfoTips", "Lang_StringHexErr", MessageButtons.Normal, MessageIcons.Error);
			isDoChecked = false;
			IsHexSend = true;
			isDoChecked = true;
		}
		else
		{
			SendText = CommonTool.HexStrToStr(sendText2);
		}
	}

	private void UpdateShowText()
	{
		if (CurCommDeviceA is CommunicationDevice communicationDevice)
		{
			communicationDevice.ShowTypeChanged(IsHexShow);
		}
		else if (CurCommDeviceA is CommunicationAddress communicationAddress)
		{
			communicationAddress.ShowTypeChanged(IsHexShow);
		}
	}

	public void ExcuteConnect(int nModuleId, bool isConnect)
	{
		object obj = Instance.ItemsA.FirstOrDefault((object x) => (x as CommunicationDevice).nNodeID == nModuleId);
		if (obj != null && obj is CommunicationDevice communicationDevice)
		{
			communicationDevice.IsConnected = isConnect;
		}
	}

	public static bool IsExitByDeviceId(int nNodeID)
	{
		GatewaySdkDefine.GW_PF_MODULE_INFO[] ModuleInfoList = null;
		if (GatewaySdkManager.Instance.GetAllModules(ref ModuleInfoList) == 0 && ModuleInfoList != null && ModuleInfoList.Count() > 0)
		{
			GatewaySdkDefine.GW_PF_MODULE_INFO[] array = ModuleInfoList;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].nModuleID == nNodeID)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void LoadModule(GatewaySdkDefine.GW_PF_MODULE_INFO[] moduleInfoList)
	{
		AddModule(moduleInfoList);
		if (IsRemoteMode)
		{
			GetSerialMode();
		}
	}

	private void GetSerialMode()
	{
		string serialMode = "";
		if (GatewaySdkManager.Instance.GW_GetSvcSerialMode(ref serialMode) == 0)
		{
			LogHelper.objLog.Info("GetSerialMode mode:" + serialMode);
			selectSerialType = serialMode;
			OnPropertyChanged("SelectSerialType");
		}
	}

	public void AddModule(GatewaySdkDefine.GW_PF_MODULE_INFO[] moduleInfoList)
	{
		if (moduleInfoList == null || moduleInfoList.Length == 0)
		{
			return;
		}
		GatewaySdkDefine.PARAM_VALUE_INFO_LIST ModuleParamList = new GatewaySdkDefine.PARAM_VALUE_INFO_LIST
		{
			stModuleParam = new GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO[128]
		};
		for (int i = 0; i < moduleInfoList.Length; i++)
		{
			if (GatewaySdkManager.Instance.GW_GetAllModuleParam((uint)moduleInfoList[i].nModuleID, ref ModuleParamList) == 0)
			{
				string moduleName = StringUtil.UTF8GetString(moduleInfoList[i].pModuleName);
				string displayName = StringUtil.UTF8GetString(moduleInfoList[i].pModuleDisplayName);
				AddNewItems(moduleInfoList[i].nModuleID, moduleName, displayName, ModuleParamList);
			}
		}
		if (Instance.ItemsA.Count > 0)
		{
			CurCommDeviceA = Instance.ItemsA[0];
			SetIsSelectedOfItemsA();
			(CurCommDeviceA as CommunicationDevice).IsSelected = true;
		}
	}

	public void AddNewItems(int ModuleID, string moduleName, string displayName, GatewaySdkDefine.PARAM_VALUE_INFO_LIST paramList)
	{
		string moduleAlgoPath = GetModuleAlgoPath(moduleName, bIsAddress: false);
		if (string.IsNullOrEmpty(moduleAlgoPath))
		{
			HikMessageBox.Show("Lang_InfoTips", AppLocalizationService.GetLang("模块不存在"), MessageButtons.Normal, MessageIcons.Error);
			return;
		}
		bool flag = false;
		string path = strDllName + "\\Module\\" + moduleName + "\\" + moduleName + "AddressParam.xml";
		string path2 = strDllName + "\\GateWay\\Module\\" + moduleName + "\\" + moduleName + "AddressParam.xml";
		flag = File.Exists(path) || File.Exists(path2);
		GatewaySdkDefine.ADDRESS_INFO[] AddressInfoList = null;
		if (flag && GatewaySdkManager.Instance.GetAllAddressInfo(ModuleID, ref AddressInfoList) != 0)
		{
			AddressInfoList = null;
		}
		CommunicationDevice device = new CommunicationDevice
		{
			ModuleName = moduleName,
			Name = displayName,
			AlgorithmItems = AlgorithmTabRoot.GetInstance(moduleAlgoPath),
			IsAddAddress = flag,
			ComunicateType = ComunicateType.Device
		};
		string path3 = strDllName + "\\Module\\DeviceItemInfo.xml";
		if (File.Exists(path3))
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(DeviceItems));
			using StreamReader textReader = new StreamReader(path3);
			if (((DeviceItems)xmlSerializer.Deserialize(textReader)).Items.FirstOrDefault((DeviceItemData p) => p.Name == moduleName && p.Type == 1) != null)
			{
				device.ComunicateType = ComunicateType.Controller;
			}
		}
		device.nNodeID = ModuleID;
		for (int num = 0; num < paramList.nParamNum; num++)
		{
			string text = StringUtil.UTF8GetString(paramList.stModuleParam[num].strParamName);
			string text2 = StringUtil.UTF8GetString(paramList.stModuleParam[num].strParamValue);
			if (text == "ConnectState")
			{
				device.IsConnected = text2.ToLower() == "true";
			}
			if (AlgorithmTabRoot.instance.FindBaseNodeByName(text) is NameValueItem nameValueItem && !string.IsNullOrEmpty(text2))
			{
				nameValueItem.Value = text2;
				if (text != "Communicationmode")
				{
					nameValueItem.SetParamUnit();
				}
				else
				{
					nameValueItem.OldValue = "0";
				}
			}
		}
		CurrentUIHelper.Instance.GetDispatcher.Invoke(() =>
		{
			Instance.Items.Add(device);
		});
		device.Index = Instance.ItemsA.Count - 1;
		bool flag2 = false;
		string paramValue = "";
		if (GatewaySdkManager.Instance.GW_GetModuleParam(device.nNodeID, "HeadAddress", ref paramValue) == 0 && device.addressDataSet != null)
		{
			if (int.Parse(paramValue) == 55533)
			{
				device.addressDataSet.HeadAddress = 0;
				flag2 = true;
			}
			else if (int.Parse(paramValue) >= 0)
			{
				device.addressDataSet.HeadAddress = int.Parse(paramValue);
			}
			else
			{
				device.addressDataSet.HeadAddress = 0;
				flag2 = true;
			}
		}
		string paramValue2 = "";
		if (GatewaySdkManager.Instance.GW_GetModuleParam(device.nNodeID, "RegisterNum", ref paramValue2) == 0 && device.addressDataSet != null && int.Parse(paramValue2) > 0)
		{
			device.addressDataSet.RegisterNum = int.Parse(paramValue2);
		}
		int minAddress = 100000;
		int maxAddress = 0;
		if (AddressInfoList != null && AddressInfoList.Length != 0)
		{
			if (flag2 && device.addressDataSet != null)
			{
				GetHeardAddress(device.nNodeID, AddressInfoList, ref minAddress, ref maxAddress);
				device.addressDataSet.HeadAddress = minAddress - minAddress % 10;
				device.addressDataSet.RegisterNum = ((((maxAddress - device.addressDataSet.HeadAddress) / 10 + 1) * 10 > 50) ? (((maxAddress - device.addressDataSet.HeadAddress) / 10 + 1) * 10) : 50);
				GatewaySdkManager.Instance.GW_SetModuleParam(device.nNodeID, "HeadAddress", device.addressDataSet.HeadAddress.ToString());
				GatewaySdkManager.Instance.GW_SetModuleParam(device.nNodeID, "RegisterNum", device.addressDataSet.RegisterNum.ToString());
			}
			AddAddress(device.nNodeID, moduleName, AddressInfoList);
			device.InitAssociatedDic();
		}
		else if (flag && flag2 && device.addressDataSet != null)
		{
			device.addressDataSet.RegisterNum = 50;
			device.addressDataSet.HeadAddress = 0;
		}
		if (flag)
		{
			SetPlcParamEvent(device.AlgorithmItems, flag2, device.addressDataSet.HeadAddress, device.addressDataSet.RegisterNum);
		}
		GatewaySdkManager.Instance.ParamSeted = false;
	}

	private void GetHeardAddress(int nModuleId, GatewaySdkDefine.ADDRESS_INFO[] addressInfoList, ref int minAddress, ref int maxAddress)
	{
		GatewaySdkDefine.PARAM_VALUE_INFO_LIST ModuleParamList = new GatewaySdkDefine.PARAM_VALUE_INFO_LIST
		{
			stModuleParam = new GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO[128]
		};
		for (int i = 0; i < addressInfoList.Length; i++)
		{
			if (GatewaySdkManager.Instance.GW_GetAllModuleParam((uint)nModuleId, ref ModuleParamList, addressInfoList[i].nAddressId) == 0)
			{
				string s = StringUtil.UTF8GetString(ModuleParamList.stModuleParam.ToList().Find((GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO p) => StringUtil.UTF8GetString(p.strParamName) == "SoftElementNum" || StringUtil.UTF8GetString(p.strParamName) == "RegisterNum").strParamValue);
				string s2 = StringUtil.UTF8GetString(ModuleParamList.stModuleParam.ToList().Find((GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO p) => StringUtil.UTF8GetString(p.strParamName) == "SoftElementAddress" || StringUtil.UTF8GetString(p.strParamName) == "RegisterAddress").strParamValue);
				minAddress = ((minAddress > int.Parse(s2)) ? int.Parse(s2) : minAddress);
				maxAddress = ((maxAddress > int.Parse(s2) + int.Parse(s)) ? maxAddress : (int.Parse(s2) + int.Parse(s)));
			}
		}
	}

	public void AddAddress(int nModuleId, string moduleName, GatewaySdkDefine.ADDRESS_INFO[] addressInfoList)
	{
		if (addressInfoList == null)
		{
			return;
		}
		GatewaySdkDefine.PARAM_VALUE_INFO_LIST ModuleParamList = new GatewaySdkDefine.PARAM_VALUE_INFO_LIST
		{
			stModuleParam = new GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO[128]
		};
		for (int i = 0; i < addressInfoList.Length; i++)
		{
			if (GatewaySdkManager.Instance.GW_GetAllModuleParam((uint)nModuleId, ref ModuleParamList, addressInfoList[i].nAddressId) == 0)
			{
				string strDisplayName = StringUtil.UTF8GetString(addressInfoList[i].byDisplayName);
				AddNewAddress(nModuleId, addressInfoList[i].nAddressId, moduleName, ModuleParamList, strDisplayName);
			}
		}
	}

	public void AddNewAddress(int nModuleId, int nAddressId, string moduleName, GatewaySdkDefine.PARAM_VALUE_INFO_LIST paramList, string strDisplayName)
	{
		string moduleAlgoPath = GetModuleAlgoPath(moduleName, bIsAddress: true);
		if (string.IsNullOrEmpty(moduleAlgoPath))
		{
			HikMessageBox.Show("Lang_InfoTips", AppLocalizationService.GetLang("模块不存在"), MessageButtons.Normal, MessageIcons.Error);
			return;
		}
		object obj = Instance.ItemsA.FirstOrDefault((object x) => (x as CommunicationDevice).nNodeID == nModuleId);
		CommunicationDevice device = obj as CommunicationDevice;
		if (device != null)
		{
			CommunicationAddress address = new CommunicationAddress
			{
				Name = strDisplayName,
				AlgorithmItems = AlgorithmTabRoot.GetInstance(moduleAlgoPath),
				IsAddAddress = false
			};
			address.nNodeID = nAddressId;
			int num = 0;
			for (int num2 = 0; num2 < paramList.nParamNum; num2++)
			{
				string text = StringUtil.UTF8GetString(paramList.stModuleParam[num2].strParamName);
				string text2 = StringUtil.UTF8GetString(paramList.stModuleParam[num2].strParamValue);
				if (AlgorithmTabRoot.instance.FindBaseNodeByName(text) is NameValueItem nameValueItem && !string.IsNullOrEmpty(text2))
				{
					nameValueItem.Value = text2;
				}
				switch (text)
				{
				case "SoftElementNum":
				case "RegisterNum":
				case "DataLen":
					num = int.Parse(text2);
					break;
				}
			}
			device.style = device.GetAddressStyle();
			if (device.style == CommunicationDevice.AddressStyle.GRID_STYLE)
			{
				ParseToAddressInfo(device, nAddressId, address.DisplayName, paramList);
			}
			CurrentUIHelper.Instance.GetDispatcher.Invoke(() =>
			{
				device.EnumEntrysA.Add(address);
				device.CurAddressNum = device.EnumEntrysA.Count;
				if (device.style == CommunicationDevice.AddressStyle.LIST_STYLE)
				{
					AddressObject item = new AddressObject
					{
						NameA = address.DisplayName,
						nNodeID = address.nNodeID,
						IndexA = device.AddressParams.Count + 1
					};
					device.AddressParams.Add(item);
				}
			});
			address.Parent = device;
			address.nParentNodeID = device.nNodeID;
			address.Index = device.EnumEntrysA.Count - 1;
			if (num > 0)
			{
				address.SoftElementNum = num;
			}
			UpdateEventBindAddress(device.nNodeID, address.nNodeID);
		}
		else
		{
			HikMessageBox.Show("添加地址失败！" + nModuleId + moduleName);
		}
	}

	public string GetModuleAlgoPath(string strModuleName, bool bIsAddress)
	{
		string text = "";
		string text2 = (bIsAddress ? "AddressAlgorithmTab.xml" : "AlgorithmTab.xml");
		text = strDllName + "\\Module\\" + strModuleName + "\\" + strModuleName + text2;
		if (File.Exists(text))
		{
			return text;
		}
		text = strDllName + "\\GateWay\\Module\\" + strModuleName + "\\" + strModuleName + text2;
		if (!File.Exists(text))
		{
			return "";
		}
		return text;
	}

	public ObservableCollection<object> GetAllSerialPort()
	{
		try
		{
			string[] portNames = SerialPort.GetPortNames();
			int num = portNames.Count();
			ObservableCollection<object> observableCollection = new ObservableCollection<object>();
			EnumEntry item = new EnumEntry
			{
				DisplayName = strNoChoice,
				Value = 0
			};
			observableCollection.Add(item);
			for (int i = 0; i < num; i++)
			{
				if (portNames[i].ToUpper().Contains("COM"))
				{
					EnumEntry item2 = new EnumEntry
					{
						DisplayName = portNames[i],
						Value = Convert.ToInt32(portNames[i].Remove(0, 3))
					};
					observableCollection.Add(item2);
				}
			}
			return observableCollection;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Debug(ex.Message);
			throw new Exception(ex.Message);
		}
	}

	public void UpdateEventBindAddress(int deviceIndex, int addressIndex, string changeName = null, CommDeviceOperate deviceOperate = CommDeviceOperate.Modify)
	{
		ReceiveDataItemMgr.Instance.ChangeBindDeviceAddress(deviceIndex, addressIndex, deviceOperate, changeName);
		SendDataItemMgr.Instance.ChangeBindDeviceAddress(deviceIndex, addressIndex, deviceOperate, changeName);
		UpdateCommDeviceDlg?.Invoke(deviceIndex, addressIndex, deviceOperate);
	}

	public void UpdataHeartBind(string displayNameA, bool isDelete, string changeName = null, string parentDisplayNameA = null, bool hasAddress = false)
	{
		if (parentDisplayNameA == null)
		{
			HeartBeatMgr.Instance.ChangeBindDevice(displayNameA, isDelete, changeName, hasAddress);
		}
		else
		{
			HeartBeatMgr.Instance.ChangeBindAddress(parentDisplayNameA, displayNameA, isDelete, changeName);
		}
	}

	public void UpdateClientStatus(object clientInfo)
	{
		try
		{
			if (clientInfo == null)
			{
				return;
			}
			string text = (string)clientInfo;
			if (string.IsNullOrEmpty(text) || !text.Contains("#"))
			{
				return;
			}
			string text2 = text.Substring(text.IndexOf("#") + 1);
			int deviceId = int.Parse(text.Substring(0, text.IndexOf("#")));
			object obj = Instance.ItemsA.FirstOrDefault((object x) => (x as CommunicationDevice).nNodeID == deviceId);
			if (!(obj is CommunicationDevice))
			{
				return;
			}
			CommunicationDevice device = obj as CommunicationDevice;
			if (string.IsNullOrEmpty(text2) && device.AddressDeviceList.Count > 0)
			{
				CurrentUIHelper.Instance.GetDispatcher.Invoke(() =>
				{
					device.AddressDeviceList.Clear();
				});
			}
			else
			{
				if (string.IsNullOrEmpty(text2) && device.AddressDeviceList.Count == 0)
				{
					return;
				}
				string[] array = text2.Split(';');
				if (array == null)
				{
					return;
				}
				ObservableCollection<CommunicationAddress> tmpList = new ObservableCollection<CommunicationAddress>();
				for (int num = 0; num < array.Length; num++)
				{
					if (!string.IsNullOrEmpty(array[num]))
					{
						CommunicationAddress communicationAddress = new CommunicationAddress
						{
							Name = array[num],
							IsAddAddress = false,
							IsEnabled = false
						};
						communicationAddress.nNodeID = num + 1;
						tmpList.Add(communicationAddress);
						communicationAddress.Parent = device;
						communicationAddress.nParentNodeID = device.nNodeID;
						communicationAddress.Index = num + 1;
					}
				}
				CurrentUIHelper.Instance.GetDispatcher.Invoke(() =>
				{
					device.AddressDeviceList = tmpList;
				});
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("UpdateClientStatus is error," + ex.ToString());
		}
	}

	public AddressInfo ParseToAddressInfo(CommunicationDevice device, int nAddressId, string displayName, GatewaySdkDefine.PARAM_VALUE_INFO_LIST paramList)
	{
		AddressInfo addressInfo = new AddressInfo();
		addressInfo.AddressId = nAddressId;
		addressInfo.AddressName = displayName;
		addressInfo.AddressToolTips = displayName;
		for (int i = 0; i < paramList.nParamNum; i++)
		{
			string text = StringUtil.UTF8GetString(paramList.stModuleParam[i].strParamName);
			string s = StringUtil.UTF8GetString(paramList.stModuleParam[i].strParamValue);
			switch (text)
			{
			case "PollEnable":
				addressInfo.AddressType = device.GetAddressColor(nAddressId);
				break;
			case "SoftElementNum":
			case "RegisterNum":
				addressInfo.AddressNum = int.Parse(s);
				break;
			case "SoftElementAddress":
			case "RegisterAddress":
			{
				int num = int.Parse(s);
				int headAddress = device.addressDataSet.HeadAddress;
				addressInfo.AddressIndex = (num - headAddress) % 10;
				addressInfo.AddressRow = (num - headAddress) / 10;
				addressInfo.RegisterAddress = num;
				break;
			}
			}
		}
		CheckGridAddress(device, addressInfo);
		addressInfo.AddressRowSpan = (addressInfo.AddressIndex + addressInfo.AddressNum + 9) / 10;
		if (addressInfo.AddressNum < 0 && addressInfo.RegisterAddress < 0)
		{
			addressInfo.AddressIndex = ((nAddressId % 2 == 0) ? 5 : 0);
			addressInfo.AddressRow = (nAddressId - 1) / 2;
			addressInfo.AddressNum = 5;
			addressInfo.RegisterAddress = (nAddressId - 1) * 5;
			addressInfo.AddressRowSpan = 1;
			device.style = CommunicationDevice.AddressStyle.LIST_STYLE;
		}
		if (device.addressDataSet != null)
		{
			if (device.addressDataSet.AddressList == null)
			{
				device.addressDataSet.AddressList = new List<AddressInfo>();
			}
			device.addressDataSet.AddressList.Add(addressInfo);
			if (addressInfo.AddressRowSpan != 1)
			{
				SplitAddressInfo(device, addressInfo);
				addressInfo.AddressNum = 10 - addressInfo.AddressIndex;
				addressInfo.AddressCurrentRow = 0;
			}
		}
		return addressInfo;
	}

	private void SetNameValueItemValue(AlgorithmTabRoot AlgorithmItems, string paramName, string paramValue)
	{
		if (AlgorithmItems.FindBaseNodeByName(paramName) is NameValueItem nameValueItem && !string.IsNullOrEmpty(paramValue))
		{
			nameValueItem.Value = paramValue;
		}
	}

	private void CheckGridAddress(CommunicationDevice device, AddressInfo info)
	{
		int headAddress = device.addressDataSet.HeadAddress;
		int num = headAddress + device.addressDataSet.RegisterNum;
		int num2 = info.RegisterAddress + info.AddressNum;
		if (info.RegisterAddress < headAddress || num2 > num)
		{
			device.addressDataSet.HeadAddress = ((info.RegisterAddress < headAddress) ? info.RegisterAddress : headAddress);
			device.addressDataSet.RegisterNum = ((num2 > num) ? info.AddressNum : device.addressDataSet.RegisterNum);
			GatewaySdkManager.Instance.GW_SetModuleParam(device.nNodeID, "HeadAddress", device.addressDataSet.HeadAddress.ToString());
			GatewaySdkManager.Instance.GW_SetModuleParam(device.nNodeID, "RegisterNum", device.addressDataSet.RegisterNum.ToString());
			int headAddress2 = device.addressDataSet.HeadAddress;
			info.AddressIndex = (info.RegisterAddress - headAddress2) % 10;
			info.AddressRow = (info.RegisterAddress - headAddress2) / 10;
			SetNameValueItemValue(device.AlgorithmItems, "HeadAddress", device.addressDataSet.HeadAddress.ToString());
			SetNameValueItemValue(device.AlgorithmItems, "RegisterNum", device.addressDataSet.RegisterNum.ToString());
		}
	}

	public void SplitAddressInfo(CommunicationDevice device, AddressInfo info)
	{
		int num = (info.AddressIndex + info.AddressNum + 9) / 10;
		int num2 = info.AddressRow;
		int num3 = info.AddressCurrentRow;
		int num4 = 10 - info.AddressIndex;
		while (--num > 0)
		{
			AddressInfo addressInfo = new AddressInfo
			{
				AddressId = info.AddressId,
				AddressIndex = 0,
				AddressName = "",
				AddressToolTips = info.AddressToolTips
			};
			num2 = (addressInfo.AddressRow = num2 + 1);
			num3 = (addressInfo.AddressCurrentRow = num3 + 1);
			addressInfo.AddressRowSpan = info.AddressRowSpan;
			addressInfo.AddressType = info.AddressType;
			addressInfo.AddressNum = ((info.AddressNum - num4 >= 10) ? 10 : (info.AddressNum - num4));
			AddressInfo addressInfo2 = addressInfo;
			device.addressDataSet.AddressList.Add(addressInfo2);
			num4 += addressInfo2.AddressNum;
		}
	}

	internal void SetPlcParamEvent(AlgorithmTabRoot root, bool old, int head, int register)
	{
		if (root == null)
		{
			return;
		}
		Category category = (Category)((root.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_PLCAddress"));
		if (category == null)
		{
			return;
		}
		AddressDataSetBase addressDataSetBase = null;
		foreach (object item in category.ItemsA)
		{
			if (!(item is NameValueItem nameValueItem))
			{
				continue;
			}
			if (nameValueItem.Name == "HeadAddress")
			{
				if (old)
				{
					nameValueItem.Value = head.ToString();
				}
				Integer obj = nameValueItem as Integer;
				obj.OnValueChanged -= HeadAddressChanged;
				obj.OnValueChanged += HeadAddressChanged;
			}
			else if (nameValueItem.Name == "RegisterNum")
			{
				if (old)
				{
					nameValueItem.Value = register.ToString();
				}
				Integer obj2 = nameValueItem as Integer;
				obj2.OnValueChanged -= RegisterNumChanged;
				obj2.OnValueChanged += RegisterNumChanged;
			}
			else if (nameValueItem is AddressDataSet)
			{
				addressDataSetBase = nameValueItem as AddressDataSet;
				int num = 0;
				foreach (object item2 in ((Category)((root.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_Com Param" || (x as Category).NameA == "通信参数"))).ItemsA)
				{
					if ((item2 as NameValueItem).CustomVisibleA)
					{
						num++;
					}
				}
				Category category2 = (Category)((root.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_PLCAddress"));
				if (category2 != null)
				{
					foreach (object item3 in category2.ItemsA)
					{
						if (!(item3 is AddressDataSet) && (item3 as NameValueItem).CustomVisibleA)
						{
							num++;
						}
					}
				}
				int num2 = 5 - (num + 1) / 2;
				addressDataSetBase.AddressHeightA = (double)(num2 * 35) + addressDataSetBase.BaseHeight;
				if (num2 < 0)
				{
					addressDataSetBase.AddressHeightA = addressDataSetBase.BaseHeight;
				}
				(addressDataSetBase.AddressDevice as CommunicationDevice).style = CommunicationDevice.AddressStyle.GRID_STYLE;
			}
			else
			{
				if (!(nameValueItem is AddressDataSetA))
				{
					continue;
				}
				addressDataSetBase = nameValueItem as AddressDataSetA;
				int num3 = 0;
				foreach (object item4 in ((Category)((root.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_Com Param" || (x as Category).NameA == "通信参数"))).ItemsA)
				{
					if ((item4 as NameValueItem).CustomVisibleA)
					{
						num3++;
					}
				}
				int num4 = 4 - (num3 + 1) / 2;
				addressDataSetBase.AddressHeightA = (double)(num4 * 35) + addressDataSetBase.BaseHeight;
				if (num4 < 0)
				{
					addressDataSetBase.AddressHeightA = addressDataSetBase.BaseHeight;
				}
				(addressDataSetBase.AddressDevice as CommunicationDevice).style = CommunicationDevice.AddressStyle.LIST_STYLE;
			}
		}
		Category category3 = (Category)((root.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_Com Param" || (x as Category).NameA == "通信参数"));
		if (category3 == null)
		{
			return;
		}
		foreach (object item5 in category3.ItemsA)
		{
			if (item5 is NameValueItem { Name: "Communicationmode" } nameValueItem2)
			{
				Enumeration obj3 = nameValueItem2 as Enumeration;
				obj3.OnSelectChanged -= CommunicationTypeChanged;
				obj3.OnSelectChanged += CommunicationTypeChanged;
				break;
			}
		}
	}

	public void HeadAddressChanged(int value, int oldValue)
	{
		if (Instance.CurCommDeviceA != null)
		{
			(Instance.CurCommDevice as CommunicationDevice).HeadAddressChanged(value, oldValue);
		}
	}

	public void RegisterNumChanged(int value, int oldValue)
	{
		if (Instance.CurCommDeviceA != null)
		{
			(Instance.CurCommDevice as CommunicationDevice).RegisterNumChanged(value, oldValue);
		}
	}

	public void CommunicationTypeChanged()
	{
		if (Instance.CurCommDeviceA != null)
		{
			(Instance.CurCommDevice as CommunicationDevice).CommunicationTypeChanged();
		}
	}

	public void UpdateAssociationDic(int keyId, int oldKeyId, int id, AssociateDicType type)
	{
		if (id <= 0 || CurCommDevice == null || !(CurCommDevice is CommunicationDevice communicationDevice))
		{
			return;
		}
		switch (type)
		{
		case AssociateDicType.AddAdr:
		{
			if (communicationDevice.AssociationDic.Keys.Contains(id))
			{
				communicationDevice.AssociationDic.Remove(id);
			}
			List<int> value = new List<int>();
			communicationDevice.AssociationDic.Add(id, value);
			if (keyId <= 0)
			{
				break;
			}
			if (communicationDevice.AssociationDic.Keys.Contains(keyId))
			{
				if (!communicationDevice.AssociationDic[keyId].Contains(id))
				{
					communicationDevice.AssociationDic[keyId].Add(id);
				}
			}
			else
			{
				List<int> value2 = new List<int>();
				communicationDevice.AssociationDic.Add(keyId, value2);
			}
			break;
		}
		case AssociateDicType.DeleteAdr:
			if (communicationDevice.AssociationDic.Keys.Contains(id))
			{
				UpdateAddressType(communicationDevice.AssociationDic[id], 0);
			}
			if (oldKeyId > 0 && communicationDevice.AssociationDic.Keys.Contains(oldKeyId) && communicationDevice.AssociationDic[oldKeyId].Contains(id))
			{
				communicationDevice.AssociationDic[oldKeyId].Remove(id);
			}
			if (communicationDevice.AssociationDic.Keys.Contains(id))
			{
				communicationDevice.AssociationDic.Remove(id);
			}
			break;
		case AssociateDicType.AssociateChange:
			if (communicationDevice.AssociationDic.Keys.Contains(oldKeyId) && communicationDevice.AssociationDic[oldKeyId].Contains(id))
			{
				communicationDevice.AssociationDic[oldKeyId].Remove(id);
			}
			if (communicationDevice.AssociationDic.Keys.Contains(keyId) && !communicationDevice.AssociationDic[keyId].Contains(id))
			{
				communicationDevice.AssociationDic[keyId].Add(id);
			}
			break;
		}
	}

	private void UpdateAddressType(List<int> addressIdList, int pollEnable)
	{
		if (addressIdList.Count > 0 && CurCommDevice != null && CurCommDevice is CommunicationDevice communicationDevice)
		{
			communicationDevice.UpdateAddressType(addressIdList, pollEnable);
		}
	}

	public void AfterLoadOperation()
	{
		if (ItemsA == null || ItemsA.Count <= 0)
		{
			return;
		}
		List<object> list = ItemsA.Where((object x) => !(x as CommunicationDevice).IsPlcType).ToList();
		if (list == null)
		{
			return;
		}
		foreach (object item in list)
		{
			GatewaySdkManager.Instance.GW_SetModuleParam((item as CommunicationDevice).nNodeID, "RefreshClientInfo", "1");
		}
	}

	public void Dispose()
	{
		foreach (object item in ItemsA)
		{
			if (item is CommunicationDevice communicationDevice)
			{
				communicationDevice.Dispose();
			}
		}
	}
}
