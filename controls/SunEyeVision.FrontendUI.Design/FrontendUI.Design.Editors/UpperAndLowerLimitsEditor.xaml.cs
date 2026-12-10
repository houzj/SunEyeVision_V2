using System.Windows;
using System.Windows.Markup;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

public partial class UpperAndLowerLimitsEditor : BaseWindow, IComponentConnector
{
	public bool _upperAndLowerEnable = false;

	public double _upperValue;

	public double _lowerValue;

	private string _upperColor = "#FFFFFFFF";

	private string _lowerColor = "#FFFFFFFF";

	public bool UpperAndLowerEnable
	{
		get
		{
			return _upperAndLowerEnable;
		}
		set
		{
			if (_upperAndLowerEnable != value)
			{
				_upperAndLowerEnable = value;
				OnPropertyChanged("UpperAndLowerEnable");
			}
		}
	}

	public double UpperValue
	{
		get
		{
			return _upperValue;
		}
		set
		{
			if (_upperValue != value)
			{
				if (value < _lowerValue)
				{
					SevMessageBox.Show("Lang_UpperLimistsValueError", MessageIcons.Error, isTranslate: true);
					OnPropertyChanged("UpperValue");
				}
				else
				{
					_upperValue = value;
					OnPropertyChanged("UpperValue");
				}
			}
		}
	}

	public double LowerValue
	{
		get
		{
			return _lowerValue;
		}
		set
		{
			if (_lowerValue != value)
			{
				if (value > _upperValue)
				{
					SevMessageBox.Show("Lang_LowerLimistsValueError", MessageIcons.Error, isTranslate: true);
					OnPropertyChanged("LowerValue");
				}
				else
				{
					_lowerValue = value;
					OnPropertyChanged("LowerValue");
				}
			}
		}
	}

	public string UpperColor
	{
		get
		{
			return _upperColor;
		}
		set
		{
			if (_upperColor != value)
			{
				_upperColor = value;
				OnPropertyChanged("UpperColor");
			}
		}
	}

	public string LowerColor
	{
		get
		{
			return _lowerColor;
		}
		set
		{
			if (_lowerColor != value)
			{
				_lowerColor = value;
				OnPropertyChanged("LowerColor");
			}
		}
	}

	public UpperAndLowerLimitsEditor()
	{
		InitializeComponent();
	}

	public UpperAndLowerLimitsEditor(UpperAndLowerLimits ullItem)
	{
		InitializeComponent();
		UpperAndLowerEnable = ullItem.UpperAndLowerEnable;
		UpperValue = ullItem.UpperValue;
		LowerValue = ullItem.LowerValue;
		UpperColor = ullItem.UpperColor;
		LowerColor = ullItem.LowerColor;
	}

	private void Apply_OnClick(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}
}
