using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.InstanceInterceptors;

internal class InterfaceImplementation
{
	private readonly TypeBuilder _typeBuilder;

	private readonly Type _interface;

	private readonly Type _targetInterface;

	private readonly GenericParameterMapper _genericParameterMapper;

	private readonly FieldBuilder _proxyInterceptionPipelineField;

	private readonly bool _explicitImplementation;

	private readonly FieldBuilder _targetField;

	public InterfaceImplementation(TypeBuilder typeBuilder, Type @interface, FieldBuilder proxyInterceptionPipelineField, bool explicitImplementation)
		: this(typeBuilder, @interface, proxyInterceptionPipelineField, explicitImplementation, null)
	{
	}

	public InterfaceImplementation(TypeBuilder typeBuilder, Type @interface, FieldBuilder proxyInterceptionPipelineField, bool explicitImplementation, FieldBuilder targetField)
		: this(typeBuilder, @interface, GenericParameterMapper.DefaultMapper, proxyInterceptionPipelineField, explicitImplementation, targetField)
	{
	}

	public InterfaceImplementation(TypeBuilder typeBuilder, Type @interface, GenericParameterMapper genericParameterMapper, FieldBuilder proxyInterceptionPipelineField, bool explicitImplementation, FieldBuilder targetField)
	{
		_typeBuilder = typeBuilder;
		_interface = @interface;
		_genericParameterMapper = genericParameterMapper;
		_proxyInterceptionPipelineField = proxyInterceptionPipelineField;
		_explicitImplementation = explicitImplementation;
		_targetField = targetField;
		if (@interface.IsGenericType)
		{
			Type genericTypeDefinition = @interface.GetGenericTypeDefinition();
			Type[] typeArguments = (from t in genericTypeDefinition.GetGenericArguments()
				select genericParameterMapper.Map(t)).ToArray();
			_targetInterface = genericTypeDefinition.MakeGenericType(typeArguments);
		}
		else
		{
			_targetInterface = @interface;
		}
	}

	public int Implement(HashSet<Type> implementedInterfaces, int memberCount)
	{
		if (implementedInterfaces.Contains(_interface))
		{
			return memberCount;
		}
		implementedInterfaces.Add(_interface);
		_typeBuilder.AddInterfaceImplementation(_interface);
		foreach (MethodInfo item in MethodsToIntercept())
		{
			OverrideMethod(item, memberCount++);
		}
		foreach (PropertyInfo item2 in PropertiesToIntercept())
		{
			OverrideProperty(item2, memberCount++);
		}
		foreach (EventInfo item3 in EventsToIntercept())
		{
			OverrideEvent(item3, memberCount++);
		}
		Type[] interfaces = _interface.GetInterfaces();
		foreach (Type type in interfaces)
		{
			memberCount = new InterfaceImplementation(_typeBuilder, type, new GenericParameterMapper(type, _genericParameterMapper), _proxyInterceptionPipelineField, _explicitImplementation, _targetField).Implement(implementedInterfaces, memberCount);
		}
		return memberCount;
	}

	private IEnumerable<MethodInfo> MethodsToIntercept()
	{
		MethodInfo[] methods = _interface.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (MethodInfo methodInfo in methods)
		{
			if (!methodInfo.IsSpecialName)
			{
				yield return methodInfo;
			}
		}
	}

	private void OverrideMethod(MethodInfo method, int methodNum)
	{
		new InterfaceMethodOverride(_typeBuilder, _proxyInterceptionPipelineField, _targetField, method, _targetInterface, _genericParameterMapper, _explicitImplementation, methodNum).AddMethod();
	}

	private IEnumerable<PropertyInfo> PropertiesToIntercept()
	{
		return _interface.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
	}

	private void OverrideProperty(PropertyInfo property, int count)
	{
		MethodBuilder getMethod = OverridePropertyMethod(property.GetGetMethod(), count);
		MethodBuilder setMethod = OverridePropertyMethod(property.GetSetMethod(), count);
		AddPropertyDefinition(property, getMethod, setMethod);
	}

	private void AddPropertyDefinition(PropertyInfo property, MethodBuilder getMethod, MethodBuilder setMethod)
	{
		PropertyBuilder propertyBuilder = _typeBuilder.DefineProperty(property.Name, property.Attributes, property.PropertyType, (from param in property.GetIndexParameters()
			select param.ParameterType).ToArray());
		if (getMethod != null)
		{
			propertyBuilder.SetGetMethod(getMethod);
		}
		if (setMethod != null)
		{
			propertyBuilder.SetSetMethod(setMethod);
		}
	}

	private MethodBuilder OverridePropertyMethod(MethodInfo method, int count)
	{
		if (!(method == null))
		{
			return new InterfaceMethodOverride(_typeBuilder, _proxyInterceptionPipelineField, _targetField, method, _targetInterface, _genericParameterMapper, _explicitImplementation, count).AddMethod();
		}
		return null;
	}

	private IEnumerable<EventInfo> EventsToIntercept()
	{
		return _interface.GetEvents(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
	}

	private void OverrideEvent(EventInfo @event, int count)
	{
		MethodBuilder addMethod = OverrideEventMethod(@event.GetAddMethod(), count);
		MethodBuilder removeMethod = OverrideEventMethod(@event.GetRemoveMethod(), count);
		AddEventDefinition(@event, addMethod, removeMethod);
	}

	private void AddEventDefinition(EventInfo @event, MethodBuilder addMethod, MethodBuilder removeMethod)
	{
		EventBuilder eventBuilder = _typeBuilder.DefineEvent(@event.Name, @event.Attributes, @event.EventHandlerType);
		if (addMethod != null)
		{
			eventBuilder.SetAddOnMethod(addMethod);
		}
		if (removeMethod != null)
		{
			eventBuilder.SetRemoveOnMethod(removeMethod);
		}
	}

	private MethodBuilder OverrideEventMethod(MethodInfo method, int count)
	{
		if (!(method == null))
		{
			return new InterfaceMethodOverride(_typeBuilder, _proxyInterceptionPipelineField, _targetField, method, _targetInterface, _genericParameterMapper, _explicitImplementation, count).AddMethod();
		}
		return null;
	}
}
