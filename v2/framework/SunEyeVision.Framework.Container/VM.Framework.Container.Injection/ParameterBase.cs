using System;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Injection;

public abstract class ParameterBase : ParameterValue
{
	private readonly Type _type;

	public virtual Type ParameterType => _type;

	protected ParameterBase(Type parameterType = null)
	{
		_type = parameterType;
	}

	public override bool Equals(Type type)
	{
		if (null == _type)
		{
			return true;
		}
		TypeInfo typeInfo = type.GetTypeInfo();
		TypeInfo typeInfo2 = _type.GetTypeInfo();
		if (typeInfo.IsGenericType && typeInfo.ContainsGenericParameters && typeInfo2.IsGenericType && typeInfo2.ContainsGenericParameters)
		{
			return type.GetGenericTypeDefinition() == _type.GetGenericTypeDefinition();
		}
		return typeInfo.IsAssignableFrom(typeInfo2);
	}
}
