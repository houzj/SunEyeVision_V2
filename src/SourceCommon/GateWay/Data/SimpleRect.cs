using SunEyeVision.SourceCommon.GateWay.Interface;

namespace SunEyeVision.SourceCommon.GateWay.Data.ShapeDefine;

public class SimpleRect : Shape, IRect
{
	public float Width;

	public float Height;

	public float Angle;

	float IRect.CenterX
	{
		get
		{
			return CenterX;
		}
		set
		{
			CenterX = value;
		}
	}

	float IRect.CenterY
	{
		get
		{
			return CenterY;
		}
		set
		{
			CenterY = value;
		}
	}

	float IRect.Width
	{
		get
		{
			return Width;
		}
		set
		{
			Width = value;
		}
	}

	float IRect.Height
	{
		get
		{
			return Height;
		}
		set
		{
			Height = value;
		}
	}

	float IRect.Angle
	{
		get
		{
			return Angle;
		}
		set
		{
			Angle = value;
		}
	}
}
