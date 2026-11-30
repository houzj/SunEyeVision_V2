using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media;
using ICSharpCode.AvalonEdit.CodeCompletion;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Editing;
using Microsoft.CodeAnalysis;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GlobalScript.CodeCompletion;

/// <summary>
/// 引入 using 的补全项（原件 ImportCompletionData）：
/// 选中后把 <c>using 命名空间;</c> 插到文件头部，并把当前标识符替换为类型名。
/// </summary>
internal sealed class UsingCompletionData : ICompletionData
{
	private readonly string _namespace;
	private readonly string _typeName;

	public UsingCompletionData(INamedTypeSymbol type)
	{
		_namespace = type.ContainingNamespace?.ToDisplayString() ?? string.Empty;
		_typeName = type.Name;
		Description = "using " + _namespace + ";";
		Image = CompletionIcons.For(type);
	}

	public ImageSource Image { get; }

	public string Text => _typeName;

	public object Content => _typeName;

	public object Description { get; }

	public double Priority => 0;

	public void Complete(TextArea textArea, ISegment completionSegment, EventArgs insertionRequestEventArgs)
	{
		textArea.Document.Replace(completionSegment, _typeName);
		if (string.IsNullOrEmpty(_namespace))
		{
			return;
		}
		string directive = "using " + _namespace + ";";
		var document = textArea.Document;
		string text = document.Text;
		if (text.Contains(directive, StringComparison.Ordinal))
		{
			return;
		}
		int insertAt = 0;
		var lines = text.Split('\n');
		int consumed = 0;
		foreach (string line in lines)
		{
			string trimmed = line.TrimStart();
			if (!trimmed.StartsWith("using ", StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(trimmed))
			{
				break;
			}
			if (trimmed.StartsWith("using ", StringComparison.Ordinal))
			{
				consumed += line.Length + 1;
				insertAt = consumed;
			}
			else
			{
				consumed += line.Length + 1;
			}
		}
		document.Insert(insertAt, directive + Environment.NewLine);
	}
}

/// <summary>
/// override 成员生成（原件 OverrideCompletionData）：插入带 base 调用的成员存根。
/// </summary>
internal sealed class OverrideCompletionData : ICompletionData
{
	private readonly IMethodSymbol _method;

	private readonly IPropertySymbol _property;

	private readonly IEventSymbol _event;

	private readonly string _stub;

	public OverrideCompletionData(ISymbol symbol)
	{
		Symbol = symbol;
		Text = symbol.Name;
		_stub = BuildStub(symbol);
		Description = "override " + symbol.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
		Image = CompletionIcons.For(symbol);
		_method = symbol as IMethodSymbol;
		_property = symbol as IPropertySymbol;
		_event = symbol as IEventSymbol;
	}

	public ISymbol Symbol { get; }

	public ImageSource Image { get; }

	public string Text { get; }

	public object Content => Text;

	public object Description { get; }

	public double Priority => 0;

	public void Complete(TextArea textArea, ISegment completionSegment, EventArgs insertionRequestEventArgs)
	{
		textArea.Document.Replace(completionSegment, _stub);
	}

	private static string BuildStub(ISymbol symbol)
	{
		var builder = new StringBuilder();
		string accessibility = AccessibilityText(symbol.DeclaredAccessibility);
		if (symbol is IMethodSymbol method)
		{
			string returnType = method.ReturnsVoid ? "void" : method.ReturnType.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
			string parameters = string.Join(", ", method.Parameters.Select(p => p.Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat) + " " + p.Name));
			string arguments = string.Join(", ", method.Parameters.Select(p => p.RefKindPrefix() + p.Name));
			builder.Append(accessibility).Append("override ").Append(returnType).Append(' ').Append(method.Name).Append('(').Append(parameters).AppendLine(")");
			builder.AppendLine("{");
			if (method.ReturnsVoid)
			{
				builder.Append("\tbase.").Append(method.Name).Append('(').Append(arguments).AppendLine(");");
			}
			else
			{
				builder.Append("\treturn base.").Append(method.Name).Append('(').Append(arguments).AppendLine(");");
			}
			builder.Append('}');
			return builder.ToString();
		}
		if (symbol is IPropertySymbol property)
		{
			string type = property.Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
			builder.Append(accessibility).Append("override ").Append(type).Append(' ').Append(property.Name).AppendLine();
			builder.AppendLine("{");
			builder.AppendLine("\tget { return base." + property.Name + "; }");
			if (!property.IsReadOnly)
			{
				builder.AppendLine("\tset { base." + property.Name + " = value; }");
			}
			builder.Append('}');
			return builder.ToString();
		}
		if (symbol is IEventSymbol evt)
		{
			builder.Append(accessibility).Append("override event ")
				.Append(evt.Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)).Append(' ').Append(evt.Name).AppendLine();
			builder.AppendLine("{");
			builder.Append("\tadd { base.").Append(evt.Name).AppendLine(" += value; }");
			builder.Append("\tremove { base.").Append(evt.Name).AppendLine(" -= value; }");
			builder.Append('}');
			return builder.ToString();
		}
		return symbol.Name;
	}

	private static string AccessibilityText(Microsoft.CodeAnalysis.Accessibility accessibility)
	{
		return accessibility switch
		{
			Microsoft.CodeAnalysis.Accessibility.Public => "public ",
			Microsoft.CodeAnalysis.Accessibility.Protected => "protected ",
			Microsoft.CodeAnalysis.Accessibility.Internal => "internal ",
			Microsoft.CodeAnalysis.Accessibility.ProtectedOrInternal => "protected internal ",
			Microsoft.CodeAnalysis.Accessibility.ProtectedAndInternal => "private protected ",
			_ => "public "
		};
	}
}

internal static class SymbolExtensions
{
	public static string RefKindPrefix(this IParameterSymbol parameter)
	{
		return parameter.RefKind switch
		{
			RefKind.Ref => "ref ",
			RefKind.Out => "out ",
			RefKind.In => "in ",
			_ => string.Empty
		};
	}
}
