using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using System.Xml;
using System.Xml.Linq;
using Newtonsoft.Json;
using SunEyeVision.UIHelper.Extern;
using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Highlighting.Xshd;
using Microsoft.Win32;
using SunEyeVision.PasswordWindowUI;
using SunEyeVision.Controls;
using SunEyeVision.Controls.Utility;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility;
using SunEyeVision.Utility.SingleInstance;

namespace SunEyeVision.GlobalScriptUI;

public partial class MainWindow : BaseWindow, IComponentConnector
{
	private const int DATA_MAX_VALUE = 5242880;

	private const int GET_GLOBALSCRIPT_INFOMATION_COMMAND = 4020;

	private const int SET_GLOBALSCRIPT_INFORMATION_COMMAND = 4021;

	private const int GET_COMPLIE_RESULT_COMMAND = 4022;

	private const int SET_GLOBALSCRIPT_REFRENCES_COMMAND = 4023;

	private const int SET_GLOBALSCRIPT_SAVE_COMMAND = 4024;

	private ShellRun _objShellRun = new ShellRun();

	public string[] strCompileError = new string[4] { "LanguageCompileCreateObjectError", "LanguageCompileMissFunctionError", "LanguageCompileExecuteError", "LanguageCompileExeception" };

	public ShellType _globalScriptShellType = ShellType.Charp;

	private string appBaseDirectory = "";

	private DelegateCommand _openHelpCommand;

	public static int count = 0;

	private readonly string fileName = CurrentPathHelper.Instance.GetCurrentPath() + "GlobalScript\\GlobalScript.cs";

	private bool hasConfirmed = false;


	public ShellRun ObjShellRun
	{
		get
		{
			return _objShellRun;
		}
		set
		{
			if (_objShellRun != value)
			{
				_objShellRun = value;
			}
		}
	}

	public ShellType GlobalScriptShellType
	{
		get
		{
			return _globalScriptShellType;
		}
		set
		{
			if (_globalScriptShellType != value)
			{
				_globalScriptShellType = value;
			}
			_objShellRun.IsCsharp = value == ShellType.Charp;
		}
	}

	public string FileFullFilter
	{
		get
		{
			if (GlobalScriptShellType == ShellType.Charp)
			{
				return "Visual C# source files(*.cs)|*.cs";
			}
			return "Python source files(*.py)|*.py";
		}
	}

	public string FileNameFilter
	{
		get
		{
			if (GlobalScriptShellType == ShellType.Charp)
			{
				return "(*.cs) | *.cs";
			}
			return "(*.py) | *.py";
		}
	}

	public string FileExternName
	{
		get
		{
			if (GlobalScriptShellType == ShellType.Charp)
			{
				return "cs";
			}
			return "py";
		}
	}

	public string AppBaseDirectory
	{
		get
		{
			if (string.IsNullOrEmpty(appBaseDirectory))
			{
				if (CSevObjectBase.GetIsSDKMode())
				{
					Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
					Assembly assembly = assemblies.FirstOrDefault((Assembly x) => x.FullName.Contains("SunEyeVision.GlobalScript"));
					if (assembly != null)
					{
						string location = assembly.Location;
						location = location.Substring(0, location.LastIndexOf('\\') + 1);
						appBaseDirectory = location;
					}
				}
				else
				{
					appBaseDirectory = AppDomain.CurrentDomain.BaseDirectory + "GlobalScript\\";
				}
			}
			return appBaseDirectory;
		}
	}

	public DelegateCommand OpenHelpCommand
	{
		get
		{
			if (_openHelpCommand == null)
			{
				_openHelpCommand = new DelegateCommand(ExecuteOpenHelp);
			}
			return _openHelpCommand;
		}
	}

	public event PreCompileHandler PreCompileEvent;

	public event ExcuteHandle ExcuteEvent;

	public event SetParameterHandle SetParameterEvent;

	public event EventHandler TextChanged;

	private void ExecuteOpenHelp()
	{
		string text = $"{CurrentPathHelper.Instance.GetCurrentPath()}\\\\myLibs\\GlobalToolResource\\\\ToolItemInfo.xml";
		if (!File.Exists(text))
		{
			text = $"{CurrentPathHelper.Instance.GetCurrentPath()}\\\\GlobalToolResource\\\\ToolItemInfo.xml";
		}
		HelpDocumentUtil.OpenHelpDocument(text);
	}

	public MainWindow()
	{
		InitializeComponent();
		DataContext = _objShellRun;
		Loaded -= MainWindow_Loaded;
		Loaded += MainWindow_Loaded;
		((TextEditor)tbContent).TextChanged -= Text_Changed;
		((TextEditor)tbContent).TextChanged += Text_Changed;
	}

	private void Text_Changed(object sender, EventArgs e)
	{
		if (TextChanged != null)
		{
			TextChanged(sender, e);
		}
	}

	protected void MainWindow_Loaded(object sender, RoutedEventArgs e)
	{
		Closing -= MainWindow_Closing;
		Closing += MainWindow_Closing;
		((TextEditor)tbContent).Document.FileName = fileName;
		hasConfirmed = false;
		count = 0;
		if (GlobalScriptShellType == ShellType.Python)
		{
			initTextEdit();
		}
		GlobalScriptShellType = ShellType.Charp;
	}

	private void initTextEdit()
	{
		string name = Assembly.GetExecutingAssembly().GetName().Name + ".Python-Mode.xshd";
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		using (Stream input = executingAssembly.GetManifestResourceStream(name))
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(input);
			XshdSyntaxDefinition val = HighlightingLoader.LoadXshd((XmlReader)xmlTextReader);
			tbPyContent.SyntaxHighlighting = HighlightingLoader.Load(val, (IHighlightingDefinitionReferenceResolver)(object)HighlightingManager.Instance);
		}
		tbPyContent.Encoding = Encoding.GetEncoding("GB2312");
	}

	public void UpdateShellContent(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		try
		{
			((TextEditor)tbContent).Text = File.ReadAllText(path, Encoding.UTF8);
		}
		catch
		{
			LogHelper.objLog.Error("update shell content is error,path:" + path);
		}
	}

	public bool AnalysisInfo(string str)
	{
		try
		{
			if (str == null)
			{
				return false;
			}
			JsonInfo jsonInfo = JsonConvert.DeserializeObject<JsonInfo>(str);
			LogHelper.objLog.Info("Analysis input command:" + str);
			switch (jsonInfo.head.command)
			{
			case 4020:
				_objShellRun.Clear();
				_objShellRun.CodeFileName = jsonInfo.body.filePath;
				if (_objShellRun.CodeFileName != null && File.Exists(_objShellRun.CodeFileName))
				{
					((TextEditor)tbContent).Text = File.ReadAllText(_objShellRun.CodeFileName);
					File.Delete(_objShellRun.CodeFileName);
				}
				if (jsonInfo.body.password == null || jsonInfo.body.password == "")
				{
					_objShellRun.IsPasswordEnabled = false;
				}
				else
				{
					_objShellRun.IsPasswordEnabled = true;
					_objShellRun.Password = jsonInfo.body.password;
				}
				LogHelper.objLog.Info("Has password:" + _objShellRun.IsPasswordEnabled);
				if (!string.IsNullOrEmpty(jsonInfo.body.refrences))
				{
					try
					{
						_objShellRun.RefrencesList = JsonConvert.DeserializeObject<List<ShellRefrences>>(jsonInfo.body.refrences);
						tbContent.SetListAssembly(_objShellRun.RefrencesList);
					}
					catch (Exception ex)
					{
						LogHelper.objLog.Error("Deserialize json is error:" + ex.ToString());
					}
				}
				break;
			case 4022:
			{
				string filePath = jsonInfo.body.filePath;
				if (!File.Exists(filePath))
				{
					return false;
				}
				string resultInfo = File.ReadAllText(filePath);
				Array.ForEach(strCompileError, (string x) =>
				{
					if (resultInfo.Contains(x))
					{
						resultInfo = resultInfo.Replace(x, LanguageHelper.GetLang(x));
					}
				});
				tbResultInfo.Dispatcher.Invoke(() =>
				{
					tbResultInfo.Text = resultInfo.ToString();
				});
				LogHelper.objLog.Info("Compile Result:" + resultInfo);
				File.Delete(filePath);
				break;
			}
			}
			return true;
		}
		catch (Exception ex2)
		{
			LogHelper.objLog.Error("AnalysisInfo is error:" + ex2.ToString());
			LogHelper.objLog.Error("AnalysisInfo is:" + str);
			return false;
		}
	}

	protected void MainWindow_Closing(object sender, CancelEventArgs e)
	{
		Hide();
		e.Cancel = true;
		LogHelper.objLog.Info("Window hide");
		Owner?.Focus();
	}

	public override void OnApplyTemplate()
	{
		ShowInTaskbar = false;
		base.OnApplyTemplate();
	}

	public override void Show()
	{
		((TextEditor)tbContent).Document.FileName = fileName;
		hasConfirmed = false;
		LogHelper.objLog.Info("Window show");
		OnPropertyChanged("MaximizeTip");
		OnPropertyChanged("CloseTip");
		base.Show();
	}

	public void Unable()
	{
		tbContent.UnEnable();
		btnCompile.IsEnabled = false;
		btnExample.IsEnabled = false;
		btnExcute.IsEnabled = false;
		btnEnablePermissions.IsEnabled = false;
		btnInport.IsEnabled = false;
		btnExport.IsEnabled = false;
		btnConfirm.IsEnabled = false;
		LogHelper.objLog.Info("Set GlobalScript Window Unable");
	}

	public void Enable()
	{
		tbContent.Enable();
		btnCompile.IsEnabled = true;
		btnExample.IsEnabled = true;
		btnExcute.IsEnabled = true;
		btnEnablePermissions.IsEnabled = true;
		btnInport.IsEnabled = true;
		btnExport.IsEnabled = true;
		btnConfirm.IsEnabled = true;
		LogHelper.objLog.Info("Set GlobalScript Window Enable");
	}

	private void btnExample_Click(object sender, RoutedEventArgs e)
	{
		Dispatcher.Invoke(() =>
		{
			try
			{
				string text = "";
				OpenFileDialog openFileDialog = new OpenFileDialog();
				string lang = LanguageHelper.GetLang("GloblScript_SampleLang");
				if (string.IsNullOrEmpty(lang))
				{
					openFileDialog.InitialDirectory = CurrentPathHelper.Instance.GetCurrentPath() + "GlobalScript\\Samples";
				}
				else
				{
					openFileDialog.InitialDirectory = CurrentPathHelper.Instance.GetCurrentPath() + "GlobalScript\\Samples\\" + lang;
				}
				openFileDialog.Filter = FileNameFilter;
				if (openFileDialog.ShowDialog() == true)
				{
					text = openFileDialog.FileName;
					string text2 = text.Substring(text.LastIndexOf('.') + 1);
					if (FileExternName != text2)
					{
						SevMessageBox.Show(LanguageHelper.GetLang("示例代码导入失败") + "!", MessageIcons.Error);
					}
					else
					{
						try
						{
							FileInfo fileInfo = new FileInfo(text);
							if (fileInfo.Length > 5242880)
							{
								SevMessageBox.Show("Lang_FileTooLarge", MessageIcons.Error);
								return;
							}
							((TextEditor)tbContent).Text = File.ReadAllText(text, Encoding.UTF8);
						}
						catch (Exception ex)
						{
							SevMessageBox.Show(LanguageHelper.GetLang("示例代码导入失败") + ":" + ex.Message, MessageIcons.Error);
							LogHelper.objLog.Error(ex.Message);
							return;
						}
						SevMessageBox.Show(LanguageHelper.GetLang("Lang_ExampleCodeLoadSuc"), MessageIcons.Ok);
						Compile();
					}
				}
			}
			catch (Exception ex2)
			{
				LogHelper.objLog.Error(ex2.ToString());
			}
		});
	}

	private void btnInport_Click(object sender, RoutedEventArgs e)
	{
		Dispatcher.Invoke(() =>
		{
			try
			{
				string text = "";
				OpenFileDialog openFileDialog = new OpenFileDialog
				{
					Filter = FileNameFilter
				};
				string initPath = GetInitPath();
				if (initPath != null)
				{
					openFileDialog.InitialDirectory = initPath;
				}
				if (openFileDialog.ShowDialog() == true)
				{
					text = openFileDialog.FileName;
					SaveInitPath(text);
					string text2 = text.Substring(text.LastIndexOf('.') + 1);
					if (FileExternName != text2)
					{
						SevMessageBox.Show("Lang_ShellFmtErr", MessageIcons.Error);
					}
					else
					{
						try
						{
							FileInfo fileInfo = new FileInfo(text);
							if (fileInfo.Length > 5242880)
							{
								SevMessageBox.Show("Lang_FileTooLarge", MessageIcons.Error);
								return;
							}
							((TextEditor)tbContent).Text = File.ReadAllText(text, Encoding.UTF8);
						}
						catch (Exception ex)
						{
							SevMessageBox.Show(LanguageHelper.GetLang("脚本代码导入失败") + ":" + ex.Message, MessageIcons.Error);
							return;
						}
						SevMessageBox.Show(LanguageHelper.GetLang("Lang_ShellCodeLoadSuc"), MessageIcons.Ok);
						Compile();
					}
				}
			}
			catch (Exception ex2)
			{
				LogHelper.objLog.Info(ex2.ToString());
			}
		});
	}

	private void btnExport_Click(object sender, RoutedEventArgs e)
	{
		Dispatcher.Invoke(() =>
		{
			try
			{
				string text = ((TextEditor)tbContent).Text;
				if (string.IsNullOrWhiteSpace(text))
				{
					SevMessageBox.Show("Lang_ShellEditfst", MessageIcons.Error);
				}
				else
				{
					SaveFileDialog saveFileDialog = new SaveFileDialog
					{
						Filter = FileFullFilter,
						RestoreDirectory = true
					};
					string initPath = GetInitPath();
					if (initPath != null)
					{
						saveFileDialog.InitialDirectory = initPath;
					}
					if (saveFileDialog.ShowDialog() == true)
					{
						try
						{
							string text2 = "temp.cs";
							using (TextWriter textWriter = File.CreateText(text2))
							{
								textWriter.Write(text);
								textWriter.Flush();
							}
							string text3 = saveFileDialog.FileName;
							SaveInitPath(text3);
							if (File.Exists(text3))
							{
								FileInfo fileInfo = new FileInfo(text3);
								if (fileInfo.Attributes.ToString().IndexOf("ReadOnly") != -1)
								{
									fileInfo.Attributes = FileAttributes.Normal;
								}
								File.Delete(text3);
							}
							string directoryName = Path.GetDirectoryName(text3);
							if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
							{
								Directory.CreateDirectory(directoryName);
							}
							File.Copy(text2, text3, overwrite: true);
							File.Delete(text2);
						}
						catch (Exception ex)
						{
							SevMessageBox.Show(LanguageHelper.GetLang("脚本代码导出失败") + ":" + ex.Message, MessageIcons.Error);
							return;
						}
						SevMessageBox.Show(LanguageHelper.GetLang("Lang_ShellCodeOutPSuc"), MessageIcons.Ok);
					}
				}
			}
			catch (Exception ex2)
			{
				LogHelper.objLog.Error(ex2.ToString());
			}
		});
	}

	private void btnEnablePermissions_Click(object sender, RoutedEventArgs e)
	{
		Dispatcher.Invoke(() =>
		{
			try
			{
				PasswordSetWindow passwordSetWindow = new PasswordSetWindow();
				passwordSetWindow.ShowDialog();
				if (passwordSetWindow.IsPasswordOK)
				{
					_objShellRun.Password = passwordSetWindow.Password;
					_objShellRun.IsPasswordEnabled = true;
					SetPasswordParameter();
				}
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error(ex.ToString());
			}
		});
	}

	private void btnCancelPermissions_Click(object sender, RoutedEventArgs e)
	{
		Dispatcher.Invoke(() =>
		{
			try
			{
				PasswordCheckWindow passwordCheckWindow = new PasswordCheckWindow();
				passwordCheckWindow.OriginalPassword = _objShellRun.Password;
				passwordCheckWindow.ShowDialog();
				if (passwordCheckWindow.IsPasswordOK)
				{
					_objShellRun.IsPasswordEnabled = false;
					_objShellRun.Password = null;
					SetPasswordParameter();
				}
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error(ex.Message);
			}
		});
	}

	private void tbContent_TextChanged(object sender, EventArgs e)
	{
		try
		{
			_objShellRun.TargetValue = ((TextEditor)tbContent).Text;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error(ex.Message);
		}
	}

	private void tbPyContent_TextChanged(object sender, EventArgs e)
	{
		try
		{
			_objShellRun.TargetValue = tbPyContent.Text;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error(ex.Message);
		}
	}

	private void MenuItem_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			tbResultInfo.Clear();
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error(ex.Message);
		}
	}

	private void btnCompile_Click(object sender, RoutedEventArgs e)
	{
		Dispatcher.Invoke(() =>
		{
			try
			{
				Compile();
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error(ex.Message);
			}
		});
	}

	public void SetPasswordParameter()
	{
		count++;
		JsonInfo jsonInfo = new JsonInfo
		{
			head = new Head
			{
				command = 4021,
				description = "reserved",
				type = "request",
				seqId = count
			},
			body = new Body
			{
				password = _objShellRun.Password
			}
		};
		Task.Run(() =>
		{
			string parameter = JsonConvert.SerializeObject(jsonInfo);
			SetParameter(parameter);
		});
	}

	private int SetParameter(string str)
	{
		int result = -1;
		try
		{
			result = ServerSDKManager.serverSDKManager.mGlobalModuleManager.GlobalSetParams(str);
		}
		catch (SevCoreException ex)
		{
			LogHelper.objLog.Error(ex.errorMessage);
		}
		return result;
	}

	public int GetShellParamer()
	{
		string respParamters = null;
		count++;
		JsonInfo jsonInfo = new JsonInfo
		{
			head = new Head
			{
				command = 4020,
				description = "reserved",
				type = "request",
				seqId = count
			}
		};
		string reqParamters = JsonConvert.SerializeObject(jsonInfo);
		try
		{
			int num = ServerSDKManager.serverSDKManager.mGlobalModuleManager.GlobalGetParams(reqParamters, ref respParamters);
		}
		catch (SevCoreException vmException)
		{
			ShowMessage.ShowSevExceptionMessage(vmException);
			return -1;
		}
		AnalysisInfo(respParamters);
		InitUIData();
		return 0;
	}

	private void Compile()
	{
		Dispatcher.Invoke(() =>
		{
			tbResultInfo.Clear();
		});
		string result = null;
		EnsureScriptWorkDirectory();
		if (File.Exists(fileName))
		{
			File.Delete(fileName);
		}
		((TextEditor)tbContent).Save(fileName);
		count++;
		JsonInfo jsonInfo = new JsonInfo
		{
			head = new Head
			{
				command = 4021,
				description = "reserved",
				type = "request",
				seqId = count
			},
			body = new Body
			{
				filePath = fileName,
				password = _objShellRun.Password
			}
		};
		string info = JsonConvert.SerializeObject(jsonInfo);
		Task.Run(() =>
		{
			PreCompile(info, out result);
		});
	}

	private void PreCompile(string str, out string result)
	{
		if (SetParameter(str) != 0)
		{
			result = null;
			return;
		}
		string rst = null;
		count++;
		JsonInfo jsonInfo = new JsonInfo
		{
			head = new Head
			{
				command = 4022,
				description = "reserved",
				type = "request",
				seqId = count
			}
		};
		string reqParamters = JsonConvert.SerializeObject(jsonInfo);
		int num = 0;
		while (num < 8)
		{
			num++;
			Thread.Sleep(500);
			try
			{
				ServerSDKManager.serverSDKManager.mGlobalModuleManager.GlobalGetParams(reqParamters, ref rst);
			}
			catch (SevCoreException ex)
			{
				SevMessageBox.Show(ex.errorMessage, MessageIcons.Error);
				break;
			}
			bool isReusltOk = false;
			Dispatcher.Invoke(() =>
			{
				if (IfResultOK(rst))
				{
					isReusltOk = true;
				}
			});
			if (isReusltOk)
			{
				break;
			}
		}
		result = rst;
	}

	public bool IfResultOK(string result)
	{
		if (result == null)
		{
			return false;
		}
		if (File.Exists(fileName))
		{
			File.Delete(fileName);
		}
		if (AnalysisInfo(result))
		{
			_objShellRun.CodeFileName = fileName;
			return true;
		}
		return false;
	}

	private bool IsCompileResultOK(string ret)
	{
		if (!string.IsNullOrWhiteSpace(ret))
		{
			try
			{
				string[] array = ret.Split('\r');
				ret = array[0].TrimEnd();
				if (ret.Contains("Compile complete --") && ret.EndsWith("Warnings") && ret.Contains("Errors"))
				{
					int num = ret.LastIndexOf("-");
					int num2 = ret.IndexOf("Errors");
					string value = ret.Substring(num + 1, num2 - num - 1);
					if (Convert.ToInt32(value) == 0)
					{
						return true;
					}
					return false;
				}
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error(ex.Message);
				return false;
			}
		}
		return false;
	}

	private void btnExcute_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			ExcuteEvent?.Invoke();
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error(ex.Message);
		}
	}

	private void btnConfirm_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			Compile();
			Task.Run(() =>
			{
				try
				{
					int num = 0;
					bool isClosed = false;
					while (num < 30)
					{
						num++;
						Thread.Sleep(150);
						Dispatcher.Invoke(() =>
						{
							if (tbResultInfo.Text != null && !(tbResultInfo.Text == "") && IsCompileResultOK(tbResultInfo.Text))
							{
								hasConfirmed = true;
								Close();
								isClosed = true;
							}
						});
						if (isClosed)
						{
							break;
						}
					}
				}
				catch (Exception ex2)
				{
					LogHelper.objLog.Error(ex2.Message);
				}
			});
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error(ex.Message);
		}
	}

	public void InitUIData()
	{
		if (GlobalScriptShellType == ShellType.Charp)
		{
			((TextEditor)tbContent).Text = _objShellRun.TargetValue;
		}
		else if (GlobalScriptShellType == ShellType.Python)
		{
			tbPyContent.Text = _objShellRun.TargetValue;
		}
	}

	public string GetInitPath()
	{
		string text = null;
		string opendialogtype = "GlobalScript";
		text = GetOpenDialogPath(opendialogtype);
		if (text == null)
		{
			return null;
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(text);
		if (directoryInfo.Exists)
		{
			return text;
		}
		return null;
	}

	public string GetOpenDialogPath(string opendialogtype)
	{
		try
		{
			XDocument xDocument = XDocument.Load(ConfigurationHelper.GetConfig("ApplicationName") + ".cfg");
			if (xDocument == null)
			{
				return null;
			}
			XElement element = GetElement(xDocument, "OpenDialogPath", opendialogtype);
			if (element == null)
			{
				return null;
			}
			string value = element.Value;
			if (Directory.Exists(value))
			{
				return value;
			}
			return null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private XElement GetElement(XDocument xDoc, string nodeName, string propertyName)
	{
		if (xDoc.Root == null)
		{
			return null;
		}
		return xDoc.Root.Elements().SingleOrDefault((XElement p) => p.Name == nodeName)?.Elements().SingleOrDefault((XElement p) => p.Name == propertyName);
	}

	public void SaveInitPath(string path)
	{
		if (string.IsNullOrEmpty(path) || !File.Exists(path))
		{
			return;
		}
		string directoryName = Path.GetDirectoryName(path);
		if (directoryName != null)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(directoryName);
			if (directoryInfo.Exists)
			{
				string opendialogtype = "GlobalScript";
				SaveOpenDialogPath(opendialogtype, directoryName);
			}
		}
	}

	public void SaveOpenDialogPath(string opendialogtype, string path)
	{
		try
		{
			if (!Directory.Exists(path))
			{
				return;
			}
			XDocument xDocument = XDocument.Load(ConfigurationHelper.GetConfig("ApplicationName") + ".cfg");
			if (xDocument != null)
			{
				XElement element = GetElement(xDocument, "OpenDialogPath", opendialogtype);
				if (element != null)
				{
					element.Value = path;
					ConfigurationHelper.SaveConfig(xDocument);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("Save recent solutions error." + ex.Message);
		}
	}

	private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		MouseWheelEventArgs e2 = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta);
		e2.RoutedEvent = UIElement.MouseWheelEvent;
		e2.Source = sender;
		scrollViewer.RaiseEvent(e2);
	}

	private void pscrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		MouseWheelEventArgs e2 = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta);
		e2.RoutedEvent = UIElement.MouseWheelEvent;
		e2.Source = sender;
		pscrollViewer.RaiseEvent(e2);
	}

	private void BtnEditAssembly_Click(object sender, RoutedEventArgs e)
	{
		if (_objShellRun.RefrencesList == null || _objShellRun.RefrencesList.Count == 0)
		{
			_objShellRun.RefrencesList = new List<ShellRefrences>();
			_objShellRun.RefrencesList.Add(new ShellRefrences
			{
				Name = "mscorlib.dll",
				refrencesType = RefrencesType.System
			});
			_objShellRun.RefrencesList.Add(new ShellRefrences
			{
				Name = "System.dll",
				refrencesType = RefrencesType.System
			});
			_objShellRun.RefrencesList.Add(new ShellRefrences
			{
				Name = "System.Core.dll",
				refrencesType = RefrencesType.System
			});
			_objShellRun.RefrencesList.Add(new ShellRefrences
			{
				Name = "System.Drawing.dll",
				refrencesType = RefrencesType.System
			});
			// 默认引用清单：原厂列的是厂商程序集（VM.GlobalScript.Methods / VM.Core / VMControls.* /
			// iMVS-6000PlatformSDKCS / 工具 Cs），本产品按命名中立统一为 SunEyeVision.* 并平铺在程序目录，
			// 这里改成实际部署的中性程序集名（工具 Cs 在各自 Module(sp) 目录下，不作为脚本编译引用）。
			_objShellRun.RefrencesList.Add(new ShellRefrences
			{
				Name = "System.Windows.Forms.dll",
				refrencesType = RefrencesType.System
			});
			_objShellRun.RefrencesList.Add(new ShellRefrences
			{
				Name = "SunEyeVision.GlobalScript.dll",
				refrencesType = RefrencesType.GlobalScript
			});
			_objShellRun.RefrencesList.Add(new ShellRefrences
			{
				Name = "SunEyeVision.PlatformSDKCS.dll",
				refrencesType = RefrencesType.GlobalScript
			});
			_objShellRun.RefrencesList.Add(new ShellRefrences
			{
				Name = "Newtonsoft.Json.dll",
				refrencesType = RefrencesType.GlobalScript
			});
			_objShellRun.RefrencesList.Add(new ShellRefrences
			{
				Name = "SunEyeVision.Core.dll",
				refrencesType = RefrencesType.Core
			});
			_objShellRun.RefrencesList.Add(new ShellRefrences
			{
				Name = "SunEyeVision.PlatformSDKCS.dll",
				refrencesType = RefrencesType.Platform
			});
			_objShellRun.RefrencesList.Add(new ShellRefrences
			{
				Name = "SunEyeVision.Controls.BaseInterface.dll",
				refrencesType = RefrencesType.Core
			});
			_objShellRun.RefrencesList.Add(new ShellRefrences
			{
				Name = "SunEyeVision.Controls.Interface.dll",
				refrencesType = RefrencesType.Core
			});
			_objShellRun.RefrencesList.Add(new ShellRefrences
			{
				Name = "SunEyeVision.Controls.RenderInterface.dll",
				refrencesType = RefrencesType.Core
			});
		}
		RefrenceEditUI refrenceEditUI = new RefrenceEditUI(_objShellRun.RefrencesList, ScriptType.GlobalScript);
		if (refrenceEditUI.ShowDialog() == true)
		{
			_objShellRun.RefrencesList = refrenceEditUI.RefrencesList.ToList();
			SetParameterRefrences(JsonConvert.SerializeObject(_objShellRun.RefrencesList));
			string text = tbContent.SetListAssembly(_objShellRun.RefrencesList, isCompare: false);
			if (!string.IsNullOrEmpty(text))
			{
				SevMessageBox.Show(LanguageHelper.GetLang("Lang_AssemblyEmpty") + "\r\n" + text, MessageButtons.Normal, MessageIcons.Warning);
			}
		}
	}

	private void BtnSave_Click(object sender, RoutedEventArgs e)
	{
		EnsureScriptWorkDirectory();
		if (File.Exists(fileName))
		{
			File.Delete(fileName);
		}
		((TextEditor)tbContent).Save(fileName);
		count++;
		JsonInfo jsonInfo = new JsonInfo
		{
			head = new Head
			{
				command = 4024,
				description = "reserved",
				type = "request",
				seqId = count
			},
			body = new Body
			{
				filePath = fileName,
				password = _objShellRun.Password
			}
		};
		string parameter = JsonConvert.SerializeObject(jsonInfo);
		if (SetParameter(parameter) == 0)
		{
			SevMessageBox.Show(LanguageHelper.GetLang("Lang_SaveSuccess"), MessageIcons.Ok, MessageButtons.NoButton, 1500u);
		}
	}

	public void SetParameterRefrences(string serialString)
	{
		count++;
		JsonInfo jsonInfo = new JsonInfo
		{
			head = new Head
			{
				command = 4023,
				description = "reserved",
				type = "request",
				seqId = count
			},
			body = new Body
			{
				refrences = serialString
			}
		};
		Task.Run(() =>
		{
			string parameter = JsonConvert.SerializeObject(jsonInfo);
			SetParameter(parameter);
		});
	}

	private void BtnOpen_Click(object sender, RoutedEventArgs e)
	{
		string text = AppBaseDirectory + "GlobalUserScript\\";
		LogHelper.objLog.Error("AppBaseDirectory:" + text);
		if (Directory.Exists(text))
		{
			Process.Start("explorer.exe", text);
		}
	}


	/// <summary>
	/// 保证脚本工作目录存在。
	/// 原厂部署自带 <c>GlobalScript\</c> 目录（当前脚本源码与编译产物都在这里），
	/// 本产品部署不带该目录，按需创建，路径口径与原厂一致。
	/// </summary>
	private void EnsureScriptWorkDirectory()
	{
		string directory = Path.GetDirectoryName(fileName);
		if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
		{
			Directory.CreateDirectory(directory);
		}
	}
}
