using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Xml;
using SunEyeVision.SourceCommon.GateWay.BaseXml;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class Tab : BaseNode, INotifyPropertyChanged, IName
{
	[XmlMark(true)]
	public string Name;

	private Hashtable hashtable = new Hashtable();

	public ObservableCollection<object> Categorys;

	public int TabType;

	public int _paramwidth = 76;

	public string ContentTitle;

	private ObservableCollection<object> _Collection = new ObservableCollection<object>();

	private bool isVisible = true;

	public ObservableCollection<object> CategorysA
	{
		get
		{
			return Categorys;
		}
		set
		{
			if (Categorys != value)
			{
				Categorys = value;
				OnPropertyChanged("CategorysA");
			}
		}
	}

	public TabTypeEnum TabTypeA => (TabTypeEnum)TabType;

	public int ParamWidth
	{
		get
		{
			if (AppLocalizationService.GetLang("Language") == "English")
			{
				return 110;
			}
			return 76;
		}
	}

	public string ContentTitleA => ContentTitle;

	public string NameA
	{
		get
		{
			return Name;
		}
		set
		{
			Name = value;
			OnPropertyChanged("NameA");
		}
	}

	public bool IsSelected { get; set; }

	public ObservableCollection<object> Collection
	{
		get
		{
			return _Collection;
		}
		set
		{
			if (_Collection != value)
			{
				_Collection = value;
				OnPropertyChanged("Collection");
			}
		}
	}

	public bool IsVisible
	{
		get
		{
			return isVisible;
		}
		set
		{
			isVisible = value;
		}
	}

	public bool CustomVisibleA
	{
		get
		{
			if (Collection.Count > 0)
			{
				if (TabTypeA == TabTypeEnum.List)
				{
					return Collection.OfType<NameValueItem>().FirstOrDefault((NameValueItem p) => p.CustomVisibleA) != null;
				}
				return false;
			}
			return false;
		}
	}

	string IName.Name
	{
		get
		{
			return Name;
		}
		set
		{
		}
	}

	public bool IsContainDisplayItem
	{
		get
		{
			if (TabTypeA == TabTypeEnum.List && CategorysA != null)
			{
				return CategorysA.OfType<Category>().FirstOrDefault((Category p) => p.IsContainDisplayItem) != null;
			}
			return false;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string proName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(proName));
		}
	}

	public override string ToString()
	{
		return Name;
	}

	public IList AllNodes()
	{
		return new ArrayList(hashtable.Values);
	}

	public override BaseNode Init(XmlNode node)
	{
		base.Init(node);
		InitCollection();
		return this;
	}

	public void InitCollection()
	{
		Collection.Clear();
		if (Categorys != null)
		{
			hashtable.Clear();
			foreach (Category category in Categorys)
			{
				if (category.Items == null)
				{
					continue;
				}
				foreach (object item in category.Items)
				{
					Collection.Add(item);
					if (!(item is NameValueItem) || (item as NameValueItem).Name == null || hashtable.Contains((item as NameValueItem).Name))
					{
						continue;
					}
					hashtable.Add((item as NameValueItem).Name, item);
					if (!(item is ISubChild))
					{
						continue;
					}
					foreach (object subChild in (item as ISubChild).SubChildren)
					{
						if (subChild is NameValueItem && !hashtable.Contains((subChild as NameValueItem).Name))
						{
							hashtable.Add((subChild as NameValueItem).Name, subChild);
						}
					}
				}
			}
		}
		OnPropertyChanged("CustomVisibleA");
	}

	public BaseNode FindBaseNodeByName(string Name)
	{
		if (hashtable.Contains(Name))
		{
			return hashtable[Name] as BaseNode;
		}
		return null;
	}

	public void OnXmlLoaded()
	{
		foreach (object item in _Collection)
		{
			if (item is NameValueItem)
			{
				(item as NameValueItem).XmlLoadedTask();
			}
		}
		foreach (object item2 in _Collection)
		{
			if (item2 is NameValueItem)
			{
				(item2 as NameValueItem).NotifyTrigger();
			}
		}
	}

	public void DoIniter()
	{
		if (Collection == null)
		{
			return;
		}
		foreach (NameValueItem item in Collection)
		{
			item.InniterBusiness();
		}
		foreach (NameValueItem item2 in Collection)
		{
			item2.OnInniterBusinessFinish();
		}
	}

	public void DoFinish()
	{
		if (Collection == null)
		{
			return;
		}
		foreach (NameValueItem item in Collection)
		{
			item.OnShownFinish();
		}
	}

	public bool InitItemsValueUnit()
	{
		lock (this)
		{
			foreach (BaseNode item in _Collection)
			{
				if (item is NameValueItem { NeedInit: not false } nameValueItem && !nameValueItem.Name.Contains("AddressData") && nameValueItem.SetParamUnit() == -1)
				{
					string lang = AppLocalizationService.GetLang("Lang_zmqGetOT");
					HikMessageBox.Show("Lang_CommOT", lang + " " + AppLocalizationService.GetLang(nameValueItem.DisplayName) + " " + nameValueItem.ComName, MessageIcons.Error);
					return false;
				}
			}
			return true;
		}
	}

	public bool GetItemsValueUnit()
	{
		foreach (BaseNode item in _Collection)
		{
			if (!(item is NameValueItem nameValueItem))
			{
				continue;
			}
			Debugger.Log(0, "", "VMGetParamName:" + nameValueItem.DisplayName);
			if (nameValueItem.GetParamUnit() == -1)
			{
				if (nameValueItem.IsGetShowError)
				{
					string lang = AppLocalizationService.GetLang("Lang_zmqGetOT");
					HikMessageBox.Show("Lang_CommOT", lang + " " + AppLocalizationService.GetLang(nameValueItem.DisplayName) + " " + nameValueItem.ComName, MessageIcons.Error);
				}
				return false;
			}
		}
		return true;
	}
}
