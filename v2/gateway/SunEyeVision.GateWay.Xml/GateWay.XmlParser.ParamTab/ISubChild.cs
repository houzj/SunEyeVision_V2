using System.Collections.Generic;

namespace SunEyeVision.GateWay.XmlParser.ParamTab;

public interface ISubChild
{
	IList<object> SubChildren { get; }

	NameValueItem GetChildByName(string name);
}
