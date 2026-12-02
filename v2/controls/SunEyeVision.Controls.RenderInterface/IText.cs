using System.Windows;

namespace SunEyeVision.Controls.RenderInterface;

public interface IText : IShapeBase
{
	string Content { get; }

	Point Position { get; }

	int FontSize { get; }
}
