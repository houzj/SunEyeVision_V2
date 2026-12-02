using System.Windows;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.Data.ShapeDefine;

public class Rect : Shape, IRectangle, IShape, IShapeBase, IIndex
{
	public float Width;

	public float Height;

	public float Angle;

	public float SkewAngleX;

	private int index = -1;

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

	System.Windows.Point IRectangle.CenterPoint => new System.Windows.Point(CenterX, CenterY);

	double IRectangle.Width => Width;

	double IRectangle.Height => Height;

	double IRectangle.Angle => Angle;

	double IRectangle.SkewAngleX => SkewAngleX;

	double IRectangle.SkewAngleY => 0.0;

	int IIndex.Index
	{
		get
		{
			return index;
		}
		set
		{
			index = value;
		}
	}
}
