using System;
using System.Windows.Controls;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using SunEyeVision.PcUi.App.Controls;
using SunEyeVision.UIHelper.Extern;

namespace SunEyeVision.XmlUi.ParamTab;

// 原厂迁移：Apps.XmlUI.ParamTab.DeleteTextBox（本机 SDK Apps.XmlUI.dll 反编译，VM431/bin/Release）。
// IsOnFocused 定义源已查全取证（原厂 DeleteTextBox 自身 DP，非 HikTextBox 基类），按原厂 DP 集合与行为逐项补齐。
public partial class DeleteTextBox : SevTextBox, IComponentConnector
{
	public delegate void TBFoucsChanged(object sender, TextBoxFocusEventArgs e);

	public new static readonly DependencyProperty IsReadOnlyProperty = DependencyProperty.Register("IsReadOnly", typeof(bool), typeof(DeleteTextBox), new PropertyMetadata(true));

	public static readonly DependencyProperty IsNumberOnlyProperty = DependencyProperty.Register("IsNumberOnly", typeof(bool), typeof(DeleteTextBox), new PropertyMetadata(false, IsNumberOnlyPropertyChanged));

	public static readonly DependencyProperty DelKeyDownCommandProperty = DependencyProperty.Register("DelKeyDownCommand", typeof(ICommand), typeof(DeleteTextBox), new PropertyMetadata(null));

	public static readonly DependencyProperty GetFocusCommandProperty = DependencyProperty.Register("GetFocusCommand", typeof(ICommand), typeof(DeleteTextBox), new PropertyMetadata(null));

	public static readonly DependencyProperty IsKeyDownInputProperty = DependencyProperty.Register("IsKeyDownInput", typeof(bool), typeof(DeleteTextBox), new PropertyMetadata(true));

	public static readonly DependencyProperty IsMutipleEditProperty = DependencyProperty.Register("IsMutipleEdit", typeof(bool), typeof(DeleteTextBox), new PropertyMetadata(false, IsMutipleEditChanged));

	public static readonly DependencyProperty IsOnFocusedProperty = DependencyProperty.Register("IsOnFocused", typeof(bool), typeof(DeleteTextBox), new PropertyMetadata(false, IsOnFocusedChanged));

	public new bool IsReadOnly
	{
		get
		{
			return (bool)GetValue(IsReadOnlyProperty);
		}
		set
		{
			SetValue(IsReadOnlyProperty, value);
		}
	}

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

	public ICommand DelKeyDownCommand
	{
		get
		{
			return (ICommand)GetValue(DelKeyDownCommandProperty);
		}
		set
		{
			SetValue(DelKeyDownCommandProperty, value);
		}
	}

	public ICommand GetFocusCommand
	{
		get
		{
			return (ICommand)GetValue(GetFocusCommandProperty);
		}
		set
		{
			SetValue(GetFocusCommandProperty, value);
		}
	}

	public bool IsKeyDownInput
	{
		get
		{
			return (bool)GetValue(IsKeyDownInputProperty);
		}
		set
		{
			SetValue(IsKeyDownInputProperty, value);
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

	public bool IsOnFocused
	{
		get
		{
			return (bool)GetValue(IsOnFocusedProperty);
		}
		set
		{
			SetValue(IsOnFocusedProperty, value);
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

	private static void IsOnFocusedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as DeleteTextBox).IsOnFocusedChanged();
	}

	public void IsOnFocusedChanged()
	{
		if (IsOnFocused)
		{
			Dispatcher.BeginInvoke(DispatcherPriority.Normal, (Action)(() =>
			{
				findVisualChild<ScrollViewer>(this)?.ScrollToRightEnd();
			}));
		}
		else
		{
			Dispatcher.BeginInvoke(DispatcherPriority.Normal, (Action)(() =>
			{
				findVisualChild<ScrollViewer>(this)?.ScrollToLeftEnd();
			}));
		}
	}

	public DeleteTextBox()
	{
		InitializeComponent();
		KeyUp += (object s, KeyEventArgs e) =>
		{
			if (e.Key == Key.Delete)
			{
				Text = null;
				if (DelKeyDownCommand != null)
				{
					DelKeyDownCommand.Execute(null);
				}
			}
			if (e.Key == Key.Back && !IsKeyDownInput)
			{
				Text = null;
				IsKeyDownInput = true;
				if (DelKeyDownCommand != null)
				{
					DelKeyDownCommand.Execute(null);
				}
			}
		};
		KeyDown += (object s, KeyEventArgs e) =>
		{
			if (IsReadOnly)
			{
				e.Handled = true;
			}
			else if ((e.Key >= Key.D0 && e.Key <= Key.Z) || (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9) || e.Key == Key.Decimal || e.Key == Key.Subtract || e.Key == Key.OemMinus || e.Key == Key.OemPeriod)
			{
				if (!IsKeyDownInput)
				{
					Text = null;
					IsKeyDownInput = true;
					if (DelKeyDownCommand != null)
					{
						DelKeyDownCommand.Execute(null);
					}
				}
			}
			else
			{
				e.Handled = true;
			}
		};
		PreviewMouseLeftButtonDown += (object s, MouseButtonEventArgs e) =>
		{
			if (GetFocusCommand != null)
			{
				GetFocusCommand.Execute(null);
			}
		};
	}

	private T findVisualChild<T>(DependencyObject obj) where T : DependencyObject
	{
		if (obj != null)
		{
			for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
			{
				DependencyObject child = VisualTreeHelper.GetChild(obj, i);
				if (child != null && child is T)
				{
					return (T)child;
				}
				T val = findVisualChild<T>(child);
				if (val != null)
				{
					return val;
				}
			}
		}
		return null;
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
		if (SelectedText.Length == 0 || SelectedText.Length == Text.Length)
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
}
