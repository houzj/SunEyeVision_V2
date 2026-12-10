using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class StatisticalItem : INotifyPropertyChanged, INotifyPropertyChanging, ICustomTypeDescriptor
{
	public List<float> RowDatas = new List<float>();

	private int runCounts = 0;

	private const int MaxLen = 255;

	private string _valueType = "int";

	public string strOldName = "";

	private string _varName = "var0";

	private string _curValue = "";

	private string _maxValue = "";

	private string _minValue = "";

	private string _averageValue = "";

	private string _range = "";

	private string _standardDeviation = "";

	private string _bindPath;

	private int _index = 0;

	private static PropertyDescriptorCollection _properties;

	public string[] ValueTypeSources => new string[2] { "int", "float" };

	public string ValueType
	{
		get
		{
			return _valueType;
		}
		set
		{
			if (_valueType == null || !(_valueType == value))
			{
				BindPath = null;
				Index = 0;
				_valueType = value;
				NotifyPropertyChanged("ValueType");
			}
		}
	}

	public string VarName
	{
		get
		{
			return _varName;
		}
		set
		{
			if (_varName == null || !(_varName == value))
			{
				if (string.IsNullOrEmpty(value))
				{
					SevMessageBox.Show("Lang_ParamNameErr", "Lang_PmValueEptErr", MessageIcons.Error, isTranslate: true);
					NotifyPropertyChanged("VarName");
				}
				else if (value.Length > 255)
				{
					SevMessageBox.Show("Lang_ParamNameErr", "Lang_PmNameLong", MessageIcons.Error, isTranslate: true);
					NotifyPropertyChanged("VarName");
				}
				else if (value.Contains('?') || value.Contains(';') || value.Contains('.') || value.Contains('/') || value.Contains('\\') || value.Contains('`') || value.Contains('{') || value.Contains('}') || value.Contains('[') || value.Contains(']') || value.Contains('<') || value.Contains('>') || value.Contains('(') || value.Contains(')'))
				{
					SevMessageBox.Show("Lang_SetCnfg", "Lang_Containsillegal", MessageIcons.Error, isTranslate: true);
					NotifyPropertyChanged("VarName");
				}
				else
				{
					strOldName = _varName;
					_varName = value;
					NotifyPropertyChanged("VarName");
				}
			}
		}
	}

	public string CurValue
	{
		get
		{
			return _curValue;
		}
		set
		{
			if (_curValue != value)
			{
				_curValue = value;
			}
			NotifyPropertyChanged("CurValue");
		}
	}

	public string MaxValue
	{
		get
		{
			return _maxValue;
		}
		set
		{
			if (_maxValue != value)
			{
				_maxValue = value;
			}
			NotifyPropertyChanged("MaxValue");
		}
	}

	public string MinValue
	{
		get
		{
			return _minValue;
		}
		set
		{
			if (_minValue != value)
			{
				_minValue = value;
			}
			NotifyPropertyChanged("MinValue");
		}
	}

	public string AverageValue
	{
		get
		{
			return _averageValue;
		}
		set
		{
			if (_averageValue != value)
			{
				_averageValue = value;
			}
			NotifyPropertyChanged("AverageValue");
		}
	}

	public string Range
	{
		get
		{
			return _range;
		}
		set
		{
			if (_range != value)
			{
				_range = value;
			}
			NotifyPropertyChanged("Range");
		}
	}

	public string StandardDeviation
	{
		get
		{
			return _standardDeviation;
		}
		set
		{
			if (_standardDeviation != value)
			{
				_standardDeviation = value;
			}
			NotifyPropertyChanged("StandardDeviation");
		}
	}

	public string BindPath
	{
		get
		{
			return _bindPath;
		}
		set
		{
			if (_bindPath != value)
			{
				_bindPath = value;
			}
			NotifyPropertyChanged("BindPath");
		}
	}

	public int Index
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
			}
			NotifyPropertyChanged("Index");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public event PropertyChangingEventHandler PropertyChanging;

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public AttributeCollection GetAttributes()
	{
		return TypeDescriptor.GetAttributes(GetType());
	}

	string ICustomTypeDescriptor.GetClassName()
	{
		return TypeDescriptor.GetClassName(GetType());
	}

	string ICustomTypeDescriptor.GetComponentName()
	{
		return TypeDescriptor.GetComponentName(GetType());
	}

	TypeConverter ICustomTypeDescriptor.GetConverter()
	{
		return TypeDescriptor.GetConverter(GetType());
	}

	EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
	{
		return TypeDescriptor.GetDefaultEvent(GetType());
	}

	PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
	{
		return TypeDescriptor.GetDefaultProperty(GetType());
	}

	object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
	{
		return TypeDescriptor.GetEditor(GetType(), editorBaseType);
	}

	EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
	{
		return TypeDescriptor.GetEvents(GetType(), attributes);
	}

	EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
	{
		return TypeDescriptor.GetEvents(GetType());
	}

	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
	{
		return OnGetProperties();
	}

	protected virtual PropertyDescriptorCollection OnGetProperties()
	{
		return _properties ?? (_properties = GetType().Properties());
	}

	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
	{
		return OnGetProperties();
	}

	object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
	{
		return this;
	}
}
