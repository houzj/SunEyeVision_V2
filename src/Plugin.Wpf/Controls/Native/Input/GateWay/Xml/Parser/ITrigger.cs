using System.Collections.Generic;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public interface ITrigger
{
	void ReOnTrigger();

	void OnTrigger(object obj);

	bool CheckProperty(string proName);

	List<object> GetSetters();
}
