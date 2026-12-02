namespace SunEyeVision.Controls.RenderInterface;

public interface IOutlinePoint : IShape, IShapeBase
{
	byte[] OutlineData { get; }

	string NgColor { get; }
}
