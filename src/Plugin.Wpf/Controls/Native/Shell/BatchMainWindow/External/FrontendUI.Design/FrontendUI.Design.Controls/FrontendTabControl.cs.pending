using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using FrontendUI.Design.Extension;
using FrontendUI.Design.Extensions;
using FrontendUI.Design.Helper;
using ICSharpCode.WpfDesign.Extensions;

namespace FrontendUI.Design.Controls;

public class FrontendTabControl : TabControl, IFrontendTabControlScrollMoveExtension
{
	private TabControlAddPositionControl AddButton;

	private ScrollViewer HeaderView;

	public Control PositionControl => AddButton;

	internal event EventHandler<List<Control>> InnerControlLoaded;

	private event EventHandler<ScrollViewer> _ScrollViewerLoaded;

	event EventHandler<ScrollViewer> IFrontendTabControlScrollMoveExtension.ScrollViewerLoaded
	{
		add
		{
			_ScrollViewerLoaded += value;
		}
		remove
		{
			_ScrollViewerLoaded -= value;
		}
	}

	static FrontendTabControl()
	{
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(FrontendTabControl));
	}

	public FrontendTabControl()
	{
		SetValue(Extension.DisabledExtensionsProperty, string.Format("{0};{1};{2}", "ResizeThumbExtension", "TopLeftContainerDragHandle", "SelectedElementRectangleExtension"));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		AddButton = Template.FindName("AddButton", this) as TabControlAddPositionControl;
		HeaderView = Template.FindName("HeaderView", this) as ScrollViewer;
		if (this.IsInDesignMode())
		{
			InnerControlLoaded?.Invoke(this, new List<Control> { AddButton, HeaderView });
			_ScrollViewerLoaded?.Invoke(this, HeaderView);
		}
		else if (Items.Count <= 1)
		{
			HeaderView.Visibility = Visibility.Collapsed;
		}
	}
}
