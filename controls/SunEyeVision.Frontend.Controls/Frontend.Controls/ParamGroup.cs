using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SunEyeVision.Localization;

namespace SunEyeVision.Frontend.Controls;

public class ParamGroup : ListBox
{
	public static readonly DependencyProperty ViewsProperty = DependencyProperty.Register("Views", typeof(ObservableCollection<object>), typeof(ParamGroup), new UIPropertyMetadata(null, OnDataGridColumnsPropertyChanged));

	public ObservableCollection<object> Views
	{
		get
		{
			return (ObservableCollection<object>)GetValue(ViewsProperty);
		}
		set
		{
			SetValue(ViewsProperty, value);
		}
	}

	private static void OnDataGridColumnsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		try
		{
			ParamGroup paramGroup = d as ParamGroup;
			ObservableCollection<object> observableCollection = (ObservableCollection<object>)e.NewValue;
			if (observableCollection != null)
			{
				paramGroup.SetTemple(observableCollection);
			}
		}
		catch (Exception ex)
		{
			FwMessageBox.Show(ex.Message, MessageButtons.Normal, MessageIcons.Error);
		}
	}

	private void SetTemple(ObservableCollection<object> list)
	{
		BooleanToVisibilityConverter converter = new BooleanToVisibilityConverter();
		UserTempConverter userTempConverter = new UserTempConverter();
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Grid));
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(ColumnDefinition));
		FrameworkElementFactory frameworkElementFactory3 = new FrameworkElementFactory(typeof(ColumnDefinition));
		frameworkElementFactory2.SetValue(ColumnDefinition.WidthProperty, new GridLength(110.0, GridUnitType.Pixel));
		frameworkElementFactory3.SetValue(ColumnDefinition.WidthProperty, new GridLength(1.0, GridUnitType.Star));
		frameworkElementFactory.AppendChild(frameworkElementFactory2);
		frameworkElementFactory.AppendChild(frameworkElementFactory3);
		for (int i = 0; i < list.Count; i++)
		{
			dynamic val = list[i];
			FrameworkElementFactory frameworkElementFactory4 = new FrameworkElementFactory(typeof(RowDefinition));
			frameworkElementFactory4.SetValue(RowDefinition.HeightProperty, new GridLength(1.0, GridUnitType.Auto));
			frameworkElementFactory.AppendChild(frameworkElementFactory4);
			if (val.DisplayType != "Table" && val.DisplayType != "NineBox")
			{
				FrameworkElementFactory frameworkElementFactory5 = new FrameworkElementFactory(typeof(TextBlock));
				frameworkElementFactory5.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
				frameworkElementFactory5.SetValue(TextBlock.TextProperty, AppLocalizationService.GetLang(val.DisplayNameA));
				frameworkElementFactory5.SetValue(FrameworkElement.ToolTipProperty, AppLocalizationService.GetLang(val.DescriptionA));
				frameworkElementFactory5.SetValue(Grid.ColumnProperty, 0);
				frameworkElementFactory5.SetValue(Grid.RowProperty, i);
				if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
				{
					DependencyProperty visibilityProperty = UIElement.VisibilityProperty;
					Binding binding = new Binding(val.VisibilityA);
					binding.Converter = converter;
					frameworkElementFactory5.SetBinding(visibilityProperty, binding);
				}
				frameworkElementFactory.AppendChild(frameworkElementFactory5);
			}
			object obj = val.DisplayType;
			object obj2 = obj;
			if (obj2 != null && obj2 is string text)
			{
				switch (text)
				{
				case "Table":
				{
					FrameworkElementFactory frameworkElementFactory8 = new FrameworkElementFactory(typeof(StackPanel));
					if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
					{
						DependencyProperty visibilityProperty3 = UIElement.VisibilityProperty;
						Binding binding3 = new Binding(val.VisibilityA);
						binding3.Converter = converter;
						frameworkElementFactory8.SetBinding(visibilityProperty3, binding3);
					}
					frameworkElementFactory8.SetValue(FrameworkElement.MarginProperty, new Thickness(0.0, 3.0, 0.0, 3.0));
					FrameworkElementFactory frameworkElementFactory9 = new FrameworkElementFactory(typeof(DataGridControl));
					frameworkElementFactory9.SetValue(FrameworkElement.StyleProperty, (Style)userTempConverter.ResourceDictionary["dataGridStyle"]);
					frameworkElementFactory9.SetValue(DataGrid.ColumnHeaderStyleProperty, (Style)userTempConverter.ResourceDictionary["dataGridColumnHeaderStyle"]);
					frameworkElementFactory9.SetValue(DataGrid.RowStyleProperty, (Style)userTempConverter.ResourceDictionary["dataGridRowStyle"]);
					frameworkElementFactory9.SetValue(DataGrid.CellStyleProperty, (Style)userTempConverter.ResourceDictionary["dataGridCellStyle"]);
					frameworkElementFactory9.SetValue(FrameworkElement.MarginProperty, new Thickness(0.0, 0.0, 0.0, 3.0));
					frameworkElementFactory9.SetValue(DataGridControl.IsDelEnableProperty, (bool)val.IsAddDelEnableA);
					frameworkElementFactory9.SetValue(DataGridControl.ViewsProperty, val.ColumnsA);
					frameworkElementFactory9.SetBinding(ItemsControl.ItemsSourceProperty, new Binding(val.DataNameA));
					FrameworkElementFactory frameworkElementFactory10 = new FrameworkElementFactory(typeof(FWButton));
					frameworkElementFactory10.SetBinding(ButtonBase.CommandProperty, new Binding(val.CommandNameA));
					frameworkElementFactory10.SetValue(UIElement.VisibilityProperty, (!(bool)val.IsAddDelEnableA) ? Visibility.Collapsed : Visibility.Visible);
					frameworkElementFactory10.SetValue(FrameworkElement.StyleProperty, (Style)userTempConverter.ResourceDictionary["FW_SquarePlusIcon_Button_Style"]);
					frameworkElementFactory10.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left);
					frameworkElementFactory10.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
					frameworkElementFactory10.SetValue(FrameworkElement.WidthProperty, 40);
					frameworkElementFactory8.AppendChild(frameworkElementFactory9);
					frameworkElementFactory8.AppendChild(frameworkElementFactory10);
					frameworkElementFactory8.SetValue(Grid.ColumnProperty, 0);
					frameworkElementFactory8.SetValue(Grid.ColumnSpanProperty, 2);
					frameworkElementFactory8.SetValue(Grid.RowProperty, i);
					frameworkElementFactory.AppendChild(frameworkElementFactory8);
					continue;
				}
				case "NineBox":
				{
					FrameworkElementFactory frameworkElementFactory29 = new FrameworkElementFactory(typeof(ListBox));
					if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
					{
						DependencyProperty visibilityProperty12 = UIElement.VisibilityProperty;
						Binding binding20 = new Binding(val.VisibilityA);
						binding20.Converter = converter;
						frameworkElementFactory29.SetBinding(visibilityProperty12, binding20);
					}
					frameworkElementFactory29.SetValue(ItemsControl.ItemContainerStyleProperty, (Style)userTempConverter.ResourceDictionary["NineBoxStyle"]);
					frameworkElementFactory29.SetValue(ItemsControl.ItemsPanelProperty, (ItemsPanelTemplate)userTempConverter.ResourceDictionary["NineBoxItemsPanelStyle"]);
					frameworkElementFactory29.SetValue(FrameworkElement.MarginProperty, new Thickness(0.0, 3.0, 0.0, 3.0));
					frameworkElementFactory29.SetValue(Control.BackgroundProperty, Brushes.Transparent);
					frameworkElementFactory29.SetValue(Control.BorderThicknessProperty, new Thickness(1.0));
					frameworkElementFactory29.SetValue(ScrollViewer.HorizontalScrollBarVisibilityProperty, ScrollBarVisibility.Disabled);
					frameworkElementFactory29.SetBinding(ItemsControl.ItemsSourceProperty, new Binding(val.NameA));
					frameworkElementFactory29.SetValue(ItemsControlExtension.DataSourceProperty, val);
					frameworkElementFactory29.SetValue(Grid.ColumnProperty, 0);
					frameworkElementFactory29.SetValue(Grid.ColumnSpanProperty, 2);
					frameworkElementFactory29.SetValue(Grid.RowProperty, i);
					frameworkElementFactory.AppendChild(frameworkElementFactory29);
					continue;
				}
				case "OpenFileDialog":
				{
					FrameworkElementFactory frameworkElementFactory22 = new FrameworkElementFactory(typeof(Grid));
					if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
					{
						DependencyProperty visibilityProperty10 = UIElement.VisibilityProperty;
						Binding binding16 = new Binding(val.VisibilityA);
						binding16.Converter = converter;
						frameworkElementFactory22.SetBinding(visibilityProperty10, binding16);
					}
					FrameworkElementFactory frameworkElementFactory23 = new FrameworkElementFactory(typeof(ColumnDefinition));
					FrameworkElementFactory frameworkElementFactory24 = new FrameworkElementFactory(typeof(ColumnDefinition));
					frameworkElementFactory23.SetValue(ColumnDefinition.WidthProperty, new GridLength(1.0, GridUnitType.Star));
					frameworkElementFactory24.SetValue(ColumnDefinition.WidthProperty, new GridLength(1.0, GridUnitType.Auto));
					frameworkElementFactory22.AppendChild(frameworkElementFactory23);
					frameworkElementFactory22.AppendChild(frameworkElementFactory24);
					FrameworkElementFactory frameworkElementFactory25 = new FrameworkElementFactory(typeof(TextBox));
					frameworkElementFactory25.SetValue(Control.ForegroundProperty, new SolidColorBrush((Color)ColorConverter.ConvertFromString("#808080")));
					frameworkElementFactory25.SetValue(Control.BackgroundProperty, Brushes.Transparent);
					frameworkElementFactory25.SetValue(Control.FontSizeProperty, 14.0);
					frameworkElementFactory25.SetValue(Control.BorderThicknessProperty, new Thickness(0.0));
					frameworkElementFactory25.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
					frameworkElementFactory25.SetValue(TextBoxBase.IsReadOnlyProperty, val.IsReadOnlyFlagA);
					DependencyProperty textProperty2 = TextBox.TextProperty;
					Binding binding17 = new Binding(val.NameA);
					binding17.Mode = BindingMode.TwoWay;
					binding17.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
					binding17.Converter = new ValueChangedConverter();
					binding17.ConverterParameter = new
					{
						ParentDataSource = Tag,
						DataSource = (object)val
					};
					frameworkElementFactory25.SetBinding(textProperty2, binding17);
					frameworkElementFactory25.SetBinding(FrameworkElement.ToolTipProperty, new Binding(val.NameA));
					frameworkElementFactory25.SetValue(Grid.ColumnProperty, 0);
					FrameworkElementFactory frameworkElementFactory26 = new FrameworkElementFactory(typeof(FWButton));
					frameworkElementFactory26.SetValue(FrameworkElement.StyleProperty, (Style)userTempConverter.ResourceDictionary["FW_OpenUpFolder_Button_Style"]);
					frameworkElementFactory26.SetValue(FrameworkElement.MarginProperty, new Thickness(0.0, -1.0, 0.0, 1.0));
					frameworkElementFactory26.SetBinding(ButtonBase.CommandProperty, new Binding(val.CommandNameA));
					frameworkElementFactory26.SetValue(Grid.ColumnProperty, 1);
					FrameworkElementFactory frameworkElementFactory27 = new FrameworkElementFactory(typeof(Border));
					frameworkElementFactory27.SetValue(Border.BorderThicknessProperty, new Thickness(1.0));
					frameworkElementFactory27.SetValue(Border.BorderBrushProperty, new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CCCCCD")));
					frameworkElementFactory27.SetValue(Border.CornerRadiusProperty, new CornerRadius(4.0));
					frameworkElementFactory27.SetValue(Grid.ColumnProperty, 0);
					frameworkElementFactory27.SetValue(Grid.ColumnSpanProperty, 2);
					frameworkElementFactory22.AppendChild(frameworkElementFactory25);
					frameworkElementFactory22.AppendChild(frameworkElementFactory26);
					frameworkElementFactory22.AppendChild(frameworkElementFactory27);
					frameworkElementFactory22.SetValue(Grid.ColumnProperty, 1);
					frameworkElementFactory22.SetValue(Grid.RowProperty, i);
					frameworkElementFactory.AppendChild(frameworkElementFactory22);
					continue;
				}
				case "Enumeration":
				{
					FrameworkElementFactory frameworkElementFactory19 = new FrameworkElementFactory(typeof(ComboBox));
					if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
					{
						DependencyProperty visibilityProperty8 = UIElement.VisibilityProperty;
						Binding binding12 = new Binding(val.VisibilityA);
						binding12.Converter = converter;
						frameworkElementFactory19.SetBinding(visibilityProperty8, binding12);
					}
					frameworkElementFactory19.SetValue(FrameworkElement.MarginProperty, new Thickness(0.0, 0.0, 0.0, 3.0));
					frameworkElementFactory19.SetValue(ItemsControl.DisplayMemberPathProperty, "DisplayNameALang");
					frameworkElementFactory19.SetValue(Selector.SelectedValuePathProperty, "ValueA");
					DependencyProperty selectedValueProperty2 = Selector.SelectedValueProperty;
					Binding binding13 = new Binding(val.NameA);
					binding13.Mode = BindingMode.TwoWay;
					binding13.Converter = new ValueChangedConverter();
					binding13.ConverterParameter = new
					{
						ParentDataSource = Tag,
						DataSource = (object)val
					};
					frameworkElementFactory19.SetBinding(selectedValueProperty2, binding13);
					frameworkElementFactory19.SetBinding(ItemsControl.ItemsSourceProperty, new Binding("EnumEntrysA")
					{
						Source = val
					});
					frameworkElementFactory19.SetBinding(FrameworkElement.ToolTipProperty, new Binding("Text")
					{
						RelativeSource = RelativeSource.Self
					});
					frameworkElementFactory19.SetValue(FrameworkElement.StyleProperty, (Style)userTempConverter.ResourceDictionary["ListViewComboBoxStyle"]);
					frameworkElementFactory19.SetValue(Grid.ColumnProperty, 1);
					frameworkElementFactory19.SetValue(Grid.RowProperty, i);
					frameworkElementFactory19.SetValue(FrameworkElement.MarginProperty, new Thickness(0.0, 4.0, 0.0, 1.0));
					frameworkElementFactory.AppendChild(frameworkElementFactory19);
					continue;
				}
				case "EnumerationWithSelfEnumEntrycs":
				{
					FrameworkElementFactory frameworkElementFactory39 = new FrameworkElementFactory(typeof(ComboBox));
					if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
					{
						DependencyProperty visibilityProperty18 = UIElement.VisibilityProperty;
						Binding binding33 = new Binding(val.VisibilityA);
						binding33.Converter = converter;
						frameworkElementFactory39.SetBinding(visibilityProperty18, binding33);
					}
					frameworkElementFactory39.SetValue(FrameworkElement.MarginProperty, new Thickness(0.0, 0.0, 0.0, 3.0));
					frameworkElementFactory39.SetValue(ItemsControl.DisplayMemberPathProperty, "DisplayNameALang");
					frameworkElementFactory39.SetValue(Selector.SelectedValuePathProperty, "ValueA");
					DependencyProperty selectedValueProperty4 = Selector.SelectedValueProperty;
					Binding binding34 = new Binding(val.NameA);
					binding34.Mode = BindingMode.TwoWay;
					binding34.Converter = new ValueChangedConverter();
					binding34.ConverterParameter = new
					{
						ParentDataSource = Tag,
						DataSource = (object)val
					};
					frameworkElementFactory39.SetBinding(selectedValueProperty4, binding34);
					frameworkElementFactory39.SetBinding(ItemsControl.ItemsSourceProperty, new Binding(val.EnumEntrysName));
					frameworkElementFactory39.SetBinding(FrameworkElement.ToolTipProperty, new Binding("Text")
					{
						RelativeSource = RelativeSource.Self
					});
					frameworkElementFactory39.SetValue(FrameworkElement.StyleProperty, (Style)userTempConverter.ResourceDictionary["ListViewComboBoxStyle"]);
					frameworkElementFactory39.SetValue(Grid.ColumnProperty, 1);
					frameworkElementFactory39.SetValue(Grid.RowProperty, i);
					frameworkElementFactory39.SetValue(FrameworkElement.MarginProperty, new Thickness(0.0, 4.0, 0.0, 1.0));
					frameworkElementFactory.AppendChild(frameworkElementFactory39);
					continue;
				}
				case "EnumerationNew":
				{
					FrameworkElementFactory frameworkElementFactory11 = new FrameworkElementFactory(typeof(Grid));
					if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
					{
						DependencyProperty visibilityProperty4 = UIElement.VisibilityProperty;
						Binding binding4 = new Binding(val.VisibilityA);
						binding4.Converter = converter;
						frameworkElementFactory11.SetBinding(visibilityProperty4, binding4);
					}
					FrameworkElementFactory frameworkElementFactory12 = new FrameworkElementFactory(typeof(ColumnDefinition));
					FrameworkElementFactory frameworkElementFactory13 = new FrameworkElementFactory(typeof(ColumnDefinition));
					frameworkElementFactory12.SetValue(ColumnDefinition.WidthProperty, new GridLength(1.0, GridUnitType.Star));
					frameworkElementFactory13.SetValue(ColumnDefinition.WidthProperty, new GridLength(1.0, GridUnitType.Auto));
					frameworkElementFactory11.AppendChild(frameworkElementFactory12);
					frameworkElementFactory11.AppendChild(frameworkElementFactory13);
					FrameworkElementFactory frameworkElementFactory14 = new FrameworkElementFactory(typeof(ComboBox));
					frameworkElementFactory14.SetValue(FrameworkElement.MarginProperty, new Thickness(0.0, 2.0, 0.0, 3.0));
					frameworkElementFactory14.SetValue(ItemsControl.DisplayMemberPathProperty, "DisplayNameALang");
					frameworkElementFactory14.SetValue(Selector.SelectedValuePathProperty, "ValueA");
					DependencyProperty selectedValueProperty = Selector.SelectedValueProperty;
					Binding binding5 = new Binding(val.NameA);
					binding5.Mode = BindingMode.TwoWay;
					binding5.Converter = new ValueChangedConverter();
					binding5.ConverterParameter = new
					{
						ParentDataSource = Tag,
						DataSource = (object)val
					};
					frameworkElementFactory14.SetBinding(selectedValueProperty, binding5);
					frameworkElementFactory14.SetBinding(ItemsControl.ItemsSourceProperty, new Binding("EnumEntrysA")
					{
						Source = val
					});
					frameworkElementFactory14.SetBinding(FrameworkElement.ToolTipProperty, new Binding("Text")
					{
						RelativeSource = RelativeSource.Self
					});
					frameworkElementFactory14.SetValue(FrameworkElement.StyleProperty, (Style)userTempConverter.ResourceDictionary["ListViewComboBoxStyle"]);
					frameworkElementFactory14.SetValue(Grid.ColumnProperty, 0);
					FrameworkElementFactory frameworkElementFactory15 = new FrameworkElementFactory(typeof(FWButton));
					frameworkElementFactory15.SetValue(FrameworkElement.StyleProperty, (Style)userTempConverter.ResourceDictionary["FW_CalibInfoPopup_Button_Style"]);
					DependencyProperty toolTipProperty = FrameworkElement.ToolTipProperty;
					Binding binding6 = new Binding(val.ButttonDescriptioA);
					binding6.Mode = BindingMode.TwoWay;
					frameworkElementFactory15.SetBinding(toolTipProperty, binding6);
					frameworkElementFactory15.SetValue(FrameworkElement.MarginProperty, new Thickness(2.0, 2.0, 0.0, 3.0));
					frameworkElementFactory15.SetBinding(ButtonBase.CommandProperty, new Binding(val.CommandNameA));
					frameworkElementFactory15.SetValue(Grid.ColumnProperty, 1);
					frameworkElementFactory11.AppendChild(frameworkElementFactory14);
					frameworkElementFactory11.AppendChild(frameworkElementFactory15);
					frameworkElementFactory11.SetValue(Grid.ColumnProperty, 1);
					frameworkElementFactory11.SetValue(Grid.RowProperty, i);
					frameworkElementFactory.AppendChild(frameworkElementFactory11);
					continue;
				}
				case "EnumerationStr":
				{
					FrameworkElementFactory frameworkElementFactory28 = new FrameworkElementFactory(typeof(ComboBox));
					if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
					{
						DependencyProperty visibilityProperty11 = UIElement.VisibilityProperty;
						Binding binding18 = new Binding(val.VisibilityA);
						binding18.Converter = converter;
						frameworkElementFactory28.SetBinding(visibilityProperty11, binding18);
					}
					frameworkElementFactory28.SetValue(FrameworkElement.MarginProperty, new Thickness(0.0, 0.0, 0.0, 3.0));
					frameworkElementFactory28.SetValue(ItemsControl.DisplayMemberPathProperty, "DisplayNameALang");
					frameworkElementFactory28.SetValue(Selector.SelectedValuePathProperty, "ValueA");
					DependencyProperty selectedValueProperty3 = Selector.SelectedValueProperty;
					Binding binding19 = new Binding(val.NameA);
					binding19.Mode = BindingMode.TwoWay;
					binding19.Converter = new ValueChangedConverter();
					binding19.ConverterParameter = new
					{
						ParentDataSource = Tag,
						DataSource = (object)val
					};
					frameworkElementFactory28.SetBinding(selectedValueProperty3, binding19);
					frameworkElementFactory28.SetBinding(ItemsControl.ItemsSourceProperty, new Binding("EnumEntrysA")
					{
						Source = val
					});
					frameworkElementFactory28.SetBinding(FrameworkElement.ToolTipProperty, new Binding("Text")
					{
						RelativeSource = RelativeSource.Self
					});
					frameworkElementFactory28.SetValue(FrameworkElement.StyleProperty, (Style)userTempConverter.ResourceDictionary["ListViewComboBoxStyle"]);
					frameworkElementFactory28.SetValue(Grid.ColumnProperty, 1);
					frameworkElementFactory28.SetValue(Grid.RowProperty, i);
					frameworkElementFactory28.SetValue(FrameworkElement.MarginProperty, new Thickness(0.0, 4.0, 0.0, 1.0));
					frameworkElementFactory.AppendChild(frameworkElementFactory28);
					continue;
				}
				case "String":
				{
					FrameworkElementFactory frameworkElementFactory20 = new FrameworkElementFactory(typeof(FwTextBox));
					frameworkElementFactory20.SetValue(FrameworkElement.StyleProperty, (Style)userTempConverter.ResourceDictionary["TextBox1"]);
					frameworkElementFactory20.SetValue(Control.ForegroundProperty, new SolidColorBrush((Color)ColorConverter.ConvertFromString("#777777")));
					frameworkElementFactory20.SetValue(Control.BackgroundProperty, new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fcfcfc")));
					frameworkElementFactory20.SetValue(Control.FontSizeProperty, 14.0);
					frameworkElementFactory20.SetValue(Control.BorderBrushProperty, null);
					frameworkElementFactory20.SetValue(TextBox.TextWrappingProperty, TextWrapping.Wrap);
					frameworkElementFactory20.SetValue(Control.VerticalContentAlignmentProperty, VerticalAlignment.Center);
					frameworkElementFactory20.SetValue(FrameworkElement.HeightProperty, 28.0);
					DependencyProperty textProperty = TextBox.TextProperty;
					Binding binding14 = new Binding(val.NameA);
					binding14.Mode = BindingMode.TwoWay;
					binding14.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
					binding14.Converter = new ValueChangedConverter();
					binding14.ConverterParameter = new
					{
						ParentDataSource = Tag,
						DataSource = (object)val
					};
					frameworkElementFactory20.SetBinding(textProperty, binding14);
					FrameworkElementFactory frameworkElementFactory21 = new FrameworkElementFactory(typeof(Border));
					if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
					{
						DependencyProperty visibilityProperty9 = UIElement.VisibilityProperty;
						Binding binding15 = new Binding(val.VisibilityA);
						binding15.Converter = converter;
						frameworkElementFactory21.SetBinding(visibilityProperty9, binding15);
					}
					frameworkElementFactory21.SetValue(Border.BorderThicknessProperty, new Thickness(1.0));
					frameworkElementFactory21.SetValue(FrameworkElement.MarginProperty, new Thickness(0.0, 4.0, 0.0, 1.0));
					frameworkElementFactory21.SetValue(Border.BorderBrushProperty, Brushes.DarkGray);
					frameworkElementFactory21.SetValue(Border.CornerRadiusProperty, new CornerRadius(2.0));
					frameworkElementFactory21.SetValue(Grid.ColumnProperty, 1);
					frameworkElementFactory21.SetValue(Grid.RowProperty, i);
					frameworkElementFactory21.AppendChild(frameworkElementFactory20);
					frameworkElementFactory.AppendChild(frameworkElementFactory21);
					continue;
				}
				case "ShowString":
				{
					FrameworkElementFactory frameworkElementFactory37 = new FrameworkElementFactory(typeof(TextBlock));
					frameworkElementFactory37.SetValue(TextBlock.ForegroundProperty, new SolidColorBrush((Color)ColorConverter.ConvertFromString("#777777")));
					frameworkElementFactory37.SetValue(TextBlock.FontSizeProperty, 14.0);
					frameworkElementFactory37.SetValue(TextBlock.TextWrappingProperty, TextWrapping.NoWrap);
					DependencyProperty toolTipProperty2 = FrameworkElement.ToolTipProperty;
					Binding binding30 = new Binding(val.NameA);
					binding30.Mode = BindingMode.OneWay;
					frameworkElementFactory37.SetBinding(toolTipProperty2, binding30);
					frameworkElementFactory37.SetValue(TextBlock.TextTrimmingProperty, TextTrimming.CharacterEllipsis);
					DependencyProperty textProperty3 = TextBlock.TextProperty;
					Binding binding31 = new Binding(val.NameA);
					binding31.Mode = BindingMode.OneWay;
					frameworkElementFactory37.SetBinding(textProperty3, binding31);
					frameworkElementFactory37.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
					FrameworkElementFactory frameworkElementFactory38 = new FrameworkElementFactory(typeof(Border));
					if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
					{
						DependencyProperty visibilityProperty17 = UIElement.VisibilityProperty;
						Binding binding32 = new Binding(val.VisibilityA);
						binding32.Converter = converter;
						frameworkElementFactory38.SetBinding(visibilityProperty17, binding32);
					}
					frameworkElementFactory38.SetValue(Border.BorderThicknessProperty, new Thickness(1.0));
					frameworkElementFactory38.SetValue(FrameworkElement.HeightProperty, 28.0);
					frameworkElementFactory38.SetValue(FrameworkElement.MarginProperty, new Thickness(0.0, 4.0, 0.0, 4.0));
					frameworkElementFactory38.SetValue(Border.BorderBrushProperty, Brushes.Transparent);
					frameworkElementFactory38.SetValue(Border.CornerRadiusProperty, new CornerRadius(2.0));
					frameworkElementFactory38.SetValue(Grid.ColumnProperty, 1);
					frameworkElementFactory38.SetValue(Grid.RowProperty, i);
					frameworkElementFactory38.AppendChild(frameworkElementFactory37);
					frameworkElementFactory.AppendChild(frameworkElementFactory38);
					continue;
				}
				case "Integer":
				{
					FrameworkElementFactory frameworkElementFactory32 = new FrameworkElementFactory(typeof(SliderArrange));
					if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
					{
						DependencyProperty visibilityProperty15 = UIElement.VisibilityProperty;
						Binding binding27 = new Binding(val.VisibilityA);
						binding27.Converter = converter;
						frameworkElementFactory32.SetBinding(visibilityProperty15, binding27);
					}
					frameworkElementFactory32.SetValue(SliderArrangeBase.SliderTickFrequencyProperty, (double)val.IncValueA);
					frameworkElementFactory32.SetValue(SliderArrangeBase.MinimumProperty, (double)val.MinValueA);
					frameworkElementFactory32.SetValue(SliderArrangeBase.MaximumProperty, (double)val.MaxValueA);
					DependencyProperty startValueProperty4 = SliderArrangeBase.StartValueProperty;
					Binding binding28 = new Binding(val.NameA);
					binding28.Mode = BindingMode.TwoWay;
					binding28.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
					binding28.Converter = new ValueChangedConverter();
					binding28.ConverterParameter = new
					{
						ParentDataSource = Tag,
						DataSource = (object)val
					};
					frameworkElementFactory32.SetBinding(startValueProperty4, binding28);
					frameworkElementFactory32.SetValue(Grid.ColumnProperty, 1);
					frameworkElementFactory32.SetValue(Grid.RowProperty, i);
					frameworkElementFactory.AppendChild(frameworkElementFactory32);
					continue;
				}
				case "Boolean":
				{
					FrameworkElementFactory frameworkElementFactory18 = new FrameworkElementFactory(typeof(FWToggleButton));
					if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
					{
						DependencyProperty visibilityProperty7 = UIElement.VisibilityProperty;
						Binding binding10 = new Binding(val.VisibilityA);
						binding10.Converter = converter;
						frameworkElementFactory18.SetBinding(visibilityProperty7, binding10);
					}
					frameworkElementFactory18.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left);
					frameworkElementFactory18.SetValue(FrameworkElement.StyleProperty, (Style)userTempConverter.ResourceDictionary["FW_SwitchOffOnLightGray_ToggleButton_Style"]);
					DependencyProperty isCheckedProperty = ToggleButton.IsCheckedProperty;
					Binding binding11 = new Binding(val.NameA);
					binding11.Mode = BindingMode.TwoWay;
					binding11.Converter = new ValueChangedConverter();
					binding11.ConverterParameter = new
					{
						ParentDataSource = Tag,
						DataSource = (object)val
					};
					frameworkElementFactory18.SetBinding(isCheckedProperty, binding11);
					frameworkElementFactory18.SetValue(Grid.ColumnProperty, 1);
					frameworkElementFactory18.SetValue(Grid.RowProperty, i);
					frameworkElementFactory.AppendChild(frameworkElementFactory18);
					continue;
				}
				case "Float":
				{
					FrameworkElementFactory frameworkElementFactory16 = new FrameworkElementFactory(typeof(SliderArrangeFloat));
					if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
					{
						DependencyProperty visibilityProperty5 = UIElement.VisibilityProperty;
						Binding binding7 = new Binding(val.VisibilityA);
						binding7.Converter = converter;
						frameworkElementFactory16.SetBinding(visibilityProperty5, binding7);
					}
					frameworkElementFactory16.SetValue(SliderArrangeBase.SliderTickFrequencyProperty, val.IncValueA);
					frameworkElementFactory16.SetValue(SliderArrangeBase.MinimumProperty, val.MinValueA);
					frameworkElementFactory16.SetValue(SliderArrangeBase.MaximumProperty, val.MaxValueA);
					frameworkElementFactory16.SetValue(SliderArrangeFloat.DecimalDigitsProperty, (int)val.DecimalDigitsA);
					DependencyProperty startValueProperty = SliderArrangeBase.StartValueProperty;
					Binding binding8 = new Binding(val.NameA);
					binding8.Mode = BindingMode.TwoWay;
					binding8.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
					binding8.Converter = new ValueChangedConverter();
					binding8.ConverterParameter = new
					{
						ParentDataSource = Tag,
						DataSource = (object)val
					};
					frameworkElementFactory16.SetBinding(startValueProperty, binding8);
					frameworkElementFactory16.SetValue(Grid.ColumnProperty, 1);
					frameworkElementFactory16.SetValue(Grid.RowProperty, i);
					frameworkElementFactory.AppendChild(frameworkElementFactory16);
					continue;
				}
				case "IntegerBettween":
				{
					FrameworkElementFactory frameworkElementFactory31 = new FrameworkElementFactory(typeof(SliderArrange));
					if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
					{
						DependencyProperty visibilityProperty14 = UIElement.VisibilityProperty;
						Binding binding24 = new Binding(val.VisibilityA);
						binding24.Converter = converter;
						frameworkElementFactory31.SetBinding(visibilityProperty14, binding24);
					}
					frameworkElementFactory31.SetValue(SliderArrangeBase.SliderTickFrequencyProperty, (double)val.IncValueA);
					frameworkElementFactory31.SetValue(SliderArrangeBase.MinimumProperty, (double)val.MinValueA);
					frameworkElementFactory31.SetValue(SliderArrangeBase.MaximumProperty, (double)val.MaxValueA);
					frameworkElementFactory31.SetValue(SliderArrangeBase.MinimumLeftProperty, (double)val.IntegersA[0].MinValueA);
					frameworkElementFactory31.SetValue(SliderArrangeBase.MinimumRightProperty, (double)val.IntegersA[1].MinValueA);
					frameworkElementFactory31.SetValue(SliderArrangeBase.MaximumLeftProperty, (double)val.IntegersA[0].MaxValueA);
					frameworkElementFactory31.SetValue(SliderArrangeBase.MaximumRightProperty, (double)val.IntegersA[1].MaxValueA);
					frameworkElementFactory31.SetValue(SliderArrangeBase.SilderArrangeTypeProperty, SliderArrangeType.between);
					DependencyProperty startValueProperty3 = SliderArrangeBase.StartValueProperty;
					Binding binding25 = new Binding(val.IntegersA[0].NameA);
					binding25.Mode = BindingMode.TwoWay;
					binding25.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
					binding25.Converter = new ValueChangedConverter();
					binding25.ConverterParameter = new
					{
						ParentDataSource = Tag,
						DataSource = (object)val
					};
					frameworkElementFactory31.SetBinding(startValueProperty3, binding25);
					DependencyProperty endValueProperty2 = SliderArrangeBase.EndValueProperty;
					Binding binding26 = new Binding(val.IntegersA[1].NameA);
					binding26.Mode = BindingMode.TwoWay;
					binding26.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
					binding26.Converter = new ValueChangedConverter();
					binding26.ConverterParameter = new
					{
						ParentDataSource = Tag,
						DataSource = (object)val
					};
					frameworkElementFactory31.SetBinding(endValueProperty2, binding26);
					frameworkElementFactory31.SetValue(Grid.ColumnProperty, 1);
					frameworkElementFactory31.SetValue(Grid.RowProperty, i);
					frameworkElementFactory.AppendChild(frameworkElementFactory31);
					continue;
				}
				case "FloatBettween":
				{
					FrameworkElementFactory frameworkElementFactory30 = new FrameworkElementFactory(typeof(SliderArrangeFloat));
					if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
					{
						DependencyProperty visibilityProperty13 = UIElement.VisibilityProperty;
						Binding binding21 = new Binding(val.VisibilityA);
						binding21.Converter = converter;
						frameworkElementFactory30.SetBinding(visibilityProperty13, binding21);
					}
					frameworkElementFactory30.SetValue(SliderArrangeBase.SliderTickFrequencyProperty, (double)val.IncValueA);
					frameworkElementFactory30.SetValue(SliderArrangeBase.MinimumProperty, (double)val.MinValueA);
					frameworkElementFactory30.SetValue(SliderArrangeBase.MaximumProperty, (double)val.MaxValueA);
					frameworkElementFactory30.SetValue(SliderArrangeFloat.DecimalDigitsProperty, (int)val.DecimalDigitsA);
					frameworkElementFactory30.SetValue(SliderArrangeBase.MinimumLeftProperty, (double)val.FloatsA[0].MinValueA);
					frameworkElementFactory30.SetValue(SliderArrangeBase.MinimumRightProperty, (double)val.FloatsA[1].MinValueA);
					frameworkElementFactory30.SetValue(SliderArrangeBase.MaximumLeftProperty, (double)val.FloatsA[0].MaxValueA);
					frameworkElementFactory30.SetValue(SliderArrangeBase.MaximumRightProperty, (double)val.FloatsA[1].MaxValueA);
					frameworkElementFactory30.SetValue(SliderArrangeBase.SilderArrangeTypeProperty, SliderArrangeType.between);
					DependencyProperty startValueProperty2 = SliderArrangeBase.StartValueProperty;
					Binding binding22 = new Binding(val.FloatsA[0].NameA);
					binding22.Mode = BindingMode.TwoWay;
					binding22.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
					binding22.Converter = new ValueChangedConverter();
					binding22.ConverterParameter = new
					{
						ParentDataSource = Tag,
						DataSource = (object)val
					};
					frameworkElementFactory30.SetBinding(startValueProperty2, binding22);
					DependencyProperty endValueProperty = SliderArrangeBase.EndValueProperty;
					Binding binding23 = new Binding(val.FloatsA[1].NameA);
					binding23.Mode = BindingMode.TwoWay;
					binding23.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
					binding23.Converter = new ValueChangedConverter();
					binding23.ConverterParameter = new
					{
						ParentDataSource = Tag,
						DataSource = (object)val
					};
					frameworkElementFactory30.SetBinding(endValueProperty, binding23);
					frameworkElementFactory30.SetValue(Grid.ColumnProperty, 1);
					frameworkElementFactory30.SetValue(Grid.RowProperty, i);
					frameworkElementFactory.AppendChild(frameworkElementFactory30);
					continue;
				}
				case "BottomButton":
				{
					FrameworkElementFactory frameworkElementFactory17 = new FrameworkElementFactory(typeof(FWButton));
					if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
					{
						DependencyProperty visibilityProperty6 = UIElement.VisibilityProperty;
						Binding binding9 = new Binding(val.VisibilityA);
						binding9.Converter = converter;
						frameworkElementFactory17.SetBinding(visibilityProperty6, binding9);
					}
					frameworkElementFactory17.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
					frameworkElementFactory17.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
					frameworkElementFactory17.SetValue(FrameworkElement.WidthProperty, 64);
					frameworkElementFactory17.SetValue(FrameworkElement.HeightProperty, 24);
					frameworkElementFactory17.SetValue(FrameworkElement.StyleProperty, (Style)userTempConverter.ResourceDictionary["FW_Normal_Button_Style"]);
					frameworkElementFactory17.SetValue(Grid.ColumnProperty, 1);
					frameworkElementFactory17.SetValue(Grid.RowProperty, i);
					frameworkElementFactory17.SetValue(ContentControl.ContentProperty, (string)val.DisplayNameA);
					frameworkElementFactory17.SetBinding(ButtonBase.CommandProperty, new Binding((string)val.NameA));
					frameworkElementFactory.AppendChild(frameworkElementFactory17);
					continue;
				}
				case "PointF":
				{
					FrameworkElementFactory frameworkElementFactory40 = new FrameworkElementFactory(typeof(Grid));
					if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
					{
						DependencyProperty visibilityProperty19 = UIElement.VisibilityProperty;
						Binding binding35 = new Binding(val.VisibilityA);
						binding35.Converter = converter;
						frameworkElementFactory40.SetBinding(visibilityProperty19, binding35);
					}
					FrameworkElementFactory child4 = new FrameworkElementFactory(typeof(ColumnDefinition));
					FrameworkElementFactory child5 = new FrameworkElementFactory(typeof(ColumnDefinition));
					FrameworkElementFactory child6 = new FrameworkElementFactory(typeof(ColumnDefinition));
					frameworkElementFactory40.SetValue(ColumnDefinition.WidthProperty, new GridLength(1.0, GridUnitType.Star));
					frameworkElementFactory40.SetValue(ColumnDefinition.WidthProperty, new GridLength(1.0, GridUnitType.Star));
					frameworkElementFactory40.SetValue(ColumnDefinition.WidthProperty, new GridLength(1.0, GridUnitType.Star));
					frameworkElementFactory40.AppendChild(child4);
					frameworkElementFactory40.AppendChild(child5);
					frameworkElementFactory40.AppendChild(child6);
					FrameworkElementFactory frameworkElementFactory41 = new FrameworkElementFactory(typeof(SliderArrangeFloat));
					frameworkElementFactory41.SetValue(FrameworkElement.MarginProperty, new Thickness(5.0, 0.0, 0.0, 0.0));
					frameworkElementFactory41.SetValue(SliderArrangeBase.SliderTickFrequencyProperty, val.FloatsA[0].IncValueA);
					frameworkElementFactory41.SetValue(SliderArrangeBase.MinimumProperty, (double)val.FloatsA[0].MinValueA);
					frameworkElementFactory41.SetValue(SliderArrangeBase.MaximumProperty, (double)val.FloatsA[0].MaxValueA);
					frameworkElementFactory41.SetValue(SliderArrangeFloat.DecimalDigitsProperty, (int)val.FloatsA[0].DecimalDigitsA);
					DependencyProperty startValueProperty5 = SliderArrangeBase.StartValueProperty;
					Binding binding36 = new Binding(val.FloatsA[0].NameA);
					binding36.Mode = BindingMode.TwoWay;
					binding36.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
					binding36.Converter = new ValueChangedConverter();
					binding36.ConverterParameter = new
					{
						ParentDataSource = Tag,
						DataSource = (object)val.FloatsA[0]
					};
					frameworkElementFactory41.SetBinding(startValueProperty5, binding36);
					frameworkElementFactory41.SetValue(Grid.ColumnProperty, 0);
					FrameworkElementFactory frameworkElementFactory42 = new FrameworkElementFactory(typeof(SliderArrangeFloat));
					frameworkElementFactory42.SetValue(FrameworkElement.MarginProperty, new Thickness(5.0, 0.0, 0.0, 0.0));
					frameworkElementFactory42.SetValue(SliderArrangeBase.SliderTickFrequencyProperty, val.FloatsA[1].IncValueA);
					frameworkElementFactory42.SetValue(SliderArrangeBase.MinimumProperty, (double)val.FloatsA[1].MinValueA);
					frameworkElementFactory42.SetValue(SliderArrangeBase.MaximumProperty, (double)val.FloatsA[1].MaxValueA);
					frameworkElementFactory42.SetValue(SliderArrangeFloat.DecimalDigitsProperty, (int)val.FloatsA[1].DecimalDigitsA);
					DependencyProperty startValueProperty6 = SliderArrangeBase.StartValueProperty;
					binding36 = new Binding(val.FloatsA[1].NameA);
					binding36.Mode = BindingMode.TwoWay;
					binding36.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
					binding36.Converter = new ValueChangedConverter();
					binding36.ConverterParameter = new
					{
						ParentDataSource = Tag,
						DataSource = (object)val.FloatsA[1]
					};
					frameworkElementFactory42.SetBinding(startValueProperty6, binding36);
					frameworkElementFactory42.SetValue(Grid.ColumnProperty, 1);
					FrameworkElementFactory frameworkElementFactory43 = new FrameworkElementFactory(typeof(SliderArrangeFloat));
					frameworkElementFactory43.SetValue(FrameworkElement.MarginProperty, new Thickness(5.0, 0.0, 0.0, 0.0));
					frameworkElementFactory43.SetValue(SliderArrangeBase.SliderTickFrequencyProperty, val.FloatsA[2].IncValueA);
					frameworkElementFactory43.SetValue(SliderArrangeBase.MinimumProperty, (double)val.FloatsA[2].MinValueA);
					frameworkElementFactory43.SetValue(SliderArrangeBase.MaximumProperty, (double)val.FloatsA[2].MaxValueA);
					frameworkElementFactory43.SetValue(SliderArrangeFloat.DecimalDigitsProperty, (int)val.FloatsA[2].DecimalDigitsA);
					DependencyProperty startValueProperty7 = SliderArrangeBase.StartValueProperty;
					binding36 = new Binding(val.FloatsA[2].NameA);
					binding36.Mode = BindingMode.TwoWay;
					binding36.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
					binding36.Converter = new ValueChangedConverter();
					binding36.ConverterParameter = new
					{
						ParentDataSource = Tag,
						DataSource = (object)val.FloatsA[2]
					};
					frameworkElementFactory43.SetBinding(startValueProperty7, binding36);
					frameworkElementFactory43.SetValue(Grid.ColumnProperty, 2);
					frameworkElementFactory40.AppendChild(frameworkElementFactory41);
					frameworkElementFactory40.AppendChild(frameworkElementFactory42);
					frameworkElementFactory40.AppendChild(frameworkElementFactory43);
					frameworkElementFactory40.SetValue(Grid.ColumnProperty, 1);
					frameworkElementFactory40.SetValue(Grid.RowProperty, i);
					frameworkElementFactory.AppendChild(frameworkElementFactory40);
					continue;
				}
				case "PointS":
				{
					FrameworkElementFactory frameworkElementFactory33 = new FrameworkElementFactory(typeof(Grid));
					if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
					{
						DependencyProperty visibilityProperty16 = UIElement.VisibilityProperty;
						Binding binding29 = new Binding(val.VisibilityA);
						binding29.Converter = converter;
						frameworkElementFactory33.SetBinding(visibilityProperty16, binding29);
					}
					FrameworkElementFactory child = new FrameworkElementFactory(typeof(ColumnDefinition));
					FrameworkElementFactory child2 = new FrameworkElementFactory(typeof(ColumnDefinition));
					FrameworkElementFactory child3 = new FrameworkElementFactory(typeof(ColumnDefinition));
					frameworkElementFactory33.SetValue(ColumnDefinition.WidthProperty, new GridLength(1.0, GridUnitType.Star));
					frameworkElementFactory33.SetValue(ColumnDefinition.WidthProperty, new GridLength(1.0, GridUnitType.Star));
					frameworkElementFactory33.SetValue(ColumnDefinition.WidthProperty, new GridLength(1.0, GridUnitType.Star));
					frameworkElementFactory33.AppendChild(child);
					frameworkElementFactory33.AppendChild(child2);
					frameworkElementFactory33.AppendChild(child3);
					FrameworkElementFactory frameworkElementFactory34 = new FrameworkElementFactory(typeof(TextBlock));
					frameworkElementFactory34.SetValue(TextBlock.TextAlignmentProperty, TextAlignment.Center);
					frameworkElementFactory34.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
					frameworkElementFactory34.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
					frameworkElementFactory34.SetValue(TextBlock.TextProperty, val.Strings[0].NameA);
					frameworkElementFactory34.SetValue(Grid.ColumnProperty, 0);
					FrameworkElementFactory frameworkElementFactory35 = new FrameworkElementFactory(typeof(TextBlock));
					frameworkElementFactory35.SetValue(TextBlock.TextAlignmentProperty, TextAlignment.Center);
					frameworkElementFactory35.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
					frameworkElementFactory35.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
					frameworkElementFactory35.SetValue(TextBlock.TextProperty, val.Strings[1].NameA);
					frameworkElementFactory35.SetValue(Grid.ColumnProperty, 1);
					FrameworkElementFactory frameworkElementFactory36 = new FrameworkElementFactory(typeof(TextBlock));
					frameworkElementFactory36.SetValue(TextBlock.TextAlignmentProperty, TextAlignment.Center);
					frameworkElementFactory36.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
					frameworkElementFactory36.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
					frameworkElementFactory36.SetValue(TextBlock.TextProperty, val.Strings[2].NameA);
					frameworkElementFactory36.SetValue(Grid.ColumnProperty, 2);
					frameworkElementFactory33.AppendChild(frameworkElementFactory34);
					frameworkElementFactory33.AppendChild(frameworkElementFactory35);
					frameworkElementFactory33.AppendChild(frameworkElementFactory36);
					frameworkElementFactory33.SetValue(Grid.ColumnProperty, 1);
					frameworkElementFactory33.SetValue(Grid.RowProperty, i);
					frameworkElementFactory.AppendChild(frameworkElementFactory33);
					continue;
				}
				case "Image":
				{
					FrameworkElementFactory frameworkElementFactory6 = new FrameworkElementFactory(typeof(Image));
					frameworkElementFactory6.SetValue(FrameworkElement.WidthProperty, (double)val.Width);
					frameworkElementFactory6.SetValue(FrameworkElement.HeightProperty, (double)val.Height);
					frameworkElementFactory6.SetValue(Image.SourceProperty, new BitmapImage(new Uri((string)val.ImagePath, UriKind.Relative)));
					FrameworkElementFactory frameworkElementFactory7 = new FrameworkElementFactory(typeof(Border));
					if (!string.IsNullOrEmpty(val.VisibilityA as string) && val.VisibilityA as string != "Beginner")
					{
						DependencyProperty visibilityProperty2 = UIElement.VisibilityProperty;
						Binding binding2 = new Binding(val.VisibilityA);
						binding2.Converter = converter;
						frameworkElementFactory7.SetBinding(visibilityProperty2, binding2);
					}
					frameworkElementFactory7.SetValue(Border.BorderThicknessProperty, new Thickness(1.0));
					frameworkElementFactory7.SetValue(FrameworkElement.MarginProperty, new Thickness(0.0, 4.0, 0.0, 1.0));
					frameworkElementFactory7.SetValue(Border.BorderBrushProperty, Brushes.DarkGray);
					frameworkElementFactory7.SetValue(Border.CornerRadiusProperty, new CornerRadius(2.0));
					frameworkElementFactory7.SetValue(Grid.ColumnProperty, 1);
					frameworkElementFactory7.SetValue(Grid.RowProperty, i);
					frameworkElementFactory7.AppendChild(frameworkElementFactory6);
					frameworkElementFactory.AppendChild(frameworkElementFactory7);
					continue;
				}
				}
			}
			FwMessageBox.Show("no support the type" + val.DisplayType, MessageButtons.Normal, MessageIcons.Warning);
		}
		FrameworkElementFactory frameworkElementFactory44 = new FrameworkElementFactory(typeof(Border));
		frameworkElementFactory44.SetValue(Border.BorderThicknessProperty, new Thickness(1.0));
		frameworkElementFactory44.SetValue(Border.PaddingProperty, new Thickness(10.0));
		frameworkElementFactory44.SetValue(Border.BorderBrushProperty, Brushes.DarkGray);
		frameworkElementFactory44.SetValue(Border.CornerRadiusProperty, new CornerRadius(2.0));
		frameworkElementFactory44.SetValue(Grid.ColumnProperty, 1);
		frameworkElementFactory44.AppendChild(frameworkElementFactory);
		FrameworkElementFactory frameworkElementFactory45 = new FrameworkElementFactory(typeof(FWButton));
		frameworkElementFactory45.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
		frameworkElementFactory45.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Bottom);
		frameworkElementFactory45.SetValue(FrameworkElement.StyleProperty, (Style)userTempConverter.ResourceDictionary["FW_RoundGrayDeleteIcon_Button_Style"]);
		frameworkElementFactory45.SetBinding(ButtonBase.CommandProperty, new Binding("DelParamCommand"));
		frameworkElementFactory45.SetValue(Grid.ColumnProperty, 2);
		try
		{
			dynamic val2 = Views[0];
			if ((bool)val2.GetParentNode().AddEnable)
			{
				frameworkElementFactory45.SetValue(UIElement.VisibilityProperty, Visibility.Visible);
			}
			else
			{
				frameworkElementFactory45.SetValue(UIElement.VisibilityProperty, Visibility.Collapsed);
			}
		}
		catch (Exception)
		{
		}
		FrameworkElementFactory frameworkElementFactory46 = new FrameworkElementFactory(typeof(TextBlock));
		frameworkElementFactory46.SetValue(TextBlock.TextAlignmentProperty, TextAlignment.Center);
		frameworkElementFactory46.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
		frameworkElementFactory46.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		frameworkElementFactory46.SetBinding(TextBlock.TextProperty, new Binding("Seq"));
		frameworkElementFactory46.SetValue(Grid.ColumnProperty, 2);
		FrameworkElementFactory frameworkElementFactory47 = new FrameworkElementFactory(typeof(Grid));
		FrameworkElementFactory frameworkElementFactory48 = new FrameworkElementFactory(typeof(ColumnDefinition));
		FrameworkElementFactory frameworkElementFactory49 = new FrameworkElementFactory(typeof(ColumnDefinition));
		FrameworkElementFactory frameworkElementFactory50 = new FrameworkElementFactory(typeof(ColumnDefinition));
		frameworkElementFactory48.SetValue(ColumnDefinition.WidthProperty, new GridLength(24.0, GridUnitType.Pixel));
		frameworkElementFactory49.SetValue(ColumnDefinition.WidthProperty, new GridLength(1.0, GridUnitType.Star));
		frameworkElementFactory50.SetValue(ColumnDefinition.WidthProperty, new GridLength(30.0, GridUnitType.Pixel));
		frameworkElementFactory47.SetValue(FrameworkElement.MarginProperty, new Thickness(0.0, 0.0, 0.0, 5.0));
		frameworkElementFactory47.AppendChild(frameworkElementFactory48);
		frameworkElementFactory47.AppendChild(frameworkElementFactory49);
		frameworkElementFactory47.AppendChild(frameworkElementFactory50);
		frameworkElementFactory47.AppendChild(frameworkElementFactory44);
		frameworkElementFactory47.AppendChild(frameworkElementFactory45);
		frameworkElementFactory47.AppendChild(frameworkElementFactory46);
		ControlTemplate controlTemplate = new ControlTemplate(typeof(ListBoxItem));
		controlTemplate.VisualTree = frameworkElementFactory47;
		controlTemplate.Seal();
		Setter setter = new Setter();
		setter.Property = Control.TemplateProperty;
		setter.Value = controlTemplate;
		Style style = new Style(typeof(ListBoxItem));
		style.Setters.Add(setter);
		ItemContainerStyle = style;
	}
}
