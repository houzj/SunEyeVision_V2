namespace SunEyeVision.SourceCommon.GateWay.Data.ShapeDefine;

public class Rect : Shape
{
	public float Width;

	public float Height;

	public float Angle;

	public float SkewAngleX;

	public float WidthA
	{
		get
		{
			return Width;
		}
		set
		{
			if (Width != value)
			{
				Width = value;
				OnPropertyChanged("WidthA");
			}
		}
	}

	public float HeightA
	{
		get
		{
			return Height;
		}
		set
		{
			if (Height != value)
			{
				Height = value;
				OnPropertyChanged("HeightA");
			}
		}
	}

	public float AngleA
	{
		get
		{
			return Angle;
		}
		set
		{
			if (Angle != value)
			{
				Angle = value;
				OnPropertyChanged("AngleA");
			}
		}
	}

	public float SkewAngleXA
	{
		get
		{
			return SkewAngleX;
		}
		set
		{
			if (SkewAngleX != value)
			{
				SkewAngleX = value;
				OnPropertyChanged("SkewAngleXA");
			}
		}
	}
}
