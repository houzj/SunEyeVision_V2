using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SunEyeVision.SourceCommon.PcUI.Common;

public partial class PerSuperImageButton : Button, IComponentConnector
{
	public static readonly DependencyProperty NormalSourceProperty = DependencyProperty.Register("NormalSource", typeof(Uri), typeof(PerSuperImageButton), new PropertyMetadata(null));

	public static readonly DependencyProperty PressedSourceProperty = DependencyProperty.Register("PressedSource", typeof(Uri), typeof(PerSuperImageButton), new PropertyMetadata(null));

	public static readonly DependencyProperty MoveOverSourceProperty = DependencyProperty.Register("MoveOverSource", typeof(Uri), typeof(PerSuperImageButton), new PropertyMetadata(null));

	public static readonly DependencyProperty DisableSourceProperty = DependencyProperty.Register("DisableSource", typeof(Uri), typeof(PerSuperImageButton), new PropertyMetadata(null));

	public Uri NormalSource
	{
		get
		{
			return (Uri)GetValue(NormalSourceProperty);
		}
		set
		{
			SetValue(NormalSourceProperty, value);
		}
	}

	public Uri PressedSource
	{
		get
		{
			return (Uri)GetValue(PressedSourceProperty);
		}
		set
		{
			SetValue(PressedSourceProperty, value);
		}
	}

	public Uri MoveOverSource
	{
		get
		{
			return (Uri)GetValue(MoveOverSourceProperty);
		}
		set
		{
			SetValue(MoveOverSourceProperty, value);
		}
	}

	public Uri DisableSource
	{
		get
		{
			return (Uri)GetValue(DisableSourceProperty);
		}
		set
		{
			SetValue(DisableSourceProperty, value);
		}
	}

	public PerSuperImageButton()
	{
		InitializeComponent();
	}
}
