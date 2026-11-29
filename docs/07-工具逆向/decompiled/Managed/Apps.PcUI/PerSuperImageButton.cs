using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace Apps.PcUI.Common;

public class PerSuperImageButton : Button, IComponentConnector
{
	public static readonly DependencyProperty NormalSourceProperty = DependencyProperty.Register("NormalSource", typeof(Uri), typeof(PerSuperImageButton), new PropertyMetadata(null));

	public static readonly DependencyProperty PressedSourceProperty = DependencyProperty.Register("PressedSource", typeof(Uri), typeof(PerSuperImageButton), new PropertyMetadata(null));

	public static readonly DependencyProperty MoveOverSourceProperty = DependencyProperty.Register("MoveOverSource", typeof(Uri), typeof(PerSuperImageButton), new PropertyMetadata(null));

	public static readonly DependencyProperty DisableSourceProperty = DependencyProperty.Register("DisableSource", typeof(Uri), typeof(PerSuperImageButton), new PropertyMetadata(null));

	private bool _contentLoaded;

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

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/Apps.PcUI;component/common/persuperimagebutton.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		_contentLoaded = true;
	}
}
