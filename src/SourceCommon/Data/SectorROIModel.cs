using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public class SectorROIModel : RoiBaseParameter, ISectorROI, IROI, INotifyPropertyChanged
{
	private string _Name = "扇圆形";

	public Point _CenterPoint = new Point(0.0, 0.0);

	public double _Radius = 0.0;

	public double _MinRadius = 0.0;

	public double _StartAngle = 0.0;

	public double _EndAngle = 0.0;

	public double _AngleRange;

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

	public virtual double StartAngle
	{
		get
		{
			return _StartAngle;
		}
		set
		{
			if (_StartAngle != value)
			{
				_StartAngle = value;
				NotifyPropertyChanged("StartAngle");
				NotifyPropertyChanged("AngleRange");
				NotifyPropertyChanged("BeginAngle");
			}
		}
	}

	public virtual double EndAngle
	{
		get
		{
			return _EndAngle;
		}
		set
		{
			if (_EndAngle != value)
			{
				_EndAngle = value;
				NotifyPropertyChanged("EndAngle");
				NotifyPropertyChanged("AngleRange");
			}
		}
	}

	public virtual double AngleRange
	{
		get
		{
			double num = StartAngle * 2.0 * Math.PI / 360.0;
			double num2 = EndAngle * 2.0 * Math.PI / 360.0;
			Vector vector = new Vector(Math.Cos(num), Math.Sin(num));
			Vector vector2 = new Vector(Math.Cos(num2), Math.Sin(num2));
			double num3 = Vector.AngleBetween(vector2, vector);
			_AngleRange = 360.0 - ((num3 < 0.0) ? (360.0 + num3) : num3);
			return _AngleRange;
		}
		set
		{
			if (_AngleRange != value)
			{
				RotateTransform rotateTransform = new RotateTransform();
				rotateTransform.Angle = value;
				double num = StartAngle * 2.0 * Math.PI / 360.0;
				Point point = new Point(Math.Cos(num), Math.Sin(num));
				Point point2 = rotateTransform.Transform(point);
				double num2 = Math.Atan2(point2.Y, point2.X) * 180.0 / Math.PI;
				if (Math.Abs(num2 - StartAngle) < 0.0009)
				{
					EndAngle = StartAngle;
				}
				else
				{
					EndAngle = num2;
				}
				NotifyPropertyChanged("AngleRange");
			}
		}
	}

	public double BeginAngle
	{
		get
		{
			return _StartAngle;
		}
		set
		{
			double angleRange = AngleRange;
			StartAngle = value;
			AngleRange = angleRange;
		}
	}

	public override void PastROI(Point center)
	{
		CenterPoint = center;
	}
}
