using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface IEllipse : IShape, IShapeBase
{
	Point CenterPoint { get; }

	double MajorRadius { get; }

	double MinorRadius { get; }

	double Angle { get; }
}
