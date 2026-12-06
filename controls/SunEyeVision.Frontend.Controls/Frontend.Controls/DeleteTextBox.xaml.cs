using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;

namespace SunEyeVision.Frontend.Controls;

public partial class DeleteTextBox : FwTextBox, IComponentConnector
{
	public delegate void TBFoucsChanged(object sender, TextBoxFocusEventArgs e);

	public static readonly DependencyProperty IsNumberOnlyProperty = DependencyProperty.Register("IsNumberOnly", typeof(bool), typeof(DeleteTextBox), new PropertyMetadata(false, IsNumberOnlyPropertyChanged));

	public static readonly DependencyProperty DelKeyDownCommandProperty = DependencyProperty.Register("DelKeyDownCommand", typeof(ICommand), typeof(DeleteTextBox), new PropertyMetadata(null));

	public static readonly DependencyProperty GetFocusCommandProperty = DependencyProperty.Register("GetFocusCommand", typeof(ICommand), typeof(DeleteTextBox), new PropertyMetadata(null));

	public static readonly DependencyProperty IsKeyDownInputProperty = DependencyProperty.Register("IsKeyDownInput", typeof(bool), typeof(DeleteTextBox), new PropertyMetadata(false));

	public static readonly DependencyProperty IsMutipleEditProperty = DependencyProperty.Register("IsMutipleEdit", typeof(bool), typeof(DeleteTextBox), new PropertyMetadata(false, IsMutipleEditChanged));

	public static readonly DependencyProperty IsOnFocusedProperty = DependencyProperty.Register("IsOnFocused", typeof(bool), typeof(DeleteTextBox), new PropertyMetadata(false, IsOnFocusedChanged));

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
			else if (e.Key == Key.Back && !IsKeyDownInput)
			{
				Text = null;
				IsKeyDownInput = true;
				if (DelKeyDownCommand != null)
				{
					DelKeyDownCommand.Execute(null);
				}
			}
			else if (!Keyboard.IsKeyDown(Key.LeftCtrl) && !Keyboard.IsKeyDown(Key.RightCtrl) && ((e.Key >= Key.D0 && e.Key <= Key.Z) || (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9) || e.Key == Key.Decimal || e.Key == Key.Subtract || e.Key == Key.OemMinus || e.Key == Key.OemPeriod))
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
			else if ((Keyboard.IsKeyDown(Key.LeftCtrl) || (Keyboard.IsKeyDown(Key.RightCtrl) && e.Key == Key.V)) && IsClipDataString() && !IsKeyDownInput)
			{
				Text = GetClipDataString();
				IsKeyDownInput = true;
			}
		};
		KeyDown += (object s, KeyEventArgs e) =>
		{
			if (IsReadOnly)
			{
				e.Handled = true;
			}
			else if (!Keyboard.IsKeyDown(Key.LeftCtrl) && !Keyboard.IsKeyDown(Key.RightCtrl) && ((e.Key >= Key.D0 && e.Key <= Key.Z) || (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9) || e.Key == Key.Decimal || e.Key == Key.Subtract || e.Key == Key.OemMinus || e.Key == Key.OemPeriod) && !IsKeyDownInput)
			{
				Text = null;
				IsKeyDownInput = true;
				if (DelKeyDownCommand != null)
				{
					DelKeyDownCommand.Execute(null);
				}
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

	private bool IsClipDataString()
	{
		IDataObject dataObject = Clipboard.GetDataObject();
		return dataObject.GetDataPresent(DataFormats.Text);
	}

	private string GetClipDataString()
	{
		IDataObject dataObject = Clipboard.GetDataObject();
		return (string)dataObject.GetData(DataFormats.Text);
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

}
