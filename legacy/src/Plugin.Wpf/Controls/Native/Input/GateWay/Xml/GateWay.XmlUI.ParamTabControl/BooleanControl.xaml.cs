using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlUI.ParamTabControl;

public partial class BooleanControl : UserControl, IComponentConnector
{
	public delegate void IsCheckedChange(object sender, RoutedEventArgs e);

	public static readonly DependencyProperty DataNameProperty = DependencyProperty.Register("DataName", typeof(string), typeof(BooleanControl), new UIPropertyMetadata(null, OnDataNamePropertyChanged));

	public static readonly DependencyProperty OffContentProperty = DependencyProperty.Register("OffContent", typeof(object), typeof(BooleanControl), new PropertyMetadata(null));

	public static readonly DependencyProperty OnContentProperty = DependencyProperty.Register("OnContent", typeof(object), typeof(BooleanControl), new PropertyMetadata(null));

	public static readonly DependencyProperty IsCheckedProperty = DependencyProperty.Register("IsChecked", typeof(bool), typeof(BooleanControl), new PropertyMetadata(false));

	public string DataName
	{
		get
		{
			return (string)GetValue(DataNameProperty);
		}
		set
		{
			SetValue(DataNameProperty, value);
		}
	}

	public object OffContent
	{
		get
		{
			return GetValue(OffContentProperty);
		}
		set
		{
			SetValue(OffContentProperty, value);
		}
	}

	public object OnContent
	{
		get
		{
			return GetValue(OnContentProperty);
		}
		set
		{
			SetValue(OnContentProperty, value);
		}
	}

	public bool IsChecked
	{
		get
		{
			return (bool)GetValue(IsCheckedProperty);
		}
		set
		{
			SetValue(IsCheckedProperty, value);
		}
	}

	public event IsCheckedChange OnCheckedChange;

	public event IsCheckedChange OnClick;

	private static void OnDataNamePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BooleanControl booleanControl = d as BooleanControl;
		Binding binding = new Binding();
		binding.Mode = BindingMode.TwoWay;
		binding.Path = new PropertyPath(e.NewValue.ToString());
		booleanControl.SetBinding(IsCheckedProperty, binding);
	}

	public BooleanControl()
	{
		InitializeComponent();
	}

	private void TO_Checked(object sender, RoutedEventArgs e)
	{
		if (OnCheckedChange != null)
		{
			OnCheckedChange(sender, e);
		}
	}

	private void TO_Unchecked(object sender, RoutedEventArgs e)
	{
		if (OnCheckedChange != null)
		{
			OnCheckedChange(sender, e);
		}
	}

	private void TO_Click(object sender, RoutedEventArgs e)
	{
		OnClick?.Invoke(sender, e);
	}
}
