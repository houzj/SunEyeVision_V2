using System;

namespace VM.Framework.Container.Interception.PolicyInjection.MatchingRules;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = true)]
public sealed class TagAttribute : Attribute
{
	public string Tag { get; }

	public TagAttribute(string tag)
	{
		Tag = tag;
	}
}
