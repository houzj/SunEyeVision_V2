using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Xml;
using Script.Algorithm;
using Script.Support;

namespace ScriptComponent;

[Guid("8D1561E6-F420-46FA-B570-1C241D8E7EC9")]
[ClassInterface(ClassInterfaceType.None)]
public class ScriptCom : IScriptCom
{
	private const string USERCLASSHEAD = "public partial ";

	private const int REPORT_UPDATE_CODE = 255;

	private object objLock = new object();

	private int m_nModuleID = -1;

	private string strCompileError = "";

	private string _shellPath = "";

	private ManualResetEvent CompileWait = new ManualResetEvent(initialState: true);

	private ArrayList arrayRefrences = new ArrayList();

	private List<RefrenceInfo> listRefrences = new List<RefrenceInfo>();

	private System.Timers.Timer m_CheckScriptTime = null;

	private DateTime objLastWriteTime;

	private bool bStartCheck = false;

	private bool isNeedCompile = true;

	private string strShellContent = "";

	private List<IOInfo> objInputIoInfo = new List<IOInfo>();

	private List<IOInfo> objOuputIoInfo = new List<IOInfo>();

	public ComScriptSupport objScriptSupport;

	private Dictionary<string, ImageIoName> objImageDict = new Dictionary<string, ImageIoName>();

	private Dictionary<string, RoiBoxIoName> objRoiBoxDict = new Dictionary<string, RoiBoxIoName>();

	private Dictionary<string, AnnulusIoName> objAnnulusDict = new Dictionary<string, AnnulusIoName>();

	private Dictionary<string, PolygonIoName> objPolygonDict = new Dictionary<string, PolygonIoName>();

	private Dictionary<string, PointIoName> objPointDict = new Dictionary<string, PointIoName>();

	private Dictionary<string, LineIoName> objLineDict = new Dictionary<string, LineIoName>();

	private Dictionary<string, FixtureIoName> objFixtureDict = new Dictionary<string, FixtureIoName>();

	private Dictionary<string, CircleIoName> objCircleDict = new Dictionary<string, CircleIoName>();

	private Dictionary<string, RectIoName> objRectDict = new Dictionary<string, RectIoName>();

	private Dictionary<string, EllipseIoName> objEllipseDict = new Dictionary<string, EllipseIoName>();

	private bool IsUsePropertyMode = false;

	private string strLastTmpShellFile = "";

	private string strLastTmpCompileResultFile = "";

	private string strProxyName = "ModuleProxy";

	private bool IsCompileTaskEnd = false;

	public string ShellModulePath
	{
		get
		{
			if (string.IsNullOrEmpty(_shellPath))
			{
				string text = "";
				try
				{
					text = AppDomain.CurrentDomain.BaseDirectory;
					if (text.Contains(strProxyName))
					{
						_shellPath = text.Substring(0, text.IndexOf(strProxyName)) + "Module(sp)\\x64\\Logic\\ShellModule\\";
					}
					else if (text.Contains(strProxyName.ToLower()))
					{
						_shellPath = text.Substring(0, text.IndexOf(strProxyName.ToLower())) + "Module(sp)\\x64\\Logic\\ShellModule\\";
					}
					else
					{
						string location = Assembly.GetExecutingAssembly().Location;
						_shellPath = location.Substring(0, location.LastIndexOf('\\') + 1);
					}
				}
				catch (Exception ex)
				{
					Debugger.Log(0, null, $"ScriptCom:get shellpath:{text} error:{ex.ToString()}");
				}
				Debugger.Log(0, null, "ScriptCom:" + _shellPath);
				LogHelper.Error("ScriptCom:" + _shellPath, m_nModuleID);
			}
			return _shellPath;
		}
	}

	public ScriptCom()
	{
		objScriptSupport = new ComScriptSupport();
		objScriptSupport.ShellModulePath = ShellModulePath;
	}

	public int Process(long input, long output)
	{
		return RunCode(input, output);
	}

	public void SetModuleID(int moduleID)
	{
		try
		{
			m_nModuleID = moduleID;
			LogHelper.InitLog("", iscom: true);
			LoadDefaultScript();
			StartCheckTime();
			objScriptSupport.Init(ShellModulePath);
		}
		catch (Exception ex)
		{
			Debugger.Log(0, null, "ShellError:" + ex.ToString());
		}
	}

	public int GetParam(string paramName, out string paramValue)
	{
		int result = 0;
		paramValue = "";
		try
		{
			switch (paramName)
			{
			case "ShellContent":
			{
				string text = ShellModulePath + Guid.NewGuid().ToString("N") + "shellContent.txt";
				byte[] bytes = Encoding.UTF8.GetBytes(strShellContent);
				try
				{
					using FileStream fileStream2 = File.Open(text, FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite);
					fileStream2.SetLength(0L);
					fileStream2.Write(bytes, 0, bytes.Length);
					fileStream2.Flush();
				}
				catch (Exception ex)
				{
					LogHelper.Error("GetParams save shellContent error " + ex.Message, m_nModuleID);
					text = "";
				}
				paramValue = text;
				if (!string.IsNullOrEmpty(strLastTmpShellFile) && File.Exists(strLastTmpShellFile))
				{
					File.Delete(strLastTmpShellFile);
				}
				strLastTmpShellFile = text;
				break;
			}
			case "ShellContentSave":
				paramValue = strShellContent;
				break;
			case "CompileResultStr":
				if (!string.IsNullOrEmpty(strCompileError))
				{
					paramValue = strCompileError;
				}
				else
				{
					paramValue = "";
				}
				break;
			case "CompileResult":
			{
				string text = "";
				if (string.IsNullOrEmpty(strCompileError))
				{
					text = (paramValue = "");
				}
				else
				{
					text = ShellModulePath + Guid.NewGuid().ToString("N") + "compileResult.txt";
					byte[] bytes = Encoding.UTF8.GetBytes(strCompileError);
					try
					{
						using FileStream fileStream = File.Open(text, FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite);
						fileStream.SetLength(0L);
						fileStream.Write(bytes, 0, bytes.Length);
						fileStream.Flush();
					}
					catch (Exception ex)
					{
						LogHelper.Error("GetParams save compileResult error " + ex.Message, m_nModuleID);
						text = "";
					}
					paramValue = text;
				}
				if (!string.IsNullOrEmpty(strLastTmpCompileResultFile) && File.Exists(strLastTmpCompileResultFile))
				{
					File.Delete(strLastTmpCompileResultFile);
				}
				strLastTmpCompileResultFile = text;
				break;
			}
			case "AssemblyGuid":
				paramValue = objScriptSupport.AssemblyGuid;
				break;
			default:
				result = -536870905;
				break;
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error($"getparams key:{paramName} is exception:{ex.ToString()}");
			result = -536870657;
		}
		return result;
	}

	public int SetParam(string paramName, string paramValue)
	{
		int result = 0;
		try
		{
			switch (paramName)
			{
			case "IOInfo":
			{
				string[] array5 = paramValue.Split('\r');
				if (array5 != null && array5.Length == 2)
				{
					objInputIoInfo = GetIOInfos(array5[0]);
					objOuputIoInfo = GetIOInfos(array5[1]);
				}
				break;
			}
			case "SetShellContent":
				strShellContent = paramValue;
				strCompileError = "";
				Task.Run(() =>
				{
					isNeedCompile = true;
					MutexCompileCode();
				});
				break;
			case "ShellContent":
			{
				string text5 = "";
				if (string.IsNullOrEmpty(paramValue))
				{
					return -536870911;
				}
				try
				{
					string[] array6 = paramValue.Split('\r');
					if (array6.Length < 3)
					{
						return result;
					}
					text5 = array6[0];
					objInputIoInfo = GetIOInfos(array6[1]);
					objOuputIoInfo = GetIOInfos(array6[2]);
					if (!string.IsNullOrEmpty(text5) && File.Exists(text5))
					{
						using (FileStream fileStream = new FileStream(text5, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
						{
							int num = (int)fileStream.Length;
							byte[] array7 = new byte[num];
							int num2 = fileStream.Read(array7, 0, array7.Length);
							strShellContent = Encoding.UTF8.GetString(array7);
						}
						strCompileError = "";
						Task.Run(() =>
						{
							isNeedCompile = true;
							MutexCompileCode();
						});
					}
				}
				catch (Exception ex)
				{
					LogHelper.Error("SetParam shellContent error:" + ex.ToString());
					isNeedCompile = true;
					result = -536870911;
				}
				finally
				{
					if (File.Exists(text5))
					{
						File.Delete(text5);
					}
				}
				break;
			}
			case "LoadShell":
				strShellContent = CheckShell(paramValue);
				CompileWait.Reset();
				ThreadPool.QueueUserWorkItem((object p) =>
				{
					MutexCompileCode(isFromLoad: true);
					CompileWait.Set();
				});
				break;
			case "AssemblyGuid":
				objScriptSupport.AssemblyGuid = paramValue;
				break;
			case "ExtraInfo":
			{
				string[] array5 = paramValue.Split(',');
				if (array5 != null && array5.Length == 2)
				{
					string strInfo = array5[0];
					string strInfo2 = array5[1];
					objInputIoInfo = GetIOInfos(strInfo);
					objOuputIoInfo = GetIOInfos(strInfo2);
					SetPropertyToScriptSol();
				}
				break;
			}
			case "Refrences":
				if (string.IsNullOrEmpty(paramValue))
				{
					result = -536870911;
					return result;
				}
				GetSetRefrencesToScript(paramValue);
				break;
			case "Exportsln":
			{
				string text4 = ShellModulePath + $"UserScript\\UserScript_{m_nModuleID}\\UserScript.cs";
				if (File.Exists(text4))
				{
					FileInfo fileInfo = new FileInfo(text4);
					objLastWriteTime = fileInfo.LastWriteTime;
					if (!m_CheckScriptTime.Enabled)
					{
						m_CheckScriptTime.Enabled = true;
					}
					bStartCheck = true;
				}
				SetRefrenceToScriptSol();
				SetPropertyToScriptSol();
				result = 0;
				break;
			}
			case "IoParams":
			{
				string[] array = paramValue.Split('\n');
				if (array == null)
				{
					result = -536870911;
					return result;
				}
				string[] array2 = array;
				foreach (string text in array2)
				{
					string[] array3 = text.Split(':');
					if (array3.Length < 3)
					{
						continue;
					}
					string text2 = array3[0];
					string text3 = array3[1];
					if (text3 == "IMAGE")
					{
						string[] array4 = array3[2].Split('\r');
						if (array4.Length >= 4)
						{
							ImageIoName imageIoName = new ImageIoName();
							imageIoName.IMAGEName = text2;
							imageIoName.ImageDataName = array4[0];
							imageIoName.WidthName = array4[1];
							imageIoName.HeightName = array4[2];
							imageIoName.FormatName = array4[3];
							ImageIoName value = imageIoName;
							if (objImageDict.ContainsKey(text2))
							{
								objImageDict.Remove(text2);
							}
							objImageDict.Add(text2, value);
						}
						continue;
					}
					if (text3 == "ROIBOX" || text3 == "ROIBOX[]")
					{
						string[] array4 = array3[2].Split('\r');
						if (array4.Length >= 5)
						{
							RoiBoxIoName roiBoxIoName = new RoiBoxIoName();
							roiBoxIoName.RoiBoxName = text2;
							roiBoxIoName.CenterXName = array4[0];
							roiBoxIoName.CenterYName = array4[1];
							roiBoxIoName.WidthName = array4[2];
							roiBoxIoName.HeightName = array4[3];
							roiBoxIoName.AngleName = array4[4];
							RoiBoxIoName value2 = roiBoxIoName;
							if (objRoiBoxDict.ContainsKey(text2))
							{
								objRoiBoxDict.Remove(text2);
							}
							objRoiBoxDict.Add(text2, value2);
						}
						continue;
					}
					switch (text3)
					{
					case "ROIANNULUS":
					{
						string[] array4 = array3[2].Split('\r');
						if (array4.Length >= 6)
						{
							AnnulusIoName annulusIoName = new AnnulusIoName();
							annulusIoName.AnnulusName = text2;
							annulusIoName.CenterXName = array4[0];
							annulusIoName.CenterYName = array4[1];
							annulusIoName.InnerRadiusName = array4[2];
							annulusIoName.OuterRadiusName = array4[3];
							annulusIoName.StartAngleName = array4[4];
							annulusIoName.AngleExtendName = array4[5];
							AnnulusIoName value8 = annulusIoName;
							if (objAnnulusDict.ContainsKey(text2))
							{
								objAnnulusDict.Remove(text2);
							}
							objAnnulusDict.Add(text2, value8);
						}
						break;
					}
					case "ROIPOLYGON":
					{
						string[] array4 = array3[2].Split('\r');
						if (array4.Length >= 3)
						{
							PolygonIoName polygonIoName = new PolygonIoName();
							polygonIoName.PolygonName = text2;
							polygonIoName.PointNumName = array4[0];
							polygonIoName.PointsXName = array4[1];
							polygonIoName.PointsYName = array4[2];
							PolygonIoName value6 = polygonIoName;
							if (objPolygonDict.ContainsKey(text2))
							{
								objPolygonDict.Remove(text2);
							}
							objPolygonDict.Add(text2, value6);
						}
						break;
					}
					case "POINT":
					{
						string[] array4 = array3[2].Split('\r');
						if (array4.Length >= 2)
						{
							PointIoName pointIoName = new PointIoName();
							pointIoName.PointName = text2;
							pointIoName.PointXName = array4[0];
							pointIoName.PointYName = array4[1];
							PointIoName value9 = pointIoName;
							if (objPointDict.ContainsKey(text2))
							{
								objPointDict.Remove(text2);
							}
							objPointDict.Add(text2, value9);
						}
						break;
					}
					case "LINE":
					{
						string[] array4 = array3[2].Split('\r');
						if (array4.Length >= 4)
						{
							LineIoName lineIoName = new LineIoName();
							lineIoName.LineName = text2;
							lineIoName.StartPointXName = array4[0];
							lineIoName.StartPointYName = array4[1];
							lineIoName.EndPointXName = array4[2];
							lineIoName.EndPointYName = array4[3];
							LineIoName value5 = lineIoName;
							if (objLineDict.ContainsKey(text2))
							{
								objLineDict.Remove(text2);
							}
							objLineDict.Add(text2, value5);
						}
						break;
					}
					case "FIXTURE":
					{
						string[] array4 = array3[2].Split('\r');
						if (array4.Length >= 10)
						{
							FixtureIoName fixtureIoName = new FixtureIoName();
							fixtureIoName.FixtureName = text2;
							fixtureIoName.InitPointXName = array4[0];
							fixtureIoName.InitPointYName = array4[1];
							fixtureIoName.InitAngleName = array4[2];
							fixtureIoName.InitScaleXName = array4[3];
							fixtureIoName.InitScaleYName = array4[4];
							fixtureIoName.RunPointXName = array4[5];
							fixtureIoName.RunPointYName = array4[6];
							fixtureIoName.RunAngleName = array4[7];
							fixtureIoName.RunScaleXName = array4[8];
							fixtureIoName.RunScaleYName = array4[9];
							FixtureIoName value10 = fixtureIoName;
							if (objFixtureDict.ContainsKey(text2))
							{
								objFixtureDict.Remove(text2);
							}
							objFixtureDict.Add(text2, value10);
						}
						break;
					}
					case "CIRCLE":
					{
						string[] array4 = array3[2].Split('\r');
						if (array4.Length >= 3)
						{
							CircleIoName circleIoName = new CircleIoName();
							circleIoName.CircleName = text2;
							circleIoName.RadiusName = array4[0];
							circleIoName.CenterXName = array4[1];
							circleIoName.CenterYName = array4[2];
							CircleIoName value4 = circleIoName;
							if (objCircleDict.ContainsKey(text2))
							{
								objCircleDict.Remove(text2);
							}
							objCircleDict.Add(text2, value4);
						}
						break;
					}
					case "Rect":
					{
						string[] array4 = array3[2].Split('\r');
						if (array4.Length >= 4)
						{
							RectIoName rectIoName = new RectIoName();
							rectIoName.RectName = text2;
							rectIoName.CenterXName = array4[0];
							rectIoName.CenterYName = array4[1];
							rectIoName.WidthName = array4[2];
							rectIoName.HeightName = array4[3];
							RectIoName value7 = rectIoName;
							if (objRectDict.ContainsKey(text2))
							{
								objRectDict.Remove(text2);
							}
							objRectDict.Add(text2, value7);
						}
						break;
					}
					case "ELLIPSE":
					{
						string[] array4 = array3[2].Split('\r');
						if (array4.Length >= 5)
						{
							EllipseIoName ellipseIoName = new EllipseIoName();
							ellipseIoName.EllipseName = text2;
							ellipseIoName.CenterXName = array4[0];
							ellipseIoName.CenterYName = array4[1];
							ellipseIoName.MajorRadiusName = array4[2];
							ellipseIoName.MinorRadiusName = array4[3];
							ellipseIoName.AngleName = array4[4];
							EllipseIoName value3 = ellipseIoName;
							if (objEllipseDict.ContainsKey(text2))
							{
								objEllipseDict.Remove(text2);
							}
							objEllipseDict.Add(text2, value3);
						}
						break;
					}
					}
				}
				break;
			}
			case "ProMode":
				IsUsePropertyMode = paramValue == "1";
				Debugger.Log(0, null, "PropertyMode is " + IsUsePropertyMode);
				break;
			case "BuffNodeNum":
				objScriptSupport.SetNodeNum(paramValue);
				LogHelper.Info("set node num:" + paramValue, m_nModuleID);
				break;
			default:
				result = -536870905;
				break;
			}
		}
		catch (Exception ex)
		{
			string text6 = $"SetParam is error,key:{paramName},value:{paramValue},error:{ex.ToString()}";
			Debugger.Log(0, null, text6);
			LogHelper.Error(text6, m_nModuleID);
		}
		return result;
	}

	public int Dispose()
	{
		LogHelper.Error("shell Dispose start", m_nModuleID);
		if (!CompileWait.WaitOne(5000))
		{
			LogHelper.Error("dispose waite time out,just break", m_nModuleID);
		}
		objScriptSupport.Dispose();
		if (m_CheckScriptTime != null)
		{
			m_CheckScriptTime.Enabled = false;
			m_CheckScriptTime.Stop();
			m_CheckScriptTime = null;
		}
		bStartCheck = false;
		objInputIoInfo.Clear();
		objOuputIoInfo.Clear();
		CompileWait.Dispose();
		LogHelper.Error("shell Dispose end", m_nModuleID);
		return 0;
	}

	private void LoadDefaultScript()
	{
		string path = ShellModulePath + "Shell.txt";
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
			LogHelper.Error("loadDefaultScript error:" + ex.Message, m_nModuleID);
		}
	}

	private void StartCheckTime()
	{
		if (m_CheckScriptTime == null)
		{
			m_CheckScriptTime = new System.Timers.Timer(2000.0);
			m_CheckScriptTime.AutoReset = true;
			m_CheckScriptTime.Elapsed += m_CheckScriptTime_Elapsed;
			m_CheckScriptTime.Enabled = false;
		}
	}

	private int RunCode(long input, long output)
	{
		try
		{
			if (isNeedCompile)
			{
				Debugger.Log(0, null, "ScriptCom:开始编译");
				MutexCompileCode();
			}
			if (bStartCheck)
			{
				bool updateCode = false;
				if (!objScriptSupport.LoadExternAssembly(ref updateCode, m_nModuleID, () =>
				{
					objScriptSupport.SetImageIoName(objImageDict);
					objScriptSupport.SetRoiBoxIoName(objRoiBoxDict);
					objScriptSupport.SetAnnulusIoName(objAnnulusDict);
					objScriptSupport.SetPolygonIoName(objPolygonDict);
					objScriptSupport.SetPointIoName(objPointDict);
					objScriptSupport.SetLineIoName(objLineDict);
					objScriptSupport.SetFixtureIoName(objFixtureDict);
					objScriptSupport.SetCircleIoName(objCircleDict);
					objScriptSupport.SetRectIoName(objRectDict);
					objScriptSupport.SetEllipseIoName(objEllipseDict);
				}))
				{
					LogHelper.Error("LoadExternAssembly error", m_nModuleID);
					return -536870911;
				}
			}
			bool flag = objScriptSupport.CodeRun(input, output, m_nModuleID);
			if (!flag)
			{
				LogHelper.Error("Code run error", m_nModuleID);
			}
			return (!flag) ? (-536870911) : 0;
		}
		catch (Exception ex)
		{
			LogHelper.Error("RunCode is error " + ex.ToString(), m_nModuleID);
			return -536870911;
		}
	}

	private void MutexCompileCode(bool isFromLoad = false)
	{
		lock (objLock)
		{
			if (isNeedCompile)
			{
				if (CompileCode(isFromLoad))
				{
					objScriptSupport.SetImageIoName(objImageDict);
					objScriptSupport.SetRoiBoxIoName(objRoiBoxDict);
					objScriptSupport.SetAnnulusIoName(objAnnulusDict);
					objScriptSupport.SetPolygonIoName(objPolygonDict);
					objScriptSupport.SetPointIoName(objPointDict);
					objScriptSupport.SetLineIoName(objLineDict);
					objScriptSupport.SetFixtureIoName(objFixtureDict);
					objScriptSupport.SetCircleIoName(objCircleDict);
					objScriptSupport.SetRectIoName(objRectDict);
					objScriptSupport.SetEllipseIoName(objEllipseDict);
				}
				isNeedCompile = false;
			}
			else
			{
				Debugger.Log(0, null, "ShellTEST.isNeedCompile is false.id:" + m_nModuleID);
			}
		}
	}

	private void m_CheckScriptTime_Elapsed(object sender, ElapsedEventArgs e)
	{
		if (!bStartCheck)
		{
			return;
		}
		string text = ShellModulePath + $"UserScript\\UserScript_{m_nModuleID}\\UserScript.cs";
		if (File.Exists(text))
		{
			FileInfo fileInfo = new FileInfo(text);
			DateTime lastWriteTime = fileInfo.LastWriteTime;
			if (lastWriteTime.Subtract(objLastWriteTime).TotalSeconds > 2.0)
			{
				objLastWriteTime = lastWriteTime;
				strShellContent = File.ReadAllText(text, Encoding.UTF8);
				ScriptNativeMethods.ReportData(m_nModuleID, 255, 0);
			}
		}
	}

	private ArrayList GetRefrences()
	{
		try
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
				if (x.Name.Contains("Script.Methods.dll"))
				{
					x.Type = "3";
				}
				if (x.Name.Contains("mscorlib.dll") || x.Name.Contains("System.dll") || x.Name.Contains("System.Core.dll") || x.Name.Contains("System.Windows.Forms.dll"))
				{
					x.Type = "0";
				}
				if (x.Type == "3")
				{
					arrayRefrences.Add(ShellModulePath + x.Name);
				}
				else if (x.Type == "4")
				{
					arrayRefrences.Add(ShellModulePath + "DLL\\" + x.Name);
				}
				else
				{
					arrayRefrences.Add(x.Name);
				}
			});
		}
		catch (Exception ex)
		{
			Debugger.Log(0, null, "ShellTEST.GetRefrences is false.id:" + m_nModuleID + ":" + ex.ToString());
		}
		return arrayRefrences;
	}

	private bool CompileCode(bool isFromLoad = false)
	{
		try
		{
			if (string.IsNullOrEmpty(strShellContent))
			{
				LoadDefaultScript();
			}
			bool result = objScriptSupport.Compile(strShellContent, IsUsePropertyMode ? GenerateUserPropertyCs.Instance.GeneralPropertyCode(objInputIoInfo, objOuputIoInfo) : "", GetRefrences(), out var myResut, compileDebug: false, m_nModuleID, isFromLoad);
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
			Debugger.Log(0, null, "ShellTEST.ScriptCom:process:" + m_nModuleID + ":" + strCompileError);
			WriteCodeToSln();
			SetPropertyToScriptSol();
			return result;
		}
		catch (Exception ex)
		{
			LogHelper.Error("CompileCode error,excepton:" + ex.ToString());
			Debugger.Log(0, null, "ShellTEST.CompileCode is false.id:" + m_nModuleID + ":" + ex.ToString());
			return false;
		}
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
				if (string.IsNullOrEmpty(array[i]))
				{
					continue;
				}
				string[] array2 = array[i].Split(':');
				if (array2.Length >= 2)
				{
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

	private void WriteCodeToSln()
	{
		string text = ShellModulePath + $"UserScript\\UserScript_{m_nModuleID}\\UserScript.cs";
		if (File.Exists(text))
		{
			using (StreamWriter streamWriter = new StreamWriter(text, append: false, Encoding.UTF8))
			{
				streamWriter.Write(strShellContent);
			}
			FileInfo fileInfo = new FileInfo(text);
			objLastWriteTime = fileInfo.LastWriteTime;
		}
	}

	private void GetSetRefrencesToScript(string refrencs)
	{
		GetRefrencesFromStr(refrencs);
		SetRefrenceToScriptSol();
	}

	private void SetPropertyToScriptSol()
	{
		if (!IsUsePropertyMode)
		{
			return;
		}
		string path = ShellModulePath + $"UserScript\\UserScript_{m_nModuleID}\\UserProperty.cs";
		if (!File.Exists(path) || (objInputIoInfo.Count <= 0 && objOuputIoInfo.Count <= 0))
		{
			return;
		}
		string s = GenerateUserPropertyCs.Instance.GeneralPropertyCode(objInputIoInfo, objOuputIoInfo);
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		using FileStream fileStream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite);
		fileStream.SetLength(0L);
		fileStream.Write(bytes, 0, bytes.Length);
		fileStream.Flush(flushToDisk: true);
	}

	private void SetRefrenceToScriptSol()
	{
		string text = ShellModulePath + $"UserScript\\UserScript_{m_nModuleID}\\UserScript_{m_nModuleID}.csproj";
		if (!File.Exists(text) || listRefrences.Count <= 0)
		{
			return;
		}
		try
		{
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
		catch (Exception ex)
		{
			LogHelper.Error("SetRefrenceToScriptSol is exception:" + ex.ToString(), m_nModuleID);
		}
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
}
