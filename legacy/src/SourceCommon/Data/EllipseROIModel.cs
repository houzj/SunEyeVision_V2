using System.ComponentModel;
using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public class EllipseROIModel : RoiBaseParameter, IEllipseROI, IROI, INotifyPropertyChanged
{
	public Point _CenterPoint = new Point(0.0, 0.0);

	public double _RadiusX = 0.0;

	public double _RadiusY = 0.0;

	public double _Angle = 0.0;

	public Point CenterPoint
	{
		get
		{
			return _CenterPoint;
		}
		set
		{
			if (_CenterPoint != value)
			{
				_CenterPoint = value;
				NotifyPropertyChanged("CenterPoint");
				NotifyPropertyChanged("CenterX");
				NotifyPropertyChanged("CenterY");
			}
		}
	}

	public double CenterX
	{
		get
		{
			return CenterPoint.X;
		}
		set
		{
			CenterPoint = new Point(value, CenterPoint.Y);
			NotifyPropertyChanged("CenterX");
		}
	}

	public double CenterY
	{
		get
		{
			return CenterPoint.Y;
		}
		set
		{
			CenterPoint = new Point(CenterPoint.X, value);
			NotifyPropertyChanged("CenterY");
		}
	}

	public double RadiusX
	{
		get
		{
			return _RadiusX;
		}
		set
		{
			if (_RadiusX != value)
			{
				_RadiusX = value;
				NotifyPropertyChanged("RadiusX");
			}
		}
	}

	public double RadiusY
	{
		get
		{
			return _RadiusY;
		}
		set
		{
			if (_RadiusY != value)
			{
				_RadiusY = value;
				NotifyPropertyChanged("RadiusY");
			}
		}
	}

	public double Angle
	{
		get
		{
			return _Angle;
		}
		set
		{
			if (_Angle != value)
			{
				_Angle = value;
				NotifyPropertyChanged("Angle");
			}
		}
	}

	public new void PastROI(Point center)
	{
		CenterPoint = center;
	}
}
