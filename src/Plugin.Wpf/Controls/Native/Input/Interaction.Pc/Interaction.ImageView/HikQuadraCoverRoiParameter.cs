using System.Windows;

using SunEyeVision.SourceCommon.Controls.HikPcUI.ImageView;
namespace SunEyeVision.Plugin.Wpf.Native.Input.Interaction.ImageView;

public class HikQuadraCoverRoiParameter : RoiParameter
{
	public Point _OriginPointFirst = new Point(0.0, 0.0);

	public double _WidthFirst = 0.0;

	public double _HeightFirst = 0.0;

	public double _AngleFirst = 0.0;

	public Point _OriginPointSecond = new Point(0.0, 0.0);

	public double _WidthSecond = 0.0;

	public double _HeightSecond = 0.0;

	public double _AngleSecond = 0.0;

	public Point _OriginPointThird = new Point(0.0, 0.0);

	public double _WidthThird = 0.0;

	public double _HeightThird = 0.0;

	public double _AngleThird = 0.0;

	public Point _OriginPointFourth = new Point(0.0, 0.0);

	public double _WidthFourth = 0.0;

	public double _HeightFourth = 0.0;

	public double _AngleFourth = 0.0;

	private string _Name = "四矩形";

	public bool? _Sign = true;

	public Point OriginPointFirst
	{
		get
		{
			return _OriginPointFirst;
		}
		set
		{
			if (_OriginPointFirst != value)
			{
				_OriginPointFirst = value;
				NotifyPropertyChanged("OriginPointFirst");
			}
		}
	}

	public double WidthFirst
	{
		get
		{
			return _WidthFirst;
		}
		set
		{
			if (_WidthFirst != value)
			{
				_WidthFirst = value;
				NotifyPropertyChanged("WidthFirst");
			}
		}
	}

	public double HeightFirst
	{
		get
		{
			return _HeightFirst;
		}
		set
		{
			if (_HeightFirst != value)
			{
				_HeightFirst = value;
				NotifyPropertyChanged("HeightFirst");
			}
		}
	}

	public double AngleFirst
	{
		get
		{
			return _AngleFirst;
		}
		set
		{
			if (_AngleFirst != value)
			{
				_AngleFirst = value;
				NotifyPropertyChanged("AngleFirst");
			}
		}
	}

	public Point OriginPointSecond
	{
		get
		{
			return _OriginPointSecond;
		}
		set
		{
			if (_OriginPointSecond != value)
			{
				_OriginPointSecond = value;
				NotifyPropertyChanged("OriginPointSecond");
			}
		}
	}

	public double WidthSecond
	{
		get
		{
			return _WidthSecond;
		}
		set
		{
			if (_WidthSecond != value)
			{
				_WidthSecond = value;
				NotifyPropertyChanged("WidthSecond");
			}
		}
	}

	public double HeightSecond
	{
		get
		{
			return _HeightSecond;
		}
		set
		{
			if (_HeightSecond != value)
			{
				_HeightSecond = value;
				NotifyPropertyChanged("HeightSecond");
			}
		}
	}

	public double AngleSecond
	{
		get
		{
			return _AngleSecond;
		}
		set
		{
			if (_AngleSecond != value)
			{
				_AngleSecond = value;
				NotifyPropertyChanged("AngleSecond");
			}
		}
	}

	public Point OriginPointThird
	{
		get
		{
			return _OriginPointThird;
		}
		set
		{
			if (_OriginPointThird != value)
			{
				_OriginPointThird = value;
				NotifyPropertyChanged("OriginPointThird");
			}
		}
	}

	public double WidthThird
	{
		get
		{
			return _WidthThird;
		}
		set
		{
			if (_WidthThird != value)
			{
				_WidthThird = value;
				NotifyPropertyChanged("WidthThird");
			}
		}
	}

	public double HeightThird
	{
		get
		{
			return _HeightThird;
		}
		set
		{
			if (_HeightThird != value)
			{
				_HeightThird = value;
				NotifyPropertyChanged("HeightThird");
			}
		}
	}

	public double AngleThird
	{
		get
		{
			return _AngleThird;
		}
		set
		{
			if (_AngleThird != value)
			{
				_AngleThird = value;
				NotifyPropertyChanged("AngleThird");
			}
		}
	}

	public Point OriginPointFourth
	{
		get
		{
			return _OriginPointFourth;
		}
		set
		{
			if (_OriginPointFourth != value)
			{
				_OriginPointFourth = value;
				NotifyPropertyChanged("OriginPointFourth");
			}
		}
	}

	public double WidthFourth
	{
		get
		{
			return _WidthFourth;
		}
		set
		{
			if (_WidthFourth != value)
			{
				_WidthFourth = value;
				NotifyPropertyChanged("WidthFourth");
			}
		}
	}

	public double HeightFourth
	{
		get
		{
			return _HeightFourth;
		}
		set
		{
			if (_HeightFourth != value)
			{
				_HeightFourth = value;
				NotifyPropertyChanged("HeightFourth");
			}
		}
	}

	public double AngleFourth
	{
		get
		{
			return _AngleFourth;
		}
		set
		{
			if (_AngleFourth != value)
			{
				_AngleFourth = value;
				NotifyPropertyChanged("AngleFourth");
			}
		}
	}

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			_Name = value;
		}
	}

	public bool? Sign
	{
		get
		{
			return _Sign;
		}
		set
		{
			if (_Sign != value)
			{
				_Sign = value;
				NotifyPropertyChanged("Sign");
			}
		}
	}
}
