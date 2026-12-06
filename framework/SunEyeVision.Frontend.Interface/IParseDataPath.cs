using System.Collections.Generic;

namespace SunEyeVision.Frontend.Interface;

public interface IParseDataPath
{
	object ParseBindingPath(string BindingPath, Dictionary<string, string> customInfos);
}
