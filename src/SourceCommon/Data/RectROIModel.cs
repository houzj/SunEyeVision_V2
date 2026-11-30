using System.ComponentModel;
using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public class RectROIModel : RoiBaseParameter, IRectROI, IROI, INotifyPropertyChanged, IAngleEnable, IProfileROI
{
	public Point _CenterPoint = new Point(0.0, 0.0);

	public double _Width = 0.0;

	public double _Height = 0.0;

	public double _Angle = 0.0;

	public bool _IsShowLine;

	public bool _IsAngleEnable = true;

	public double _scaleX = 0.0;

	public double _scaleY = 0.0;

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

	public double Width
	{
		get
		{
			return _Width;
		}
		set
		{
			if (_Width != value)
			{
				_Width = value;
				NotifyPropertyChanged("Width");
			}
		}
	}

	public double Height
	{
		get
		{
			return _Height;
		}
		set
		{
			if (_Height != value)
			{
				_Height = value;
				NotifyPropertyChanged("Height");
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

	public bool IsShowLine
	{
		get
		{
			return _IsShowLine;
		}
		set
		{
			if (_IsShowLine != value)
			{
				_IsShowLine = value;
				NotifyPropertyChanged("IsShowLine");
			}
		}
	}

	public bool IsAngleEnable
	{
		get
		{
			return _IsAngleEnable;
		}
		set
		{
			if (_IsAngleEnable != value)
			{
				_IsAngleEnable = value;
				NotifyPropertyChanged("IsAngleEnable");
			}
		}
	}

	public bool IsRealROI => Width > 1.0 || Height > 1.0;

	public double ScaleX
	{
		get
		{
			return _scaleX;
		}
		set
		{
			SetProperty(ref _scaleX, value, "ScaleX");
		}
	}

	public double ScaleY
	{
		get
		{
			return _scaleY;
		}
		set
		{
			SetProperty(ref _scaleY, value, "ScaleY");
		}
	}

	public override void PastROI(Point center)
	{
		CenterPoint = center;
	}
}
