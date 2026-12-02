namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;

public class PropertyMatchingInfo : MatchingInfo
{
	public PropertyMatchingOption Option { get; set; }

	public PropertyMatchingInfo(string match)
		: this(match, PropertyMatchingOption.GetOrSet, ignoreCase: false)
	{
	}

	public PropertyMatchingInfo(string match, PropertyMatchingOption option)
		: this(match, option, ignoreCase: false)
	{
	}

	public PropertyMatchingInfo(string match, PropertyMatchingOption option, bool ignoreCase)
		: base(match, ignoreCase)
	{
		Option = option;
	}
}
