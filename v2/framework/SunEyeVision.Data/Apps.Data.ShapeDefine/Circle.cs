using System.Windows;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.Data.ShapeDefine;

public class Circle : Shape, ICircle, IShape, IShapeBase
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

	System.Windows.Point ICircle.CenterPoint => new System.Windows.Point(CenterX, CenterY);

	double ICircle.Radius => MajorRadius;
}
