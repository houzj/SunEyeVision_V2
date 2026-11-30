using System.ComponentModel;
using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public class CircleCaliperROIModel : RoiBaseParameter, ICircleCaliperROI, ICaliper, IROI, INotifyPropertyChanged, IROIExternParam
{
	public Point _CenterPoint = new Point(0.0, 0.0);

	public double _Radius = 0.0;

	public double _StartAngle = 0.0;

	public bool _IsShowCaliperParam = true;

	public uint _CaliperNum = 30u;

	public double _CaliperWidth = 20.0;

	public double _CaliperHeight = 10.0;

	private bool _IsLimitFlag = true;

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
				NotifyPropertyChanged("MaxRadius");
				NotifyPropertyChanged("MinRadius");
			}
		}
	}

	public double StartAngle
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
			}
		}
	}

	public bool IsShowCaliperParam
	{
		get
		{
			return _IsShowCaliperParam;
		}
		set
		{
			if (_IsShowCaliperParam != value)
			{
				_IsShowCaliperParam = value;
				NotifyPropertyChanged("IsShoCaliperParam");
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
				double num2 = num - MinRadius;
				double radius = (num + MinRadius) / 2.0;
				_CaliperHeight = ((num2 < 0.0) ? 0.0 : num2);
				_Radius = radius;
				IsLimitFlag = false;
				NotifyPropertyChanged("CaliperHeight");
				NotifyPropertyChanged("Radius");
				IsLimitFlag = true;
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
				double maxRadius = MaxRadius;
				if (num > maxRadius)
				{
					num = maxRadius;
				}
				double num2 = maxRadius - num;
				double radius = (num + maxRadius) / 2.0;
				_CaliperHeight = ((num2 < 0.0) ? 0.0 : num2);
				_Radius = radius;
				IsLimitFlag = false;
				NotifyPropertyChanged("CaliperHeight");
				NotifyPropertyChanged("Radius");
				IsLimitFlag = true;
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
		CenterPoint = center;
	}
}
