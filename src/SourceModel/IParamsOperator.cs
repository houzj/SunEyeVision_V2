using System.Collections.Generic;

namespace SunEyeVision.SourceModel;

public interface IParamsOperator
{
	Dictionary<string, byte[]> ParamsDictionary { get; set; }

	void GetParamsForConfig();

	void DisposeParamsDict();
}
