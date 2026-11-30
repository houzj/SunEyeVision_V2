using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data.ShapeDefine;

public class LineAngle : Shape, IAngleShape, IShape, IShapeBase
{
	public float StartLine1X;

	public float StartLine1Y;

	public float EndLine1X;

	public float EndLine1Y;

	public float IntersectionX;

	public float IntersectionY;

	public float StartLine2X;

	public float StartLine2Y;

	public float EndLine2X;

	public float EndLine2Y;

	public float Angle;

	public float StartLine1XA
	{
		get
		{
			return StartLine1X;
		}
		set
		{
			if (StartLine1X != value)
			{
				StartLine1X = value;
				OnPropertyChanged("StartLine1XA");
			}
		}
	}

	public float StartLine1YA
	{
		get
		{
			return StartLine1Y;
		}
		set
		{
			if (StartLine1Y != value)
			{
				StartLine1Y = value;
				OnPropertyChanged("StartLine1YA");
			}
		}
	}

	public float EndLine1XA
	{
		get
		{
			return EndLine1X;
		}
		set
		{
			if (EndLine1X != value)
			{
				EndLine1X = value;
				OnPropertyChanged("EndLine1XA");
			}
		}
	}

	public float EndLine1YA
	{
		get
		{
			return EndLine1Y;
		}
		set
		{
			if (EndLine1Y != value)
			{
				EndLine1Y = value;
				OnPropertyChanged("EndLine1YA");
			}
		}
	}

	public float IntersectionXA
	{
		get
		{
			return IntersectionX;
		}
		set
		{
			if (IntersectionX != value)
			{
				IntersectionX = value;
				OnPropertyChanged("IntersectionXA");
			}
		}
	}

	public float IntersectionYA
	{
		get
		{
			return IntersectionY;
		}
		set
		{
			if (IntersectionY != value)
			{
				IntersectionY = value;
				OnPropertyChanged("IntersectionYA");
			}
		}
	}

	public float StartLine2XA
	{
		get
		{
			return StartLine2X;
		}
		set
		{
			if (StartLine2X != value)
			{
				StartLine2X = value;
				OnPropertyChanged("StartLine2XA");
			}
		}
	}

	public float StartLine2YA
	{
		get
		{
			return StartLine2Y;
		}
		set
		{
			if (StartLine2Y != value)
			{
				StartLine2Y = value;
				OnPropertyChanged("StartLine2YA");
			}
		}
	}

	public float EndLine2XA
	{
		get
		{
			return EndLine2X;
		}
		set
		{
			if (EndLine2X != value)
			{
				EndLine2X = value;
				OnPropertyChanged("EndLine2XA");
			}
		}
	}

	public float EndLine2YA
	{
		get
		{
			return EndLine2Y;
		}
		set
		{
			if (EndLine2Y != value)
			{
				EndLine2Y = value;
				OnPropertyChanged("EndLine2YA");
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

	System.Windows.Point IAngleShape.InitialLineStartPoint => new System.Windows.Point(StartLine1X, StartLine1Y);

	System.Windows.Point IAngleShape.InitialLineEndPoint => new System.Windows.Point(EndLine1X, EndLine1Y);

	System.Windows.Point IAngleShape.TerminalLineStartPoint => new System.Windows.Point(StartLine2X, StartLine2Y);

	System.Windows.Point IAngleShape.TerminalLineEndPoint => new System.Windows.Point(EndLine2X, EndLine2Y);

	System.Windows.Point IAngleShape.Intersection => new System.Windows.Point(IntersectionX, IntersectionY);

	double IAngleShape.Angle => Angle;

	IAngleShape IAngleShape.GetAngleShape(System.Windows.Point line1Point1, System.Windows.Point line1Point2, System.Windows.Point line2Point1, System.Windows.Point line2Point2, System.Windows.Point intersection, double angle)
	{
		LineAngle lineAngle = new LineAngle();
		lineAngle.StartLine1X = (float)line1Point1.X;
		lineAngle.StartLine1Y = (float)line1Point1.Y;
		lineAngle.EndLine1X = (float)line1Point2.X;
		lineAngle.EndLine1Y = (float)line1Point2.Y;
		lineAngle.StartLine2X = (float)line2Point1.X;
		lineAngle.StartLine2Y = (float)line2Point1.Y;
		lineAngle.EndLine2X = (float)line2Point2.X;
		lineAngle.EndLine2Y = (float)line2Point2.Y;
		lineAngle.IntersectionX = (float)intersection.X;
		lineAngle.IntersectionY = (float)intersection.Y;
		lineAngle.Angle = (float)angle;
		lineAngle.Color = Color;
		lineAngle.StrokeThickness = StrokeThickness;
		lineAngle.Opacity = Opacity;
		lineAngle.Tips = Tips;
		return lineAngle;
	}
}
