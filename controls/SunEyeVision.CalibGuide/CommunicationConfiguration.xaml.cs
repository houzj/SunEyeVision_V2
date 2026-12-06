using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.Wpf.CalibGuide;
using SunEyeVision.Controls.Wpf.GlobalUI;

namespace SunEyeVision.CalibGuide;

public partial class CommunicationConfiguration : UserControl, INotifyPropertyChanged, IComponentConnector
{
	public bool IsLoading = false;

	public bool IsUnLoading = false;

	private const string NamePattern = "^[A-Za-z0-9_,]*$";

	private ISevProcedure _CurDiagram = null;

	private const int CommunicationMgrID = 11000;

	private const int GlobalTriggerID = 14200;

	private string[] types = new string[3]
	{
		"TCPClient".ToLower(),
		"TCPServer".ToLower(),
		"UDP".ToLower()
	};

	public ObservableCollection<object> _CommunicationDevices = null;

	public object _CurCommunicationDevice = null;

	private const string COMM_TYPE_TCPCLIENT = "TCPClient";

	private const string COMM_TYPE_TCPSERVER = "TCPServer";

	private const string COMM_TYPE_UDP = "UDP";

	private const int DEVICE_TYPE_TCP_CLIEND = 1;

	private const int DEVICE_TYPE_TCP_SERVER = 2;

	private const int DEVICE_TYPE_UDP = 3;

	private Dictionary<int, string> TypeDict = new Dictionary<int, string>
	{
		{ 1, "TCPClient" },
		{ 2, "TCPServer" },
		{ 3, "UDP" }
	};

	public static readonly DependencyProperty IsConfigOKProperty = DependencyProperty.Register("IsConfigOK", typeof(bool), typeof(CommunicationConfiguration), new PropertyMetadata(false));

	private string _StartSignalOutputOK = "SC,1";

	private string _StartSignalOutputNG = "SC,0";

	private string _EndSignalOutputOK = "EC,1";

	private string _EndSignalOutputNG = "EC,0";

	private string _TeachSignalOutputOK = "TE,1";

	private string _TeachSignalOutputNG = "TE,0";

	private string _CalibrationSignalOutputOK = "C,1";

	private string _CalibrationSignalOutputNG = "C,0";

	private string _CalibrationSignalExample = "C,100.5,56.3,28.1";

	public string preStartString = string.Empty;

	public string preCalibrationString = string.Empty;

	public string preEndString = string.Empty;

	public string preTeachString = string.Empty;

	private string preTriggerString = string.Empty;

	public string preCameraOneString = string.Empty;

	public string preCameraTwoString = string.Empty;

	public string preReflectTeachString = string.Empty;

	public ISevProcedure CurDiagram
	{
		get
		{
			return _CurDiagram;
		}
		set
		{
			if (_CurDiagram != value)
			{
				_CurDiagram = value;
				OnPropertyChanged("CurDiagram");
			}
		}
	}

	public ObservableCollection<object> CommunicationDevices
	{
		get
		{
			return _CommunicationDevices;
		}
		set
		{
			if (_CommunicationDevices != value)
			{
				_CommunicationDevices = value;
				OnPropertyChanged("CommunicationDevices");
			}
		}
	}

	public object CurCommunicationDevice
	{
		get
		{
			return _CurCommunicationDevice;
		}
		set
		{
			if (_CurCommunicationDevice != value)
			{
				_CurCommunicationDevice = value;
				OnPropertyChanged("CurCommunicationDevice");
				UpdateCommunicationToModule();
				Dispatcher.Invoke(() =>
				{
					IsConfigOK = IsConfigFinished();
				});
			}
		}
	}

	public bool IsConfigOK
	{
		get
		{
			return (bool)GetValue(IsConfigOKProperty);
		}
		set
		{
			SetValue(IsConfigOKProperty, value);
		}
	}

	public string StartSignalOutputOK
	{
		get
		{
			return _StartSignalOutputOK;
		}
		set
		{
			if (_StartSignalOutputOK != value)
			{
				_StartSignalOutputOK = value;
				OnPropertyChanged("StartSignalOutputOK");
			}
		}
	}

	public string StartSignalOutputNG
	{
		get
		{
			return _StartSignalOutputNG;
		}
		set
		{
			if (_StartSignalOutputNG != value)
			{
				_StartSignalOutputNG = value;
				OnPropertyChanged("StartSignalOutputNG");
			}
		}
	}

	public string EndSignalOutputOK
	{
		get
		{
			return _EndSignalOutputOK;
		}
		set
		{
			if (_EndSignalOutputOK != value)
			{
				_EndSignalOutputOK = value;
				OnPropertyChanged("EndSignalOutputOK");
			}
		}
	}

	public string EndSignalOutputNG
	{
		get
		{
			return _EndSignalOutputNG;
		}
		set
		{
			if (_EndSignalOutputNG != value)
			{
				_EndSignalOutputNG = value;
				OnPropertyChanged("EndSignalOutputNG");
			}
		}
	}

	public string TeachSignalOutputOK
	{
		get
		{
			return _TeachSignalOutputOK;
		}
		set
		{
			if (_TeachSignalOutputOK != value)
			{
				_TeachSignalOutputOK = value;
				OnPropertyChanged("TeachSignalOutputOK");
			}
		}
	}

	public string TeachSignalOutputNG
	{
		get
		{
			return _TeachSignalOutputNG;
		}
		set
		{
			if (_TeachSignalOutputNG != value)
			{
				_TeachSignalOutputNG = value;
				OnPropertyChanged("TeachSignalOutputNG");
			}
		}
	}

	public string CalibrationSignalOutputOK
	{
		get
		{
			return _CalibrationSignalOutputOK;
		}
		set
		{
			if (_CalibrationSignalOutputOK != value)
			{
				_CalibrationSignalOutputOK = value;
				OnPropertyChanged("CalibrationSignalOutputOK");
			}
		}
	}

	public string CalibrationSignalOutputNG
	{
		get
		{
			return _CalibrationSignalOutputNG;
		}
		set
		{
			if (_CalibrationSignalOutputNG != value)
			{
				_CalibrationSignalOutputNG = value;
				OnPropertyChanged("CalibrationSignalOutputNG");
			}
		}
	}

	public string CalibrationSignalExample
	{
		get
		{
			return _CalibrationSignalExample;
		}
		set
		{
			if (_CalibrationSignalExample != value)
			{
				_CalibrationSignalExample = value;
				OnPropertyChanged("CalibrationSignalExample");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public virtual void OnPropertyChanged(string proName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(proName));
		}
	}

	public CommunicationConfiguration()
	{
		InitializeComponent();
	}

	public void NotifyGlobalTrigger(ISevModule calibModu)
	{
		LogHelper.objLog.Info("CalibrationWay changed. Notify globalTrigger changed.");
		if (CurDiagram == null || !(CurDiagram is SevProcedure))
		{
			LogHelper.objLog.Error("CurDiagram is empty or type error.");
			return;
		}
		SevModule vmModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == 14200);
		if (vmModule == null)
		{
			LogHelper.objLog.Info("GlobalTrigger module not exit. Try reload.");
			string path = AppDomain.CurrentDomain.BaseDirectory + "module(sp)\\x64\\Global\\GlobalTriggerModule\\GlobalTriggerModuleCs.dll";
			Assembly assembly = Assembly.LoadFile(path);
			Type type = assembly.GetTypes().FirstOrDefault((Type p) => typeof(ISevModule).IsAssignableFrom(p));
			Activator.CreateInstance(type, SevSolution.Instance);
			vmModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == 14200);
			LogHelper.objLog.Info("GlobalTrigger module reload done.");
		}
		if (vmModule != null)
		{
			GlobalTriggerConfig globalTriggerConfig = new GlobalTriggerConfig
			{
				DecorateSource = vmModule
			};
			LogHelper.objLog.Info($"Try to find and modify target string trigger, moduleId={calibModu.ID}");
			int iD = (int)calibModu.ID;
			if (globalTriggerConfig.CommStrTriggerA.Where((object a) => a is GlobalTriggerStrItem && (a as GlobalTriggerStrItem).Command == 3 && (a as GlobalTriggerStrItem).TriggerModule == -1 && (a as GlobalTriggerStrItem).TriggerString == tbStartSignal.Text).FirstOrDefault() is GlobalTriggerStrItem globalTriggerStrItem)
			{
				LogHelper.objLog.Info("Target string trigger is found.");
				globalTriggerStrItem.TriggerSelectedModule = calibModu;
				globalTriggerStrItem.TriggerModule = iD;
				globalTriggerStrItem.ParamName = "Clear";
				LogHelper.objLog.Info("Target string trigger is modified.");
			}
			else
			{
				LogHelper.objLog.Info("Target string trigger not found.");
			}
		}
		LogHelper.objLog.Info("Notify globalTrigger changed done.");
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		if (GlobalCommunicationMgr.Instance.IsOpen)
		{
			LogHelper.objLog.Info("Communication config window is open, return.");
		}
		else
		{
			CommunicationSet();
		}
	}

	private void CommunicationSet()
	{
		LogHelper.objLog.Info("Try to create and open inner communication config window.");
		SevModule vmModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == 11000);
		if (vmModule == null)
		{
			LogHelper.objLog.Info("Global communication module not exit. Try reload.");
			string path = AppDomain.CurrentDomain.BaseDirectory + "module(sp)\\x64\\Global\\CommManagerModule\\CommManagerModuleCs.dll";
			Assembly assembly = Assembly.LoadFile(path);
			Type type = assembly.GetTypes().FirstOrDefault((Type p) => typeof(ISevModule).IsAssignableFrom(p));
			Activator.CreateInstance(type, SevSolution.Instance);
			vmModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == 11000);
			LogHelper.objLog.Info("Global communication module reload done.");
		}
		if (vmModule != null)
		{
			LogHelper.objLog.Info("Try to create inner communication config window.");
			if (GlobalCommunicationMgr.globalCommunication == null)
			{
				LogHelper.objLog.Info("Inner communication config window not exit,create one.");
				GlobalCommunicationMgr.globalCommunication = new GlobalCommunication();
				LogHelper.objLog.Info("Create done.");
			}
			GlobalCommunicationMgr.globalCommunication.UpdateLanguage(AppLocalizationService.GetLangParm());
			GlobalCommunicationMgr.globalCommunication.DecorateSource = vmModule;
			if (!GlobalCommunicationMgr.Instance.IsGet)
			{
				LogHelper.objLog.Info("Inner communication config window config not get,try get.");
				GlobalCommunicationMgr.Instance.IsGet = true;
				GlobalCommunicationMgr.Instance.GetData();
				LogHelper.objLog.Info("Get config done.");
			}
			LogHelper.objLog.Info("Inner communication config window opened.");
			GlobalCommunicationMgr.Instance.IsOpen = true;
			GlobalCommunicationMgr.globalCommunication.ShowDialog();
			LogHelper.objLog.Info("Inner communication config window closed.");
		}
		else
		{
			LogHelper.objLog.Info("Fail to open inner communication config window.Global communication module not exit.");
		}
	}

	public void GetDevices()
	{
		LogHelper.objLog.Info("Try get target communication devices.");
		CommunicationDevices = new ObservableCollection<object>((from a in CommunicationMgrHelper.GetAllCommunicationDevices(isAllCommType: false, isAddDefaulEntry: true, types).OfType<EnumEntry>()
			where a.DisplayNameA != AppLocalizationService.GetLang("Lang_PlzChoose")
			select a).ToList());
		LogHelper.objLog.Info($"Get target communication devices done, num={CommunicationDevices.Count}.");
		GetCurDevice();
	}

	public void GetCurDevice()
	{
		LogHelper.objLog.Info("Try get current divice.");
		if (CommunicationDevices != null)
		{
			if (!(CurDiagram?.CalibrationData is CalibrationGuideData calibrationGuideData))
			{
				LogHelper.objLog.Error("Data empty,return.");
				return;
			}
			int index = calibrationGuideData.CurCommunicationDeviceIndex;
			LogHelper.objLog.Info($"Target device index:{index}.");
			CurCommunicationDevice = (from a in CommunicationDevices.OfType<EnumEntry>()
				where a.ValueA == index
				select a).FirstOrDefault();
			if (CurCommunicationDevice == null)
			{
				LogHelper.objLog.Info("Device not found. Set current device index to -1.");
				calibrationGuideData.CurCommunicationDeviceIndex = -1;
			}
		}
		LogHelper.objLog.Info("Get current divice done.");
	}

	private void UpdateCommunicationToModule()
	{
		LogHelper.objLog.Info("Update communication info start.");
		CalibrationGuideData data = CurDiagram.CalibrationData as CalibrationGuideData;
		if (data == null)
		{
			LogHelper.objLog.Info("CalibrationData empty, return.");
			return;
		}
		if (_CurCommunicationDevice == null)
		{
			LogHelper.objLog.Info("Current device empty, return.");
			return;
		}
		List<ISevModule> curModuleByType = GetCurModuleByType("SendDatasModule");
		if (curModuleByType.Count == 0)
		{
			LogHelper.objLog.Info("SendDatasModule not found, return.");
			return;
		}
		foreach (ISevModule item in curModuleByType)
		{
			if (item == null || !(item is SevModule))
			{
				LogHelper.objLog.Info("SendDatasModule is empty or tepe error, return.");
				return;
			}
			LogHelper.objLog.Info($"Modify sendDatasModule,id={item.ID}");
			EnumEntry enumEntry = _CurCommunicationDevice as EnumEntry;
			SetModuleInfo(item, "CommunicationModuleID", $"{11000}+CommManagerModule#{enumEntry.Value}#{TypeDict[Convert.ToInt32(enumEntry.ReservedProperty)]}");
			LogHelper.objLog.Info("Try to set sendDataModule subscribe control visiable.");
			AlgorithmTabRoot algorithmTabRoot = new AlgorithmTabRoot(item.Params);
			if (algorithmTabRoot.Tabs != null)
			{
				foreach (Tab tab in algorithmTabRoot.Tabs)
				{
					if ((!(tab.NameA == "基本参数") && !(tab.NameA == "Tab_Basic Params")) || tab.Collection == null)
					{
						continue;
					}
					foreach (NameValueItem item2 in tab.Collection)
					{
						if (item2 is EnumerationCommunication && item2.NameA == "CommunicationModuleID")
						{
							(item2 as EnumerationCommunication).ProtocolTypeA = "Basic";
						}
					}
				}
			}
			LogHelper.objLog.Info("Set sendDataModule subscribe control visiable done.");
		}
		LogHelper.objLog.Info("Try to set info to GloablTrigger.");
		switch (data.CalibrationType)
		{
		case 0:
			LogHelper.objLog.Info($"Try to set static info.TriggerSignal={data.TriggerSignal}.");
			SetSubscribeToModuStatic(data.TriggerSignal);
			SetTriggerInfoToGlobalTrigger(data.TriggerSignal);
			LogHelper.objLog.Info("Set static info end.");
			break;
		case 1:
			LogHelper.objLog.Info($"Try to set dynamic info.StartSignal={data.StartSignalInput},CalibrationSignal={data.CalibrationSignalInput},EndSignal={data.EndSignalInput},TeachSignal={data.TeachSignalInput}.");
			StartSignalOutputOK = data.StartSignalInput + ",1";
			StartSignalOutputNG = data.StartSignalInput + ",0";
			SetStartInfoToModu();
			SetStartInfoToGlobalTrigger(data.StartSignalInput);
			CalibrationSignalOutputOK = data.CalibrationSignalInput + ",1";
			CalibrationSignalOutputNG = data.CalibrationSignalInput + ",0";
			CalibrationSignalExample = data.CalibrationSignalInput + ",100.5,56.3,28.1";
			SetSubscribeToModu();
			SetProcessTriggerToGlobalTrigger(preCalibrationString, data.CalibrationSignalInput);
			preCalibrationString = data.CalibrationSignalInput;
			EndSignalOutputOK = data.EndSignalInput + ",1";
			EndSignalOutputNG = data.EndSignalInput + ",0";
			SetEndInfoToModu();
			SetEndInfoToGlobalTrigger(data.EndSignalInput);
			TeachSignalOutputOK = data.TeachSignalInput + ",1";
			TeachSignalOutputNG = data.TeachSignalInput + ",0";
			SetTeachInfoToModu(data.TeachSignalInput);
			SetProcessTriggerToGlobalTrigger(preTeachString, data.TeachSignalInput);
			preTeachString = data.TeachSignalInput;
			LogHelper.objLog.Info("Set dynamic info end.");
			break;
		case 2:
			LogHelper.objLog.Info($"Try to set reflect info.CameraOneTriggerSignal={data.CameraOneTriggerSignal},CameraTwoTriggerSignal={data.CameraTwoTriggerSignal},ReflectTriggerSignal={data.ReflectTriggerSignal},TeachSignal={data.ReflectTeachSignal}.");
			SetProcessTriggerToGlobalTrigger(preCameraOneString, data.CameraOneTriggerSignal);
			preCameraOneString = data.CameraOneTriggerSignal;
			SetProcessTriggerToGlobalTrigger(preCameraTwoString, data.CameraTwoTriggerSignal);
			preCameraTwoString = data.CameraTwoTriggerSignal;
			SetProcessTriggerToGlobalTrigger(preReflectTeachString, data.ReflectTeachSignal);
			SetTeachInfoToModu(data.ReflectTeachSignal);
			preReflectTeachString = data.ReflectTeachSignal;
			SetSubscribeToModuReflectTeach();
			LogHelper.objLog.Info("Set reflect info end.");
			break;
		default:
			LogHelper.objLog.Info("Set info type error, return.");
			return;
		}
		LogHelper.objLog.Info("Set info to GloablTrigger end.");
		Dispatcher.Invoke(() =>
		{
			LogHelper.objLog.Info("Try to update endInfo.");
			int selectedIndex = cmboEndInfo.SelectedIndex;
			UpDateUseEndToModule(data.UseEnd);
			UpdateEndInfoToModule(++selectedIndex);
			LogHelper.objLog.Info($"Update endInfo done.If use end = {data.UseEnd}, Selcted index = {cmboEndInfo.SelectedIndex}. ");
		});
		LogHelper.objLog.Info($"Update current device id={(_CurCommunicationDevice as EnumEntry).Value}.");
		data.CurCommunicationDeviceIndex = (_CurCommunicationDevice as EnumEntry).Value;
		LogHelper.objLog.Info("Update communication info end.");
	}

	private bool IsConfigFinished(bool isTextChanged = false)
	{
		if (CurCommunicationDevice == null || CurDiagram == null)
		{
			return false;
		}
		if (!(CurDiagram.CalibrationData is CalibrationGuideData calibrationGuideData))
		{
			return false;
		}
		bool flag = true;
		switch ((CalibrationType)calibrationGuideData.CalibrationType)
		{
		case CalibrationType.Static:
		{
			string value2 = calibrationGuideData.TriggerSignal;
			if (isTextChanged)
			{
				value2 = tbTriggerSignal.Text;
			}
			flag &= !string.IsNullOrWhiteSpace(value2);
			break;
		}
		case CalibrationType.Dynamic:
		{
			string text3 = calibrationGuideData.StartSignalInput;
			string value3 = calibrationGuideData.CalibrationSignalInput;
			string text4 = calibrationGuideData.EndSignalInput;
			if (isTextChanged)
			{
				text3 = tbStartSignal.Text;
				value3 = tbCalibSignal.Text;
				text4 = tbEndSignal.Text;
			}
			flag &= !string.IsNullOrWhiteSpace(text3) & !string.IsNullOrWhiteSpace(value3) & !string.IsNullOrWhiteSpace(text4) & (!text3.Equals(text4) & !text3.Equals(value3) & !text4.Equals(value3));
			break;
		}
		case CalibrationType.Reflect:
		{
			string text = calibrationGuideData.CameraOneTriggerSignal;
			string text2 = calibrationGuideData.CameraTwoTriggerSignal;
			string value = calibrationGuideData.ReflectTeachSignal;
			if (isTextChanged)
			{
				text = tbCameraOneSignal.Text;
				text2 = tbCameraTwoSignal.Text;
				value = tbReflectTeachSignal.Text;
			}
			flag &= !string.IsNullOrWhiteSpace(text) & !string.IsNullOrWhiteSpace(text2) & (!string.IsNullOrWhiteSpace(value) & !text.Equals(text2) & !text.Equals(value) & !text2.Equals(value));
			break;
		}
		default:
			flag = false;
			break;
		}
		return flag;
	}

	private List<ISevModule> GetCurModuleByType(string moduType)
	{
		if (CurDiagram == null || CurDiagram.CalibrationData == null)
		{
			return new List<ISevModule>();
		}
		return (from a in CurDiagram.Children.OfType<ISevModule>()
			where a.ModuleTypeName == moduType
			select a).ToList();
	}

	private void SetModuleInfo(ISevModule module, string paramName, string paramValue)
	{
		try
		{
			((IUserStringData)module.Params)[paramName] = paramValue;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"Set module ID={module.ID} ERR:{ex.Message}.");
		}
	}

	private bool CheckInputLegal(string value)
	{
		if (string.Empty.Equals(value))
		{
			return true;
		}
		if (!Regex.IsMatch(value, "^[A-Za-z0-9_,]*$"))
		{
			Dispatcher.Invoke(() =>
			{
				string lang = AppLocalizationService.GetLang("Lang_IlgChar");
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ParamNameErr"), lang, MessageIcons.Error);
			});
			return false;
		}
		return true;
	}

	private void ComboBoxItem_Selected(object sender, RoutedEventArgs e)
	{
		if (!(sender is ComboBoxItem))
		{
			return;
		}
		ComboBoxItem comboBoxItem = sender as ComboBoxItem;
		object content = comboBoxItem.Content;
		object obj = content;
		if (obj != null)
		{
			switch (obj as string)
			{
			case "\\r":
				UpdateEndInfoToModule(1);
				break;
			case "\\n":
				UpdateEndInfoToModule(2);
				break;
			case "\\r\\n":
				UpdateEndInfoToModule(3);
				break;
			}
		}
	}

	private void cbUseEnd_Checked(object sender, RoutedEventArgs e)
	{
		if (!IsLoading && !IsUnLoading)
		{
			UpDateUseEndToModule(isEnable: true);
		}
	}

	private void cbUseEnd_Unchecked(object sender, RoutedEventArgs e)
	{
		if (!IsLoading && !IsUnLoading)
		{
			UpDateUseEndToModule(isEnable: false);
			cmboEndInfo.SelectedIndex = -1;
		}
	}

	private void TextChanged(object sender, TextChangedEventArgs e)
	{
		if (sender is TextBox)
		{
			IsConfigOK = IsConfigFinished(isTextChanged: true);
		}
	}

	private void UpDateUseEndToModule(bool isEnable)
	{
		List<ISevModule> curModuleByType = GetCurModuleByType("SendDatasModule");
		if (Enumerable.Count(curModuleByType) == 0 || curModuleByType.Any((ISevModule a) => a == null))
		{
			return;
		}
		foreach (ISevModule item in curModuleByType)
		{
			SetModuleInfo(item, "EndEnable", isEnable ? "True" : "False");
			SetModuleInfo(item, "EndInfo", "0");
		}
	}

	private void UpdateEndInfoToModule(int index)
	{
		if (index < 0 || index > 3)
		{
			return;
		}
		List<ISevModule> curModuleByType = GetCurModuleByType("SendDatasModule");
		if (Enumerable.Count(curModuleByType) == 0 || curModuleByType.Any((ISevModule a) => a == null))
		{
			return;
		}
		foreach (ISevModule item in curModuleByType)
		{
			SetModuleInfo(item, "EndInfo", index.ToString());
		}
	}

	private void StartSignal_GotFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			preStartString = textBox.Text;
		}
	}

	private void StartSignal_LostFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox { Text: var text } textBox && !(text == preStartString))
		{
			if (!CheckInputLegal(text))
			{
				textBox.Text = preStartString;
				return;
			}
			StartSignalOutputOK = text + ",1";
			StartSignalOutputNG = text + ",0";
			SetStartInfoToModu();
			SetStartInfoToGlobalTrigger(text);
		}
	}

	private void SetStartInfoToModu()
	{
		List<ISevModule> curModuleByType = GetCurModuleByType("SendDatasModule");
		if (curModuleByType.Count == 3)
		{
			ISevModule vmModule = curModuleByType[1];
			SevIO vmIO = (vmModule as SevModule).Inputs.Where((SevIO a) => a.Name.Equals("SendData1")).FirstOrDefault();
			vmIO.RelateIO = new SevConstantIO
			{
				Name = StartSignalOutputOK,
				Root = (vmModule as SevModule)
			};
		}
	}

	private void SetStartInfoToGlobalTrigger(string key)
	{
		if (CurDiagram == null || !(CurDiagram is SevProcedure))
		{
			return;
		}
		SevModule vmModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == 14200);
		if (vmModule == null)
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + "module(sp)\\x64\\Global\\GlobalTriggerModule\\GlobalTriggerModuleCs.dll";
			Assembly assembly = Assembly.LoadFile(path);
			Type type = assembly.GetTypes().FirstOrDefault((Type p) => typeof(ISevModule).IsAssignableFrom(p));
			Activator.CreateInstance(type, SevSolution.Instance);
			vmModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == 14200);
		}
		if (vmModule == null)
		{
			return;
		}
		GlobalTriggerConfig globalTriggerConfig = new GlobalTriggerConfig
		{
			DecorateSource = vmModule
		};
		List<ISevModule> curModuleByType = GetCurModuleByType("SendDatasModule");
		SevModule vmModule2 = null;
		if (curModuleByType.Count == 3)
		{
			vmModule2 = curModuleByType[1] as SevModule;
		}
		if (vmModule2 == null)
		{
			return;
		}
		int moduleId = (int)vmModule2.ID;
		if (!(globalTriggerConfig.CommStrTriggerA.Where((object a) => a is GlobalTriggerStrItem && (a as GlobalTriggerStrItem).TriggerModule == moduleId).FirstOrDefault() is GlobalTriggerStrItem globalTriggerStrItem))
		{
			globalTriggerConfig.AddTrigger("1");
			int index = globalTriggerConfig.CommStrTriggerA.Count - 1;
			GlobalTriggerStrItem globalTriggerStrItem2 = globalTriggerConfig.CommStrTriggerA[index] as GlobalTriggerStrItem;
			globalTriggerStrItem2.TriggerString = key;
			globalTriggerStrItem2.Command = 2;
			globalTriggerStrItem2.TriggerModule = moduleId;
		}
		else
		{
			globalTriggerStrItem.TriggerString = key;
		}
		ISevModule calibModule = GetCurModuleByType("IMVSNPointCalibModu").FirstOrDefault();
		if (calibModule == null)
		{
			calibModule = GetCurModuleByType("IMVSNImageCalibModu").FirstOrDefault();
		}
		if (calibModule != null)
		{
			if (!(globalTriggerConfig.CommStrTriggerA.Where((object a) => a is GlobalTriggerStrItem && (a as GlobalTriggerStrItem).TriggerSelectedModule == calibModule).FirstOrDefault() is GlobalTriggerStrItem globalTriggerStrItem3))
			{
				globalTriggerConfig.AddTrigger("1");
				int index2 = globalTriggerConfig.CommStrTriggerA.Count - 1;
				GlobalTriggerStrItem globalTriggerStrItem4 = globalTriggerConfig.CommStrTriggerA[index2] as GlobalTriggerStrItem;
				globalTriggerStrItem4.TriggerString = key;
				globalTriggerStrItem4.Command = 3;
				globalTriggerStrItem4.TriggerSelectedModule = calibModule;
				globalTriggerStrItem4.TriggerModule = (int)(calibModule as SevModule).ID;
				globalTriggerStrItem4.ParamName = "Clear";
			}
			else
			{
				globalTriggerStrItem3.TriggerString = key;
			}
		}
	}

	private void CalibrationSignal_GotFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			preCalibrationString = textBox.Text;
		}
	}

	private void CalibrationSignal_LostFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox { Text: var text } textBox && !(text == preCalibrationString))
		{
			if (!CheckInputLegal(text))
			{
				textBox.Text = preCalibrationString;
				return;
			}
			CalibrationSignalOutputOK = text + ",1";
			CalibrationSignalOutputNG = text + ",0";
			CalibrationSignalExample = text + ",100.5,56.3,28.1";
			SetProcessTriggerToGlobalTrigger(preCalibrationString, text);
			SetSubscribeToModu();
			preCalibrationString = text;
		}
	}

	private void SetSubscribeToModu()
	{
		if (CurDiagram == null)
		{
			return;
		}
		List<ISevModule> curModuleByType = GetCurModuleByType("SendDatasModule");
		ISevModule vmModule = null;
		if (curModuleByType.Count == 3)
		{
			vmModule = curModuleByType[0];
		}
		if (vmModule == null)
		{
			return;
		}
		ISevModule vmModule2 = GetCurModuleByType("DataAssembleModule").FirstOrDefault();
		if (vmModule2 == null)
		{
			return;
		}
		SevIO vmIO = (vmModule as SevModule).Inputs.Where((SevIO a) => a.Name.Equals("SendData1")).FirstOrDefault();
		if (vmIO != null)
		{
			SevIO vmIO2 = (vmModule2 as SevModule).Outputs.Where((SevIO a) => a.Name.Equals("AssembleResult")).FirstOrDefault();
			if (vmIO2 != null)
			{
				vmIO.RelateIO = vmIO2;
			}
		}
	}

	private void EndSignal_GotFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			preEndString = textBox.Text;
		}
	}

	private void EndSignal_LostFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox { Text: var text } textBox && !(text == preEndString))
		{
			if (!CheckInputLegal(text))
			{
				textBox.Text = preEndString;
				return;
			}
			EndSignalOutputOK = text + ",1";
			EndSignalOutputNG = text + ",0";
			SetEndInfoToModu();
			SetEndInfoToGlobalTrigger(text);
		}
	}

	private void SetEndInfoToModu()
	{
		List<ISevModule> curModuleByType = GetCurModuleByType("SendDatasModule");
		if (curModuleByType.Count == 3)
		{
			ISevModule vmModule = curModuleByType[2];
			SevIO vmIO = (vmModule as SevModule).Inputs.Where((SevIO a) => a.Name.Equals("SendData1")).FirstOrDefault();
			vmIO.RelateIO = new SevConstantIO
			{
				Name = EndSignalOutputOK,
				Root = (vmModule as SevModule)
			};
		}
	}

	private void SetEndInfoToGlobalTrigger(string key)
	{
		if (CurDiagram == null || !(CurDiagram is SevProcedure))
		{
			return;
		}
		SevModule vmModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == 14200);
		if (vmModule == null)
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + "module(sp)\\x64\\Global\\GlobalTriggerModule\\GlobalTriggerModuleCs.dll";
			Assembly assembly = Assembly.LoadFile(path);
			Type type = assembly.GetTypes().FirstOrDefault((Type p) => typeof(ISevModule).IsAssignableFrom(p));
			Activator.CreateInstance(type, SevSolution.Instance);
			vmModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == 14200);
		}
		if (vmModule == null)
		{
			return;
		}
		GlobalTriggerConfig globalTriggerConfig = new GlobalTriggerConfig
		{
			DecorateSource = vmModule
		};
		List<ISevModule> curModuleByType = GetCurModuleByType("SendDatasModule");
		SevModule vmModule2 = null;
		if (curModuleByType.Count == 3)
		{
			vmModule2 = curModuleByType[2] as SevModule;
		}
		if (vmModule2 != null)
		{
			int moduleId = (int)vmModule2.ID;
			if (!(globalTriggerConfig.CommStrTriggerA.Where((object a) => a is GlobalTriggerStrItem && (a as GlobalTriggerStrItem).TriggerModule == moduleId).FirstOrDefault() is GlobalTriggerStrItem globalTriggerStrItem))
			{
				globalTriggerConfig.AddTrigger("1");
				int index = globalTriggerConfig.CommStrTriggerA.Count - 1;
				GlobalTriggerStrItem globalTriggerStrItem2 = globalTriggerConfig.CommStrTriggerA[index] as GlobalTriggerStrItem;
				globalTriggerStrItem2.TriggerString = key;
				globalTriggerStrItem2.Command = 2;
				globalTriggerStrItem2.TriggerModule = moduleId;
			}
			else
			{
				globalTriggerStrItem.TriggerString = key;
			}
		}
	}

	private void TeachSignal_GotFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			preTeachString = textBox.Text;
		}
	}

	private void TeachSignal_LostFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox { Text: var text } textBox && !(text == preTeachString))
		{
			if (!CheckInputLegal(text))
			{
				textBox.Text = preTeachString;
				return;
			}
			TeachSignalOutputOK = text + ",1";
			TeachSignalOutputNG = text + ",0";
			SetSubscribeToModu();
			SetProcessTriggerToGlobalTrigger(preTeachString, text);
			SetTeachInfoToModu(text);
			preTeachString = text;
		}
	}

	private void SetTeachInfoToModu(string techText)
	{
		if (CurDiagram == null)
		{
			return;
		}
		List<ISevModule> curModuleByType = GetCurModuleByType("DataAnalysisModule");
		ISevModule vmModule = null;
		if (curModuleByType.Count == 1)
		{
			vmModule = curModuleByType[0];
		}
		if (vmModule == null)
		{
			return;
		}
		ISevModule vmModule2 = GetCurModuleByType("IMVSNPointCalibModu").FirstOrDefault();
		if (vmModule2 == null)
		{
			vmModule2 = GetCurModuleByType("IMVSMapCalibModu").FirstOrDefault();
		}
		if (vmModule2 == null)
		{
			return;
		}
		SevIO vmIO = (vmModule2 as SevModule).Inputs.Where((SevIO a) => a.Name.Equals("Trigger") || a.Name.Equals("%Trigger%")).FirstOrDefault();
		if (vmIO == null)
		{
			return;
		}
		SevIO vmIO2 = (vmModule as SevModule).Outputs.Where((SevIO a) => a.Name.Equals("C") || a.Name.Equals("%C%")).FirstOrDefault();
		if (vmIO2 != null)
		{
			vmIO.RelateIO = vmIO2;
			SevIO vmIO3 = (vmModule2 as SevModule).Inputs.Where((SevIO a) => a.Name.Equals("TeachFlagInput") || a.Name.Equals("%TeachFlagInput%")).FirstOrDefault();
			if (vmIO3 != null)
			{
				vmIO3.RelateIO = new SevConstantIO
				{
					Name = techText,
					Root = (vmModule as SevModule)
				};
			}
		}
	}

	private void SetProcessTriggerToGlobalTrigger(string oldKey, string key)
	{
		if (CurDiagram == null || !(CurDiagram is SevProcedure))
		{
			return;
		}
		SevModule vmModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == 14200);
		if (vmModule == null)
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + "module(sp)\\x64\\Global\\GlobalTriggerModule\\GlobalTriggerModuleCs.dll";
			Assembly assembly = Assembly.LoadFile(path);
			Type type = assembly.GetTypes().FirstOrDefault((Type p) => typeof(ISevModule).IsAssignableFrom(p));
			Activator.CreateInstance(type, SevSolution.Instance);
			vmModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == 14200);
		}
		if (vmModule != null)
		{
			GlobalTriggerConfig globalTriggerConfig = new GlobalTriggerConfig
			{
				DecorateSource = vmModule
			};
			int processId = (int)(CurDiagram as SevProcedure).ID;
			if (!(globalTriggerConfig.CommStrTriggerA.Where((object a) => a is GlobalTriggerStrItem && (a as GlobalTriggerStrItem).TriggerPeocessID == processId && (a as GlobalTriggerStrItem).TriggerString == oldKey).FirstOrDefault() is GlobalTriggerStrItem globalTriggerStrItem))
			{
				globalTriggerConfig.AddTrigger("1");
				int index = globalTriggerConfig.CommStrTriggerA.Count - 1;
				GlobalTriggerStrItem globalTriggerStrItem2 = globalTriggerConfig.CommStrTriggerA[index] as GlobalTriggerStrItem;
				globalTriggerStrItem2.TriggerString = key;
				globalTriggerStrItem2.Command = 1;
				globalTriggerStrItem2.MatchMode = 1;
				globalTriggerStrItem2.TriggerPeocessID = processId;
			}
			else
			{
				globalTriggerStrItem.TriggerString = key;
			}
		}
	}

	private void TriggerSignal_GotFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			preTriggerString = textBox.Text;
		}
	}

	private void TriggerSignal_LostFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox { Text: var text } textBox && !(text == preTriggerString))
		{
			if (!CheckInputLegal(text))
			{
				textBox.Text = preTriggerString;
				return;
			}
			SetSubscribeToModuStatic(text);
			SetTriggerInfoToGlobalTrigger(text);
		}
	}

	private void SetSubscribeToModuStatic(string key)
	{
		if (CurDiagram == null || CurDiagram.CalibrationData == null || !(CurDiagram.CalibrationData is CalibrationGuideData))
		{
			return;
		}
		ISevModule vmModule = GetCurModuleByType("DataAssembleModule").FirstOrDefault();
		if (vmModule == null)
		{
			return;
		}
		SevIO vmIO = (vmModule as SevModule).Inputs.Where((SevIO a) => a.Name.Equals("in0") || a.Name.Equals("%in0%")).FirstOrDefault();
		if (vmIO != null)
		{
			vmIO.RelateIO = new SevConstantIO
			{
				Name = key,
				Root = (vmModule as SevModule)
			};
		}
		ISevModule vmModule2 = GetCurModuleByType("SendDatasModule").FirstOrDefault();
		if (vmModule2 == null)
		{
			return;
		}
		SevIO vmIO2 = (vmModule2 as SevModule).Inputs.Where((SevIO a) => a.Name.Equals("SendData1")).FirstOrDefault();
		if (vmIO2 != null)
		{
			SevIO vmIO3 = (vmModule as SevModule).Outputs.Where((SevIO a) => a.Name.Equals("AssembleResult")).FirstOrDefault();
			if (vmIO3 != null)
			{
				vmIO2.RelateIO = vmIO3;
			}
		}
	}

	private void SetTriggerInfoToGlobalTrigger(string key)
	{
		if (CurDiagram == null || !(CurDiagram is SevProcedure))
		{
			return;
		}
		SevModule vmModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == 14200);
		if (vmModule == null)
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + "module(sp)\\x64\\Global\\GlobalTriggerModule\\GlobalTriggerModuleCs.dll";
			Assembly assembly = Assembly.LoadFile(path);
			Type type = assembly.GetTypes().FirstOrDefault((Type p) => typeof(ISevModule).IsAssignableFrom(p));
			Activator.CreateInstance(type, SevSolution.Instance);
			vmModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == 14200);
		}
		if (vmModule != null)
		{
			GlobalTriggerConfig globalTriggerConfig = new GlobalTriggerConfig
			{
				DecorateSource = vmModule
			};
			int processId = (int)(CurDiagram as SevProcedure).ID;
			if (!(globalTriggerConfig.CommStrTriggerA.Where((object a) => a is GlobalTriggerStrItem && (a as GlobalTriggerStrItem).TriggerPeocessID == processId).FirstOrDefault() is GlobalTriggerStrItem globalTriggerStrItem))
			{
				globalTriggerConfig.AddTrigger("1");
				int index = globalTriggerConfig.CommStrTriggerA.Count - 1;
				GlobalTriggerStrItem globalTriggerStrItem2 = globalTriggerConfig.CommStrTriggerA[index] as GlobalTriggerStrItem;
				globalTriggerStrItem2.TriggerString = key;
				globalTriggerStrItem2.Command = 1;
				globalTriggerStrItem2.TriggerPeocessID = processId;
			}
			else
			{
				globalTriggerStrItem.TriggerString = key;
			}
		}
	}

	private void CameraOneSignal_GotFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			preCameraOneString = textBox.Text;
		}
	}

	private void CameraOneSignal_LostFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox { Text: var text } textBox && !(text == preCameraOneString))
		{
			if (!CheckInputLegal(text))
			{
				textBox.Text = preCameraOneString;
				return;
			}
			SetProcessTriggerToGlobalTrigger(preCameraOneString, text);
			preCameraOneString = text;
			SetInfoToBranchString();
		}
	}

	private void CameraTwoSignal_GotFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			preCameraTwoString = textBox.Text;
		}
	}

	private void CameraTwoSignal_LostFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox { Text: var text } textBox && !(text == preCameraTwoString))
		{
			if (!CheckInputLegal(text))
			{
				textBox.Text = preCameraTwoString;
				return;
			}
			SetProcessTriggerToGlobalTrigger(preCameraTwoString, text);
			preCameraTwoString = text;
			SetInfoToBranchString();
		}
	}

	private void ReflectTeachSignal_GotFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			preReflectTeachString = textBox.Text;
		}
	}

	private void ReflectTeachSignal_LostFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox { Text: var text } textBox && !(text == preReflectTeachString))
		{
			if (!CheckInputLegal(text))
			{
				textBox.Text = preReflectTeachString;
				return;
			}
			SetProcessTriggerToGlobalTrigger(preReflectTeachString, text);
			SetTeachInfoToModu(text);
			preReflectTeachString = text;
			SetInfoToBranchString();
		}
	}

	private void SetInfoToBranchString()
	{
		if (CurDiagram == null)
		{
			return;
		}
		ISevModule vmModule = GetCurModuleByType("BranchStringCpmL").FirstOrDefault();
		if (vmModule == null)
		{
			return;
		}
		List<ISevModule> curModuleByType = GetCurModuleByType("ImageSourceModule");
		if (curModuleByType.Count == 2)
		{
			ISevModule vmModule2 = GetCurModuleByType("IMVSMapCalibModu").FirstOrDefault();
			if (vmModule2 != null)
			{
				int iD = (int)curModuleByType[0].ID;
				int iD2 = (int)curModuleByType[1].ID;
				int iD3 = (int)vmModule2.ID;
				SetModuleInfo(vmModule, "ModuleInfoList", $"{iD}#{preCameraOneString}#0${iD2}#{preCameraTwoString}#0${iD3}#{preReflectTeachString}#0$");
			}
		}
	}

	private void SetSubscribeToModuReflectTeach()
	{
		if (CurDiagram == null)
		{
			return;
		}
		ISevModule vmModule = GetCurModuleByType("DataAssembleModule").LastOrDefault();
		if (vmModule == null)
		{
			return;
		}
		List<ISevModule> curModuleByType = GetCurModuleByType("SendDatasModule");
		ISevModule vmModule2 = null;
		if (Enumerable.Count(curModuleByType) == 1)
		{
			vmModule2 = curModuleByType[0];
		}
		if (vmModule2 == null)
		{
			return;
		}
		SevIO vmIO = (vmModule2 as SevModule).Inputs.Where((SevIO a) => a.Name.Equals("SendData1")).FirstOrDefault();
		if (vmIO != null)
		{
			SevIO vmIO2 = (vmModule as SevModule).Outputs.Where((SevIO a) => a.Name.Equals("AssembleResult")).FirstOrDefault();
			if (vmIO2 != null)
			{
				vmIO.RelateIO = vmIO2;
			}
		}
	}
}
