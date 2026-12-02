using System;
using System.Reflection;
using SunEyeVision.Framework.Container.Interception.InterceptionBehaviors;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal static class InvokeInterceptionBehaviorDelegateMethods
{
	internal static ConstructorInfo InvokeInterceptionBehaviorDelegate => typeof(InvokeInterceptionBehaviorDelegate).GetConstructor(Sequence.Collect<Type>(typeof(object), typeof(IntPtr)));
}
