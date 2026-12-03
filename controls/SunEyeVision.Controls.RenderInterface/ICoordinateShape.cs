using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface ICoordinateShape : IShape, IShapeBase
{
	Point CenterPoint { get; }

	Point VectorX { get; }

	Point VectorY { get; }
}
