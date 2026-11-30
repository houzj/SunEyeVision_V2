using System;

namespace VM.Framework.Container;

[AttributeUsage(AttributeTargets.Constructor)]
public sealed class InjectionConstructorAttribute : Attribute
{
}
