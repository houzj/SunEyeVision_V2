using System;

namespace VM.Framework.Container;

[AttributeUsage(AttributeTargets.Method)]
public sealed class InjectionMethodAttribute : Attribute
{
}
