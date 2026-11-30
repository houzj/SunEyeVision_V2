using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Media;
using ICSharpCode.AvalonEdit.CodeCompletion;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Editing;
using Microsoft.CodeAnalysis;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GlobalScript.CodeCompletion;

/// <summary>
/// 补全结果容器。与原厂 VM.CodeCompletion.CodeCompletionResult 字段一致，
/// 只是补全项由 Roslyn 语义产生（原件由 NRefactory 产生）。
/// </summary>
public class CodeCompletionResult
{
	public List<ICompletionData> CompletionData = new List<ICompletionData>();

	public ICompletionData SuggestedCompletionDataItem;

	public int TriggerWordLength;

	public string TriggerWord;

	public IOverloadProvider OverloadProvider;
}

/// <summary>
/// 把 Roslyn <see cref="ISymbol"/> 包装为 AvalonEdit 补全项：图标按符号类型取，
/// 描述优先用 XML 文档摘要（等同原件 EntityCompletionData 的行为）。
/// </summary>
internal sealed class RoslynSymbolCompletionData : ICompletionData
{
	private readonly string _insertText;

	public RoslynSymbolCompletionData(ISymbol symbol, string insertText = null)
	{
		Symbol = symbol;
		Text = symbol.Name;
		_insertText = insertText ?? symbol.Name;
		Description = BuildDescription(symbol);
		Image = CompletionIcons.For(symbol);
	}

	public ISymbol Symbol { get; }

	public ImageSource Image { get; }

	public string Text { get; }

	public object Content => Text;

	public object Description { get; }

	public double Priority => 0;

	public void Complete(TextArea textArea, ISegment completionSegment, EventArgs insertionRequestEventArgs)
	{
		textArea.Document.Replace(completionSegment, _insertText);
	}

	private static string BuildDescription(ISymbol symbol)
	{
		string xml = symbol.GetDocumentationCommentXml();
		if (!string.IsNullOrWhiteSpace(xml))
		{
			string summary = ExtractSummary(xml);
			if (!string.IsNullOrWhiteSpace(summary))
			{
				return summary;
			}
		}
		return symbol.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
	}

	private static string ExtractSummary(string xml)
	{
		int start = xml.IndexOf("<summary>", StringComparison.OrdinalIgnoreCase);
		if (start < 0)
		{
			return null;
		}
		start += "<summary>".Length;
		int end = xml.IndexOf("</summary>", start, StringComparison.OrdinalIgnoreCase);
		if (end < 0)
		{
			return null;
		}
		string body = xml.Substring(start, end - start);
		return body.Replace((char)13, (char)32).Replace((char)10, (char)32).Trim();
	}
}

/// <summary>普通补全项（关键字等），无符号、无图标。</summary>
internal sealed class PlainCompletionData : ICompletionData
{
	public PlainCompletionData(string text, string description = null)
	{
		Text = text;
		Description = description ?? text;
	}

	public ImageSource Image => null;

	public string Text { get; }

	public object Content => Text;

	public object Description { get; }

	public double Priority => 0;

	public void Complete(TextArea textArea, ISegment completionSegment, EventArgs insertionRequestEventArgs)
	{
		textArea.Document.Replace(completionSegment, Text);
	}
}

/// <summary>
/// 一个重载项：显示方法签名并高亮当前参数。
/// </summary>
public sealed class CSharpInsightItem
{
	private TextBlock _header;

	private int _highlightedParameterIndex = -1;

	public CSharpInsightItem(IMethodSymbol method)
	{
		Method = method;
		HeaderText = BuildHeader(method);
		Documentation = method.GetDocumentationCommentXml() ?? string.Empty;
	}

	public IMethodSymbol Method { get; }

	public string HeaderText { get; }

	public string Documentation { get; }

	public object Header
	{
		get
		{
			if (_header == null)
			{
				_header = new TextBlock();
				GenerateHeader();
			}
			return _header;
		}
	}

	public object Content => Documentation;

	public void HighlightParameter(int index)
	{
		if (_highlightedParameterIndex == index)
		{
			return;
		}
		_highlightedParameterIndex = index;
		if (_header != null)
		{
			GenerateHeader();
		}
	}

	private static string BuildHeader(IMethodSymbol method)
	{
		string parameters = string.Join(", ", method.Parameters.Select(p => p.Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat) + " " + p.Name));
		return method.Name + "(" + parameters + ")";
	}

	private void GenerateHeader()
	{
		_header.Inlines.Clear();
		string parameters = string.Join(", ", Method.Parameters.Select(p => p.Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat) + " " + p.Name));
		_header.Inlines.Add(new System.Windows.Documents.Run(Method.Name + "("));
		for (int i = 0; i < Method.Parameters.Length; i++)
		{
			if (i > 0)
			{
				_header.Inlines.Add(new System.Windows.Documents.Run(", "));
			}
			var run = new System.Windows.Documents.Run(Method.Parameters[i].Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat) + " " + Method.Parameters[i].Name);
			if (i == _highlightedParameterIndex)
			{
				run.FontWeight = System.Windows.FontWeights.Bold;
			}
			_header.Inlines.Add(run);
		}
		_header.Inlines.Add(new System.Windows.Documents.Run(")"));
	}
}

/// <summary>
/// 参数提示提供者。与原厂同名同接口，内部改用 Roslyn 语义模型。
/// </summary>
public class CSharpOverloadProvider : INotifyPropertyChanged, IOverloadProvider
{
	private readonly CSharpCompletion _completion;

	private readonly int _startOffset;

	internal readonly IList<CSharpInsightItem> Items;

	private int _selectedIndex;

	public bool RequestClose { get; set; }

	public CSharpOverloadProvider(CSharpCompletion completion, int startOffset, IEnumerable<CSharpInsightItem> items)
	{
		_completion = completion;
		_startOffset = startOffset;
		Items = items.ToList();
		_selectedIndex = 0;
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public int Count => Items.Count;

	public object CurrentContent => Items[_selectedIndex].Content;

	public object CurrentHeader => Items[_selectedIndex].Header;

	public string CurrentIndexText => _selectedIndex + 1 + " of " + Count;

	public int SelectedIndex
	{
		get => _selectedIndex;
		set
		{
			_selectedIndex = value;
			if (_selectedIndex >= Items.Count)
			{
				_selectedIndex = Items.Count - 1;
			}
			if (_selectedIndex < 0)
			{
				_selectedIndex = 0;
			}
			OnPropertyChanged("SelectedIndex");
			OnPropertyChanged("CurrentIndexText");
			OnPropertyChanged("CurrentHeader");
			OnPropertyChanged("CurrentContent");
		}
	}

	public void Update(TextDocument document, int offset)
	{
		int parameterIndex = _completion.GetCurrentParameterIndex(document.Text, _startOffset, offset);
		if (parameterIndex < 0)
		{
			RequestClose = true;
			return;
		}
		if (parameterIndex >= Items[_selectedIndex].Method.Parameters.Length)
		{
			CSharpInsightItem fit = Items.FirstOrDefault(i => parameterIndex < i.Method.Parameters.Length);
			if (fit != null)
			{
				SelectedIndex = Items.IndexOf(fit);
			}
		}
		for (int i = 0; i < Items.Count; i++)
		{
			Items[i].HighlightParameter(parameterIndex < Items[i].Method.Parameters.Length ? parameterIndex : Items[i].Method.Parameters.Length - 1);
		}
	}

	private void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
