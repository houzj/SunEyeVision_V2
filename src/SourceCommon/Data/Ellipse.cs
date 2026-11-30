using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data.ShapeDefine;

public class Ellipse : Shape, IEllipse, IShape, IShapeBase
{
	public float MajorRadius;

	public float MinorRadius;

	public float Angle;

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

	System.Windows.Point IEllipse.CenterPoint => new System.Windows.Point(CenterX, CenterY);

	double IEllipse.MajorRadius => MajorRadius;

	double IEllipse.MinorRadius => MinorRadius;

	double IEllipse.Angle => Angle;
}
