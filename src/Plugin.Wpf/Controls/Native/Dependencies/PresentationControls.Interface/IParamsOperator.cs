using System.Collections.Generic;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.Interface;

public interface IParamsOperator
{
	Dictionary<string, byte[]> ParamsDictionary { get; set; }

	void GetParamsForConfig();

	void DisposeParamsDict();
}
