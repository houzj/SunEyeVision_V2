using System.Collections.Generic;

namespace GateWay.XmlParser.ParamTab;

public interface ITrigger
{
	void ReOnTrigger();

	void OnTrigger(object obj);

	bool CheckProperty(string proName);

	List<object> GetSetters();
}
