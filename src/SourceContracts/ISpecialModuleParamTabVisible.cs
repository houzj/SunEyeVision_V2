using System.Collections.Generic;

namespace SunEyeVision.SourceContracts;

public interface ISpecialModuleParamTabVisible
{
	void SetParamTabVisible(string tabName, bool isVisible);

	List<string> GetParamTabNames();
}
