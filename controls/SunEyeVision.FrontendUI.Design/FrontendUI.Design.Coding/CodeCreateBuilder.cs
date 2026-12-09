using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using System.Xml;
using SunEyeVision.Data;
using SunEyeVision.Log;
using SunEyeVision.Frontend.Base.Interface;
using SunEyeVision.Frontend.Base.Utility;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.Util;
using SunEyeVision.CodeBuild;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Design.Coding;

internal class CodeCreateBuilder : NotifyPropertyChangedBase
{
	private const string _CompileDefeatedTipsKey = "Compile Defeated";

	private const string _XamlNullKey = "{x:Null}";

	private string solutionPath = string.Empty;

	private string solutionName = string.Empty;

	private string projectName = string.Empty;

	private string iconPath = string.Empty;

	private string solutionType = string.Empty;

	private string SolutionName = $"release.{AppFileExtension.Solution}";

	private string tPath;

	private string sPath;

	private const string tempSFolder = ".\\TempSolution";

	private static string SubWindowCon = "${StandardHeader.C#}\r\nusing System;\r\nusing System.Windows;\r\n\r\nnamespace ${StandardNamespace}\r\n{\r\n    /// <summary>\r\n    /// [WinName].xaml\r\n    /// </summary>\r\n    public partial class [WinName]\r\n    {\r\n        public [WinName]()\r\n        {\r\n            InitializeComponent();\r\n            this.DataContext = AppDataCenter.CreateInstance();\r\n        }\r\n${MainWindow_CS_Part0}\r\n    }\r\n}";

	public bool _IsShowProgressMask;

	public string _ProgressMessage;

	private EditFrontendWindow fWindow;

	private Dictionary<string, int> dic_Control = new Dictionary<string, int>();

	private Dictionary<string, int> dic_Source = new Dictionary<string, int>();

	private Dictionary<string, string> spDic = new Dictionary<string, string>();

	private string projectType = string.Empty;

	private StringBuilder CsContent0 = new StringBuilder();

	private StringBuilder DesignerContent0 = new StringBuilder();

	private StringBuilder DesignerContent1 = new StringBuilder();

	public bool IsShowProgressMask
	{
		get
		{
			return _IsShowProgressMask;
		}
		set
		{
			if (_IsShowProgressMask != value)
			{
				_IsShowProgressMask = value;
				OnPropertyChanged("IsShowProgressMask");
			}
		}
	}

	public string ProgressMessage
	{
		get
		{
			return _ProgressMessage;
		}
		set
		{
			if (_ProgressMessage != value)
			{
				_ProgressMessage = value;
				OnPropertyChanged("ProgressMessage");
			}
		}
	}

	public ISevSolution Solution { get; internal set; }

	public void FrontCreateCode(EditFrontendWindow frontendWindow)
	{
		fWindow = frontendWindow;
		try
		{
			solutionPath = string.Empty;
			solutionName = string.Empty;
			projectName = string.Empty;
			iconPath = string.Empty;
			solutionType = string.Empty;
			GetExportInfoView getExportInfoView = new GetExportInfoView();
			if (getExportInfoView.ShowDialog() != true)
			{
				return;
			}
			solutionName = getExportInfoView.solutionName;
			iconPath = getExportInfoView.iconPath;
			solutionType = getExportInfoView.solutionType;
			solutionPath = getExportInfoView.solutionPath;
			projectType = getExportInfoView.projectType;
			projectName = solutionName;
			if (string.IsNullOrWhiteSpace(solutionName) || string.IsNullOrWhiteSpace(iconPath) || string.IsNullOrWhiteSpace(solutionType) || string.IsNullOrWhiteSpace(solutionPath))
			{
				return;
			}
			bool flag = true;
			string text = Path.Combine(solutionPath, solutionName, "Public_Release\\Solution");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			if (!Directory.Exists(".\\TempSolution"))
			{
				Directory.CreateDirectory(".\\TempSolution");
			}
			tPath = Path.GetFullPath(Path.Combine(".\\TempSolution", SolutionName));
			sPath = Path.Combine(text, SolutionName);
			if (!Solution.IsSolutionModified && !DocumentManager.Instance().NeedSave() && !string.IsNullOrWhiteSpace(Solution.SolutionPath))
			{
				if (Solution.SolutionPath != sPath && File.Exists(Solution.SolutionPath))
				{
					File.Copy(Solution.SolutionPath, sPath, overwrite: true);
				}
				try
				{
					DoCreateCode();
					return;
				}
				catch (Exception ex)
				{
					LogHelper.frontedLog.Error(ex);
					SevMessageBox.Show(ex.Message);
					return;
				}
			}
			Task.Run(() =>
			{
				try
				{
					fWindow.IsCodeCreating = true;
					Solution.ExportAs(tPath);
					File.Copy(tPath, sPath, overwrite: true);
					if (DocumentManager.Instance().SolutionDesignerBuffer != null)
					{
						byte[] buffer = DocumentManager.Instance().SolutionDesignerBuffer.GetBuffer();
						long length = DocumentManager.Instance().SolutionDesignerBuffer.Length;
						DocumentManager.Instance().SolutionDesignerBuffer = new MemoryStream(buffer, 0, (int)length, writable: true, publiclyVisible: true);
					}
				}
				catch (Exception ex3)
				{
					LogHelper.frontedLog.Error(ex3);
					SevMessageBox.Show(ex3.Message);
					fWindow.IsCodeCreating = false;
					return;
				}
				DoCreateCode();
			});
		}
		catch (Exception ex2)
		{
			LogHelper.frontedLog.Error(ex2);
			SevMessageBox.Show(ex2.Message);
		}
	}

	public void DoCreateCode(Action fun = null)
	{
		IsShowProgressMask = true;
		ProgressMessage = "Generating";
		AsyncCreateCode(fun);
	}

	private async void AsyncCreateCode(Action fun)
	{
		Task createCodeTask = Task.Factory.StartNew(() =>
		{
			BeginCreateCode();
			if (fun != null)
			{
				fun();
			}
		});
		await createCodeTask;
		ClearMask();
	}

	private void ClearMask()
	{
		fWindow.IsCodeCreating = false;
		IsShowProgressMask = false;
		ProgressMessage = null;
	}

	private void BeginCreateCode()
	{
		try
		{
			CopyModulesFolder();
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error(ex);
			SevMessageBox.Show(SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_CopyFolderFail") + Environment.NewLine + ex.Message);
			return;
		}
		if (projectType == "2")
		{
			CreateCodeWinform();
		}
		else
		{
			CreateCode();
		}
	}

	private void CopySDKReferenceFolder()
	{
		bool isHasDLModule = Solution.GetAllModule().Any((ISevModule x) => x.Name.StartsWith("DL"));
		(from x in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';')
			where x.Contains("MVDAlgorithmSDK\\Runtime\\")
			select x).ToList().ForEach((string x) =>
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(x);
			string to = Path.Combine(solutionPath, solutionName, "Public_Release\\PublicFile", fileNameWithoutExtension);
			CopyFolderWithFilter(x, to, isHasDLModule ? null : "cu");
		});
	}

	private List<string> GetAllModulePath()
	{
		ImvsSdkDefine.IMVS_MODULE_INFO_LIST? allModuleList = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllModuleList();
		List<string> list = new List<string>();
		if (allModuleList.HasValue && allModuleList.HasValue)
		{
			for (int i = 0; i < allModuleList.Value.nNum; i++)
			{
				ImvsSdkDefine.IMVS_MODULE_INFO iMVS_MODULE_INFO = allModuleList.Value.astModuleInfo[i];
				string name = SunEyeVision.Util.StringUtil.UTF8GetString(iMVS_MODULE_INFO.strModuleName);
				string pathByName = GetPathByName(name);
				if (!string.IsNullOrEmpty(pathByName))
				{
					list.Add(pathByName);
				}
			}
		}
		return list.Distinct().ToList();
	}

	private string GetPathByName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return "";
		}
		string text = "";
		if (SevSolution.ModulePathList.ContainsKey(name))
		{
			text = SevSolution.ModulePathList[name];
		}
		else
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(CurrentPathHelper.Instance.GetCurrentPath() + "\\Module(sp)\\x64");
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			foreach (DirectoryInfo directoryInfo2 in directories)
			{
				if ((from p in directoryInfo2.GetDirectories()
					select p.Name).Contains(name))
				{
					text = $"{directoryInfo2.FullName}\\{name}";
					SevSolution.ModulePathList.TryAdd(name, text);
					break;
				}
			}
		}
		return text;
	}

	private void CopyModulesFolder()
	{
		List<string> list = GetAllModulePath().Union(Solution.GetAllModulePathList()).ToList();
		if (list == null)
		{
			return;
		}
		string text = Path.Combine(solutionPath, solutionName, "Public_Release\\Module(sp)\\x64");
		if (Directory.Exists(text))
		{
			try
			{
				Directory.Delete(text, recursive: true);
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			string text2 = list[i];
			string[] array = text2.Split(Path.DirectorySeparatorChar);
			string to = Path.Combine(text, array[array.Length - 2], Path.GetFileName(text2));
			CopyFolder(text2, to);
		}
	}

	internal static void CopyFolderWithFilter(string from, string to, string filter = null)
	{
		if (!Directory.Exists(from))
		{
			throw new Exception(SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_Path") + SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("不存在") + ":" + from);
		}
		if (!Directory.Exists(to))
		{
			Directory.CreateDirectory(to);
		}
		string[] directories = Directory.GetDirectories(from);
		foreach (string text in directories)
		{
			CopyFolderWithFilter(text + "\\", to + "\\" + Path.GetFileName(text) + "\\", filter);
		}
		string[] files = Directory.GetFiles(from);
		foreach (string text2 in files)
		{
			if (!text2.Contains(".svn") && (filter == null || !Path.GetFileName(text2).StartsWith(filter)))
			{
				File.Copy(text2, to + "\\" + Path.GetFileName(text2), overwrite: true);
			}
		}
	}

	internal static void CopyFolder(string from, string to)
	{
		if (!Directory.Exists(from))
		{
			throw new Exception(SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_Path") + SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("不存在") + ":" + from);
		}
		if (!Directory.Exists(to))
		{
			Directory.CreateDirectory(to);
		}
		string[] directories = Directory.GetDirectories(from);
		foreach (string text in directories)
		{
			CopyFolder(text + "\\", to + "\\" + Path.GetFileName(text) + "\\");
		}
		string[] files = Directory.GetFiles(from);
		foreach (string text2 in files)
		{
			if (!text2.Contains(".svn"))
			{
				File.Copy(text2, to + "\\" + Path.GetFileName(text2), overwrite: true);
			}
			CopyModulesLibrarysConfigFolder(from, to, text2);
		}
	}

	private static void CopyModulesLibrarysConfigFolder(string from, string to, string curFile)
	{
		string text = $"{from}\\Librarys.Config";
		if (curFile != text || !File.Exists(text))
		{
			return;
		}
		List<string> list = GetLibs(text)?.ToList();
		if (list == null || Enumerable.Count(list) == 0)
		{
			return;
		}
		foreach (string item in list)
		{
			string text2 = $"{to}\\{item}";
			if (File.Exists(text2))
			{
				continue;
			}
			string text3 = $"{from}\\{item}";
			if (File.Exists(text3))
			{
				string directoryName = Path.GetDirectoryName(text2);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				File.Copy(text3, text2, overwrite: true);
				string directoryName2 = Path.GetDirectoryName(text3);
				CopyModulesLibrarysConfigFolder(directoryName2, directoryName, $"{directoryName2}\\Librarys.Config");
			}
		}
	}

	internal static string[] GetLibs(string libPath)
	{
		TextReader textReader = null;
		string text = null;
		try
		{
			textReader = File.OpenText(libPath);
			text = textReader.ReadToEnd();
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error("加载动态库配置文件异常:" + ex.ToString());
		}
		finally
		{
			textReader?.Close();
		}
		if (text != null)
		{
			text = text.Trim().Replace("\n", "");
			return text.Split('\r');
		}
		return new string[0];
	}

	private void CreateCode()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		try
		{
			DocumentManager.Instance().isSolutionDesignerBuffer_Loaded = false;
			MemoryStream solutionDesignerBuffer = DocumentManager.Instance().SolutionDesignerBuffer;
			if (solutionDesignerBuffer == null)
			{
				return;
			}
			solutionDesignerBuffer.Position = 0L;
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(solutionDesignerBuffer);
			CodeCreateManager val = new CodeCreateManager();
			try
			{
				if (File.Exists(iconPath))
				{
					val.IcoName = Path.GetFileName(iconPath);
					val.AddContentInfo(val.IcoName);
					string text = Path.Combine(solutionPath, solutionName, solutionName);
					if (!Directory.Exists(text))
					{
						try
						{
							Directory.CreateDirectory(text);
						}
						catch (Exception message)
						{
							LogHelper.frontedLog.Error(message);
						}
					}
					File.Copy(iconPath, Path.Combine(text, val.IcoName), overwrite: true);
				}
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				val.AddFileStringParser("LanguageDefine", (SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Language") == "DefaultCH") ? "Chinese" : "English");
				val.AddFileStringParser("MainWindow_CS_Part1", "");
				val.AddFileStringParser("AppDataCenter_CS_Part1", "");
				using (FileStream inStream = new FileStream(AppDomain.CurrentDomain.SetupInformation.ApplicationBase + ".\\myLibs\\SunEyeVision.FrontendUI.WPF\\Config\\MainWindow.xaml", FileMode.Open))
				{
					XmlDocument xmlDocument2 = new XmlDocument();
					xmlDocument2.Load(inStream);
					dic_Control.Clear();
					dic_Source.Clear();
					spDic.Clear();
					InsertWindowData(val, "MainWindow", 0, xmlDocument2, xmlDocument, stringBuilder, stringBuilder2, "");
				}
				using FileStream stream = new FileStream(AppDomain.CurrentDomain.SetupInformation.ApplicationBase + ".\\myLibs\\SunEyeVision.FrontendUI.WPF\\Config\\App.Config.xaml", FileMode.Open);
				StreamReader streamReader = new StreamReader(stream);
				string text2 = streamReader.ReadToEnd();
				val.AddFileStringParser("App_Config", text2);
				val.AddFileStringParser("MainWindow_CS_Part1", stringBuilder.ToString());
				val.AddFileStringParser("AppDataCenter_CS_Part1", stringBuilder2.ToString());
				if (!val.CreateVsSolution(solutionPath, solutionName, projectName, false))
				{
					return;
				}
				string text3 = Path.Combine(solutionPath, solutionName, solutionName + ".sln");
				try
				{
					if (solutionType.Equals("1"))
					{
						if (!val.CompileCode(text3))
						{
							throw new Exception(SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Compile Defeated"));
						}
					}
					else if (!solutionType.Equals("2") && !val.CompileCode(text3))
					{
						throw new Exception(SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Compile Defeated"));
					}
					SevMessageBox.Show(SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("导出") + SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("成功"));
					Process.Start("explorer.exe", Path.Combine(solutionPath, solutionName));
				}
				catch (Exception ex)
				{
					LogHelper.frontedLog.Error(ex);
					SevMessageBox.Show(ex.Message);
				}
				finally
				{
					if (solutionType.Equals("1"))
					{
						try
						{
							if (File.Exists(text3))
							{
								File.Delete(text3);
							}
							string path = Path.Combine(solutionPath, solutionName, solutionName);
							if (Directory.Exists(path))
							{
								Directory.Delete(path, recursive: true);
							}
							string path2 = Path.Combine(solutionPath, solutionName, ".vs");
							if (Directory.Exists(path2))
							{
								Directory.Delete(path2, recursive: true);
							}
							string path3 = Path.Combine(solutionPath, solutionName, "Public_Release\\tempObj");
							if (Directory.Exists(path3))
							{
								Directory.Delete(path3, recursive: true);
							}
						}
						catch (Exception message2)
						{
							LogHelper.frontedLog.Error(message2);
						}
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex2)
		{
			LogHelper.frontedLog.Error(ex2);
			SevMessageBox.Show(ex2.Message);
		}
	}

	private void InsertWindowData(CodeCreateManager codeCreateManager, string winName, int level, XmlDocument cc, XmlDocument doc, StringBuilder bindingContent, StringBuilder bindingPropertyContent, string subWindowTitle)
	{
		if (doc == null)
		{
			return;
		}
		string text = winName + "_CS_Part0";
		codeCreateManager.AddFileStringParser(text, "");
		StringBuilder stringBuilder = new StringBuilder();
		XmlNode lastChild = doc.FirstChild.LastChild;
		UpdateDesignData_WPF(lastChild);
		string titleName = string.Empty;
		SetTitleNameByXmlData(doc, ref titleName);
		FrontendWindow frontendWindow = null;
		TitleBar titleBar = null;
		DockControl ctrl = null;
		fWindow.Dispatcher.Invoke(() =>
		{
			frontendWindow = XamlReader.Parse(doc.InnerXml) as FrontendWindow;
			if (frontendWindow != null)
			{
				titleBar = frontendWindow.TitleBar as TitleBar;
				ctrl = frontendWindow.Content as DockControl;
			}
		});
		XmlDocument windoc = cc.Clone() as XmlDocument;
		XmlNode xmlNode = windoc.CreateElement("Grid");
		CodingHelper.AddAttributeWidthValue(windoc, xmlNode, "Name", "rootElement", "http://schemas.microsoft.com/winfx/2006/xaml");
		XmlNode newChild = windoc.ImportNode(lastChild, deep: true);
		xmlNode.AppendChild(newChild);
		XmlNode newBook = windoc.ImportNode(xmlNode, deep: true);
		XmlNode wfc = windoc.LastChild;
		wfc.AppendChild(newBook);
		ArrayList arrayList = new ArrayList();
		arrayList = new ArrayList();
		if (newBook.Attributes != null)
		{
			arrayList.AddRange(newBook.Attributes);
		}
		foreach (XmlAttribute item in arrayList)
		{
			if (item.Name.StartsWith("xmlns") || item.Name.StartsWith("mc:") || item.Name == "Title" || item.Name == "Size" || item.Name == "Width" || item.Name == "Height" || item.Name == "HeaderBrush")
			{
				newBook.Attributes.Remove(item);
			}
		}
		List<XmlNode> list = newBook.ChildNodes.OfType<XmlNode>().ToList();
		XmlNode xmlNode2 = list.FirstOrDefault((XmlNode x) => x.Name.Contains(".Resource"));
		if (xmlNode2 != null)
		{
			newBook.RemoveChild(xmlNode2);
		}
		AddControlCode(codeCreateManager, level, cc, windoc, bindingContent, bindingPropertyContent, newBook, stringBuilder);
		if (!string.IsNullOrEmpty(titleName))
		{
			CodingHelper.AddAttributeWidthValue(windoc, wfc, "Title", titleName);
		}
		fWindow.Dispatcher.Invoke(() =>
		{
			CodingHelper.AddAttributeWidthValue(windoc, wfc, "BorderBrush", new SolidColorBrush(Color.FromRgb(33, 33, 33)).ToString());
			CodingHelper.AddAttributeWidthValue(windoc, wfc, "SizeAble", "False");
			CodingHelper.AddAttributeWidthValue(windoc, wfc, "Height", (frontendWindow.Height + 34.0).ToString());
			CodingHelper.AddAttributeWidthValue(windoc, wfc, "Width", (frontendWindow.Width + 4.0).ToString());
			if (titleBar.TitleBackground != null)
			{
				string text5 = titleBar.TitleBackground.ToString();
				if (text5 != "System.Windows.Media.LinearGradientBrush" && text5 != "System.Windows.Media.RadialGradientBrush")
				{
					CodingHelper.AddAttributeWidthValue(windoc, wfc, "HeaderBrush", text5);
				}
				else
				{
					XmlNode xmlNode3 = list.FirstOrDefault((XmlNode x) => x.Name.Contains("Root.HeaderBrush"));
					if (xmlNode3 != null)
					{
						XmlDocument xmlDocument = new XmlDocument();
						XmlNode xmlNode4 = xmlDocument.CreateNode(XmlNodeType.Element, wfc.Name + ".HeaderBrush", wfc.FirstChild.NamespaceURI);
						xmlNode4.InnerXml = xmlNode3.InnerXml;
						XmlNode newChild2 = wfc.OwnerDocument.ImportNode(xmlNode4, deep: true);
						wfc.InsertBefore(newChild2, wfc.FirstChild);
						newBook.RemoveChild(xmlNode3);
					}
				}
			}
			CodingHelper.AddAttributeWidthValue(windoc, newBook, "HorizontalAlignment", HorizontalAlignment.Stretch.ToString());
			CodingHelper.AddAttributeWidthValue(windoc, newBook, "VerticalAlignment", VerticalAlignment.Stretch.ToString());
		});
		using MemoryStream memoryStream = new MemoryStream();
		windoc.Save(memoryStream);
		StreamReader streamReader = new StreamReader(memoryStream);
		memoryStream.Position = 0L;
		string text2 = streamReader.ReadToEnd();
		text2 = text2.Replace(" xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" />", "/>");
		text2 = text2.Replace("xmlns=\"\"", "").Replace("ColumnDefinition xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"", "ColumnDefinition").Replace("RowDefinition xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"", "RowDefinition");
		text2 = text2.Replace("Grid xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"", "Grid");
		text2 = text2.Replace(" xmlns", "\r\n    xmlns").Replace(" Title", "\r\n    Title").Replace("xmlns:controls=\"clr-namespace:SunEyeVision.FrontendUI.Design.Controls;assembly=SunEyeVision.FrontendUI.Design\"", "");
		text2 = text2.Replace("frontend:", "controls:").Replace("xmlns:frontend=\"clr-namespace:SunEyeVision.FrontendUI.Design;assembly=SunEyeVision.FrontendUI.Design\"", "");
		int num = text2.LastIndexOf("</controls:Root>");
		if (ctrl == null)
		{
			text2 = text2.Replace(".MainWindow\"", "." + winName + level + "\"");
		}
		string text3 = winName + level + "_Xaml_Part0";
		codeCreateManager.AddFileStringParser(text3, text2);
		if (level > 0)
		{
			string text4 = SubWindowCon.Replace("[WinName]", winName + level);
			text4 = text4.Replace("${MainWindow_CS_Part0}", "${" + text + "}");
			codeCreateManager.AddOtherWindowCode(winName + level, "${" + text3 + "}", text4);
		}
		codeCreateManager.AddFileStringParser(text, stringBuilder.ToString());
	}

	private static void UpdateDesignData_WPF(XmlNode fc)
	{
		if (fc == null)
		{
			return;
		}
		List<XmlNode> list = fc.ChildNodes.OfType<XmlNode>().ToList();
		if (list == null)
		{
			return;
		}
		foreach (XmlNode item in list)
		{
			switch (item.LocalName)
			{
			case "DockControl.RightBar":
			case "DockControl.LeftBar":
				if (item.FirstChild.LocalName == "SideBar")
				{
					RemoveSubBorder_WPF(item as XmlElement);
				}
				break;
			case "FrontendTabControl":
				foreach (XmlElement childNode in item.ChildNodes)
				{
					if (childNode != null && !(childNode.LocalName != "FrontendTabItem") && childNode.FirstChild.LocalName == "SubRoot")
					{
						RemoveSubBorder_WPF(childNode);
					}
				}
				break;
			}
		}
	}

	private static void RemoveSubBorder_WPF(XmlElement subFrontendTabItem)
	{
		XmlNodeList xmlNodeList = subFrontendTabItem.FirstChild?.ChildNodes;
		if (xmlNodeList == null)
		{
			return;
		}
		for (int num = xmlNodeList.Count - 1; num >= 0; num--)
		{
			XmlElement xmlElement = (XmlElement)xmlNodeList[num];
			if (xmlElement != null && xmlElement.LocalName == "SubBorder")
			{
				xmlElement.ParentNode?.RemoveChild(xmlElement);
			}
		}
	}

	private void AddControlCode(CodeCreateManager codeCreateManager, int level, XmlDocument cc, XmlDocument windoc, StringBuilder bindingContent, StringBuilder bindingPropertyContent, XmlNode newBook, StringBuilder mainCodeContent)
	{
		XmlNode firstChild = newBook.FirstChild;
		List<XmlNode> list = ((firstChild != null) ? firstChild.ChildNodes.OfType<XmlNode>().ToList() : null);
		if (list == null)
		{
			return;
		}
		foreach (XmlNode item in list)
		{
			switch (item.LocalName)
			{
			case "DockControl.BottomBar":
				foreach (XmlElement childNode in item.ChildNodes)
				{
					if (childNode != null && !(childNode.LocalName != "StatusBar"))
					{
						ModifyChildXmlNode(childNode, codeCreateManager, level, cc, windoc, bindingContent, bindingPropertyContent, mainCodeContent);
					}
				}
				break;
			case "DockControl.RightBar":
			case "DockControl.LeftBar":
			{
				if (!(item.FirstChild.LocalName == "SideBar"))
				{
					break;
				}
				List<XmlNode> list3 = item.FirstChild.ChildNodes.OfType<XmlNode>().ToList();
				if (list3 == null)
				{
					break;
				}
				foreach (XmlNode item2 in list3)
				{
					if (!item2.LocalName.Contains("ColumnDefinitions") && !item2.LocalName.Contains("RowDefinitions"))
					{
						ModifyChildXmlNode(item2, codeCreateManager, level, cc, windoc, bindingContent, bindingPropertyContent, mainCodeContent);
					}
				}
				break;
			}
			case "FrontendTabControl":
				foreach (XmlElement childNode2 in item.ChildNodes)
				{
					if (childNode2 == null || childNode2.LocalName != "FrontendTabItem" || !(childNode2.FirstChild.LocalName == "SubRoot"))
					{
						continue;
					}
					List<XmlNode> list2 = childNode2.FirstChild.ChildNodes.OfType<XmlNode>().ToList();
					if (list2 == null)
					{
						continue;
					}
					foreach (XmlNode item3 in list2)
					{
						if (!item3.LocalName.Contains("ColumnDefinitions") && !item3.LocalName.Contains("RowDefinitions") && !item3.LocalName.Contains("SubBorder"))
						{
							ModifyChildXmlNode(item3, codeCreateManager, level, cc, windoc, bindingContent, bindingPropertyContent, mainCodeContent);
						}
					}
				}
				break;
			}
		}
	}

	private void AddControlCodeForOneChildNoeds(CodeCreateManager codeCreateManager, int level, XmlDocument cc, XmlDocument windoc, StringBuilder bindingContent, StringBuilder bindingPropertyContent, XmlNode newBook, StringBuilder mainCodeContent)
	{
		List<XmlNode> list = newBook.ChildNodes.OfType<XmlNode>().ToList();
		if (list == null)
		{
			return;
		}
		foreach (XmlNode item in list)
		{
			ModifyChildXmlNode(item, codeCreateManager, level, cc, windoc, bindingContent, bindingPropertyContent, mainCodeContent);
		}
	}

	private void ModifyChildXmlNode(XmlNode child, CodeCreateManager codeCreateManager, int level, XmlDocument cc, XmlDocument windoc, StringBuilder bindingContent, StringBuilder bindingPropertyContent, StringBuilder mainCodeContent)
	{
		string localName = child.LocalName;
		if (localName == "Root.Background" || localName == "Root.HeaderBrush")
		{
			return;
		}
		if (!dic_Control.Keys.Contains(localName))
		{
			dic_Control.Add(localName, 0);
		}
		else
		{
			dic_Control[localName]++;
		}
		string text = localName + "_" + dic_Control[localName];
		CodingHelper.AddAttributeWidthValue(windoc, child, "Name", text, "http://schemas.microsoft.com/winfx/2006/xaml");
		switch (localName)
		{
		case "ImageControl":
		{
			IDataSource sourceByBindingPath = GetSourceByBindingPath(child, "image");
			string attributeByPropertyName22 = GetAttributeByPropertyName(child, "ImageSourceInfo");
			if (attributeByPropertyName22 != null)
			{
				AddControlSourceSetCode(bindingContent, text, "ImageSource", attributeByPropertyName22);
			}
			string attributeByPropertyName23 = GetAttributeByPropertyName(child, "ShapeObjectPath");
			if (attributeByPropertyName23 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "ShapeObjectPathSource", attributeByPropertyName23);
			}
			string attributeByPropertyName24 = GetAttributeByPropertyName(child, "LayerOverlayInfo1");
			if (attributeByPropertyName24 != null)
			{
				AddControlSourceSetCode(bindingContent, text, "LayerOverlayInfo1Source", attributeByPropertyName24);
			}
			string attributeByPropertyName25 = GetAttributeByPropertyName(child, "LayerOverlayInfo2");
			if (attributeByPropertyName25 != null)
			{
				AddControlSourceSetCode(bindingContent, text, "LayerOverlayInfo2Source", attributeByPropertyName25);
			}
			string attributeByPropertyName26 = GetAttributeByPropertyName(child, "LayerOverlayInfo3");
			if (attributeByPropertyName26 != null)
			{
				AddControlSourceSetCode(bindingContent, text, "LayerOverlayInfo3Source", attributeByPropertyName26);
			}
			break;
		}
		case "MultiImageControl":
		{
			string attributeByPropertyName10 = GetAttributeByPropertyName(child, "NumberOfScreens");
			if (attributeByPropertyName10 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "NumberOfScreensSource", attributeByPropertyName10);
			}
			string attributeByPropertyName11 = GetAttributeByPropertyName(child, "MultiImageData");
			if (attributeByPropertyName11 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "MultiImageDataSource", attributeByPropertyName11);
			}
			break;
		}
		case "Controller":
		{
			string text2 = GetAttributeByPropertyName(child, "DataSourceInfo");
			if (text2 != null)
			{
				if (text2 == "AllProcess")
				{
					text2 = "";
				}
				AddControlSourceSetCode(bindingContent, text, "DataSource", text2);
			}
			else
			{
				AddControlSourceSetCode(bindingContent, text, "DataSource", "");
			}
			string attributeByPropertyName4 = GetAttributeByPropertyName(child, "ControlType");
			if (attributeByPropertyName4 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "ControlTypeSource", attributeByPropertyName4);
			}
			else
			{
				AddControlSourceSetCode2(bindingContent, text, "ControlTypeSource", "Both");
			}
			break;
		}
		case "OKNGControl":
		{
			string attributeByPropertyName19 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName19 != null)
			{
				AddControlSourceSetCode(bindingContent, text, "DataSource", attributeByPropertyName19);
			}
			string attributeByPropertyName20 = GetAttributeByPropertyName(child, "OKContent");
			if (attributeByPropertyName20 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "OKContentSource", attributeByPropertyName20);
			}
			string attributeByPropertyName21 = GetAttributeByPropertyName(child, "NGContent");
			if (attributeByPropertyName21 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "NGContentSource", attributeByPropertyName21);
			}
			break;
		}
		case "WorkStatusControl":
		{
			string text3 = GetAttributeByPropertyName(child, "DataSourceInfo");
			if (text3 != null)
			{
				if (text3 == "AllProcess")
				{
					text3 = "";
				}
				AddControlSourceSetCode(bindingContent, text, "DataSource", text3);
			}
			break;
		}
		case "Label":
		{
			string attributeByPropertyName37 = GetAttributeByPropertyName(child, "LabelValueType");
			if (attributeByPropertyName37 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "ValueTypeSource", attributeByPropertyName37);
			}
			string attributeByPropertyName38 = GetAttributeByPropertyName(child, "Format");
			if (attributeByPropertyName38 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "FormatSource", attributeByPropertyName38);
			}
			string attributeByPropertyName39 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName39 != null)
			{
				if (attributeByPropertyName39 == "SolutionPath")
				{
					AddControlSourceSetCode2(bindingContent, text, "TextSource", attributeByPropertyName39);
				}
				else
				{
					AddControlSourceSetCode(bindingContent, text, "TextSource", attributeByPropertyName39);
				}
			}
			string attributeByPropertyName40 = GetAttributeByPropertyName(child, "Text");
			if (attributeByPropertyName40 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "TextDataSource", attributeByPropertyName40);
			}
			break;
		}
		case "TableControl":
		{
			string attributeByPropertyName49 = GetAttributeByPropertyName(child, "RowCount");
			if (attributeByPropertyName49 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "RowCountSource", attributeByPropertyName49);
			}
			string attributeByPropertyName50 = GetAttributeByPropertyName(child, "ColumnCout");
			if (attributeByPropertyName50 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "ColumnCountSource", attributeByPropertyName50);
			}
			string attributeByPropertyName51 = GetAttributeByPropertyName(child, "ColumnsData");
			if (attributeByPropertyName51 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "ColumnsDataSource", attributeByPropertyName51);
			}
			break;
		}
		case "BooleanParamControl":
		{
			string attributeByPropertyName41 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName41 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "DataSource", attributeByPropertyName41);
			}
			break;
		}
		case "NumbericParamControl":
		{
			string attributeByPropertyName5 = GetAttributeByPropertyName(child, "ParamType");
			if (attributeByPropertyName5 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "ParamTypeSource", attributeByPropertyName5);
			}
			string attributeByPropertyName6 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName6 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "NumbericParamSource", attributeByPropertyName6);
			}
			string attributeByPropertyName7 = GetAttributeByPropertyName(child, "TheNumberOfDecimalPlaces");
			if (attributeByPropertyName7 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "TheNumberOfDecimalPlacesSource", attributeByPropertyName7);
			}
			break;
		}
		case "StringParamControl":
		{
			string attributeByPropertyName48 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName48 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "TextSource", attributeByPropertyName48);
			}
			break;
		}
		case "CalculatorParamControl":
		{
			string attributeByPropertyName34 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName34 != null)
			{
				AddControlSourceSetCode(bindingContent, text, "DataSource", attributeByPropertyName34);
			}
			break;
		}
		case "CommandButton":
		{
			string attributeByPropertyName29 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName29 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "DataSource", attributeByPropertyName29);
			}
			string attributeByPropertyName30 = GetAttributeByPropertyName(child, "ValueType");
			if (attributeByPropertyName30 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "ValueTypeSource", attributeByPropertyName30);
			}
			break;
		}
		case "PicBox":
		{
			string attributeByPropertyName18 = GetAttributeByPropertyName(child, "ImageData");
			if (attributeByPropertyName18 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "DataSource", attributeByPropertyName18);
			}
			break;
		}
		case "SubWindow":
		{
			string attributeByPropertyName43 = GetAttributeByPropertyName(child, "Document");
			if (attributeByPropertyName43 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "DocumentDataSource", attributeByPropertyName43);
			}
			string attributeByPropertyName44 = GetAttributeByPropertyName(child, "Text");
			if (attributeByPropertyName44 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "TextDataSource", attributeByPropertyName44);
			}
			string attributeByPropertyName45 = GetAttributeByPropertyName(child, "SubWindowPassword");
			if (attributeByPropertyName45 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "SubWindowPasswordSource", attributeByPropertyName45);
			}
			break;
		}
		case "Tab":
			foreach (XmlNode childNode in child.ChildNodes)
			{
				XmlAttributeCollection attributes = childNode.Attributes;
				XmlAttribute xmlAttribute = ((attributes != null) ? attributes.OfType<XmlAttribute>().FirstOrDefault((XmlAttribute p) => p.Name == "Header") : null);
				if (xmlAttribute != null)
				{
					childNode.Attributes?.Remove(xmlAttribute);
				}
				XmlNode firstChild = childNode.FirstChild;
				AddControlCodeForOneChildNoeds(codeCreateManager, level, cc, windoc, bindingContent, bindingPropertyContent, firstChild, mainCodeContent);
			}
			break;
		case "SignalStatusLightControl":
		{
			string attributeByPropertyName35 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName35 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "DataSource", attributeByPropertyName35);
			}
			string attributeByPropertyName36 = GetAttributeByPropertyName(child, "SignalLightContent");
			if (attributeByPropertyName36 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "SignalLightContentDataSource", attributeByPropertyName36);
			}
			break;
		}
		case "GroupBox":
			foreach (XmlNode childNode2 in child.ChildNodes)
			{
				if (childNode2.Name == "Grid")
				{
					AddControlCodeForOneChildNoeds(codeCreateManager, level, cc, windoc, bindingContent, bindingPropertyContent, childNode2, mainCodeContent);
				}
			}
			break;
		case "ConditionalLightControl":
		{
			string attributeByPropertyName13 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName13 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "DataSource", attributeByPropertyName13);
			}
			string attributeByPropertyName14 = GetAttributeByPropertyName(child, "ParamType");
			if (attributeByPropertyName14 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "ParamTypeSource", attributeByPropertyName14);
			}
			string attributeByPropertyName15 = GetAttributeByPropertyName(child, "SignalLightContent");
			if (attributeByPropertyName15 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "ConditionalLightContentDataSource", attributeByPropertyName15);
			}
			break;
		}
		case "StatusBar":
		{
			string attributeByPropertyName12 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName12 != null)
			{
				AddControlSourceSetCode2String(bindingContent, text, "BindingPath", attributeByPropertyName12);
			}
			break;
		}
		case "MethodButton":
		{
			string attributeByPropertyName3 = GetAttributeByPropertyName(child, "ImageData");
			if (attributeByPropertyName3 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "ImageDataSource", attributeByPropertyName3);
			}
			break;
		}
		case "WorldClock":
		{
			string attributeByPropertyName46 = GetAttributeByPropertyName(child, "DisplayTypeSelect");
			if (attributeByPropertyName46 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "DisplayTypeSelectSource", attributeByPropertyName46);
			}
			string attributeByPropertyName47 = GetAttributeByPropertyName(child, "TimeZoneSelect");
			if (attributeByPropertyName47 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "TimeZoneSelectSource", attributeByPropertyName47);
			}
			break;
		}
		case "PieControl":
		{
			string attributeByPropertyName42 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName42 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "BindingPathSource", attributeByPropertyName42);
			}
			break;
		}
		case "ProductionStatistics":
		{
			string attributeByPropertyName31 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName31 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "BindingPathSource", attributeByPropertyName31);
			}
			string attributeByPropertyName32 = GetAttributeByPropertyName(child, "ShowColsInfoA");
			if (attributeByPropertyName32 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "ShowColsInfoASource", attributeByPropertyName32);
			}
			string attributeByPropertyName33 = GetAttributeByPropertyName(child, "DisplayNumSelect");
			if (attributeByPropertyName33 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "DisplayNumSelectSource", attributeByPropertyName33);
			}
			break;
		}
		case "MultilineDiagram":
		{
			string attributeByPropertyName27 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName27 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "BindingPathSource", attributeByPropertyName27);
			}
			string attributeByPropertyName28 = GetAttributeByPropertyName(child, "DisplayNumSelect");
			if (attributeByPropertyName28 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "DisplayNumSelectSource", attributeByPropertyName28);
			}
			break;
		}
		case "LineDiagramArray":
		{
			string attributeByPropertyName16 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName16 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "BindingPathSource", attributeByPropertyName16);
			}
			string attributeByPropertyName17 = GetAttributeByPropertyName(child, "DisplayNumSelect");
			if (attributeByPropertyName17 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "DisplayNumSelectSource", attributeByPropertyName17);
			}
			break;
		}
		case "LabelArray":
		{
			string attributeByPropertyName8 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName8 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "BindingPathSource", attributeByPropertyName8);
			}
			string attributeByPropertyName9 = GetAttributeByPropertyName(child, "DisplayTypeSelect");
			if (attributeByPropertyName9 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "DisplayTypeSelectSource", attributeByPropertyName9);
			}
			break;
		}
		case "ParamSettingsArray":
		{
			string attributeByPropertyName = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "BindingPathSource", attributeByPropertyName);
			}
			string attributeByPropertyName2 = GetAttributeByPropertyName(child, "DisplayTypeSelect");
			if (attributeByPropertyName2 != null)
			{
				AddControlSourceSetCode2(bindingContent, text, "DisplayTypeSelectSource", attributeByPropertyName2);
			}
			break;
		}
		}
		ArrayList arrayList = new ArrayList();
		if (child.Attributes != null)
		{
			arrayList.AddRange(child.Attributes);
		}
		foreach (XmlAttribute item in arrayList)
		{
			switch (item.Name)
			{
			case "BindingPath":
			case "ValueType":
			case "Graphics":
			case "ColumnsData":
			case "CommandType":
			case "ImageData":
			case "Document":
			case "MultiImageData":
			case "ItemCount":
			case "ImageSourceInfo":
			case "DataSourceInfo":
			case "LabelValueType":
			case "SignalLightContent":
			case "Format":
			case "ShapeObjectPath":
			case "SubWindowPassword":
			case "NumberOfScreens":
			case "RowCount":
			case "ColumnCout":
			case "LayerOverlayInfo1":
			case "LayerOverlayInfo2":
			case "LayerOverlayInfo3":
			case "OKContent":
			case "NGContent":
			case "OverRideWidth":
			case "ParamType":
			case "ControlType":
			case "TheNumberOfDecimalPlaces":
			case "DisplayTypeSelect":
			case "DisplayNumSelect":
			case "TimeZoneSelect":
			case "ShowColsInfoA":
			case "BindingPathTableControlSources":
			case "BindingPathUndo":
				child.Attributes.Remove(item);
				break;
			case "Text":
				if (localName != "MethodButton")
				{
					child.Attributes.Remove(item);
				}
				break;
			}
		}
	}

	private void AddControlSourceSetCode(StringBuilder sb, string controlName, string propertyName, string imageSourcePath)
	{
		sb.Append($"                {controlName}.{propertyName} = SevSolution.Instance[@\"{imageSourcePath}\"];").Append(Environment.NewLine);
	}

	private void AddControlSourceSetCode2(StringBuilder sb, string controlName, string propertyName, string imageSourcePath)
	{
		sb.Append($"                {controlName}.{propertyName} = new StringBuilder(\"{imageSourcePath}\");").Append(Environment.NewLine);
	}

	private void AddControlSourceSetCode2String(StringBuilder sb, string controlName, string propertyName, string imageSourcePath)
	{
		sb.Append($"                {controlName}.{propertyName} = (\"{imageSourcePath}\");").Append(Environment.NewLine);
	}

	private void AddControlSourceSetCode2Bool(StringBuilder sb, string controlName, string propertyName, string imageSourcePath)
	{
		sb.Append($"                {controlName}.{propertyName} = Convert.ToBoolean(\"{imageSourcePath}\");").Append(Environment.NewLine);
	}

	private void AddControlSourceSetCode2Brush(StringBuilder sb, string controlName, string propertyName, string imageSourcePath)
	{
		sb.Append($"                {controlName}.{propertyName} = (System.Windows.Media.Brush)(new System.Windows.Media.BrushConverter().ConvertFromString(\"{imageSourcePath}\"));").Append(Environment.NewLine);
	}

	private void AddControlSourceSetCode2Double(StringBuilder sb, string controlName, string propertyName, string imageSourcePath)
	{
		sb.Append($"                {controlName}.{propertyName} = Convert.ToDouble(\"{imageSourcePath}\");").Append(Environment.NewLine);
	}

	private string AddControlCode(XmlDocument windoc, XmlNode child, StringBuilder bindingContent, StringBuilder bindingPropertyContent, string bindingPath, string propertyType, string controlPropertyName, BindingMode mode = BindingMode.Default, bool isArray = false)
	{
		string text = "";
		if (spDic.Keys.Contains(bindingPath))
		{
			text = spDic[bindingPath];
		}
		else
		{
			if (!dic_Control.Keys.Contains(propertyType))
			{
				dic_Control.Add(propertyType, 0);
			}
			else
			{
				dic_Control[propertyType]++;
			}
			text = GetSourseNameByType(propertyType) + "_" + dic_Control[propertyType];
			spDic.Add(bindingPath, text);
			CodingHelper.SetPropertyBindingCode(bindingContent, text, bindingPath, isArray);
			CodingHelper.SetPropertyCode(bindingPropertyContent, text);
		}
		if (!string.IsNullOrEmpty(controlPropertyName))
		{
			CodingHelper.SetXamlBindingCode(windoc, child, controlPropertyName, text, mode);
		}
		return text;
	}

	private string GetSourseNameByType(string name)
	{
		if (name.Length > 0)
		{
			return char.ToUpper(name.First()) + name.Substring(1, name.Length - 1) + "Source";
		}
		return name;
	}

	private string GetAttributeByPropertyName(XmlNode child, string name)
	{
		XmlAttributeCollection attributes = child.Attributes;
		string text = ((attributes == null) ? null : attributes.OfType<XmlAttribute>().FirstOrDefault((XmlAttribute p) => p.Name == name)?.Value);
		if (text == "{x:Null}")
		{
			text = null;
		}
		return text;
	}

	private IDataSource GetSourceByBindingPath(XmlNode child, string valueType, bool NeedDefault = true)
	{
		XmlAttributeCollection attributes = child.Attributes;
		XmlAttribute xmlAttribute = ((attributes != null) ? attributes.OfType<XmlAttribute>().FirstOrDefault((XmlAttribute p) => p.Name == "BindingPath") : null);
		if (xmlAttribute != null)
		{
			return xmlAttribute.Value.FindDataSource(valueType);
		}
		return NeedDefault ? CodingHelper.GetDefaultSourceByValueType(valueType) : null;
	}

	private void CreateCodeWinform()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		try
		{
			XmlDocument designerPageXml = GetDesignerPageXml();
			if (designerPageXml == null)
			{
				return;
			}
			CodeCreateManager val = new CodeCreateManager();
			try
			{
				SetIconFun(val);
				CsContent0 = new StringBuilder();
				DesignerContent0 = new StringBuilder();
				DesignerContent1 = new StringBuilder();
				val.AddFileStringParser("LanguageDefine", (SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Language") == "DefaultCH") ? "Chinese" : "English");
				val.AddFileStringParser("Form1_CS_Part0", "");
				val.AddFileStringParser("Designer_Part0", "");
				val.AddFileStringParser("Designer_Part1", "");
				dic_Control.Clear();
				dic_Source.Clear();
				spDic.Clear();
				InsertWindowDataControl(val, "Form1", 0, designerPageXml, "");
				using FileStream stream = new FileStream(AppDomain.CurrentDomain.SetupInformation.ApplicationBase + ".\\myLibs\\SunEyeVision.FrontendUI.WPF\\Config\\App.Config.xaml", FileMode.Open);
				StreamReader streamReader = new StreamReader(stream);
				string text = streamReader.ReadToEnd();
				val.AddFileStringParser("App_Config", text);
				val.AddFileStringParser("Form1_CS_Part0", CsContent0.ToString());
				val.AddFileStringParser("Designer_Part0", DesignerContent0.ToString());
				val.AddFileStringParser("Designer_Part1", DesignerContent1.ToString());
				if (!val.CreateVsSolution(solutionPath, solutionName, projectName, true))
				{
					return;
				}
				string text2 = Path.Combine(solutionPath, solutionName, solutionName + ".sln");
				if (solutionType.Equals("1"))
				{
					if (!val.CompileCode(text2))
					{
						throw new Exception(SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Compile Defeated"));
					}
					try
					{
						if (File.Exists(text2))
						{
							File.Delete(text2);
						}
						string path = Path.Combine(solutionPath, solutionName, solutionName);
						if (Directory.Exists(path))
						{
							Directory.Delete(path, recursive: true);
						}
						string path2 = Path.Combine(solutionPath, solutionName, ".vs");
						if (Directory.Exists(path2))
						{
							Directory.Delete(path2, recursive: true);
						}
						string path3 = Path.Combine(solutionPath, solutionName, "Public_Release\\tempObj");
						if (Directory.Exists(path3))
						{
							Directory.Delete(path3, recursive: true);
						}
					}
					catch (Exception message)
					{
						LogHelper.frontedLog.Error(message);
					}
				}
				else if (!solutionType.Equals("2") && !val.CompileCode(text2))
				{
					throw new Exception(SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("Compile Defeated"));
				}
				SevMessageBox.Show(SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("导出") + SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("成功"));
				Process.Start("explorer.exe", Path.Combine(solutionPath, solutionName));
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error(ex);
			SevMessageBox.Show(ex.Message);
		}
	}

	private void InsertWindowDataWin(CodeCreateManager codeCreateManager, string winName, int level, XmlDocument doc, string subWindowTitle)
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlNode lastChild = doc.FirstChild.LastChild;
		if (lastChild == null)
		{
			LogHelper.frontedLog.Error("[InsertWindowDataWin] fc is null");
			return;
		}
		UpdateDesignData_WPF(lastChild);
		FrontendWindow frontendWindow = null;
		TitleBar titleBar = null;
		DockControl ctrl = null;
		int width = 0;
		int height = 0;
		fWindow.Dispatcher.Invoke(() =>
		{
			frontendWindow = XamlReader.Parse(doc.InnerXml) as FrontendWindow;
			if (frontendWindow != null)
			{
				titleBar = frontendWindow.TitleBar as TitleBar;
				ctrl = frontendWindow.Content as DockControl;
				width = (int.TryParse(frontendWindow.Width.ToString(), out width) ? (int.Parse(frontendWindow.Width.ToString()) + 4) : 726);
				height = (int.TryParse(frontendWindow.Height.ToString(), out height) ? (int.Parse(frontendWindow.Height.ToString()) + 34) : 568);
			}
		});
		XmlNode xmlNode = lastChild.Clone();
		ArrayList arrayList = new ArrayList();
		if (xmlNode.Attributes != null)
		{
			arrayList.AddRange(xmlNode.Attributes);
		}
		foreach (XmlAttribute item in arrayList)
		{
			if (item.Name.StartsWith("xmlns") || item.Name.StartsWith("mc:") || item.Name == "Title" || item.Name == "Size" || item.Name == "Width" || item.Name == "Height")
			{
				xmlNode.Attributes.Remove(item);
			}
		}
		List<XmlNode> list = xmlNode.ChildNodes.OfType<XmlNode>().ToList();
		XmlNode xmlNode2 = list.FirstOrDefault((XmlNode x) => x.Name.Contains(".Resource"));
		if (xmlNode2 != null)
		{
			xmlNode.RemoveChild(xmlNode2);
		}
		SetClientSize(DesignerContent1, width, height);
		string text = "rootElement";
		string text2 = "Root";
		text = "tableLayoutPanel_0";
		text2 = "System.Windows.Forms.TableLayoutPanel";
		string text3 = "tabControl_1";
		string localName = "System.Windows.Forms.TabControl";
		string text4 = "tabPage_1";
		string localName2 = "System.Windows.Forms.TabPage";
		string text5 = "subRoot_1";
		string localName3 = "SubRoot";
		string controlName = "tableLayoutPanel_1";
		AddControlToDesigner(DesignerContent0, text, text2);
		AddControlToDesigner(DesignerContent0, text3, localName);
		AddControlToDesigner(DesignerContent0, text4, localName2);
		AddControlToDesigner(DesignerContent0, controlName, text2);
		AddControlToDesigner(DesignerContent0, text5, localName3);
		AddInitControl(DesignerContent1, text, text2);
		AddInitControl(DesignerContent1, text3, localName);
		AddInitControl(DesignerContent1, text4, localName2);
		AddInitControl(DesignerContent1, controlName, text2);
		AddInitControl(DesignerContent1, text5, localName3);
		AddDockControl(DesignerContent1, text);
		AddLocationControl(DesignerContent1, text, 0, 0);
		AddNameControl(DesignerContent1, text);
		AddPropertySetControl(DesignerContent1, text, "ColumnCount", 3);
		AddColumnOrRowStyles(DesignerContent1, text, "ColumnStyles", "ColumnStyle", "Absolute", "99F");
		AddColumnOrRowStyles(DesignerContent1, text, "ColumnStyles", "ColumnStyle", "Percent", "100F");
		AddColumnOrRowStyles(DesignerContent1, text, "ColumnStyles", "ColumnStyle", "Absolute", "99F");
		AddPropertySetControl(DesignerContent1, text, "RowCount", 2);
		AddColumnOrRowStyles(DesignerContent1, text, "RowStyles", "RowStyle", "Percent", "100F");
		AddColumnOrRowStyles(DesignerContent1, text, "RowStyles", "RowStyle", "Absolute", "30F");
		AddControlToChild(DesignerContent1, text);
		AddDockControl(DesignerContent1, text3);
		AddLocationControl(DesignerContent1, text3, 102, 2);
		AddNameControl(DesignerContent1, text3);
		if (list != null)
		{
			int num = 0;
			int row = 0;
			int num2 = 1;
			int rowSpan = 1;
			XmlNode xmlNode3 = list.Find((XmlNode f) => f.LocalName == "DockControl.BottomBar");
			XmlNode xmlNode4 = list.Find((XmlNode f) => f.LocalName == "DockControl.RightBar");
			XmlNode xmlNode5 = list.Find((XmlNode f) => f.LocalName == "DockControl.LeftBar");
			XmlNode xmlNode6 = list.Find((XmlNode f) => f.LocalName == "FrontendTabControl");
			if (xmlNode6 == null)
			{
				return;
			}
			if (xmlNode3 == null)
			{
				rowSpan = 2;
			}
			if (xmlNode5 == null && xmlNode4 == null)
			{
				num = 0;
				num2 = 3;
			}
			else if (xmlNode5 != null && xmlNode4 == null)
			{
				num = 1;
				num2 = 2;
			}
			else if (xmlNode5 == null && xmlNode4 != null)
			{
				num = 0;
				num2 = 2;
			}
			else
			{
				num = 1;
				num2 = 1;
			}
			AddControlToChildWidthColumnAndRow(DesignerContent1, text3, text, num, row);
			SetColumnSpan(DesignerContent1, text3, text, num2);
			SetRowSpan(DesignerContent1, text3, text, rowSpan);
		}
		AddControlToChild(DesignerContent1, text4, text3);
		AddNameControl(DesignerContent1, text4);
		DesignerContent1.Append($"                 this.{text4}.Text=\"{text4}\";").Append(Environment.NewLine);
		AddDockControl(DesignerContent1, text5);
		AddNameControl(DesignerContent1, text5);
		AddControlToChild(DesignerContent1, text5, text4);
		AddControlCodeWin(codeCreateManager, level, xmlNode, text, text3, text5);
	}

	private void InsertWindowDataControl(CodeCreateManager codeCreateManager, string winName, int level, XmlDocument doc, string subWindowTitle)
	{
		if (doc == null)
		{
			return;
		}
		FrontendWindow frontendWindow = null;
		TitleBar titleBar = null;
		DockControl ctrl = null;
		int width = 0;
		int height = 0;
		string titleName = string.Empty;
		SetTitleNameByXmlData(doc, ref titleName);
		fWindow.Dispatcher.Invoke(() =>
		{
			frontendWindow = XamlReader.Parse(doc.InnerXml) as FrontendWindow;
			if (frontendWindow != null)
			{
				titleBar = frontendWindow.TitleBar as TitleBar;
				ctrl = frontendWindow.Content as DockControl;
				width = (int.TryParse(frontendWindow.Width.ToString(), out width) ? (int.Parse(frontendWindow.Width.ToString()) + 4) : 726);
				height = (int.TryParse(frontendWindow.Height.ToString(), out height) ? (int.Parse(frontendWindow.Height.ToString()) + 34) : 568);
			}
		});
		if (!string.IsNullOrEmpty(titleName))
		{
			SetWinformProperty(DesignerContent1, "Text", titleName);
		}
		SetClientSize(DesignerContent1, width, height);
		string controlName = "rootElement";
		string localName = "SunEyeVision.Controls.Winform.Release.SevFrontendControl";
		AddControlToDesigner(DesignerContent0, controlName, localName);
		AddInitControl(DesignerContent1, controlName, localName);
		AddDockControl(DesignerContent1, controlName);
		AddLocationControl(DesignerContent1, controlName, 0, 0);
		AddNameControl(DesignerContent1, controlName);
		AddControlToChild(DesignerContent1, controlName);
	}

	private static void SetTitleNameByXmlData(XmlDocument doc, ref string titleName)
	{
		XmlNode xmlNode = doc.FirstChild?.FirstChild?.FirstChild;
		if (xmlNode != null && xmlNode.LocalName.Equals("TitleBar") && xmlNode.Attributes != null && xmlNode.Attributes.Count > 0)
		{
			XmlAttribute xmlAttribute = xmlNode.Attributes["TitleName"];
			if (xmlAttribute != null && !string.IsNullOrEmpty(xmlAttribute.Value))
			{
				titleName = xmlAttribute.Value;
			}
		}
	}

	private void AddControlCodeWin(CodeCreateManager codeCreateManager, int level, XmlNode newBook, string parentName, string tabControlName, string subRootName, double leftOffset = 0.0, double topOffset = 0.0)
	{
		List<XmlNode> list = newBook.ChildNodes.OfType<XmlNode>().ToList();
		if (list == null)
		{
			return;
		}
		foreach (XmlNode item in list)
		{
			switch (item.LocalName)
			{
			case "DockControl.BottomBar":
				foreach (XmlElement childNode in item.ChildNodes)
				{
					if (childNode != null && !(childNode.LocalName != "StatusBar"))
					{
						ModifyWinformChildXmlNode(childNode, codeCreateManager, level, parentName, leftOffset, topOffset);
					}
				}
				break;
			case "DockControl.RightBar":
			case "DockControl.LeftBar":
			{
				if (!(item.FirstChild.LocalName == "SubRoot"))
				{
					break;
				}
				List<XmlNode> list3 = item.FirstChild.ChildNodes.OfType<XmlNode>().ToList();
				if (list3 == null)
				{
					break;
				}
				for (int num2 = list3.Count - 1; num2 >= 0; num2--)
				{
					XmlNode xmlNode2 = list3[num2];
					if (!xmlNode2.LocalName.Contains("ColumnDefinitions") && !xmlNode2.LocalName.Contains("RowDefinitions"))
					{
						ModifyWinformChildXmlNode(xmlNode2, codeCreateManager, level, parentName, leftOffset, topOffset);
					}
				}
				break;
			}
			case "FrontendTabControl":
				foreach (XmlElement childNode2 in item.ChildNodes)
				{
					if (childNode2 == null || childNode2.LocalName != "FrontendTabItem" || !(childNode2.FirstChild.LocalName == "SubRoot"))
					{
						continue;
					}
					List<XmlNode> list2 = childNode2.FirstChild.ChildNodes.OfType<XmlNode>().ToList();
					if (list2 == null)
					{
						continue;
					}
					for (int num = list2.Count - 1; num >= 0; num--)
					{
						XmlNode xmlNode = list2[num];
						if (!xmlNode.LocalName.Contains("ColumnDefinitions") && !xmlNode.LocalName.Contains("RowDefinitions"))
						{
							ModifyWinformChildXmlNode(xmlNode, codeCreateManager, level, subRootName, leftOffset, topOffset);
						}
					}
				}
				break;
			}
		}
	}

	private void AddControlCodeWinForOneChildNodes(CodeCreateManager codeCreateManager, int level, XmlNode newBook, string parentName, double leftOffset = 0.0, double topOffset = 0.0)
	{
		List<XmlNode> list = newBook.ChildNodes.OfType<XmlNode>().ToList();
		if (list != null)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				XmlNode child = list[num];
				ModifyWinformChildXmlNode(child, codeCreateManager, level, parentName, leftOffset, topOffset);
			}
		}
	}

	private void ModifyWinformChildXmlNode(XmlNode child, CodeCreateManager codeCreateManager, int level, string parentName, double leftOffset = 0.0, double topOffset = 0.0)
	{
		string localName = child.LocalName;
		if (!dic_Control.Keys.Contains(localName))
		{
			dic_Control.Add(localName, 0);
		}
		else
		{
			dic_Control[localName]++;
		}
		string controlName = localName + "_" + dic_Control[localName];
		AddControlToDesigner(DesignerContent0, controlName, localName);
		AddInitControl(DesignerContent1, controlName, localName);
		string attributeByPropertyName = GetAttributeByPropertyName(child, "FitSize");
		if (bool.TryParse(attributeByPropertyName, out var result))
		{
			AddFitResult(DesignerContent1, controlName, result);
		}
		string attributeByPropertyName2 = GetAttributeByPropertyName(child, "Margin");
		if (attributeByPropertyName2 != null)
		{
			Tuple<double, double> tuple = ConvertMarginToLocation(attributeByPropertyName2);
			AddLocationControl(DesignerContent1, controlName, (int)tuple.Item1, (int)tuple.Item2, (int)leftOffset, (int)topOffset);
		}
		AddNameControl(DesignerContent1, controlName);
		string attributeByPropertyName3 = GetAttributeByPropertyName(child, "Size");
		if (attributeByPropertyName3 != null)
		{
			Tuple<double, double> tuple2 = ConvertMarginToLocation(attributeByPropertyName3);
			AddSizeControl(DesignerContent1, controlName, (int)tuple2.Item1, (int)tuple2.Item2);
		}
		AddControlToChild(DesignerContent1, controlName, parentName);
		switch (localName)
		{
		case "ImageControl":
		{
			IDataSource sourceByBindingPath = GetSourceByBindingPath(child, "image");
			string attributeByPropertyName41 = GetAttributeByPropertyName(child, "ImageSourceInfo");
			if (attributeByPropertyName41 != null)
			{
				AddControlSourceSetCode(CsContent0, controlName, "ImageSource", attributeByPropertyName41);
			}
			string attributeByPropertyName42 = GetAttributeByPropertyName(child, "ShapeObjectPath");
			if (attributeByPropertyName42 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "ShapeObjectPathSource", attributeByPropertyName42);
			}
			string attributeByPropertyName43 = GetAttributeByPropertyName(child, "LayerOverlayInfo1");
			if (attributeByPropertyName43 != null)
			{
				AddControlSourceSetCode(CsContent0, controlName, "LayerOverlayInfo1Source", attributeByPropertyName43);
			}
			string attributeByPropertyName44 = GetAttributeByPropertyName(child, "LayerOverlayInfo2");
			if (attributeByPropertyName44 != null)
			{
				AddControlSourceSetCode(CsContent0, controlName, "LayerOverlayInfo2Source", attributeByPropertyName44);
			}
			string attributeByPropertyName45 = GetAttributeByPropertyName(child, "LayerOverlayInfo3");
			if (attributeByPropertyName45 != null)
			{
				AddControlSourceSetCode(CsContent0, controlName, "LayerOverlayInfo3Source", attributeByPropertyName45);
			}
			IList<string> source19 = new List<string> { "HorizontalOffset", "CrossThickness", "ShowCross", "VerticalOffset", "CrossBrush", "Background", "BorderBrush", "ShowHistoricalImageList", "HistoricalImagesNumber" };
			source19.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "MultiImageControl":
		{
			string attributeByPropertyName53 = GetAttributeByPropertyName(child, "NumberOfScreens");
			if (attributeByPropertyName53 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "NumberOfScreensSource", attributeByPropertyName53);
			}
			string attributeByPropertyName54 = GetAttributeByPropertyName(child, "MultiImageData");
			if (attributeByPropertyName54 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "MultiImageDataSource", attributeByPropertyName54);
			}
			IList<string> source22 = new List<string> { "CrossBrush", "Background", "BorderBrush" };
			source22.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "Controller":
		{
			string text2 = GetAttributeByPropertyName(child, "DataSourceInfo");
			if (text2 != null)
			{
				if (text2 == "AllProcess")
				{
					text2 = "";
				}
				AddControlSourceSetCode(CsContent0, controlName, "DataSource", text2);
			}
			else
			{
				AddControlSourceSetCode(CsContent0, controlName, "DataSource", "");
			}
			string attributeByPropertyName27 = GetAttributeByPropertyName(child, "ControlType");
			if (attributeByPropertyName27 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "ControlTypeSource", attributeByPropertyName27);
			}
			else
			{
				AddControlSourceSetCode2(CsContent0, controlName, "ControlTypeSource", "Both");
			}
			IList<string> source8 = new List<string> { "ButtonColor", "IconColor", "BorderBrush" };
			source8.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "OKNGControl":
		{
			string attributeByPropertyName32 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName32 != null)
			{
				AddControlSourceSetCode(CsContent0, controlName, "DataSource", attributeByPropertyName32);
			}
			string attributeByPropertyName33 = GetAttributeByPropertyName(child, "OKContent");
			if (attributeByPropertyName33 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "OKContentSource", attributeByPropertyName33);
			}
			string attributeByPropertyName34 = GetAttributeByPropertyName(child, "NGContent");
			if (attributeByPropertyName34 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "NGContentSource", attributeByPropertyName34);
			}
			IList<string> source13 = new List<string>
			{
				"CornerRadius", "NGBackColor", "NGBorderColor", "NGBorderThickness", "NGFont", "NGForeColor", "OKBackColor", "OKBorderColor", "OKBorderThickness", "OKForeColor",
				"OKFont"
			};
			source13.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "WorkStatusControl":
		{
			string text3 = GetAttributeByPropertyName(child, "DataSourceInfo");
			if (text3 != null)
			{
				if (text3 == "AllProcess")
				{
					text3 = "";
				}
				AddControlSourceSetCode(CsContent0, controlName, "DataSource", text3);
			}
			IList<string> source14 = new List<string> { "BusyBackColor", "BusyForeColor", "CornerRadius", "FreeBackColor", "FreeForeColor" };
			source14.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "Label":
		{
			string attributeByPropertyName23 = GetAttributeByPropertyName(child, "LabelValueType");
			if (attributeByPropertyName23 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "ValueTypeSource", attributeByPropertyName23);
			}
			string attributeByPropertyName24 = GetAttributeByPropertyName(child, "Format");
			if (attributeByPropertyName24 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "FormatSource", attributeByPropertyName24);
			}
			string attributeByPropertyName25 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName25 != null)
			{
				if (attributeByPropertyName25 == "SolutionPath")
				{
					AddControlSourceSetCode2(CsContent0, controlName, "TextSource", attributeByPropertyName25);
				}
				else
				{
					AddControlSourceSetCode(CsContent0, controlName, "TextSource", attributeByPropertyName25);
				}
			}
			string attributeByPropertyName26 = GetAttributeByPropertyName(child, "Text");
			if (attributeByPropertyName26 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "TextDataSource", attributeByPropertyName26);
			}
			IList<string> source7 = new List<string> { "Font", "Foregrond" };
			source7.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "TableControl":
		{
			string attributeByPropertyName15 = GetAttributeByPropertyName(child, "RowCount");
			if (attributeByPropertyName15 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "RowCountSource", attributeByPropertyName15);
			}
			string attributeByPropertyName16 = GetAttributeByPropertyName(child, "ColumnCout");
			if (attributeByPropertyName16 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "ColumnCountSource", attributeByPropertyName16);
			}
			string attributeByPropertyName17 = GetAttributeByPropertyName(child, "ColumnsData");
			if (attributeByPropertyName17 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "ColumnsDataSource", attributeByPropertyName17);
			}
			IList<string> source4 = new List<string> { "Font", "RowTitleName", "Background", "BorderBrush", "Foreground", "TitleColor", "TitleTextColor", "RowBackgroundColor", "AlternatingRowBackgroundColor", "DataGridColumnHeaderBackgroundColor" };
			source4.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "BooleanParamControl":
		{
			string attributeByPropertyName5 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName5 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "DataSource", attributeByPropertyName5);
			}
			break;
		}
		case "NumbericParamControl":
		{
			string attributeByPropertyName60 = GetAttributeByPropertyName(child, "ParamType");
			if (attributeByPropertyName60 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "ParamTypeSource", attributeByPropertyName60);
			}
			string attributeByPropertyName61 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName61 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "NumbericParamSource", attributeByPropertyName61);
			}
			string attributeByPropertyName62 = GetAttributeByPropertyName(child, "TheNumberOfDecimalPlaces");
			if (attributeByPropertyName62 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "TheNumberOfDecimalPlacesSource", attributeByPropertyName62);
			}
			IList<string> source24 = new List<string> { "Font", "Background", "Foreground" };
			source24.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "StringParamControl":
		{
			string attributeByPropertyName40 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName40 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "TextSource", attributeByPropertyName40);
			}
			IList<string> source18 = new List<string> { "Font", "Background", "Foreground" };
			source18.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "CalculatorParamControl":
		{
			string attributeByPropertyName28 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName28 != null)
			{
				AddControlSourceSetCode(CsContent0, controlName, "DataSource", attributeByPropertyName28);
			}
			IList<string> source9 = new List<string> { "Font", "Background", "Foreground" };
			source9.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "CommandButton":
		{
			string attributeByPropertyName57 = GetAttributeByPropertyName(child, "CommandButtonContent");
			if (attributeByPropertyName57 == null)
			{
				AddPropertySetControl(DesignerContent1, controlName, "CommandButtonContent", "按钮");
			}
			string attributeByPropertyName58 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName58 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "DataSource", attributeByPropertyName58);
			}
			string attributeByPropertyName59 = GetAttributeByPropertyName(child, "ValueType");
			if (attributeByPropertyName59 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "ValueTypeSource", attributeByPropertyName59);
			}
			IList<string> source23 = new List<string> { "CommandButtonContent", "CornerRadius", "Font", "Background", "BorderBrush", "Foreground" };
			source23.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "PicBox":
		{
			string attributeByPropertyName37 = GetAttributeByPropertyName(child, "ImageData");
			if (attributeByPropertyName37 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "DataSource", attributeByPropertyName37);
			}
			IList<string> source16 = new List<string> { "Stretch", "Background", "BorderBrush", "BorderThickness" };
			source16.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "SubWindow":
		{
			string attributeByPropertyName20 = GetAttributeByPropertyName(child, "Document");
			if (attributeByPropertyName20 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "DocumentDataSource", attributeByPropertyName20);
			}
			string attributeByPropertyName21 = GetAttributeByPropertyName(child, "Text");
			if (attributeByPropertyName21 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "TextDataSource", attributeByPropertyName21);
			}
			string attributeByPropertyName22 = GetAttributeByPropertyName(child, "SubWindowPassword");
			if (attributeByPropertyName22 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "SubWindowPasswordSource", attributeByPropertyName22);
			}
			IList<string> source6 = new List<string> { "CornerRadius", "Font", "ShowIcon", "Background", "BorderBrush", "Foreground" };
			source6.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "Tab":
		{
			foreach (XmlNode childNode in child.ChildNodes)
			{
				XmlAttributeCollection attributes = childNode.Attributes;
				XmlAttribute xmlAttribute = ((attributes != null) ? attributes.OfType<XmlAttribute>().FirstOrDefault((XmlAttribute p) => p.Name == "Header") : null);
				if (xmlAttribute != null)
				{
					childNode.Attributes.Remove(xmlAttribute);
				}
				XmlAttribute xmlAttribute2 = childNode.Attributes.OfType<XmlAttribute>().FirstOrDefault((XmlAttribute p) => p.Name == "TabItemName");
				string localName2 = childNode.LocalName;
				string value = xmlAttribute2.Value;
				if (!dic_Control.Keys.Contains(localName2))
				{
					dic_Control.Add(localName2, 0);
				}
				else
				{
					dic_Control[localName2]++;
				}
				string text = localName2 + "_" + dic_Control[localName2];
				AddControlToDesigner(DesignerContent0, text, localName2);
				AddInitControl(DesignerContent1, text, localName2);
				AddTabItemNameControl(DesignerContent1, text, value);
				AddControlToChild(DesignerContent1, text, controlName);
				XmlNode firstChild = childNode.FirstChild;
				double leftOffset2 = 0.0;
				double topOffset2 = 0.0;
				string attributeByPropertyName8 = GetAttributeByPropertyName(firstChild, "Width");
				if (attributeByPropertyName8 != null)
				{
					string attributeByPropertyName9 = GetAttributeByPropertyName(child, "Width");
					leftOffset2 = (double.Parse(attributeByPropertyName9) - double.Parse(attributeByPropertyName8)) / 2.0;
				}
				string attributeByPropertyName10 = GetAttributeByPropertyName(firstChild, "Height");
				if (attributeByPropertyName10 != null)
				{
					string attributeByPropertyName11 = GetAttributeByPropertyName(child, "Height");
					topOffset2 = (double.Parse(attributeByPropertyName11) - 40.0 - double.Parse(attributeByPropertyName10)) / 2.0;
				}
				AddControlCodeWinForOneChildNodes(codeCreateManager, level, firstChild, text, leftOffset2, topOffset2);
			}
			break;
		}
		case "SignalStatusLightControl":
		{
			string attributeByPropertyName55 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName55 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "DataSource", attributeByPropertyName55);
			}
			string attributeByPropertyName56 = GetAttributeByPropertyName(child, "SignalLightContent");
			if (attributeByPropertyName56 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "SignalLightContentDataSource", attributeByPropertyName56);
			}
			break;
		}
		case "GroupBox":
		{
			foreach (XmlNode childNode2 in child.ChildNodes)
			{
				if (childNode2.Name == "Grid")
				{
					double num = 0.0;
					double num2 = 0.0;
					string attributeByPropertyName49 = GetAttributeByPropertyName(childNode2, "Width");
					if (attributeByPropertyName49 != null)
					{
						string attributeByPropertyName50 = GetAttributeByPropertyName(child, "Width");
						num = (double.Parse(attributeByPropertyName50) - double.Parse(attributeByPropertyName49)) / 2.0;
					}
					else
					{
						num = 6.0;
					}
					string attributeByPropertyName51 = GetAttributeByPropertyName(childNode2, "Height");
					if (attributeByPropertyName51 != null)
					{
						string attributeByPropertyName52 = GetAttributeByPropertyName(child, "Height");
						num2 = (double.Parse(attributeByPropertyName52) - 28.0 - double.Parse(attributeByPropertyName51)) / 2.0 + 28.0;
					}
					else
					{
						num2 = 28.0;
					}
					AddControlCodeWinForOneChildNodes(codeCreateManager, level, childNode2, controlName, num, num2);
				}
			}
			IList<string> source21 = new List<string> { "Header" };
			source21.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "ConditionalLightControl":
		{
			string attributeByPropertyName38 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName38 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "DataSource", attributeByPropertyName38);
			}
			string attributeByPropertyName39 = GetAttributeByPropertyName(child, "ParamType");
			if (attributeByPropertyName39 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "ParamTypeSource", attributeByPropertyName39);
			}
			IList<string> source17 = new List<string> { "GreaterThanTheValueColor", "LessThanTheValueColor", "DefaultValueColor", "GreaterThanTheValueBorderColor", "LessThanTheValueBorderColor", "DefaultValueBorderColor", "GreaterThanTheValueThreshold", "LessThanTheValueThreshold" };
			source17.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "MethodButton":
		{
			string attributeByPropertyName31 = GetAttributeByPropertyName(child, "ImageData");
			if (attributeByPropertyName31 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "ImageDataSource", attributeByPropertyName31);
			}
			IList<string> source11 = new List<string>
			{
				"Text", "ClickColor", "DataPathA", "FuncParameterA", "MethodTypeA", "ModuleFullNameA", "Stretch", "CornerRadius", "Font", "Background",
				"BorderBrush", "Foreground"
			};
			source11.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "LogControl":
		{
			IList<string> source12 = new List<string> { "TitleColor", "TitleTextColor", "GridHeadColor", "GridHeadTextColor", "GridBackgroud", "ZebraStripeColor", "ForeColor" };
			source12.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "WorldClock":
		{
			string attributeByPropertyName13 = GetAttributeByPropertyName(child, "DisplayTypeSelect");
			if (attributeByPropertyName13 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "DisplayTypeSelectSource", attributeByPropertyName13);
			}
			string attributeByPropertyName14 = GetAttributeByPropertyName(child, "TimeZoneSelect");
			if (attributeByPropertyName14 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "TimeZoneSelectSource", attributeByPropertyName14);
			}
			IList<string> source3 = new List<string> { "ForeColor", "Font" };
			source3.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "PieControl":
		{
			string attributeByPropertyName12 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName12 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "BindingPathSource", attributeByPropertyName12);
			}
			IList<string> source2 = new List<string> { "TitleColor", "TitleTextColor", "ControlBackground" };
			source2.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "ProductionStatistics":
		{
			string attributeByPropertyName46 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName46 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "BindingPathSource", attributeByPropertyName46);
			}
			string attributeByPropertyName47 = GetAttributeByPropertyName(child, "ShowColsInfoA");
			if (attributeByPropertyName47 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "ShowColsInfoASource", attributeByPropertyName46);
			}
			string attributeByPropertyName48 = GetAttributeByPropertyName(child, "DisplayNumSelect");
			if (attributeByPropertyName48 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "DisplayNumSelectSource", attributeByPropertyName48);
			}
			IList<string> source20 = new List<string> { "TitleColor", "TitleTextColor", "GridHeadColor", "GridHeadTextColor", "GridBackgroud", "ZebraStripeColor", "ForeColor" };
			source20.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "MultilineDiagram":
		{
			string attributeByPropertyName35 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName35 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "BindingPathSource", attributeByPropertyName35);
			}
			string attributeByPropertyName36 = GetAttributeByPropertyName(child, "DisplayNumSelect");
			if (attributeByPropertyName36 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "DisplayNumSelectSource", attributeByPropertyName36);
			}
			IList<string> source15 = new List<string> { "TitleColor", "TitleTextColor", "GraphBackground", "CoordinateAxisColor" };
			source15.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "LineDiagramArray":
		{
			string attributeByPropertyName29 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName29 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "BindingPathSource", attributeByPropertyName29);
			}
			string attributeByPropertyName30 = GetAttributeByPropertyName(child, "DisplayNumSelect");
			if (attributeByPropertyName30 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "DisplayNumSelectSource", attributeByPropertyName30);
			}
			IList<string> source10 = new List<string> { "TitleColor", "TitleTextColor", "GraphBackground", "CoordinateAxisColor" };
			source10.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "LabelArray":
		{
			string attributeByPropertyName18 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName18 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "BindingPathSource", attributeByPropertyName18);
			}
			string attributeByPropertyName19 = GetAttributeByPropertyName(child, "DisplayTypeSelect");
			if (attributeByPropertyName19 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "DisplayTypeSelectSource", attributeByPropertyName19);
			}
			IList<string> source5 = new List<string> { "TitleColor", "TitleTextColor", "Font", "Foreground" };
			source5.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "ParamSettingsArray":
		{
			string attributeByPropertyName6 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName6 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "BindingPathSource", attributeByPropertyName6);
			}
			string attributeByPropertyName7 = GetAttributeByPropertyName(child, "DisplayTypeSelect");
			if (attributeByPropertyName7 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "DisplayTypeSelectSource", attributeByPropertyName7);
			}
			IList<string> source = new List<string> { "TitleColor", "TitleTextColor", "Font", "Foreground" };
			source.ToList().ForEach((string x) =>
			{
				string attributeByPropertyName63 = GetAttributeByPropertyName(child, x);
				if (attributeByPropertyName63 != null)
				{
					AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName63);
				}
			});
			break;
		}
		case "StatusBar":
		{
			string attributeByPropertyName4 = GetAttributeByPropertyName(child, "BindingPath");
			if (attributeByPropertyName4 != null)
			{
				AddControlSourceSetCode2(CsContent0, controlName, "BindingPath", attributeByPropertyName4);
			}
			break;
		}
		}
	}

	private XmlDocument GetDesignerPageXml()
	{
		MemoryStream solutionDesignerBuffer = DocumentManager.Instance().SolutionDesignerBuffer;
		if (solutionDesignerBuffer == null)
		{
			return null;
		}
		solutionDesignerBuffer.Position = 0L;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(solutionDesignerBuffer);
		return xmlDocument;
	}

	private void SetIconFun(CodeCreateManager codeCreateManager)
	{
		if (!File.Exists(iconPath))
		{
			return;
		}
		codeCreateManager.IcoName = Path.GetFileName(iconPath);
		codeCreateManager.AddContentInfo(codeCreateManager.IcoName);
		string text = Path.Combine(solutionPath, solutionName, solutionName);
		if (!Directory.Exists(text))
		{
			try
			{
				Directory.CreateDirectory(text);
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
		}
		File.Copy(iconPath, Path.Combine(text, codeCreateManager.IcoName), overwrite: true);
	}

	private Tuple<double, double> ConvertMarginToLocation(string margin)
	{
		string[] array = margin.Split(',');
		if (array.Count() != 2 && array.Count() != 4)
		{
			return new Tuple<double, double>(0.0, 0.0);
		}
		return new Tuple<double, double>(double.Parse(array[0]), double.Parse(array[1]));
	}

	private void AddControlToDesigner(StringBuilder sb, string controlName, string localName)
	{
		sb.Append($"                private {localName} {controlName};").Append(Environment.NewLine);
	}

	private void AddControlToChild(StringBuilder sb, string controlName, string parentName = null)
	{
		string arg = (string.IsNullOrEmpty(parentName) ? "" : ".");
		sb.Append($"               this.{parentName}{arg}Controls.Add({controlName});").Append(Environment.NewLine);
	}

	private void AddControlToChildWidthColumnAndRow(StringBuilder sb, string controlName, string parentName, int column, int row)
	{
		sb.Append($"               this.{parentName}.Controls.Add({controlName},{column},{row});").Append(Environment.NewLine);
	}

	private void AddDockControl(StringBuilder sb, string controlName)
	{
		sb.Append($"                 this.{controlName}.Dock = System.Windows.Forms.DockStyle.Fill;").Append(Environment.NewLine);
	}

	private void SetClientSize(StringBuilder sb, int x, int y)
	{
		sb.Append($"                 this.ClientSize = new System.Drawing.Size({x},{y});").Append(Environment.NewLine);
	}

	private void SetWinformProperty(StringBuilder sb, string propertyName, string propertyValue)
	{
		sb.Append($"                 this.{propertyName} = \"{propertyValue}\";").Append(Environment.NewLine);
	}

	private void AddInitControl(StringBuilder sb, string controlName, string localName)
	{
		sb.Append($"                 this.{controlName} = new {localName}();").Append(Environment.NewLine);
	}

	private void AddLocationControl(StringBuilder sb, string controlName, int x, int y, int leftOffset = 0, int topOffset = 0)
	{
		sb.Append($"                 this.{controlName}.Location = new System.Drawing.Point({x + leftOffset},{y + topOffset});").Append(Environment.NewLine);
	}

	private void AddColumnOrRowStyles(StringBuilder sb, string controlName, string propertyName, string stylesType, string sizeType, string value)
	{
		sb.Append($"               this.{controlName}.{propertyName}.Add(new System.Windows.Forms.{stylesType}(System.Windows.Forms.SizeType.{sizeType}, {value}));").Append(Environment.NewLine);
	}

	private void SetColumnSpan(StringBuilder sb, string controlName, string parentControl, int columnSpan)
	{
		sb.Append($"               this.{parentControl}.SetColumnSpan(this.{controlName},{columnSpan});").Append(Environment.NewLine);
	}

	private void SetRowSpan(StringBuilder sb, string controlName, string parentControl, int rowSpan)
	{
		sb.Append($"               this.{parentControl}.SetRowSpan(this.{controlName},{rowSpan});").Append(Environment.NewLine);
	}

	private void AddFitResult(StringBuilder sb, string controlName, bool value)
	{
		sb.Append($"                 this.{controlName}.FitSize = {value.ToString().ToLower()};").Append(Environment.NewLine);
	}

	private void AddNameControl(StringBuilder sb, string controlName)
	{
		sb.Append($"                 this.{controlName}.Name = \"{controlName}\";").Append(Environment.NewLine);
	}

	private void AddTabItemNameControl(StringBuilder sb, string controlName, string realName)
	{
		sb.Append($"                 this.{controlName}.TabItemName = \"{realName}\";").Append(Environment.NewLine);
	}

	private void AddSizeControl(StringBuilder sb, string controlName, int x, int y)
	{
		sb.Append($"                 this.{controlName}.Size = new System.Drawing.Size({x},{y});").Append(Environment.NewLine);
	}

	private void AddPropertySetControl(StringBuilder sb, string controlName, string propertyName, string value)
	{
		sb.Append($"                 this.{controlName}.{propertyName} = \"{value}\";").Append(Environment.NewLine);
	}

	private void AddPropertySetControl(StringBuilder sb, string controlName, string propertyName, int ivalue)
	{
		sb.Append($"                 this.{controlName}.{propertyName} = {ivalue};").Append(Environment.NewLine);
	}
}
