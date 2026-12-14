using Apps.Data;

namespace Script.Render;

public interface IRender
{
	object Dispatcher { get; }

	ImageData Image { get; set; }

	void DrawShape(object shape);

	void ShowVersionWarn();
}
