using System.Collections.Generic;

namespace SunEyeVision.AppInterface;

public interface IGetResultValue
{
	object GetValue(uint excuteCount, int index = -1, Dictionary<string, string> customConfig = null);

	void SetOutputFilter();

	void RemoveOutputFilter();
}
