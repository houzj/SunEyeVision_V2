using System.Windows;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.Data.ShapeDefine;

public class Line : Shape, ILine, IShape, IShapeBase
{
	public float StartLineX;

	public float StartLineY;

	public float EndLineX;

	public float EndLineY;

	public bool IsDashed;

	public bool IsThroughLine;

	public float StartLineXA
	{
		get
		{
			return StartLineX;
		}
		set
		{
			if (StartLineX != value)
			{
				StartLineX = value;
				OnPropertyChanged("StartLineXA");
			}
		}
	}

	public float StartLineYA
	{
		get
		{
			return StartLineY;
		}
		set
		{
			if (StartLineY != value)
			{
				StartLineY = value;
				OnPropertyChanged("StartLineYA");
			}
		}
	}

	public float EndLineXA
	{
		get
		{
			return EndLineX;
		}
		set
		{
			if (EndLineX != value)
			{
				EndLineX = value;
				OnPropertyChanged("EndLineXA");
			}
		}
	}

	public float EndLineYA
	{
		get
		{
			return EndLineY;
		}
		set
		{
			if (EndLineY != value)
			{
				EndLineY = value;
				OnPropertyChanged("EndLineYA");
			}
		}
	}

	public bool IsDashedA
	{
		get
		{
			return IsDashed;
		}
		set
		{
			if (IsDashed != value)
			{
				IsDashed = value;
				OnPropertyChanged("IsDashedA");
			}
		}
	}

	public bool IsThroughLineA
	{
		get
		{
			return IsThroughLine;
		}
		set
		{
			if (IsThroughLine != value)
			{
				IsThroughLine = value;
				OnPropertyChanged("IsThroughLineA");
			}
		}
	}

	System.Windows.Point ILine.StartPoint => new System.Windows.Point(StartLineX, StartLineY);

	System.Windows.Point ILine.EndPoint => new System.Windows.Point(EndLineX, EndLineY);

	bool ILine.IsThroughLine => IsThroughLine;
}
