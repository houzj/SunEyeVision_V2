using System.IO;

namespace Apps.BaseLog.ObjectRenderer;

public interface IObjectRenderer
{
	void RenderObject(RendererMap rendererMap, object obj, TextWriter writer);
}
