using System.Collections.Generic;

namespace SunEyeVision.SourceCommon.GateWay.Interface;

public interface IGetResultValue
{
	object GetValue(uint excuteCount, int index = -1, Dictionary<string, string> customConfig = null);

	void SetOutputFilter();

	void RemoveOutputFilter();
}
