using System.Windows;

namespace SunEyeVision.SourceContracts;

public interface IText : IShapeBase
{
	string Content { get; }

	Point Position { get; }

	int FontSize { get; }
}
