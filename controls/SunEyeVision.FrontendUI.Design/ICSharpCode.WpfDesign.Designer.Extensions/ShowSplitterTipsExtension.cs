using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using SunEyeVision.Localization;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.PropertyGrid.Controls;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Xaml;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.XamlDom;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

[ExtensionFor(typeof(SubRoot))]
public class ShowSplitterTipsExtension : PermanentAdornerProvider
{
	private Grid panel;

	private void DoInit()
	{
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Expected Obj, but got Unknown
		DesignItem extendedItem = ((DefaultExtension)this).ExtendedItem;
		if (((XamlDesignItem)((extendedItem is XamlDesignItem) ? extendedItem : null)).XamlObject.ParentObject.ElementType != typeof(FrontendTabItem))
		{
			return;
		}
		int count = ((ICollection<DesignItem>)((DefaultExtension)this).ExtendedItem.Properties["RowDefinitions"].CollectionElements).Count;
		int count2 = ((ICollection<DesignItem>)((DefaultExtension)this).ExtendedItem.Properties["ColumnDefinitions"].CollectionElements).Count;
		if (count <= 1 && count2 <= 1)
		{
			ICollection<DesignItem> gridCellDesignItems = ModelTools.GetGridCellDesignItems(((DefaultExtension)this).ExtendedItem, 0, 0);
			if (gridCellDesignItems.Count == 0)
			{
				TextBlock element = new TextBlock
				{
					HorizontalAlignment = HorizontalAlignment.Center,
					Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 150, 31)),
					FontSize = 12.0,
					Text = AppLocalizationService.GetLang("Lang_Layout_Area")
				};
				TextBlock element2 = new TextBlock
				{
					HorizontalAlignment = HorizontalAlignment.Center,
					Foreground = new SolidColorBrush(Color.FromRgb(216, 216, 216)),
					FontSize = 10.0,
					Text = AppLocalizationService.GetLang("Lang_Select_Layout"),
					Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
				};
				StackPanel stackPanel = new StackPanel
				{
					VerticalAlignment = VerticalAlignment.Center,
					HorizontalAlignment = HorizontalAlignment.Center
				};
				stackPanel.Children.Add(element);
				stackPanel.Children.Add(element2);
				Border element3 = new Border
				{
					Background = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 206, 48))
					{
						Opacity = 0.05
					},
					BorderThickness = new Thickness(2.0),
					BorderBrush = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 210, 0))
					{
						Opacity = 0.6
					}
				};
				panel = new Grid();
				panel.Children.Add(element3);
				panel.Children.Add(stackPanel);
				RelativePlacement val = new RelativePlacement(HorizontalAlignment.Stretch, VerticalAlignment.Stretch);
				base.AddAdornersToTop((AdornerPlacement)(object)val, new UIElement[1] { panel });
				panel.PreviewMouseDown += ShowSplitterTipsExtension_MouseDown;
				panel.DragEnter += Panel_DragEnter;
			}
		}
	}

	protected override void OnInitialized()
	{
		DesignItem extendedItem = ((DefaultExtension)this).ExtendedItem;
		if (((XamlDesignItem)((extendedItem is XamlDesignItem) ? extendedItem : null)).XamlObject.ParentObject == null)
		{
			DesignItem extendedItem2 = ((DefaultExtension)this).ExtendedItem;
			((XamlPropertyValue)((XamlDesignItem)((extendedItem2 is XamlDesignItem) ? extendedItem2 : null)).XamlObject).ParentPropertyChanged += XamlObject_ParentPropertyChanged;
		}
		else
		{
			DoInit();
			base.OnInitialized();
		}
	}

	private void XamlObject_ParentPropertyChanged(object sender, EventArgs e)
	{
		DesignItem extendedItem = ((DefaultExtension)this).ExtendedItem;
		if (((XamlDesignItem)((extendedItem is XamlDesignItem) ? extendedItem : null)).XamlObject.ParentObject != null)
		{
			DoInit();
		}
	}

	private void Panel_DragEnter(object sender, DragEventArgs e)
	{
		ShowSplitterTipsExtension_MouseDown(sender, e);
	}

	private void ShowSplitterTipsExtension_MouseDown(object sender, RoutedEventArgs e)
	{
		(sender as Grid).Drop -= Panel_DragEnter;
		(sender as Grid).PreviewMouseDown -= ShowSplitterTipsExtension_MouseDown;
		panel = null;
		base.OnRemove();
		((DefaultExtension)this).ExtendedItem.Context.Services.Selection.SetSelectedComponents((ICollection<DesignItem>)new List<DesignItem> { ((DefaultExtension)this).ExtendedItem }, (SelectionTypes)2);
		if (e.RoutedEvent != DragDrop.DragEnterEvent)
		{
			SunEyeVision.PropertyGrid.Controls.PropertyGrid source = ((DefaultExtension)this).ExtendedItem.Services.GetService(typeof(SunEyeVision.PropertyGrid.Controls.PropertyGrid)) as SunEyeVision.PropertyGrid.Controls.PropertyGrid;
			TabControl parent = source.GetParent<TabControl>();
			if (parent != null)
			{
				parent.SelectedIndex = 0;
			}
			MouseButtonEventArgs e2 = e as MouseButtonEventArgs;
			MouseButtonEventArgs e3 = new MouseButtonEventArgs(e2.MouseDevice, e2.Timestamp, e2.ChangedButton);
			e3.RoutedEvent = Mouse.MouseDownEvent;
			((IInputElement)((DefaultExtension)this).ExtendedItem.Services.DesignPanel).RaiseEvent((RoutedEventArgs)e3);
		}
	}
}
