using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data.ShapeDefine;

public class AnnularSector : Shape, IAnnularSector, IShape, IShapeBase
{
	public float OuterRadius;

	public float InnerRadius;

	public float StartAngle;

	public float AngleRange;

	public float OuterRadiusA
	{
		get
		{
			return OuterRadius;
		}
		set
		{
			if (OuterRadius != value)
			{
				OuterRadius = value;
				OnPropertyChanged("OuterRadiusA");
			}
		}
	}

	public float InnerRadiusA
	{
		get
		{
			return InnerRadius;
		}
		set
		{
			if (InnerRadius != value)
			{
				InnerRadius = value;
				OnPropertyChanged("InnerRadiusA");
			}
		}
	}

	public float StartAngleA
	{
		get
		{
			return StartAngle;
		}
		set
		{
			if (StartAngle != value)
			{
				StartAngle = value;
				OnPropertyChanged("StartAngleA");
			}
		}
	}

	public float AngleRangeA
	{
		get
		{
			return AngleRange;
		}
		set
		{
			if (AngleRange != value)
			{
				AngleRange = value;
				OnPropertyChanged("AngleRangeA");
			}
		}
	}

	System.Windows.Point IAnnularSector.CenterPoint => new System.Windows.Point(CenterX, CenterY);

	double IAnnularSector.OuterRadius => OuterRadius;

	double IAnnularSector.InnerRadius => InnerRadius;

	double IAnnularSector.StartAngle => StartAngle;

	double IAnnularSector.AngleRange => AngleRange;
}
