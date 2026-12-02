using System.IO;

namespace SunEyeVision.BaseLog.ObjectRenderer;

public interface IObjectRenderer
{
	void RenderObject(RendererMap rendererMap, object obj, TextWriter writer);
}
