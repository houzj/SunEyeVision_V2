using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace SunEyeVision.Util;

public class ActivatorWrap
{
	private static string strAppDir;

	private static string LibConfigFile;

	private static Hashtable typeTable;

	private static Hashtable assemblyTable;

	public static bool IgnoreUnknown;

	public static Hashtable TypeTable => typeTable;

	public static Hashtable AssemblyTable => assemblyTable;

	static ActivatorWrap()
	{
		// Application.StartupPath 在 .NET Core 的 WPF 宿主里可能为空，会导致类型表装载全部失败；
		// 改用程序集基准目录，保证 Librarys.Config 与动态库都按绝对路径解析。
		strAppDir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
		LibConfigFile = strAppDir + "\\myLibs\\Librarys.Config";
		typeTable = new Hashtable();
		assemblyTable = new Hashtable();
		IgnoreUnknown = false;
		lock (typeTable)
		{
			LoadAssembly();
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
		// 报错优先：类型为空说明程序集里没有可实例化的模块类型，直接说明原因，不留 NRE。
		if (type == null)
		{
			throw new InvalidOperationException("CreateInstance: 程序集里没有找到可实例化的模块类型");
		}
		// 不再 catch 后 throw ex.InnerException：InnerException 可能为 null（等于 throw null → NRE），
		// 且 throw ex 会丢失原始堆栈；模块构造函数里的真实异常必须原样上抛。
		try
		{
			return type.Assembly.CreateInstance(type.FullName, ignoreCase: true, BindingFlags.Default, null, args, null, null);
		}
		catch (MissingMethodException ex)
		{
			// 原始消息只说"没找到构造函数"，不含实际签名，无法判断是构造签名不符还是程序集是旧版。
			// 这里把可用构造与实参类型一起带上。
			System.Text.StringBuilder ctors = new System.Text.StringBuilder();
			foreach (ConstructorInfo ctor in type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
			{
				ctors.Append(ctor.ToString()).Append(" | ");
			}
			string argTypes = args == null ? "null"
				: string.Join(",", Array.ConvertAll(args, a => a == null ? "<null>" : a.GetType().FullName));
			throw new MissingMethodException(
				$"构造函数不匹配：{type.FullName}；实参({args?.Length ?? 0})={argTypes}；可用构造：{ctors}", ex);
		}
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
		// .NET 平台差异：原厂为 .NET Framework，VisionMaster.exe 自身就是托管程序集，
		// myLibs/Librarys.Config 直接写 .exe 可以 LoadFrom 成功；
		// 迁到 .NET 后主程序 exe 是原生 apphost（BadImageFormatException），托管类型在同名 .dll。
		// 清单保持原厂形态不变，这里把失败的 .exe 解析到同名 .dll，否则主程序程序集整体进不了
		// TypeTable，BaseNode.LoadNodeListE 会把宿主自有节点（菜单等）全部当“未登记类型”丢弃。
		string resolvedAsmFile = asmFile;
		bool endsWithExe = asmFile.EndsWith(".exe", StringComparison.OrdinalIgnoreCase);
		if (endsWithExe)
		{
			string siblingDll = asmFile.Substring(0, asmFile.Length - 4) + ".dll";
			if (File.Exists(siblingDll))
			{
				resolvedAsmFile = siblingDll;
			}
		}
		Assembly assemblyByFullPathFile;
		try
		{
			assemblyByFullPathFile = GetAssemblyByFullPathFile(resolvedAsmFile, isSafe);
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
		catch (ReflectionTypeLoadException ex)
		{
			// 单个类型加载失败不应让整个程序集从类型表消失：
			// 原实现在此返回 null，导致该程序集所有公开类型都注册不上（表现为“未知类型:xxx”）。
			types = ex.Types.Where((Type p) => p != null).ToArray();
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
}
