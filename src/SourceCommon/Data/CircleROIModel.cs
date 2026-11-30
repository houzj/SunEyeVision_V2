using System.ComponentModel;
using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public class CircleROIModel : RoiBaseParameter, ICircleROI, IROI, INotifyPropertyChanged
{
	public Point _CenterPoint = new Point(0.0, 0.0);

	public double _Radius = 0.0;

	public double _MinRadius = 0.0;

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

	public double Radius
	{
		get
		{
			return _Radius;
		}
		set
		{
			if (_Radius != value)
			{
				_Radius = value;
				NotifyPropertyChanged("Radius");
				if (_Radius < MinRadius)
				{
					MinRadius = _Radius;
				}
			}
		}
	}

	public double MinRadius
	{
		get
		{
			return _MinRadius;
		}
		set
		{
			if (_MinRadius != value)
			{
				_MinRadius = value;
				NotifyPropertyChanged("MinRadius");
				if (_MinRadius > Radius)
				{
					Radius = _MinRadius;
				}
			}
		}
	}

	public override void PastROI(Point center)
	{
		CenterPoint = center;
	}
}
