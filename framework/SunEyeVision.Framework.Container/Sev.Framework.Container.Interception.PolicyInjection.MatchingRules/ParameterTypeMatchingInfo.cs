namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;

public class ParameterTypeMatchingInfo : MatchingInfo
{
	public ParameterKind Kind { get; set; }

	public ParameterTypeMatchingInfo()
	{
	}

	public ParameterTypeMatchingInfo(ParameterKind kind)
	{
		Kind = kind;
	}

	public ParameterTypeMatchingInfo(string nameToMatch, ParameterKind kind)
		: base(nameToMatch)
	{
		Kind = kind;
	}

	public ParameterTypeMatchingInfo(string nameToMatch, bool ignoreCase, ParameterKind kind)
		: base(nameToMatch, ignoreCase)
	{
		Kind = kind;
	}
}
