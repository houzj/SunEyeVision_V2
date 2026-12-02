using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;
using SunEyeVision.Framework.Container.Interception.Properties;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.InstanceInterceptors;

public class InterfaceInterceptorClassGenerator
{
	private static readonly AssemblyBuilder AssemblyBuilder;

	private readonly Type _typeToIntercept;

	private readonly IEnumerable<Type> _additionalInterfaces;

	private GenericParameterMapper _mainInterfaceMapper;

	private FieldBuilder _proxyInterceptionPipelineField;

	private FieldBuilder _targetField;

	private FieldBuilder _typeToProxyField;

	private TypeBuilder _typeBuilder;

	static InterfaceInterceptorClassGenerator()
	{
		byte[] keyPairArray;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			string arg = Assembly.GetExecutingAssembly().GetName().Name.ToString();
			typeof(InterfaceInterceptorClassGenerator).Assembly.GetManifestResourceStream($"{arg}.Interception.package.snk").CopyTo(memoryStream);
			keyPairArray = memoryStream.ToArray();
		}
		AssemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("Unity_ILEmit_InterfaceProxies")
		{
			KeyPair = new StrongNameKeyPair(keyPairArray)
		}, AssemblyBuilderAccess.Run);
	}

	public InterfaceInterceptorClassGenerator(Type typeToIntercept, IEnumerable<Type> additionalInterfaces)
	{
		Type[] additionalInterfaces2 = (additionalInterfaces as Type[]) ?? additionalInterfaces.ToArray();
		CheckAdditionalInterfaces(additionalInterfaces2);
		_typeToIntercept = typeToIntercept;
		_additionalInterfaces = additionalInterfaces2;
		CreateTypeBuilder();
	}

	private static void CheckAdditionalInterfaces(IEnumerable<Type> additionalInterfaces)
	{
		if (additionalInterfaces == null)
		{
			throw new ArgumentNullException("additionalInterfaces");
		}
		foreach (Type additionalInterface in additionalInterfaces)
		{
			if (additionalInterface == null)
			{
				throw new ArgumentException(Resources.ExceptionContainsNullElement, "additionalInterfaces");
			}
			if (!additionalInterface.IsInterface)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ExceptionTypeIsNotInterface, new object[1] { additionalInterface.Name }), "additionalInterfaces");
			}
			if (additionalInterface.IsGenericTypeDefinition)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ExceptionTypeIsOpenGeneric, new object[1] { additionalInterface.Name }), "additionalInterfaces");
			}
		}
	}

	public Type CreateProxyType()
	{
		HashSet<Type> implementedInterfaces = new HashSet<Type>();
		int memberCount = new InterfaceImplementation(_typeBuilder, _typeToIntercept, _mainInterfaceMapper, _proxyInterceptionPipelineField, explicitImplementation: false, _targetField).Implement(implementedInterfaces, 0);
		foreach (Type additionalInterface in _additionalInterfaces)
		{
			memberCount = new InterfaceImplementation(_typeBuilder, additionalInterface, _proxyInterceptionPipelineField, explicitImplementation: true).Implement(implementedInterfaces, memberCount);
		}
		AddConstructor();
		return _typeBuilder.CreateTypeInfo().AsType();
	}

	private void AddConstructor()
	{
		Type[] parameterTypes = Sequence.Collect<Type>(_typeToIntercept, typeof(Type)).ToArray();
		ConstructorBuilder constructorBuilder = _typeBuilder.DefineConstructor(MethodAttributes.Public, CallingConventions.HasThis, parameterTypes);
		constructorBuilder.DefineParameter(1, ParameterAttributes.None, "target");
		constructorBuilder.DefineParameter(2, ParameterAttributes.None, "typeToProxy");
		ILGenerator iLGenerator = constructorBuilder.GetILGenerator();
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Call, ObjectMethods.Constructor);
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Newobj, InterceptionBehaviorPipelineMethods.Constructor);
		iLGenerator.Emit(OpCodes.Stfld, _proxyInterceptionPipelineField);
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Ldarg_1);
		iLGenerator.Emit(OpCodes.Stfld, _targetField);
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Ldarg_2);
		iLGenerator.Emit(OpCodes.Stfld, _typeToProxyField);
		iLGenerator.Emit(OpCodes.Ret);
	}

	private void CreateTypeBuilder()
	{
		TypeAttributes attr = TypeAttributes.Public;
		ModuleBuilder moduleBuilder = InterceptorClassGenerator.CreateModuleBuilder(AssemblyBuilder);
		_typeBuilder = moduleBuilder.DefineType(CreateTypeName(), attr);
		_mainInterfaceMapper = DefineGenericArguments();
		_proxyInterceptionPipelineField = InterceptingProxyImplementor.ImplementIInterceptingProxy(_typeBuilder);
		_targetField = _typeBuilder.DefineField("target", _typeToIntercept, FieldAttributes.Private);
		_typeToProxyField = _typeBuilder.DefineField("typeToProxy", typeof(Type), FieldAttributes.Private);
	}

	private string CreateTypeName()
	{
		return "DynamicModule.ns.Wrapped_" + _typeToIntercept.Name + "_" + Guid.NewGuid().ToString("N");
	}

	private GenericParameterMapper DefineGenericArguments()
	{
		if (!_typeToIntercept.IsGenericType)
		{
			return GenericParameterMapper.DefaultMapper;
		}
		Type[] genericArguments = _typeToIntercept.GetGenericArguments();
		GenericTypeParameterBuilder[] array = _typeBuilder.DefineGenericParameters(genericArguments.Select((Type t) => t.Name).ToArray());
		for (int num = 0; num < genericArguments.Length; num++)
		{
			array[num].SetGenericParameterAttributes(genericArguments[num].GenericParameterAttributes & ~GenericParameterAttributes.VarianceMask);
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
}
