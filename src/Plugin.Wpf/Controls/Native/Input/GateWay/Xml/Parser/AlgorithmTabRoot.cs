using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Xml;
using SunEyeVision.SourceCommon.GateWay.BaseXml;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.GateWay.Interface;
using SunEyeVision.SourceCommon.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class AlgorithmTabRoot : BaseNode, INotifyPropertyChanged, IOwner, IRoot, IItemsRoot
{
	public bool CustomMaxButtonVisibility;

	public bool CustomMinButtonVisibility;

	public bool CustomShowInTaskbar;

	public float CustomTabWidth = 420f;

	public float CustomTabHeight = 650f;

	public float CustomTabCHWidth = 380f;

	public float CustomTabENWidth = 460f;

	public bool IsFullScreen = true;

	private static object syncObj = new object();

	public static AlgorithmTabRoot instance = null;

	private object _owner;

	public ObservableCollection<object> Tabs;

	private ObservableCollection<object> VisibleTabs;

	public ObservableCollection<object> BottomExcuteButtons;

	public bool IsOnInit { get; set; }

	public object Owner
	{
		get
		{
			return _owner;
		}
		set
		{
			_owner = value;
			if (Owner_Set != null)
			{
				Owner_Set(this, new EventArgs());
			}
		}
	}

	public ObservableCollection<object> TabsA
	{
		get
		{
			return Tabs;
		}
		set
		{
			if (Tabs != value)
			{
				Tabs = value;
				OnPropertyChanged("TabsA");
			}
		}
	}

	public ObservableCollection<object> VisibleTabsA
	{
		get
		{
			if (VisibleTabs == null)
			{
				VisibleTabs = new ObservableCollection<object>();
				if (Tabs == null)
				{
					return VisibleTabs;
				}
				foreach (Tab tab in Tabs)
				{
					if (tab.IsVisible)
					{
						VisibleTabs.Add(tab);
					}
				}
			}
			return VisibleTabs;
		}
		set
		{
			VisibleTabs = value;
			OnPropertyChanged("VisibleTabsA");
		}
	}

	public ObservableCollection<object> BottomExcuteButtonsA
	{
		get
		{
			return BottomExcuteButtons;
		}
		set
		{
			if (BottomExcuteButtons != value)
			{
				BottomExcuteButtons = value;
				OnPropertyChanged("BottomExcuteButtonsA");
			}
		}
	}

	public bool IsContainDisplayItem
	{
		get
		{
			if (TabsA != null)
			{
				return TabsA.OfType<Tab>().FirstOrDefault((Tab p) => p.IsContainDisplayItem) != null;
			}
			return false;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public event EventHandler Owner_Set;

	public event EventHandler XmlLoaded;

	protected virtual void OnPropertyChanged(string proName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(proName));
		}
	}

	public static AlgorithmTabRoot GetInstance()
	{
		return instance;
	}

	public static AlgorithmTabRoot GetInstance(string path)
	{
		lock (syncObj)
		{
			instance = new AlgorithmTabRoot(path);
		}
		return instance;
	}

	public override BaseNode Init(XmlNode node)
	{
		string text = BaseNode.defaultNameSpace;
		BaseNode.defaultNameSpace = "GateWay.XmlParser.ParamTab";
		base.Init(node);
		BaseNode.defaultNameSpace = text;
		if (XmlLoaded != null)
		{
			XmlLoaded(this, new EventArgs());
		}
		SetParentNode(null);
		OnXmlLoaded();
		return this;
	}

	public void Load(byte[] fileData)
	{
		loadXml(fileData, ignoreUnknown: true);
	}

	public void OnXmlLoaded()
	{
		IsOnInit = true;
		if (Tabs != null)
		{
			foreach (Tab tab in Tabs)
			{
				tab.OnXmlLoaded();
			}
		}
		IsOnInit = false;
	}

	public AlgorithmTabRoot()
	{
	}

	private AlgorithmTabRoot(string path)
		: this()
	{
		try
		{
			loadXml(path, ignoreUnknown: true);
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public bool InitItemsValueUnit()
	{
		if (Tabs != null)
		{
			foreach (Tab tab in Tabs)
			{
				if (!tab.InitItemsValueUnit())
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool GetItemsValueUnit()
	{
		foreach (Tab tab in Tabs)
		{
			if (!tab.GetItemsValueUnit())
			{
				return false;
			}
		}
		return true;
	}

	public void DoIniter()
	{
		if (Tabs == null)
		{
			return;
		}
		foreach (Tab tab in Tabs)
		{
			tab.DoIniter();
		}
	}

	public void DoFinish()
	{
		if (Tabs == null)
		{
			return;
		}
		foreach (Tab tab in Tabs)
		{
			tab.DoFinish();
		}
	}

	public BaseNode FindBaseNodeByName(string Name)
	{
		if (Tabs != null)
		{
			foreach (Tab tab in Tabs)
			{
				BaseNode baseNode = tab.FindBaseNodeByName(Name);
				if (baseNode != null)
				{
					return baseNode;
				}
			}
		}
		return null;
	}

	public bool GetInitameValueItems()
	{
		List<NameValueItem> list = new List<NameValueItem>();
		foreach (Tab tab in Tabs)
		{
			IList list2 = tab?.AllNodes();
			if (list2 == null || list2.Count <= 0)
			{
				continue;
			}
			foreach (object item in list2)
			{
				if (item is NameValueItem { IsInitGetValue: false } nameValueItem && !string.IsNullOrEmpty(nameValueItem.AlgorithmIndex) && int.TryParse(nameValueItem.AlgorithmIndex, out var _))
				{
					list.Add(nameValueItem);
				}
			}
		}
		NameValueItem nameValueItem2 = list.FirstOrDefault((NameValueItem t) => t.Name == "ReConnectState");
		if (nameValueItem2 != null && bool.TryParse(nameValueItem2.Value, out var result2) && result2 && nameValueItem2.SetParamUnit() == -1)
		{
			string lang = AppLocalizationService.GetLang("Lang_zmqGetOT");
			HikMessageBox.Show("Lang_CommOT", lang + " " + AppLocalizationService.GetLang(nameValueItem2.DisplayName) + " " + nameValueItem2.ComName, MessageIcons.Error);
			return false;
		}
		NameValueItem nameValueItem3 = list.FirstOrDefault((NameValueItem t) => t.Name == "ComPort");
		if (nameValueItem3 is EnumEntryCOM { CurValueA: >0 } enumEntryCOM && enumEntryCOM.SetParamUnit() == -1)
		{
			string lang2 = AppLocalizationService.GetLang("Lang_zmqGetOT");
			HikMessageBox.Show("Lang_CommOT", lang2 + " " + AppLocalizationService.GetLang(nameValueItem2.DisplayName) + " " + nameValueItem2.ComName, MessageIcons.Error);
			return false;
		}
		NameValueItem nameValueItem4 = list.FirstOrDefault((NameValueItem t) => t.Name == "DeviceInfo");
		if (nameValueItem4 is EnumEntryLight { CurValueA: >0 } enumEntryLight && enumEntryLight.SetParamUnit() == -1)
		{
			string lang3 = AppLocalizationService.GetLang("Lang_zmqGetOT");
			HikMessageBox.Show("Lang_CommOT", lang3 + " " + AppLocalizationService.GetLang(nameValueItem2.DisplayName) + " " + nameValueItem2.ComName, MessageIcons.Error);
			return false;
		}
		list = list.OrderBy((NameValueItem n) => int.Parse(n.AlgorithmIndex)).ToList();
		foreach (NameValueItem item2 in list)
		{
			if (item2.GetParamUnit() == -1)
			{
				string lang4 = AppLocalizationService.GetLang("Lang_zmqGetOT");
				HikMessageBox.Show("Lang_CommOT", lang4 + " " + AppLocalizationService.GetLang(item2.DisplayName) + " " + item2.ComName, MessageIcons.Error);
				return false;
			}
		}
		return true;
	}

	public List<NameValueItem> GetInitNameValueItems(out IOInputList iOInputs)
	{
		List<NameValueItem> list = new List<NameValueItem>();
		iOInputs = null;
		foreach (Tab tab in Tabs)
		{
			IList list2 = tab?.AllNodes();
			if (list2 == null || list2.Count <= 0)
			{
				continue;
			}
			foreach (object item in list2)
			{
				if (item is NameValueItem nameValueItem)
				{
					if (nameValueItem.IsInitGetValue && !string.IsNullOrEmpty(nameValueItem.AlgorithmIndex) && int.TryParse(nameValueItem.AlgorithmIndex, out var _))
					{
						list.Add(nameValueItem);
					}
					if (nameValueItem.Name == "IOInputs" && nameValueItem is IOInputList iOInputList)
					{
						iOInputs = iOInputList;
					}
				}
			}
		}
		return list.OrderBy((NameValueItem n) => int.Parse(n.AlgorithmIndex)).ToList();
	}

	public void SetParamEnable(bool value)
	{
		if (Tabs == null)
		{
			return;
		}
		foreach (Tab tab in Tabs)
		{
			tab.Collection.Where((object x) => (x as NameValueItem).SupportChangeEnableA).ToList()?.ToList().ForEach((object p) =>
			{
				(p as NameValueItem).EnableA = value;
			});
			tab.Collection.Where((object x) => (x as NameValueItem).NameSpaceA == "List").ToList()?.ToList().ForEach((object p) =>
			{
				(p as NameValueItem).EnableA = !value;
			});
		}
	}

	public void SetParamByName(string Name, string Value)
	{
		if (FindBaseNodeByName(Name) is NameValueItem nameValueItem)
		{
			nameValueItem.Value = Value;
			nameValueItem.SetParamUnit();
		}
	}

	public string GetParamByName(string Name)
	{
		if (FindBaseNodeByName(Name) is NameValueItem nameValueItem)
		{
			return nameValueItem.Value;
		}
		return null;
	}

	object IItemsRoot.GetItemByName(string name)
	{
		return FindBaseNodeByName(name);
	}
}
