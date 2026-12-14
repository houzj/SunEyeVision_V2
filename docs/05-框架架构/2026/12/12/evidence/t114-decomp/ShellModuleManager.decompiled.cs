using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Xml;
using Script.Algorithm;
using Script.Support;
using VM.Utility;

[assembly: AssemblyTitle("ShellModule")]
[assembly: AssemblyDescription("")]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: AssemblyProduct("ShellModule")]
[assembly: AssemblyCopyright("Copyright © Microsoft 2019")]
[assembly: CompilationRelaxations(8)]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("Microsoft")]
[assembly: ComVisible(false)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.DisableOptimizations | DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: AssemblyTrademark("")]
[assembly: TargetFramework(".NETFramework,Version=v4.6.1", FrameworkDisplayName = ".NET Framework 4.6.1")]
[assembly: Guid("869a54bf-7c21-4bf9-a88c-fefbdc3af044")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyVersion("1.0.0.0")]
namespace ShellModuleManager;

internal class Program
{
	private static void Main(string[] args)
	{
		AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
		ShellModuleManager shellModuleManager = new ShellModuleManager();
		shellModuleManager.Init(args);
		do
		{
			bool flag = true;
			Thread.Sleep(10);
		}
		while (!shellModuleManager.IsExitFlag);
	}

	private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		MiniDumpUtil.TryWriteMiniDump(MiniDumpType.MiniDumpNormal);
	}
}
public class ShellModuleManager
{
	private const string USERCLASSHEAD = "public partial ";

	public HikScriptSupport objScriptSupport;

	private AddressInfo objAddressInfo = null;

	private string strShellContent;

	private List<IOInfo> objInputIoInfo = new List<IOInfo>();

	private List<IOInfo> objOuputIoInfo = new List<IOInfo>();

	private string strCompileError;

	private string strShellContentPath;

	private bool isNeedCompile = true;

	private ManualResetEvent objManualReEvent = new ManualResetEvent(initialState: true);

	private object objLock = new object();

	private System.Timers.Timer m_CheckScriptTime = null;

	private DateTime objLastWriteTime;

	private bool bStartCheck = false;

	private ArrayList arrayRefrences = new ArrayList();

	private List<RefrenceInfo> listRefrences = new List<RefrenceInfo>();

	private int m_nLoadType = 0;

	private bool isLoadSolution = false;

	private bool IsUsePropertyMode = false;

	public bool IsExitFlag
	{
		get
		{
			if (HikScriptSupport.Algorithm != null)
			{
				return HikScriptSupport.Algorithm.GetExitFlag();
			}
			return false;
		}
	}

	public ShellModuleManager()
	{
		objScriptSupport = new HikScriptSupport();
		if (HikScriptSupport.Algorithm == null)
		{
			HikScriptSupport.Algorithm = new MyAlgorithm();
		}
	}

	public void Init(string[] args)
	{
		try
		{
			if (args == null || args.Length < 1)
			{
				LogHelper.InitLog("shellMoudleManager");
				LogHelper.Error("command lines error");
				Environment.Exit(0);
			}
			Debugger.Log(0, null, "shellMoudleManager命令行参数为:" + args[0]);
			int num = args[0].IndexOf(':');
			int num2 = args[0].IndexOf(';');
			if (num >= num2)
			{
				LogHelper.Error("Get moduleid error, Appliction Exit");
				Environment.Exit(0);
			}
			string text = args[0].Substring(num + 1, num2 - num - 1);
			LogHelper.InitLog("shellMoudleManager_" + text);
			if (!StartDealCommandLines(args[0], ref objAddressInfo))
			{
				LogHelper.Error("Explain CommandLine Error, Appliction Exit");
				Environment.Exit(0);
			}
			LoadDefaultScript();
			if (HikScriptSupport.Algorithm != null)
			{
				Debugger.Log(0, null, "start set Algorithm");
				HikScriptSupport.Algorithm.SetParamEventHandler += objMyAlgorithm_SetParamEventHandler;
				HikScriptSupport.Algorithm.ProcessEventHandler += objMyAlgorithm_ProcessEventHandler;
				HikScriptSupport.Algorithm.GetParamEventHandler += objMyAlgorithm_GetParamEventHandler;
				HikScriptSupport.Algorithm.HeartEventHandler += objMyAlgorithm_HeartEventHandler;
				int num3 = 0;
				try
				{
					num3 = HikScriptSupport.Algorithm.Init(objAddressInfo);
					Debugger.Log(0, null, "end set Algorithm");
				}
				catch (Exception ex)
				{
					Debugger.Log(0, null, ex.ToString());
				}
				if (0 != num3)
				{
					LogHelper.Error("MyAlgorithm Init faild");
					try
					{
						LogHelper.Error("MyAlgorithm Init faild, exit Environment");
						Environment.Exit(0);
					}
					catch (Exception ex)
					{
						LogHelper.Error("Close shell Script error.ex " + ex.ToString());
					}
				}
			}
			if (m_CheckScriptTime == null)
			{
				m_CheckScriptTime = new System.Timers.Timer(2000.0);
				m_CheckScriptTime.AutoReset = true;
				m_CheckScriptTime.Elapsed += m_CheckScriptTime_Elapsed;
				m_CheckScriptTime.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("MyAlgorithm Init faild error.ex " + ex.ToString());
		}
	}

	private void LoadDefaultScript()
	{
		string path = AppDomain.CurrentDomain.BaseDirectory + "Shell.txt";
		try
		{
			if (File.Exists(path))
			{
				using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
				{
					int num = (int)fileStream.Length;
					byte[] array = new byte[num];
					int num2 = fileStream.Read(array, 0, array.Length);
					strShellContent = Encoding.UTF8.GetString(array);
					return;
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("loadDefaultScript error:" + ex.Message);
		}
	}

	private bool StartDealCommandLines(string commandParams, ref AddressInfo myAddressInfo)
	{
		try
		{
			myAddressInfo = new AddressInfo();
			string[] array = commandParams.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(':');
				if (array2.Length < 2)
				{
					break;
				}
				if (array2[0] == "HeartPairAddr")
				{
					myAddressInfo.strHeartPairAddress = array[i].Substring(array2[0].Length + 1);
				}
				else if (array2[0] == "SetReqAddr")
				{
					myAddressInfo.strSetParamRepAddress = array[i].Substring(array2[0].Length + 1);
				}
				else if (array2[0] == "ProcessReqAddr")
				{
					myAddressInfo.strProcessRepAddress = array[i].Substring(array2[0].Length + 1);
				}
				else if (array2[0] == "GetRepAddr")
				{
					myAddressInfo.strGetParamReqAddress = array[i].Substring(array2[0].Length + 1);
				}
				else if (array2[0] == "ModuleID")
				{
					if (int.TryParse(array2[1], out var result))
					{
						myAddressInfo.nModuleID = result;
					}
				}
				else if (array2[0] == "SmGlobalProfix")
				{
					int result2 = 0;
					if (int.TryParse(array2[1], out result2))
					{
						myAddressInfo.nSmGlobalProfix = result2;
					}
				}
				else if (array2[0] == "ProxyID")
				{
					int result3 = 0;
					if (int.TryParse(array2[1], out result3))
					{
						myAddressInfo.nProxyID = result3;
					}
				}
				else if (array2[0] == "IsLoad")
				{
					int result4 = 0;
					if (int.TryParse(array2[1], out result4))
					{
						m_nLoadType = result4;
					}
				}
				else if (array2[0] == "ProMode")
				{
					IsUsePropertyMode = array2[1] == "1";
				}
			}
			if (string.IsNullOrEmpty(myAddressInfo.strProcessRepAddress) || string.IsNullOrEmpty(myAddressInfo.strGetParamReqAddress))
			{
				LogHelper.Error("commandLines param is error:" + commandParams);
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			LogHelper.Error("Deal commandLines error:" + ex.Message);
			return false;
		}
	}

	private void objMyAlgorithm_GetParamEventHandler(object sender, ParamEventArgs e)
	{
		e.Status = 0;
		if (e.ParamName == "ShellContent")
		{
			string text = AppDomain.CurrentDomain.BaseDirectory + Guid.NewGuid().ToString("N") + "shellContent.txt";
			byte[] bytes = Encoding.UTF8.GetBytes(strShellContent);
			try
			{
				using FileStream fileStream = File.Open(text, FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite);
				fileStream.SetLength(0L);
				fileStream.Write(bytes, 0, bytes.Length);
				fileStream.Flush();
			}
			catch (Exception ex)
			{
				LogHelper.Error("GetParams save shellContent error " + ex.Message);
				text = "";
			}
			strShellContentPath = text;
			e.ParamValue = text;
		}
		else if (e.ParamName == "CompileResult")
		{
			if (!string.IsNullOrEmpty(strCompileError))
			{
				string text = AppDomain.CurrentDomain.BaseDirectory + Guid.NewGuid().ToString("N") + "compileResult.txt";
				byte[] bytes = Encoding.UTF8.GetBytes(strCompileError);
				try
				{
					using FileStream fileStream2 = File.Open(text, FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite);
					fileStream2.SetLength(0L);
					fileStream2.Write(bytes, 0, bytes.Length);
					fileStream2.Flush();
				}
				catch (Exception ex)
				{
					LogHelper.Error("GetParams save compileResult error " + ex.Message);
					text = "";
				}
				e.ParamValue = text;
				strCompileError = "";
			}
			else
			{
				string text = "";
				e.ParamValue = text;
			}
		}
		else
		{
			e.Status = -536870905;
		}
	}

	private void objMyAlgorithm_ProcessEventHandler(object sender, ParamEventArgs e)
	{
		try
		{
			if (!objManualReEvent.WaitOne(40000))
			{
				return;
			}
			lock (objLock)
			{
				if (!isLoadSolution && m_nLoadType == 2)
				{
					LogHelper.Error($"moduleid:{objAddressInfo.nModuleID}:Load Default Script");
					isLoadSolution = true;
				}
				if (isNeedCompile)
				{
					MutexCompileCode();
				}
				bool updateCode = false;
				if (!objScriptSupport.LoadExternAssembly(ref updateCode, objAddressInfo.nModuleID, null))
				{
					e.Status = -536870888;
				}
				else if (CodeRun())
				{
					e.Status = 0;
				}
				else
				{
					e.Status = -536870888;
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("ShellModule process exception " + ex.Message);
		}
	}

	private bool CodeRun()
	{
		return objScriptSupport.CodeRun(0L, 0L);
	}

	private void objMyAlgorithm_SetParamEventHandler(object sender, ParamEventArgs e)
	{
		e.Status = 0;
		if (e.ParamName == "ShellContent")
		{
			LogHelper.Debug("Set shellContent start");
			string text = e.ParamValue;
			if (string.IsNullOrEmpty(text))
			{
				e.Status = -536870911;
				return;
			}
			try
			{
				if (text.StartsWith("ShellModuleLoad") || text.StartsWith("Global"))
				{
					if (isLoadSolution)
					{
						Debugger.Log(0, null, "[shell]运行第一次设置脚本");
						return;
					}
					isLoadSolution = true;
					if (text.Contains(","))
					{
						string[] array = text.Split(',');
						string strInfo = "";
						string strInfo2 = "";
						if (array != null && array.Length == 4)
						{
							text = array[0];
							strInfo = array[2];
							strInfo2 = array[3];
							GetSetRefrencesToScript(array[1]);
						}
						else
						{
							if (array.Length > 2)
							{
								strInfo = array[1];
								strInfo2 = array[2];
							}
							text = array[0];
							isNeedCompile = true;
							e.Status = -536870911;
						}
						objInputIoInfo = GetIOInfos(strInfo);
						objOuputIoInfo = GetIOInfos(strInfo2);
						SetPropertyToScriptSol();
					}
					byte[] bytes = MemoryHelper.VMReadFromMemory(text, 16);
					strShellContent = Encoding.UTF8.GetString(bytes);
					strShellContent = CheckShell(strShellContent);
					if (!string.IsNullOrEmpty(strShellContent))
					{
						LogHelper.Debug("read script sucess," + strShellContent);
						Task.Run(() =>
						{
							lock (objLock)
							{
								isNeedCompile = true;
								MutexCompileCode();
							}
						});
					}
					else
					{
						LogHelper.Error("SetParam shellContent is null");
						isNeedCompile = true;
						e.Status = -536870911;
					}
				}
				else
				{
					string[] array2 = text.Split('\r');
					if (array2.Length < 3)
					{
						return;
					}
					string text2 = array2[0];
					objInputIoInfo = GetIOInfos(array2[1]);
					objOuputIoInfo = GetIOInfos(array2[2]);
					if (!string.IsNullOrEmpty(text2) && File.Exists(text2))
					{
						using (FileStream fileStream = new FileStream(text2, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
						{
							int num = (int)fileStream.Length;
							byte[] array3 = new byte[num];
							int num2 = fileStream.Read(array3, 0, array3.Length);
							strShellContent = Encoding.UTF8.GetString(array3);
						}
						Task.Run(() =>
						{
							objManualReEvent.Reset();
							try
							{
								isNeedCompile = true;
								MutexCompileCode();
							}
							catch (Exception ex2)
							{
								LogHelper.Error("CompileCode is error:" + ex2.ToString());
							}
							objManualReEvent.Set();
						});
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.Error("SetParam shellContent error:" + ex.Message);
				isNeedCompile = true;
				e.Status = -536870911;
			}
			finally
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
			}
			LogHelper.Debug("Set shellContent end");
		}
		else if (e.ParamName == "Refrences")
		{
			string paramValue = e.ParamValue;
			if (!string.IsNullOrEmpty(paramValue))
			{
				GetSetRefrencesToScript(paramValue);
			}
		}
		else if (e.ParamName == "Exportsln")
		{
			string text3 = AppDomain.CurrentDomain.BaseDirectory + $"UserScript\\UserScript_{objAddressInfo.nModuleID}\\UserScript.cs";
			if (File.Exists(text3))
			{
				FileInfo fileInfo = new FileInfo(text3);
				objLastWriteTime = fileInfo.LastWriteTime;
				if (!m_CheckScriptTime.Enabled)
				{
					m_CheckScriptTime.Enabled = true;
				}
				bStartCheck = true;
			}
			SetRefrenceToScriptSol();
			SetPropertyToScriptSol();
			e.Status = 0;
		}
		else
		{
			e.Status = -536870905;
		}
	}

	private string CheckShell(string strShell)
	{
		if (!string.IsNullOrEmpty(strShell) && !strShell.Contains("public partial "))
		{
			int num = strShell.IndexOf("class UserScript");
			if (num > 0)
			{
				strShell = strShell.Insert(num, "public partial ");
			}
		}
		return strShell;
	}

	private List<IOInfo> GetIOInfos(string strInfo)
	{
		List<IOInfo> list = new List<IOInfo>();
		if (string.IsNullOrEmpty(strInfo))
		{
			return list;
		}
		string[] array = strInfo.Split('\n');
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					string[] array2 = array[i].Split(':');
					string text = array2[0];
					if (text.First() == '%' && text.Last() == '%' && text.Length > 1)
					{
						text = text.Substring(1, text.Length - 2);
					}
					list.Add(new IOInfo
					{
						IoName = text,
						IoType = array2[1].ToLower()
					});
				}
			}
		}
		return list;
	}

	private void objMyAlgorithm_HeartEventHandler()
	{
		LogHelper.Info("Close ShellManager exe");
		try
		{
			if (objScriptSupport != null)
			{
				objScriptSupport.objectDispose();
			}
			bStartCheck = false;
			if (m_CheckScriptTime != null)
			{
				m_CheckScriptTime.Enabled = false;
				m_CheckScriptTime.Dispose();
				m_CheckScriptTime = null;
			}
			Environment.Exit(0);
		}
		catch (Exception ex)
		{
			LogHelper.Error("Close shell Script error.ex " + ex.ToString());
		}
	}

	public void TestForKillMyself()
	{
		string contents = "@echo off\r\n                           :tryagain\r\n                           del %1\r\n                           if exist %1 goto tryagain";
		File.WriteAllText("delself.bat", contents);
		ProcessStartInfo processStartInfo = new ProcessStartInfo();
		processStartInfo.FileName = "delself.bat";
		processStartInfo.Arguments = "\"" + Process.GetCurrentProcess().MainModule.FileName + "\"";
		processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
		Process.Start(processStartInfo);
		Environment.Exit(0);
	}

	private void MutexCompileCode()
	{
		if (isNeedCompile)
		{
			CompileCode();
			isNeedCompile = false;
		}
	}

	private void CompileCode()
	{
		try
		{
			LogHelper.Debug("CompileCode start");
			objScriptSupport.Compile(strShellContent, IsUsePropertyMode ? GenerateUserPropertyCs.Instance.GeneralPropertyCode(objInputIoInfo, objOuputIoInfo) : "", GetRefrences(), out var myResut, compileDebug: false, objAddressInfo.nModuleID);
			int num = 0;
			int num2 = 0;
			string text = "";
			string text2 = "";
			foreach (object item in myResut)
			{
				HikCompileMessage hikCompileMessage = (HikCompileMessage)item;
				if (hikCompileMessage.IsError)
				{
					num2++;
					text2 += $"Line:{hikCompileMessage.Line} -- Error:{hikCompileMessage.Text}\r\n";
				}
				else
				{
					num++;
					text2 += $"Line:{hikCompileMessage.Line} -- Warnings:{hikCompileMessage.Text}\r\n";
				}
			}
			text = string.Format("{0} : Compile complete -- {1} Errors, {2} Warnings \r\n", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"), num2, num);
			strCompileError = text + text2;
			WriteCodeToSln();
			SetPropertyToScriptSol();
			LogHelper.Debug("CompileCode end:" + strCompileError);
		}
		catch (Exception ex)
		{
			LogHelper.Error("CompileCode error,excepton:" + ex.ToString());
		}
	}

	private void WriteCodeToSln()
	{
		string text = AppDomain.CurrentDomain.BaseDirectory + $"UserScript\\UserScript_{objAddressInfo.nModuleID}\\UserScript.cs";
		if (File.Exists(text))
		{
			using (StreamWriter streamWriter = new StreamWriter(text, append: false, Encoding.UTF8))
			{
				streamWriter.Write(strShellContent);
			}
			FileInfo fileInfo = new FileInfo(text);
			objLastWriteTime = fileInfo.LastWriteTime;
			if (!m_CheckScriptTime.Enabled)
			{
				m_CheckScriptTime.Enabled = true;
			}
			bStartCheck = true;
		}
	}

	private void m_CheckScriptTime_Elapsed(object sender, ElapsedEventArgs e)
	{
		if (!bStartCheck)
		{
			return;
		}
		string text = AppDomain.CurrentDomain.BaseDirectory + $"UserScript\\UserScript_{objAddressInfo.nModuleID}\\UserScript.cs";
		if (File.Exists(text))
		{
			FileInfo fileInfo = new FileInfo(text);
			DateTime lastWriteTime = fileInfo.LastWriteTime;
			if (lastWriteTime.Subtract(objLastWriteTime).TotalSeconds > 2.0)
			{
				objLastWriteTime = lastWriteTime;
				HikScriptSupport.Algorithm.UpdateScriptCode();
				strShellContent = File.ReadAllText(text, Encoding.UTF8);
			}
		}
	}

	private ArrayList GetRefrences()
	{
		arrayRefrences.Clear();
		if (listRefrences.Count <= 0)
		{
			listRefrences.Add(new RefrenceInfo
			{
				Name = "mscorlib.dll",
				Type = "0"
			});
			listRefrences.Add(new RefrenceInfo
			{
				Name = "System.dll",
				Type = "0"
			});
			listRefrences.Add(new RefrenceInfo
			{
				Name = "System.Core.dll",
				Type = "0"
			});
			listRefrences.Add(new RefrenceInfo
			{
				Name = "System.Windows.Forms.dll",
				Type = "0"
			});
			listRefrences.Add(new RefrenceInfo
			{
				Name = "Script.Methods.dll",
				Type = "3"
			});
		}
		listRefrences.ForEach((RefrenceInfo x) =>
		{
			arrayRefrences.Add(x.Name);
		});
		return arrayRefrences;
	}

	private void GetSetRefrencesToScript(string refrencs)
	{
		GetRefrencesFromStr(refrencs);
		SetRefrenceToScriptSol();
	}

	private void SetPropertyToScriptSol()
	{
		string path = AppDomain.CurrentDomain.BaseDirectory + $"UserScript\\UserScript_{objAddressInfo.nModuleID}\\UserProperty.cs";
		if (File.Exists(path) && (objInputIoInfo.Count > 0 || objOuputIoInfo.Count > 0))
		{
			string s = GenerateUserPropertyCs.Instance.GeneralPropertyCode(objInputIoInfo, objOuputIoInfo);
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			using FileStream fileStream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite);
			fileStream.SetLength(0L);
			fileStream.Write(bytes, 0, bytes.Length);
			fileStream.Flush(flushToDisk: true);
		}
	}

	private void SetRefrenceToScriptSol()
	{
		string text = AppDomain.CurrentDomain.BaseDirectory + $"UserScript\\UserScript_{objAddressInfo.nModuleID}\\UserScript_{objAddressInfo.nModuleID}.csproj";
		if (!File.Exists(text) || listRefrences.Count <= 0)
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(text);
		XmlElement documentElement = xmlDocument.DocumentElement;
		if (documentElement == null)
		{
			return;
		}
		XmlElement xmlElement = null;
		foreach (XmlNode childNode in documentElement.ChildNodes)
		{
			if (childNode.Name == "ItemGroup")
			{
				xmlElement = (XmlElement)childNode;
				break;
			}
		}
		if (xmlElement == null)
		{
			return;
		}
		xmlElement.RemoveAll();
		foreach (RefrenceInfo listRefrence in listRefrences)
		{
			XmlElement xmlElement2;
			XmlAttribute xmlAttribute;
			if (listRefrence.Type == 0.ToString())
			{
				xmlElement2 = xmlDocument.CreateElement("Reference", documentElement.NamespaceURI);
				xmlAttribute = xmlDocument.CreateAttribute("Include");
				xmlAttribute.InnerText = listRefrence.Name.Substring(0, listRefrence.Name.LastIndexOf('.'));
				xmlElement2.SetAttributeNode(xmlAttribute);
				xmlElement.AppendChild(xmlElement2);
				continue;
			}
			string innerText = "";
			if (listRefrence.Type == 3.ToString())
			{
				innerText = "..\\..\\" + listRefrence.Name;
			}
			else if (listRefrence.Type == 4.ToString())
			{
				innerText = "..\\..\\DLL\\" + listRefrence.Name;
			}
			xmlElement2 = xmlDocument.CreateElement("Reference", documentElement.NamespaceURI);
			xmlAttribute = xmlDocument.CreateAttribute("Include");
			xmlAttribute.InnerText = listRefrence.Name.Substring(0, listRefrence.Name.LastIndexOf('.'));
			xmlElement2.SetAttributeNode(xmlAttribute);
			XmlElement xmlElement3 = xmlDocument.CreateElement("Reference", documentElement.NamespaceURI);
			xmlElement2.AppendChild(CreateNewLelment(xmlDocument, "HintPath", innerText, documentElement.NamespaceURI));
			xmlElement2.AppendChild(CreateNewLelment(xmlDocument, "Private", "False", documentElement.NamespaceURI));
			xmlElement.AppendChild(xmlElement2);
		}
		xmlDocument.Save(text);
	}

	private XmlElement CreateNewLelment(XmlDocument doc, string nodeName, string innerText, string namespaceUrl)
	{
		XmlElement xmlElement = doc.CreateElement(nodeName, namespaceUrl);
		xmlElement.InnerText = innerText;
		return xmlElement;
	}

	private void GetRefrencesFromStr(string refrencs)
	{
		if (string.IsNullOrEmpty(refrencs))
		{
			return;
		}
		string[] array = refrencs.Split('\r');
		if (array == null || array.Length <= 0)
		{
			return;
		}
		if (listRefrences != null)
		{
			listRefrences.Clear();
		}
		Array.ForEach(array, (string x) =>
		{
			if (!string.IsNullOrEmpty(x))
			{
				string[] array2 = x.Split('\n');
				if (array2.Length == 2)
				{
					listRefrences.Add(new RefrenceInfo
					{
						Name = array2[0],
						Type = array2[1]
					});
				}
			}
		});
	}

	private string BytesToUTF8String(byte[] bytes)
	{
		if (bytes == null || bytes.Length == 0)
		{
			return null;
		}
		return Encoding.UTF8.GetString(bytes);
	}

	private byte[] StringToUTF8Bytes(string msg)
	{
		if (string.IsNullOrEmpty(msg))
		{
			return new byte[0];
		}
		return Encoding.UTF8.GetBytes(msg);
	}
}
public class RefrenceInfo
{
	public string Name { get; set; }

	public string Type { get; set; }
}
public enum RefrencesType
{
	System = 0,
	ShellScript = 3,
	ShellScriptCustom = 4
}
