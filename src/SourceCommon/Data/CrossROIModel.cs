using System.ComponentModel;
using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public class CrossROIModel : RoiBaseParameter, ICrossROI, IROI, INotifyPropertyChanged
{
	public Point _CenterPoint = new Point(0.0, 0.0);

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
			if (CenterPoint.X != value)
			{
				CenterPoint = new Point(value, CenterPoint.Y);
				NotifyPropertyChanged("CenterX");
			}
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
			if (CenterPoint.Y != value)
			{
				CenterPoint = new Point(CenterPoint.X, value);
				NotifyPropertyChanged("CenterY");
			}
		}
	}

	public override bool IsSelected
	{
		get
		{
			return false;
		}
		set
		{
		}
	}
}
