using System.Collections.Generic;

namespace SunEyeVision.SourceParameter.ParamTab;

public interface ITrigger
{
	void ReOnTrigger();

	void OnTrigger(object obj);

	bool CheckProperty(string proName);

	List<object> GetSetters();
}
