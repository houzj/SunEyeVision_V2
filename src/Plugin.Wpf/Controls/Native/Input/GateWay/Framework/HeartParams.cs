using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;
using SunEyeVision.SourceCommon.GateWay.CommonLib;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class HeartParams : NotifyPropertyChangedBaseNode
{
	private bool isCanChange;

	private const int MaxLength = 31;

	private int _heartID;

	public int _index;

	private int curDeviceId = -1;

	private int curAddressId = -1;

	public DeviceSelector deviceSelectorA;

	private List<string> selectHeartTypes = new List<string>
	{
		AppLocalizationService.GetLang("SingleData"),
		AppLocalizationService.GetLang("MultiData")
	};

	private string heartType = "";

	private GateWay.XmlParser.ParamTab.String _heartStrValue;

	private GateWay.XmlParser.ParamTab.String _heartStrValueA;

	private GateWay.XmlParser.ParamTab.String _heartStrValueB;

	private Integer _timeInterval;

	private bool isSingleData;

	private bool isDoubleData;

	private DelegateCommand<object> _SelectedChangedCommand;

	private bool? oldEnableStatus;

	private bool enable;

	private DelegateCommand enableCommand;

	private DelegateCommand _DelHeartCommand;

	public int LengthA => 31;

	public int HeartID
	{
		get
		{
			return _heartID;
		}
		set
		{
			if (_heartID != value)
			{
				_heartID = value;
				OnPropertyChanged("HeartID");
			}
		}
	}

	public int IndexA
	{
		get
		{
			return _index;
		}
		set
		{
			if (_index != value)
			{
				_index = value;
				OnPropertyChanged("IndexA");
			}
		}
	}

	public string DisplayNameA { get; set; }

	public int CurDeviceID
	{
		get
		{
			return curDeviceId;
		}
		set
		{
			if (curDeviceId != value)
			{
				curDeviceId = value;
				OnPropertyChanged("CurDeviceID");
			}
		}
	}

	public int CurAddressId
	{
		get
		{
			return curAddressId;
		}
		set
		{
			if (curAddressId != value)
			{
				curAddressId = value;
				OnPropertyChanged("CurAddressId");
			}
		}
	}

	public DeviceSelector DeviceSelectorA
	{
		get
		{
			if (deviceSelectorA == null)
			{
				deviceSelectorA = new DeviceSelector();
				deviceSelectorA.SetParentNode(this);
			}
			return deviceSelectorA;
		}
		set
		{
			if (value != deviceSelectorA)
			{
				deviceSelectorA = value;
				OnPropertyChanged("DeviceSelectorA");
			}
		}
	}

	public List<string> SelectHeartTypes
	{
		get
		{
			return selectHeartTypes;
		}
		set
		{
			selectHeartTypes = new List<string>
			{
				AppLocalizationService.GetLang("SingleData"),
				AppLocalizationService.GetLang("MultiData")
			};
			OnPropertyChanged("SelectHeartTypes");
		}
	}

	public string HeartTypeA
	{
		get
		{
			if (string.IsNullOrEmpty(heartType))
			{
				heartType = AppLocalizationService.GetLang("SingleData");
			}
			return heartType;
		}
		set
		{
			if (value != heartType)
			{
				heartType = value;
				OnPropertyChanged("HeartTypeA");
			}
		}
	}

	public GateWay.XmlParser.ParamTab.String HeartStrValue
	{
		get
		{
			if (_heartStrValue == null)
			{
				_heartStrValue = new GateWay.XmlParser.ParamTab.String
				{
					DisplayName = "",
					Description = "String0",
					AccessMode = "O",
					CurValue = "HeartBeat0",
					DefaultValue = "",
					MaxLen = 511
				};
				_heartStrValue.OnCurValueChanged += Params_OnCurValueChanged;
			}
			return _heartStrValue;
		}
	}

	public GateWay.XmlParser.ParamTab.String HeartStrValueA
	{
		get
		{
			if (_heartStrValueA == null)
			{
				_heartStrValueA = new GateWay.XmlParser.ParamTab.String
				{
					DisplayName = "",
					Description = "String0",
					AccessMode = "O",
					CurValue = "HeartBeat0",
					DefaultValue = "",
					MaxLen = 511
				};
				_heartStrValueA.OnCurValueChanged += Params_OnCurValueChanged;
			}
			return _heartStrValueA;
		}
	}

	public GateWay.XmlParser.ParamTab.String HeartStrValueB
	{
		get
		{
			if (_heartStrValueB == null)
			{
				_heartStrValueB = new GateWay.XmlParser.ParamTab.String
				{
					DisplayName = "",
					Description = "String1",
					AccessMode = "O",
					CurValue = "HeartBeat1",
					DefaultValue = "",
					MaxLen = 511
				};
				_heartStrValueB.OnCurValueChanged += Params_OnCurValueChanged;
			}
			return _heartStrValueB;
		}
	}

	public Integer TimeInterval
	{
		get
		{
			if (_timeInterval == null)
			{
				_timeInterval = new Integer
				{
					DisplayName = "",
					Description = "Interval",
					AccessMode = "O",
					MinValueA = 100,
					MaxValueA = 10000,
					CurValueA = 1000,
					IncValueA = 1
				};
				_timeInterval.OnCurValueChanged += Params_OnCurValueChanged;
			}
			return _timeInterval;
		}
	}

	public bool IsSingleData
	{
		get
		{
			return isSingleData;
		}
		set
		{
			isSingleData = value;
			OnPropertyChanged("IsSingleData");
		}
	}

	public bool IsDoubleData
	{
		get
		{
			return isDoubleData;
		}
		set
		{
			isDoubleData = value;
			OnPropertyChanged("IsDoubleData");
		}
	}

	public ICommand SelectedChangedCommand
	{
		get
		{
			if (_SelectedChangedCommand == null)
			{
				_SelectedChangedCommand = new DelegateCommand<object>((Action<object>)SelectedChangedCmdExecute);
			}
			return (ICommand)_SelectedChangedCommand;
		}
	}

	public bool IsEnable
	{
		get
		{
			return enable;
		}
		set
		{
			if (!oldEnableStatus.HasValue)
			{
				oldEnableStatus = value;
			}
			if (value != enable)
			{
				enable = value;
				OnPropertyChanged("IsEnable");
			}
			IsCanChange = !value;
		}
	}

	public bool IsCanChange
	{
		get
		{
			return isCanChange;
		}
		set
		{
			if (value != isCanChange)
			{
				isCanChange = value;
				OnPropertyChanged("IsCanChange");
			}
		}
	}

	public ICommand EnableCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (enableCommand == null)
			{
				enableCommand = new DelegateCommand((Action)EnableCmdExecute);
			}
			return (ICommand)enableCommand;
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			enableCommand = (DelegateCommand)value;
		}
	}

	public ICommand DeleteCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (_DelHeartCommand == null)
			{
				_DelHeartCommand = new DelegateCommand((Action)DelHeartCmdExecute);
			}
			return (ICommand)_DelHeartCommand;
		}
	}

	public HeartParams()
	{
		oldEnableStatus = null;
		isCanChange = true;
	}

	private void SelectedChangedCmdExecute(object obj)
	{
		if (obj == null)
		{
			return;
		}
		int selectedIndex = (obj as ComboBox).SelectedIndex;
		if (selectedIndex >= 0 && SetSingleHeartParam("HeartType", (selectedIndex + 1).ToString()) == 0)
		{
			if (selectedIndex == 0)
			{
				HeartTypeA = AppLocalizationService.GetLang("SingleData");
				IsDoubleData = false;
				IsSingleData = true;
			}
			else
			{
				HeartTypeA = AppLocalizationService.GetLang("MultiData");
				IsDoubleData = true;
				IsSingleData = false;
			}
			if (DeviceSelectorA.CurDevice != null && HeartBeatMgr.Instance.OnlyInt(DeviceSelectorA.CurDevice.ModuleName))
			{
				HeartStrValue.CurValueA = "0";
				HeartStrValue.OldValue = "0";
				HeartStrValueA.CurValueA = "0";
				HeartStrValueA.OldValue = "0";
				HeartStrValueB.CurValueA = "1";
				HeartStrValueB.OldValue = "1";
			}
			else
			{
				HeartStrValue.CurValueA = "HeartBeat0";
				HeartStrValueA.CurValueA = "HeartBeat0";
				HeartStrValueB.CurValueA = "HeartBeat1";
			}
			OnPropertyChanged("IsSingleData");
			OnPropertyChanged("IsDoubleData");
			OnPropertyChanged("HeartTypeA");
		}
	}

	private void EnableCmdExecute()
	{
		bool isEnable = IsEnable;
		if (oldEnableStatus.HasValue && oldEnableStatus.Value != isEnable)
		{
			string paramValue = (IsEnable ? "1" : "0");
			if (SetSingleHeartParam("Enable", paramValue) != 0)
			{
				IsEnable = oldEnableStatus.Value;
			}
			oldEnableStatus = isEnable;
		}
	}

	private void DelHeartCmdExecute()
	{
		try
		{
			int num = 0;
			if (this == null)
			{
				return;
			}
			if (this == null)
			{
				return;
			}
			num = NativeMethods.GW_PF_DeleteHeart(HeartID);
			if (num == 0)
			{
				HeartStrValue.OnCurValueChanged -= Params_OnCurValueChanged;
				HeartStrValueA.OnCurValueChanged -= Params_OnCurValueChanged;
				HeartStrValueB.OnCurValueChanged -= Params_OnCurValueChanged;
				TimeInterval.OnCurValueChanged -= Params_OnCurValueChanged;
				HeartBeatMgr.Instance.ItemsA.Remove(this);
				if ("" != DeviceSelectorA.CurValueA)
				{
					DeleteRelation(DeviceSelectorA.CurValueA);
				}
				for (int i = 0; i < HeartBeatMgr.Instance.ItemsA.Count; i++)
				{
					HeartBeatMgr.Instance.ItemsA[i].IndexA = i + 1;
				}
			}
			else
			{
				HikMessageBox.Show("删除心跳失败,ErrorCode:" + ErrorCodeInfo.GetErrorInfo(num), MessageButtons.Normal, MessageIcons.Error);
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("删除心跳失败,异常信息:" + ex.ToString());
		}
	}

	private void Params_OnCurValueChanged(object sender, EventArgs e)
	{
		if (sender is Integer integer)
		{
			if (integer.CurValueA >= 0)
			{
				SetSingleHeartParam(integer.Description, TimeInterval.CurValueA.ToString());
			}
		}
		else
		{
			if (!(sender is GateWay.XmlParser.ParamTab.String { Description: var text } obj))
			{
				return;
			}
			if (DeviceSelectorA.CurDevice != null && HeartBeatMgr.Instance.OnlyInt(DeviceSelectorA.CurDevice.ModuleName))
			{
				if (text == "String0")
				{
					text = "Int0";
				}
				if (text == "String1")
				{
					text = "Int1";
				}
				if (!IsNumber(obj.CurValueA))
				{
					HikMessageBox.Show(AppLocalizationService.GetLang("Lang_IntDataTypeError"), MessageButtons.Normal, MessageIcons.Error);
					obj.CurValueA = ((obj.OldValue == null) ? "0" : obj.OldValue);
				}
			}
			SetSingleHeartParam(text, obj.CurValueA);
		}
	}

	public void AddRelation(string deviceName)
	{
		if (!HeartBeatMgr.BindDeviceItems.Contains(deviceName) && deviceName != "")
		{
			HeartBeatMgr.BindDeviceItems.Add(deviceName);
		}
	}

	public void DeleteRelation(string deviceName)
	{
		if (HeartBeatMgr.BindDeviceItems.Contains(deviceName))
		{
			HeartBeatMgr.BindDeviceItems.Remove(deviceName);
		}
	}

	public int SetSingleHeartParam(string paramName, string paramValue)
	{
		int num = 0;
		try
		{
			GatewaySdkDefine.EVENT_ID pstEventIdList = default;
			num = GatewaySdkManager.Instance.GetEventId(4, ref pstEventIdList);
			if (pstEventIdList.nParamNum == 0)
			{
				return num;
			}
			if (pstEventIdList.nParamNum != 0 && !pstEventIdList.EventID.Contains(HeartID))
			{
				return num;
			}
			GatewaySdkDefine.PARAM_VALUE_INFO_LIST moduleParamList = new GatewaySdkDefine.PARAM_VALUE_INFO_LIST
			{
				nParamNum = 1,
				stModuleParam = new GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO[128]
			};
			moduleParamList.stModuleParam[0].strParamName = GatewaySdkManager.GetBytes_UTF8(128u, paramName);
			moduleParamList.stModuleParam[0].strParamValue = GatewaySdkManager.GetBytes_UTF8(512u, paramValue);
			num = GatewaySdkManager.Instance.GW_SetEventParams(HeartID, moduleParamList);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("SetSingleHeartParam is exception," + ex.ToString());
			num = -1;
			throw ex;
		}
		if (num == 0)
		{
			GatewaySdkManager.Instance.ParamSeted = true;
		}
		return num;
	}

	public int SetHeartInfo()
	{
		int num = 0;
		try
		{
			GatewaySdkDefine.PARAM_VALUE_INFO_LIST moduleParamList = new GatewaySdkDefine.PARAM_VALUE_INFO_LIST
			{
				nParamNum = 7,
				stModuleParam = new GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO[128]
			};
			string strValue = ((HeartTypeA == AppLocalizationService.GetLang("SingleData")) ? "1" : "2");
			moduleParamList.stModuleParam[0].strParamName = GatewaySdkManager.GetBytes_UTF8(128u, "HeartType");
			moduleParamList.stModuleParam[0].strParamValue = GatewaySdkManager.GetBytes_UTF8(512u, strValue);
			moduleParamList.stModuleParam[1].strParamName = GatewaySdkManager.GetBytes_UTF8(128u, "String0");
			moduleParamList.stModuleParam[1].strParamValue = GatewaySdkManager.GetBytes_UTF8(512u, "HeartBeat0");
			moduleParamList.stModuleParam[2].strParamName = GatewaySdkManager.GetBytes_UTF8(128u, "String1");
			moduleParamList.stModuleParam[2].strParamValue = GatewaySdkManager.GetBytes_UTF8(512u, "HeartBeat1");
			moduleParamList.stModuleParam[3].strParamName = GatewaySdkManager.GetBytes_UTF8(128u, "Int0");
			moduleParamList.stModuleParam[3].strParamValue = GatewaySdkManager.GetBytes_UTF8(512u, "0");
			moduleParamList.stModuleParam[4].strParamName = GatewaySdkManager.GetBytes_UTF8(128u, "Int1");
			moduleParamList.stModuleParam[4].strParamValue = GatewaySdkManager.GetBytes_UTF8(512u, "1");
			string strValue2 = (IsEnable ? "1" : "0");
			moduleParamList.stModuleParam[5].strParamName = GatewaySdkManager.GetBytes_UTF8(128u, "Enable");
			moduleParamList.stModuleParam[5].strParamValue = GatewaySdkManager.GetBytes_UTF8(512u, strValue2);
			moduleParamList.stModuleParam[6].strParamName = GatewaySdkManager.GetBytes_UTF8(128u, "Interval");
			moduleParamList.stModuleParam[6].strParamValue = GatewaySdkManager.GetBytes_UTF8(512u, "1000");
			num = GatewaySdkManager.Instance.GW_SetEventParams(HeartID, moduleParamList);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("SetHeartInfo is exception," + ex.ToString());
			num = -1;
			throw ex;
		}
		if (num == 0)
		{
			GatewaySdkManager.Instance.ParamSeted = true;
		}
		return num;
	}

	public bool IsNumber(string strNumber)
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
}
