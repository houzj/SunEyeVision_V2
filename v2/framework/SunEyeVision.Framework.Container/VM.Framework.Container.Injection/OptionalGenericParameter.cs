using System;
using System.Diagnostics;
using SunEyeVision.Framework.Container.Exceptions;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Injection;

[DebuggerDisplay("OptionalGenericParameter: Type={ParameterTypeName}")]
public class OptionalGenericParameter : GenericBase
{
	public OptionalGenericParameter(string genericParameterName)
		: base(genericParameterName)
	{
	}

	public OptionalGenericParameter(string genericParameterName, string name)
		: base(genericParameterName, name)
	{
	}

	protected override ResolveDelegate<TContext> GetResolver<TContext>(Type type, string name)
	{
		return delegate(ref TContext context)
		{
			try
			{
				Type type2 = type;
				string name2 = name;
				return context.Resolve(type2, name2);
			}
			catch (Exception ex) when (!(ex is CircularDependencyException))
			{
				return (object)null;
			}
		};
	}

	public override string ToString()
	{
		return $"OptionalGenericParameter: Type={ParameterTypeName}";
	}
}
