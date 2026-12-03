using System.Windows;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.Data.ShapeDefine;

public class Coordinate : Shape, ICoordinateShape, IShape, IShapeBase
{
	public float CoorDXVecX;

	public float CoorDXVecY;

	public float CoorDYVecX;

	public float CoorDYVecY;

	public System.Windows.Point CenterPoint => new System.Windows.Point(CenterX, CenterY);

	public System.Windows.Point VectorX => new System.Windows.Point(CoorDXVecX, CoorDXVecY);

	public System.Windows.Point VectorY => new System.Windows.Point(CoorDYVecX, CoorDYVecY);
}
