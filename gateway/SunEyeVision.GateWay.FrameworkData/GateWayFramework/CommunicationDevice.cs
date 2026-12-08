using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Input;
using SunEyeVision.GateWay.Localization;
using SunEyeVision.GateWay.XmlParser.ParamTab;
using SunEyeVision.GateWay.XmlUI.ParamTab;
using SunEyeVision.GateWay.CommonLib;
using SunEyeVision.GateWay.Server;
using SunEyeVision.Wpf.Controls;
using Mvvm.Commands;

namespace GateWayFramework;

public class CommunicationDevice : ModuleTagInfo, ITreeNode
{
	public enum GridErrorType
	{
		GridConflict = 1,
		GridOverFlow
	}

	public enum AddressStyle
	{
		GRID_STYLE = 1,
		LIST_STYLE
	}

	public const int PORT_MIN = 0;

	public const int MAX_ADDRESS_COUNT = 500;

	public const int SLOT_MIN = 0;

	public const int SLOT_MAX = 255;

	private CommunicationType commType;

	private bool isEnabled;

	private bool isSelected;

	private bool isExpanded;

	private bool? oldConnectedStatus;

	private bool? oldTriggerStatus;

	private bool? oldPollingStatus;

	private bool? oldAutoReconnectStatus;

	private bool isConnected;

	private bool isTriggerProcess;

	private bool isClickCloseConnect;

	private bool isClickCloseTrigger;

	private bool isPolled;

	private bool isAutoReconnect = true;

	private string isAutoReconnectVisiable = "Collapsed";

	private string isSlotNumVisible = "Collapsed";

	private int index;

	private int recvMsgRecordLen;

	private string oldName;

	private string name;

	private string nodeID;

	private string OldValue;

	private string recvMsgRecord;

	private ObservableCollection<CommunicationAddress> EnumEntrys;

	private ObservableCollection<CommunicationAddress> addressDeviceList;

	public AddressStyle style = AddressStyle.GRID_STYLE;

	public int updataIndex;

	private bool isUpdata = true;

	private object lockObj = new object();

	private AddressDataSetBase _addressDataSet;

	private AddressInfo addressOldInfo;

	public ObservableCollection<AddressObject> _AddressParams = new ObservableCollection<AddressObject>();

	private int curAddressNum;

	private ComunicateType _comunicateType;

	public int RecvLen;

	private bool isAddAddress;

	private Dictionary<int, List<int>> associationDic;

	private AlgorithmTabRoot deviceAlgorithmTabItems;

	private DelegateCommand connectCommand;

	private DelegateCommand triggerCommand;

	private DelegateCommand pollingCommand;

	private DelegateCommand autoReconnectCommand;

	private DelegateCommand<object> addressDelCommand;

	private DelegateCommand<object> addAddressCommand;

	private DelegateCommand<object> addressClickedCommand;

	private DelegateCommand<object> addressHistoryDataCommand;

	private DelegateCommand clearAllCommand;

	private DelegateCommand sendTestCommand;

	private DelegateCommand dataSynCommand;

	public AddressDataSetBase addressDataSet
	{
		get
		{
			if (_addressDataSet == null)
			{
				_addressDataSet = GetAddressDataSet();
			}
			return _addressDataSet;
		}
	}

	public ObservableCollection<AddressObject> AddressParams
	{
		get
		{
			return _AddressParams;
		}
		set
		{
			_AddressParams = value;
		}
	}

	public int CurAddressNum
	{
		get
		{
			return curAddressNum;
		}
		set
		{
			if (value != curAddressNum)
			{
				curAddressNum = value;
				OnPropertyChanged("CurAddressNum");
			}
		}
	}

	public ComunicateType ComunicateType
	{
		get
		{
			return _comunicateType;
		}
		set
		{
			if (value != _comunicateType)
			{
				_comunicateType = value;
				OnPropertyChanged("ComunicateType");
			}
		}
	}

	public bool IsClickCloseConnect => isClickCloseConnect;

	public bool IsClickCloseTrigger => isClickCloseTrigger;

	public byte[] ChszRecvCurMsg { get; set; }

	public List<List<byte>> ChszRecvRecord { get; set; }

	public List<string> ChszRecvTime { get; set; }

	public CommunicationType CommType
	{
		get
		{
			return commType;
		}
		set
		{
			commType = value;
		}
	}

	public string DisplayName => nNodeID + " " + Name;

	public string DisplayNameA => DisplayName;

	public bool IsConnected
	{
		get
		{
			return isConnected;
		}
		set
		{
			if (!oldConnectedStatus.HasValue)
			{
				oldConnectedStatus = value;
			}
			if (value != isConnected)
			{
				Debugger.Log(0, null, "CommManagerUI：set connect status [" + value + "], old value [" + isConnected + "]");
				isConnected = value;
				AlgorithmItems.SetParamEnable(!value);
				OnPropertyChanged("IsConnected");
			}
		}
	}

	public bool IsAddress => false;

	public bool IsAddAddress
	{
		get
		{
			return isAddAddress;
		}
		set
		{
			if (isAddAddress != value)
			{
				isAddAddress = value;
				OnPropertyChanged("IsAddAddress");
			}
		}
	}

	public bool IsTriggerProcess
	{
		get
		{
			return isTriggerProcess;
		}
		set
		{
			if (!oldTriggerStatus.HasValue)
			{
				oldTriggerStatus = value;
			}
			if (value != isTriggerProcess)
			{
				isTriggerProcess = value;
				OnPropertyChanged("IsTriggerProcess");
			}
		}
	}

	public bool IsPolled
	{
		get
		{
			return isPolled;
		}
		set
		{
			if (!oldPollingStatus.HasValue)
			{
				oldPollingStatus = value;
			}
			if (value != isPolled)
			{
				isPolled = value;
				OnPropertyChanged("IsPolled");
			}
		}
	}

	public bool IsAutoReconnect
	{
		get
		{
			return isAutoReconnect;
		}
		set
		{
			if (!oldAutoReconnectStatus.HasValue)
			{
				oldAutoReconnectStatus = value;
			}
			if (value != isAutoReconnect)
			{
				isAutoReconnect = value;
				OnPropertyChanged("IsAutoReconnect");
			}
		}
	}

	public string IsAutoReconnectVisiable
	{
		get
		{
			return isAutoReconnectVisiable;
		}
		set
		{
			if (isAutoReconnectVisiable == null)
			{
				isAutoReconnectVisiable = value;
			}
			if (value != isAutoReconnectVisiable)
			{
				isAutoReconnectVisiable = value;
				OnPropertyChanged("IsAutoReconnectVisiable");
			}
		}
	}

	public string IsSlotNumVisible
	{
		get
		{
			return isSlotNumVisible;
		}
		set
		{
			if (isSlotNumVisible == null)
			{
				isSlotNumVisible = value;
			}
			if (value != isSlotNumVisible)
			{
				isSlotNumVisible = value;
				OnPropertyChanged("IsSlotNumVisible");
			}
		}
	}

	public bool IsEnabled
	{
		get
		{
			return isEnabled;
		}
		set
		{
			if (value != isEnabled)
			{
				isEnabled = value;
				OnPropertyChanged("IsEnabled");
			}
		}
	}

	public int Index
	{
		get
		{
			return index;
		}
		set
		{
			index = value;
		}
	}

	public int RecvMsgRecordLen
	{
		get
		{
			return recvMsgRecordLen;
		}
		set
		{
			if (value != recvMsgRecordLen)
			{
				recvMsgRecordLen = value;
			}
		}
	}

	public int RecvMsgCurrentLen { get; set; }

	public string RecvMsgCurrent { get; set; }

	public string RecvMsgRecord
	{
		get
		{
			return recvMsgRecord;
		}
		set
		{
			if (value != recvMsgRecord)
			{
				recvMsgRecord = value;
				OnPropertyChanged("RecvMsgRecord");
			}
		}
	}

	public string SendMsg { get; set; }

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (value != name)
			{
				name = value;
				oldName = name;
				OnPropertyChanged("Name");
			}
		}
	}

	public virtual string DisplayType => GetType().Name;

	public string Value { get; set; }

	public bool IsModified { get; set; }

	public bool IsShownOnly { get; set; }

	public int CurAddressCount
	{
		get
		{
			if (EnumEntrysA == null)
			{
				return 0;
			}
			return EnumEntrysA.Count;
		}
	}

	public Dictionary<int, List<int>> AssociationDic
	{
		get
		{
			if (associationDic == null)
			{
				associationDic = new Dictionary<int, List<int>>();
			}
			return associationDic;
		}
		set
		{
			associationDic = value;
			OnPropertyChanged("AssociationDic");
		}
	}

	public bool IsSelected
	{
		get
		{
			return isSelected;
		}
		set
		{
			if (value != isSelected)
			{
				isSelected = value;
				OnPropertyChanged("IsSelected");
			}
		}
	}

	public bool IsExpanded
	{
		get
		{
			return isExpanded;
		}
		set
		{
			if (value != isExpanded)
			{
				isExpanded = value;
				OnPropertyChanged("IsExpanded");
			}
		}
	}

	public string NodeID => nodeID;

	public ITreeNode Parent { get; set; }

	public override AlgorithmTabRoot AlgorithmItems
	{
		get
		{
			return deviceAlgorithmTabItems;
		}
		set
		{
			deviceAlgorithmTabItems = value;
			deviceAlgorithmTabItems.Owner = this;
			OnPropertyChanged("AlgorithmItems");
		}
	}

	public virtual ObservableCollection<CommunicationAddress> EnumEntrysA
	{
		get
		{
			if (EnumEntrys == null)
			{
				EnumEntrys = new ObservableCollection<CommunicationAddress>();
			}
			return EnumEntrys;
		}
		set
		{
			if (EnumEntrys != value)
			{
				EnumEntrys = value;
				OnPropertyChanged("EnumEntrysA");
			}
		}
	}

	public ObservableCollection<CommunicationAddress> AddressDeviceList
	{
		get
		{
			if (addressDeviceList == null)
			{
				addressDeviceList = new ObservableCollection<CommunicationAddress>();
			}
			return addressDeviceList;
		}
		set
		{
			if (addressDeviceList != value)
			{
				addressDeviceList = value;
				OnPropertyChanged("AddressDeviceList");
			}
		}
	}

	public bool IsPlcType => EnumEntrysA.Count > 0;

	public string ModuleName { get; set; }

	public ICommand ConnectCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (connectCommand == null)
			{
				connectCommand = new DelegateCommand((Action)ConnectCmdExecuteAndSetModuleParam);
			}
			return (ICommand)connectCommand;
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			connectCommand = (DelegateCommand)value;
		}
	}

	public ICommand TriggerCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (triggerCommand == null)
			{
				triggerCommand = new DelegateCommand((Action)TriggerCmdExecute);
			}
			return (ICommand)triggerCommand;
		}
	}

	public ICommand PollingCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (pollingCommand == null)
			{
				pollingCommand = new DelegateCommand((Action)PollingCmdExecute);
			}
			return (ICommand)pollingCommand;
		}
	}

	public ICommand AutoReconnectCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (autoReconnectCommand == null)
			{
				autoReconnectCommand = new DelegateCommand((Action)AutoReconnectCmdExecute);
			}
			return (ICommand)autoReconnectCommand;
		}
	}

	public ICommand AddressDelCommand
	{
		get
		{
			if (addressDelCommand == null)
			{
				addressDelCommand = new DelegateCommand<object>((Action<object>)DeleteAddressCmdExecute);
			}
			return (ICommand)addressDelCommand;
		}
	}

	public ICommand AddAddressCommand
	{
		get
		{
			if (addAddressCommand == null)
			{
				addAddressCommand = new DelegateCommand<object>((Action<object>)AddAddressCmdExecute);
			}
			return (ICommand)addAddressCommand;
		}
	}

	public ICommand AddressClickedCommand
	{
		get
		{
			if (addressClickedCommand == null)
			{
				addressClickedCommand = new DelegateCommand<object>((Action<object>)AddressClickedCmdExecute);
			}
			return (ICommand)addressClickedCommand;
		}
	}

	public ICommand AddressHistoryDataCommand
	{
		get
		{
			if (addressHistoryDataCommand == null)
			{
				addressHistoryDataCommand = new DelegateCommand<object>((Action<object>)AddressHistoryDataCmdExecute);
			}
			return (ICommand)addressHistoryDataCommand;
		}
	}

	public ICommand ClearAllCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (clearAllCommand == null)
			{
				clearAllCommand = new DelegateCommand((Action)ClearCmdExecute);
			}
			return (ICommand)clearAllCommand;
		}
	}

	public ICommand SendTestCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (sendTestCommand == null)
			{
				sendTestCommand = new DelegateCommand((Action)SendTestCmdExecute);
			}
			return (ICommand)sendTestCommand;
		}
	}

	public ICommand DataSynCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (dataSynCommand == null)
			{
				dataSynCommand = new DelegateCommand((Action)DataSynCmdExecute);
			}
			return (ICommand)dataSynCommand;
		}
	}

	public CommunicationDevice()
	{
		commType = CommunicationType.None;
		isSelected = false;
		isConnected = false;
		isEnabled = true;
		oldConnectedStatus = null;
		oldTriggerStatus = null;
		index = -1;
		nodeID = Guid.NewGuid().ToString();
		ChszRecvCurMsg = new byte[1024];
		PropertyChanged += CommunicationDevice_PropertyChanged;
	}

	private void CommunicationDevice_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsConnected")
		{
			ConnectCmdExecute();
		}
	}

	public override string ToString()
	{
		return "CommDevice_" + index + "_" + Name + "_" + commType;
	}

	private async void ConnectCmdExecuteAndSetModuleParam()
	{
		bool temp = IsConnected;
		string paramvalue = temp.ToString().ToLower();
		bool exists = CommunicationDeviceMgr.IsExitByDeviceId(nNodeID);
		if (!exists)
		{
			// 设备不在服务端模块表时，原逻辑会短路到 ConnectCmdExecute，只改界面状态、不写 ConnectState，
			// 现象就是「开关可以拨、但服务端从未连接」。这里留一条可判定日志，不再静默。
			LogHelper.objLog.Error($"[通信设备] 连接开关 id={nNodeID} 不在服务端模块表，未写 ConnectState={paramvalue}");
		}
		int setCode = exists ? await Task.Run(() => GatewaySdkManager.Instance.GW_SetModuleParam(nNodeID, "ConnectState", paramvalue)) : 0;
		if (exists)
		{
			LogHelper.objLog.Info($"[通信设备] 连接开关 id={nNodeID} 写 ConnectState={paramvalue} 返回={setCode}");
		}
		if (exists && setCode != 0)
		{
			IsConnected = !temp;
			string strMsg = (temp ? "Lang_OpenCommDevFail" : "Lang_CloseCommDevFail");
			CommunicationDeviceMgr.Instance.CloseLoading();
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_InfoTips"), strMsg, MessageButtons.Normal, MessageIcons.Error);
		}
		else
		{
			ConnectCmdExecute();
		}
	}

	public async void ConnectCmdExecute()
	{
		CommunicationDeviceMgr.Instance.ShowLoading();
		if (IsConnected)
		{
			await Task.Run(() =>
			{
				AlgorithmItems.GetInitNameValueItems(out var iOInputs)?.ForEach((NameValueItem n) =>
				{
					n.GetParamUnit();
				});
				if (iOInputs != null)
				{
					string paramValue = null;
					int num = GatewaySdkManager.Instance.GW_GetModuleParam(nNodeID, "GetInputLevel", ref paramValue);
					if (num != 0)
					{
						LogHelper.objLog.Error($"获取IO输入列表数据失败（GetInputLevel）：{num}");
					}
					else
					{
						string[] array = paramValue.Split(',');
						LogHelper.objLog.Info("获取IO输入列表数据成功（GetInputLevel）：" + paramValue);
						if (iOInputs.Inputs.Count <= array.Length)
						{
							for (int num2 = 0; num2 < iOInputs.Inputs.Count; num2++)
							{
								byte value = Convert.ToByte(array[num2]);
								iOInputs.Inputs[num2].CurValue = Convert.ToBoolean(value);
							}
						}
						else
						{
							LogHelper.objLog.Error("获取IO输入列表数据长度不对（GetInputLevel）：" + paramValue);
						}
					}
				}
			});
		}
		CommunicationDeviceMgr.Instance.CloseLoading();
	}

	public void TriggerCmdExecute()
	{
		lock (lockObj)
		{
			bool flag = IsTriggerProcess;
			if (oldTriggerStatus.HasValue && oldTriggerStatus.Value != flag)
			{
				oldTriggerStatus = flag;
			}
		}
	}

	public void PollingCmdExecute()
	{
		lock (lockObj)
		{
			if (!IsShownOnly)
			{
				bool flag = IsPolled;
				if (oldPollingStatus.HasValue)
				{
					_ = oldPollingStatus.Value;
				}
			}
		}
	}

	public void AutoReconnectCmdExecute()
	{
		lock (lockObj)
		{
			bool flag = IsAutoReconnect;
			if (oldAutoReconnectStatus.HasValue)
			{
				_ = oldAutoReconnectStatus.Value;
			}
		}
	}

	public void DeleteAddressCmdExecute(object obj)
	{
		if (obj == null || SevMessageBox.Show(AppLocalizationService.GetLang("Lang_queDelAddress"), MessageButtons.YesOrNo, MessageIcons.Question) != DialogResult.Yes)
		{
			return;
		}
		AddressControl addressCtr = obj as AddressControl;
		if (addressCtr != null)
		{
			RemoveAddress(addressCtr.DataSource.AddressId.ToString());
			DeleteAddressFromGrid(addressCtr.DataSource);
			AddressInfo item = addressDataSet.AddressList.Find((AddressInfo p) => p.AddressId == addressCtr.DataSource.AddressId);
			addressDataSet.AddressList.Remove(item);
		}
		else if (obj is AddressNameControl addressNameControl)
		{
			RemoveAddress(addressNameControl.AddressID.ToString());
		}
	}

	public void AddAddressCmdExecute(object obj)
	{
		if (obj == null)
		{
			return;
		}
		if (EnumEntrysA.Count >= 500)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("最多添加") + " :" + 500, MessageButtons.Normal, MessageIcons.Warning);
			return;
		}
		AddCommunicateAddress addCommunicateAddress = new AddCommunicateAddress();
		string moduleName = ModuleName;
		string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "\\Module\\" + moduleName + "\\" + moduleName + "AddressAlgorithmTab.xml";
		if (!File.Exists(path))
		{
			path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "\\GateWay\\Module\\" + moduleName + "\\" + moduleName + "AddressAlgorithmTab.xml";
			if (!File.Exists(path))
			{
				return;
			}
		}
		addCommunicateAddress.AddressName = "Address";
		addCommunicateAddress.DeviceAddressAlgorithmTabItems = AlgorithmTabRoot.GetInstance(path);
		if (obj is AddressButtonControl addressButtonControl)
		{
			if (!addressButtonControl.IsEnable)
			{
				return;
			}
			addCommunicateAddress.SoftElementAddress = addressButtonControl.Index + int.Parse(addressButtonControl.Owner.AddressContent);
			if (!addCommunicateAddress.SetSoftElementAddress())
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_MaxRegisterOver"), MessageButtons.Normal, MessageIcons.Error);
				return;
			}
		}
		CommunicationDeviceMgr.Instance.SetAddressEvent(addCommunicateAddress.DeviceAddressAlgorithmTabItems);
		WindowManager.ShowDialog("AddCommunicationAddressDlg", addCommunicateAddress);
	}

	public void AddressClickedCmdExecute(object obj)
	{
		if (obj == null)
		{
			return;
		}
		int tempId = -1;
		AddCommunicateAddress addCommunicateAddress = new AddCommunicateAddress();
		string moduleName = ModuleName;
		string path = CurrentPathHelper.Instance.GetCurrentPath() + "\\Module\\" + moduleName + "\\" + moduleName + "AddressAlgorithmTab.xml";
		if (!File.Exists(path))
		{
			path = CurrentPathHelper.Instance.GetCurrentPath() + "\\GateWay\\Module\\" + moduleName + "\\" + moduleName + "AddressAlgorithmTab.xml";
			if (!File.Exists(path))
			{
				return;
			}
		}
		addCommunicateAddress.DeviceAddressAlgorithmTabItems = AlgorithmTabRoot.GetInstance(path);
		if (obj is AddressControl addressControl)
		{
			tempId = addressControl.DataSource.AddressId;
			addCommunicateAddress.GetValue(nNodeID, addressControl.DataSource.AddressId);
			addressOldInfo = addressControl.DataSource;
			addCommunicateAddress.AddressID = addressControl.DataSource.AddressId;
		}
		else if (obj is AddressNameControl addressNameControl)
		{
			tempId = addressNameControl.AddressID;
			addCommunicateAddress.GetValue(nNodeID, addressNameControl.AddressID);
			addCommunicateAddress.AddressID = addressNameControl.AddressID;
		}
		if (tempId >= 0)
		{
			CommunicationAddress communicationAddress = EnumEntrysA.FirstOrDefault((CommunicationAddress p) => p.nNodeID == tempId);
			addCommunicateAddress.DeviceAddressAlgorithmTabItems.Owner = communicationAddress;
			communicationAddress.AlgorithmItems = addCommunicateAddress.DeviceAddressAlgorithmTabItems;
			addCommunicateAddress.IsAdd = false;
			addCommunicateAddress.AddressName = communicationAddress.Name;
			addCommunicateAddress.oldAddressP = addCommunicateAddress.GetSoftElementAddress();
			addCommunicateAddress.oldAddressNum = addCommunicateAddress.GetSoftElementNum();
			RecoverAssociatedAdr(tempId, addCommunicateAddress.DeviceAddressAlgorithmTabItems);
			WindowManager.ShowDialog("AddCommunicationAddressDlg", addCommunicateAddress);
			communicationAddress.SoftElementNum = addCommunicateAddress.GetSoftElementNum();
		}
	}

	private void AddressHistoryDataCmdExecute(object obj)
	{
		if (obj == null)
		{
			return;
		}
		int tempID = -1;
		if (obj is AddressControl addressControl)
		{
			tempID = addressControl.DataSource.AddressId;
		}
		else if (obj is int)
		{
			tempID = (int)obj;
		}
		if (tempID >= 0)
		{
			AddressRecvRecord addressRecvRecord = new AddressRecvRecord(EnumEntrysA.FirstOrDefault((CommunicationAddress p) => p.nNodeID == tempID));
			addressRecvRecord.IsHexShow = CommunicationDeviceMgr.Instance.IsHexShow;
			WindowManager.ShowDialog("AddressRecvRecordDlg", addressRecvRecord);
		}
	}

	public void ClearCmdExecute()
	{
		if (DialogResult.Ok == SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ClearAllAddress"), MessageButtons.OkOrCancel, MessageIcons.Question))
		{
			List<string> list = new List<string>();
			for (int i = 0; i < EnumEntrysA.Count; i++)
			{
				list.Add(EnumEntrysA[i].nNodeID.ToString());
			}
			for (int j = 0; j < list.Count; j++)
			{
				RemoveAddress(list[j]);
			}
			addressDataSet.ClearAll();
		}
	}

	public void SendTestCmdExecute()
	{
		SendDataAddress.Instance.Show(this);
	}

	public void DataSynCmdExecute()
	{
		if (!IsConnected)
		{
			SevMessageBox.Show("Lang_InfoTips", "Lang_OpenCommDev", MessageButtons.Normal, MessageIcons.Error);
			return;
		}
		for (int i = 0; i < EnumEntrysA.Count; i++)
		{
			string paramValue = "";
			if (GatewaySdkManager.Instance.GW_GetModuleParam(nNodeID, "PollEnable", ref paramValue, EnumEntrysA[i].nNodeID) != 0 || !(paramValue.ToLower() != "true"))
			{
				continue;
			}
			int num = ((EnumEntrysA[i].SoftElementNum > 0) ? EnumEntrysA[i].SoftElementNum : 256);
			byte[] dataByte = new byte[2 * num];
			int readCode = GatewaySdkManager.Instance.GW_ReadData((uint)nNodeID, (uint)EnumEntrysA[i].nNodeID, 2 * num, ref dataByte);
			if (readCode == 0)
			{
				string text = CommonTool.ByteToCanReadStr(dataByte.ToArray(), dataByte.Length);
				LogHelper.objLog.Info("DeviceID:" + nNodeID + "  AddressID:" + i + "  获取读写数据成功:" + text);
				if (TryFormatByValueType(EnumEntrysA[i], dataByte, ref text))
				{
					LogHelper.objLog.Info("DeviceID:" + nNodeID + "  AddressID:" + i + "  按数据类型解码:" + text);
				}
				if (!string.IsNullOrEmpty(text))
				{
					EnumEntrysA[i].UpdataAddressInfo(text, isSyn: true);
				}
			}
			else
			{
				// 原件只在成功时刷新界面，读失败没有任何反馈，现象就是「点了数据同步没反应」。
				// 失败必须可见：日志给设备号/地址号/错误码，界面在地址行显示失败原因。
				LogHelper.objLog.Error($"[通信设备] 数据同步失败 设备={nNodeID} 地址={EnumEntrysA[i].nNodeID} 错误码=0x{readCode:X8}");
				EnumEntrysA[i].UpdataAddressInfo($"读取失败(0x{readCode:X8})", isSyn: true);
			}
		}
	}

	/// <summary>
	/// 按地址声明的数据类型把读回字节格式化为可读文本。
	/// 只对声明了 <c>ValueType</c> 的地址生效（当前为 OPC UA 类设备：Bool/Int16/…/Double/String/ByteString）；
	/// 寄存器类设备没有该参数，保持原厂的十六进制字节串显示。
	/// 返回 true 表示已按类型解码，<paramref name="text"/> 被替换。
	/// </summary>
	private bool TryFormatByValueType(CommunicationAddress address, byte[] bytes, ref string text)
	{
		if (bytes == null || bytes.Length == 0)
		{
			return false;
		}
		string typeText = "";
		if (GatewaySdkManager.Instance.GW_GetModuleParam(nNodeID, "ValueType", ref typeText, address.nNodeID) != 0
			|| !int.TryParse(typeText, out int valueType))
		{
			return false;
		}
		int arrayLength = 1;
		string lengthText = "";
		if (GatewaySdkManager.Instance.GW_GetModuleParam(nNodeID, "ArrayLength", ref lengthText, address.nNodeID) == 0
			&& int.TryParse(lengthText, out int parsedLength) && parsedLength > 0)
		{
			arrayLength = parsedLength;
		}
		text = SevOpcUaValueCodec.FormatForDisplay(bytes, valueType, arrayLength);
		return true;
	}

	public void CutOffRecv()	{
		int num = 0;
		while (RecvLen > 8192)
		{
			RecvLen -= ChszRecvRecord[num].Count;
			ChszRecvRecord.RemoveAt(num);
			ChszRecvTime.RemoveAt(num);
		}
	}

	public void ShowRecvMsg(byte[] curBytes)
	{
		if (curBytes == null || curBytes.Length == 0)
		{
			return;
		}
		if (ChszRecvRecord == null)
		{
			ChszRecvRecord = new List<List<byte>>();
		}
		List<byte> list = new List<byte>();
		list = curBytes.ToList();
		lock (CommunicationDeviceMgr.lockObj)
		{
			string item = DateTime.Now.ToString("yyyy-MM-dd  HH:mm:ss\\:fff");
			if (ChszRecvTime == null)
			{
				ChszRecvTime = new List<string>();
			}
			if (ChszRecvRecord.Count >= 200)
			{
				RecvLen -= ChszRecvRecord[0].Count;
				ChszRecvRecord.RemoveAt(0);
				ChszRecvTime.RemoveAt(0);
				isUpdata = false;
			}
			ChszRecvRecord.Add(list);
			if (ChszRecvTime.Count < ChszRecvRecord.Count)
			{
				ChszRecvTime.Add(item);
			}
			RecvLen += list.Count;
			if (RecvLen > 8192)
			{
				CutOffRecv();
				isUpdata = false;
			}
		}
		if (!CommunicationDeviceMgr.IsSev || CommunicationDeviceMgr.IsShowMsg)
		{
			if (isUpdata)
			{
				UpdateShowText();
			}
			else
			{
				ShowTypeChanged(CommunicationDeviceMgr.Instance.IsHexShow);
			}
		}
	}

	public void UpdateShowText()
	{
		if (!isUpdata)
		{
			ShowTypeChanged(CommunicationDeviceMgr.Instance.IsHexShow);
			return;
		}
		lock (CommunicationDeviceMgr.lockObj)
		{
			if (ChszRecvRecord == null)
			{
				return;
			}
			if (CommunicationDeviceMgr.Instance.IsHexShow)
			{
				for (int i = updataIndex; i < ChszRecvRecord.Count; i++)
				{
					RecvMsgRecordLen = ChszRecvRecord[i].Count;
					RecvMsgRecord = RecvMsgRecord + "#" + (i + 1) + " [" + ChszRecvTime[i] + "] ";
					RecvMsgRecord += CommonTool.ByteToHexStr(ChszRecvRecord[i].ToArray(), RecvMsgRecordLen, " ");
					RecvMsgRecord += Environment.NewLine;
				}
			}
			else
			{
				for (int j = updataIndex; j < ChszRecvRecord.Count; j++)
				{
					RecvMsgRecordLen = ChszRecvRecord[j].Count;
					RecvMsgRecord = RecvMsgRecord + "#" + (j + 1) + " [" + ChszRecvTime[j] + "] ";
					RecvMsgRecord += CommonTool.ByteToStr(ChszRecvRecord[j].ToArray(), RecvMsgRecordLen);
					RecvMsgRecord += Environment.NewLine;
				}
			}
			updataIndex = ChszRecvRecord.Count;
		}
	}

	public void ShowTypeChanged(bool isHexShow)
	{
		lock (CommunicationDeviceMgr.lockObj)
		{
			if (ChszRecvRecord == null)
			{
				return;
			}
			string text = string.Empty;
			if (isHexShow)
			{
				for (int i = 0; i < ChszRecvRecord.Count; i++)
				{
					RecvMsgRecordLen = ChszRecvRecord[i].Count;
					text = text + "#" + (i + 1) + " [" + ChszRecvTime[i] + "] ";
					text += CommonTool.ByteToHexStr(ChszRecvRecord[i].ToArray(), RecvMsgRecordLen, " ");
					text += Environment.NewLine;
				}
			}
			else
			{
				for (int j = 0; j < ChszRecvRecord.Count; j++)
				{
					RecvMsgRecordLen = ChszRecvRecord[j].Count;
					text = text + "#" + (j + 1) + " [" + ChszRecvTime[j] + "] ";
					text += CommonTool.ByteToStr(ChszRecvRecord[j].ToArray(), RecvMsgRecordLen);
					text += Environment.NewLine;
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				RecvMsgRecord = text;
				updataIndex = ChszRecvRecord.Count;
				isUpdata = true;
			}
		}
	}

	public virtual int AddAddress(CommunicationAddress communicationAddress, int softNum, int softAddress)
	{
		try
		{
			int nAddressId = 0;
			int num = GatewaySdkManager.Instance.GW_AddModuleAddress((uint)nNodeID, communicationAddress.Name, ref nAddressId);
			if (num == 0)
			{
				communicationAddress.nNodeID = nAddressId;
				EnumEntrysA.Add(communicationAddress);
				CurAddressNum = EnumEntrysA.Count;
				AddressObject addressObject = new AddressObject();
				addressObject.NameA = communicationAddress.DisplayName;
				addressObject.CurrentMsgA = "";
				addressObject.nNodeID = communicationAddress.nNodeID;
				addressObject.IndexA = AddressParams.Count + 1;
				AddressParams.Add(addressObject);
				communicationAddress.Parent = this;
				communicationAddress.nParentNodeID = nNodeID;
				communicationAddress.Index = EnumEntrysA.Count - 1;
				CommunicationDeviceMgr.Instance.UpdateEventBindAddress(nNodeID, communicationAddress.nNodeID, null, CommDeviceOperate.AddAddress);
				IsExpanded = true;
				isSelected = true;
				communicationAddress.AlgorithmItems.InitItemsValueUnit();
				CommunicationDeviceMgr.Instance.UpdateAssociationDic(0, 0, nAddressId, CommunicationDeviceMgr.AssociateDicType.AddAdr);
				string paramValue = "";
				num = GatewaySdkManager.Instance.GW_GetModuleParam(nNodeID, "AssociatedAddress", ref paramValue, nAddressId);
				int result = -1;
				if (int.TryParse(paramValue, out result) && result > 0)
				{
					CommunicationDeviceMgr.Instance.UpdateAssociationDic(result, 0, nAddressId, CommunicationDeviceMgr.AssociateDicType.AssociateChange);
				}
				string paramValue2 = "";
				if (GatewaySdkManager.Instance.GW_GetModuleParam(nNodeID, "PollEnable", ref paramValue2, nAddressId) == 0)
				{
					communicationAddress.SoftElementNum = softNum;
					AddressInfo addressInfo = new AddressInfo
					{
						AddressNum = softNum,
						AddressName = communicationAddress.DisplayName,
						AddressToolTips = communicationAddress.DisplayName,
						AddressId = nAddressId,
						AddressType = GetAddressColor(nAddressId)
					};
					int num2 = AddAddressToGrid(addressInfo, softAddress);
					if (num2 != 0)
					{
						RemoveAddress(nAddressId.ToString());
						switch (num2)
						{
						case 1:
							SevMessageBox.Show(AppLocalizationService.GetLang("Lang_AddressConflict"), MessageButtons.Normal, MessageIcons.Error);
							break;
						case 2:
							SevMessageBox.Show(AppLocalizationService.GetLang("Lang_AddressError"), MessageButtons.Normal, MessageIcons.Error);
							break;
						}
						return -1;
					}
				}
			}
			else
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_AddAddressFailed") + ",ErrorCode:" + ErrorCodeInfo.GetErrorInfo(num), MessageButtons.Normal, MessageIcons.Error);
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("添加模块失败,异常信息:" + ex.ToString());
		}
		return 0;
	}

	public int AddAddressToGrid(AddressInfo addressInfo, int registerAddress)
	{
		if (addressDataSet.AddressList == null)
		{
			addressDataSet.AddressList = new List<AddressInfo>();
		}
		if (addressDataSet != null)
		{
			int num = ((style != AddressStyle.LIST_STYLE) ? addressDataSet.HeadAddress : 0);
			addressInfo.RegisterAddress = registerAddress;
			addressInfo.AddressIndex = (registerAddress - num) % 10;
			addressInfo.AddressRow = (registerAddress - num) / 10;
			addressInfo.AddressRowSpan = (addressInfo.AddressIndex + addressInfo.AddressNum + 9) / 10;
			addressDataSet.AddressList.Add(addressInfo);
			return addressDataSet.AddAddressInfo(addressInfo);
		}
		return 2;
	}

	public void DeleteAddressFromGrid(AddressInfo addressInfo)
	{
		if (addressDataSet != null)
		{
			addressDataSet.DeleteAddress(addressInfo);
		}
	}

	public bool ModifyAddressInfo(int addressId, int softElementNum, int softAddress, int oldsoftElementNum, int oldsoftAddress, bool isChangePosition = true)
	{
		CommunicationAddress communicationAddress = EnumEntrysA.FirstOrDefault((CommunicationAddress p) => p.nNodeID == addressId);
		AddressInfo addressInfo = new AddressInfo
		{
			AddressNum = softElementNum,
			AddressName = communicationAddress.DisplayName,
			AddressToolTips = communicationAddress.DisplayName,
			AddressId = addressId,
			AddressType = GetAddressColor(addressId),
			RegisterAddress = softAddress
		};
		int num = ((style != AddressStyle.LIST_STYLE) ? addressDataSet.HeadAddress : 0);
		addressInfo.AddressIndex = (softAddress - num) % 10;
		addressInfo.AddressRow = (softAddress - num) / 10;
		addressInfo.AddressRowSpan = (addressInfo.AddressIndex + addressInfo.AddressNum + 9) / 10;
		int num2 = CheckGridVisible(addressInfo, softElementNum, softAddress);
		if (num2 != 0)
		{
			switch (num2)
			{
			case 2:
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_AddressError"), MessageButtons.Normal, MessageIcons.Error);
				break;
			case 1:
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_AddressConflict"), MessageButtons.Normal, MessageIcons.Error);
				break;
			}
			if (oldsoftElementNum > 0 && oldsoftAddress >= 0)
			{
				GatewaySdkManager.Instance.GW_SetModuleParam(nNodeID, "SoftElementNum", oldsoftElementNum.ToString(), addressId);
				GatewaySdkManager.Instance.GW_SetModuleParam(nNodeID, "RegisterNum", oldsoftElementNum.ToString(), addressId);
				GatewaySdkManager.Instance.GW_SetModuleParam(nNodeID, "SoftElementAddress", oldsoftAddress.ToString(), addressId);
				GatewaySdkManager.Instance.GW_SetModuleParam(nNodeID, "RegisterAddress", oldsoftAddress.ToString(), addressId);
			}
			return false;
		}
		communicationAddress.SoftElementNum = softElementNum;
		addressDataSet.ModifyAddressInfo(addressOldInfo, addressInfo);
		return true;
	}

	public int GetAddressColor(int addressId)
	{
		int result = 1;
		string paramValue = "";
		GatewaySdkManager.Instance.GW_GetModuleParam(nNodeID, "PollEnable", ref paramValue, addressId);
		if (paramValue.ToLower() != "true")
		{
			string paramValue2 = "";
			GatewaySdkManager.Instance.GW_GetModuleParam(nNodeID, "AssociatedAddress", ref paramValue2, addressId);
			int result2 = -1;
			if (int.TryParse(paramValue2, out result2))
			{
				if (result2 > 0)
				{
					return 2;
				}
				return 0;
			}
		}
		return result;
	}

	public virtual bool CheckAddressName(string addressName)
	{
		foreach (CommunicationAddress item in EnumEntrysA)
		{
			if (item.Name == addressName)
			{
				return false;
			}
		}
		return true;
	}

	public int CheckGridVisible(AddressInfo info, int softNum, int softAddress)
	{
		if (style == AddressStyle.LIST_STYLE)
		{
			return 0;
		}
		if (addressDataSet == null || softNum < 0 || softAddress < 0 || softAddress < addressDataSet.HeadAddress)
		{
			return 2;
		}
		int headAddress = addressDataSet.HeadAddress;
		info.AddressIndex = (softAddress - headAddress) % 10;
		info.AddressRow = (softAddress - headAddress) / 10;
		return addressDataSet.CheckGridVisible(info);
	}

	public virtual int RemoveAddress(string addressID)
	{
		CommunicationAddress objAddress = EnumEntrysA.FirstOrDefault((CommunicationAddress p) => p.NodeID == addressID);
		if (objAddress == null)
		{
			return -1;
		}
		EnumEntrysA.Remove(objAddress);
		CurAddressNum = EnumEntrysA.Count;
		AddressObject addressObject = AddressParams.FirstOrDefault((AddressObject p) => p.nNodeID == objAddress.nNodeID);
		if (addressObject != null)
		{
			AddressParams.Remove(addressObject);
			for (int num = 0; num < AddressParams.Count; num++)
			{
				AddressParams[num].IndexA = num + 1;
			}
		}
		string paramValue = "";
		int num2 = GatewaySdkManager.Instance.GW_GetModuleParam(nNodeID, "PollEnable", ref paramValue, int.Parse(addressID));
		string paramValue2 = "";
		num2 = GatewaySdkManager.Instance.GW_GetModuleParam(nNodeID, "AssociatedAddress", ref paramValue2, int.Parse(addressID));
		int result = -1;
		if (GatewaySdkManager.Instance.GW_DeleteModuleAddress((uint)nNodeID, uint.Parse(addressID)) != 0)
		{
			EnumEntrysA.Add(objAddress);
			CurAddressNum = EnumEntrysA.Count;
			if (addressObject != null)
			{
				AddressParams.Add(addressObject);
				for (int num3 = 0; num3 < AddressParams.Count; num3++)
				{
					AddressParams[num3].IndexA = num3 + 1;
				}
			}
			objAddress.Parent = this;
			return -1;
		}
		int keyId = ((paramValue.ToLower() == "true") ? 1 : 0);
		if (num2 == 0 && int.TryParse(paramValue2, out result))
		{
			CommunicationDeviceMgr.Instance.UpdateAssociationDic(keyId, result, int.Parse(addressID), CommunicationDeviceMgr.AssociateDicType.DeleteAdr);
		}
		CommunicationDeviceMgr.Instance.UpdateEventBindAddress(nNodeID, objAddress.nNodeID, null, CommDeviceOperate.DeleteAddress);
		CommunicationDeviceMgr.Instance.UpdataHeartBind(objAddress.DisplayName, isDelete: true, null, (objAddress.Parent as CommunicationDevice).DisplayName);
		UpdataAssociatedAddress(isDelete: true, objAddress.nNodeID);
		for (int num4 = 0; num4 < EnumEntrysA.Count; num4++)
		{
			EnumEntrysA[num4].Index = num4;
		}
		return 0;
	}

	public AddressDataSetBase GetAddressDataSet()
	{
		Category category = (Category)((AlgorithmItems.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_PLCAddress"));
		if (category == null)
		{
			return null;
		}
		AddressDataSetBase result = null;
		foreach (object item in category.ItemsA)
		{
			if (item is NameValueItem nameValueItem)
			{
				if (nameValueItem is AddressDataSet)
				{
					result = nameValueItem as AddressDataSet;
					break;
				}
				if (nameValueItem is AddressDataSetA)
				{
					result = nameValueItem as AddressDataSetA;
					break;
				}
			}
		}
		return result;
	}

	internal void HeadAddressChanged(int value, int oldValue)
	{
		if (addressDataSet == null)
		{
			return;
		}
		bool isAdd = ((value > addressDataSet.HeadAddress) ? true : false);
		List<int> outId = new List<int>();
		if (addressDataSet.CheckHeadChangedID(value, isAdd, ref outId))
		{
			if (!ConfirmToDelete(isHead: true, oldValue))
			{
				return;
			}
			foreach (int item in outId)
			{
				RemoveAddress(item.ToString());
			}
			addressDataSet.DeleteInfoBatch(outId);
		}
		addressDataSet.HeadAddressChanged(value);
	}

	internal void RegisterNumChanged(int value, int oldValue)
	{
		if (addressDataSet == null)
		{
			return;
		}
		if (value < addressDataSet.RegisterNum)
		{
			List<int> outId = new List<int>();
			if (addressDataSet.addressGrid.CheckRegisterChangedID(value, ref outId))
			{
				if (!ConfirmToDelete(isHead: false, oldValue))
				{
					return;
				}
				foreach (int item in outId)
				{
					RemoveAddress(item.ToString());
				}
				addressDataSet.DeleteInfoBatch(outId);
			}
		}
		addressDataSet.RegisterNumChanged(value);
	}

	private bool ConfirmToDelete(bool isHead, int oldValue)
	{
		if (DialogResult.Ok != SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ConfirmDeleteAddress"), MessageButtons.OkOrCancel, MessageIcons.Question))
		{
			Category category = (Category)((AlgorithmItems.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_PLCAddress"));
			if (category == null)
			{
				return true;
			}
			string paramName = (isHead ? "HeadAddress" : "RegisterNum");
			GatewaySdkManager.Instance.GW_SetModuleParam(nNodeID, paramName, oldValue.ToString());
			if (category.ItemsA.ToList().Find((object p) => (p as NameValueItem).Name == paramName) is NameValueItem nameValueItem)
			{
				(nameValueItem as Integer).CurValueA = oldValue;
			}
			return false;
		}
		return true;
	}

	internal void CommunicationTypeChanged()
	{
		int num = 0;
		Category category = (Category)((AlgorithmItems.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_Com Param" || (x as Category).NameA == "通信参数"));
		if (category == null)
		{
			return;
		}
		foreach (object item in category.ItemsA)
		{
			if ((item as NameValueItem).CustomVisibleA)
			{
				num++;
			}
		}
		Category category2 = (Category)((AlgorithmItems.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_PLCAddress"));
		if (category2 != null)
		{
			foreach (object item2 in category2.ItemsA)
			{
				if (!(item2 is AddressDataSet) && (item2 as NameValueItem).CustomVisibleA)
				{
					num++;
				}
			}
		}
		if (addressDataSet != null)
		{
			int num2 = 5 - (num + 1) / 2;
			addressDataSet.AddressHeightA = (double)(num2 * 35) + addressDataSet.BaseHeight;
			if (num2 < 0)
			{
				addressDataSet.AddressHeightA = addressDataSet.BaseHeight;
			}
		}
	}

	public ObservableCollection<object> GetCurrentAddress(int id = 0, List<NameValueItem> associateAddressRule = null)
	{
		ObservableCollection<object> observableCollection = new ObservableCollection<object>();
		EnumEntry item = new EnumEntry
		{
			DisplayName = AppLocalizationService.GetLang("Lang_PlzChoose"),
			Value = 0
		};
		observableCollection.Add(item);
		foreach (CommunicationAddress item4 in EnumEntrysA)
		{
			if (item4.nNodeID == id || !item4.IsPollEnable)
			{
				continue;
			}
			bool flag = true;
			List<NameValueItem> associateAddressRule2 = CommunicationAddress.GetAssociateAddressRule(item4.AlgorithmItems);
			if (associateAddressRule2 != null && associateAddressRule2.Count > 0 && associateAddressRule != null && Enumerable.Count(associateAddressRule) > 0)
			{
				foreach (NameValueItem item2 in associateAddressRule2)
				{
					NameValueItem nameValueItem = associateAddressRule.FirstOrDefault((NameValueItem t) => t.NameA == item2.NameA);
					if (nameValueItem != null && nameValueItem.Value != item2.Value)
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				EnumEntry item3 = new EnumEntry
				{
					DisplayName = item4.DisplayNameA,
					Value = item4.nNodeID,
					ReservedProperty = item4
				};
				observableCollection.Add(item3);
			}
		}
		return observableCollection;
	}

	public void UpdataAssociatedAddress(bool isDelete = false, int changedId = -1)
	{
		foreach (CommunicationAddress item in EnumEntrysA)
		{
			string paramValue = "";
			GatewaySdkManager.Instance.GW_GetModuleParam(nNodeID, "AssociatedAddress", ref paramValue, item.nNodeID);
			if (isDelete && changedId.ToString() == paramValue)
			{
				GatewaySdkManager.Instance.GW_SetModuleParam(nNodeID, "AssociatedAddress", "0", item.nNodeID);
			}
		}
	}

	public void RecoverAssociatedAdr(int id = -1, AlgorithmTabRoot root = null)
	{
		if (id <= 0 || root == null)
		{
			return;
		}
		Category category = (Category)((root.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_Com Param"));
		if (category == null)
		{
			return;
		}
		object obj = category.ItemsA.FirstOrDefault((object p) => p is NameValueItem && (p as NameValueItem).Name == "PollEnable");
		if (obj != null && obj is SunEyeVision.GateWay.XmlParser.ParamTab.Boolean boolean)
		{
			boolean.OnValueChanged += CommunicationDeviceMgr.Instance.PollStatus_OnValueChanged;
		}
		List<NameValueItem> addressAssociateAddressRule = CommunicationAddress.GetAssociateAddressRule(root);
		object obj2 = category.ItemsA.FirstOrDefault((object p) => p is NameValueItem && (p as NameValueItem).Name == "AssociatedAddress");
		if (obj2 == null)
		{
			return;
		}
		EnumEntryAdr adr = obj2 as EnumEntryAdr;
		if (adr == null)
		{
			return;
		}
		adr.EnumEntrysA = GetCurrentAddress(id, addressAssociateAddressRule);
		adr.OnValueChanged += CommunicationDeviceMgr.Instance.AssociatedList_OnValueChanged;
		string paramValue = "";
		if (GatewaySdkManager.Instance.GW_GetModuleParam(nNodeID, "AssociatedAddress", ref paramValue, id) != 0)
		{
			return;
		}
		List<NameValueItem> list = addressAssociateAddressRule;
		if (list != null && Enumerable.Count(list) > 0)
		{
			foreach (NameValueItem item in addressAssociateAddressRule)
			{
				item.OnCurValueChanged += (object sender, EventArgs e) =>
				{
					UpdateRecoverAssociatedAdr(root, adr, addressAssociateAddressRule);
				};
			}
		}
		if (adr.Value != paramValue)
		{
			adr.Value = paramValue;
		}
		else if (!(paramValue == "0"))
		{
			object obj3 = category.ItemsA.FirstOrDefault((object p) => p is NameValueItem && (p as NameValueItem).Name == "PollEnable");
			if (obj3 != null && obj3 is SunEyeVision.GateWay.XmlParser.ParamTab.Boolean boolean2)
			{
				boolean2.CustomVisibleA = false;
				boolean2.CurValueA = false;
			}
		}
	}

	public void UpdateRecoverAssociatedAdr(AlgorithmTabRoot root, EnumEntryAdr adr, List<NameValueItem> associateAddressRule)
	{
		adr.EnumEntrysA = GetCurrentAddress(0, associateAddressRule);
		adr.CurValueA = 0;
		adr.OnPropertyChanged("CurValueA");
		ObservableCollection<AddressObject> addressParams = AddressParams;
		if (addressParams == null || addressParams.Count <= 0 || root.Owner == null || !(root.Owner is CommunicationAddress communicationAddress))
		{
			return;
		}
		CommunicationDevice communicationDevice = communicationAddress.Parent as CommunicationDevice;
		foreach (AddressObject addressParam in AddressParams)
		{
			string paramValue = "";
			if (GatewaySdkManager.Instance.GW_GetModuleParam(communicationDevice.nNodeID, "AssociatedAddress", ref paramValue, addressParam.nNodeID) == 0 && paramValue == communicationAddress.nNodeID.ToString())
			{
				GatewaySdkManager.Instance.GW_SetModuleParam(communicationDevice.nNodeID, "AssociatedAddress", "0", addressParam.nNodeID);
			}
		}
	}

	public void UpdateAddressType(List<int> addressIdList, int type = 0)
	{
		foreach (int addressId in addressIdList)
		{
			EnumEntrysA.FirstOrDefault((CommunicationAddress p) => p.NodeID == addressId.ToString())?.UpdateAddressType(type);
		}
	}

	public void InitAssociatedDic()
	{
		foreach (int item in EnumEntrysA.Select((CommunicationAddress p) => p.nNodeID).ToList())
		{
			AssociationDic.Add(item, new List<int>());
		}
		foreach (CommunicationAddress item2 in EnumEntrysA)
		{
			string paramValue = "";
			GatewaySdkManager.Instance.GW_GetModuleParam(nNodeID, "AssociatedAddress", ref paramValue, item2.nNodeID);
			int result = -1;
			if (int.TryParse(paramValue, out result) && result > 0 && AssociationDic.Keys.Contains(result) && !AssociationDic[result].Contains(item2.nNodeID))
			{
				AssociationDic[result].Add(item2.nNodeID);
			}
		}
	}

	public AddressStyle GetAddressStyle()
	{
		Category category = (Category)((AlgorithmItems.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_PLCAddress"));
		if (category == null)
		{
			return AddressStyle.GRID_STYLE;
		}
		if (category.ItemsA.ToList().Find((object p) => p is AddressDataSetA) != null)
		{
			return AddressStyle.LIST_STYLE;
		}
		return AddressStyle.GRID_STYLE;
	}

	public void Dispose()
	{
		foreach (CommunicationAddress item in EnumEntrysA)
		{
			item.Dispose();
		}
		if (AlgorithmItems == null)
		{
			return;
		}
		Category category = (Category)((AlgorithmItems.TabsA?[0] as Tab).CategorysA?.FirstOrDefault((object x) => (x as Category).NameA == "Tab_PLCAddress"));
		if (category != null)
		{
			object obj = category.ItemsA.FirstOrDefault((object p) => p is NameValueItem && (p as NameValueItem).Name == "HeadAddress");
			if (obj != null && obj is Integer integer)
			{
				integer.OnValueChanged -= CommunicationDeviceMgr.Instance.HeadAddressChanged;
			}
			object obj2 = category.ItemsA.FirstOrDefault((object p) => p is NameValueItem && (p as NameValueItem).Name == "RegisterNum");
			if (obj2 != null && obj2 is Integer integer2)
			{
				integer2.OnValueChanged -= CommunicationDeviceMgr.Instance.RegisterNumChanged;
			}
			object obj3 = category.ItemsA.FirstOrDefault((object p) => p is NameValueItem && (p as NameValueItem).Name == "Communicationmode");
			if (obj3 != null && obj3 is Enumeration enumeration)
			{
				enumeration.OnSelectChanged -= CommunicationDeviceMgr.Instance.CommunicationTypeChanged;
			}
		}
	}

	public bool PortInUse(int port, string ModuleName)
	{
		bool result = false;
		IPGlobalProperties iPGlobalProperties = IPGlobalProperties.GetIPGlobalProperties();
		IPEndPoint[] array = null;
		if (ModuleName == "TcpServerModule")
		{
			array = iPGlobalProperties.GetActiveTcpListeners();
		}
		else if (ModuleName == "UdpModule")
		{
			array = iPGlobalProperties.GetActiveUdpListeners();
		}
		if (array != null)
		{
			IPEndPoint[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (array2[i].Port == port)
				{
					result = true;
					break;
				}
			}
			array = null;
		}
		iPGlobalProperties = null;
		return result;
	}
}
