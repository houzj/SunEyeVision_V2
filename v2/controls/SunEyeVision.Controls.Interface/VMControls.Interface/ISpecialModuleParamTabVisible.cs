using System.Collections.Generic;

namespace SunEyeVision.Controls.Interface;

public interface ISpecialModuleParamTabVisible
{
	void SetParamTabVisible(string tabName, bool isVisible);

	List<string> GetParamTabNames();
}
