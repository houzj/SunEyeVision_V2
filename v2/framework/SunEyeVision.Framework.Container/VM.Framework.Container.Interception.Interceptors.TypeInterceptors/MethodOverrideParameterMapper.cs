using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal class MethodOverrideParameterMapper
{
	private readonly MethodInfo _methodToOverride;

	private GenericParameterMapper _genericParameterMapper;

	public Type[] GenericMethodParameters => _genericParameterMapper.GetGeneratedParameters();

	public MethodOverrideParameterMapper(MethodInfo methodToOverride)
	{
		_methodToOverride = methodToOverride;
	}

	public void SetupParameters(MethodBuilder methodBuilder, GenericParameterMapper parentMapper)
	{
		if (_methodToOverride.IsGenericMethod)
		{
			Type[] genericArguments = _methodToOverride.GetGenericArguments();
			string[] names = genericArguments.Select((Type t) => t.Name).ToArray();
			GenericTypeParameterBuilder[] array = methodBuilder.DefineGenericParameters(names);
			for (int num = 0; num < genericArguments.Length; num++)
			{
				array[num].SetGenericParameterAttributes(genericArguments[num].GenericParameterAttributes);
				Type[] source = (from ct in genericArguments[num].GetGenericParameterConstraints()
					select parentMapper.Map(ct)).ToArray();
				Type[] array2 = source.Where((Type t) => t.IsInterface).ToArray();
				Type type = source.Where((Type t) => !t.IsInterface).FirstOrDefault();
				if (type != null)
				{
					array[num].SetBaseTypeConstraint(type);
				}
				if (array2.Length != 0)
				{
					array[num].SetInterfaceConstraints(array2);
				}
			}
			_genericParameterMapper = new GenericParameterMapper(genericArguments, array.Cast<Type>().ToArray(), parentMapper);
		}
		else
		{
			_genericParameterMapper = parentMapper;
		}
	}

	public Type GetParameterType(Type originalParameterType)
	{
		return _genericParameterMapper.Map(originalParameterType);
	}

	public Type GetElementType(Type originalParameterType)
	{
		return GetParameterType(originalParameterType).GetElementType();
	}

	public Type GetReturnType()
	{
		return GetParameterType(_methodToOverride.ReturnType);
	}
}
