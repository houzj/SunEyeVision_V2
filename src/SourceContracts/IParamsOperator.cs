using System.Collections.Generic;

namespace SunEyeVision.SourceContracts;

public interface IParamsOperator
{
	Dictionary<string, byte[]> ParamsDictionary { get; set; }

	void GetParamsForConfig();

	void DisposeParamsDict();
}
