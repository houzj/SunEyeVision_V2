using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using System.Windows.Media;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.Controls;
using SunEyeVision.Utility;
using SunEyeVision.WpfCustomPlot;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class LineGraphItem : INotifyPropertyChanged, INotifyPropertyChanging
{
	public List<double> xcounts = new List<double>();

	public List<double> yvalue = new List<double>();

	public List<float> valueTemp = new List<float>();

	private BrushConverter brushConverter = new BrushConverter();

	private const int MaxLen = 255;

	private string _valueType = "int";

	private int _indexFlag;

	public string strOldName = "";

	private string _varName = "var0";

	private string _colorValue = "#F0F8FF";

	private string _bindPath;

	private int _index = 0;

	private ObservableCollection<WPlotPoint> _WPlotPoints = new ObservableCollection<WPlotPoint>();

	private ObservableCollection<WPlotPoint> _UpperWPlotPoints = new ObservableCollection<WPlotPoint>();

	private ObservableCollection<WPlotPoint> _LowerWPlotPoints = new ObservableCollection<WPlotPoint>();

	private UpperAndLowerLimits _upperAndLowerLimitsItem = new UpperAndLowerLimits();

	private DelegateCommand _uLlimitsCommand = null;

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

	public int IndexFlag
	{
		get
		{
			return _indexFlag;
		}
		set
		{
			if (_indexFlag != value)
			{
				_indexFlag = value;
			}
			NotifyPropertyChanged("IndexFlag");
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

	public string ColorValue
	{
		get
		{
			return _colorValue;
		}
		set
		{
			if (_colorValue != value)
			{
				_colorValue = value;
				NotifyPropertyChanged("ColorValue");
				NotifyPropertyChanged("BrushColor");
			}
		}
	}

	public virtual string BindPath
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

	public ObservableCollection<WPlotPoint> WPlotPoints
	{
		get
		{
			if (_WPlotPoints == null)
			{
				_WPlotPoints = new ObservableCollection<WPlotPoint>();
			}
			return _WPlotPoints;
		}
		set
		{
			if (_WPlotPoints != value)
			{
				_WPlotPoints = value;
			}
			NotifyPropertyChanged("WPlotPoints");
		}
	}

	public ObservableCollection<WPlotPoint> UpperWPlotPoints
	{
		get
		{
			if (_UpperWPlotPoints == null)
			{
				_UpperWPlotPoints = new ObservableCollection<WPlotPoint>();
			}
			return _UpperWPlotPoints;
		}
		set
		{
			if (_UpperWPlotPoints != value)
			{
				_UpperWPlotPoints = value;
			}
			NotifyPropertyChanged("UpperWPlotPoints");
		}
	}

	public ObservableCollection<WPlotPoint> LowerWPlotPoints
	{
		get
		{
			if (_LowerWPlotPoints == null)
			{
				_LowerWPlotPoints = new ObservableCollection<WPlotPoint>();
			}
			return _LowerWPlotPoints;
		}
		set
		{
			if (_LowerWPlotPoints != value)
			{
				_LowerWPlotPoints = value;
			}
			NotifyPropertyChanged("LowerWPlotPoints");
		}
	}

	public Brush BrushLineColor => (Brush)brushConverter.ConvertFromString(ColorValue);

	public UpperAndLowerLimits UpperAndLowerLimitsItem
	{
		get
		{
			return _upperAndLowerLimitsItem;
		}
		set
		{
			if (_upperAndLowerLimitsItem != value)
			{
				_upperAndLowerLimitsItem = value;
			}
			NotifyPropertyChanged("UpperAndLowerLimitsItem");
		}
	}

	public ICommand ULlimitsCommand
	{
		get
		{
			if (_uLlimitsCommand == null)
			{
				_uLlimitsCommand = new DelegateCommand(ULlimitsCmdExecute);
			}
			return _uLlimitsCommand;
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

	private void ULlimitsCmdExecute()
	{
		UpperAndLowerLimitsEditor upperAndLowerLimitsEditor = new UpperAndLowerLimitsEditor(UpperAndLowerLimitsItem);
		if (upperAndLowerLimitsEditor.ShowDialog() ?? true)
		{
			UpperAndLowerLimitsItem.UpperAndLowerEnable = upperAndLowerLimitsEditor.UpperAndLowerEnable;
			UpperAndLowerLimitsItem.UpperValue = upperAndLowerLimitsEditor.UpperValue;
			UpperAndLowerLimitsItem.LowerValue = upperAndLowerLimitsEditor.LowerValue;
			UpperAndLowerLimitsItem.UpperColor = upperAndLowerLimitsEditor.UpperColor;
			UpperAndLowerLimitsItem.LowerColor = upperAndLowerLimitsEditor.LowerColor;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("UpperAndLowerLimitsItem"));
			}
		}
	}
}
