using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ICSharpCode.AvalonEdit;

namespace SunEyeVision.Frontend.Controls;

public partial class ShellRun : UserControl, IComponentConnector
{
	public static readonly DependencyProperty TargetValueProperty = DependencyProperty.Register("TargetValue", typeof(string), typeof(ShellRun), new PropertyMetadata("", DataChanged));

	public static readonly DependencyProperty CodeFileNameProperty = DependencyProperty.Register("CodeFileName", typeof(string), typeof(ShellRun), new PropertyMetadata(""));

	private bool Frist = true;

	public string TargetValue
	{
		get
		{
			return (string)GetValue(TargetValueProperty);
		}
		set
		{
			SetValue(TargetValueProperty, value);
		}
	}

	public string CodeFileName
	{
		get
		{
			return (string)GetValue(CodeFileNameProperty);
		}
		set
		{
			SetValue(CodeFileNameProperty, value);
		}
	}

	public event EventHandler TextChanged;

	public ShellRun()
	{
		InitializeComponent();
	}

	private static void DataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
	}

	private void textEditorControl_TextChanged(object sender, EventArgs e)
	{
		TargetValue = ((TextEditor)(sender as ShellCodeEditor)).Text;
		TextChanged?.Invoke(sender, e);
	}

	private void UserControl_Loaded(object sender, RoutedEventArgs e)
	{
		if (Frist)
		{
			((TextEditor)textEditorControl).Text = TargetValue;
			CodeFileName = "Code.cs";
			textEditorControl.FileName = CodeFileName;
			((TextEditor)textEditorControl).Document.FileName = CodeFileName;
			((TextEditor)textEditorControl).Encoding = Encoding.GetEncoding("GB2312");
			Frist = false;
		}
	}

}
