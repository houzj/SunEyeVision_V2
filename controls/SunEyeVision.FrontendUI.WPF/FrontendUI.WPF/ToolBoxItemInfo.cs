using System;
using System.Xml.Serialization;
using SunEyeVision.CommonData;

namespace SunEyeVision.FrontendUI.WPF;

[XmlRoot("Item")]
public class ToolBoxItemInfo : NotifyPropertyChangedBase
{
	private string _name;

	private string _category;

	private string _ass;

	private string _typename;

	private string _icon;

	private bool _isselected;

	[XmlAttribute]
	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (_name != value)
			{
				_name = value;
				OnPropertyChanged("Name");
			}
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
			if (_category != value)
			{
				_category = value;
				OnPropertyChanged("Category");
			}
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
			if (_typename != value)
			{
				_typename = value;
				OnPropertyChanged("TypeName");
			}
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
			if (_icon != value)
			{
				_icon = value;
				OnPropertyChanged("Source");
			}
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
			if (_isselected != value)
			{
				_isselected = value;
				OnPropertyChanged("IsSelected");
			}
		}
	}
}
