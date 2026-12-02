namespace SunEyeVision.Controls.RenderInterface;

public interface IShape : IShapeBase
{
	string Fill { get; }

	double StrokeThickness { get; }

	string ToolTip { get; }
}
