using System;

namespace SunEyeVision.Framework.Container;

[AttributeUsage(AttributeTargets.Constructor)]
public sealed class InjectionConstructorAttribute : Attribute
{
}
