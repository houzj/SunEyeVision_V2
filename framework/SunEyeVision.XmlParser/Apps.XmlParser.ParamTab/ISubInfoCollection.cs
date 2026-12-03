using System.Collections.Generic;

namespace SunEyeVision.XmlParser.ParamTab;

public interface ISubInfoCollection
{
	IList<object> SubChildren { get; }
}
