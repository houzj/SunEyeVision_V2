using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Resources;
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

	public bool CreateVsSolution(string solutionPath, string SolutionName, string ProjectName, bool isWin = false)
	{
		bool result = false;
		if (startup == null)
		{
			throw new Exception("startup is null");
		}
		string path = (isWin ? Path.Combine(startup.OriApplicationRootPath, "WinformApplication.xpt") : Path.Combine(startup.OriApplicationRootPath, "WPFApplication.xpt"));
		if (!File.Exists(path))
		{
			throw new Exception("xpt Is Not Exist");
		}
		if (string.IsNullOrEmpty(solutionPath))
		{
			throw new DirectoryNotFoundException(solutionPath);
		}
		if (!Directory.Exists(solutionPath))
		{
			throw new DirectoryNotFoundException(solutionPath);
		}
		DirectoryName directoryName = new DirectoryName(solutionPath + "\\" + SolutionName + "\\" + ProjectName);
		ReadOnlyChrootFileSystem fileSystem = new ReadOnlyChrootFileSystem(SD.FileSystem, directoryName);
		ProjectTemplateImpl projectTemplateImpl = null;
		using (FileStream inStream = File.OpenRead(path))
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(inStream);
			AddOtherWindowFileNode(xmlDocument);
			if (xmlDocument.DocumentElement["Files"] != null)
			{
				new FileTemplateImpl(xmlDocument, fileSystem);
			}
			else
			{
				if (xmlDocument.DocumentElement["Project"] == null && xmlDocument.DocumentElement["Solution"] == null)
				{
					throw new TemplateLoadException("Unknown file format");
				}
				projectTemplateImpl = new ProjectTemplateImpl(xmlDocument, fileSystem);
			}
		}
		ProjectTemplateResult projectTemplateResult = new ProjectTemplateResult(new ProjectTemplateOptions
		{
			ProjectBasePath = directoryName,
			ProjectName = ProjectName,
			TargetFramework = TargetFramework.Net461
		});
		if (projectTemplateImpl != null)
		{
			if (projectTemplateImpl.ProjectDescriptor != null)
			{
				projectTemplateImpl.ProjectDescriptor.AfterProjectCreationComplete += ProjectDescriptor_AfterProjectCreationComplete;
			}
			projectTemplateImpl.CreateAndOpenSolution(projectTemplateResult.Options, solutionPath + "\\" + SolutionName, SolutionName);
			projectTemplateImpl.RunOpenActions(projectTemplateResult);
			result = true;
		}
		return result;
	}

	private void AddOtherWindowFileNode(XmlDocument doc)
	{
		try
		{
			XmlNode xmlNode = doc.DocumentElement["Project"].GetElementsByTagName("Files")[0];
			if (xmlNode == null)
			{
				return;
			}
			foreach (KeyValuePair<string, string[]> item in windowCodeDic)
			{
				string text = item.Value[0];
				string text2 = item.Value[1];
				if (text != null && text2 != null)
				{
					XmlElement xmlElement = doc.CreateElement("File");
					xmlElement.SetAttribute("name", item.Key + ".xaml");
					xmlElement.SetAttribute("buildAction", "Page");
					xmlElement.SetAttribute("language", "XML");
					XmlCDataSection newChild = doc.CreateCDataSection(text);
					xmlElement.AppendChild(newChild);
					XmlElement xmlElement2 = doc.CreateElement("File");
					xmlElement2.SetAttribute("name", item.Key + ".xaml.cs");
					xmlElement2.SetAttribute("SubType", "Code");
					xmlElement2.SetAttribute("DependentUpon", item.Key + ".xaml");
					XmlCDataSection newChild2 = doc.CreateCDataSection(text2);
					xmlElement2.AppendChild(newChild2);
					xmlNode.AppendChild(xmlElement);
					xmlNode.AppendChild(xmlElement2);
				}
			}
		}
		catch
		{
		}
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

	private void ProjectDescriptor_AfterProjectCreationComplete(IProject project)
	{
		if (imageNames != null)
		{
			foreach (string imageName in imageNames)
			{
				FileProjectItem item = new FileProjectItem(project, ItemType.Resource, Path.Combine("Resources", imageName));
				ProjectService.AddProjectItem(project, item);
			}
		}
		if (contentNames != null)
		{
			foreach (string contentName in contentNames)
			{
				FileProjectItem item2 = new FileProjectItem(project, ItemType.Content, contentName);
				ProjectService.AddProjectItem(project, item2);
			}
		}
		if (project is MSBuildBasedProject && !string.IsNullOrEmpty(IcoName))
		{
			(project as MSBuildBasedProject).AddIcoInfo(IcoName);
		}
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
		bool result = false;
		ProjectCollection projectCollection = null;
		Dictionary<string, string> globalProperties = new Dictionary<string, string>();
		ILogger[] array = new ConsoleLogger[1]
		{
			new ConsoleLogger
			{
				Parameters = "ENABLEMPLOGGING;SHOWPROJECTFILE=TRUE;"
			}
		};
		ILogger[] loggers = array;
		ToolsetDefinitionLocations toolsetDefinitionLocations = ToolsetDefinitionLocations.Registry;
		int maxNodeCount = 1;
		bool onlyLogCriticalEvents = false;
		bool detailedSummary = false;
		bool logTaskInputs = false;
		projectCollection = new ProjectCollection(globalProperties, loggers, null, toolsetDefinitionLocations, maxNodeCount, onlyLogCriticalEvents);
		BuildParameters buildParameters = new BuildParameters(projectCollection);
		if (!string.Equals(Environment.GetEnvironmentVariable("MSBUILDLOGASYNC"), "1", StringComparison.Ordinal))
		{
			buildParameters.UseSynchronousLogging = true;
		}
		bool enableNodeReuse = true;
		List<ForwardingLoggerRecord> forwardingLoggers = new List<ForwardingLoggerRecord>();
		buildParameters.EnableNodeReuse = enableNodeReuse;
		buildParameters.NodeExeLocation = Assembly.GetExecutingAssembly().Location;
		buildParameters.MaxNodeCount = maxNodeCount;
		buildParameters.Loggers = projectCollection.Loggers;
		buildParameters.ForwardingLoggers = forwardingLoggers;
		buildParameters.ToolsetDefinitionLocations = ToolsetDefinitionLocations.ConfigurationFile | ToolsetDefinitionLocations.Registry;
		buildParameters.DetailedSummary = detailedSummary;
		buildParameters.LogTaskInputs = logTaskInputs;
		string toolsVersion = null;
		string[] targetsToBuild = new string[0];
		new XmlReaderSettings().DtdProcessing = DtdProcessing.Ignore;
		BuildManager defaultBuildManager = BuildManager.DefaultBuildManager;
		defaultBuildManager.BeginBuild(buildParameters);
		BuildRequestData requestData = new BuildRequestData(solutionPath, globalProperties, toolsVersion, targetsToBuild, null);
		try
		{
			if (defaultBuildManager.PendBuildRequest(requestData).Execute().OverallResult == BuildResultCode.Success)
			{
				result = true;
			}
		}
		catch
		{
			throw new Exception("CompileCode Defeated!");
		}
		finally
		{
			defaultBuildManager.EndBuild();
		}
		return result;
	}
}
