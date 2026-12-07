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
using SunEyeVision.Log;
using SunEyeVision.Frontend.Base.Interface;
using SunEyeVision.Frontend.Base.Utility;
using SunEyeVision.FrontendUI.WPF.Controls;
using SunEyeVision.FrontendUI.WPF.Helper;
using SunEyeVision.Util;
using SunEyeVision.CodeBuild;
using SunEyeVision.CommonData;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.WPF.Coding;

internal class CodeCreateBuilder : NotifyPropertyChangedBase
{
	private const string _CompileDefeatedTipsKey = "Compile Defeated";

	private const string _XamlNullKey = "{x:Null}";

	private string solutionPath = string.Empty;

	private string solutionName = string.Empty;

	private string projectName = string.Empty;

	private string iconPath = string.Empty;

	private string solutionType = string.Empty;

	private const string SolutionName = "release.sol";

	private string tPath;

	private string sPath;

	private const string tempSFolder = ".\\TempSolution";

	private static string SubWindowCon = "${StandardHeader.C#}\r\nusing System;\r\nusing System.Windows;\r\n\r\nnamespace ${StandardNamespace}\r\n{\r\n    /// <summary>\r\n    /// [WinName].xaml\r\n    /// </summary>\r\n    public partial class [WinName]\r\n    {\r\n        public [WinName]()\r\n        {\r\n            InitializeComponent();\r\n            this.DataContext = AppDataCenter.CreateInstance();\r\n        }\r\n${MainWindow_CS_Part0}\r\n    }\r\n}";

	public bool _IsShowProgressMask;

	public string _ProgressMessage;

	private FrontendWindow fWindow;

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

	public void FrontCreateCode(FrontendWindow frontendWindow)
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
			tPath = Path.GetFullPath(Path.Combine(".\\TempSolution", "release.sol"));
			sPath = Path.Combine(text, "release.sol");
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
					LogHelper.frontedLog.Error((object)ex);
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
				}
				catch (Exception ex3)
				{
					LogHelper.frontedLog.Error((object)ex3);
					SevMessageBox.Show(ex3.Message);
					fWindow.IsCodeCreating = false;
					return;
				}
				DoCreateCode();
			});
		}
		catch (Exception ex2)
		{
			LogHelper.frontedLog.Error((object)ex2);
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
			LogHelper.frontedLog.Error((object)ex);
			SevMessageBox.Show(ResourceBinding.FindResoure("Lang_CopyFolderFail") + Environment.NewLine + ex.Message);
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
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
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
			throw new Exception(ResourceBinding.FindResoure("Lang_Path") + ResourceBinding.FindResoure("不存在") + ":" + from);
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
			throw new Exception(ResourceBinding.FindResoure("Lang_Path") + ResourceBinding.FindResoure("不存在") + ":" + from);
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
			LogHelper.frontedLog.Error((object)("加载动态库配置文件异常:" + ex.ToString()));
		}
		finally
		{
			textReader?.Close();
		}
		text = text.Trim().Replace("\n", "");
		return text.Split('\r');
	}

	private void CreateCode()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		try
		{
			DocumentManager.Instance().isSolutionDesignerBuffer_Loaded = false;
			MemoryStream solutionDesignerBuffer = DocumentManager.Instance().SolutionDesignerBuffer;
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
						catch (Exception ex)
						{
							LogHelper.frontedLog.Error((object)ex);
						}
					}
					File.Copy(iconPath, Path.Combine(text, val.IcoName), overwrite: true);
				}
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				val.AddFileStringParser("LanguageDefine", (ResourceBinding.FindResoure("Language") == "DefaultCH") ? "Chinese" : "English");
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
				if (solutionType.Equals("1"))
				{
					if (!val.CompileCode(text3))
					{
						throw new Exception(ResourceBinding.FindResoure("Compile Defeated"));
					}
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
					catch (Exception ex2)
					{
						LogHelper.frontedLog.Error((object)ex2);
					}
				}
				else if (!solutionType.Equals("2") && !val.CompileCode(text3))
				{
					throw new Exception(ResourceBinding.FindResoure("Compile Defeated"));
				}
				SevMessageBox.Show(ResourceBinding.FindResoure("导出") + ResourceBinding.FindResoure("成功"));
				Process.Start("explorer.exe", Path.Combine(solutionPath, solutionName));
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex3)
		{
			LogHelper.frontedLog.Error((object)ex3);
			SevMessageBox.Show(ex3.Message);
		}
	}

	private void InsertWindowData(CodeCreateManager codeCreateManager, string winName, int level, XmlDocument cc, XmlDocument doc, StringBuilder bindingContent, StringBuilder bindingPropertyContent, string subWindowTitle)
	{
		string text = winName + "_CS_Part0";
		codeCreateManager.AddFileStringParser(text, "");
		StringBuilder stringBuilder = new StringBuilder();
		XmlNode firstChild = doc.FirstChild;
		RootControl ctrl = null;
		fWindow.Dispatcher.Invoke(() =>
		{
			ctrl = XamlReader.Parse(doc.InnerXml) as RootControl;
		});
		XmlDocument windoc = cc.Clone() as XmlDocument;
		XmlNode newBook = windoc.ImportNode(firstChild, deep: true);
		XmlNode wfc = windoc.LastChild;
		wfc.AppendChild(newBook);
		ArrayList arrayList = new ArrayList();
		if (!(ctrl is Root))
		{
			if (wfc.Attributes != null)
			{
				arrayList.AddRange(wfc.Attributes);
			}
			foreach (XmlAttribute item in arrayList)
			{
				if (item.Name == "Loaded" || item.Name == "Closing")
				{
					wfc.Attributes?.Remove(item);
				}
			}
		}
		arrayList = new ArrayList();
		if (newBook.Attributes != null)
		{
			arrayList.AddRange(newBook.Attributes);
		}
		foreach (XmlAttribute item2 in arrayList)
		{
			if (item2.Name.StartsWith("xmlns") || item2.Name.StartsWith("mc:") || item2.Name == "Title" || item2.Name == "Size" || item2.Name == "Width" || item2.Name == "Height" || item2.Name == "HeaderBrush")
			{
				newBook.Attributes.Remove(item2);
			}
		}
		List<XmlNode> list = newBook.ChildNodes.OfType<XmlNode>().ToList();
		XmlNode xmlNode = list.FirstOrDefault((XmlNode x) => x.Name.Contains(".Resource"));
		if (xmlNode != null)
		{
			newBook.RemoveChild(xmlNode);
		}
		AddControlCode(codeCreateManager, level, cc, windoc, bindingContent, bindingPropertyContent, newBook, stringBuilder);
		fWindow.Dispatcher.Invoke(() =>
		{
			if (ctrl is Root && !string.IsNullOrEmpty((ctrl as Root).Title))
			{
				CodingHelper.AddAttributeWidthValue(windoc, wfc, "Title", (ctrl as Root).Title);
			}
			else
			{
				CodingHelper.AddAttributeWidthValue(windoc, wfc, "Title", subWindowTitle);
			}
			CodingHelper.AddAttributeWidthValue(windoc, wfc, "BorderBrush", new SolidColorBrush(Color.FromRgb(33, 33, 33)).ToString());
			CodingHelper.AddAttributeWidthValue(windoc, wfc, "SizeAble", "False");
			CodingHelper.AddAttributeWidthValue(windoc, wfc, "Height", (ctrl.Height + 34.0).ToString());
			CodingHelper.AddAttributeWidthValue(windoc, wfc, "Width", (ctrl.Width + 4.0).ToString());
			if (ctrl.HeaderBrush != null)
			{
				string text5 = ctrl.HeaderBrush.ToString();
				if (text5 != "System.Windows.Media.LinearGradientBrush" && text5 != "System.Windows.Media.RadialGradientBrush")
				{
					CodingHelper.AddAttributeWidthValue(windoc, wfc, "HeaderBrush", ctrl.HeaderBrush.ToString());
				}
				else
				{
					XmlNode xmlNode2 = list.FirstOrDefault((XmlNode x) => x.Name.Contains("Root.HeaderBrush"));
					if (xmlNode2 != null)
					{
						XmlDocument xmlDocument = new XmlDocument();
						XmlNode xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, wfc.Name + ".HeaderBrush", wfc.FirstChild.NamespaceURI);
						xmlNode3.InnerXml = xmlNode2.InnerXml;
						XmlNode newChild = wfc.OwnerDocument.ImportNode(xmlNode3, deep: true);
						wfc.InsertBefore(newChild, wfc.FirstChild);
						newBook.RemoveChild(xmlNode2);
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
		text2 = text2.Replace(" xmlns", "\r\n    xmlns").Replace(" Title", "\r\n    Title").Replace("xmlns:controls=\"clr-namespace:SunEyeVision.FrontendUI.WPF.Controls;assembly=SunEyeVision.FrontendUI.WPF\"", "");
		int num = text2.LastIndexOf("</controls:Root>");
		if (!(ctrl is Root))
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

	private void AddControlCode(CodeCreateManager codeCreateManager, int level, XmlDocument cc, XmlDocument windoc, StringBuilder bindingContent, StringBuilder bindingPropertyContent, XmlNode newBook, StringBuilder mainCodeContent)
	{
		for (int i = 0; i < newBook.ChildNodes.Count; i++)
		{
			XmlNode xmlNode = newBook.ChildNodes[i];
			string localName = xmlNode.LocalName;
			if (localName == "Root.Background" || localName == "Root.HeaderBrush")
			{
				continue;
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
			CodingHelper.AddAttributeWidthValue(windoc, xmlNode, "Name", text, "http://schemas.microsoft.com/winfx/2006/xaml");
			switch (localName)
			{
			case "ImageControl":
			{
				IDataSource sourceByBindingPath = GetSourceByBindingPath(xmlNode, "image");
				string attributeByPropertyName29 = GetAttributeByPropertyName(xmlNode, "ImageSourceInfo");
				if (attributeByPropertyName29 != null)
				{
					AddControlSourceSetCode(bindingContent, text, "ImageSource", attributeByPropertyName29);
				}
				string attributeByPropertyName30 = GetAttributeByPropertyName(xmlNode, "ShapeObjectPath");
				if (attributeByPropertyName30 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "ShapeObjectPathSource", attributeByPropertyName30);
				}
				string attributeByPropertyName31 = GetAttributeByPropertyName(xmlNode, "LayerOverlayInfo1");
				if (attributeByPropertyName31 != null)
				{
					AddControlSourceSetCode(bindingContent, text, "LayerOverlayInfo1Source", attributeByPropertyName31);
				}
				string attributeByPropertyName32 = GetAttributeByPropertyName(xmlNode, "LayerOverlayInfo2");
				if (attributeByPropertyName32 != null)
				{
					AddControlSourceSetCode(bindingContent, text, "LayerOverlayInfo2Source", attributeByPropertyName32);
				}
				string attributeByPropertyName33 = GetAttributeByPropertyName(xmlNode, "LayerOverlayInfo3");
				if (attributeByPropertyName33 != null)
				{
					AddControlSourceSetCode(bindingContent, text, "LayerOverlayInfo3Source", attributeByPropertyName33);
				}
				break;
			}
			case "MultiImageControl":
			{
				string attributeByPropertyName16 = GetAttributeByPropertyName(xmlNode, "NumberOfScreens");
				if (attributeByPropertyName16 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "NumberOfScreensSource", attributeByPropertyName16);
				}
				string attributeByPropertyName17 = GetAttributeByPropertyName(xmlNode, "MultiImageData");
				if (attributeByPropertyName17 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "MultiImageDataSource", attributeByPropertyName17);
				}
				break;
			}
			case "Controller":
			{
				string text2 = GetAttributeByPropertyName(xmlNode, "DataSourceInfo");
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
				string attributeByPropertyName21 = GetAttributeByPropertyName(xmlNode, "ControlType");
				if (attributeByPropertyName21 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "ControlTypeSource", attributeByPropertyName21);
				}
				else
				{
					AddControlSourceSetCode2(CsContent0, text, "ControlTypeSource", "Both");
				}
				break;
			}
			case "OKNGControl":
			{
				string attributeByPropertyName23 = GetAttributeByPropertyName(xmlNode, "BindingPath");
				if (attributeByPropertyName23 != null)
				{
					AddControlSourceSetCode(bindingContent, text, "DataSource", attributeByPropertyName23);
				}
				string attributeByPropertyName24 = GetAttributeByPropertyName(xmlNode, "OKContent");
				if (attributeByPropertyName24 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "OKContentSource", attributeByPropertyName24);
				}
				string attributeByPropertyName25 = GetAttributeByPropertyName(xmlNode, "NGContent");
				if (attributeByPropertyName25 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "NGContentSource", attributeByPropertyName25);
				}
				break;
			}
			case "WorkStatusControl":
			{
				string text3 = GetAttributeByPropertyName(xmlNode, "DataSourceInfo");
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
				CodingHelper.AddAttributeWidthValue(windoc, xmlNode, "Width", "Auto");
				string attributeByPropertyName3 = GetAttributeByPropertyName(xmlNode, "LabelValueType");
				if (attributeByPropertyName3 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "ValueTypeSource", attributeByPropertyName3);
				}
				string attributeByPropertyName4 = GetAttributeByPropertyName(xmlNode, "Format");
				if (attributeByPropertyName4 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "FormatSource", attributeByPropertyName4);
				}
				string attributeByPropertyName5 = GetAttributeByPropertyName(xmlNode, "BindingPath");
				if (attributeByPropertyName5 != null)
				{
					if (attributeByPropertyName5 == "SolutionPath")
					{
						AddControlSourceSetCode2(bindingContent, text, "TextSource", attributeByPropertyName5);
					}
					else
					{
						AddControlSourceSetCode(bindingContent, text, "TextSource", attributeByPropertyName5);
					}
				}
				string attributeByPropertyName6 = GetAttributeByPropertyName(xmlNode, "Text");
				if (attributeByPropertyName6 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "TextDataSource", attributeByPropertyName6);
				}
				break;
			}
			case "TableControl":
			{
				string attributeByPropertyName13 = GetAttributeByPropertyName(xmlNode, "RowCount");
				if (attributeByPropertyName13 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "RowCountSource", attributeByPropertyName13);
				}
				string attributeByPropertyName14 = GetAttributeByPropertyName(xmlNode, "ColumnCout");
				if (attributeByPropertyName14 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "ColumnCountSource", attributeByPropertyName14);
				}
				string attributeByPropertyName15 = GetAttributeByPropertyName(xmlNode, "ColumnsData");
				if (attributeByPropertyName15 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "ColumnsDataSource", attributeByPropertyName15);
				}
				break;
			}
			case "BooleanParamControl":
			{
				string attributeByPropertyName9 = GetAttributeByPropertyName(xmlNode, "BindingPath");
				if (attributeByPropertyName9 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "DataSource", attributeByPropertyName9);
				}
				break;
			}
			case "NumbericParamControl":
			{
				string attributeByPropertyName26 = GetAttributeByPropertyName(xmlNode, "ParamType");
				if (attributeByPropertyName26 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "ParamTypeSource", attributeByPropertyName26);
				}
				string attributeByPropertyName27 = GetAttributeByPropertyName(xmlNode, "BindingPath");
				if (attributeByPropertyName27 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "NumbericParamSource", attributeByPropertyName27);
				}
				break;
			}
			case "StringParamControl":
			{
				string attributeByPropertyName22 = GetAttributeByPropertyName(xmlNode, "BindingPath");
				if (attributeByPropertyName22 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "TextSource", attributeByPropertyName22);
				}
				break;
			}
			case "CalculatorParamControl":
			{
				string attributeByPropertyName12 = GetAttributeByPropertyName(xmlNode, "BindingPath");
				if (attributeByPropertyName12 != null)
				{
					AddControlSourceSetCode(bindingContent, text, "DataSource", attributeByPropertyName12);
				}
				break;
			}
			case "CommandButton":
			{
				string attributeByPropertyName7 = GetAttributeByPropertyName(xmlNode, "BindingPath");
				if (attributeByPropertyName7 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "DataSource", attributeByPropertyName7);
				}
				string attributeByPropertyName8 = GetAttributeByPropertyName(xmlNode, "ValueType");
				if (attributeByPropertyName8 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "ValueTypeSource", attributeByPropertyName8);
				}
				break;
			}
			case "PicBox":
			{
				string attributeByPropertyName28 = GetAttributeByPropertyName(xmlNode, "ImageData");
				if (attributeByPropertyName28 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "DataSource", attributeByPropertyName28);
				}
				break;
			}
			case "SubWindow":
			{
				string attributeByPropertyName18 = GetAttributeByPropertyName(xmlNode, "Document");
				if (attributeByPropertyName18 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "DocumentDataSource", attributeByPropertyName18);
				}
				string attributeByPropertyName19 = GetAttributeByPropertyName(xmlNode, "Text");
				if (attributeByPropertyName19 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "TextDataSource", attributeByPropertyName19);
				}
				string attributeByPropertyName20 = GetAttributeByPropertyName(xmlNode, "SubWindowPassword");
				if (attributeByPropertyName20 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "SubWindowPasswordSource", attributeByPropertyName20);
				}
				break;
			}
			case "Tab":
				foreach (XmlNode childNode in xmlNode.ChildNodes)
				{
					XmlAttributeCollection attributes = childNode.Attributes;
					XmlAttribute xmlAttribute = ((attributes != null) ? attributes.OfType<XmlAttribute>().FirstOrDefault((XmlAttribute p) => p.Name == "Header") : null);
					if (xmlAttribute != null)
					{
						childNode.Attributes?.Remove(xmlAttribute);
					}
					XmlNode firstChild = childNode.FirstChild;
					AddControlCode(codeCreateManager, level, cc, windoc, bindingContent, bindingPropertyContent, firstChild, mainCodeContent);
				}
				break;
			case "SignalStatusLightControl":
			{
				string attributeByPropertyName10 = GetAttributeByPropertyName(xmlNode, "BindingPath");
				if (attributeByPropertyName10 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "DataSource", attributeByPropertyName10);
				}
				string attributeByPropertyName11 = GetAttributeByPropertyName(xmlNode, "SignalLightContent");
				if (attributeByPropertyName11 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "SignalLightContentDataSource", attributeByPropertyName11);
				}
				break;
			}
			case "GroupBox":
				foreach (XmlNode childNode2 in xmlNode.ChildNodes)
				{
					if (childNode2.Name == "Grid")
					{
						AddControlCode(codeCreateManager, level, cc, windoc, bindingContent, bindingPropertyContent, childNode2, mainCodeContent);
					}
				}
				break;
			case "ConditionalLightControl":
			{
				string attributeByPropertyName = GetAttributeByPropertyName(xmlNode, "BindingPath");
				if (attributeByPropertyName != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "DataSource", attributeByPropertyName);
				}
				string attributeByPropertyName2 = GetAttributeByPropertyName(xmlNode, "ParamType");
				if (attributeByPropertyName2 != null)
				{
					AddControlSourceSetCode2(bindingContent, text, "ParamTypeSource", attributeByPropertyName2);
				}
				break;
			}
			}
			ArrayList arrayList = new ArrayList();
			if (xmlNode.Attributes != null)
			{
				arrayList.AddRange(xmlNode.Attributes);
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
				case "Text":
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
				case "Width":
				case "ControlType":
					xmlNode.Attributes.Remove(item);
					break;
				}
			}
		}
	}

	private void AddControlSourceSetCode(StringBuilder sb, string controlName, string propertyName, string imageSourcePath)
	{
		sb.Append($"                {controlName}.{propertyName} = SevSolution.Instance[\"{imageSourcePath}\"];").Append(Environment.NewLine);
	}

	private void AddControlSourceSetCode2(StringBuilder sb, string controlName, string propertyName, string imageSourcePath)
	{
		sb.Append($"                {controlName}.{propertyName} = new StringBuilder(\"{imageSourcePath}\");").Append(Environment.NewLine);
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
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		try
		{
			XmlDocument designerPageXml = GetDesignerPageXml();
			CodeCreateManager val = new CodeCreateManager();
			try
			{
				SetIconFun(val);
				CsContent0 = new StringBuilder();
				DesignerContent0 = new StringBuilder();
				DesignerContent1 = new StringBuilder();
				val.AddFileStringParser("LanguageDefine", (ResourceBinding.FindResoure("Language") == "DefaultCH") ? "Chinese" : "English");
				val.AddFileStringParser("Form1_CS_Part0", "");
				val.AddFileStringParser("Designer_Part0", "");
				val.AddFileStringParser("Designer_Part1", "");
				dic_Control.Clear();
				dic_Source.Clear();
				spDic.Clear();
				InsertWindowDataWin(val, "Form1", 0, designerPageXml, "");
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
						throw new Exception(ResourceBinding.FindResoure("Compile Defeated"));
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
					catch (Exception ex)
					{
						LogHelper.frontedLog.Error((object)ex);
					}
				}
				else if (!solutionType.Equals("2") && !val.CompileCode(text2))
				{
					throw new Exception(ResourceBinding.FindResoure("Compile Defeated"));
				}
				SevMessageBox.Show(ResourceBinding.FindResoure("导出") + ResourceBinding.FindResoure("成功"));
				Process.Start("explorer.exe", Path.Combine(solutionPath, solutionName));
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex2)
		{
			LogHelper.frontedLog.Error((object)ex2);
			SevMessageBox.Show(ex2.Message);
		}
	}

	private void InsertWindowDataWin(CodeCreateManager codeCreateManager, string winName, int level, XmlDocument doc, string subWindowTitle)
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlNode firstChild = doc.FirstChild;
		XmlNode xmlNode = firstChild.Clone();
		RootControl ctrl = null;
		int width = 0;
		int height = 0;
		fWindow.Dispatcher.Invoke(() =>
		{
			ctrl = XamlReader.Parse(doc.InnerXml) as RootControl;
			width = (int.TryParse(ctrl.Width.ToString(), out width) ? (int.Parse(ctrl.Width.ToString()) + 4) : 726);
			height = (int.TryParse(ctrl.Height.ToString(), out height) ? (int.Parse(ctrl.Height.ToString()) + 34) : 568);
		});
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
		List<XmlNode> source = xmlNode.ChildNodes.OfType<XmlNode>().ToList();
		XmlNode xmlNode2 = source.FirstOrDefault((XmlNode x) => x.Name.Contains(".Resource"));
		if (xmlNode2 != null)
		{
			xmlNode.RemoveChild(xmlNode2);
		}
		string text = xmlNode.Attributes?.GetNamedItem("x:Name").Value;
		string localName = xmlNode.LocalName;
		AddControlToDesigner(DesignerContent0, text, localName);
		SetClientSize(DesignerContent1, width, height);
		AddInitControl(DesignerContent1, text, localName);
		AddDockControl(DesignerContent1, text);
		AddLocationControl(DesignerContent1, text, 0, 0);
		AddNameControl(DesignerContent1, text);
		AddControlToChild(DesignerContent1, text);
		AddControlCodeWin(codeCreateManager, level, xmlNode, text);
	}

	private void AddControlCodeWin(CodeCreateManager codeCreateManager, int level, XmlNode newBook, string parentName, double leftOffset = 0.0, double topOffset = 0.0)
	{
		for (int num = newBook.ChildNodes.Count - 1; num >= 0; num--)
		{
			XmlNode child = newBook.ChildNodes[num];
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
				string attributeByPropertyName34 = GetAttributeByPropertyName(child, "ImageSourceInfo");
				if (attributeByPropertyName34 != null)
				{
					AddControlSourceSetCode(CsContent0, controlName, "ImageSource", attributeByPropertyName34);
				}
				string attributeByPropertyName35 = GetAttributeByPropertyName(child, "ShapeObjectPath");
				if (attributeByPropertyName35 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "ShapeObjectPathSource", attributeByPropertyName35);
				}
				string attributeByPropertyName36 = GetAttributeByPropertyName(child, "LayerOverlayInfo1");
				if (attributeByPropertyName36 != null)
				{
					AddControlSourceSetCode(CsContent0, controlName, "LayerOverlayInfo1Source", attributeByPropertyName36);
				}
				string attributeByPropertyName37 = GetAttributeByPropertyName(child, "LayerOverlayInfo2");
				if (attributeByPropertyName37 != null)
				{
					AddControlSourceSetCode(CsContent0, controlName, "LayerOverlayInfo2Source", attributeByPropertyName37);
				}
				string attributeByPropertyName38 = GetAttributeByPropertyName(child, "LayerOverlayInfo3");
				if (attributeByPropertyName38 != null)
				{
					AddControlSourceSetCode(CsContent0, controlName, "LayerOverlayInfo3Source", attributeByPropertyName38);
				}
				IList<string> source10 = new List<string> { "HorizontalOffset", "CrossThickness", "ShowCross", "VerticalOffset", "CrossBrush", "Background", "BorderBrush" };
				source10.ToList().ForEach((string x) =>
				{
					string attributeByPropertyName46 = GetAttributeByPropertyName(child, x);
					if (attributeByPropertyName46 != null)
					{
						AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName46);
					}
				});
				break;
			}
			case "MultiImageControl":
			{
				string attributeByPropertyName44 = GetAttributeByPropertyName(child, "NumberOfScreens");
				if (attributeByPropertyName44 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "NumberOfScreensSource", attributeByPropertyName44);
				}
				string attributeByPropertyName45 = GetAttributeByPropertyName(child, "MultiImageData");
				if (attributeByPropertyName45 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "MultiImageDataSource", attributeByPropertyName45);
				}
				IList<string> source14 = new List<string> { "CrossBrush", "Background", "BorderBrush" };
				source14.ToList().ForEach((string x) =>
				{
					string attributeByPropertyName46 = GetAttributeByPropertyName(child, x);
					if (attributeByPropertyName46 != null)
					{
						AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName46);
					}
				});
				break;
			}
			case "Controller":
			{
				string text = GetAttributeByPropertyName(child, "DataSourceInfo");
				if (text != null)
				{
					if (text == "AllProcess")
					{
						text = "";
					}
					AddControlSourceSetCode(CsContent0, controlName, "DataSource", text);
				}
				else
				{
					AddControlSourceSetCode(CsContent0, controlName, "DataSource", "");
				}
				string attributeByPropertyName6 = GetAttributeByPropertyName(child, "ControlType");
				if (attributeByPropertyName6 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "ControlTypeSource", attributeByPropertyName6);
				}
				else
				{
					AddControlSourceSetCode2(CsContent0, controlName, "ControlTypeSource", "Both");
				}
				IList<string> source2 = new List<string> { "ButtonColor", "IconColor", "BorderBrush" };
				source2.ToList().ForEach((string x) =>
				{
					string attributeByPropertyName46 = GetAttributeByPropertyName(child, x);
					if (attributeByPropertyName46 != null)
					{
						AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName46);
					}
				});
				break;
			}
			case "OKNGControl":
			{
				string attributeByPropertyName39 = GetAttributeByPropertyName(child, "BindingPath");
				if (attributeByPropertyName39 != null)
				{
					AddControlSourceSetCode(CsContent0, controlName, "DataSource", attributeByPropertyName39);
				}
				string attributeByPropertyName40 = GetAttributeByPropertyName(child, "OKContent");
				if (attributeByPropertyName40 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "OKContentSource", attributeByPropertyName40);
				}
				string attributeByPropertyName41 = GetAttributeByPropertyName(child, "NGContent");
				if (attributeByPropertyName41 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "NGContentSource", attributeByPropertyName41);
				}
				IList<string> source11 = new List<string>
				{
					"CornerRadius", "NGBackColor", "NGBorderColor", "NGBorderThickness", "NGFont", "NGForeColor", "OKBackColor", "OKBorderColor", "OKBorderThickness", "OKForeColor",
					"OKFont"
				};
				source11.ToList().ForEach((string x) =>
				{
					string attributeByPropertyName46 = GetAttributeByPropertyName(child, x);
					if (attributeByPropertyName46 != null)
					{
						AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName46);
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
				IList<string> source13 = new List<string> { "BusyBackColor", "BusyForeColor", "CornerRadius", "FreeBackColor", "FreeForeColor" };
				source13.ToList().ForEach((string x) =>
				{
					string attributeByPropertyName46 = GetAttributeByPropertyName(child, x);
					if (attributeByPropertyName46 != null)
					{
						AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName46);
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
				IList<string> source8 = new List<string> { "Font", "Foregrond" };
				source8.ToList().ForEach((string x) =>
				{
					string attributeByPropertyName46 = GetAttributeByPropertyName(child, x);
					if (attributeByPropertyName46 != null)
					{
						AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName46);
					}
				});
				break;
			}
			case "TableControl":
			{
				string attributeByPropertyName18 = GetAttributeByPropertyName(child, "RowCount");
				if (attributeByPropertyName18 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "RowCountSource", attributeByPropertyName18);
				}
				string attributeByPropertyName19 = GetAttributeByPropertyName(child, "ColumnCout");
				if (attributeByPropertyName19 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "ColumnCountSource", attributeByPropertyName19);
				}
				string attributeByPropertyName20 = GetAttributeByPropertyName(child, "ColumnsData");
				if (attributeByPropertyName20 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "ColumnsDataSource", attributeByPropertyName20);
				}
				IList<string> source6 = new List<string> { "Font", "RowTitleName", "Background", "BorderBrush", "Foreground" };
				source6.ToList().ForEach((string x) =>
				{
					string attributeByPropertyName46 = GetAttributeByPropertyName(child, x);
					if (attributeByPropertyName46 != null)
					{
						AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName46);
					}
				});
				break;
			}
			case "BooleanParamControl":
			{
				string attributeByPropertyName43 = GetAttributeByPropertyName(child, "BindingPath");
				if (attributeByPropertyName43 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "DataSource", attributeByPropertyName43);
				}
				break;
			}
			case "NumbericParamControl":
			{
				string attributeByPropertyName21 = GetAttributeByPropertyName(child, "ParamType");
				if (attributeByPropertyName21 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "ParamTypeSource", attributeByPropertyName21);
				}
				string attributeByPropertyName22 = GetAttributeByPropertyName(child, "BindingPath");
				if (attributeByPropertyName22 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "NumbericParamSource", attributeByPropertyName22);
				}
				IList<string> source7 = new List<string> { "Font", "Background", "Foreground" };
				source7.ToList().ForEach((string x) =>
				{
					string attributeByPropertyName46 = GetAttributeByPropertyName(child, x);
					if (attributeByPropertyName46 != null)
					{
						AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName46);
					}
				});
				break;
			}
			case "StringParamControl":
			{
				string attributeByPropertyName11 = GetAttributeByPropertyName(child, "BindingPath");
				if (attributeByPropertyName11 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "TextSource", attributeByPropertyName11);
				}
				IList<string> source5 = new List<string> { "Font", "Background", "Foreground" };
				source5.ToList().ForEach((string x) =>
				{
					string attributeByPropertyName46 = GetAttributeByPropertyName(child, x);
					if (attributeByPropertyName46 != null)
					{
						AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName46);
					}
				});
				break;
			}
			case "CalculatorParamControl":
			{
				string attributeByPropertyName42 = GetAttributeByPropertyName(child, "BindingPath");
				if (attributeByPropertyName42 != null)
				{
					AddControlSourceSetCode(CsContent0, controlName, "DataSource", attributeByPropertyName42);
				}
				IList<string> source12 = new List<string> { "Font", "Background", "Foreground" };
				source12.ToList().ForEach((string x) =>
				{
					string attributeByPropertyName46 = GetAttributeByPropertyName(child, x);
					if (attributeByPropertyName46 != null)
					{
						AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName46);
					}
				});
				break;
			}
			case "CommandButton":
			{
				string attributeByPropertyName8 = GetAttributeByPropertyName(child, "CommandButtonContent");
				if (attributeByPropertyName8 == null)
				{
					AddPropertySetControl(DesignerContent1, controlName, "CommandButtonContent", "按钮");
				}
				string attributeByPropertyName9 = GetAttributeByPropertyName(child, "BindingPath");
				if (attributeByPropertyName9 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "DataSource", attributeByPropertyName9);
				}
				string attributeByPropertyName10 = GetAttributeByPropertyName(child, "ValueType");
				if (attributeByPropertyName10 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "ValueTypeSource", attributeByPropertyName10);
				}
				IList<string> source4 = new List<string> { "CommandButtonContent", "CornerRadius", "Font", "Background", "BorderBrush", "Foreground" };
				source4.ToList().ForEach((string x) =>
				{
					string attributeByPropertyName46 = GetAttributeByPropertyName(child, x);
					if (attributeByPropertyName46 != null)
					{
						AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName46);
					}
				});
				break;
			}
			case "PicBox":
			{
				string attributeByPropertyName7 = GetAttributeByPropertyName(child, "ImageData");
				if (attributeByPropertyName7 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "DataSource", attributeByPropertyName7);
				}
				IList<string> source3 = new List<string> { "Stretch", "Background", "BorderBrush", "BorderThickness" };
				source3.ToList().ForEach((string x) =>
				{
					string attributeByPropertyName46 = GetAttributeByPropertyName(child, x);
					if (attributeByPropertyName46 != null)
					{
						AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName46);
					}
				});
				break;
			}
			case "SubWindow":
			{
				string attributeByPropertyName31 = GetAttributeByPropertyName(child, "Document");
				if (attributeByPropertyName31 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "DocumentDataSource", attributeByPropertyName31);
				}
				string attributeByPropertyName32 = GetAttributeByPropertyName(child, "Text");
				if (attributeByPropertyName32 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "TextDataSource", attributeByPropertyName32);
				}
				string attributeByPropertyName33 = GetAttributeByPropertyName(child, "SubWindowPassword");
				if (attributeByPropertyName33 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "SubWindowPasswordSource", attributeByPropertyName33);
				}
				IList<string> source9 = new List<string> { "CornerRadius", "Font", "ShowIcon", "Background", "BorderBrush", "Foreground" };
				source9.ToList().ForEach((string x) =>
				{
					string attributeByPropertyName46 = GetAttributeByPropertyName(child, x);
					if (attributeByPropertyName46 != null)
					{
						AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName46);
					}
				});
				break;
			}
			case "Tab":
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
					string text2 = localName2 + "_" + dic_Control[localName2];
					AddControlToDesigner(DesignerContent0, text2, localName2);
					AddInitControl(DesignerContent1, text2, localName2);
					AddTabItemNameControl(DesignerContent1, text2, value);
					AddControlToChild(DesignerContent1, text2, controlName);
					XmlNode firstChild = childNode.FirstChild;
					double leftOffset2 = 0.0;
					double topOffset2 = 0.0;
					string attributeByPropertyName27 = GetAttributeByPropertyName(firstChild, "Width");
					if (attributeByPropertyName27 != null)
					{
						string attributeByPropertyName28 = GetAttributeByPropertyName(child, "Width");
						leftOffset2 = (double.Parse(attributeByPropertyName28) - double.Parse(attributeByPropertyName27)) / 2.0;
					}
					string attributeByPropertyName29 = GetAttributeByPropertyName(firstChild, "Height");
					if (attributeByPropertyName29 != null)
					{
						string attributeByPropertyName30 = GetAttributeByPropertyName(child, "Height");
						topOffset2 = (double.Parse(attributeByPropertyName30) - 40.0 - double.Parse(attributeByPropertyName29)) / 2.0;
					}
					AddControlCodeWin(codeCreateManager, level, firstChild, text2, leftOffset2, topOffset2);
				}
				break;
			case "SignalStatusLightControl":
			{
				string attributeByPropertyName16 = GetAttributeByPropertyName(child, "BindingPath");
				if (attributeByPropertyName16 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "DataSource", attributeByPropertyName16);
				}
				string attributeByPropertyName17 = GetAttributeByPropertyName(child, "SignalLightContent");
				if (attributeByPropertyName17 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "SignalLightContentDataSource", attributeByPropertyName17);
				}
				break;
			}
			case "GroupBox":
				foreach (XmlNode childNode2 in child.ChildNodes)
				{
					if (childNode2.Name == "Grid")
					{
						double num2 = 0.0;
						double num3 = 0.0;
						string attributeByPropertyName12 = GetAttributeByPropertyName(childNode2, "Width");
						if (attributeByPropertyName12 != null)
						{
							string attributeByPropertyName13 = GetAttributeByPropertyName(child, "Width");
							num2 = (double.Parse(attributeByPropertyName13) - double.Parse(attributeByPropertyName12)) / 2.0;
						}
						else
						{
							num2 = 6.0;
						}
						string attributeByPropertyName14 = GetAttributeByPropertyName(childNode2, "Height");
						if (attributeByPropertyName14 != null)
						{
							string attributeByPropertyName15 = GetAttributeByPropertyName(child, "Height");
							num3 = (double.Parse(attributeByPropertyName15) - 28.0 - double.Parse(attributeByPropertyName14)) / 2.0 + 28.0;
						}
						else
						{
							num3 = 28.0;
						}
						AddControlCodeWin(codeCreateManager, level, childNode2, controlName, num2, num3);
					}
				}
				break;
			case "ConditionalLightControl":
			{
				string attributeByPropertyName4 = GetAttributeByPropertyName(child, "BindingPath");
				if (attributeByPropertyName4 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "DataSource", attributeByPropertyName4);
				}
				string attributeByPropertyName5 = GetAttributeByPropertyName(child, "ParamType");
				if (attributeByPropertyName5 != null)
				{
					AddControlSourceSetCode2(CsContent0, controlName, "ParamTypeSource", attributeByPropertyName5);
				}
				IList<string> source = new List<string> { "GreaterThanTheValueColor", "LessThanTheValueColor", "DefaultValueColor", "GreaterThanTheValueBorderColor", "LessThanTheValueBorderColor", "DefaultValueBorderColor", "GreaterThanTheValueThreshold", "LessThanTheValueThreshold" };
				source.ToList().ForEach((string x) =>
				{
					string attributeByPropertyName46 = GetAttributeByPropertyName(child, x);
					if (attributeByPropertyName46 != null)
					{
						AddPropertySetControl(DesignerContent1, controlName, x, attributeByPropertyName46);
					}
				});
				break;
			}
			}
		}
	}

	private XmlDocument GetDesignerPageXml()
	{
		MemoryStream solutionDesignerBuffer = DocumentManager.Instance().SolutionDesignerBuffer;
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
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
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

	private void AddDockControl(StringBuilder sb, string controlName)
	{
		sb.Append($"                this.{controlName}.Dock = System.Windows.Forms.DockStyle.Fill;").Append(Environment.NewLine);
	}

	private void SetClientSize(StringBuilder sb, int x, int y)
	{
		sb.Append($"                 this.ClientSize = new System.Drawing.Size({x},{y});").Append(Environment.NewLine);
	}

	private void AddInitControl(StringBuilder sb, string controlName, string localName)
	{
		sb.Append($"                 this.{controlName} = new {localName}();").Append(Environment.NewLine);
	}

	private void AddLocationControl(StringBuilder sb, string controlName, int x, int y, int leftOffset = 0, int topOffset = 0)
	{
		sb.Append($"                 this.{controlName}.Location = new System.Drawing.Point({x + leftOffset},{y + topOffset});").Append(Environment.NewLine);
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
}
