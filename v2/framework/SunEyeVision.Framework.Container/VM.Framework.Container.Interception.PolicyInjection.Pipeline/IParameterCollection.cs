using System.Collections;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;

public interface IParameterCollection : IList, ICollection, IEnumerable
{
	object this[string parameterName] { get; set; }

	string ParameterName(int index);

	ParameterInfo GetParameterInfo(int index);

	ParameterInfo GetParameterInfo(string parameterName);

	bool ContainsParameter(string parameterName);
}
