using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using SunEyeVision.Framework.Container.Interception.InterceptionBehaviors;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;
using SunEyeVision.Framework.Container.Interception.Properties;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;

public class MethodOverride
{
	private static readonly MethodInfo BuildAbstractMethodInvokedExceptionMethod = StaticReflection.GetMethodInfo(() => BuildAbstractMethodInvokedException());

	private readonly TypeBuilder _typeBuilder;

	private readonly MethodInfo _methodToOverride;

	private readonly ParameterInfo[] _methodParameters;

	private readonly FieldBuilder _proxyInterceptionPipelineField;

	private readonly Type _targetType;

	private readonly GenericParameterMapper _targetTypeParameterMapper;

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

	private Type ReturnType => _methodToOverride.ReturnType;

	private IEnumerable<int> OutputParameterIndices
	{
		get
		{
			int i = 0;
			while (i < _methodParameters.Length)
			{
				if (_methodParameters[i].ParameterType.IsByRef)
				{
					yield return i;
				}
				int num = i + 1;
				i = num;
			}
		}
	}

	internal MethodOverride(TypeBuilder typeBuilder, FieldBuilder proxyInterceptionPipelineField, MethodInfo methodToOverride, Type targetType, GenericParameterMapper targetTypeParameterMapper, int overrideCount)
	{
		_typeBuilder = typeBuilder;
		_proxyInterceptionPipelineField = proxyInterceptionPipelineField;
		_methodToOverride = methodToOverride;
		_methodParameters = methodToOverride.GetParameters();
		_targetType = targetType;
		Type declaringType = methodToOverride.DeclaringType;
		_targetTypeParameterMapper = ((declaringType.IsGenericType && declaringType != methodToOverride.ReflectedType) ? new GenericParameterMapper(declaringType, targetTypeParameterMapper) : targetTypeParameterMapper);
		_overrideCount = overrideCount;
	}

	internal static bool MethodCanBeIntercepted(MethodInfo method)
	{
		if (method != null && (method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly) && method.IsVirtual && !method.IsFinal)
		{
			return method.DeclaringType != typeof(object);
		}
		return false;
	}

	internal MethodBuilder AddMethod()
	{
		MethodBuilder delegateMethod = CreateDelegateImplementation(_methodToOverride);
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

	private static void EmitUnboxOrCast(ILGenerator il, Type typeOnStack)
	{
		if (typeOnStack.IsValueType || typeOnStack.IsGenericParameter)
		{
			il.Emit(OpCodes.Unbox_Any, typeOnStack);
		}
		else
		{
			il.Emit(OpCodes.Castclass, typeOnStack);
		}
	}

	private MethodBuilder CreateDelegateImplementation(MethodInfo callBaseMethod)
	{
		string name = CreateMethodName("DelegateImplementation");
		MethodBuilder methodBuilder = _typeBuilder.DefineMethod(name, MethodAttributes.Private | MethodAttributes.HideBySig);
		List<LocalBuilder> list = new List<LocalBuilder>();
		MethodOverrideParameterMapper methodOverrideParameterMapper = new MethodOverrideParameterMapper(_methodToOverride);
		methodOverrideParameterMapper.SetupParameters(methodBuilder, _targetTypeParameterMapper);
		methodBuilder.SetReturnType(typeof(IMethodReturn));
		methodBuilder.SetParameters(typeof(IMethodInvocation), typeof(GetNextInterceptionBehaviorDelegate));
		methodBuilder.DefineParameter(1, ParameterAttributes.None, "inputs");
		methodBuilder.DefineParameter(2, ParameterAttributes.None, "getNext");
		methodBuilder.SetCustomAttribute(new CustomAttributeBuilder(CompilerGeneratedAttributeMethods.CompilerGeneratedAttribute, new object[0]));
		ILGenerator iLGenerator = methodBuilder.GetILGenerator();
		if (!_methodToOverride.IsAbstract)
		{
			Label loc = iLGenerator.DefineLabel();
			LocalBuilder local = iLGenerator.DeclareLocal(typeof(Exception));
			LocalBuilder local2 = null;
			LocalBuilder local3 = null;
			if (MethodHasReturnValue)
			{
				local2 = iLGenerator.DeclareLocal(methodOverrideParameterMapper.GetParameterType(_methodToOverride.ReturnType));
			}
			LocalBuilder local4 = iLGenerator.DeclareLocal(typeof(IMethodReturn));
			iLGenerator.BeginExceptionBlock();
			iLGenerator.Emit(OpCodes.Ldarg_0);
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
					if (_methodParameters[i].ParameterType.IsByRef)
					{
						Type elementType = methodOverrideParameterMapper.GetElementType(_methodParameters[i].ParameterType);
						LocalBuilder localBuilder = iLGenerator.DeclareLocal(elementType);
						list.Add(localBuilder);
						EmitUnboxOrCast(iLGenerator, elementType);
						iLGenerator.Emit(OpCodes.Stloc, localBuilder);
						iLGenerator.Emit(OpCodes.Ldloca, localBuilder);
					}
					else
					{
						EmitUnboxOrCast(iLGenerator, methodOverrideParameterMapper.GetParameterType(_methodParameters[i].ParameterType));
					}
				}
			}
			MethodInfo methodInfo = callBaseMethod;
			if (methodInfo.IsGenericMethod)
			{
				methodInfo = callBaseMethod.MakeGenericMethod(methodOverrideParameterMapper.GenericMethodParameters);
			}
			iLGenerator.Emit(OpCodes.Call, methodInfo);
			if (MethodHasReturnValue)
			{
				iLGenerator.Emit(OpCodes.Stloc, local2);
			}
			iLGenerator.Emit(OpCodes.Ldarg_1);
			if (MethodHasReturnValue)
			{
				iLGenerator.Emit(OpCodes.Ldloc, local2);
				if (ReturnType.IsValueType || ReturnType.IsGenericParameter)
				{
					iLGenerator.Emit(OpCodes.Box, methodOverrideParameterMapper.GetReturnType());
				}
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
					if (_methodParameters[j].ParameterType.IsByRef)
					{
						iLGenerator.Emit(OpCodes.Ldloc, list[num]);
						EmitBox(iLGenerator, list[num].LocalType);
						num++;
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
			iLGenerator.EmitCall(OpCodes.Call, BuildAbstractMethodInvokedExceptionMethod, null);
			iLGenerator.EmitCall(OpCodes.Callvirt, IMethodInvocationMethods.CreateExceptionMethodReturn, null);
			iLGenerator.Emit(OpCodes.Ret);
		}
		return methodBuilder;
	}

	private MethodBuilder CreateMethodOverride(MethodBuilder delegateMethod)
	{
		MethodAttributes attributes = _methodToOverride.Attributes & ~MethodAttributes.VtableLayoutMask & ~MethodAttributes.Abstract;
		MethodBuilder methodBuilder = _typeBuilder.DefineMethod(_methodToOverride.Name, attributes);
		MethodOverrideParameterMapper paramMapper = new MethodOverrideParameterMapper(_methodToOverride);
		paramMapper.SetupParameters(methodBuilder, _targetTypeParameterMapper);
		methodBuilder.SetReturnType(paramMapper.GetParameterType(_methodToOverride.ReturnType));
		methodBuilder.SetParameters(_methodParameters.Select((ParameterInfo pi) => paramMapper.GetParameterType(pi.ParameterType)).ToArray());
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
		iLGenerator.Emit(OpCodes.Ldtoken, _methodToOverride.IsGenericMethodDefinition ? _methodToOverride.MakeGenericMethod(paramMapper.GenericMethodParameters) : _methodToOverride);
		if (_methodToOverride.DeclaringType.IsGenericType)
		{
			iLGenerator.Emit(OpCodes.Ldtoken, _targetType);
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
				if (_methodParameters[num3].ParameterType.IsValueType || _methodParameters[num3].ParameterType.IsGenericParameter)
				{
					iLGenerator.Emit(OpCodes.Box, paramMapper.GetParameterType(_methodParameters[num3].ParameterType));
				}
				else if (_methodParameters[num3].ParameterType.IsByRef)
				{
					Type elementType = paramMapper.GetElementType(_methodParameters[num3].ParameterType);
					iLGenerator.Emit(OpCodes.Ldobj, elementType);
					if (elementType.IsValueType || elementType.IsGenericParameter)
					{
						iLGenerator.Emit(OpCodes.Box, elementType);
					}
				}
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
		MethodInfo meth = delegateMethod;
		if (delegateMethod.IsGenericMethod)
		{
			meth = delegateMethod.MakeGenericMethod(paramMapper.GenericMethodParameters);
		}
		iLGenerator.Emit(OpCodes.Ldftn, meth);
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
		if (MethodHasReturnValue)
		{
			iLGenerator.Emit(OpCodes.Ldloc, local);
			iLGenerator.EmitCall(OpCodes.Callvirt, IMethodReturnMethods.GetReturnValue, null);
			if (ReturnType.IsValueType || ReturnType.IsGenericParameter)
			{
				iLGenerator.Emit(OpCodes.Unbox_Any, paramMapper.GetReturnType());
			}
			else
			{
				iLGenerator.Emit(OpCodes.Castclass, paramMapper.GetReturnType());
			}
		}
		if (_methodParameters.Length != 0)
		{
			int num4 = 0;
			foreach (int outputParameterIndex in OutputParameterIndices)
			{
				Type elementType2 = paramMapper.GetElementType(_methodParameters[outputParameterIndex].ParameterType);
				EmitLoadArgument(iLGenerator, outputParameterIndex);
				iLGenerator.Emit(OpCodes.Ldloc, local);
				iLGenerator.Emit(OpCodes.Callvirt, IMethodReturnMethods.GetOutputs);
				EmitLoadConstant(iLGenerator, num4);
				iLGenerator.Emit(OpCodes.Callvirt, IListMethods.GetItem);
				EmitUnboxOrCast(iLGenerator, elementType2);
				iLGenerator.Emit(OpCodes.Stobj, elementType2);
				num4++;
			}
		}
		iLGenerator.Emit(OpCodes.Ret);
		return methodBuilder;
	}

	public static Exception BuildAbstractMethodInvokedException()
	{
		return new NotImplementedException(Resources.ExceptionAbstractMethodNotImplemented);
	}
}
