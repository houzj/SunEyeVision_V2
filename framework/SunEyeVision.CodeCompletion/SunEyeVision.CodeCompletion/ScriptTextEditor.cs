using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Highlighting;
using System.Windows;
using System.Windows.Media;

namespace SunEyeVision.CodeCompletion;

/// <summary>
/// 脚本编辑控件（原厂 ShellModuleControl / PyShellModuleControl / GlobalScriptUI 同款 AvalonEdit）。
///
/// 只为「脚本正文」提供最小能力：等宽字形、行号、C# 与 Python 语法高亮，
/// Text 属性可直接与参数模型双向绑定（UpdateSourceTrigger=PropertyChanged）。
/// 智能感知仍由 <see cref="CodeTextEditor"/> 承载（C# 专用），本控件不重复实现。
/// </summary>
public class ScriptTextEditor : TextEditor
{
	public static readonly DependencyProperty LanguageProperty = DependencyProperty.Register(
		nameof(Language), typeof(string), typeof(ScriptTextEditor),
		new PropertyMetadata("C#", OnLanguageChanged));

	/// <summary>只读开关（密码保护时锁正文）。AvalonEdit 的 IsReadOnly 不是依赖属性，这里转接一层供绑定。</summary>
	public static readonly DependencyProperty ScriptReadOnlyProperty = DependencyProperty.Register(
		nameof(ScriptReadOnly), typeof(bool), typeof(ScriptTextEditor),
		new PropertyMetadata(false, OnScriptReadOnlyChanged));

	public ScriptTextEditor()
	{
		ShowLineNumbers = true;
		FontFamily = new FontFamily("Consolas");
		FontSize = 12;
		HorizontalScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility.Auto;
		VerticalScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility.Auto;
		Options.ConvertTabsToSpaces = true;
		Options.IndentationSize = 4;
		ApplyHighlighting("C#");
	}

	/// <summary>脚本语言：C# / Python。</summary>
	public string Language
	{
		get => (string)GetValue(LanguageProperty);
		set => SetValue(LanguageProperty, value);
	}

	/// <summary>正文是否只读（脚本加密后未解锁时为 true）。</summary>
	public bool ScriptReadOnly
	{
		get => (bool)GetValue(ScriptReadOnlyProperty);
		set => SetValue(ScriptReadOnlyProperty, value);
	}

	private static void OnScriptReadOnlyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ScriptTextEditor editor)
		{
			editor.IsReadOnly = (bool)e.NewValue;
		}
	}

	private static void OnLanguageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as ScriptTextEditor)?.ApplyHighlighting(e.NewValue as string);
	}

	private void ApplyHighlighting(string language)
	{
		IHighlightingDefinition definition = null;
		if (!string.IsNullOrWhiteSpace(language))
		{
			definition = HighlightingManager.Instance.GetDefinition(language);
		}
		SyntaxHighlighting = definition;
	}
}
