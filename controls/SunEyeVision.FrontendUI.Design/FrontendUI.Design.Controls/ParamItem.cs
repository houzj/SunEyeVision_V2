using System.ComponentModel;
using System.Linq;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class ParamItem : INotifyPropertyChanged, INotifyPropertyChanging
{
	private const int MaxLen = 255;

	private string _valueType = "int";

	public string strOldName = "";

	private string _paramName = "var0";

	private string _bindPath;

	private int _decimals = 0;

	private double _parNameWidth = 50.0;

	private bool _IsComSetWidth = false;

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
				_valueType = value;
				NotifyPropertyChanged("ValueType");
			}
		}
	}

	public string ParamNames
	{
		get
		{
			return _paramName;
		}
		set
		{
			if (_paramName == null || !(_paramName == value))
			{
				if (string.IsNullOrEmpty(value))
				{
					SevMessageBox.Show("Lang_ParamNameErr", "Lang_PmValueEptErr", MessageIcons.Error, isTranslate: true);
					NotifyPropertyChanged("ParamNames");
				}
				else if (value.Length > 255)
				{
					SevMessageBox.Show("Lang_ParamNameErr", "Lang_PmNameLong", MessageIcons.Error, isTranslate: true);
					NotifyPropertyChanged("ParamNames");
				}
				else if (value.Contains('?') || value.Contains(';') || value.Contains('.') || value.Contains('/') || value.Contains('\\') || value.Contains('`') || value.Contains('{') || value.Contains('}') || value.Contains('[') || value.Contains(']') || value.Contains('<') || value.Contains('>') || value.Contains('(') || value.Contains(')'))
				{
					SevMessageBox.Show("Lang_SetCnfg", "Lang_Containsillegal", MessageIcons.Error, isTranslate: true);
					NotifyPropertyChanged("ParamNames");
				}
				else
				{
					strOldName = _paramName;
					_paramName = value;
					NotifyPropertyChanged("ParamNames");
				}
			}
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

	public int Decimal
	{
		get
		{
			return _decimals;
		}
		set
		{
			if (_decimals != value)
			{
				_decimals = value;
			}
			NotifyPropertyChanged("Decimal");
		}
	}

	public double ParNameWidth
	{
		get
		{
			return _parNameWidth;
		}
		set
		{
			if (_parNameWidth != value)
			{
				_parNameWidth = value;
				NotifyPropertyChanged("ParNameWidth");
			}
		}
	}

	public bool IsComSetWidth
	{
		get
		{
			return _IsComSetWidth;
		}
		set
		{
			if (_IsComSetWidth != value)
			{
				_IsComSetWidth = value;
			}
			NotifyPropertyChanged("IsComSetWidth");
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
}
