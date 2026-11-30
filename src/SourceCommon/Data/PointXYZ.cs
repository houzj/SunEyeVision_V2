using System;

namespace SunEyeVision.SourceCommon.Data.ShapeDefine;

[Serializable]
public class PointXYZ : Shape
{
	public float CenterZ;

	public float CenterZA
	{
		get
		{
			return CenterZ;
		}
		set
		{
			if (CenterZ != value)
			{
				CenterZ = value;
				OnPropertyChanged("CenterZA");
			}
		}
	}

	public float X
	{
		get
		{
			return CenterX;
		}
		set
		{
			if (CenterX != value)
			{
				CenterX = value;
				OnPropertyChanged("X");
			}
		}
	}

	public float Y
	{
		get
		{
			return CenterY;
		}
		set
		{
			if (CenterY != value)
			{
				CenterY = value;
				OnPropertyChanged("Y");
			}
		}
	}

	public float Z
	{
		get
		{
			return CenterZ;
		}
		set
		{
			if (CenterZ != value)
			{
				CenterZ = value;
				OnPropertyChanged("Z");
			}
		}
	}

	public PointXYZ()
	{
	}

	public PointXYZ(float x, float y, float z)
	{
		CenterX = x;
		CenterY = y;
		CenterZ = z;
	}
}
