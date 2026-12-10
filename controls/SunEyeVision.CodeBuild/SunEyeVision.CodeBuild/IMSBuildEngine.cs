using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

[SDService]
public interface IMSBuildEngine
{
	IEnumerable<KeyValuePair<string, string>> GlobalBuildProperties { get; }
}
