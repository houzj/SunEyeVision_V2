using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using ICSharpCode.AvalonEdit.CodeCompletion;
using ICSharpCode.AvalonEdit.Document;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GlobalScript.CodeCompletion;

/// <summary>
/// 代码补全引擎。
/// 类型名与公开成员沿用原厂 VM.CodeCompletion.CSharpCompletion（ShellCodeEditor 只依赖这些成员），
/// 语义来源由原件的 NRefactory 换为 Roslyn（.NET 9 无 NRefactory 可用版本）。
/// 这一层是宿主平台接缝：编辑器、补全窗口、脚本运行链仍为原件实现。
/// </summary>
public class CSharpCompletion
{
	private static readonly string[] Keywords =
	{
		"abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked", "class", "const",
		"continue", "decimal", "default", "delegate", "do", "double", "else", "enum", "event", "explicit", "extern",
		"false", "finally", "fixed", "float", "for", "foreach", "goto", "if", "implicit", "in", "int", "interface",
		"internal", "is", "lock", "long", "namespace", "new", "null", "object", "operator", "out", "override",
		"params", "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed", "short",
		"sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw", "true", "try", "typeof",
		"uint", "ulong", "unchecked", "unsafe", "ushort", "using", "virtual", "void", "volatile", "while", "var"
	};

	private readonly List<Assembly> _assemblies = new List<Assembly>();
	private readonly List<string> _assemblyFiles = new List<string>();
	private List<MetadataReference> _references;
	private string _cachedText;
	private CSharpCompilation _cachedCompilation;

	public bool IsThisWord { get; private set; }

	public string CurrentClassName { get; private set; }

	public CSharpCompletion(IReadOnlyList<Assembly> assemblies = null)
	{
		if (assemblies != null)
		{
			_assemblies.AddRange(assemblies.Where(a => a != null && !a.IsDynamic && !string.IsNullOrEmpty(a.Location)));
		}
		_assemblies.Add(typeof(object).Assembly);
		_assemblies.Add(typeof(Enumerable).Assembly);
		_assemblies.Add(typeof(Uri).Assembly);
	}

	/// <summary>按文件路径加载引用（ShellCodeEditor 的引用管理调用）。</summary>
	public void AddAssembly(string file)
	{
		if (string.IsNullOrEmpty(file) || !File.Exists(file))
		{
			throw new FileNotFoundException("引用的程序集不存在。", file);
		}
		if (!_assemblyFiles.Contains(file))
		{
			_assemblyFiles.Add(file);
			_references = null;
			_cachedCompilation = null;
		}
	}

	private List<MetadataReference> GetReferences()
	{
		if (_references != null)
		{
			return _references;
		}
		var list = new List<MetadataReference>();
		var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (var assembly in _assemblies)
		{
			if (assembly.IsDynamic || string.IsNullOrEmpty(assembly.Location) || !seen.Add(assembly.Location))
			{
				continue;
			}
			list.Add(MetadataReference.CreateFromFile(assembly.Location));
		}
		foreach (var file in _assemblyFiles)
		{
			if (seen.Add(file))
			{
				list.Add(MetadataReference.CreateFromFile(file));
			}
		}
		_references = list;
		return list;
	}

	private CSharpCompilation GetCompilation(string text)
	{
		if (_cachedCompilation != null && _cachedText == text)
		{
			return _cachedCompilation;
		}
		var tree = CSharpSyntaxTree.ParseText(text, new CSharpParseOptions(LanguageVersion.Latest));
		_cachedCompilation = CSharpCompilation.Create(
			"GlobalScript",
			new[] { tree },
			GetReferences(),
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true));
		_cachedText = text;
		return _cachedCompilation;
	}

	public CodeCompletionResult GetCompletions(TextDocument document, int offset)
	{
		return GetCompletions(document, offset, controlSpace: false);
	}

	public CodeCompletionResult GetCompletions(TextDocument document, int offset, bool controlSpace)
	{
		IsThisWord = false;
		CurrentClassName = null;
		if (document == null)
		{
			return null;
		}
		string text = document.Text;
		if (offset < 0 || offset > text.Length)
		{
			return null;
		}

		var compilation = GetCompilation(text);
		var tree = compilation.SyntaxTrees.First();
		var model = compilation.GetSemanticModel(tree);
		var root = tree.GetRoot();

		int triggerLength = 0;
		int scan = offset - 1;
		while (scan >= 0 && (char.IsLetterOrDigit(text[scan]) || text[scan] == '_'))
		{
			scan--;
			triggerLength++;
		}
		string triggerWord = text.Substring(offset - triggerLength, triggerLength);

		var result = new CodeCompletionResult
		{
			TriggerWordLength = triggerLength,
			TriggerWord = triggerWord
		};

		CurrentClassName = root.FindToken(Math.Min(offset, Math.Max(0, text.Length - 1)))
			.Parent?.AncestorsAndSelf().OfType<TypeDeclarationSyntax>().FirstOrDefault()?.Identifier.Text;

		char previous = FindPreviousNonWhitespace(text, offset - triggerLength - 1);
		if (previous == '.')
		{
			AddMemberCompletions(model, root, offset - triggerLength - 1, triggerWord, result);
		}
		else if (IsOverrideContext(text, offset))
		{
			AddOverrideCompletions(model, root, offset, triggerWord, result);
		}
		else
		{
			AddScopeCompletions(model, offset, triggerWord, result);
			AddImportCompletions(model, root, offset, triggerWord, result);
			var overload = TryCreateOverloadProvider(model, root, offset);
			if (overload != null)
			{
				result.OverloadProvider = overload;
			}
		}

		IsThisWord = result.CompletionData.Any(item => item.Text == "this");
		return result;
	}

	private static char FindPreviousNonWhitespace(string text, int index)
	{
		for (int i = index; i >= 0 && i < text.Length; i--)
		{
			if (!char.IsWhiteSpace(text[i]))
			{
				return text[i];
			}
		}
		return '\0';
	}

	private static bool Matches(string candidate, string prefix)
	{
		return string.IsNullOrEmpty(prefix) || candidate.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
	}

	private static void AddMemberCompletions(SemanticModel model, SyntaxNode root, int dotIndex, string prefix, CodeCompletionResult result)
	{
		var token = root.FindToken(Math.Max(0, dotIndex));
		var memberAccess = token.Parent?.AncestorsAndSelf().OfType<MemberAccessExpressionSyntax>().FirstOrDefault();
		if (memberAccess == null)
		{
			return;
		}
		var type = model.GetTypeInfo(memberAccess.Expression).Type;
		if (type == null)
		{
			return;
		}
		var seen = new HashSet<string>();
		for (var current = type; current != null; current = current.BaseType)
		{
			foreach (var member in current.GetMembers())
			{
				if (member.IsImplicitlyDeclared || !Matches(member.Name, prefix))
				{
					continue;
				}
				if (member is IMethodSymbol method && (method.MethodKind == MethodKind.PropertyGet || method.MethodKind == MethodKind.PropertySet
					|| method.MethodKind == MethodKind.EventAdd || method.MethodKind == MethodKind.EventRemove
					|| method.MethodKind == MethodKind.Constructor || method.MethodKind == MethodKind.StaticConstructor))
				{
					continue;
				}
				if (!seen.Add(member.Name))
				{
					continue;
				}
				result.CompletionData.Add(new RoslynSymbolCompletionData(member));
			}
			foreach (var iface in current.AllInterfaces)
			{
				foreach (var member in iface.GetMembers())
				{
					if (member.IsImplicitlyDeclared || !Matches(member.Name, prefix) || !seen.Add(member.Name))
					{
						continue;
					}
					result.CompletionData.Add(new RoslynSymbolCompletionData(member));
				}
			}
		}
	}

	private static void AddScopeCompletions(SemanticModel model, int offset, string prefix, CodeCompletionResult result)
	{
		var seen = new HashSet<string>();
		foreach (var symbol in model.LookupSymbols(offset))
		{
			if (symbol.IsImplicitlyDeclared || !Matches(symbol.Name, prefix) || !seen.Add(symbol.Name))
			{
				continue;
			}
			if (symbol is IMethodSymbol method && method.MethodKind != MethodKind.Ordinary && method.MethodKind != MethodKind.LocalFunction)
			{
				continue;
			}
			result.CompletionData.Add(new RoslynSymbolCompletionData(symbol));
		}
		foreach (var keyword in Keywords)
		{
			if (Matches(keyword, prefix) && seen.Add(keyword))
			{
				result.CompletionData.Add(new PlainCompletionData(keyword));
			}
		}
	}

	private static bool IsOverrideContext(string text, int offset)
	{
		int end = offset;
		while (end > 0 && (char.IsLetterOrDigit(text[end - 1]) || text[end - 1] == '_'))
		{
			end--;
		}
		int start = end;
		while (start > 0 && char.IsWhiteSpace(text[start - 1]))
		{
			start--;
		}
		return start >= 7 && string.CompareOrdinal(text, start - 7, "override", 0, 7) == 0;
	}

	private static void AddOverrideCompletions(SemanticModel model, SyntaxNode root, int offset, string prefix, CodeCompletionResult result)
	{
		var typeDeclaration = root.FindToken(Math.Min(offset, Math.Max(0, root.FullSpan.End - 1)))
			.Parent?.AncestorsAndSelf().OfType<TypeDeclarationSyntax>().FirstOrDefault();
		if (typeDeclaration == null)
		{
			return;
		}
		var declaredType = model.GetDeclaredSymbol(typeDeclaration) as INamedTypeSymbol;
		if (declaredType == null)
		{
			return;
		}
		var implemented = new HashSet<string>(StringComparer.Ordinal);
		foreach (var member in declaredType.GetMembers())
		{
			implemented.Add(member.Name);
		}
		var seen = new HashSet<string>(StringComparer.Ordinal);
		for (var baseType = declaredType.BaseType; baseType != null; baseType = baseType.BaseType)
		{
			foreach (var member in baseType.GetMembers())
			{
				if (!member.IsVirtual && !member.IsAbstract && !(member.IsOverride && !member.IsSealed))
				{
					continue;
				}
				if (member.IsSealed || member.DeclaredAccessibility == Microsoft.CodeAnalysis.Accessibility.Private)
				{
					continue;
				}
				if (!(member is IMethodSymbol || member is IPropertySymbol || member is IEventSymbol))
				{
					continue;
				}
				if (member is IMethodSymbol method && (method.MethodKind != MethodKind.Ordinary))
				{
					continue;
				}
				if (implemented.Contains(member.Name) || !seen.Add(member.Name) || !Matches(member.Name, prefix))
				{
					continue;
				}
				result.CompletionData.Add(new OverrideCompletionData(member));
			}
		}
	}

	private static void AddImportCompletions(SemanticModel model, SyntaxNode root, int offset, string prefix, CodeCompletionResult result)
	{
		if (string.IsNullOrEmpty(prefix))
		{
			return;
		}
		var imported = new HashSet<string>(StringComparer.Ordinal);
		foreach (var usingDirective in root.DescendantNodes().OfType<UsingDirectiveSyntax>())
		{
			if (usingDirective.Name != null)
			{
				imported.Add(usingDirective.Name.ToString());
			}
		}
		var existing = new HashSet<string>(result.CompletionData.Select(item => item.Text), StringComparer.Ordinal);
		foreach (var symbol in model.LookupNamespacesAndTypes(offset, name: prefix))
		{
			if (!(symbol is INamedTypeSymbol type) || type.ContainingNamespace == null)
			{
				continue;
			}
			string ns = type.ContainingNamespace.ToDisplayString();
			if (ns == "System" || imported.Contains(ns) || existing.Contains(type.Name))
			{
				continue;
			}
			existing.Add(type.Name);
			result.CompletionData.Add(new UsingCompletionData(type));
		}
	}

	private CSharpOverloadProvider TryCreateOverloadProvider(SemanticModel model, SyntaxNode root, int offset)
	{
		char previous = FindPreviousNonWhitespace(root.SyntaxTree.GetText().ToString(), offset - 1);
		if (previous != '(' && previous != ',')
		{
			return null;
		}
		var invocation = root.FindToken(Math.Max(0, offset - 1)).Parent?.AncestorsAndSelf().OfType<InvocationExpressionSyntax>().FirstOrDefault();
		if (invocation == null)
		{
			return null;
		}
		var methods = model.GetMemberGroup(invocation.Expression).OfType<IMethodSymbol>().ToList();
		if (methods.Count == 0)
		{
			var symbol = model.GetSymbolInfo(invocation).Symbol as IMethodSymbol;
			if (symbol != null)
			{
				methods.Add(symbol);
			}
		}
		if (methods.Count == 0)
		{
			return null;
		}
		return new CSharpOverloadProvider(this, invocation.Expression.Span.End, methods.Select(m => new CSharpInsightItem(m)));
	}

	/// <summary>计算光标位于第几个参数（0 基），越界或已闭合返回 -1。</summary>
	public int GetCurrentParameterIndex(string text, int startOffset, int offset)
	{
		if (string.IsNullOrEmpty(text) || offset <= startOffset)
		{
			return -1;
		}
		int open = text.IndexOf('(', Math.Min(Math.Max(0, startOffset), text.Length - 1));
		if (open < 0 || open > offset)
		{
			return -1;
		}
		int depth = 0;
		int index = 0;
		for (int i = open + 1; i < offset && i < text.Length; i++)
		{
			char c = text[i];
			if (c == '(' || c == '[' || c == '{')
			{
				depth++;
			}
			else if (c == ')' || c == ']' || c == '}')
			{
				if (depth == 0)
				{
					return -1;
				}
				depth--;
			}
			else if (c == ',' && depth == 0)
			{
				index++;
			}
		}
		return index;
	}
}
