using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Script.Algorithm;
using Script.Methods;

namespace Script.Support;

public class RemoteLoaderFactory : MarshalByRefObject
{
	private const BindingFlags bfi = BindingFlags.Instance | BindingFlags.Public | BindingFlags.CreateInstance;

	private Type objType;

	private Assembly objAssembly;

	private object objectClass;

	private IProcessMethods objiProcessClass;

	private MyAlgorithm myAlgorithm;

	public void LoadAssembly(string assemblyFile, string typeName)
	{
		try
		{
			objAssembly = Assembly.LoadFrom(assemblyFile);
			objType = objAssembly.GetType(typeName);
			if (!(objType == null))
			{
				objectClass = Activator.CreateInstance(objType);
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public void Unload()
	{
		ExecuteDispose();
		objiProcessClass = null;
		objectClass = null;
		objAssembly = null;
		if (myAlgorithm != null)
		{
			myAlgorithm.ReleaseMapFileHandle();
			myAlgorithm = null;
		}
	}

	public bool CreateInstanceFromByte(string assemblyFile, string typeName, object[] constructArgs, Assembly scriptAssembly = null)
	{
		try
		{
			if (!File.Exists(assemblyFile) && scriptAssembly == null)
			{
				LogHelper.Error("CreateInstance " + assemblyFile + " is not find");
				return false;
			}
			if (objType == null)
			{
				if (scriptAssembly == null)
				{
					byte[] array = null;
					using (FileStream fileStream = new FileStream(assemblyFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
					{
						int num = (int)fileStream.Length;
						array = new byte[num];
						fileStream.Read(array, 0, array.Length);
					}
					if (array != null)
					{
						objAssembly = Assembly.Load(array);
					}
				}
				else
				{
					objAssembly = scriptAssembly;
				}
				if (objAssembly == null)
				{
					return false;
				}
				Type[] types = objAssembly.GetTypes();
				if (types == null)
				{
					return false;
				}
				Type type = null;
				Type[] array2 = types;
				foreach (Type type2 in array2)
				{
					if (!(type2 == null))
					{
						if (type2.FullName == typeName)
						{
							type = type2;
							break;
						}
						if (type2.BaseType != null && type2.BaseType.FullName == typeName)
						{
							type = type2;
							break;
						}
						if (type2.GetInterface(typeName) != null)
						{
							type = type2;
							break;
						}
					}
				}
				if (type == null)
				{
					return false;
				}
				objType = type;
			}
			objectClass = Activator.CreateInstance(objType);
			return objectClass != null;
		}
		catch (Exception ex)
		{
			LogHelper.Error("CreateInstance " + ex.ToString());
			return false;
		}
	}

	public bool CreateInstance(string assemblyFile, string typeName, object[] constructArgs)
	{
		try
		{
			if (objType == null)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(assemblyFile);
				if (string.IsNullOrEmpty(fileNameWithoutExtension))
				{
					return false;
				}
				AppDomain.CurrentDomain.Load(fileNameWithoutExtension);
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				if (assemblies == null)
				{
					return false;
				}
				Assembly[] array = assemblies;
				foreach (Assembly assembly in array)
				{
					if (Path.GetFileName(assembly.Location).Equals(assemblyFile, StringComparison.CurrentCultureIgnoreCase))
					{
						objAssembly = assembly;
					}
				}
				if (objAssembly == null)
				{
					return false;
				}
				Type[] types = objAssembly.GetTypes();
				if (types == null)
				{
					return false;
				}
				Type type = null;
				Type[] array2 = types;
				foreach (Type type2 in array2)
				{
					if (!(type2 == null))
					{
						if (type2.FullName == typeName)
						{
							type = type2;
							break;
						}
						if (type2.BaseType != null && type2.BaseType.FullName == typeName)
						{
							type = type2;
							break;
						}
						if (type2.GetInterface(typeName) != null)
						{
							type = type2;
							break;
						}
					}
				}
				if (type == null)
				{
					return false;
				}
				objType = type;
			}
			objectClass = Activator.CreateInstance(objType);
			if (objectClass != null)
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			LogHelper.Error("CreateInstance " + ex.ToString());
			return false;
		}
	}

	public bool CheckClass(bool bold, out ArrayList myResut)
	{
		myResut = new ArrayList();
		try
		{
			if (objectClass == null)
			{
				myResut.Add(new HikCompileMessage("LanguageCompileCreateObjectError UserScript", 0, 0, warning: false));
				objAssembly = null;
				objectClass = null;
				return false;
			}
			if (null == objectClass.GetType().GetMethod("Init"))
			{
				myResut.Add(new HikCompileMessage("LanguageCompileMissFunctionError Init()", 0, 0, warning: false));
				objAssembly = null;
				objectClass = null;
				return false;
			}
			if (null == objectClass.GetType().GetMethod("Process"))
			{
				myResut.Add(new HikCompileMessage("LanguageCompileMissFunctionError Process()", 0, 0, warning: false));
				objAssembly = null;
				objectClass = null;
				return false;
			}
			if (!bold)
			{
				objiProcessClass = (IProcessMethods)objectClass;
			}
			else
			{
				objiProcessClass = null;
			}
			if (objiProcessClass != null)
			{
				objiProcessClass.Init();
			}
			else
			{
				objectClass.GetType().InvokeMember("Init", BindingFlags.InvokeMethod, null, objectClass, null);
			}
		}
		catch (Exception ex)
		{
			myResut.Add(new HikCompileMessage("LanguageCompileExecuteError Init()，" + ex.Message, 0, 0, warning: false));
			objAssembly = null;
			objectClass = null;
			return false;
		}
		return true;
	}

	public void SetObjData()
	{
		if (myAlgorithm == null)
		{
			myAlgorithm = (MyAlgorithm)AppDomain.CurrentDomain.GetData("MyAlgorithm");
			(objectClass as ISetData).SetAlgorithm(myAlgorithm);
		}
	}

	public override object InitializeLifetimeService()
	{
		return null;
	}

	public void SetAlgorithm(IAlgorithm objAlgorithm)
	{
		(objectClass as ISetData).SetAlgorithm(objAlgorithm);
	}

	public void SetAlgorithmData(string key, object objAlgorithm)
	{
		(objectClass as ISetData).SetAlgorithmData(key, objAlgorithm);
	}

	public Assembly GetAssembly()
	{
		return objAssembly;
	}

	public int UpdateCode()
	{
		if (myAlgorithm != null)
		{
			return myAlgorithm.UpdateScriptCode();
		}
		return 0;
	}

	public bool ExecuteProcessMethod(long input = 0L, long output = 0L, int moduleid = 0)
	{
		if (objectClass == null)
		{
			LogHelper.Error("ExecuteProcessMethod error: objectClass is null", moduleid);
			return false;
		}
		try
		{
			(objectClass as ISetData).SetHandle(input, output);
			(objectClass as ISetData).Clear();
			if (objiProcessClass != null)
			{
				objiProcessClass.Process();
			}
			else
			{
				objectClass.GetType().InvokeMember("Process", BindingFlags.InvokeMethod, null, objectClass, null);
			}
		}
		catch (Exception ex)
		{
			Debugger.Log(0, null, "ScriptCom:ExecuteProcessMethod " + ex.ToString());
			LogHelper.Error("ScriptCom:ExecuteProcessMethod " + ex.ToString(), moduleid);
			return false;
		}
		return true;
	}

	private void ExecuteDispose()
	{
		if (objectClass == null)
		{
			return;
		}
		try
		{
			objectClass.GetType().InvokeMember("Dispose", BindingFlags.InvokeMethod, null, objectClass, null);
		}
		catch (Exception ex)
		{
			Debugger.Log(0, null, "ScriptCom:ExecuteDispose exception" + ex.ToString());
			LogHelper.Error("ScriptCom:ExecuteDispose exception " + ex.ToString());
		}
	}
}
