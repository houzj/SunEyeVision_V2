using System.Collections.Generic;

namespace SunEyeVision.SourceModel;

public interface ISpecialModuleParamTabVisible
{
	void SetParamTabVisible(string tabName, bool isVisible);

	List<string> GetParamTabNames();
}
