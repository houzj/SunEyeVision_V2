using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace SunEyeVision.CodeBuild;

/// <summary>
/// 二次开发工程写出器（SDK 风格）：代码文件由既有 CodeCreateBuilder 生成，工程文件（.sln/.csproj）由本类生成。
/// 依据原厂 WPFApplication.xpt / WinformApplication.xpt 的 Files / Project 节点：
/// 引用清单 34 条（Winform 多 1 条 VMControls.Winform.Release）、copy 动作 44 条。
/// 唯一偏离：<c>Private</c> 由原厂 false 改为 false + 资源复制——.NET 10 无 App.config 的 probing privatePath。
/// </summary>
internal static class SdkProjectWriter
{
	private static readonly Regex PlaceholderRegex = new Regex(@"\$\{([^}]+)\}", RegexOptions.Compiled);

	/// <summary>原厂 xpt:102-266 的自有/第三方引用，去掉本方已合并的 Apps.UIData 与 VM.Compress。</summary>
	private static readonly string[] WpfReferences =
	{
		"SunEyeVision.Controls.BaseInterface",
		"SunEyeVision.UIHelper",
		"SunEyeVision.XmlParser",
		"SunEyeVision.AppInterface",
		"SunEyeVision.PcUi",
		"SunEyeVision.PcUi.App",
		"SunEyeVision.Controls.Interface",
		"SunEyeVision.Core",
		"SunEyeVision.PlatformSDKCS",
		"SunEyeVision.UIVersionControlManager",
		"SunEyeVision.BaseData",
		"SunEyeVision.Data",
		"SunEyeVision.Localization",
		"SunEyeVision.FrontendUI.Design",
		"SunEyeVision.WpfDesign.XamlDom",
		"SunEyeVision.WpfDesign",
		"SunEyeVision.WpfDesign.Designer",
		"SunEyeVision.Xml",
		"SunEyeVision.Controls",
		"SunEyeVision.Util",
		"SunEyeVision.Utility",
		"SunEyeVision.Controls.Wpf.Release",
		"SunEyeVision.BaseLog",
		"SunEyeVision.Log",
		"SunEyeVision.Frontend.Base",
		"SunEyeVision.Frontend.Interface",
		"SunEyeVision.Frontend.Resources",
		"SunEyeVision.Frontend.Controls",
		"SunEyeVision.PropertyGrid",
		"SunEyeVision.DesignerModifyDataSource",
		"SunEyeVision.Style",
		"SunEyeVision.ColorTheme"
	};

	/// <summary>Winform 模板相对 WPF 多出的引用（xpt 自有部分 35 vs 34 的差集，含其渲染接口依赖）。</summary>
	private static readonly string[] WinformExtraReferences =
	{
		"SunEyeVision.Controls.Winform.Release",
		"SunEyeVision.Controls.RenderInterface"
	};

	/// <summary>原厂 xpt:15-97 Actions 中按物理路径读取的运行环境目录（实测启动到窗口所需的最小集合）。</summary>
	private static readonly string[] RuntimeAssetDirs =
	{
		"Config",
		"Lang",
		"ColorCFG",
		"ColorStyle",
		"LangCFG",
		"Resources",
		"myLibs",
		"Module(sp)",
		"GateWay",
		"GlobalScript",
		"ErrorCode"
	};

	/// <summary>运行环境根级文件：缺失会抛在静态构造（ModulePathGenerate.txt → SevSolution，
	/// Librarys.Config → ActivatorWrap）。</summary>
	private static readonly string[] RequiredRootFiles =
	{
		"ModulePathGenerate.txt",
		"Librarys.Config"
	};

	/// <summary>存在则复制（不强制）。</summary>
	private static readonly string[] OptionalRootFiles =
	{
		"App.ini",
		"AppData.dat",
		"ServerConfiguration.ini"
	};

	internal static bool Write(CodeCreateManager manager, string solutionPath, string solutionName, string projectName, bool isWin)
	{
		if (!IsValidNamespaceName(projectName))
		{
			throw new ArgumentException("工程名必须是合法命名空间名（字母或下划线开头，仅含字母、数字、下划线）：" + projectName);
		}
		string runtimeDir = manager.ApplicationRootPath;
		if (string.IsNullOrEmpty(runtimeDir) || !Directory.Exists(runtimeDir))
		{
			throw new DirectoryNotFoundException($"运行环境目录不可用: {runtimeDir}");
		}

		string solutionDir = Path.Combine(solutionPath, solutionName);
		string projectDir = Path.Combine(solutionDir, projectName);
		Directory.CreateDirectory(projectDir);

		string[] references = isWin ? WpfReferences.Concat(WinformExtraReferences).ToArray() : WpfReferences;
		List<string> missing = references.Where(r => !File.Exists(Path.Combine(runtimeDir, r + ".dll"))).ToList();
		if (missing.Count > 0)
		{
			throw new FileNotFoundException(
				"二次开发工程依赖程序集缺失（SevRuntimeDir=" + runtimeDir + "）：" + string.Join("、", missing));
		}

		string templatesRoot = Path.Combine(runtimeDir, "myLibs", "SunEyeVision.FrontendUI.WPF", "Templates");
		// Winform 模板单独子目录：与 WPF 同名文件（PlatformSDKManager.cs）内容不同，不能共用一份。
		string templateDir = isWin ? Path.Combine(templatesRoot, "Winform") : templatesRoot;
		if (!Directory.Exists(templateDir))
		{
			throw new DirectoryNotFoundException("工程模板目录缺失: " + templateDir);
		}

		List<string> missingRootFiles = RequiredRootFiles.Where(f => !File.Exists(Path.Combine(runtimeDir, f))).ToList();
		if (missingRootFiles.Count > 0)
		{
			throw new FileNotFoundException("运行环境根级文件缺失（SevRuntimeDir=" + runtimeDir + "）：" + string.Join("、", missingRootFiles));
		}

		StringParserPropertyContainer.FileCreation["StandardNamespace"] = projectName;
		if (StringParserPropertyContainer.FileCreation["StandardHeader.C#"] == null)
		{
			StringParserPropertyContainer.FileCreation["StandardHeader.C#"] = string.Empty;
		}

		List<KeyValuePair<string, string>> outputs = new List<KeyValuePair<string, string>>();

		if (isWin)
		{
			outputs.Add(new KeyValuePair<string, string>("Form1.cs", ParseTemplateFile(templateDir, "Form1.cs.tmpl")));
			outputs.Add(new KeyValuePair<string, string>("Form1.Designer.cs", ParseTemplateFile(templateDir, "Form1.Designer.cs.tmpl")));
			outputs.Add(new KeyValuePair<string, string>("Program.cs", ParseTemplateFile(templateDir, "Program.cs.tmpl")));
			outputs.Add(new KeyValuePair<string, string>("PlatformSDKManager.cs", ParseTemplateFile(templateDir, "PlatformSDKManager.cs.tmpl")));
		}
		else
		{
			outputs.Add(new KeyValuePair<string, string>("App.xaml", ParseTemplateFile(templateDir, "App.xaml.tmpl")));
			outputs.Add(new KeyValuePair<string, string>("App.xaml.cs", ParseTemplateFile(templateDir, "App.xaml.cs.tmpl")));
			outputs.Add(new KeyValuePair<string, string>("MainWindow.xaml", EnsureDesignerControlsNamespace(ParseRequired("MainWindow0_Xaml_Part0"))));
			outputs.Add(new KeyValuePair<string, string>("MainWindow.xaml.cs", ParseTemplateFile(templateDir, "MainWindow.xaml.cs.tmpl")));
			outputs.Add(new KeyValuePair<string, string>("PlatformSDKManager.cs", ParseTemplateFile(templateDir, "PlatformSDKManager.cs.tmpl")));
		}

		outputs.Add(new KeyValuePair<string, string>(
			"App.config",
			"<?xml version=\"1.0\" encoding=\"utf-8\"?>" + Environment.NewLine +
			"<configuration>" + Environment.NewLine +
			ParseRequired("App_Config") + "</configuration>"));

		foreach (KeyValuePair<string, string[]> window in manager.WindowCodeDic)
		{
			outputs.Add(new KeyValuePair<string, string>(window.Key + ".xaml", ParseTemplateText(window.Value[0], window.Key + ".xaml")));
			outputs.Add(new KeyValuePair<string, string>(window.Key + ".xaml.cs", ParseTemplateText(window.Value[1], window.Key + ".xaml.cs")));
		}

		foreach (KeyValuePair<string, string> output in outputs)
		{
			File.WriteAllText(Path.Combine(projectDir, output.Key), output.Value, new UTF8Encoding(false));
		}

		CopyIcon(manager, projectDir);

		File.WriteAllText(
			Path.Combine(projectDir, projectName + ".csproj"),
			BuildProject(projectName, runtimeDir, references, isWin, manager.IcoName),
			new UTF8Encoding(false));
		File.WriteAllText(
			Path.Combine(solutionDir, solutionName + ".sln"),
			BuildSolution(projectName),
			new UTF8Encoding(false));
		File.WriteAllText(
			Path.Combine(solutionDir, "README.txt"),
			BuildReadme(projectName, runtimeDir, isWin),
			new UTF8Encoding(false));

		return true;
	}

	private static void CopyIcon(CodeCreateManager manager, string projectDir)
	{
		if (string.IsNullOrEmpty(manager.IcoName))
		{
			return;
		}
		// CodeCreateBuilder.SetIconFun 已把图标复制到项目目录（IcoName 为文件名），存在即视为已处理。
		string target = Path.Combine(projectDir, manager.IcoName);
		if (File.Exists(target))
		{
			return;
		}
		string source = Path.Combine(manager.ApplicationRootPath, "Resources", manager.IcoName);
		if (!File.Exists(source))
		{
			throw new FileNotFoundException("导出图标缺失: " + source);
		}
		File.Copy(source, target, true);
	}

	/// <summary>工程名会作为根命名空间与 XAML x:Class 前缀，必须是合法 C# 标识符（不能以数字开头）。</summary>
	private static bool IsValidNamespaceName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		if (!char.IsLetter(name[0]) && name[0] != '_')
		{
			return false;
		}
		foreach (char c in name)
		{
			if (!char.IsLetterOrDigit(c) && c != '_')
			{
				return false;
			}
		}
		return true;
	}

	private static string ParseTemplateFile(string templateDir, string fileName)
	{
		string path = Path.Combine(templateDir, fileName);
		if (!File.Exists(path))
		{
			throw new FileNotFoundException("工程模板缺失: " + path);
		}
		return ParseTemplateText(File.ReadAllText(path), fileName);
	}

	/// <summary>
	/// 设计内容用 controls: 前缀指向 SunEyeVision.FrontendUI.Design.Controls；CodeCreateBuilder.InsertWindowData
	/// 会删除模板里的同名 xmlns:controls 声明（Config/MainWindow.xaml 中该声明指向未使用的控件库），
	/// 生成时必须补回设计器控件命名空间，否则 XAML 编译报 MC3000 undeclared prefix。
	/// </summary>
	private static string EnsureDesignerControlsNamespace(string xaml)
	{
		const string declaration = "xmlns:controls=\"clr-namespace:SunEyeVision.FrontendUI.Design.Controls;assembly=SunEyeVision.FrontendUI.Design\"";
		if (!xaml.Contains("controls:") || xaml.Contains("xmlns:controls="))
		{
			return xaml;
		}
		const string anchor = "xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\"";
		int index = xaml.IndexOf(anchor, StringComparison.Ordinal);
		if (index < 0)
		{
			throw new InvalidOperationException("MainWindow.xaml 缺少 xmlns:x 声明，无法注入 xmlns:controls");
		}
		return xaml.Insert(index + anchor.Length, " " + declaration);
	}

	private static string ParseRequired(string key)
	{
		string value = StringParserPropertyContainer.FileCreation[key];
		if (value == null)
		{
			throw new InvalidOperationException($"生成工程所需的占位符未提供：${{{key}}}");
		}
		// CodeCreateBuilder 注入的片段自身仍带占位符（如 MainWindow.xaml 的 ${StandardNamespace}），需再解析一次。
		return ParseTemplateText(value, key);
	}

	private static string ParseTemplateText(string text, string sourceName)
	{
		foreach (Match match in PlaceholderRegex.Matches(text))
		{
			string key = match.Groups[1].Value;
			if (StringParserPropertyContainer.FileCreation[key] == null)
			{
				throw new InvalidOperationException($"模板占位符未提供：${{{key}}}（来源 {sourceName}）");
			}
		}
		return PlaceholderRegex.Replace(text, m => StringParserPropertyContainer.FileCreation[m.Groups[1].Value]);
	}

	private static string BuildProject(string projectName, string runtimeDir, string[] references, bool isWin, string iconName)
	{
		StringBuilder builder = new StringBuilder();
		builder.AppendLine("<Project Sdk=\"Microsoft.NET.Sdk\">");
		builder.AppendLine("  <PropertyGroup>");
		builder.AppendLine("    <OutputType>WinExe</OutputType>");
		builder.AppendLine("    <TargetFramework>net10.0-windows</TargetFramework>");
		builder.AppendLine("    <UseWPF>true</UseWPF>");
		builder.AppendLine("    <UseWindowsForms>true</UseWindowsForms>");
		builder.AppendLine("    <Nullable>disable</Nullable>");
		builder.AppendLine("    <ImplicitUsings>disable</ImplicitUsings>");
		builder.AppendLine("    <RootNamespace>" + projectName + "</RootNamespace>");
		builder.AppendLine("    <AssemblyName>" + projectName + "</AssemblyName>");
		builder.AppendLine("    <StartupObject>" + projectName + "." + (isWin ? "Program" : "App") + "</StartupObject>");
		builder.AppendLine("    <SevRuntimeDir Condition=\"'$(SevRuntimeDir)'==''\">" + runtimeDir + "</SevRuntimeDir>");
		if (!string.IsNullOrEmpty(iconName))
		{
			builder.AppendLine("    <ApplicationIcon>" + iconName + "</ApplicationIcon>");
		}
		builder.AppendLine("    <NoWarn>$(NoWarn);CA1416;CS0162;CS0168;CS0219;CS0414;CS0649;CS8632;WFO1000</NoWarn>");
		builder.AppendLine("  </PropertyGroup>");

		builder.AppendLine("  <ItemGroup>");
		foreach (string reference in references)
		{
			builder.AppendLine("    <Reference Include=\"" + reference + "\">");
			builder.AppendLine("      <HintPath>$(SevRuntimeDir)\\" + reference + ".dll</HintPath>");
			builder.AppendLine("      <Private>true</Private>");
			builder.AppendLine("    </Reference>");
		}
		builder.AppendLine("  </ItemGroup>");

		builder.AppendLine("  <ItemGroup>");
		foreach (string dir in RuntimeAssetDirs)
		{
			string link = dir.Replace('\\', '/');
			builder.AppendLine("    <None Include=\"$(SevRuntimeDir)\\" + dir + "\\**\\*\" Link=\"" + link + "/%(RecursiveDir)%(Filename)%(Extension)\" CopyToOutputDirectory=\"PreserveNewest\" />");
		}
		builder.AppendLine("  </ItemGroup>");

		builder.AppendLine("  <ItemGroup>");
		foreach (string file in RequiredRootFiles.Concat(OptionalRootFiles))
		{
			builder.AppendLine("    <None Include=\"$(SevRuntimeDir)\\" + file + "\" Link=\"" + file + "\" CopyToOutputDirectory=\"PreserveNewest\" Condition=\"Exists('$(SevRuntimeDir)\\" + file + "')\" />");
		}
		builder.AppendLine("  </ItemGroup>");
		builder.AppendLine("</Project>");
		return builder.ToString();
	}

	private static string BuildSolution(string projectName)
	{
		string guid = Guid.NewGuid().ToString("B").ToUpperInvariant();
		string projectLine = "Project(\"{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}\") = \"" + projectName + "\", \"" + projectName + "\\" + projectName + ".csproj\", \"" + guid + "\"";

		StringBuilder builder = new StringBuilder();
		builder.AppendLine();
		builder.AppendLine("Microsoft Visual Studio Solution File, Format Version 12.00");
		builder.AppendLine("# Visual Studio Version 17");
		builder.AppendLine("VisualStudioVersion = 17.0.31903.59");
		builder.AppendLine("MinimumVisualStudioVersion = 10.0.40219.1");
		builder.AppendLine(projectLine);
		builder.AppendLine("EndProject");
		builder.AppendLine("Global");
		builder.AppendLine("\tGlobalSection(SolutionConfigurationPlatforms) = preSolution");
		builder.AppendLine("\t\tDebug|Any CPU = Debug|Any CPU");
		builder.AppendLine("\t\tRelease|Any CPU = Release|Any CPU");
		builder.AppendLine("\tEndGlobalSection");
		builder.AppendLine("\tGlobalSection(ProjectConfigurationPlatforms) = postSolution");
		builder.AppendLine("\t\t" + guid + ".Debug|Any CPU.ActiveCfg = Debug|Any CPU");
		builder.AppendLine("\t\t" + guid + ".Debug|Any CPU.Build.0 = Debug|Any CPU");
		builder.AppendLine("\t\t" + guid + ".Release|Any CPU.ActiveCfg = Release|Any CPU");
		builder.AppendLine("\t\t" + guid + ".Release|Any CPU.Build.0 = Release|Any CPU");
		builder.AppendLine("\tEndGlobalSection");
		builder.AppendLine("EndGlobal");
		return builder.ToString();
	}

	private static string BuildReadme(string projectName, string runtimeDir, bool isWin)
	{
		StringBuilder builder = new StringBuilder();
		builder.AppendLine("二次开发工程（" + (isWin ? "Winform" : "WPF") + "）");
		builder.AppendLine();
		builder.AppendLine("一、构建");
		builder.AppendLine("  dotnet build \"" + projectName + ".sln\" -c Debug");
		builder.AppendLine("  或在 Visual Studio 中打开 “" + projectName + ".sln” 后直接 F5。");
		builder.AppendLine();
		builder.AppendLine("二、运行环境");
		builder.AppendLine("  依赖程序集与语言/主题/前端资源从以下目录读取：");
		builder.AppendLine("    " + runtimeDir);
		builder.AppendLine("  换机器或换版本时，可在工程属性里覆盖 SevRuntimeDir：");
		builder.AppendLine("    dotnet build \"" + projectName + ".sln\" -c Debug -p:SevRuntimeDir=<新的运行环境目录>");
		builder.AppendLine();
		builder.AppendLine("三、方案文件");
		builder.AppendLine("  程序启动后从 <可执行文件目录>\\Solution\\release.sol 加载方案，请把已保存的方案文件放到该路径。");
		builder.AppendLine();
		builder.AppendLine("四、运行要求");
		builder.AppendLine("  目标机需要 .NET 10 Desktop Runtime（Windows）。");
		return builder.ToString();
	}
}
