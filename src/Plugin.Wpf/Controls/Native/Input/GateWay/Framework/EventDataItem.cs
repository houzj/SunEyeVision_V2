using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class EventDataItem : NotifyPropertyChangedBaseNode
{
	public int CurBindDeviceId = -1;

	private bool curBindDeviceChange = true;

	private bool curBindeAddressChange = true;

	public Enumeration _bindDevice;

	public int CurBindAddressId = -1;

	private Enumeration _bindAddress;

	private bool _isReceiveType;

	private bool _isSendType;

	private bool _isGetEventList;

	private string name;

	public ObservableCollection<ParamObject> _InputParams = new ObservableCollection<ParamObject>();

	public ObservableCollection<ParamObject> _OutputParams = new ObservableCollection<ParamObject>();

	private bool isSelected;

	public bool IsParseWayValuechange;

	private GateWay.XmlParser.ParamTab.String eventMark;

	public Dictionary<string, GatewaySdkDefine.GW_PF_eFIELD_TYPE> ValueTypeDict = new Dictionary<string, GatewaySdkDefine.GW_PF_eFIELD_TYPE>
	{
		{
			"int",
			GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT
		},
		{
			"float",
			GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT
		},
		{
			"string",
			GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING
		},
		{
			"byte",
			GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE
		}
	};

	public Dictionary<CompareType, GatewaySdkDefine.GW_PF_eCOMPARE_TYPE> CompareTypeDict = new Dictionary<CompareType, GatewaySdkDefine.GW_PF_eCOMPARE_TYPE>
	{
		{
			CompareType.Equal,
			GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_EQUAL
		},
		{
			CompareType.NotEqual,
			GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_NOEQUAL
		},
		{
			CompareType.NotCompare,
			GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_NO_COMPARE
		},
		{
			CompareType.UpTrigger,
			GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_UP
		},
		{
			CompareType.DownTrigger,
			GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_DOWN
		},
		{
			CompareType.ChangeTo,
			GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_CHANGE
		}
	};

	public Dictionary<ProcessType, GatewaySdkDefine.GW_PF_HANDLE_TYPE> HandleWayDict = new Dictionary<ProcessType, GatewaySdkDefine.GW_PF_HANDLE_TYPE>
	{
		{
			ProcessType.String,
			GatewaySdkDefine.GW_PF_HANDLE_TYPE.TYPE_STRING
		},
		{
			ProcessType.Byte,
			GatewaySdkDefine.GW_PF_HANDLE_TYPE.TYPE_BYTES
		},
		{
			ProcessType.Script,
			GatewaySdkDefine.GW_PF_HANDLE_TYPE.TYPE_SCRIPT
		}
	};

	public Dictionary<ProcessMethod, GatewaySdkDefine.GW_PF_RECV_EVENT_TYPE> RecvEventWayDict = new Dictionary<ProcessMethod, GatewaySdkDefine.GW_PF_RECV_EVENT_TYPE>
	{
		{
			ProcessMethod.ProtocolPrase,
			GatewaySdkDefine.GW_PF_RECV_EVENT_TYPE.RECV_TYPE_ANALYSIS
		},
		{
			ProcessMethod.ProtocolAssembly,
			GatewaySdkDefine.GW_PF_RECV_EVENT_TYPE.RECV_TYPE_ASSEMBLE
		}
	};

	public Dictionary<ProcessMethod, GatewaySdkDefine.SEND_EVENT_TYPE> SendEventWayDict = new Dictionary<ProcessMethod, GatewaySdkDefine.SEND_EVENT_TYPE>
	{
		{
			ProcessMethod.DirectOutput,
			GatewaySdkDefine.SEND_EVENT_TYPE.EVENT_TYPETYPE_ONE
		},
		{
			ProcessMethod.AssemblyOutput,
			GatewaySdkDefine.SEND_EVENT_TYPE.EVENT_TYPETYPE_TWO
		}
	};

	private Dictionary<string, string> pubSubRelation = new Dictionary<string, string>();

	private DelegateCommand<string> _AddCommand;

	public const int MaxItemCount = 32;

	private string _recvMsgRecord;

	public bool _isHexShow;

	private int _isInputPass = -1;

	public int ItemIndex { get; set; }

	public int NodeID { get; set; }

	public ProcessMethod EventType { get; set; }

	public ProcessType EventHandleWay { get; set; }

	public Enumeration BindDevice
	{
		get
		{
			if (_bindDevice == null)
			{
				_bindDevice = new Enumeration
				{
					AccessModeA = "O",
					CurValueA = -1
				};
				_bindDevice.OnCurValueChanged += BindDeviceChanged;
			}
			int curValueA = _bindDevice.CurValueA;
			curBindDeviceChange = false;
			_bindDevice.DisplayNameA = AppLocalizationService.GetLang("Lang_BindDevice");
			_bindDevice.DescriptionA = AppLocalizationService.GetLang("Lang_BindDevice");
			_bindDevice.CurValueA = -1;
			_bindDevice.EnumEntrysA = GetAllCommunicateDevice();
			_bindDevice.CurValueA = curValueA;
			curBindDeviceChange = true;
			return _bindDevice;
		}
	}

	public Enumeration BindAddress
	{
		get
		{
			if (_bindAddress == null)
			{
				_bindAddress = new Enumeration
				{
					DisplayNameA = AppLocalizationService.GetLang("Lang_BindAddress"),
					DescriptionA = AppLocalizationService.GetLang("Lang_BindAddress"),
					AccessModeA = "O",
					CurValueA = -1
				};
				_bindAddress.OnCurValueChanged += BindAddressChanged;
			}
			int curValueA = _bindAddress.CurValueA;
			curBindeAddressChange = false;
			_bindAddress.CurValueA = -1;
			_bindAddress.EnumEntrysA = GetAddressByDevice();
			_bindAddress.CurValueA = curValueA;
			curBindeAddressChange = true;
			return _bindAddress;
		}
	}

	public bool IsDisAddress
	{
		get
		{
			if (CurBindDeviceId > -1)
			{
				object obj = CommunicationDeviceMgr.Instance.ItemsA.FirstOrDefault((object x) => (x as CommunicationDevice).nNodeID == CurBindDeviceId);
				if (obj != null)
				{
					return (obj as CommunicationDevice).IsAddAddress;
				}
				return false;
			}
			return false;
		}
	}

	public bool IsReceiveType
	{
		get
		{
			return _isReceiveType;
		}
		set
		{
			if (_isReceiveType != value)
			{
				_isReceiveType = value;
				OnPropertyChanged("IsReceiveType");
			}
			IsSendType = !_isReceiveType;
		}
	}

	public bool IsSendType
	{
		get
		{
			return _isSendType;
		}
		set
		{
			if (_isSendType != value)
			{
				_isSendType = value;
				OnPropertyChanged("IsSendType");
			}
		}
	}

	public bool IsGetEventList
	{
		get
		{
			return _isGetEventList;
		}
		set
		{
			if (_isGetEventList != value)
			{
				_isGetEventList = value;
				OnPropertyChanged("IsGetEventList");
			}
		}
	}

	public string NameA
	{
		get
		{
			return name;
		}
		set
		{
			if (name != value)
			{
				name = value;
				OnPropertyChanged("NameA");
			}
		}
	}

	public string DisplayName
	{
		get
		{
			int num = 0;
			return ((!IsReceiveType) ? (NodeID - 2000) : (NodeID - 1000)) + " " + NameA;
		}
	}

	public ObservableCollection<ParamObject> InputParams
	{
		get
		{
			return _InputParams;
		}
		set
		{
			_InputParams = value;
		}
	}

	public ObservableCollection<ParamObject> OutputParams
	{
		get
		{
			return _OutputParams;
		}
		set
		{
			_OutputParams = value;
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

	public virtual string DisplayType => GetType().Name;

	public GateWay.XmlParser.ParamTab.String EventMark
	{
		get
		{
			if (eventMark == null)
			{
				eventMark = new GateWay.XmlParser.ParamTab.String
				{
					DisplayName = "事件标示",
					Description = "事件标示",
					AccessMode = "O",
					CurValue = "",
					DefaultValue = ""
				};
				eventMark.OnCurValueChanged += BindEventMarkChanged;
			}
			return eventMark;
		}
	}

	public ICommand AddCommand
	{
		get
		{
			if (_AddCommand == null)
			{
				_AddCommand = new DelegateCommand<string>((Action<string>)AddCmdExecute);
			}
			return (ICommand)_AddCommand;
		}
	}

	public string RecvMsgRecord
	{
		get
		{
			return _recvMsgRecord;
		}
		set
		{
			if (_recvMsgRecord != value)
			{
				_recvMsgRecord = value;
				OnPropertyChanged("RecvMsgRecord");
			}
		}
	}

	public bool IsHexShow
	{
		get
		{
			return _isHexShow;
		}
		set
		{
			if (_isHexShow != value)
			{
				_isHexShow = value;
				OnPropertyChanged("IsHexShow");
				CommunicationDeviceMgr.Instance.IsHexShow = value;
			}
		}
	}

	public int IsInputPass
	{
		get
		{
			return _isInputPass;
		}
		set
		{
			if (_isInputPass != value)
			{
				_isInputPass = value;
				OnPropertyChanged("IsInputPass");
			}
		}
	}

	public ICommand ClearCommand { get; set; }

	public ICommand TextBoxScrollToEndCommand { get; set; }

	public ICommand OutputParamsScrollToEndCommand { get; set; }

	public event UpdateEventParamDelegate EventParamChangeCallBack;

	public void AddRelation(string paramKey, string paramVaule)
	{
		if (pubSubRelation.ContainsKey(paramKey))
		{
			pubSubRelation[paramKey] = paramVaule;
		}
		else if (InputParams.FirstOrDefault((ParamObject x) => x.NameA == paramVaule) != null)
		{
			pubSubRelation.Add(paramKey, paramVaule);
		}
	}

	public void DeleteRelation(string paramKey)
	{
		if (pubSubRelation.ContainsKey(paramKey))
		{
			pubSubRelation.Remove(paramKey);
		}
	}

	public bool IsExitRelation(string paramkey)
	{
		return pubSubRelation.ContainsKey(paramkey);
	}

	public List<ParamObject> GetSubOutputParamObject(string paramValue)
	{
		if (!pubSubRelation.ContainsValue(paramValue))
		{
			return null;
		}
		List<string> item = (from p in pubSubRelation
			where p.Value == paramValue
			select p.Key).ToList();
		return OutputParams.Where((ParamObject x) => item.Contains(x.NameA)).ToList();
	}

	private ObservableCollection<object> GetAllCommunicateDevice()
	{
		ObservableCollection<object> observableCollection = new ObservableCollection<object>();
		for (int i = 0; i < CommunicationDeviceMgr.Instance.ItemsA.Count; i++)
		{
			if (CommunicationDeviceMgr.Instance.ItemsA[i] is CommunicationDevice communicationDevice)
			{
				EnumEntry enumEntry = new EnumEntry();
				enumEntry.Name = communicationDevice.Name;
				enumEntry.DisplayName = communicationDevice.DisplayName;
				enumEntry.Description = communicationDevice.DisplayName;
				enumEntry.Value = communicationDevice.nNodeID;
				enumEntry.ReservedProperty = i;
				observableCollection.Add(enumEntry);
			}
		}
		return observableCollection;
	}

	private ObservableCollection<object> GetAddressByDevice()
	{
		ObservableCollection<object> observableCollection = new ObservableCollection<object>();
		if (CurBindDeviceId > -1)
		{
			object obj = CommunicationDeviceMgr.Instance.ItemsA.FirstOrDefault((object x) => (x as CommunicationDevice).nNodeID == CurBindDeviceId);
			if (obj != null && obj is CommunicationDevice { IsAddAddress: not false } communicationDevice)
			{
				for (int num = 0; num < communicationDevice.EnumEntrysA.Count; num++)
				{
					EnumEntry enumEntry = new EnumEntry();
					enumEntry.Name = communicationDevice.EnumEntrysA[num].Name;
					enumEntry.DisplayName = communicationDevice.EnumEntrysA[num].DisplayName;
					enumEntry.Description = communicationDevice.EnumEntrysA[num].DisplayName;
					enumEntry.Value = communicationDevice.EnumEntrysA[num].nNodeID;
					enumEntry.ReservedProperty = num;
					observableCollection.Add(enumEntry);
				}
			}
		}
		return observableCollection;
	}

	public void BindDeviceChanged(object sender, EventArgs e)
	{
		if (!curBindDeviceChange)
		{
			return;
		}
		if ((sender as Enumeration).CurValueA > 0)
		{
			CurBindDeviceId = (sender as Enumeration).CurValueA;
			CurBindAddressId = -1;
			if (_bindAddress != null)
			{
				curBindeAddressChange = false;
				_bindAddress.CurValueA = -1;
				curBindeAddressChange = true;
			}
		}
		SetEventInfo();
		OnPropertyChanged("IsDisAddress");
		OnPropertyChanged("BindAddress");
	}

	public void BindAddressChanged(object sender, EventArgs e)
	{
		if (curBindeAddressChange)
		{
			if ((sender as Enumeration).CurValueA > 0)
			{
				CurBindAddressId = (sender as Enumeration).CurValueA;
			}
			SetEventInfo();
		}
	}

	public void ChangeBindAddress(int deviceIndex, int addressIndex, CommDeviceOperate deviceOperate, string changeName = null)
	{
		if (string.IsNullOrEmpty(changeName))
		{
			bool flag = false;
			if (CurBindDeviceId == deviceIndex)
			{
				switch (deviceOperate)
				{
				case CommDeviceOperate.DeleteDevice:
					CurBindDeviceId = -1;
					CurBindAddressId = -1;
					curBindDeviceChange = false;
					curBindeAddressChange = false;
					_bindDevice.CurValueA = -1;
					_bindAddress.CurValueA = -1;
					curBindDeviceChange = true;
					curBindeAddressChange = true;
					flag = true;
					break;
				case CommDeviceOperate.DeleteAddress:
					if (CurBindAddressId == addressIndex)
					{
						CurBindAddressId = -1;
						curBindeAddressChange = false;
						_bindAddress.CurValueA = -1;
						curBindeAddressChange = true;
						flag = true;
					}
					break;
				}
			}
			OnPropertyChanged("BindDevice");
			OnPropertyChanged("BindAddress");
			OnPropertyChanged("IsDisAddress");
			if (flag)
			{
				SetEventInfo();
			}
		}
		else
		{
			if (CurBindDeviceId == deviceIndex && deviceIndex > 0 && addressIndex == 0)
			{
				OnPropertyChanged("BindDevice");
			}
			if (CurBindAddressId == addressIndex && addressIndex > 0)
			{
				OnPropertyChanged("BindAddress");
			}
		}
	}

	public void BindEventMarkChanged(object sender, EventArgs e)
	{
		SetEventInfo();
	}

	public virtual void SetModifyConfigRule(bool isInput)
	{
		SetEventInfo();
	}

	public virtual bool SetEventInfo()
	{
		return true;
	}

	public virtual void AddCmdExecute(string str)
	{
		if (str == "input")
		{
			if (InputParams.Count >= 32)
			{
				HikMessageBox.Show(AppLocalizationService.GetLang("最多添加") + " :" + 32, MessageButtons.Normal, MessageIcons.Warning);
				return;
			}
			ParamObject paramObject = new ParamObject
			{
				index = Enumerable.Count(InputParams) + 1,
				NameA = RulerName(isInput: true),
				IsInput = true,
				ValueTypeA = "int"
			};
			paramObject.SetParentNode(this);
			InputParams.Add(paramObject);
			SetModifyConfigRule(isInput: true);
		}
		else if (str == "output")
		{
			if (OutputParams.Count >= 32)
			{
				HikMessageBox.Show(AppLocalizationService.GetLang("最多添加") + " :" + 32, MessageButtons.Normal, MessageIcons.Warning);
				return;
			}
			ParamObject paramObject2 = new ParamObject
			{
				index = Enumerable.Count(OutputParams) + 1,
				NameA = RulerName(isInput: false),
				IsInput = false,
				ValueTypeA = "int"
			};
			paramObject2.SetParentNode(this);
			OutputParams.Add(paramObject2);
			SetModifyConfigRule(isInput: false);
		}
	}

	public string RulerName(bool isInput, int i = 1)
	{
		string tempName = (isInput ? "in" : "out");
		tempName += i;
		if ((isInput ? InputParams : OutputParams).Any((ParamObject p) => p.NameA == tempName))
		{
			tempName = RulerName(isInput, ++i);
		}
		return tempName;
	}

	public void ModifyParams(object obj, EventParamOperate paramOperate)
	{
		EventParamChangeCallBack?.Invoke(new OperateParams
		{
			ObjectParam = obj,
			ParamOperate = paramOperate
		});
	}

	private void ExecuteClearCommand()
	{
		CommunicationDeviceMgr.Instance.ClearCommand.Execute("receive");
		RecvMsgRecord = "";
	}

	private void ExecuteTextBoxScrollToEndCommand(ScrollViewer tbxRecvData)
	{
		tbxRecvData?.ScrollToEnd();
	}

	private void ExecuteOutputParamsScrollToEndCommand(ScrollViewer scrollViewer)
	{
		scrollViewer?.ScrollToEnd();
	}

	public EventDataItem()
	{
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected Obj, but got Unknown
		ClearCommand = (ICommand)new DelegateCommand((Action)ExecuteClearCommand);
		TextBoxScrollToEndCommand = (ICommand)new DelegateCommand<ScrollViewer>((Action<ScrollViewer>)ExecuteTextBoxScrollToEndCommand);
		OutputParamsScrollToEndCommand = (ICommand)new DelegateCommand<ScrollViewer>((Action<ScrollViewer>)ExecuteOutputParamsScrollToEndCommand);
	}
}
