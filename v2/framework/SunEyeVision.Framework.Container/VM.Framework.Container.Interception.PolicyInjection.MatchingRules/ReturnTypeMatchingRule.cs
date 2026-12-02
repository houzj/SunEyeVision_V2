using System;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;

public class ReturnTypeMatchingRule : IMatchingRule
{
	private readonly TypeMatchingRule _typeMatchingRule;

	public ReturnTypeMatchingRule(Type returnType)
	{
		if (returnType == null)
		{
			throw new ArgumentNullException("returnType");
		}
		_typeMatchingRule = new TypeMatchingRule(returnType.FullName);
	}

	public ReturnTypeMatchingRule(string returnTypeName)
	{
		_typeMatchingRule = new TypeMatchingRule(returnTypeName);
	}

	public ReturnTypeMatchingRule(string returnTypeName, bool ignoreCase)
	{
		_typeMatchingRule = new TypeMatchingRule(returnTypeName, ignoreCase);
	}

	public bool Matches(MethodBase member)
	{
		MethodInfo methodInfo = member as MethodInfo;
		if (methodInfo == null)
		{
			return false;
		}
		return _typeMatchingRule.Matches(methodInfo.ReturnType);
	}
}
