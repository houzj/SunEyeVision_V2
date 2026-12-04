using System.Collections.Generic;

namespace VMControls.Interface;

public interface IParamsOperator
{
	Dictionary<string, byte[]> ParamsDictionary { get; set; }

	void GetParamsForConfig();

	void DisposeParamsDict();
}
