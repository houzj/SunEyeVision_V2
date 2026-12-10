using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace SunEyeVision.FrontendUI.Design;

[XmlRoot("Item")]
public class ToolBoxItemInfo : INotifyPropertyChanged, IComparable<ToolBoxItemInfo>
{
	private string _name;

	private string _category;

	private string _ass;

	private string _typename;

	private string _icon;

	private bool _isselected;

	private object _paramObj;

	private int _indexGroup;

	[XmlAttribute]
	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
			OnPropertyChanged("Name");
		}
	}

	[XmlAttribute]
	public string Category
	{
		get
		{
			return _category;
		}
		set
		{
			_category = value;
			OnPropertyChanged("Category");
		}
	}

	[XmlAttribute]
	public string Assembly
	{
		get
		{
			return _ass;
		}
		set
		{
			_ass = value;
			OnPropertyChanged("Assembly");
		}
	}

	[XmlIgnore]
	public Type Type { get; set; }

	[XmlAttribute]
	public string TypeName
	{
		get
		{
			return _typename;
		}
		set
		{
			_typename = value;
			OnPropertyChanged("TypeName");
		}
	}

	[XmlAttribute("icon")]
	public string Source
	{
		get
		{
			return _icon;
		}
		set
		{
			_icon = value;
			OnPropertyChanged("Source");
		}
	}

	[XmlIgnore]
	public bool IsSelected
	{
		get
		{
			return _isselected;
		}
		set
		{
			_isselected = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public object ParamObj
	{
		get
		{
			return _paramObj;
		}
		set
		{
			_paramObj = value;
		}
	}

	[XmlIgnore]
	public int IndexGroup
	{
		get
		{
			return _indexGroup;
		}
		set
		{
			_indexGroup = value;
			OnPropertyChanged("IndexGroup");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void OnPropertyChanged(string propertyname)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyname));
		}
	}

	public int CompareTo(ToolBoxItemInfo other)
	{
		return TypeName.CompareTo(other.TypeName);
	}
}
