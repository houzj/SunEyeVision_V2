using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Xml;
using GateWay.Localization;
using GateWay.XmlParser.ParamTab;
using GateWayCommonLib;
using GateWayServer;

namespace GateWayFramework;

public partial class MainArea : UserControl, IDisposable, IComponentConnector
{
	public static readonly DependencyProperty ExternContentProperty = DependencyProperty.Register("ExternContent", typeof(object), typeof(MainArea), new PropertyMetadata(null));

	public static readonly DependencyProperty ExternHeaderTemplateProperty = DependencyProperty.Register("ExternHeaderTemplate", typeof(object), typeof(MainArea), new PropertyMetadata(null));

	public static readonly DependencyProperty ExternContentItemProperty = DependencyProperty.Register("ExternContentItem", typeof(object), typeof(MainArea), new PropertyMetadata(null));

	public static readonly DependencyProperty ExternTitleProperty = DependencyProperty.Register("ExternTitle", typeof(object), typeof(MainArea), new PropertyMetadata(""));

	public static readonly DependencyProperty ExternVisiableProperty = DependencyProperty.Register("ExternVisiable", typeof(object), typeof(MainArea), new PropertyMetadata(false));

	public static readonly DependencyProperty ReceiveEventVisiableProperty = DependencyProperty.Register("ReceiveEventVisiable", typeof(object), typeof(MainArea), new PropertyMetadata(true));

	public static readonly DependencyProperty SendEventVisiableProperty = DependencyProperty.Register("SendEventVisiable", typeof(object), typeof(MainArea), new PropertyMetadata(true));

	public static readonly DependencyProperty TriggerVisiableProperty = DependencyProperty.Register("TriggerVisiable", typeof(object), typeof(MainArea), new PropertyMetadata(true));

	public static readonly DependencyProperty HeartVisiableProperty = DependencyProperty.Register("HeartVisiable", typeof(object), typeof(MainArea), new PropertyMetadata(true));

	public static readonly DependencyProperty IsRuningProperty = DependencyProperty.Register("IsRuning", typeof(object), typeof(MainArea), new PropertyMetadata(false, OnRunStatusChanged));

	public static readonly DependencyProperty ColorThemeProperty = DependencyProperty.Register("ColorTheme", typeof(SolidColorBrush), typeof(MainArea), new PropertyMetadata(null));

	public static readonly DependencyProperty LightColorThemeProperty = DependencyProperty.Register("LightColorTheme", typeof(SolidColorBrush), typeof(MainArea), new PropertyMetadata(null));

	public Action SelectedGlobalTriggerControl;

	public static readonly DependencyProperty GlobalTriggerControlProperty = DependencyProperty.Register("GlobalTriggerControl", typeof(Control), typeof(MainArea), new PropertyMetadata(null));

	private string curLange = "";

	private static bool IsCanOperate = true;

	public object ExternContent
	{
		get
		{
			return GetValue(ExternContentProperty);
		}
		set
		{
			SetValue(ExternContentProperty, value);
		}
	}

	public object ExternHeaderTemplate
	{
		get
		{
			return GetValue(ExternHeaderTemplateProperty);
		}
		set
		{
			SetValue(ExternHeaderTemplateProperty, value);
		}
	}

	public object ExternContentItem
	{
		get
		{
			return GetValue(ExternContentItemProperty);
		}
		set
		{
			SetValue(ExternContentItemProperty, value);
		}
	}

	public string ExternTitle
	{
		get
		{
			return (string)GetValue(ExternTitleProperty);
		}
		set
		{
			SetValue(ExternTitleProperty, value);
		}
	}

	public bool ExternVisiable
	{
		get
		{
			return (bool)GetValue(ExternVisiableProperty);
		}
		set
		{
			SetValue(ExternVisiableProperty, value);
		}
	}

	public bool ReceiveEventVisiable
	{
		get
		{
			return (bool)GetValue(ReceiveEventVisiableProperty);
		}
		set
		{
			SetValue(ReceiveEventVisiableProperty, value);
		}
	}

	public bool SendEventVisiable
	{
		get
		{
			return (bool)GetValue(SendEventVisiableProperty);
		}
		set
		{
			SetValue(SendEventVisiableProperty, value);
		}
	}

	public bool TriggerVisiable
	{
		get
		{
			return (bool)GetValue(TriggerVisiableProperty);
		}
		set
		{
			SetValue(TriggerVisiableProperty, value);
		}
	}

	public bool HeartVisiable
	{
		get
		{
			return (bool)GetValue(HeartVisiableProperty);
		}
		set
		{
			SetValue(HeartVisiableProperty, value);
		}
	}

	public bool IsRuning
	{
		get
		{
			return (bool)GetValue(IsRuningProperty);
		}
		set
		{
			SetValue(IsRuningProperty, value);
		}
	}

	public SolidColorBrush ColorTheme
	{
		get
		{
			return (SolidColorBrush)GetValue(ColorThemeProperty);
		}
		set
		{
			SetValue(ColorThemeProperty, value);
		}
	}

	public SolidColorBrush LightColorTheme
	{
		get
		{
			return (SolidColorBrush)GetValue(LightColorThemeProperty);
		}
		set
		{
			SetValue(LightColorThemeProperty, value);
		}
	}

	public Control GlobalTriggerControl
	{
		get
		{
			return (Control)GetValue(GlobalTriggerControlProperty);
		}
		set
		{
			SetValue(GlobalTriggerControlProperty, value);
		}
	}

	public event UpdateCommDeviceDelegate UpdateCommDeviceEvent;

	public event UpdateEventParamDelegate EventParamChangeCallBack;

	public event Action<bool> ParamsStateChangeCallBack;

	private void GlobalTriggerControl_Loaded(object sender, RoutedEventArgs e)
	{
		SelectedGlobalTriggerControl?.Invoke();
	}

	public MainArea()
	{
		InitializeComponent();
		AddReceiveDataHandle();
		AddSetCurCommDeviceHandler();
		AddCommunicationDeviceMgrLoadingHandler();
		Loaded += MainArea_Loaded;
	}

	private void LoadLoading(bool isOpen)
	{
		Dispatcher?.Invoke(() =>
		{
			if (isOpen)
			{
				rootBoder.Opacity = 0.5;
				rootProgressBar.Visibility = Visibility.Visible;
			}
			else
			{
				rootBoder.Opacity = 1.0;
				rootProgressBar.Visibility = Visibility.Hidden;
			}
		});
	}

	private void AddCommunicationDeviceMgrLoadingHandler()
	{
		CommunicationDeviceMgr.Instance.OnLoading -= LoadLoading;
		CommunicationDeviceMgr.Instance.OnLoading += LoadLoading;
	}

	private void AddReceiveDataHandle()
	{
		if (CommunicationDeviceMgr.Instance?.ItemsA != null)
		{
			CollectionChangedEventManager.RemoveHandler(CommunicationDeviceMgr.Instance.ItemsA, ItemsA_CollectionChanged);
			CollectionChangedEventManager.AddHandler(CommunicationDeviceMgr.Instance.ItemsA, ItemsA_CollectionChanged);
		}
	}

	private void ItemsA_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		IList newItems = e.NewItems;
		if (newItems != null && newItems[0] is CommunicationDevice communicationDevice)
		{
			if (e.Action == NotifyCollectionChangedAction.Add)
			{
				communicationDevice.PropertyChanged += CurCommDeviceA_PropertyChanged;
			}
			else if (e.Action == NotifyCollectionChangedAction.Remove)
			{
				communicationDevice.PropertyChanged -= CurCommDeviceA_PropertyChanged;
			}
		}
	}

	private void CurCommDeviceA_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!(sender is CommunicationDevice communicationDevice) || !(e.PropertyName == "RecvMsgRecord"))
		{
			return;
		}
		ObservableCollection<object> itemsA = ReceiveDataItemMgr.Instance.ItemsA;
		if (itemsA == null || itemsA.Count <= 0)
		{
			return;
		}
		foreach (object item in ReceiveDataItemMgr.Instance.ItemsA)
		{
			if (item is ReceiveEventDataItem receiveEventDataItem && receiveEventDataItem._bindDevice.CurValueA == communicationDevice.nNodeID)
			{
				receiveEventDataItem.RecvMsgRecord = communicationDevice.RecvMsgRecord;
			}
		}
	}

	private void AddSetCurCommDeviceHandler()
	{
		if (ReceiveDataItemMgr.Instance?.ItemsA != null)
		{
			CollectionChangedEventManager.AddHandler(ReceiveDataItemMgr.Instance.ItemsA, MgrItemsA_CollectionChanged);
			PropertyChangedEventManager.AddHandler((INotifyPropertyChanged)ReceiveDataItemMgr.Instance, Instance_PropertyChanged, "SelectedItem");
		}
	}

	private void Instance_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (sender is ReceiveDataItemMgr { SelectedItem: EventDataItem { _bindDevice: not null } selectedItem })
		{
			SetCurCommDeviceByDeviceId(selectedItem._bindDevice.CurValueA);
		}
	}

	private void MgrItemsA_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		IList newItems = e.NewItems;
		if (newItems != null && newItems[0] is EventDataItem eventDataItem)
		{
			if (e.Action == NotifyCollectionChangedAction.Add)
			{
				PropertyChangedEventManager.AddHandler(eventDataItem.BindDevice, BindDevice_PropertyChanged, "CurValueA");
			}
			else if (e.Action == NotifyCollectionChangedAction.Remove)
			{
				PropertyChangedEventManager.RemoveHandler(eventDataItem.BindDevice, BindDevice_PropertyChanged, "CurValueA");
			}
		}
	}

	private void BindDevice_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (sender is Enumeration enumeration && e.PropertyName == "CurValueA")
		{
			SetCurCommDeviceByDeviceId(enumeration.CurValueA);
		}
	}

	private void SetCurCommDeviceByDeviceId(int deviceId)
	{
		CommunicationDevice communicationDevice = (CommunicationDevice)CommunicationDeviceMgr.Instance.ItemsA.FirstOrDefault((object d) => d is CommunicationDevice communicationDevice2 && communicationDevice2.nNodeID == deviceId);
		if (communicationDevice != null && ReceiveDataItemMgr.Instance.SelectedItem is ReceiveEventDataItem receiveEventDataItem)
		{
			CommunicationDeviceMgr instance = CommunicationDeviceMgr.Instance;
			bool isHexShow = (receiveEventDataItem.IsHexShow = false);
			instance.IsHexShow = isHexShow;
			receiveEventDataItem.RecvMsgRecord = communicationDevice.RecvMsgRecord;
		}
	}

	private void MainArea_Loaded(object sender, RoutedEventArgs e)
	{
		ResourceDictionary resourceDictionary = new ResourceDictionary
		{
			Source = new Uri("/GateWay.Xml;Component/Styles/ColorStyle/ColorStyle.xaml", UriKind.RelativeOrAbsolute)
		};
		if (resourceDictionary["ColTheme"] is SolidColorBrush && ColorTheme != null)
		{
			resourceDictionary["ColTheme"] = ColorTheme;
		}
		if (resourceDictionary["ColThemeLight"] is SolidColorBrush && LightColorTheme != null && LightColorTheme.Color.ToString() != "#20E76900")
		{
			resourceDictionary["ColThemeLight"] = LightColorTheme;
		}
		WindowExt.ColorResources = resourceDictionary;
		Resources.MergedDictionaries.Add(resourceDictionary);
		if (GlobalTriggerControl == null)
		{
			globalTriggerTabItem.Visibility = Visibility.Collapsed;
		}
		else
		{
			GlobalTriggerControl.Loaded += GlobalTriggerControl_Loaded;
		}
	}

	public void InitSource(GateWayParams gateWayParams)
	{
		InitSource();
		if (gateWayParams.ThirdOwnr == 1)
		{
			CommunicationDeviceMgr.IsVM = true;
		}
		if (gateWayParams.RemoteMode == 1)
		{
			CommunicationDeviceMgr.IsRemoteMode = true;
		}
		int num = MainWindowData.GetInstance().InitSdk(gateWayParams.SdkPort, gateWayParams.SdkIP, CommunicationDeviceMgr.IsVM);
		if (num != 0)
		{
			throw new Exception(num.ToString());
		}
	}

	public void InitSource()
	{
		communicateConfig.DataContext = CommunicationDeviceMgr.Instance;
		ReceiveDataItemMgr.Instance.EventType = 0;
		receiveEventConfig.DataContext = ReceiveDataItemMgr.Instance;
		SendDataItemMgr.Instance.EventType = 1;
		sendEventConfig.DataContext = SendDataItemMgr.Instance;
		heartBeatConfig.DataContext = HeartBeatMgr.Instance;
		this.Register<AddCommunicationDeviceDlg>("AddCommunicationDeviceDlg");
		this.Register<AddCommunicationAddressDlg>("AddCommunicationAddressDlg");
		this.Register<ModifyCommunicationDeviceDlg>("ModifyCommunicationDeviceDlg");
		this.Register<AddEventDlg>("AddEventDlg");
		this.Register<ModifyEventDlg>("ModifyEventDlg");
		this.Register<AddressSendDataDlg>("AddressSendDataDlg");
		this.Register<AddressRecvRecordDlg>("AddressRecvRecordDlg");
		CommunicationDeviceMgr.Instance.UpdateCommDeviceDlg -= Instance_UpdateCommDeviceDlg;
		SendDataItemMgr.Instance.EventParamChangeCallBack -= Instance_EventParamChangeCallBack;
		ReceiveDataItemMgr.Instance.EventParamChangeCallBack -= Instance_EventParamChangeCallBack;
		CommunicationDeviceMgr.Instance.UpdateCommDeviceDlg += Instance_UpdateCommDeviceDlg;
		SendDataItemMgr.Instance.EventParamChangeCallBack += Instance_EventParamChangeCallBack;
		ReceiveDataItemMgr.Instance.EventParamChangeCallBack += Instance_EventParamChangeCallBack;
		GatewaySdkManager.Instance.ParamsStateChanged -= Instance_ParamsStateChanged;
		GatewaySdkManager.Instance.ParamsStateChanged += Instance_ParamsStateChanged;
	}

	public void UpdateLanguage(string LanguageName)
	{
		if (!string.IsNullOrEmpty(LanguageName) && !(LanguageName == curLange))
		{
			AppLocalizationService.CurLanguageDefine = CultureInfo.GetCultureInfo(LanguageName);
			AppLocalizationService.ChangeLanguage(LanguageName);
			curLange = LanguageName;
			HeartBeatMgr.Instance.LangChanged(LanguageName);
			ApplicationWidth.Instance.UpdateWidth();
		}
	}

	private string GetLangType()
	{
		string result = "zh-cn".ToString();
		try
		{
			string filename = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "\\MenuItems.xml";
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(filename);
			XmlNode xmlNode = xmlDocument.SelectSingleNode("//LangCurType");
			if (xmlNode == null)
			{
				return result;
			}
			result = xmlNode.InnerText;
			return result;
		}
		catch (Exception)
		{
			return result;
		}
	}

	public void InitSDK(int nPort, bool isVM)
	{
		MainWindowData.GetInstance().InitSdk(nPort, "127.0.0.1", isVM);
		if (isVM)
		{
			CommunicationDeviceMgr.IsVM = true;
		}
	}

	public void Dispose()
	{
		MainWindowData.GetInstance().DeInitSdk();
	}

	public void SetTechOperate(bool canOperate)
	{
		IsCanOperate = !canOperate;
		CommunicationDeviceMgr.Instance.CanOperate = IsCanOperate && !IsRuning;
		SendDataItemMgr.Instance.CanOperate = IsCanOperate && !IsRuning;
		ReceiveDataItemMgr.Instance.CanOperate = IsCanOperate && !IsRuning;
		HeartBeatMgr.Instance.CanOperate = IsCanOperate && !IsRuning;
	}

	private static void OnRunStatusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		bool flag = !(bool)e.NewValue;
		CommunicationDeviceMgr.Instance.IsRuning = flag;
		SendDataItemMgr.Instance.IsRuning = flag;
		ReceiveDataItemMgr.Instance.IsRuning = flag;
		HeartBeatMgr.Instance.IsRuning = flag;
		bool canOperate = IsCanOperate & flag;
		CommunicationDeviceMgr.Instance.CanOperate = canOperate;
		SendDataItemMgr.Instance.CanOperate = canOperate;
		ReceiveDataItemMgr.Instance.CanOperate = canOperate;
		HeartBeatMgr.Instance.CanOperate = canOperate;
	}

	public void ResetParamFlag()
	{
		GatewaySdkManager.Instance.ParamSeted = false;
	}

	private void Instance_UpdateCommDeviceDlg(int commId, int addressId, CommDeviceOperate deviceOperate)
	{
		UpdateCommDeviceEvent?.Invoke(commId, addressId, deviceOperate);
	}

	private void Instance_EventParamChangeCallBack(OperateParams operateParams)
	{
		EventParamChangeCallBack?.Invoke(operateParams);
	}

	private void Instance_ParamsStateChanged(bool obj)
	{
		if (TitleMenueItemData.IsGetParamComplete)
		{
			ParamsStateChangeCallBack?.Invoke(obj);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
