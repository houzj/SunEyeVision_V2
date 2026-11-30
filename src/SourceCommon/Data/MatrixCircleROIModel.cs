using System.ComponentModel;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public class MatrixCircleROIModel : RectROIModel, IMatrixCircleROI, IRectROI, IROI, INotifyPropertyChanged
{
	public uint _M = 0u;

	public uint _N = 0u;

	public double _Radius = 0.0;

	public double _MinRadius = 0.0;

	public uint M
	{
		get
		{
			return _M;
		}
		set
		{
			if (_M != value)
			{
				_M = value;
				NotifyPropertyChanged("M");
			}
		}
	}

	public uint N
	{
		get
		{
			return _N;
		}
		set
		{
			if (_N != value)
			{
				_N = value;
				NotifyPropertyChanged("N");
			}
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

	public double MaxRadius
	{
		get
		{
			return _Radius;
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
				_Radius = num;
				NotifyPropertyChanged("Radius");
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
}
