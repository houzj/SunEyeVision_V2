using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

namespace SunEyeVision.SourceCommon.UtilSpace;

public class ActivatorWrap
{
	private static string strAppDir;

	private static string LibConfigFile;

	private static Hashtable typeTable;

	private static Hashtable assemblyTable;

	public static bool IgnoreUnknown;

	private static readonly string _registrykeyPathName;

	public static Hashtable TypeTable => typeTable;

	public static Hashtable AssemblyTable => assemblyTable;

	/// <summary>
	/// 外部清单（<c>myLibs\Librarys.Config</c> 或注册表 AssemblyFoldersEx\VisionMaster）加载失败时的原因。
	/// 原厂实现直接抛出，会让 XML 解析在未安装原厂的机器上完全不可用；本方程序集按职责改名后类型由
	/// <see cref="RegisterAssembly"/> 显式登记，因此外部清单缺失不再致命，原因留在这里供排查。
	/// </summary>
	public static string InitializationError { get; private set; }

	static ActivatorWrap()
	{
		strAppDir = Application.StartupPath;
		LibConfigFile = Application.StartupPath + "\\myLibs\\Librarys.Config";
		typeTable = new Hashtable();
		assemblyTable = new Hashtable();
		IgnoreUnknown = false;
		_registrykeyPathName = "SOFTWARE\\WOW6432Node\\Microsoft\\.NETFramework\\v4.0.30319\\AssemblyFoldersEx\\VisionMaster";
		ConvertDLLPath();
		try
		{
			lock (typeTable)
			{
				LoadAssembly();
			}
		}
		catch (Exception ex)
		{
			InitializationError = ex.Message;
		}
	}

	/// <summary>
	/// 把本方程序集里的节点类型登记进类型表。XML 节点名按“<c>defaultNameSpace + "." + 节点名</c>”查表，
	/// 而原厂清单只列原厂程序集，本方程序集按职责改名后必须显式登记，否则节点会被静默跳过。
	/// </summary>
	public static void RegisterAssembly(Assembly assembly)
	{
		if (assembly == null)
		{
			throw new ArgumentNullException(nameof(assembly));
		}
		lock (typeTable)
		{
			foreach (Type type in assembly.GetTypes())
			{
				RegisterTypeCore(type);
			}
		}
	}

	/// <summary>登记单个节点类型；已存在同名键时保留已有项。</summary>
	public static void RegisterType(Type type)
	{
		lock (typeTable)
		{
			RegisterTypeCore(type);
		}
	}

	private static void RegisterTypeCore(Type type)
	{
		if (type == null || type.FullName == null || type.IsAbstract)
		{
			return;
		}
		if (!type.IsPublic && !type.IsNestedPublic)
		{
			return;
		}
		if (!typeTable.ContainsKey(type.FullName))
		{
			typeTable.Add(type.FullName, type);
		}
	}

	public static object CreateInstance(string typeName)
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
		return CreateInstance(type);
	}

	public static object CreateInstance(Type type)
	{
		MethodInfo method = type.GetMethod("GetInstance", BindingFlags.Static | BindingFlags.Public);
		if (method == null)
		{
			return type.Assembly.CreateInstance(type.FullName);
		}
		return method.Invoke(null, null);
	}

	public static object CreateInstance(string typeName, object[] args)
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
		if (type == null)
		{
			throw new ArgumentNullException(nameof(type), "无法实例化：目标类型为空（程序集中没有匹配的类型）。");
		}
		object result;
		try
		{
			result = type.Assembly.CreateInstance(type.FullName, ignoreCase: true, BindingFlags.Default, null, args, null, null);
		}
		catch (Exception ex)
		{
			// 原厂此处 throw ex.InnerException；InnerException 为 null 时会抛 NRE，丢掉真实原因。
			throw new InvalidOperationException($"实例化类型 {type.FullName} 失败：{ex.InnerException?.Message ?? ex.Message}", ex.InnerException ?? ex);
		}
		if (result == null)
		{
			throw new InvalidOperationException($"实例化类型 {type.FullName} 失败：没有匹配参数个数 {args?.Length ?? 0} 的构造函数。");
		}
		return result;
	}

	public static Assembly GetAssemblyByFile(string asmFile)
	{
		if (assemblyTable.ContainsKey(asmFile))
		{
			return (Assembly)assemblyTable[asmFile];
		}
		throw new Exception("找不到程序集:" + asmFile);
	}

	public static Assembly GetAssemblyByFileName(string asmFile)
	{
		if (assemblyTable.ContainsKey(asmFile))
		{
			return (Assembly)assemblyTable[asmFile];
		}
		return null;
	}

	public static object CloneObject(object instance)
	{
		object obj = null;
		try
		{
			string fullName = instance.GetType().FullName;
			obj = CreateInstance(fullName);
			string empty = string.Empty;
			object obj2 = null;
			FieldInfo fieldInfo = null;
			FieldInfo[] fields = instance.GetType().GetFields();
			FieldInfo[] array = fields;
			foreach (FieldInfo fieldInfo2 in array)
			{
				empty = fieldInfo2.Name;
				obj2 = fieldInfo2.GetValue(instance);
				fieldInfo = obj.GetType().GetField(empty);
				fieldInfo.SetValue(obj, obj2);
			}
		}
		catch (Exception ex)
		{
			throw new Exception(string.Concat("克隆对象出错:", instance, ":", ex.Message));
		}
		return obj;
	}

	public static void SetFieldValue(object instance, string fieldName, object fieldValue)
	{
		FieldInfo[] fields = instance.GetType().GetFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (fieldInfo.Name.ToLower() == fieldName.ToLower())
			{
				try
				{
					fieldValue = ChangeType(fieldInfo, fieldValue);
					fieldInfo.SetValue(instance, fieldValue);
					break;
				}
				catch (Exception ex)
				{
					throw new Exception(ex.Message);
				}
			}
		}
	}

	public static object ChangeType(FieldInfo field, object fieldValue)
	{
		string typeName = field.FieldType.Name.ToLower();
		return ChangeType(typeName, fieldValue);
	}

	public static object ChangeType(Type type, object fieldValue)
	{
		string typeName = type.Name.ToLower();
		return ChangeType(typeName, fieldValue);
	}

	public static object ChangeType(PropertyInfo prop, object fieldValue)
	{
		string typeName = prop.PropertyType.Name.ToLower();
		return ChangeType(typeName, fieldValue);
	}

	public static object ChangeType(string typeName, object fieldValue)
	{
		if (fieldValue == null)
		{
			return null;
		}
		if (typeName == "bool")
		{
			typeName = "boolean";
		}
		if (typeName == "short")
		{
			typeName = "int16";
		}
		if (typeName == "int")
		{
			typeName = "int32";
		}
		if (typeName == "long")
		{
			typeName = "int64";
		}
		if (typeName == "ushort")
		{
			typeName = "uint16";
		}
		if (typeName == "uint")
		{
			typeName = "uint32";
		}
		if (typeName == "ulong")
		{
			typeName = "uint64";
		}
		switch (typeName)
		{
		case "string":
			return Convert.ToString(fieldValue);
		case "byte":
			return Convert.ToByte(fieldValue);
		case "boolean":
			if (fieldValue is string)
			{
				return bool.Parse(fieldValue.ToString());
			}
			if (fieldValue is bool)
			{
				return fieldValue;
			}
			throw new NotSupportedException(typeName + " 不支持类型转换！");
		case "int16":
			return Convert.ToInt16(fieldValue);
		case "int32":
			return Convert.ToInt32(fieldValue);
		case "int64":
			return Convert.ToInt64(fieldValue);
		case "float":
			return Convert.ToSingle(fieldValue);
		default:
			throw new NotSupportedException(typeName + " 不支持该类型转换！");
		}
	}

	public static bool IsValueType(object ob)
	{
		if (ob is Type)
		{
			Type type = (Type)ob;
			return type.IsValueType;
		}
		if (ob is FieldInfo)
		{
			Type type = (ob as FieldInfo).FieldType;
			if (type == typeof(string))
			{
				return true;
			}
			return type.IsValueType;
		}
		if (ob is PropertyInfo)
		{
			Type type = (ob as PropertyInfo).PropertyType;
			return type.IsValueType;
		}
		if (ob.GetType() == typeof(string))
		{
			return true;
		}
		return ob.GetType().IsValueType;
	}

	public static Type[] GetChildTypes(Type baseType)
	{
		ArrayList arrayList = new ArrayList();
		foreach (Type value in typeTable.Values)
		{
			if (IsNestedBaseType(value, baseType))
			{
				arrayList.Add(value);
			}
		}
		Type[] array = new Type[arrayList.Count];
		arrayList.CopyTo(array, 0);
		return array;
	}

	public static string[] GetChildTypeNames(Assembly ass, Type baseType)
	{
		Type[] childTypes = GetChildTypes(ass, baseType);
		string[] array = new string[childTypes.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = childTypes[i].FullName;
		}
		return array;
	}

	public static Type[] GetChildTypes(Assembly ass, Type baseType)
	{
		Type[] types = ass.GetTypes();
		ArrayList arrayList = new ArrayList();
		Type[] array = types;
		foreach (Type type in array)
		{
			if (IsNestedBaseType(type, baseType))
			{
				arrayList.Add(type);
			}
		}
		Type[] array2 = new Type[arrayList.Count];
		arrayList.CopyTo(array2, 0);
		return array2;
	}

	public static bool IsNestedBaseType(Type type, Type baseType)
	{
		if (type != null && baseType != null && type.BaseType != null)
		{
			if (baseType.IsInterface)
			{
				Type type2 = null;
				type2 = type.GetInterface(baseType.Name);
				if (type2 != null)
				{
					return true;
				}
				return IsNestedBaseType(type.BaseType, baseType);
			}
			if (type.BaseType.Equals(baseType))
			{
				return true;
			}
			return IsNestedBaseType(type.BaseType, baseType);
		}
		return false;
	}

	public static Type FindType(string typeName)
	{
		if (typeName == null || typeName == string.Empty)
		{
			return null;
		}
		if (typeTable.ContainsKey(typeName))
		{
			return typeTable[typeName] as Type;
		}
		return null;
	}

	public static Assembly LoadAssembly(string asmFile, bool isSafe = true)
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
		lock (assemblyTable.SyncRoot)
		{
			if (assemblyTable.ContainsKey(asmFile))
			{
				return assemblyByFullPathFile;
			}
			assemblyTable.Add(asmFile, assemblyByFullPathFile);
		}
		Type[] types;
		try
		{
			types = assemblyByFullPathFile.GetTypes();
		}
		catch
		{
			return null;
		}
		if (types != null)
		{
			Type[] array = types;
			foreach (Type type in array)
			{
				if (type.IsPublic && !typeTable.ContainsKey(type.FullName))
				{
					typeTable.Add(type.FullName, type);
				}
			}
		}
		return assemblyByFullPathFile;
	}

	private static void LoadAssembly()
	{
		string[] libs = GetLibs();
		try
		{
			for (int i = 0; i < libs.Length; i++)
			{
				LoadAssembly(strAppDir + "\\" + libs[i].Trim());
			}
		}
		catch (ReflectionTypeLoadException ex)
		{
			Exception[] loaderExceptions = ex.LoaderExceptions;
			Exception[] array = loaderExceptions;
			foreach (Exception ex2 in array)
			{
				Console.WriteLine("GetTypes出错:" + ex2.Message);
			}
		}
	}

	public static string[] GetLibs(string fileName)
	{
		TextReader textReader = null;
		string text = null;
		try
		{
			textReader = File.OpenText(fileName);
			text = textReader.ReadToEnd();
		}
		catch (Exception ex)
		{
			throw new Exception("加载动态库配置文件异常:" + ex.Message + "\r\n配置文件:" + LibConfigFile);
		}
		finally
		{
			if (textReader != null)
			{
				textReader.Close();
				textReader = null;
			}
		}
		text = text.Trim().Replace("\n", "");
		return text.Split('\r').Except(new List<string> { "" }).ToArray();
	}

	private static string[] GetLibs()
	{
		TextReader textReader = null;
		string text = null;
		try
		{
			textReader = File.OpenText(LibConfigFile);
			text = textReader.ReadToEnd();
		}
		catch (Exception ex)
		{
			throw new Exception("加载动态库配置文件异常:" + ex.Message + "\r\n配置文件:" + LibConfigFile);
		}
		finally
		{
			if (textReader != null)
			{
				textReader.Close();
				textReader = null;
			}
		}
		text = text.Trim().Replace("\n", "");
		return text.Split('\r').Except(new List<string> { "" }).ToArray();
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

	public static object CreateEnumInstance(string typeName, int nEnumValue)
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
		return CreateEnumInstance(type, nEnumValue);
	}

	public static object CreateEnumInstance(Type type, int nEnumValue)
	{
		object obj = type.Assembly.CreateInstance(type.FullName, ignoreCase: true, BindingFlags.Default, null, null, null, null);
		bool flag = false;
		foreach (object value in Enum.GetValues(type))
		{
			if ((int)value == nEnumValue)
			{
				obj = value;
				flag = true;
			}
		}
		return flag ? obj : null;
	}

	private static void ConvertDLLPath()
	{
		string libConfigFile = LibConfigFile;
		if (!File.Exists(libConfigFile))
		{
			string registrykeyPath = GetRegistrykeyPath();
			if (!string.IsNullOrWhiteSpace(registrykeyPath))
			{
				strAppDir = registrykeyPath;
				LibConfigFile = registrykeyPath + "\\Librarys.Config";
			}
		}
	}

	private static string GetRegistrykeyPath()
	{
		string result = string.Empty;
		try
		{
			RegistryKey localMachine = Registry.LocalMachine;
			RegistryKey registryKey = localMachine.OpenSubKey(_registrykeyPathName);
			object value = registryKey.GetValue("");
			if (value != null && value is string text)
			{
				if (string.IsNullOrWhiteSpace(text))
				{
					return result;
				}
				if (Directory.Exists(text))
				{
					result = text;
				}
			}
			registryKey.Close();
			localMachine.Close();
		}
		catch
		{
		}
		return result;
	}
}
