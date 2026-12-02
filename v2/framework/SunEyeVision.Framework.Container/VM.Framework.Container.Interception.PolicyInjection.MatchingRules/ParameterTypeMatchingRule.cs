using System.Collections.Generic;
using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;

public class ParameterTypeMatchingRule : IMatchingRule
{
	private readonly List<ParameterTypeMatchingInfo> _matches;

	public IEnumerable<ParameterTypeMatchingInfo> ParameterMatches => _matches;

	public ParameterTypeMatchingRule(IEnumerable<ParameterTypeMatchingInfo> matches)
	{
		_matches = new List<ParameterTypeMatchingInfo>(matches);
	}

	public bool Matches(MethodBase member)
	{
		Guard.ArgumentNotNull(member, "member");
		ParameterInfo[] parameters = member.GetParameters();
		foreach (ParameterTypeMatchingInfo match in _matches)
		{
			TypeMatchingRule typeMatchingRule = new TypeMatchingRule(match.Match, match.IgnoreCase);
			ParameterInfo[] array = parameters;
			foreach (ParameterInfo parameterInfo in array)
			{
				if (!parameterInfo.IsOut && !parameterInfo.IsReturn() && (match.Kind == ParameterKind.Input || match.Kind == ParameterKind.InputOrOutput) && typeMatchingRule.Matches(parameterInfo.ParameterType))
				{
					return true;
				}
				if (parameterInfo.IsOut && (match.Kind == ParameterKind.Output || match.Kind == ParameterKind.InputOrOutput) && typeMatchingRule.Matches(parameterInfo.ParameterType.GetElementType()))
				{
					return true;
				}
				if (parameterInfo.IsReturn() && match.Kind == ParameterKind.ReturnValue && typeMatchingRule.Matches(parameterInfo.ParameterType))
				{
					return true;
				}
			}
			if (match.Kind == ParameterKind.ReturnValue)
			{
				MethodInfo methodInfo = member as MethodInfo;
				if (methodInfo != null && typeMatchingRule.Matches(methodInfo.ReturnType))
				{
					return true;
				}
			}
		}
		return false;
	}
}
