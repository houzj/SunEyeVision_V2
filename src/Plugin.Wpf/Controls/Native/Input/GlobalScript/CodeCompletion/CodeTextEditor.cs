using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.CodeCompletion;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GlobalScript.CodeCompletion;

/// <summary>
/// 定义包含代码输入完成的文本编辑器。
/// 结构与原厂 VM.CodeCompletion.CodeTextEditor 一致（编辑器、补全窗口、参数提示、Ctrl+J），
/// 仅把补全数据源由 NRefactory 换成 Roslyn（见 <see cref="CSharpCompletion"/>）。
/// </summary>
public class CodeTextEditor : TextEditor
{
	protected RoutedCommand cmdCtrlSpace = new RoutedCommand("智能感知", typeof(CodeTextEditor));

	protected CompletionWindow completionWindow;

	protected OverloadInsightWindow insightWindow;

	protected string CurrentClassName { get; private set; }

	public CSharpCompletion Completion { get; set; }

	public string FileName { get; set; }

	/// <summary>
	/// 在类作用域中编辑代码时（智能感知数据源中包含 this）触发。
	/// </summary>
	protected event EventHandler BeginAddVariable;

	public CodeTextEditor()
	{
		TextArea.TextEntering += OnTextEntering;
		TextArea.TextEntered += OnTextEntered;
		ShowLineNumbers = true;
		cmdCtrlSpace.InputGestures.Add(new KeyGesture(Key.J, ModifierKeys.Control));
		CommandBindings.Add(new CommandBinding(cmdCtrlSpace, OnCtrlSpaceCommand));
	}

	/// <summary>加载源代码文件。</summary>
	public void OpenFile(string fileName)
	{
		if (!File.Exists(fileName))
		{
			throw new FileNotFoundException(fileName);
		}
		completionWindow?.Close();
		insightWindow?.Close();
		FileName = fileName;
		Load(fileName);
		Document.FileName = FileName;
		SyntaxHighlighting = HighlightingManager.Instance.GetDefinitionByExtension(Path.GetExtension(fileName));
	}

	public void NewFile(string fileName, string text)
	{
		completionWindow?.Close();
		insightWindow?.Close();
		FileName = fileName;
		Text = text;
		Document.FileName = FileName;
		SyntaxHighlighting = HighlightingManager.Instance.GetDefinitionByExtension(Path.GetExtension(fileName));
	}

	public bool SaveFile()
	{
		if (string.IsNullOrEmpty(FileName))
		{
			return false;
		}
		Save(FileName);
		return true;
	}

	private void OnTextEntered(object sender, TextCompositionEventArgs textCompositionEventArgs)
	{
		ShowCompletion(textCompositionEventArgs.Text, controlSpace: false);
	}

	private void OnCtrlSpaceCommand(object sender, ExecutedRoutedEventArgs executedRoutedEventArgs)
	{
		ShowCompletion(null, controlSpace: true);
	}

	private void ShowCompletion(string enteredText, bool controlSpace)
	{
		if (string.IsNullOrEmpty(Document.FileName) || Completion == null)
		{
			return;
		}
		string extension = Path.GetExtension(Document.FileName)?.ToLower();
		if (extension == null || !extension.StartsWith(".cs"))
		{
			return;
		}
		if (completionWindow == null)
		{
			CodeCompletionResult codeCompletionResult = null;
			try
			{
				codeCompletionResult = Completion.GetCompletions(Document, CaretOffset, controlSpace);
				CurrentClassName = Completion.CurrentClassName;
			}
			catch (Exception)
			{
				// 与原厂一致：补全失败不打断编辑。
				return;
			}
			if (codeCompletionResult == null)
			{
				return;
			}
			if (insightWindow == null && codeCompletionResult.OverloadProvider != null)
			{
				insightWindow = new OverloadInsightWindow(TextArea);
				insightWindow.Provider = codeCompletionResult.OverloadProvider;
				insightWindow.Show();
				insightWindow.Closed += (o, args) => insightWindow = null;
				return;
			}
			if (completionWindow == null && codeCompletionResult.CompletionData.Any())
			{
				completionWindow = new CompletionWindow(TextArea);
				completionWindow.CloseWhenCaretAtBeginning = controlSpace;
				completionWindow.StartOffset -= codeCompletionResult.TriggerWordLength;
				bool flag = false;
				IList<ICompletionData> completionData = completionWindow.CompletionList.CompletionData;
				foreach (ICompletionData item in codeCompletionResult.CompletionData.OrderBy(item => item.Text))
				{
					if (item.Text == "this")
					{
						flag = true;
					}
					completionData.Add(item);
				}
				if ((flag || Completion.IsThisWord) && BeginAddVariable != null)
				{
					BeginAddVariable(this, new EventArgs());
				}
				if (codeCompletionResult.TriggerWordLength > 0)
				{
					completionWindow.CompletionList.SelectItem(codeCompletionResult.TriggerWord);
				}
				completionWindow.Show();
				completionWindow.Closed += (o, args) => completionWindow = null;
			}
		}
		if (!string.IsNullOrEmpty(enteredText) && insightWindow != null && insightWindow.Provider is CSharpOverloadProvider provider)
		{
			provider.Update(Document, CaretOffset);
			if (provider.RequestClose)
			{
				insightWindow.Close();
				insightWindow = null;
			}
		}
	}

	private void OnTextEntering(object sender, TextCompositionEventArgs textCompositionEventArgs)
	{
		if (textCompositionEventArgs.Text.Length > 0 && completionWindow != null && !char.IsLetterOrDigit(textCompositionEventArgs.Text[0]))
		{
			completionWindow.CompletionList.RequestInsertion(textCompositionEventArgs);
		}
	}

	/// <summary>
	/// 获取用于补全的文档，可重写以提供自定义文档。
	/// </summary>
	protected virtual TextDocument GetCompletionDocument(out int offset)
	{
		offset = CaretOffset;
		return Document;
	}
}
