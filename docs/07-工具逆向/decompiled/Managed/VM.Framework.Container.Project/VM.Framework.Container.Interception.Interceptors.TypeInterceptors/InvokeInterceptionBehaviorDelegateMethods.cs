using System;
using System.Reflection;
using VM.Framework.Container.Interception.InterceptionBehaviors;
using VM.Framework.Container.Interception.Utilities;

namespace VM.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal static class InvokeInterceptionBehaviorDelegateMethods
{
	internal static ConstructorInfo InvokeInterceptionBehaviorDelegate => typeof(InvokeInterceptionBehaviorDelegate).GetConstructor(Sequence.Collect<Type>(typeof(object), typeof(IntPtr)));
}
