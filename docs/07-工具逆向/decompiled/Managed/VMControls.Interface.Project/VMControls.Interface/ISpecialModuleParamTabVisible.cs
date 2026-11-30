using System.Collections.Generic;

namespace VMControls.Interface;

public interface ISpecialModuleParamTabVisible
{
	void SetParamTabVisible(string tabName, bool isVisible);

	List<string> GetParamTabNames();
}
