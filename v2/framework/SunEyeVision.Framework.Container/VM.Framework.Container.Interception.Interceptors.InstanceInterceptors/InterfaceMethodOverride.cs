using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using SunEyeVision.Framework.Container.Interception.InterceptionBehaviors;
using SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;
using SunEyeVision.Framework.Container.Interception.Properties;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.InstanceInterceptors;

public class InterfaceMethodOverride
{
	private static readonly MethodInfo BuildAdditionalInterfaceNonImplementedExceptionMethod = StaticReflection.GetMethodInfo(() => BuildAdditionalInterfaceNonImplementedException());

	private const MethodAttributes ImplicitImplementationAttributes = MethodAttributes.Public | MethodAttributes.Final | MethodAttributes.Virtual | MethodAttributes.HideBySig | MethodAttributes.VtableLayoutMask;

	private const MethodAttributes ExplicitImplementationAttributes = MethodAttributes.Private | MethodAttributes.Final | MethodAttributes.Virtual | MethodAttributes.HideBySig | MethodAttributes.VtableLayoutMask;

	private readonly TypeBuilder _typeBuilder;

	private readonly MethodInfo _methodToOverride;

	private readonly ParameterInfo[] _methodParameters;

	private readonly FieldBuilder _proxyInterceptionPipelineField;

	private readonly bool _explicitImplementation;

	private readonly FieldBuilder _targetField;

	private readonly Type _targetInterface;

	private readonly GenericParameterMapper _targetInterfaceParameterMapper;

	private readonly int _overrideCount;

	private static readonly OpCode[] LoadArgsOpcodes = new OpCode[3]
	{
		OpCodes.Ldarg_1,
		OpCodes.Ldarg_2,
		OpCodes.Ldarg_3
	};

	private static readonly OpCode[] LoadConstOpCodes = new OpCode[9]
	{
		OpCodes.Ldc_I4_0,
		OpCodes.Ldc_I4_1,
		OpCodes.Ldc_I4_2,
		OpCodes.Ldc_I4_3,
		OpCodes.Ldc_I4_4,
		OpCodes.Ldc_I4_5,
		OpCodes.Ldc_I4_6,
		OpCodes.Ldc_I4_7,
		OpCodes.Ldc_I4_8
	};

	private bool MethodHasReturnValue => _methodToOverride.ReturnType != typeof(void);

	internal InterfaceMethodOverride(TypeBuilder typeBuilder, FieldBuilder proxyInterceptionPipelineField, FieldBuilder targetField, MethodInfo methodToOverride, Type targetInterface, GenericParameterMapper targetInterfaceParameterMapper, bool explicitImplementation, int overrideCount)
	{
		_typeBuilder = typeBuilder;
		_proxyInterceptionPipelineField = proxyInterceptionPipelineField;
		_explicitImplementation = explicitImplementation;
		_targetField = targetField;
		_methodToOverride = methodToOverride;
		_targetInterface = targetInterface;
		_targetInterfaceParameterMapper = targetInterfaceParameterMapper;
		_methodParameters = methodToOverride.GetParameters();
		_overrideCount = overrideCount;
	}

	internal MethodBuilder AddMethod()
	{
		MethodBuilder delegateMethod = CreateDelegateImplementation();
		return CreateMethodOverride(delegateMethod);
	}

	private string CreateMethodName(string purpose)
	{
		return "<" + _methodToOverride.Name + "_" + purpose + ">__" + _overrideCount.ToString(CultureInfo.InvariantCulture);
	}

	private static void EmitLoadArgument(ILGenerator il, int argumentNumber)
	{
		if (argumentNumber < LoadArgsOpcodes.Length)
		{
			il.Emit(LoadArgsOpcodes[argumentNumber]);
		}
		else
		{
			il.Emit(OpCodes.Ldarg, argumentNumber + 1);
		}
	}

	private static void EmitLoadConstant(ILGenerator il, int i)
	{
		if (i < LoadConstOpCodes.Length)
		{
			il.Emit(LoadConstOpCodes[i]);
		}
		else
		{
			il.Emit(OpCodes.Ldc_I4, i);
		}
	}

	private static void EmitBox(ILGenerator il, Type typeOnStack)
	{
		if (typeOnStack.IsValueType || typeOnStack.IsGenericParameter)
		{
			il.Emit(OpCodes.Box, typeOnStack);
		}
	}

	private static void EmitUnboxOrCast(ILGenerator il, Type targetType)
	{
		if (targetType.IsValueType || targetType.IsGenericParameter)
		{
			il.Emit(OpCodes.Unbox_Any, targetType);
		}
		else
		{
			il.Emit(OpCodes.Castclass, targetType);
		}
	}

	private MethodBuilder CreateDelegateImplementation()
	{
		string name = CreateMethodName("DelegateImplementation");
		MethodBuilder methodBuilder = _typeBuilder.DefineMethod(name, MethodAttributes.Private | MethodAttributes.HideBySig);
		List<LocalBuilder> list = new List<LocalBuilder>();
		MethodOverrideParameterMapper methodOverrideParameterMapper = new MethodOverrideParameterMapper(_methodToOverride);
		methodOverrideParameterMapper.SetupParameters(methodBuilder, _targetInterfaceParameterMapper);
		methodBuilder.SetReturnType(typeof(IMethodReturn));
		methodBuilder.SetParameters(typeof(IMethodInvocation), typeof(GetNextInterceptionBehaviorDelegate));
		methodBuilder.DefineParameter(1, ParameterAttributes.None, "inputs");
		methodBuilder.DefineParameter(2, ParameterAttributes.None, "getNext");
		methodBuilder.SetCustomAttribute(new CustomAttributeBuilder(CompilerGeneratedAttributeMethods.CompilerGeneratedAttribute, new object[0]));
		ILGenerator iLGenerator = methodBuilder.GetILGenerator();
		if (_targetField != null)
		{
			Label loc = iLGenerator.DefineLabel();
			LocalBuilder local = iLGenerator.DeclareLocal(typeof(Exception));
			LocalBuilder local2 = null;
			LocalBuilder local3 = null;
			if (MethodHasReturnValue)
			{
				local2 = iLGenerator.DeclareLocal(methodOverrideParameterMapper.GetReturnType());
			}
			LocalBuilder local4 = iLGenerator.DeclareLocal(typeof(IMethodReturn));
			iLGenerator.BeginExceptionBlock();
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Ldfld, _targetField);
			if (_methodParameters.Length != 0)
			{
				local3 = iLGenerator.DeclareLocal(typeof(IParameterCollection));
				iLGenerator.Emit(OpCodes.Ldarg_1);
				iLGenerator.EmitCall(OpCodes.Callvirt, IMethodInvocationMethods.GetArguments, null);
				iLGenerator.Emit(OpCodes.Stloc, local3);
				for (int i = 0; i < _methodParameters.Length; i++)
				{
					iLGenerator.Emit(OpCodes.Ldloc, local3);
					EmitLoadConstant(iLGenerator, i);
					iLGenerator.EmitCall(OpCodes.Callvirt, IListMethods.GetItem, null);
					Type parameterType = methodOverrideParameterMapper.GetParameterType(_methodParameters[i].ParameterType);
					if (parameterType.IsByRef)
					{
						Type elementType = parameterType.GetElementType();
						LocalBuilder localBuilder = iLGenerator.DeclareLocal(elementType);
						list.Add(localBuilder);
						EmitUnboxOrCast(iLGenerator, elementType);
						iLGenerator.Emit(OpCodes.Stloc, localBuilder);
						iLGenerator.Emit(OpCodes.Ldloca, localBuilder);
					}
					else
					{
						EmitUnboxOrCast(iLGenerator, parameterType);
					}
				}
			}
			MethodInfo methodInfo = _methodToOverride;
			if (methodInfo.IsGenericMethod)
			{
				methodInfo = _methodToOverride.MakeGenericMethod(methodOverrideParameterMapper.GenericMethodParameters);
			}
			iLGenerator.Emit(OpCodes.Callvirt, methodInfo);
			if (MethodHasReturnValue)
			{
				iLGenerator.Emit(OpCodes.Stloc, local2);
			}
			iLGenerator.Emit(OpCodes.Ldarg_1);
			if (MethodHasReturnValue)
			{
				iLGenerator.Emit(OpCodes.Ldloc, local2);
				EmitBox(iLGenerator, methodOverrideParameterMapper.GetReturnType());
			}
			else
			{
				iLGenerator.Emit(OpCodes.Ldnull);
			}
			EmitLoadConstant(iLGenerator, _methodParameters.Length);
			iLGenerator.Emit(OpCodes.Newarr, typeof(object));
			if (_methodParameters.Length != 0)
			{
				LocalBuilder local5 = iLGenerator.DeclareLocal(typeof(object[]));
				iLGenerator.Emit(OpCodes.Stloc, local5);
				int num = 0;
				for (int j = 0; j < _methodParameters.Length; j++)
				{
					iLGenerator.Emit(OpCodes.Ldloc, local5);
					EmitLoadConstant(iLGenerator, j);
					Type parameterType2 = methodOverrideParameterMapper.GetParameterType(_methodParameters[j].ParameterType);
					if (parameterType2.IsByRef)
					{
						parameterType2 = parameterType2.GetElementType();
						iLGenerator.Emit(OpCodes.Ldloc, list[num++]);
						EmitBox(iLGenerator, parameterType2);
					}
					else
					{
						iLGenerator.Emit(OpCodes.Ldloc, local3);
						EmitLoadConstant(iLGenerator, j);
						iLGenerator.Emit(OpCodes.Callvirt, IListMethods.GetItem);
					}
					iLGenerator.Emit(OpCodes.Stelem_Ref);
				}
				iLGenerator.Emit(OpCodes.Ldloc, local5);
			}
			iLGenerator.Emit(OpCodes.Callvirt, IMethodInvocationMethods.CreateReturn);
			iLGenerator.Emit(OpCodes.Stloc, local4);
			iLGenerator.BeginCatchBlock(typeof(Exception));
			iLGenerator.Emit(OpCodes.Stloc, local);
			iLGenerator.Emit(OpCodes.Ldarg_1);
			iLGenerator.Emit(OpCodes.Ldloc, local);
			iLGenerator.EmitCall(OpCodes.Callvirt, IMethodInvocationMethods.CreateExceptionMethodReturn, null);
			iLGenerator.Emit(OpCodes.Stloc, local4);
			iLGenerator.EndExceptionBlock();
			iLGenerator.MarkLabel(loc);
			iLGenerator.Emit(OpCodes.Ldloc, local4);
			iLGenerator.Emit(OpCodes.Ret);
		}
		else
		{
			iLGenerator.Emit(OpCodes.Ldarg_1);
			iLGenerator.EmitCall(OpCodes.Call, BuildAdditionalInterfaceNonImplementedExceptionMethod, null);
			iLGenerator.EmitCall(OpCodes.Callvirt, IMethodInvocationMethods.CreateExceptionMethodReturn, null);
			iLGenerator.Emit(OpCodes.Ret);
		}
		return methodBuilder;
	}

	private MethodBuilder CreateMethodOverride(MethodBuilder delegateMethod)
	{
		string name = (_explicitImplementation ? (_methodToOverride.DeclaringType.Name + "." + _methodToOverride.Name) : _methodToOverride.Name);
		MethodBuilder methodBuilder = _typeBuilder.DefineMethod(name, _explicitImplementation ? (MethodAttributes.Private | MethodAttributes.Final | MethodAttributes.Virtual | MethodAttributes.HideBySig | MethodAttributes.VtableLayoutMask) : (MethodAttributes.Public | MethodAttributes.Final | MethodAttributes.Virtual | MethodAttributes.HideBySig | MethodAttributes.VtableLayoutMask));
		MethodOverrideParameterMapper paramMapper = new MethodOverrideParameterMapper(_methodToOverride);
		paramMapper.SetupParameters(methodBuilder, _targetInterfaceParameterMapper);
		methodBuilder.SetReturnType(paramMapper.GetReturnType());
		methodBuilder.SetParameters(_methodParameters.Select((ParameterInfo pi) => paramMapper.GetParameterType(pi.ParameterType)).ToArray());
		if (_explicitImplementation)
		{
			_typeBuilder.DefineMethodOverride(methodBuilder, _methodToOverride);
		}
		int num = 1;
		ParameterInfo[] methodParameters = _methodParameters;
		foreach (ParameterInfo parameterInfo in methodParameters)
		{
			methodBuilder.DefineParameter(num++, parameterInfo.Attributes, parameterInfo.Name);
		}
		ILGenerator iLGenerator = methodBuilder.GetILGenerator();
		LocalBuilder local = iLGenerator.DeclareLocal(typeof(IMethodReturn));
		LocalBuilder local2 = iLGenerator.DeclareLocal(typeof(Exception));
		LocalBuilder local3 = iLGenerator.DeclareLocal(typeof(object[]));
		LocalBuilder local4 = iLGenerator.DeclareLocal(typeof(VirtualMethodInvocation));
		iLGenerator.Emit(OpCodes.Ldarg_0);
		if (_targetField != null)
		{
			iLGenerator.Emit(OpCodes.Ldfld, _targetField);
		}
		iLGenerator.Emit(OpCodes.Ldtoken, _methodToOverride.IsGenericMethodDefinition ? _methodToOverride.MakeGenericMethod(paramMapper.GenericMethodParameters) : _methodToOverride);
		if (_methodToOverride.DeclaringType.IsGenericType)
		{
			iLGenerator.Emit(OpCodes.Ldtoken, _targetInterface);
			iLGenerator.Emit(OpCodes.Call, MethodBaseMethods.GetMethodForGenericFromHandle);
		}
		else
		{
			iLGenerator.Emit(OpCodes.Call, MethodBaseMethods.GetMethodFromHandle);
		}
		EmitLoadConstant(iLGenerator, _methodParameters.Length);
		iLGenerator.Emit(OpCodes.Newarr, typeof(object));
		if (_methodParameters.Length != 0)
		{
			iLGenerator.Emit(OpCodes.Stloc, local3);
			for (int num3 = 0; num3 < _methodParameters.Length; num3++)
			{
				iLGenerator.Emit(OpCodes.Ldloc, local3);
				EmitLoadConstant(iLGenerator, num3);
				EmitLoadArgument(iLGenerator, num3);
				Type type = paramMapper.GetParameterType(_methodParameters[num3].ParameterType);
				if (type.IsByRef)
				{
					type = paramMapper.GetElementType(_methodParameters[num3].ParameterType);
					iLGenerator.Emit(OpCodes.Ldobj, type);
				}
				EmitBox(iLGenerator, type);
				iLGenerator.Emit(OpCodes.Stelem_Ref);
			}
			iLGenerator.Emit(OpCodes.Ldloc, local3);
		}
		iLGenerator.Emit(OpCodes.Newobj, VirtualMethodInvocationMethods.VirtualMethodInvocation);
		iLGenerator.Emit(OpCodes.Stloc, local4);
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Ldfld, _proxyInterceptionPipelineField);
		iLGenerator.Emit(OpCodes.Ldloc, local4);
		iLGenerator.Emit(OpCodes.Ldarg_0);
		MethodInfo methodInfo = delegateMethod;
		if (methodInfo.IsGenericMethod)
		{
			methodInfo = delegateMethod.MakeGenericMethod(paramMapper.GenericMethodParameters);
		}
		iLGenerator.Emit(OpCodes.Ldftn, methodInfo);
		iLGenerator.Emit(OpCodes.Newobj, InvokeInterceptionBehaviorDelegateMethods.InvokeInterceptionBehaviorDelegate);
		iLGenerator.Emit(OpCodes.Call, InterceptionBehaviorPipelineMethods.Invoke);
		iLGenerator.Emit(OpCodes.Stloc, local);
		Label label = iLGenerator.DefineLabel();
		iLGenerator.Emit(OpCodes.Ldloc, local);
		iLGenerator.EmitCall(OpCodes.Callvirt, IMethodReturnMethods.GetException, null);
		iLGenerator.Emit(OpCodes.Stloc, local2);
		iLGenerator.Emit(OpCodes.Ldloc, local2);
		iLGenerator.Emit(OpCodes.Ldnull);
		iLGenerator.Emit(OpCodes.Ceq);
		iLGenerator.Emit(OpCodes.Brtrue_S, label);
		iLGenerator.Emit(OpCodes.Ldloc, local2);
		if (ReflectionHelper.ExceptionDispatchInfoCaptureMethod != null && ReflectionHelper.ExceptionDispatchInfoThrowMethod != null)
		{
			iLGenerator.EmitCall(OpCodes.Call, ReflectionHelper.ExceptionDispatchInfoCaptureMethod, null);
			iLGenerator.EmitCall(OpCodes.Callvirt, ReflectionHelper.ExceptionDispatchInfoThrowMethod, null);
		}
		else
		{
			iLGenerator.Emit(OpCodes.Throw);
		}
		iLGenerator.MarkLabel(label);
		if (_methodParameters.Length != 0)
		{
			int num4 = 0;
			for (num = 0; num < _methodParameters.Length; num++)
			{
				ParameterInfo parameterInfo2 = _methodParameters[num];
				if (parameterInfo2.ParameterType.IsByRef)
				{
					EmitLoadArgument(iLGenerator, num);
					iLGenerator.Emit(OpCodes.Ldloc, local);
					iLGenerator.Emit(OpCodes.Callvirt, IMethodReturnMethods.GetOutputs);
					EmitLoadConstant(iLGenerator, num4++);
					iLGenerator.Emit(OpCodes.Callvirt, IListMethods.GetItem);
					EmitUnboxOrCast(iLGenerator, paramMapper.GetElementType(parameterInfo2.ParameterType));
					iLGenerator.Emit(OpCodes.Stobj, paramMapper.GetElementType(parameterInfo2.ParameterType));
				}
			}
		}
		if (MethodHasReturnValue)
		{
			iLGenerator.Emit(OpCodes.Ldloc, local);
			iLGenerator.EmitCall(OpCodes.Callvirt, IMethodReturnMethods.GetReturnValue, null);
			EmitUnboxOrCast(iLGenerator, paramMapper.GetReturnType());
		}
		iLGenerator.Emit(OpCodes.Ret);
		return methodBuilder;
	}

	public static Exception BuildAdditionalInterfaceNonImplementedException()
	{
		return new NotImplementedException(Resources.ExceptionAdditionalInterfaceNotImplemented);
	}
}
