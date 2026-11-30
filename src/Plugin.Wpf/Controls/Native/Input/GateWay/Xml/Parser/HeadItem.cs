using System.Collections.ObjectModel;
using System.ComponentModel;
using SunEyeVision.SourceCommon.GateWay.BaseXml;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class HeadItem : BaseNode, INotifyPropertyChanged
{
	public string Width;

	public string DisplayName;

	public string BindName;

	public string ElementType;

	public ObservableCollection<object> EnumEntrys;

	public string WidthA
	{
		get
		{
			return Width;
		}
		set
		{
			Width = value;
			OnPropertyChanged("WidthA");
		}
	}

	public string DisplayNameA
	{
		get
		{
			return DisplayName;
		}
		set
		{
			DisplayName = value;
			OnPropertyChanged("DisplayNameA");
		}
	}

	public string BindNameA
	{
		get
		{
			return BindName;
		}
		set
		{
			BindName = value;
			OnPropertyChanged("BindNameA");
		}
	}

	public string ElementTypeA
	{
		get
		{
			return ElementType;
		}
		set
		{
			ElementType = value;
			OnPropertyChanged("ElementTypeA");
		}
	}

	public virtual ObservableCollection<object> EnumEntrysA
	{
		get
		{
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

	public event PropertyChangedEventHandler PropertyChanged;

	public virtual void OnPropertyChanged(string proName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(proName));
		}
	}

	public override string ToString()
	{
		return DisplayName;
	}
}
