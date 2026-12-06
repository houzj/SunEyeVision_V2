using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SunEyeVision.Frontend.Controls;

public partial class ParamsTabControlPanal : UserControl, IComponentConnector
{
	private int _nShowTabItemIndex = -1;

	public ParamsTabControlPanal()
	{
		InitializeComponent();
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

	public void SelectTabItem(int nIndex)
	{
		if (nIndex >= 0 && nIndex < tab.Items.Count)
		{
			tab.SelectedIndex = nIndex;
		}
	}

	public void ShowTabItem(int nIndex)
	{
		SelectTabItem(nIndex);
		if (tab.ActualHeight == 0.0)
		{
			_nShowTabItemIndex = nIndex;
			tab.Loaded += tab_Loaded;
			return;
		}
		for (int i = 0; i < tab.Items.Count; i++)
		{
			if (tab.ItemContainerGenerator.ContainerFromIndex(i) is FrameworkElement frameworkElement)
			{
				if (i != nIndex)
				{
					frameworkElement.Visibility = Visibility.Collapsed;
				}
				else
				{
					frameworkElement.Visibility = Visibility.Visible;
				}
			}
		}
	}

	private void tab_Loaded(object sender, RoutedEventArgs e)
	{
		tab.Loaded -= tab_Loaded;
		if (_nShowTabItemIndex == -1)
		{
			return;
		}
		for (int i = 0; i < tab.Items.Count; i++)
		{
			if (tab.ItemContainerGenerator.ContainerFromIndex(i) is FrameworkElement frameworkElement)
			{
				if (i != _nShowTabItemIndex)
				{
					frameworkElement.Visibility = Visibility.Collapsed;
				}
				else
				{
					frameworkElement.Visibility = Visibility.Visible;
				}
			}
		}
		tab.SelectedIndex = _nShowTabItemIndex;
	}

}
