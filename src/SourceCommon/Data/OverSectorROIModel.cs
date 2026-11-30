using System.ComponentModel;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data;

public class OverSectorROIModel : SectorROIModel, IOverSectorROI, IROI, INotifyPropertyChanged
{
	public bool _IsClockwise = true;

	public override double StartAngle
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
				NotifyPropertyChanged("BeginAngle");
			}
		}
	}

	public override double EndAngle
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
			}
		}
	}

	public override double AngleRange
	{
		get
		{
			return _AngleRange;
		}
		set
		{
			if (_AngleRange != value)
			{
				_AngleRange = value;
				NotifyPropertyChanged("AngleRange");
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
}
