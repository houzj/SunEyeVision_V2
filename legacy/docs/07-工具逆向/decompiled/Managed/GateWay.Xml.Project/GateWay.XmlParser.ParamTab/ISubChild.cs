using System.Collections.Generic;

namespace GateWay.XmlParser.ParamTab;

public interface ISubChild
{
	IList<object> SubChildren { get; }

	NameValueItem GetChildByName(string name);
}
