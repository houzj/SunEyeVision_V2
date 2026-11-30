using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using HikVision.Controls;

namespace GateWay.ParamTab;

public partial class ParamsTabControl : BaseWindow, IComponentConnector
{
	public static bool IsAlive;

	public bool ShowImage { get; set; }

	public ParamsTabControl()
	{
		InitializeComponent();
		Owner = Application.Current?.MainWindow;
	}

	protected override void OnLoaded()
	{
		base.OnLoaded();
		if (!IsAlive)
		{
			IsAlive = true;
		}
	}

	protected override void OnClosed(EventArgs e)
	{
	}

	private void BaseWindow_Loaded(object sender, RoutedEventArgs e)
	{
		if (ShowImage)
		{
			double value = 400.0;
			myGrid.ColumnDefinitions[0].Width = new GridLength(value, GridUnitType.Pixel);
			myGrid.ColumnDefinitions[1].Width = new GridLength(1.0, GridUnitType.Star);
		}
	}

	private void BaseWindow_Closing(object sender, CancelEventArgs e)
	{
	}

	private void Tab_Loaded(object sender, RoutedEventArgs e)
	{
		for (int i = 0; i < tab.Items.Count; i++)
		{
			if (tab.ItemContainerGenerator.ContainerFromIndex(i) is TabItem { Visibility: Visibility.Visible })
			{
				tab.SelectedIndex = i;
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
