using System.Collections.Generic;
using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;

public class MethodSignatureMatchingRule : IMatchingRule
{
	private readonly Glob _methodNamePattern;

	private readonly List<TypeMatchingRule> _parameterRules;

	public MethodSignatureMatchingRule(string methodName, IEnumerable<string> parameterTypeNames, bool ignoreCase)
	{
		Guard.ArgumentNotNull(parameterTypeNames, "parameterTypeNames");
		_methodNamePattern = new Glob(methodName, !ignoreCase);
		_parameterRules = new List<TypeMatchingRule>();
		foreach (string parameterTypeName in parameterTypeNames)
		{
			_parameterRules.Add(new TypeMatchingRule(parameterTypeName, ignoreCase));
		}
	}

	public MethodSignatureMatchingRule(string methodName, IEnumerable<string> parameterTypeNames)
		: this(methodName, parameterTypeNames, ignoreCase: false)
	{
	}

	public MethodSignatureMatchingRule(IEnumerable<string> parameterTypeNames)
		: this("*", parameterTypeNames, ignoreCase: false)
	{
	}

	public MethodSignatureMatchingRule(IEnumerable<string> parameterTypeNames, bool ignoreCase)
		: this("*", parameterTypeNames, ignoreCase)
	{
	}

	public bool Matches(MethodBase member)
	{
		Guard.ArgumentNotNull(member, "member");
		if (!_methodNamePattern.IsMatch(member.Name))
		{
			return false;
		}
		ParameterInfo[] parameters = member.GetParameters();
		if (parameters.Length != _parameterRules.Count)
		{
			return false;
		}
		for (int i = 0; i < parameters.Length; i++)
		{
			if (!_parameterRules[i].Matches(parameters[i].ParameterType))
			{
				return false;
			}
		}
		return true;
	}
}
