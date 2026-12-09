using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Apps.UIHelper.Extern;
using FrontendUI.Design.Controls;
using FrontendUI.Design.Editors;
using FrontendUI.Design.Extensions;
using FrontendUI.Design.Tool;
using HandyControl.Interface;
using HnadyControl.CustomAttribute;
using ICSharpCode.WpfDesign.Extensions;

namespace FrontendUI.Design;

[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "AutoStrechA", DisplayNameA = "RunParam_AutoFill", SortNumberA = 0, IsShowProperty = false)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "Size", DisplayNameA = "Size", SortNumberA = 1, IsShowProperty = false)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "Margin", DisplayNameA = "Margin", SortNumberA = 2, IsShowProperty = false)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "CellAlign", DisplayNameA = "Lang_Align", SortNumberA = 3, IsShowProperty = false)]
public partial class StatusBar : BaseControl, IFrontendTabControlScrollMoveExtension, IComponentConnector
{
	public static readonly DependencyProperty BindingPathProperty = DependencyProperty.Register("BindingPath", typeof(string), typeof(StatusBar), new PropertyMetadata(null, OnBindingPathChanged));

	private bool isUpdatePath;

	private ItemsControl devicesState;

	private ScrollViewer HeaderView;

	[CustomEditor(typeof(DeviceStateEditor))]
	[ShowInPropertyGrid("", "Lang_SelectList", false, false, null, 99, 99, true)]
	public override string BindingPath
	{
		get
		{
			return (string)GetValue(BindingPathProperty);
		}
		set
		{
			base.BindingPath = value;
			SetValue(BindingPathProperty, value);
		}
	}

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

	public StatusBar()
	{
		InitializeComponent();
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
	}

	private static void OnBindingPathChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		StatusBar statusBar = d as StatusBar;
		if (!statusBar.isUpdatePath)
		{
			string text = e.OldValue as string;
			statusBar.UnLoad();
			string newValue = e.NewValue as string;
			statusBar.Load(newValue);
		}
	}

	private void Load(string newValue)
	{
		if (devicesState != null && newValue != null)
		{
			List<object> allDevices = GetAllDevices(newValue);
			List<StatusDeviceDecorator> list = (from p in allDevices.OfType<DeviceManagerHelper.DeviceDecorator>()
				select new StatusDeviceDecorator
				{
					IsDesignMode = IsDesignMode,
					Device = p
				}).ToList();
			devicesState.ItemsSource = list;
			isUpdatePath = true;
			BindingPath = GetPathBindingByDevices(list);
			isUpdatePath = false;
		}
	}

	public static string GetPathBindingByDevices(IEnumerable<StatusDeviceDecorator> ts)
	{
		return string.Join(";", ts.Select((StatusDeviceDecorator p) => p.Device.Path));
	}

	private void UnLoad()
	{
		if (devicesState == null || devicesState.ItemsSource == null)
		{
			return;
		}
		IEnumerable<StatusDeviceDecorator> enumerable = devicesState.ItemsSource.Cast<StatusDeviceDecorator>();
		foreach (StatusDeviceDecorator item in enumerable)
		{
			item.Release();
		}
	}

	private List<object> GetAllDevices(string paths)
	{
		return DeviceManagerHelper.GetRealDeviceByPathBinding(paths);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		devicesState = Template.FindName("devicesState", this) as ItemsControl;
		HeaderView = Template.FindName("HeaderView", this) as ScrollViewer;
		if (this.IsInDesignMode())
		{
			_ScrollViewerLoaded?.Invoke(this, HeaderView);
		}
		Load(BindingPath);
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		UnLoad();
	}

	private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (sender is ScrollViewer scrollViewer)
		{
			double num = Math.Abs(e.Delta / 2);
			double num2 = 0.0;
			num2 = ((e.Delta <= 0) ? Math.Min(scrollViewer.ScrollableWidth, scrollViewer.HorizontalOffset + num) : Math.Max(0.0, scrollViewer.HorizontalOffset - num));
			if (num2 != scrollViewer.HorizontalOffset)
			{
				scrollViewer.ScrollToHorizontalOffset(num2);
				e.Handled = true;
			}
		}
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.Property == DesignerProperties.IsInDesignModeProperty && (bool)e.NewValue)
		{
			HidePropertyLstA.Add(new FilterProperty("CellAlign", "", ""));
			HidePropertyLstA.Add(new FilterProperty("Font", "", ""));
			HidePropertyLstA.Add(new FilterProperty("FitSize", "", ""));
			HidePropertyLstA.Add(new FilterProperty("AutoStrechA", "", ""));
			HidePropertyLstA.Add(new FilterProperty("Size", "", ""));
			HidePropertyLstA.Add(new FilterProperty("Type", "", ""));
			SetValue(Extension.DisabledExtensionsProperty, string.Format("{0}", "TopLeftContainerDragHandle"));
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
