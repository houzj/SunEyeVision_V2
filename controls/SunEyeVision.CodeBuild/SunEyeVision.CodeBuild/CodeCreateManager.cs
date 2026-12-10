using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Xml;
using Microsoft.Build.Evaluation;
using Microsoft.Build.Execution;
using Microsoft.Build.Framework;
using Microsoft.Build.Logging;
using SunEyeVision.CodeBuild.Define;
using SunEyeVision.CodeBuild.Workbench;

namespace SunEyeVision.CodeBuild;

public class CodeCreateManager : IDisposable
{
	private StartupSettings startup;

	public const string OBJ_TARGET_DIR = "Public_Release\\tempObj";

	private Dictionary<string, string[]> windowCodeDic = new Dictionary<string, string[]>();

	public string IcoName;

	private List<string> contentNames;

	private List<string> imageNames;

	public CodeCreateManager()
	{
		Init();
	}

	private void Init()
	{
		startup = new StartupSettings();
		Assembly assembly = typeof(CodeCreateManager).Assembly;
		startup.OriApplicationRootPath = Path.GetDirectoryName(assembly.Location);
		startup.ApplicationRootPath = Path.Combine(Path.GetDirectoryName(assembly.Location), "..");
		startup.AllowUserAddIns = true;
		startup.ConfigDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ICSharpCode/SharpDevelop5");
		if (string.IsNullOrEmpty(startup.DomPersistencePath))
		{
			startup.DomPersistencePath = Path.Combine(Path.GetTempPath(), "SharpDevelop5.1");
		}
		else if (startup.DomPersistencePath == "none")
		{
			startup.DomPersistencePath = null;
		}
		startup.AddAddInsFromDirectory(Path.Combine(startup.ApplicationRootPath, "AddIns"));
		string propertiesName = ((startup.PropertiesName == null) ? (startup.ApplicationName + "Properties") : startup.PropertiesName);
		string text = Path.Combine(startup.OriApplicationRootPath, "AddIns");
		if (!Directory.Exists(text))
		{
			throw new DirectoryNotFoundException(text);
		}
		List<string> list = new List<string>();
		list.AddRange(Directory.GetFiles(text, "*.addin", SearchOption.AllDirectories));
		AddInTreeImpl addInTreeImpl = new AddInTreeImpl();
		addInTreeImpl.Load(list, new List<string>());
		StringParser.RegisterStringTagProvider(new SharpDevelopStringTagProvider());
		SunEyeVision.CodeBuild.Define.PropertyService propertyService = new SunEyeVision.CodeBuild.Define.PropertyService(DirectoryName.Create(startup.ConfigDirectory), DirectoryName.Create(Path.Combine(FileUtility.ApplicationRootPath, "data")), propertiesName);
		IServiceProvider sharpDevelopServiceContainer = (ServiceSingleton.ServiceProvider = new SharpDevelopServiceContainer());
		((SharpDevelopServiceContainer)sharpDevelopServiceContainer).AddService(typeof(IResourceService), (object)new ResourceServiceImpl(Path.Combine(propertyService.DataDirectory, "resources"), propertyService));
		((SharpDevelopServiceContainer)sharpDevelopServiceContainer).AddService(typeof(IPropertyService), (object)propertyService);
		((SharpDevelopServiceContainer)sharpDevelopServiceContainer).AddService(typeof(IAddInTree), (object)addInTreeImpl);
		((SharpDevelopServiceContainer)sharpDevelopServiceContainer).AddService(serviceInstance: (object)new SDProjectService(), serviceType: typeof(IProjectService));
		((SharpDevelopServiceContainer)sharpDevelopServiceContainer).AddService(typeof(IFileService), (object)new SunEyeVision.CodeBuild.Workbench.FileService());
		((SharpDevelopServiceContainer)sharpDevelopServiceContainer).AddService(typeof(IFileSystem), (object)new EmptyFileSystem());
		Assembly assembly2 = Assembly.Load(startup.ResourceAssemblyName);
		SD.ResourceService.RegisterNeutralStrings(new ResourceManager("SunEyeVision.CodeBuild.StringResources", assembly2));
	}

	public void Dispose()
	{
		ServiceSingleton.ServiceProvider = null;
		startup = null;
	}

	public void AddFileStringParser(string keyName, string Content)
	{
		StringParserPropertyContainer.FileCreation[keyName] = Content;
	}

	/// <summary>运行环境根目录（原厂 OriApplicationRootPath；本产品为发布根）。</summary>
	public string ApplicationRootPath => startup?.OriApplicationRootPath;

	internal IReadOnlyDictionary<string, string[]> WindowCodeDic => windowCodeDic;

	public bool CreateVsSolution(string solutionPath, string SolutionName, string ProjectName, bool isWin = false)
	{
		if (startup == null)
		{
			throw new Exception("startup is null");
		}
		if (string.IsNullOrEmpty(solutionPath))
		{
			throw new DirectoryNotFoundException(solutionPath);
		}
		if (!Directory.Exists(solutionPath))
		{
			throw new DirectoryNotFoundException(solutionPath);
		}
		// 原厂由 SharpDevelop 的 ProjectTemplateImpl 按 xpt 生成 TargetFrameworkVersion v4.6.1 工程；
		// 本产品运行库全部为 net10.0-windows，旧式工程模型无法引用，工程文件改由 SdkProjectWriter 生成。
		return SdkProjectWriter.Write(this, solutionPath, SolutionName, ProjectName, isWin);
	}

	public void AddOtherWindowCode(string name, string Content1, string Content2)
	{
		try
		{
			windowCodeDic.Add(name, new string[2] { Content1, Content2 });
		}
		catch
		{
		}
	}

	public void AddContentInfo(string name)
	{
		if (contentNames == null)
		{
			contentNames = new List<string>();
		}
		contentNames.Add(name);
	}

	public void AddImageInfo(string name)
	{
		if (imageNames == null)
		{
			imageNames = new List<string>();
		}
		imageNames.Add(name);
	}

	public bool CompileCode(string solutionPath)
	{
		if (string.IsNullOrEmpty(solutionPath))
		{
			throw new FileNotFoundException(solutionPath);
		}
		if (!File.Exists(solutionPath))
		{
			throw new FileNotFoundException(solutionPath);
		}
		// 原厂用 Microsoft.Build 的注册表工具集编译 v4.6.1 工程；SDK 风格工程在 .NET 10 下由 dotnet build 编译。
		// dotnet CLI 输出为 UTF-8，重定向后必须显式指定解码编码，否则按系统代码页（GBK）解码会出现乱码。
		ProcessStartInfo startInfo = new ProcessStartInfo("dotnet", "build \"" + solutionPath + "\" -c Debug -v minimal -nologo")
		{
			UseShellExecute = false,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			CreateNoWindow = true,
			StandardOutputEncoding = Encoding.UTF8,
			StandardErrorEncoding = Encoding.UTF8
		};
		startInfo.EnvironmentVariables["DOTNET_CLI_UI_LANGUAGE"] = "zh-CN";
		using Process process = Process.Start(startInfo);
		string output = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
		process.WaitForExit();
		if (process.ExitCode == 0)
		{
			return true;
		}
		string[] lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
		// 只回显 error 行（MSB3277 之类警告会淹没弹框），没有 error 行时退回末尾 15 行。
		string[] errorLines = lines.Where(l => l.Contains(": error ") || l.Contains("error MC") || l.Contains("error CS")).Take(8).ToArray();
		string detail = errorLines.Length > 0
			? string.Join(Environment.NewLine, errorLines)
			: string.Join(Environment.NewLine, lines.Skip(Math.Max(0, lines.Length - 15)));
		throw new Exception("编译失败（dotnet build 退出码 " + process.ExitCode + "）：" + Environment.NewLine + detail);
	}
}
