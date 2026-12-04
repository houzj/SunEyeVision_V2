using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using GateWay.Xml.Controls;
using GateWay.XmlUI.ParamTabControl;

namespace GateWay.XmlUI.ParamTab;

public partial class DeleteTextBox : HikTextBox, IComponentConnector
{
	public delegate void TBFoucsChanged(object sender, TextBoxFocusEventArgs e);

	public static readonly DependencyProperty IsNumberOnlyProperty = DependencyProperty.Register("IsNumberOnly", typeof(bool), typeof(DeleteTextBox), new PropertyMetadata(false, IsNumberOnlyPropertyChanged));

	public static readonly DependencyProperty IsMutipleEditProperty = DependencyProperty.Register("IsMutipleEdit", typeof(bool), typeof(DeleteTextBox), new PropertyMetadata(false, IsMutipleEditChanged));

	public bool IsNumberOnly
	{
		get
		{
			return (bool)GetValue(IsNumberOnlyProperty);
		}
		set
		{
			SetValue(IsNumberOnlyProperty, value);
		}
	}

	public bool IsMutipleEdit
	{
		get
		{
			return (bool)GetValue(IsMutipleEditProperty);
		}
		set
		{
			SetValue(IsMutipleEditProperty, value);
		}
	}

	public event TBFoucsChanged OnTBFoucsChanged;

	private static void IsNumberOnlyPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as DeleteTextBox).OnIsNumberOnlyPropertyChanged();
	}

	private void OnIsNumberOnlyPropertyChanged()
	{
		SetValue(InputMethod.IsInputMethodEnabledProperty, !IsNumberOnly);
	}

	private static void IsMutipleEditChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as DeleteTextBox).OnIsMutipleEditChanged();
	}

	private void OnIsMutipleEditChanged()
	{
		VerticalContentAlignment = VerticalAlignment.Stretch;
	}

	public DeleteTextBox()
	{
		InitializeComponent();
		KeyUp += (object s, KeyEventArgs e) =>
		{
			if (e.Key == Key.Delete)
			{
				Text = null;
			}
		};
	}

	private void DoFocusChange()
	{
		if (OnTBFoucsChanged != null)
		{
			TextBoxFocusEventArgs e = new TextBoxFocusEventArgs
			{
				Text = Text,
				IsFocus = IsFocused,
				SelectionStart = SelectionStart
			};
			OnTBFoucsChanged(null, e);
		}
	}

	private void tb_SelectionChanged(object sender, RoutedEventArgs e)
	{
		if (SelectedText.Length == 0)
		{
			DoFocusChange();
		}
	}

	private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	private void tb_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		if (IsNumberOnly)
		{
			Regex regex = new Regex("[^0-9.-]+");
			e.Handled = regex.IsMatch(e.Text);
		}
	}

	private void CommandBinding_CanExecute(object sender, CanExecuteRoutedEventArgs e)
	{
		if (IsNumberOnly)
		{
			e.CanExecute = false;
			e.Handled = true;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
