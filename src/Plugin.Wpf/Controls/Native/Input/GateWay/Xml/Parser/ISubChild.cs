using System.Collections.Generic;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public interface ISubChild
{
	IList<object> SubChildren { get; }

	NameValueItem GetChildByName(string name);
}
