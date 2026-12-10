using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Win32;
using System.Threading.Tasks;
using System.Windows.Forms;
using ICSharpCode.AvalonEdit.CodeCompletion;
using ICSharpCode.NRefactory.CSharp;
using ICSharpCode.NRefactory.CSharp.Completion;
using ICSharpCode.NRefactory.CSharp.TypeSystem;
using ICSharpCode.NRefactory.Completion;
using ICSharpCode.NRefactory.Documentation;
using ICSharpCode.NRefactory.Editor;
using ICSharpCode.NRefactory.TypeSystem;
using SunEyeVision.CodeCompletion.DataItems;

namespace SunEyeVision.CodeCompletion;

public class CSharpCompletion
{
	private IProjectContent projectContent;

	/// <summary>
	/// 是否this关键字
	/// </summary>
	public bool IsThisWord { get; private set; }

	public string CurrentClassName { get; private set; }

	public ICSharpScriptProvider ScriptProvider { get; set; }

	public CSharpCompletion(IReadOnlyList<Assembly> assemblies = null)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		CSharpCompletion cSharpCompletion = this;
		projectContent = (IProjectContent)new CSharpProjectContent();
		System.Threading.Tasks.Task.Run(() =>
		{
			if (assemblies == null)
			{
				assemblies = new List<Assembly>
				{
					typeof(object).Assembly,
					typeof(Uri).Assembly,
					typeof(Enumerable).Assembly,
					typeof(MessageBox).Assembly
				};
			}
			assemblies = assemblies.Where((Assembly v) => !v.IsDynamic).ToList();
			IUnresolvedAssembly[] unresolvedAssemblies = new IUnresolvedAssembly[assemblies.Count];
			Stopwatch stopwatch = Stopwatch.StartNew();
			Parallel.For(0, assemblies.Count, (int i) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				CecilLoader val = new CecilLoader();
				string location = assemblies[i].Location;
				((AssemblyLoader)val).DocumentationProvider = (IDocumentationProvider)(object)cSharpCompletion.GetXmlDocumentation(assemblies[i].Location);
				unresolvedAssemblies[i] = ((AssemblyLoader)val).LoadAssemblyFile(assemblies[i].Location);
			});
			cSharpCompletion.projectContent = cSharpCompletion.projectContent.AddAssemblyReferences((IEnumerable<IAssemblyReference>)(object)unresolvedAssemblies);
		});
	}

	public CSharpCompletion(ICSharpScriptProvider scriptProvider, IReadOnlyList<Assembly> assemblies = null)
		: this(assemblies)
	{
		ScriptProvider = scriptProvider;
	}

	// 参考程序集目录只影响 XML 文档提示，不影响补全类型解析；构造期多线程调用，故缓存一次探测结果。
	private static readonly Lazy<IReadOnlyList<string>> ReferenceAssemblyDirs =
		new Lazy<IReadOnlyList<string>>(FindReferenceAssemblyPath);

	private static void LogReferenceAssemblyProbe(string message)
	{
		try
		{
			SunEyeVision.Log.LogHelper.Debug("[智能感知] " + message);
		}
		catch
		{
			// 日志配置缺失等情况下不能让文档探测中断补全。
		}
	}

	/// <summary>
	/// 运行时探测 .NET Framework 参考程序集目录，按命中顺序返回实际存在的目录。
	/// 依次查显式环境变量、注册表（MSBuild ToolsVersions / AssemblyFoldersEx，32 与 64 位视图）、
	/// 以及由 ProgramFiles 系列环境变量拼出的已知相对布局；全部落空返回空列表并留日志。
	/// 不再写死 C: 盘绝对路径，换机器 / 换 VS 版本后由探测结果决定，找不到即降级为无 XML 文档。
	/// </summary>
	private static IReadOnlyList<string> FindReferenceAssemblyPath()
	{
		List<string> found = new List<string>();
		HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		void add(string dir)
		{
			if (!string.IsNullOrWhiteSpace(dir) && Directory.Exists(dir) && seen.Add(dir))
			{
				found.Add(dir);
			}
		}

		// 已知相对布局：VS/.NET Framework SDK 的参考程序集目录结构（相对 ProgramFiles 根，不写死盘符）。
		string[] versions = { "v4.8.1", "v4.8", "v4.7.2", "v4.6.2", "v4.5.2", "v4.0" };
		void addKnownLayout(string root)
		{
			if (string.IsNullOrWhiteSpace(root))
			{
				return;
			}
			foreach (string version in versions)
			{
				add(Path.Combine(root, "Reference Assemblies", "Microsoft", "Framework", ".NETFramework", version));
			}
		}

		// 1) 显式覆盖：现场/二次开发自定义参考程序集根目录时设置。
		add(Environment.GetEnvironmentVariable("SunEyeVision_ReferenceAssemblies"));
		addEnvironmentPath(Environment.GetEnvironmentVariable("ReferenceAssembliesPath"), add, addKnownLayout);

		// 2) 注册表：MSBuild 安装器写入的 ReferenceAssemblyRoot（指向 Framework 根）与
		//    FrameworkPathOverride（直接指向具体版本目录），以及 AssemblyFoldersEx 子键默认值。
		foreach (RegistryView view in new[] { RegistryView.Registry32, RegistryView.Registry64 })
		{
			try
			{
				using (RegistryKey hive = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
				{
					using (RegistryKey msbuild = hive.OpenSubKey(@"SOFTWARE\Microsoft\MSBuild\ToolsVersions\4.0"))
					{
						if (msbuild != null)
						{
							addEnvironmentPath(msbuild.GetValue("ReferenceAssemblyRoot") as string, add, addKnownLayout);
							add(msbuild.GetValue("FrameworkPathOverride") as string);
						}
					}
					using (RegistryKey folders = hive.OpenSubKey(@"SOFTWARE\Microsoft\.NETFramework\v4.0.30319\AssemblyFoldersEx"))
					{
						if (folders != null)
						{
							foreach (string name in folders.GetSubKeyNames())
							{
								using (RegistryKey sub = folders.OpenSubKey(name))
								{
									add(sub?.GetValue(null) as string);
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				LogReferenceAssemblyProbe($"读取参考程序集注册表（{view}）失败：{ex.Message}");
			}
		}

		// 3) 已知布局兜底：从 ProgramFiles 系列环境变量推导，兼容非 C: 安装。
		addKnownLayout(Environment.GetEnvironmentVariable("ProgramFiles(x86)"));
		addKnownLayout(Environment.GetEnvironmentVariable("ProgramFiles"));
		addKnownLayout(Environment.GetEnvironmentVariable("ProgramW6432"));

		if (found.Count == 0)
		{
			LogReferenceAssemblyProbe("未探测到 .NET Framework 参考程序集目录；XML 文档提示跳过，补全类型解析不受影响。");
		}
		return found;
	}

	// 注册表/环境变量给出的路径可能是具体版本目录，也可能是 Framework 根，两种都纳入候选。
	private static void addEnvironmentPath(string path, Action<string> add, Action<string> addKnownLayout)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return;
		}
		add(path);
		addKnownLayout(path);
	}

	private XmlDocumentationProvider GetXmlDocumentation(string dllPath)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		if (string.IsNullOrEmpty(dllPath))
		{
			return null;
		}
		string path = Path.GetFileNameWithoutExtension(dllPath) + ".xml";
		string text = Path.Combine(Path.GetDirectoryName(dllPath), path);
		if (File.Exists(text))
		{
			return new XmlDocumentationProvider(text);
		}
		foreach (string dir in ReferenceAssemblyDirs.Value)
		{
			string candidate = Path.Combine(dir, path);
			if (File.Exists(candidate))
			{
				return new XmlDocumentationProvider(candidate);
			}
		}
		return null;
	}

	public void AddAssembly(string file)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		if (!string.IsNullOrEmpty(file))
		{
			CecilLoader val = new CecilLoader();
			((AssemblyLoader)val).DocumentationProvider = (IDocumentationProvider)(object)GetXmlDocumentation(file);
			IUnresolvedAssembly val2 = ((AssemblyLoader)val).LoadAssemblyFile(file);
			projectContent = projectContent.AddAssemblyReferences(new IAssemblyReference[1] { (IAssemblyReference)val2 });
		}
	}

	public void ProcessInput(string input, string sourceFile)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(sourceFile) && (input.Contains("class ") || input.Contains("enum ") || input.Contains("struct ")))
		{
			SyntaxTree val = new CSharpParser().Parse(input, sourceFile);
			((AstNode)val).Freeze();
			CSharpUnresolvedFile val2 = val.ToTypeSystem();
			projectContent = projectContent.AddOrUpdateFiles(new IUnresolvedFile[1] { (IUnresolvedFile)val2 });
		}
	}

	public CodeCompletionResult GetCompletions(IDocument document, int offset)
	{
		return GetCompletions(document, offset, controlSpace: false);
	}

	public CodeCompletionResult GetCompletions(IDocument document, int offset, bool controlSpace)
	{
		string usings = null;
		string variables = null;
		string text = null;
		if (ScriptProvider != null)
		{
			usings = ScriptProvider.GetUsing();
			variables = ScriptProvider.GetVars();
			text = ScriptProvider.GetNamespace();
		}
		return GetCompletions(document, offset, controlSpace, usings, variables, text);
	}

	public CodeCompletionResult GetCompletions(IDocument document, int offset, bool controlSpace, string usings, string variables, string @namespace)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Expected Obj, but got Unknown
		CodeCompletionResult codeCompletionResult = new CodeCompletionResult();
		if (string.IsNullOrEmpty(document.FileName))
		{
			return codeCompletionResult;
		}
		CSharpCompletionContext cSharpCompletionContext = new CSharpCompletionContext(document, offset, projectContent, usings, variables, @namespace);
		CSharpCompletionDataFactory cSharpCompletionDataFactory = new CSharpCompletionDataFactory(cSharpCompletionContext.TypeResolveContextAtCaret, cSharpCompletionContext);
		CSharpCompletionEngine val = new CSharpCompletionEngine(cSharpCompletionContext.Document, cSharpCompletionContext.CompletionContextProvider, (ICompletionDataFactory)(object)cSharpCompletionDataFactory, cSharpCompletionContext.ProjectContent, cSharpCompletionContext.TypeResolveContextAtCaret);
		val.EolMarker = Environment.NewLine;
		val.FormattingPolicy = FormattingOptionsFactory.CreateSharpDevelop();
		if (cSharpCompletionContext.TypeResolveContextAtCaret.CurrentTypeDefinition != null)
		{
			CurrentClassName = ((INamedElement)cSharpCompletionContext.TypeResolveContextAtCaret.CurrentTypeDefinition).FullName;
		}
		char charAt = ((ITextSource)cSharpCompletionContext.Document).GetCharAt(cSharpCompletionContext.Offset - 1);
		int num = default;
		int num2 = default;
		IEnumerable<ICSharpCode.NRefactory.Completion.ICompletionData> completionData;
		if (controlSpace)
		{
			if (!val.TryGetCompletionWord(cSharpCompletionContext.Offset, out num, out num2))
			{
				num = cSharpCompletionContext.Offset;
				num2 = 0;
			}
			completionData = val.GetCompletionData(num, true);
		}
		else
		{
			num = cSharpCompletionContext.Offset;
			if (char.IsLetterOrDigit(charAt) || charAt == '_')
			{
				if (num > 1 && char.IsLetterOrDigit(((ITextSource)cSharpCompletionContext.Document).GetCharAt(num - 2)))
				{
					return codeCompletionResult;
				}
				completionData = val.GetCompletionData(num, false);
				num--;
				num2 = 1;
			}
			else
			{
				int num3 = default;
				int num4 = default;
				val.TryGetCompletionWord(cSharpCompletionContext.Offset - 1, out num3, out num4);
				string text = ((ITextSource)cSharpCompletionContext.Document).GetText(num3, num4);
				IsThisWord = text == "this";
				completionData = val.GetCompletionData(num, false);
				num2 = 0;
			}
		}
		codeCompletionResult.TriggerWordLength = num2;
		codeCompletionResult.TriggerWord = ((ITextSource)cSharpCompletionContext.Document).GetText(num, num2);
		foreach (ICSharpCode.NRefactory.Completion.ICompletionData item in completionData)
		{
			if (item is CompletionData completionData2)
			{
				completionData2.TriggerWord = codeCompletionResult.TriggerWord;
				completionData2.TriggerWordLength = codeCompletionResult.TriggerWordLength;
				codeCompletionResult.CompletionData.Add((ICSharpCode.AvalonEdit.CodeCompletion.ICompletionData)(object)completionData2);
			}
		}
		if (!controlSpace)
		{
			CSharpParameterCompletionEngine val2 = new CSharpParameterCompletionEngine(cSharpCompletionContext.Document, cSharpCompletionContext.CompletionContextProvider, (IParameterCompletionDataFactory)(object)cSharpCompletionDataFactory, cSharpCompletionContext.ProjectContent, cSharpCompletionContext.TypeResolveContextAtCaret);
			IParameterDataProvider parameterDataProvider = val2.GetParameterDataProvider(cSharpCompletionContext.Offset, charAt);
			codeCompletionResult.OverloadProvider = (IOverloadProvider)(object)((parameterDataProvider is IOverloadProvider) ? parameterDataProvider : null);
		}
		return codeCompletionResult;
	}

	public string GetCurrentClassName(IDocument document, int offset)
	{
		CSharpCompletionContext cSharpCompletionContext = new CSharpCompletionContext(document, offset, projectContent);
		if (cSharpCompletionContext.TypeResolveContextAtCaret.CurrentTypeDefinition != null)
		{
			return ((INamedElement)cSharpCompletionContext.TypeResolveContextAtCaret.CurrentTypeDefinition).FullName;
		}
		return string.Empty;
	}

	private bool TryGetCompletionWord(IDocument document, int offset, out int startPos, out int wordLength)
	{
		startPos = (wordLength = 0);
		int num;
		for (num = offset - 1; num >= 0; num--)
		{
			char charAt = ((ITextSource)document).GetCharAt(num);
			if (!char.IsLetterOrDigit(charAt) && charAt != '_')
			{
				break;
			}
		}
		if (num == -1)
		{
			return false;
		}
		for (num = (startPos = num + 1); num < ((ITextSource)document).TextLength; num++)
		{
			char charAt2 = ((ITextSource)document).GetCharAt(num);
			if (!char.IsLetterOrDigit(charAt2) && charAt2 != '_')
			{
				break;
			}
		}
		wordLength = num - startPos;
		return true;
	}
}
