using System;
using System.ComponentModel;
using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public class SectorCaliperROIModel : RoiBaseParameter, ISectorCaliperROI, IROI, INotifyPropertyChanged, ICaliper
{
	public Point _StartPoint = new Point(0.0, 0.0);

	public Point _EndPoint = new Point(0.0, 0.0);

	public double _Radius = 0.0;

	public uint _CaliperNum;

	public double _CaliperWidth;

	public double _CaliperHeight;

	public bool _IsLargeArc;

	public bool _IsClockwise = true;

	private bool _IsLimitFlag = true;

	public Point StartPoint
	{
		get
		{
			return _StartPoint;
		}
		set
		{
			if (_StartPoint != value)
			{
				_StartPoint = value;
				NotifyPropertyChanged("StartPoint");
				NotifyPropertyChanged("StartPointX");
				NotifyPropertyChanged("StartPointY");
			}
		}
	}

	public double StartPointX
	{
		get
		{
			return StartPoint.X;
		}
		set
		{
			StartPoint = new Point(value, StartPoint.Y);
			NotifyPropertyChanged("StartPointX");
		}
	}

	public double StartPointY
	{
		get
		{
			return StartPoint.Y;
		}
		set
		{
			StartPoint = new Point(StartPoint.X, value);
			NotifyPropertyChanged("StartPointY");
		}
	}

	public Point EndPoint
	{
		get
		{
			return _EndPoint;
		}
		set
		{
			if (_EndPoint != value)
			{
				_EndPoint = value;
				NotifyPropertyChanged("EndPoint");
				NotifyPropertyChanged("EndPointX");
				NotifyPropertyChanged("EndPointY");
			}
		}
	}

	public double EndPointX
	{
		get
		{
			return EndPoint.X;
		}
		set
		{
			EndPoint = new Point(value, EndPoint.Y);
			NotifyPropertyChanged("EndPointX");
		}
	}

	public double EndPointY
	{
		get
		{
			return EndPoint.Y;
		}
		set
		{
			EndPoint = new Point(EndPoint.X, value);
			NotifyPropertyChanged("EndPointY");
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
				NotifyPropertyChanged("MaxRadius");
				NotifyPropertyChanged("MinRadius");
			}
		}
	}

	public uint CaliperNum
	{
		get
		{
			return _CaliperNum;
		}
		set
		{
			if (_CaliperNum != value)
			{
				_CaliperNum = value;
				NotifyPropertyChanged("CaliperNum");
			}
		}
	}

	public double CaliperWidth
	{
		get
		{
			return _CaliperWidth;
		}
		set
		{
			if (_CaliperWidth != value)
			{
				_CaliperWidth = value;
				NotifyPropertyChanged("CaliperWidth");
			}
		}
	}

	public double CaliperHeight
	{
		get
		{
			return _CaliperHeight;
		}
		set
		{
			if (_CaliperHeight != value)
			{
				_CaliperHeight = value;
				NotifyPropertyChanged("CaliperHeight");
				NotifyPropertyChanged("MaxRadius");
				NotifyPropertyChanged("MinRadius");
			}
		}
	}

	public bool IsLargeArc
	{
		get
		{
			return _IsLargeArc;
		}
		set
		{
			if (_IsLargeArc != value)
			{
				_IsLargeArc = value;
				NotifyPropertyChanged("IsLargeArc");
			}
		}
	}

	public bool IsClockwise
	{
		get
		{
			return _IsClockwise;
		}
		set
		{
			if (_IsClockwise != value)
			{
				_IsClockwise = value;
				NotifyPropertyChanged("IsClockwise");
			}
		}
	}

	public double MaxRadius
	{
		get
		{
			return _Radius + _CaliperHeight / 2.0;
		}
		set
		{
			if (MaxRadius != value)
			{
				double num = value;
				if (num < MinRadius)
				{
					num = MinRadius;
				}
				double caliperHeight = num - MinRadius;
				double radius = (num + MinRadius) / 2.0;
				SetValue(caliperHeight, radius);
			}
		}
	}

	public double MinRadius
	{
		get
		{
			return _Radius - _CaliperHeight / 2.0;
		}
		set
		{
			if (MinRadius != value)
			{
				double num = value;
				if (num > MaxRadius)
				{
					num = MaxRadius;
				}
				double caliperHeight = MaxRadius - num;
				double radius = (num + MaxRadius) / 2.0;
				SetValue(caliperHeight, radius);
			}
		}
	}

	public bool IsLimitFlag
	{
		get
		{
			return _IsLimitFlag;
		}
		set
		{
			if (_IsLimitFlag != value)
			{
				_IsLimitFlag = value;
				NotifyPropertyChanged("IsLimitFlag");
			}
		}
	}

	public override void PastROI(Point center)
	{
		Point point = new Point((StartPoint.X + EndPoint.X) / 2.0, (StartPoint.Y + EndPoint.Y) / 2.0);
		Vector vector = new Vector(center.X - point.X, center.Y - point.Y);
		StartPoint += vector;
		EndPoint += vector;
	}

	private void SetValue(double caliperHeight, double radius)
	{
		Point centerPoint = GetCenterPoint();
		double num = radius - Radius;
		_CaliperHeight = ((caliperHeight < 0.0) ? 0.0 : caliperHeight);
		_Radius = radius;
		Vector vector = new Vector(StartPoint.X - centerPoint.X, StartPoint.Y - centerPoint.Y);
		vector.Normalize();
		Vector vector2 = vector * num;
		_StartPoint = StartPoint + vector2;
		Vector vector3 = new Vector(EndPoint.X - centerPoint.X, EndPoint.Y - centerPoint.Y);
		vector3.Normalize();
		Vector vector4 = vector3 * num;
		_EndPoint = EndPoint + vector4;
		IsLimitFlag = false;
		NotifyPropertyChanged("StartPoint");
		NotifyPropertyChanged("EndPoint");
		NotifyPropertyChanged("Radius");
		NotifyPropertyChanged("CaliperHeight");
		IsLimitFlag = true;
	}

	private Point GetCenterPoint()
	{
		Vector vector = new Vector(EndPoint.X - StartPoint.X, EndPoint.Y - StartPoint.Y);
		Vector vector2;
		if (vector.X != 0.0)
		{
			vector2 = new Vector((0.0 - vector.Y) / vector.X, 1.0);
			if (vector.X < 0.0)
			{
				vector2.Negate();
			}
		}
		else
		{
			vector2 = new Vector(-1.0, 0.0);
			if (vector.Y < 0.0)
			{
				vector2.Negate();
			}
		}
		if (IsLargeArc && IsClockwise)
		{
			vector2.Negate();
		}
		else if ((!IsLargeArc || IsClockwise) && (IsLargeArc || !IsClockwise) && !IsLargeArc && !IsClockwise)
		{
			vector2.Negate();
		}
		vector2.Normalize();
		double num = vector.Length / 2.0;
		double radius = Radius;
		double num2 = Math.Sqrt(Math.Abs(radius * radius - num * num));
		Point point = new Point((EndPoint.X + StartPoint.X) / 2.0, (EndPoint.Y + StartPoint.Y) / 2.0);
		return point + vector2 * num2;
	}
}
