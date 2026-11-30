using System;
using System.Collections;
using System.IO;
using System.Reflection;

namespace SunEyeVision.SourceCommon.GateWay.CommonLib;

public class ReflectionFuncHelper
{
	private static Hashtable typeTable = new Hashtable();

	private static Hashtable assemblyTable = new Hashtable();

	private static Assembly LoadAssembly(string asmFile, bool isSafe = true)
	{
		if (string.IsNullOrEmpty(asmFile))
		{
			return null;
		}
		if (assemblyTable.ContainsKey(asmFile))
		{
			return null;
		}
		Assembly assemblyByFullPathFile;
		try
		{
			assemblyByFullPathFile = GetAssemblyByFullPathFile(asmFile, isSafe);
		}
		catch
		{
			return null;
		}
		assemblyTable.Add(asmFile, assemblyByFullPathFile);
		Type[] types;
		try
		{
			types = assemblyByFullPathFile.GetTypes();
		}
		catch
		{
			return null;
		}
		Type[] array = types;
		foreach (Type type in array)
		{
			if (type.IsPublic && !typeTable.ContainsKey(type.FullName))
			{
				typeTable.Add(type.FullName, type);
			}
		}
		return assemblyByFullPathFile;
	}

	private static Assembly GetAssemblyByFullPathFile(string fullPathAsmFile, bool isSafe)
	{
		try
		{
			return isSafe ? Assembly.LoadFrom(fullPathAsmFile) : Assembly.UnsafeLoadFrom(fullPathAsmFile);
		}
		catch (IOException ex)
		{
			throw ex;
		}
		catch (Exception innerException)
		{
			throw new Exception("加载程序集异常！", innerException);
		}
	}

	private static object CreateInstance(string typeName, object[] args)
	{
		if (typeName == null || typeName == string.Empty)
		{
			throw new InvalidCastException("类型不能为空。");
		}
		Type type = (Type)typeTable[typeName];
		if (type == null)
		{
			throw new Exception("未知类型:" + typeName);
		}
		return CreateInstance(type, args);
	}

	public static object CreateInstance(Type type, object[] args)
	{
		try
		{
			return type.Assembly.CreateInstance(type.FullName, ignoreCase: true, BindingFlags.Default, null, args, null, null);
		}
		catch (Exception ex)
		{
			throw ex.InnerException;
		}
	}

	public static object ExecuteFunc(string dllPath, string className, string funcName, object[] funcParams)
	{
		LoadAssembly(dllPath);
		object obj = CreateInstance(className, null);
		return obj?.GetType().InvokeMember(funcName, BindingFlags.InvokeMethod, null, obj, funcParams);
	}
}
