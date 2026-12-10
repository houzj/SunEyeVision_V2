using System.ComponentModel;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class UpperAndLowerLimits : INotifyPropertyChanged, INotifyPropertyChanging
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
				NotifyPropertyChanged("UpperAndLowerEnable");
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
				_upperValue = value;
				NotifyPropertyChanged("UpperValue");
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
				_lowerValue = value;
				NotifyPropertyChanged("LowerValue");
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
				NotifyPropertyChanged("UpperColor");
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
				NotifyPropertyChanged("LowerColor");
			}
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
