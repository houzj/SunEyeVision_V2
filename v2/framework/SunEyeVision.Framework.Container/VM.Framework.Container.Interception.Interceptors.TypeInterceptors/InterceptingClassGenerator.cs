using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using SunEyeVision.Framework.Container.Interception.Interceptors.InstanceInterceptors;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;

public class InterceptingClassGenerator
{
	private static readonly AssemblyBuilder AssemblyBuilder;

	private readonly Type _typeToIntercept;

	private readonly IEnumerable<Type> _additionalInterfaces;

	private Type _targetType;

	private GenericParameterMapper _mainTypeMapper;

	private FieldBuilder _proxyInterceptionPipelineField;

	private TypeBuilder _typeBuilder;

	static InterceptingClassGenerator()
	{
		AssemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("Unity_ILEmit_DynamicClasses"), AssemblyBuilderAccess.Run);
	}

	public InterceptingClassGenerator(Type typeToIntercept, params Type[] additionalInterfaces)
	{
		_typeToIntercept = typeToIntercept;
		_additionalInterfaces = additionalInterfaces;
		CreateTypeBuilder();
	}

	public Type GenerateType()
	{
		AddMethods();
		AddProperties();
		AddEvents();
		AddConstructors();
		int memberCount = 0;
		HashSet<Type> implementedInterfacesSet = GetImplementedInterfacesSet();
		foreach (Type additionalInterface in _additionalInterfaces)
		{
			memberCount = new InterfaceImplementation(_typeBuilder, additionalInterface, _proxyInterceptionPipelineField, explicitImplementation: true).Implement(implementedInterfacesSet, memberCount);
		}
		return _typeBuilder.CreateTypeInfo().AsType();
	}

	private void AddMethods()
	{
		int num = 0;
		foreach (MethodInfo item in GetMethodsToIntercept())
		{
			new MethodOverride(_typeBuilder, _proxyInterceptionPipelineField, item, _targetType, _mainTypeMapper, num++).AddMethod();
		}
	}

	private IEnumerable<MethodInfo> GetMethodsToIntercept()
	{
		List<MethodInfo> list = new List<MethodInfo>();
		MethodInfo[] methods = _typeToIntercept.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (MethodInfo methodInfo in methods)
		{
			if (!methodInfo.IsSpecialName && MethodOverride.MethodCanBeIntercepted(methodInfo))
			{
				list.Add(methodInfo);
			}
		}
		MethodSorter methodSorter = new MethodSorter(_typeToIntercept, list);
		foreach (MethodInfo item in methodSorter)
		{
			yield return item;
		}
	}

	private void AddProperties()
	{
		int num = 0;
		PropertyInfo[] properties = _typeToIntercept.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (PropertyInfo propertyInfo in properties)
		{
			OverridePropertyMethod(propertyInfo.GetGetMethod(nonPublic: true), num);
			OverridePropertyMethod(propertyInfo.GetSetMethod(nonPublic: true), num);
			num++;
		}
	}

	private void OverridePropertyMethod(MethodInfo method, int count)
	{
		if (method != null && MethodOverride.MethodCanBeIntercepted(method))
		{
			new MethodOverride(_typeBuilder, _proxyInterceptionPipelineField, method, _targetType, _mainTypeMapper, count).AddMethod();
		}
	}

	private void AddEvents()
	{
		int num = 0;
		EventInfo[] events = _typeToIntercept.GetEvents(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (EventInfo eventInfo in events)
		{
			OverrideEventMethod(eventInfo.GetAddMethod(), num);
			OverrideEventMethod(eventInfo.GetRemoveMethod(), num);
			num++;
		}
	}

	private void OverrideEventMethod(MethodInfo method, int count)
	{
		if (method != null && MethodOverride.MethodCanBeIntercepted(method))
		{
			new MethodOverride(_typeBuilder, _proxyInterceptionPipelineField, method, _targetType, _mainTypeMapper, count).AddMethod();
		}
	}

	private void AddConstructors()
	{
		BindingFlags bindingAttr = (_typeToIntercept.IsAbstract ? (BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) : (BindingFlags.Instance | BindingFlags.Public));
		ConstructorInfo[] constructors = _typeToIntercept.GetConstructors(bindingAttr);
		foreach (ConstructorInfo ctor in constructors)
		{
			AddConstructor(ctor);
		}
	}

	private void AddConstructor(ConstructorInfo ctor)
	{
		if (ctor.IsPublic || ctor.IsFamily || ctor.IsFamilyOrAssembly)
		{
			MethodAttributes attributes = (ctor.Attributes & ~MethodAttributes.ReservedMask & ~MethodAttributes.MemberAccessMask) | MethodAttributes.Public;
			ParameterInfo[] parameters = ctor.GetParameters();
			Type[] array = parameters.Select((ParameterInfo item) => item.ParameterType).ToArray();
			ConstructorBuilder constructorBuilder = _typeBuilder.DefineConstructor(attributes, ctor.CallingConvention, array);
			for (int num = 0; num < parameters.Length; num++)
			{
				constructorBuilder.DefineParameter(num + 1, parameters[num].Attributes, parameters[num].Name);
			}
			ILGenerator iLGenerator = constructorBuilder.GetILGenerator();
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Newobj, InterceptionBehaviorPipelineMethods.Constructor);
			iLGenerator.Emit(OpCodes.Stfld, _proxyInterceptionPipelineField);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				iLGenerator.Emit(OpCodes.Ldarg, num2 + 1);
			}
			iLGenerator.Emit(OpCodes.Call, ctor);
			iLGenerator.Emit(OpCodes.Ret);
		}
	}

	private void CreateTypeBuilder()
	{
		TypeAttributes attributes = _typeToIntercept.Attributes;
		attributes = FilterTypeAttributes(attributes);
		Type genericType = GetGenericType(_typeToIntercept);
		ModuleBuilder moduleBuilder = InterceptorClassGenerator.CreateModuleBuilder(AssemblyBuilder);
		_typeBuilder = moduleBuilder.DefineType("DynamicModule.ns.Wrapped_" + _typeToIntercept.Name + "_" + Guid.NewGuid().ToString("N"), attributes, genericType);
		_mainTypeMapper = DefineGenericArguments(_typeBuilder, genericType);
		if (_typeToIntercept.IsGenericType)
		{
			Type genericTypeDefinition = _typeToIntercept.GetGenericTypeDefinition();
			Type[] typeArguments = (from t in genericTypeDefinition.GetGenericArguments()
				select _mainTypeMapper.Map(t)).ToArray();
			_targetType = genericTypeDefinition.MakeGenericType(typeArguments);
		}
		else
		{
			_targetType = _typeToIntercept;
		}
		_proxyInterceptionPipelineField = InterceptingProxyImplementor.ImplementIInterceptingProxy(_typeBuilder);
	}

	private static Type GetGenericType(Type typeToIntercept)
	{
		if (typeToIntercept.IsGenericType)
		{
			return typeToIntercept.GetGenericTypeDefinition();
		}
		return typeToIntercept;
	}

	private static GenericParameterMapper DefineGenericArguments(TypeBuilder typeBuilder, Type baseClass)
	{
		if (!baseClass.IsGenericType)
		{
			return GenericParameterMapper.DefaultMapper;
		}
		Type[] genericArguments = baseClass.GetGenericArguments();
		GenericTypeParameterBuilder[] array = typeBuilder.DefineGenericParameters(genericArguments.Select((Type t) => t.Name).ToArray());
		for (int num = 0; num < genericArguments.Length; num++)
		{
			array[num].SetGenericParameterAttributes(genericArguments[num].GenericParameterAttributes);
			List<Type> list = new List<Type>();
			Type[] genericParameterConstraints = genericArguments[num].GetGenericParameterConstraints();
			foreach (Type type in genericParameterConstraints)
			{
				if (type.IsClass)
				{
					array[num].SetBaseTypeConstraint(type);
				}
				else
				{
					list.Add(type);
				}
			}
			if (list.Count > 0)
			{
				array[num].SetInterfaceConstraints(list.ToArray());
			}
		}
		return new GenericParameterMapper(genericArguments, array.Cast<Type>().ToArray());
	}

	private static TypeAttributes FilterTypeAttributes(TypeAttributes attributes)
	{
		if ((attributes & TypeAttributes.NestedPublic) != 0)
		{
			attributes &= ~TypeAttributes.NestedPublic;
			attributes |= TypeAttributes.Public;
		}
		attributes &= ~TypeAttributes.ReservedMask;
		attributes &= ~TypeAttributes.Abstract;
		return attributes;
	}

	private HashSet<Type> GetImplementedInterfacesSet()
	{
		HashSet<Type> hashSet = new HashSet<Type>();
		AddToImplementedInterfaces(_typeToIntercept, hashSet);
		return hashSet;
	}

	private static void AddToImplementedInterfaces(Type type, HashSet<Type> implementedInterfaces)
	{
		if (!implementedInterfaces.Contains(type))
		{
			if (type.IsInterface)
			{
				implementedInterfaces.Add(type);
			}
			Type[] interfaces = type.GetInterfaces();
			for (int i = 0; i < interfaces.Length; i++)
			{
				AddToImplementedInterfaces(interfaces[i], implementedInterfaces);
			}
		}
	}
}
