using System.Collections.Generic;

namespace SunEyeVision.Controls.Interface;

public interface IParamsOperator
{
	Dictionary<string, byte[]> ParamsDictionary { get; set; }

	void GetParamsForConfig();

	void DisposeParamsDict();
}
