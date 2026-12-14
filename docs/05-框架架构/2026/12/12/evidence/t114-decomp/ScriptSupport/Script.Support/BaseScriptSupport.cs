using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Microsoft.CSharp;
using Microsoft.Win32;
using Script.Algorithm;

namespace Script.Support;

public class BaseScriptSupport
{
	private const int OldVersion = 131328;

	private const int NewVersion = 131584;

	public AppDomainSetup objSetup;

	public AppDomain objAppDomain;

	private int codeVer;

	private CompilerResults compilerResults;

	public RemoteLoaderFactory objRemoteLoader;

	private string currentAssemblyName = "";

	private string currentAssemblyPdbName = "";

	private DateTime lastDateTime;

	public ArrayList ResultInfo;

	private string AssemblyMsg = "using System.Reflection;\r\nusing System.Runtime.CompilerServices;\r\nusing System.Runtime.InteropServices;\r\n\r\n[assembly: AssemblyProduct(\"guid\")]\r\n";

	private readonly string _registrykeyPathName = "SOFTWARE\\WOW6432Node\\Microsoft\\.NETFramework\\v4.0.30319\\AssemblyFoldersEx\\VisionMaster";

	private string vmAssemblyPath = "";

	private CSharpCodeProvider objCSharpCodePrivoder = new CSharpCodeProvider();

	public string AssemblyGuid { get; set; }

	public string VmAssemblyPath
	{
		get
		{
			if (string.IsNullOrEmpty(vmAssemblyPath))
			{
				vmAssemblyPath = GetRegisterValueByName(_registrykeyPathName, "");
			}
			return vmAssemblyPath;
		}
	}

	public virtual string ShellModulePath
	{
		get
		{
			return AppDomain.CurrentDomain.BaseDirectory;
		}
		set
		{
		}
	}

	public BaseScriptSupport()
	{
		codeVer = 131328;
	}

	private int CheckCodeVersion(string code)
	{
		int num = 0;
		if (-1 != code.IndexOf("ScriptMethods,IProcessMethods", 0))
		{
			return 131584;
		}
		return 131328;
	}

	public bool Compile(string source, string property, ArrayList references, out ArrayList myResut, bool compileDebug, int nModuleid, bool isFromLoad = false)
	{
		currentAssemblyName = $"UserScript_{nModuleid}.dll";
		currentAssemblyPdbName = $"UserScript_{nModuleid}.pdb";
		myResut = new ArrayList();
		if (references == null)
		{
			myResut.Add(new HikCompileMessage("Program compilation parameters are abnormal.", 0, 0, warning: false));
			return false;
		}
		try
		{
			objectDispose();
			compilerResults = null;
			bool flag = true;
			if (isFromLoad)
			{
				string text = ShellModulePath + currentAssemblyName;
				if (File.Exists(text))
				{
					FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(text);
					if (versionInfo.ProductName == AssemblyGuid)
					{
						flag = false;
					}
				}
			}
			string sourceCode = source + property + nModuleid;
			Assembly exitAssembly = AssemblyManager.GetExitAssembly(sourceCode);
			if (exitAssembly == null && flag)
			{
				if (File.Exists(ShellModulePath + currentAssemblyName))
				{
					File.Delete(ShellModulePath + currentAssemblyName);
				}
				if (File.Exists(ShellModulePath + currentAssemblyPdbName))
				{
					File.Delete(ShellModulePath + currentAssemblyPdbName);
				}
				CompilerParameters compilerParameters = new CompilerParameters();
				compilerParameters.GenerateExecutable = false;
				compilerParameters.GenerateInMemory = false;
				compilerParameters.IncludeDebugInformation = false;
				compilerParameters.OutputAssembly = ShellModulePath + currentAssemblyName;
				compilerParameters.WarningLevel = 4;
				string text2 = ShellModulePath + "TEMP\\";
				if (Directory.Exists(text2))
				{
					compilerParameters.GenerateInMemory = false;
					compilerParameters.GenerateExecutable = false;
					compilerParameters.TempFiles = new TempFileCollection(text2, keepFiles: true);
					compilerParameters.OutputAssembly = ShellModulePath + currentAssemblyName;
					compilerParameters.IncludeDebugInformation = true;
					compilerParameters.TempFiles.KeepFiles = true;
				}
				foreach (object reference in references)
				{
					string value = (string)reference;
					compilerParameters.ReferencedAssemblies.Add(value);
				}
				string text3 = "/lib:";
				string text4 = ShellModulePath + "DLL";
				string compilerOptions = compilerParameters.CompilerOptions;
				compilerParameters.CompilerOptions = compilerOptions + " \"" + text3 + text4 + "\"";
				if (!string.IsNullOrEmpty(VmAssemblyPath))
				{
					string compilerOptions2 = compilerParameters.CompilerOptions;
					compilerParameters.CompilerOptions = compilerOptions2 + " \"" + text3 + VmAssemblyPath + "\"";
				}
				compilerParameters.CompilerOptions += " /unsafe";
				LogHelper.Info("CompilerOptions: " + compilerParameters.CompilerOptions, nModuleid);
				string text5 = Guid.NewGuid().ToString("D");
				try
				{
					AssemblyMsg = AssemblyMsg.Replace("guid", text5);
					compilerResults = objCSharpCodePrivoder.CompileAssemblyFromSource(compilerParameters, source, property, AssemblyMsg);
					if (File.Exists(ShellModulePath + currentAssemblyName))
					{
						FileInfo fileInfo = new FileInfo(ShellModulePath + currentAssemblyName);
						lastDateTime = fileInfo.LastWriteTime;
					}
					else
					{
						lastDateTime = DateTime.Now;
					}
				}
				catch (Exception ex)
				{
					LogHelper.Error("编译错误:" + ex.ToString());
					myResut.Add(new HikCompileMessage("Compilation error: reference assemblies may not have been added correctly.", 0, 0, warning: false));
					text5 = "";
					AssemblyGuid = "";
					return false;
				}
				bool flag2 = false;
				for (int i = 0; i < compilerResults.Errors.Count; i++)
				{
					if (!compilerResults.Errors[i].IsWarning)
					{
						flag2 = true;
					}
					HikCompileMessage value2 = new HikCompileMessage(compilerResults.Errors[i].ErrorText, compilerResults.Errors[i].Line, compilerResults.Errors[i].Column, compilerResults.Errors[i].IsWarning);
					myResut.Add(value2);
				}
				if (flag2)
				{
					AssemblyGuid = "";
					return false;
				}
				AssemblyGuid = text5;
			}
			if (!StartAppdomain(currentAssemblyName, nModuleid, exitAssembly))
			{
				return false;
			}
			codeVer = CheckCodeVersion(source);
			bool bold = codeVer > 131328;
			if (objRemoteLoader == null)
			{
				LogHelper.Error("objRemoteLoader is null");
				return false;
			}
			bold = objRemoteLoader.CheckClass(bold, out myResut);
			if (bold)
			{
				if (exitAssembly == null && flag)
				{
					AssemblyManager.AddAssembly(sourceCode, objRemoteLoader.GetAssembly());
				}
				else
				{
					lastDateTime = DateTime.Now;
				}
			}
			return bold;
		}
		catch (Exception ex2)
		{
			myResut.Add(new HikCompileMessage("Compilation error: " + ex2.Message, 0, 0, warning: false));
			LogHelper.Error("Compilation error: " + ex2.ToString());
			return false;
		}
	}

	private string GetRegisterValueByName(string path, string name)
	{
		string result = string.Empty;
		try
		{
			RegistryKey localMachine = Registry.LocalMachine;
			if (localMachine != null)
			{
				RegistryKey registryKey = localMachine.OpenSubKey(path);
				if (registryKey != null)
				{
					object value = registryKey.GetValue(name);
					if (value != null)
					{
						string text = value as string;
						if (!string.IsNullOrWhiteSpace(text))
						{
							result = text;
						}
					}
					registryKey.Close();
				}
				localMachine.Close();
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("GetRegisterValueByName error: " + ex.Message);
		}
		return result;
	}

	public void objectDispose()
	{
		if (objRemoteLoader != null)
		{
			objRemoteLoader.Unload();
		}
		objRemoteLoader = null;
		if (objAppDomain != null)
		{
			AppDomain.Unload(objAppDomain);
			objAppDomain = null;
			objSetup = null;
		}
	}

	private bool GetIsReLoadAssembly()
	{
		if (!File.Exists(ShellModulePath + currentAssemblyName))
		{
			return false;
		}
		FileInfo fileInfo = new FileInfo(ShellModulePath + currentAssemblyName);
		DateTime lastWriteTime = fileInfo.LastWriteTime;
		if (lastWriteTime.Subtract(lastDateTime).TotalSeconds > 5.0)
		{
			lastDateTime = lastWriteTime;
			return true;
		}
		return false;
	}

	public bool LoadExternAssembly(ref bool updateCode, int nModuleid, Action act)
	{
		try
		{
			if (!GetIsReLoadAssembly())
			{
				return true;
			}
			objectDispose();
			if (!StartAppdomain(currentAssemblyName, nModuleid, null))
			{
				return false;
			}
			if (objRemoteLoader != null)
			{
				if (!objRemoteLoader.CheckClass(bold: true, out var _))
				{
					return false;
				}
				act?.Invoke();
			}
			return true;
		}
		catch (Exception ex)
		{
			LogHelper.Error("LoadExternAssembly is error," + ex.ToString());
			return false;
		}
	}

	public bool CodeRun(long input = 0L, long output = 0L, int moduleid = 0)
	{
		if (objRemoteLoader == null)
		{
			LogHelper.Error("CodeRun error: objRemoteLoader is null", moduleid);
			return false;
		}
		return objRemoteLoader.ExecuteProcessMethod(input, output, moduleid);
	}

	public bool UpdateCode()
	{
		if (objRemoteLoader == null)
		{
			return false;
		}
		return objRemoteLoader.UpdateCode() == 0;
	}

	public virtual bool StartAppdomain(string outputAssembly, int nModuleid, Assembly scriptAssembly)
	{
		return true;
	}

	public virtual bool SetImageIoName(Dictionary<string, ImageIoName> objDict)
	{
		return true;
	}

	public virtual bool SetRoiBoxIoName(Dictionary<string, RoiBoxIoName> objDict)
	{
		return true;
	}

	public virtual bool SetAnnulusIoName(Dictionary<string, AnnulusIoName> objDict)
	{
		return true;
	}

	public virtual bool SetPolygonIoName(Dictionary<string, PolygonIoName> objDict)
	{
		return true;
	}

	public virtual bool SetPointIoName(Dictionary<string, PointIoName> objDict)
	{
		return true;
	}

	public virtual bool SetLineIoName(Dictionary<string, LineIoName> objDict)
	{
		return true;
	}

	public virtual bool SetFixtureIoName(Dictionary<string, FixtureIoName> objDict)
	{
		return true;
	}

	public virtual bool SetCircleIoName(Dictionary<string, CircleIoName> objDict)
	{
		return true;
	}

	public virtual bool SetRectIoName(Dictionary<string, RectIoName> objDict)
	{
		return true;
	}

	public virtual bool SetEllipseIoName(Dictionary<string, EllipseIoName> objDict)
	{
		return true;
	}
}
