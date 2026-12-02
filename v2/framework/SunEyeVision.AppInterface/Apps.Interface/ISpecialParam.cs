using System.Collections.Generic;

namespace SunEyeVision.AppInterface;

public interface ISpecialParam
{
	string TabItemName { get; }

	void InitFunction();

	void DisposeFunction();

	void RenderFunction(Dictionary<string, object> keyValues);
}
