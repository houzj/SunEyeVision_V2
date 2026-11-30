using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

namespace SunEyeVision.SourceCommon.GateWay.Util.Reflection;

public class ReflectionHelper
{
	private static string strAppDir;

	private static string LibConfigFile;

	private static Hashtable typeTable;

	private static Hashtable assemblyTable;

	private static readonly string _registrykeyPathName;

	public static Hashtable TypeTable => typeTable;

	public static Hashtable AssemblyTable => assemblyTable;

	static ReflectionHelper()
	{
		strAppDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		LibConfigFile = strAppDir + "\\Librarys.Config";
		typeTable = new Hashtable();
		assemblyTable = new Hashtable();
		_registrykeyPathName = "SOFTWARE\\WOW6432Node\\Microsoft\\.NETFramework\\v4.0.30319\\AssemblyFoldersEx\\VisionMaster";
		ConvertDLLPath();
		lock (typeTable)
		{
			LoadAssembly();
		}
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

	public static object CreateInstance(string typeName)
	{
		if (typeName == null || typeName == string.Empty)
		{
			throw new InvalidCastException("类型不能为空");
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
		if (type.IsAbstract)
		{
			return null;
		}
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
			throw new InvalidCastException("类型不能为空");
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
		return type.Assembly.CreateInstance(type.FullName, ignoreCase: true, BindingFlags.Default, null, args, null, null);
	}

	public static Assembly GetAssemblyByFile(string asmFile)
	{
		if (assemblyTable.ContainsKey(asmFile))
		{
			return (Assembly)assemblyTable[asmFile];
		}
		throw new Exception("找不到程序集:" + asmFile);
	}

	public static object CloneObject(object instance)
	{
		if (instance == null)
		{
			return null;
		}
		object obj;
		try
		{
			Type type = instance.GetType();
			if (type.IsValueType || (instance is IConvertible && (instance as IConvertible).GetTypeCode() != TypeCode.Object))
			{
				obj = instance;
			}
			else
			{
				obj = Activator.CreateInstance(type);
				MemberInfo[] members = instance.GetType().GetMembers();
				foreach (MemberInfo memberInfo in members)
				{
					if (memberInfo.MemberType == MemberTypes.Field)
					{
						FieldInfo fieldInfo = (FieldInfo)memberInfo;
						object value = fieldInfo.GetValue(instance);
						if (value is ICloneable)
						{
							fieldInfo.SetValue(obj, (value as ICloneable).Clone());
						}
						else
						{
							fieldInfo.SetValue(obj, CloneObject(value));
						}
					}
					else
					{
						if (memberInfo.MemberType != MemberTypes.Property)
						{
							continue;
						}
						PropertyInfo propertyInfo = (PropertyInfo)memberInfo;
						if (propertyInfo.GetSetMethod(nonPublic: false) != null)
						{
							object value2 = propertyInfo.GetValue(instance, null);
							if (value2 is ICloneable)
							{
								propertyInfo.SetValue(obj, (value2 as ICloneable).Clone(), null);
							}
							else
							{
								propertyInfo.SetValue(obj, CloneObject(value2), null);
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			throw new Exception("克隆对象错误:" + instance?.ToString() + ":" + ex.Message);
		}
		return obj;
	}

	public static void SetFieldValue(object instance, string fieldName, object fieldValue)
	{
		FieldInfo[] fields = instance.GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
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
		return ChangeType(field.FieldType.Name.ToLower(), fieldValue);
	}

	public static object ChangeType(Type type, object fieldValue)
	{
		return ChangeType(type.Name.ToLower(), fieldValue);
	}

	public static object ChangeType(PropertyInfo prop, object fieldValue)
	{
		return ChangeType(prop.PropertyType.Name.ToLower(), fieldValue);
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
			throw new NotSupportedException(typeName + " 不支持类型转换！");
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

	public static Hashtable GetChildInstances(Type baseType)
	{
		Hashtable hashtable = new Hashtable();
		Type[] childTypes = GetChildTypes(baseType);
		if (childTypes != null)
		{
			Type[] array = childTypes;
			foreach (Type type in array)
			{
				if (type.IsAbstract || type.IsNotPublic)
				{
					continue;
				}
				try
				{
					object obj = CreateInstance(type);
					if (obj != null)
					{
						string fullName = obj.GetType().FullName;
						hashtable[fullName] = obj;
					}
				}
				catch (Exception ex)
				{
					Console.WriteLine($"创建实例失败:{ex.Message}");
				}
			}
		}
		return hashtable;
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
		if (type.BaseType != null)
		{
			if (baseType == null)
			{
				return false;
			}
			if (baseType.IsInterface)
			{
				if (type.GetInterface(baseType.Name) != null)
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

	private static void LoadAssembly()
	{
		string[] libs = GetLibs();
		for (int i = 0; i < libs.Length; i++)
		{
			string text = libs[i].Trim();
			if (assemblyTable.ContainsKey(text))
			{
				continue;
			}
			try
			{
				string fullPathAsmFile = strAppDir + "\\" + text;
				Assembly assemblyByFullPathFile;
				try
				{
					assemblyByFullPathFile = GetAssemblyByFullPathFile(fullPathAsmFile);
				}
				catch (Exception)
				{
					continue;
				}
				assemblyTable.Add(text, assemblyByFullPathFile);
				Type[] types = assemblyByFullPathFile.GetTypes();
				foreach (Type type in types)
				{
					if (type.IsPublic && !typeTable.ContainsKey(type.FullName))
					{
						typeTable.Add(type.FullName, type);
					}
				}
			}
			catch (Exception innerException)
			{
				throw new Exception("初始程序集异常：" + text, innerException);
			}
		}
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
		string[] array = text.Split('\r');
		string[] array2 = new string[array.Length + 1];
		FileInfo fileInfo = new FileInfo(Application.ExecutablePath);
		array2[0] = fileInfo.Name;
		array.CopyTo(array2, 1);
		return array2;
	}

	private static Assembly GetAssemblyByFullPathFile(string fullPathAsmFile)
	{
		try
		{
			return Assembly.LoadFrom(fullPathAsmFile);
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

	private static void ConvertDLLPath()
	{
		if (!File.Exists(LibConfigFile))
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
