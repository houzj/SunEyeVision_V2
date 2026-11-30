using System.Windows;

namespace SunEyeVision.SourceContracts;

public interface ICoordinateShape : IShape, IShapeBase
{
	Point CenterPoint { get; }

	Point VectorX { get; }

	Point VectorY { get; }
}
