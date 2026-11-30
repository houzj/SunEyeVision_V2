using System.ComponentModel;
using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public class LineROIModel : RoiBaseParameter, ILineROI, IROI, INotifyPropertyChanged
{
	public Point _StartPoint = default;

	public Point _EndPoint = default;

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

	public override void PastROI(Point center)
	{
		Point point = new Point((StartPoint.X + EndPoint.X) / 2.0, (StartPoint.Y + EndPoint.Y) / 2.0);
		Vector vector = new Vector(center.X - point.X, center.Y - point.Y);
		StartPoint += vector;
		EndPoint += vector;
	}
}
