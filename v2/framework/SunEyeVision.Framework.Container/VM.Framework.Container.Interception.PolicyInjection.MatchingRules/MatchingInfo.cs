namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;

public class MatchingInfo
{
	public string Match { get; set; }

	public bool IgnoreCase { get; set; }

	public MatchingInfo()
		: this(string.Empty, ignoreCase: false)
	{
	}

	public MatchingInfo(string nameToMatch)
		: this(nameToMatch, ignoreCase: false)
	{
	}

	public MatchingInfo(string nameToMatch, bool ignoreCase)
	{
		Match = nameToMatch;
		IgnoreCase = ignoreCase;
	}
}
