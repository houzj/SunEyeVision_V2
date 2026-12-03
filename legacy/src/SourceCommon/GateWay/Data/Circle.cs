namespace SunEyeVision.SourceCommon.GateWay.Data.ShapeDefine;

public class Circle : Shape
{
	public float MajorRadius;

	public float MinorRadius;

	public float MajorRadiusA
	{
		get
		{
			return MajorRadius;
		}
		set
		{
			if (MajorRadius != value)
			{
				MajorRadius = value;
				OnPropertyChanged("MajorRadiusA");
			}
		}
	}

	public float MinorRadiusA
	{
		get
		{
			return MinorRadius;
		}
		set
		{
			if (MinorRadius != value)
			{
				MinorRadius = value;
				OnPropertyChanged("MinorRadiusA");
			}
		}
	}
}
