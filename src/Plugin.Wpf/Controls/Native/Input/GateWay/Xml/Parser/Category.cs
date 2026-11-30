using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Xml.Serialization;
using SunEyeVision.SourceCommon.GateWay.BaseXml;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class Category : BaseNode, INotifyPropertyChanged, IName
{
	[XmlMark(true)]
	public string Name;

	public ObservableCollection<object> Items;

	public bool IsSuppressConciseDisplay;

	public bool IsFixedWidth;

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

	public ObservableCollection<object> ItemsA
	{
		get
		{
			return Items;
		}
		set
		{
			if (Items != value)
			{
				Items = value;
			}
			OnPropertyChanged("ItemsA");
		}
	}

	public bool LinePartVisible => (GetParentNode() as Tab).Categorys.IndexOf(this) != 0;

	public virtual string DisplayType => GetType().Name;

	public bool IsVisible
	{
		get
		{
			int num = 0;
			foreach (object item in ItemsA)
			{
				if (item is NameValueItem && (item as NameValueItem).CustomVisibleA)
				{
					num++;
				}
			}
			return num > 0;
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
			if (ItemsA != null)
			{
				return ItemsA.OfType<NameValueItem>().FirstOrDefault((NameValueItem p) => p.CustomVisibleA) != null;
			}
			return false;
		}
	}

	public bool IsSuppressConciseDisplayA
	{
		get
		{
			return IsSuppressConciseDisplay;
		}
		set
		{
			if (IsSuppressConciseDisplay != value)
			{
				IsSuppressConciseDisplay = value;
			}
			OnPropertyChanged("IsSuppressConciseDisplayA");
		}
	}

	[field: XmlIgnore]
	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	public override string ToString()
	{
		return Name;
	}
}
