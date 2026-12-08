using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.CodeCompletion;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.NRefactory.Editor;

namespace SunEyeVision.CodeCompletion;

/// <summary>
/// 定义包含代码输入完成的文本编辑器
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
	/// 在类作用域中编辑代码时（智能感知数据源中包含this）触发
	/// </summary>
	protected event EventHandler BeginAddVariable;

	public CodeTextEditor()
	{
		((TextEditor)this).TextArea.TextEntering += OnTextEntering;
		((TextEditor)this).TextArea.TextEntered += OnTextEntered;
		((TextEditor)this).ShowLineNumbers = true;
		cmdCtrlSpace.InputGestures.Add(new KeyGesture(Key.J, ModifierKeys.Control));
		CommandBinding commandBinding = new CommandBinding(cmdCtrlSpace, OnCtrlSpaceCommand);
		((UIElement)this).CommandBindings.Add(commandBinding);
	}

	/// <summary>
	/// 加载源代码文件
	/// </summary>
	/// <param name="fileName"></param>
	public void OpenFile(string fileName)
	{
		if (!File.Exists(fileName))
		{
			throw new FileNotFoundException(fileName);
		}
		if (completionWindow != null)
		{
			((Window)(object)completionWindow).Close();
		}
		if (insightWindow != null)
		{
			((Window)(object)insightWindow).Close();
		}
		FileName = fileName;
		((TextEditor)this).Load(fileName);
		((TextEditor)this).Document.FileName = FileName;
		((TextEditor)this).SyntaxHighlighting = HighlightingManager.Instance.GetDefinitionByExtension(Path.GetExtension(fileName));
	}

	public void NewFile(string fileName, string text)
	{
		if (completionWindow != null)
		{
			((Window)(object)completionWindow).Close();
		}
		if (insightWindow != null)
		{
			((Window)(object)insightWindow).Close();
		}
		FileName = fileName;
		((TextEditor)this).Text = text;
		((TextEditor)this).Document.FileName = FileName;
		((TextEditor)this).SyntaxHighlighting = HighlightingManager.Instance.GetDefinitionByExtension(Path.GetExtension(fileName));
	}

	public bool SaveFile()
	{
		if (string.IsNullOrEmpty(FileName))
		{
			return false;
		}
		((TextEditor)this).Save(FileName);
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
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected Obj, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected Obj, but got Unknown
		if (!controlSpace)
		{
		}
		if (string.IsNullOrEmpty(((TextEditor)this).Document.FileName) || Completion == null)
		{
			return;
		}
		string text = Path.GetExtension(((TextEditor)this).Document.FileName)?.ToLower();
		if (text == null || !text.StartsWith(".cs"))
		{
			return;
		}
		if (completionWindow == null)
		{
			CodeCompletionResult codeCompletionResult = null;
			try
			{
				int offset = 0;
				IDocument completionDocument = GetCompletionDocument(out offset);
				codeCompletionResult = Completion.GetCompletions(completionDocument, offset, controlSpace);
				CurrentClassName = Completion.CurrentClassName;
			}
			catch (Exception ex)
			{
				// 补全取数失败必须留痕：原先静默吞掉，界面表现只是「没有智能感知」，
				// 无从判断是引擎解析失败还是根本没接线。异常仍不向上抛（编辑不应被补全打断）。
				SunEyeVision.Log.LogHelper.Error($"[智能感知] 取补全数据失败：{ex}");
			}
			if (codeCompletionResult == null)
			{
				return;
			}
			if (insightWindow == null && codeCompletionResult.OverloadProvider != null)
			{
				insightWindow = new OverloadInsightWindow(((TextEditor)this).TextArea);
				insightWindow.Provider = codeCompletionResult.OverloadProvider;
				((Window)(object)insightWindow).Show();
				((Window)(object)insightWindow).Closed += (object o, EventArgs args) =>
				{
					insightWindow = null;
				};
				return;
			}
			if (completionWindow == null && codeCompletionResult != null && codeCompletionResult.CompletionData.Any())
			{
				completionWindow = new CompletionWindow(((TextEditor)this).TextArea);
				completionWindow.CloseWhenCaretAtBeginning = controlSpace;
				CompletionWindow val = completionWindow;
				((CompletionWindowBase)val).StartOffset = ((CompletionWindowBase)val).StartOffset - codeCompletionResult.TriggerWordLength;
				bool flag = false;
				IList<ICSharpCode.AvalonEdit.CodeCompletion.ICompletionData> completionData = completionWindow.CompletionList.CompletionData;
				foreach (ICSharpCode.AvalonEdit.CodeCompletion.ICompletionData item in codeCompletionResult.CompletionData.OrderBy((ICSharpCode.AvalonEdit.CodeCompletion.ICompletionData item) => item.Text))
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
				((Window)(object)completionWindow).Show();
				((Window)(object)completionWindow).Closed += (object o, EventArgs args) =>
				{
					completionWindow = null;
				};
			}
		}
		if (!string.IsNullOrEmpty(enteredText) && insightWindow != null && insightWindow.Provider is CSharpOverloadProvider cSharpOverloadProvider)
		{
			int offset2 = 0;
			IDocument completionDocument2 = GetCompletionDocument(out offset2);
			cSharpOverloadProvider.Update(completionDocument2, offset2);
			if (cSharpOverloadProvider.RequestClose)
			{
				((Window)(object)insightWindow).Close();
				insightWindow = null;
			}
		}
	}

	private void OnTextEntering(object sender, TextCompositionEventArgs textCompositionEventArgs)
	{
		if (textCompositionEventArgs.Text.Length > 0 && completionWindow != null && !char.IsLetterOrDigit(textCompositionEventArgs.Text[0]))
		{
			completionWindow.CompletionList.RequestInsertion((EventArgs)textCompositionEventArgs);
		}
	}

	/// <summary>
	/// Gets the document used for code completion, can be overridden to provide a custom document
	/// </summary>
	/// <param name="offset"></param>
	/// <returns>The document of this text editor.</returns>
	protected virtual IDocument GetCompletionDocument(out int offset)
	{
		offset = ((TextEditor)this).CaretOffset;
		return (IDocument)(object)((TextEditor)this).Document;
	}
}
