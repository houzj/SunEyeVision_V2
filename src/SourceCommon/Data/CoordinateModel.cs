using System.ComponentModel;
using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public class CoordinateModel : RoiBaseParameter, ICoordinateROI, IROI, INotifyPropertyChanged
{
	public Point _OrgPointPoint = new Point(0.0, 0.0);

	public double _Angle = 0.0;

	public Point OrgPoint
	{
		get
		{
			return _OrgPointPoint;
		}
		set
		{
			if (_OrgPointPoint != value)
			{
				_OrgPointPoint = value;
				NotifyPropertyChanged("OrgPoint");
				NotifyPropertyChanged("OrgX");
				NotifyPropertyChanged("OrgY");
			}
		}
	}

	public double OrgX
	{
		get
		{
			return OrgPoint.X;
		}
		set
		{
			OrgPoint = new Point(value, OrgPoint.Y);
			NotifyPropertyChanged("OrgX");
		}
	}

	public double OrgY
	{
		get
		{
			return OrgPoint.Y;
		}
		set
		{
			OrgPoint = new Point(OrgPoint.X, value);
			NotifyPropertyChanged("OrgY");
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

	public override void PastROI(Point org)
	{
		OrgPoint = org;
	}
}
