using System.ComponentModel;
using System.Windows.Input;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public class Box3DROIModel : RoiBaseParameter, I3DBoxROI, I3DROI, IROI, INotifyPropertyChanged
{
	private float _length;

	private float _width;

	private float _height;

	private double _centerPointX;

	private double _centerPointY;

	private double _centerPointZ;

	private double _angleX;

	private double _angleY;

	private double _angleZ;

	public float Length
	{
		get
		{
			return _length;
		}
		set
		{
			if (_length != value)
			{
				_length = value;
				NotifyPropertyChanged("Length");
			}
		}
	}

	public float Width
	{
		get
		{
			return _width;
		}
		set
		{
			if (_width != value)
			{
				_width = value;
				NotifyPropertyChanged("Width");
			}
		}
	}

	public float Height
	{
		get
		{
			return _height;
		}
		set
		{
			if (_height != value)
			{
				_height = value;
				NotifyPropertyChanged("Height");
			}
		}
	}

	public double CenterPointX
	{
		get
		{
			return _centerPointX;
		}
		set
		{
			if (_centerPointX != value)
			{
				_centerPointX = value;
				NotifyPropertyChanged("CenterPointX");
			}
		}
	}

	public double CenterPointY
	{
		get
		{
			return _centerPointY;
		}
		set
		{
			if (_centerPointY != value)
			{
				_centerPointY = value;
				NotifyPropertyChanged("CenterPointY");
			}
		}
	}

	public double CenterPointZ
	{
		get
		{
			return _centerPointZ;
		}
		set
		{
			if (_centerPointZ != value)
			{
				_centerPointZ = value;
				NotifyPropertyChanged("CenterPointZ");
			}
		}
	}

	public double AngleX
	{
		get
		{
			return _angleX;
		}
		set
		{
			if (_angleX != value)
			{
				_angleX = value;
				NotifyPropertyChanged("AngleX");
			}
		}
	}

	public double AngleY
	{
		get
		{
			return _angleY;
		}
		set
		{
			if (_angleY != value)
			{
				_angleY = value;
				NotifyPropertyChanged("AngleY");
			}
		}
	}

	public double AngleZ
	{
		get
		{
			return _angleZ;
		}
		set
		{
			if (_angleZ != value)
			{
				_angleZ = value;
				NotifyPropertyChanged("AngleZ");
			}
		}
	}

	public new ICommand DataChangedCommand { get; set; }

	public new event PropertyChangedEventHandler PropertyChanged;
}
