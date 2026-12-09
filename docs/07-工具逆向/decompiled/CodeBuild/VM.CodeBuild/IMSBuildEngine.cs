using System.Collections.Generic;

namespace VM.CodeBuild;

[SDService]
public interface IMSBuildEngine
{
	IEnumerable<KeyValuePair<string, string>> GlobalBuildProperties { get; }
}
