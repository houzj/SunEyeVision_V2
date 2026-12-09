using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;

namespace SunEyeVision.FrontendUI.Design.View;

public partial class FramePannel : UserControl, IComponentConnector, IStyleConnector
{
	public static readonly DependencyProperty ItemTemplateProperty = DependencyProperty.Register("ItemTemplate", typeof(DataTemplate), typeof(FramePannel), new PropertyMetadata(null));

	public static readonly DependencyProperty TextBindingProperty = DependencyProperty.Register("TextBinding", typeof(Binding), typeof(FramePannel), new PropertyMetadata(null));

	public static readonly DependencyProperty CurFrameTypeAProperty = DependencyProperty.Register("CurFrameTypeA", typeof(object), typeof(FramePannel), new PropertyMetadata(null));

	public static readonly DependencyProperty TextMarginProperty = DependencyProperty.Register("TextMargin", typeof(Thickness), typeof(FramePannel), new PropertyMetadata(default(Thickness)));

	public DataTemplate ItemTemplate
	{
		get
		{
			return (DataTemplate)GetValue(ItemTemplateProperty);
		}
		set
		{
			SetValue(ItemTemplateProperty, value);
		}
	}

	public Binding TextBinding
	{
		get
		{
			return (Binding)GetValue(TextBindingProperty);
		}
		set
		{
			SetValue(TextBindingProperty, value);
		}
	}

	public object CurFrameTypeA
	{
		get
		{
			return GetValue(CurFrameTypeAProperty);
		}
		set
		{
			SetValue(CurFrameTypeAProperty, value);
		}
	}

	public Thickness TextMargin
	{
		get
		{
			return (Thickness)GetValue(TextMarginProperty);
		}
		set
		{
			SetValue(TextMarginProperty, value);
		}
	}

	public event MouseButtonEventHandler FrameTypeChanged;

	public FramePannel()
	{
		InitializeComponent();
	}

	private void FrameType_click(object sender, MouseButtonEventArgs e)
	{
		if (FrameTypeChanged != null)
		{
			FrameTypeChanged(sender, e);
		}
	}

	private void txt_Initialized(object sender, EventArgs e)
	{
		if (TextBinding != null)
		{
			(sender as TextBlock).SetBinding(TextBlock.TextProperty, TextBinding);
		}
	}
}
