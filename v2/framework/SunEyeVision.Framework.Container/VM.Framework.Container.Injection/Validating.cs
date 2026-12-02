using System;
using System.Linq;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Injection;

public static class Validating
{
	public static Func<Type, InjectionMember, ConstructorInfo> ConstructorSelector = (Type type, InjectionMember member) =>
	{
		ConstructorInfo constructorInfo = null;
		InjectionMember<ConstructorInfo, object[]> injectionMember = (InjectionMember<ConstructorInfo, object[]>)member;
		if (injectionMember.IsInitialized)
		{
			throw new InvalidOperationException("Sharing an InjectionConstructor between registrations is not supported");
		}
		foreach (ConstructorInfo item in injectionMember.DeclaredMembers(type))
		{
			if (injectionMember.Data.MatchMemberInfo(item))
			{
				if (null != constructorInfo)
				{
					throw new ArgumentException($"Constructor .ctor({injectionMember.Data.Signature()}) is ambiguous, it could be matched with more than one constructor on type {type?.Name}.");
				}
				constructorInfo = item;
			}
		}
		if (null != constructorInfo)
		{
			return constructorInfo;
		}
		throw new ArgumentException($"Injected constructor .ctor({injectionMember.Data.Signature()}) could not be matched with any public constructors on type {type?.Name}.");
	};

	public static Func<Type, InjectionMember, MethodInfo> MethodSelector = (Type type, InjectionMember member) =>
	{
		MethodInfo methodInfo = null;
		InjectionMember<MethodInfo, object[]> injectionMember = (InjectionMember<MethodInfo, object[]>)member;
		if (injectionMember.IsInitialized)
		{
			throw new InvalidOperationException("Sharing an InjectionMethod between registrations is not supported");
		}
		foreach (MethodInfo declaredMethod in type.GetDeclaredMethods())
		{
			if (!(injectionMember.Name != declaredMethod.Name) && injectionMember.Data.MatchMemberInfo(declaredMethod))
			{
				if (null != methodInfo)
				{
					throw new ArgumentException($"Method {injectionMember.Name}({injectionMember.Data.Signature()}) is ambiguous, it could be matched with more than one method on type {type?.Name}.");
				}
				methodInfo = declaredMethod;
			}
		}
		if (null == methodInfo)
		{
			throw new ArgumentException($"Injected method {injectionMember.Name}({injectionMember.Data.Signature()}) could not be matched with any public methods on type {type?.Name}.");
		}
		if (methodInfo.IsStatic)
		{
			throw new ArgumentException($"Static method {injectionMember.Name} on type '{methodInfo.DeclaringType.Name}' cannot be injected");
		}
		if (methodInfo.IsPrivate)
		{
			throw new InvalidOperationException($"Private method '{injectionMember.Name}' on type '{methodInfo.DeclaringType.Name}' cannot be injected");
		}
		if (methodInfo.IsFamily)
		{
			throw new InvalidOperationException($"Protected method '{injectionMember.Name}' on type '{methodInfo.DeclaringType.Name}' cannot be injected");
		}
		if (methodInfo.IsGenericMethodDefinition)
		{
			throw new ArgumentException($"Open generic method {injectionMember.Name} on type '{methodInfo.DeclaringType.Name}' cannot be injected");
		}
		ParameterInfo[] parameters = methodInfo.GetParameters();
		if (parameters.Any((ParameterInfo param) => param.IsOut))
		{
			throw new ArgumentException($"Method {injectionMember.Name} on type '{methodInfo.DeclaringType.Name}' cannot be injected. Methods with 'out' parameters are not injectable.");
		}
		if (parameters.Any((ParameterInfo param) => param.ParameterType.IsByRef))
		{
			throw new ArgumentException($"Method {injectionMember.Name} on type '{methodInfo.DeclaringType.Name}' cannot be injected. Methods with 'ref' parameters are not injectable.");
		}
		return methodInfo;
	};

	public static Func<Type, InjectionMember, FieldInfo> FieldSelector = (Type type, InjectionMember member) =>
	{
		FieldInfo fieldInfo = null;
		InjectionMember<FieldInfo, object> injectionMember = (InjectionMember<FieldInfo, object>)member;
		if (injectionMember.IsInitialized)
		{
			throw new InvalidOperationException("Sharing an InjectionField between registrations is not supported");
		}
		foreach (FieldInfo declaredField in type.GetDeclaredFields())
		{
			if (!(declaredField.Name != injectionMember.Name))
			{
				fieldInfo = declaredField;
				break;
			}
		}
		if (null == fieldInfo)
		{
			throw new ArgumentException($"Injected field '{injectionMember.Name}' could not be matched with any public field on type '{type?.Name}'.");
		}
		if (fieldInfo.IsStatic)
		{
			throw new InvalidOperationException($"Static field '{fieldInfo.Name}' on type '{type?.Name}' cannot be injected");
		}
		if (fieldInfo.IsInitOnly)
		{
			throw new InvalidOperationException($"Readonly field '{fieldInfo.Name}' on type '{type?.Name}' cannot be injected");
		}
		if (fieldInfo.IsPrivate)
		{
			throw new InvalidOperationException($"Private field '{fieldInfo.Name}' on type '{type?.Name}' cannot be injected");
		}
		if (fieldInfo.IsFamily)
		{
			throw new InvalidOperationException($"Protected field '{fieldInfo.Name}' on type '{type?.Name}' cannot be injected");
		}
		if (!injectionMember.Data.Matches(fieldInfo.FieldType))
		{
			throw new ArgumentException($"Injected data '{injectionMember.Data}' could not be matched with type of field '{fieldInfo.FieldType.Name}'.");
		}
		return fieldInfo;
	};

	public static Func<Type, InjectionMember, PropertyInfo> PropertySelector = (Type type, InjectionMember member) =>
	{
		PropertyInfo propertyInfo = null;
		InjectionMember<PropertyInfo, object> injectionMember = (InjectionMember<PropertyInfo, object>)member;
		if (injectionMember.IsInitialized)
		{
			throw new InvalidOperationException("Sharing an InjectionProperty between registrations is not supported");
		}
		foreach (PropertyInfo declaredProperty in type.GetDeclaredProperties())
		{
			if (!(declaredProperty.Name != injectionMember.Name))
			{
				propertyInfo = declaredProperty;
				break;
			}
		}
		if (null == propertyInfo)
		{
			throw new ArgumentException($"Injected property '{injectionMember.Name}' could not be matched with any property on type '{type?.Name}'.");
		}
		if (!propertyInfo.CanWrite)
		{
			throw new InvalidOperationException($"Readonly property '{propertyInfo.Name}' on type '{type?.Name}' cannot be injected");
		}
		if (propertyInfo.GetIndexParameters().Length != 0)
		{
			throw new InvalidOperationException($"Indexer '{propertyInfo.Name}' on type '{type?.Name}' cannot be injected");
		}
		MethodInfo setMethod = propertyInfo.GetSetMethod(nonPublic: true);
		if (setMethod.IsStatic)
		{
			throw new InvalidOperationException($"Static property '{propertyInfo.Name}' on type '{type?.Name}' cannot be injected");
		}
		if (setMethod.IsPrivate)
		{
			throw new InvalidOperationException($"Private property '{propertyInfo.Name}' on type '{type?.Name}' cannot be injected");
		}
		if (setMethod.IsFamily)
		{
			throw new InvalidOperationException($"Protected property '{propertyInfo.Name}' on type '{type?.Name}' cannot be injected");
		}
		if (!injectionMember.Data.Matches(propertyInfo.PropertyType))
		{
			throw new ArgumentException($"Injected data '{injectionMember.Data}' could not be matched with type of property '{propertyInfo.PropertyType.Name}'.");
		}
		return propertyInfo;
	};
}
