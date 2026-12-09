using System;
using System.Collections;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

public partial class ShapesConfig : BaseWindow, IComponentConnector
{
	public static readonly DependencyProperty ConfigCommandProperty = DependencyProperty.Register("ConfigCommand", typeof(ICommand), typeof(ShapesConfig), new PropertyMetadata(null));

	public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register("ItemsSource", typeof(IList), typeof(ShapesConfig), new PropertyMetadata(null));

	public ICommand ConfigCommand
	{
		get
		{
			return (ICommand)GetValue(ConfigCommandProperty);
		}
		set
		{
			SetValue(ConfigCommandProperty, value);
		}
	}

	public IList ItemsSource
	{
		get
		{
			return (IList)GetValue(ItemsSourceProperty);
		}
		set
		{
			SetValue(ItemsSourceProperty, value);
		}
	}

	public ShapesConfig()
	{
		InitializeComponent();
		Closed += (object s, EventArgs e) =>
		{
			ConfigCommand?.Execute(ItemsSource);
		};
	}
}
