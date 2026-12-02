using System;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.Policies;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property)]
public sealed class ApplyNoPoliciesAttribute : Attribute
{
}
