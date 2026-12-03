using System;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = true)]
public sealed class TagAttribute : Attribute
{
	public string Tag { get; }

	public TagAttribute(string tag)
	{
		Tag = tag;
	}
}
