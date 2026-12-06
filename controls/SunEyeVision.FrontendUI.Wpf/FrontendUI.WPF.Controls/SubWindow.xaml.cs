using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Forms.Integration;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.Log;
using SunEyeVision.FrontendUI.Wpf.Controls.Design;
using SunEyeVision.FrontendUI.Wpf.Convert;
using SunEyeVision.FrontendUI.Wpf.Editors;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.PasswordWindowUI;
using SunEyeVision.Controls;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Wpf.Controls;

public partial class SubWindow : BaseControl, IComponentConnector
{
	public SubWindowDialog _dialog;

	private int _depth;

	private string _text;

	public static readonly DependencyProperty RemoveCommandProperty = DependencyProperty.Register("RemoveCommand", typeof(ICommand), typeof(SubWindow), new PropertyMetadata((object)null));

	public static readonly DependencyProperty ShowIconProperty = DependencyProperty.Register("ShowIcon", typeof(bool), typeof(SubWindow), new PropertyMetadata(false));

	public static readonly DependencyProperty PressedProperty = DependencyProperty.Register("Pressed", typeof(bool), typeof(SubWindow), new PropertyMetadata(false));

	private string _subWindowPassword;

	public static readonly DependencyProperty DocumentProperty = DependencyProperty.Register("Document", typeof(string), typeof(SubWindow), new PropertyMetadata((object)null));

	public static readonly DependencyProperty DocumentSourceProperty = DependencyProperty.Register("DocumentDataSource", typeof(object), typeof(SubWindow), new PropertyMetadata(null, OnDocumentDataSourceChanged));

	public static readonly DependencyProperty TextSourceProperty = DependencyProperty.Register("TextDataSource", typeof(object), typeof(SubWindow), new PropertyMetadata(null, OnTextDataSourceChanged));

	public static readonly DependencyProperty SubWindowPasswordSourceProperty = DependencyProperty.Register("SubWindowPasswordSource", typeof(object), typeof(SubWindow), new PropertyMetadata(null, OnSubWindowPasswordSourceChanged));

	public ICommand RemoveCommand
	{
		get
		{
			return (ICommand)GetValue(RemoveCommandProperty);
		}
		set
		{
			SetValue(RemoveCommandProperty, value);
		}
	}

	public bool ShowIcon
	{
		get
		{
			return (bool)GetValue(ShowIconProperty);
		}
		set
		{
			SetValue(ShowIconProperty, value);
		}
	}

	public int Depth
	{
		get
		{
			return _depth;
		}
		set
		{
			_depth = value;
			OnPropertyChanged("Depth");
		}
	}

	public bool Pressed
	{
		get
		{
			return (bool)GetValue(PressedProperty);
		}
		set
		{
			SetValue(PressedProperty, value);
		}
	}

	[Editor(typeof(SubWindowPasswordEditor), typeof(string))]
	public string SubWindowPassword
	{
		get
		{
			return _subWindowPassword;
		}
		set
		{
			if (_subWindowPassword != value)
			{
				_subWindowPassword = value;
				if (IsDesignMode && XamlObject != null)
				{
					XamlObject.XmlElement.SetAttribute("SubWindowPassword", string.Empty, value);
				}
			}
		}
	}

	[Editor(typeof(SubWindowBindingPathEditor), typeof(string))]
	[TypeConverter(typeof(BinaryConvert))]
	public string Document
	{
		get
		{
			return (string)GetValue(DocumentProperty);
		}
		set
		{
			SetValue(DocumentProperty, value);
		}
	}

	private RootControl GetParent => Parent as RootControl;

	public string Text
	{
		get
		{
			return _text;
		}
		set
		{
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected Obj, but got Unknown
			if (_text == value)
			{
				return;
			}
			if (IsDesignMode)
			{
				RootControl getParent = GetParent;
				if (getParent != null && getParent.ExistSubWindow(value))
				{
					XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs("Text"));
					SevMessageBox.Show("Lang_ParamErr", "Lang_PmNameExited", MessageIcons.Error, isTranslate: true);
					return;
				}
			}
			_text = value;
			OnPropertyChanged("Text");
			SetValueToXaml("Text", _text);
		}
	}

	public object DocumentDataSource
	{
		get
		{
			return GetValue(DocumentSourceProperty);
		}
		set
		{
			SetValue(DocumentSourceProperty, value);
		}
	}

	public object TextDataSource
	{
		get
		{
			return GetValue(TextSourceProperty);
		}
		set
		{
			SetValue(TextSourceProperty, value);
		}
	}

	public object SubWindowPasswordSource
	{
		get
		{
			return GetValue(SubWindowPasswordSourceProperty);
		}
		set
		{
			SetValue(SubWindowPasswordSourceProperty, value);
		}
	}

	public SubWindow()
	{
		InitializeComponent();
		ValueType = "readonly";
		RemoveCommand = new DelegateCommand(RemoveControl);
	}

	public void RemoveControl()
	{
		if (!IsDesignMode || FrontendWindowInstanceHelper.GetFrontendWindow() == null || FrontendWindowInstanceHelper.GetFrontendWindow().IsBusy)
		{
			return;
		}
		FrontTabItem item = FrontendWindowInstanceHelper.GetFrontendWindow().GetTabControl().GetItem(this);
		if (item == null)
		{
			return;
		}
		FrontTabItem parentItem = item.GetParentItem();
		if (parentItem == null || parentItem.DesignSurface == null)
		{
			return;
		}
		FrontendWindowInstanceHelper.GetFrontendWindow().GetTabControl().Navigate(parentItem.DesignItem);
		try
		{
			parentItem.DesignSurface.DesignContext.Services.Selection.SetSelectedComponents((ICollection<DesignItem>)new List<DesignItem> { item.DesignItem });
			parentItem.DesignSurface.Delete();
		}
		catch (NullReferenceException ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
		catch (Exception ex2)
		{
			LogHelper.frontedLog.Error((object)ex2);
		}
	}

	protected override void OnLoaded()
	{
		base.OnLoaded();
		if (IsDesignMode && string.IsNullOrEmpty(Text) && GetParent != null)
		{
			Text = GetParent.GenrateSubWindowName();
		}
	}

	private static void OnDocumentDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SubWindow subWindow = (SubWindow)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			subWindow.Document = newValue.ToString();
		}
		else
		{
			subWindow.Document = null;
		}
	}

	private static void OnTextDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SubWindow subWindow = (SubWindow)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			subWindow.Text = newValue.ToString();
		}
		else
		{
			subWindow.Text = null;
		}
	}

	private static void OnSubWindowPasswordSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SubWindow subWindow = (SubWindow)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			subWindow.SubWindowPassword = newValue.ToString();
		}
		else
		{
			subWindow.SubWindowPassword = null;
		}
	}

	public override string ToString()
	{
		return Text;
	}

	protected override void PreInit()
	{
		base.PreInit();
		_propertyFilters = new string[12]
		{
			"Margin", "Font", "CornerRadius", "BorderBrush", "Background", "Text", "Foreground", "Size", "FitSize", "Document",
			"ShowIcon", "SubWindowPassword"
		};
	}

	protected virtual void OnClick()
	{
		if (!string.IsNullOrWhiteSpace(SubWindowPassword))
		{
			PasswordCheckWindow passwordCheckWindow = new PasswordCheckWindow();
			passwordCheckWindow.OriginalPassword = SubWindowPassword;
			passwordCheckWindow.ShowDialog();
			if (!passwordCheckWindow.IsPasswordOK)
			{
				return;
			}
			if (_dialog != null)
			{
				if (_dialog.WindowState == WindowState.Minimized)
				{
					_dialog.WindowState = WindowState.Normal;
				}
				_dialog.Activate();
				return;
			}
			_dialog = new SubWindowDialog
			{
				DataContext = this
			};
			ElementHost.EnableModelessKeyboardInterop(_dialog);
			if (FrontendWindowInstanceHelper.GetFrontendWindow() != null)
			{
				_dialog.Owner = FrontendWindowInstanceHelper.GetFrontendWindow();
			}
			else
			{
				try
				{
					if (Application.Current != null && Application.Current.MainWindow != null && Application.Current.MainWindow != _dialog)
					{
						_dialog.Owner = Application.Current.MainWindow;
					}
				}
				catch (Exception ex)
				{
					LogHelper.frontedLog.Error((object)ex);
				}
			}
			_dialog.ShowInTaskbar = true;
			_dialog.Show();
			return;
		}
		if (_dialog != null)
		{
			if (_dialog.WindowState == WindowState.Minimized)
			{
				_dialog.WindowState = WindowState.Normal;
			}
			_dialog.Activate();
			return;
		}
		_dialog = new SubWindowDialog
		{
			DataContext = this
		};
		ElementHost.EnableModelessKeyboardInterop(_dialog);
		if (FrontendWindowInstanceHelper.GetFrontendWindow() != null)
		{
			_dialog.Owner = FrontendWindowInstanceHelper.GetFrontendWindow();
		}
		else
		{
			try
			{
				if (Application.Current != null && Application.Current.MainWindow != null && Application.Current.MainWindow != _dialog)
				{
					_dialog.Owner = Application.Current.MainWindow;
				}
			}
			catch (Exception ex2)
			{
				LogHelper.frontedLog.Error((object)ex2);
			}
		}
		_dialog.ShowInTaskbar = true;
		_dialog.Show();
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		base.OnMouseUp(e);
		if (Pressed)
		{
			Pressed = false;
			if (e.ClickCount == 1)
			{
				OnClick();
			}
		}
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		base.OnMouseDown(e);
		if (e.ChangedButton == MouseButton.Left)
		{
			Pressed = true;
		}
	}
}
