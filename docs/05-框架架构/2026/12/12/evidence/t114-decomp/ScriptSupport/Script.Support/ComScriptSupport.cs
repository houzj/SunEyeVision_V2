using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Script.Algorithm;
using Script.Methods;

namespace Script.Support;

public class ComScriptSupport : HikScriptSupport
{
	private string _shellPath = "";

	private SharedMemoryCfg objMemoryCfg;

	public override string ShellModulePath
	{
		get
		{
			return _shellPath;
		}
		set
		{
			_shellPath = value;
			Debugger.Log(0, null, "ScriptCom:" + _shellPath);
		}
	}

	public void Init(string path)
	{
		objMemoryCfg = new SharedMemoryCfg();
		_shellPath = path;
		AppDomain.CurrentDomain.AssemblyResolve += CurrentDomain_AssemblyResolve;
		ScriptMethods.InitForDLL();
	}

	public void Dispose()
	{
		if (objMemoryCfg != null)
		{
			objMemoryCfg.ReleaseMemory();
		}
		AppDomain.CurrentDomain.AssemblyResolve -= CurrentDomain_AssemblyResolve;
		objectDispose();
		objMemoryCfg = null;
	}

	private Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
	{
		Assembly assembly = null;
		AssemblyName assemblyName = new AssemblyName(args.Name);
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		if (assemblies == null)
		{
			return assembly;
		}
		Assembly[] array = assemblies;
		foreach (Assembly assembly2 in array)
		{
			if (assembly2.FullName.Equals(args.Name, StringComparison.CurrentCultureIgnoreCase))
			{
				assembly = assembly2;
				break;
			}
		}
		if (assembly == null)
		{
			string path = ShellModulePath + "DLL\\" + assemblyName.Name + ".dll";
			if (!File.Exists(path))
			{
				path = ShellModulePath + assemblyName.Name + ".dll";
			}
			if (File.Exists(path))
			{
				byte[] array2 = null;
				using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
				{
					int num = (int)fileStream.Length;
					array2 = new byte[num];
					fileStream.Read(array2, 0, array2.Length);
				}
				if (array2 != null)
				{
					assembly = Assembly.Load(array2);
				}
			}
		}
		return assembly;
	}

	public override bool StartAppdomain(string outputAssembly, int nModuleid, Assembly scriptAssembly)
	{
		try
		{
			objRemoteLoader = new RemoteLoaderFactory();
			if (objRemoteLoader != null)
			{
				bool flag = objRemoteLoader.CreateInstanceFromByte(ShellModulePath + outputAssembly, "UserScript", null, scriptAssembly);
				if (flag)
				{
					ComAlgorithm comAlgorithm = new ComAlgorithm();
					comAlgorithm.m_nModuleID = nModuleid;
					ComAlgorithm comAlgorithm2 = comAlgorithm;
					comAlgorithm2.SetMemoryCfgObj(objMemoryCfg);
					objRemoteLoader.SetAlgorithm(comAlgorithm2);
				}
				return flag;
			}
			LogHelper.Error("StartAppdomain error: create objRemoteLoader failed", nModuleid);
			return false;
		}
		catch (Exception ex)
		{
			LogHelper.Error("start appdomain is error." + ex.ToString());
			return false;
		}
	}

	public override bool SetImageIoName(Dictionary<string, ImageIoName> objDict)
	{
		if (objRemoteLoader != null)
		{
			objRemoteLoader.SetAlgorithmData("image", objDict);
		}
		return true;
	}

	public override bool SetRoiBoxIoName(Dictionary<string, RoiBoxIoName> objDict)
	{
		if (objRemoteLoader != null)
		{
			objRemoteLoader.SetAlgorithmData("roibox", objDict);
		}
		return true;
	}

	public override bool SetAnnulusIoName(Dictionary<string, AnnulusIoName> objDict)
	{
		if (objRemoteLoader != null)
		{
			objRemoteLoader.SetAlgorithmData("roiannulus", objDict);
		}
		return true;
	}

	public override bool SetPolygonIoName(Dictionary<string, PolygonIoName> objDict)
	{
		if (objRemoteLoader != null)
		{
			objRemoteLoader.SetAlgorithmData("roipolygon", objDict);
		}
		return true;
	}

	public override bool SetPointIoName(Dictionary<string, PointIoName> objDict)
	{
		if (objRemoteLoader != null)
		{
			objRemoteLoader.SetAlgorithmData("point", objDict);
		}
		return true;
	}

	public override bool SetLineIoName(Dictionary<string, LineIoName> objDict)
	{
		if (objRemoteLoader != null)
		{
			objRemoteLoader.SetAlgorithmData("line", objDict);
		}
		return true;
	}

	public override bool SetFixtureIoName(Dictionary<string, FixtureIoName> objDict)
	{
		if (objRemoteLoader != null)
		{
			objRemoteLoader.SetAlgorithmData("fixture", objDict);
		}
		return true;
	}

	public override bool SetCircleIoName(Dictionary<string, CircleIoName> objDict)
	{
		if (objRemoteLoader != null)
		{
			objRemoteLoader.SetAlgorithmData("circle", objDict);
		}
		return true;
	}

	public override bool SetRectIoName(Dictionary<string, RectIoName> objDict)
	{
		if (objRemoteLoader != null)
		{
			objRemoteLoader.SetAlgorithmData("rect", objDict);
		}
		return true;
	}

	public override bool SetEllipseIoName(Dictionary<string, EllipseIoName> objDict)
	{
		if (objRemoteLoader != null)
		{
			objRemoteLoader.SetAlgorithmData("ellipse", objDict);
		}
		return true;
	}

	public void SetNodeNum(string strNodeNum)
	{
		if (objMemoryCfg != null)
		{
			objMemoryCfg.SetNodeNum(strNodeNum);
		}
	}
}
