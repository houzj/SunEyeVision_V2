using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SunEyeVision.Localization;

namespace SunEyeVision.Frontend.Controls;

public partial class GroupParam : UserControl, IComponentConnector
{
	public static readonly DependencyProperty ViewsProperty = DependencyProperty.Register("Views", typeof(ObservableCollection<object>), typeof(GroupParam), new UIPropertyMetadata(null, OnDataGridColumnsPropertyChanged));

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

	public GroupParam()
	{
		InitializeComponent();
	}

	private static void OnDataGridColumnsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		GroupParam groupParam = d as GroupParam;
		ObservableCollection<object> observableCollection = (ObservableCollection<object>)e.NewValue;
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(89.0, GridUnitType.Pixel)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		for (int i = 0; i < observableCollection.Count; i++)
		{
			dynamic val = observableCollection[i];
			grid.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(1.0, GridUnitType.Auto)
			});
			TextBlock textBlock = new TextBlock();
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			textBlock.Text = AppLocalizationService.GetLang(val.DisplayNameA);
			textBlock.ToolTip = (object)AppLocalizationService.GetLang(val.DescriptionA);
			Grid.SetRow(textBlock, i);
			Grid.SetColumn(textBlock, 0);
			object obj = val.ToString();
			object obj2 = obj;
			if (obj2 != null)
			{
				switch (obj2 as string)
				{
				case "Integer":
				{
					SliderArrange sliderArrange = new SliderArrange();
					sliderArrange.SliderTickFrequency = val.IncValueA;
					sliderArrange.Minimum = val.MinValueA;
					sliderArrange.Maximum = val.MaxValueA;
					sliderArrange.SetBinding(SliderArrangeBase.StartValueProperty, new Binding(val.NameA));
					Grid.SetRow(sliderArrange, i);
					Grid.SetColumn(sliderArrange, 1);
					grid.Children.Add(sliderArrange);
					break;
				}
				case "Boolean":
				{
					BooleanControl booleanControl = new BooleanControl();
					booleanControl.SetBinding(BooleanControl.IsCheckedProperty, new Binding(val.NameA));
					booleanControl.OffContent = new Image
					{
						Stretch = Stretch.None,
						Source = new BitmapImage(new Uri("/SunEyeVision.XmlUi;component/Resources/swith_off.png"))
					};
					booleanControl.OnContent = new Image
					{
						Stretch = Stretch.None,
						Source = new BitmapImage(new Uri("/SunEyeVision.XmlUi;component/Resources/swith_on.png"))
					};
					Grid.SetRow(booleanControl, i);
					Grid.SetColumn(booleanControl, 1);
					grid.Children.Add(booleanControl);
					break;
				}
				case "Float":
				{
					SliderArrangeFloat sliderArrangeFloat = new SliderArrangeFloat();
					sliderArrangeFloat.SliderTickFrequency = val.IncValueA;
					sliderArrangeFloat.Minimum = val.MinValueA;
					sliderArrangeFloat.Maximum = val.MaxValueA;
					sliderArrangeFloat.SetBinding(SliderArrangeBase.StartValueProperty, new Binding(val.NameA));
					Grid.SetRow(sliderArrangeFloat, i);
					Grid.SetColumn(sliderArrangeFloat, 1);
					grid.Children.Add(sliderArrangeFloat);
					break;
				}
				}
			}
		}
		Border border = new Border();
		border.BorderThickness = new Thickness(1.0);
		border.Padding = new Thickness(10.0);
		border.BorderBrush = Brushes.DarkGray;
		border.CornerRadius = new CornerRadius(2.0);
		Grid.SetColumn(border, 1);
		border.Child = grid;
		FWButton fWButton = new FWButton();
		fWButton.HorizontalAlignment = HorizontalAlignment.Center;
		fWButton.VerticalAlignment = VerticalAlignment.Bottom;
		fWButton.Style = (Style)Application.Current.Resources["FW_DustbinMediumGrayDeleteIcon_Button_Style"];
		fWButton.SetBinding(ButtonBase.CommandProperty, new Binding("DelParamCommand"));
		Grid.SetColumn(fWButton, 2);
		Grid grid2 = new Grid();
		grid2.Margin = new Thickness(0.0, 0.0, 0.0, 5.0);
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(24.0, GridUnitType.Pixel)
		});
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(30.0, GridUnitType.Pixel)
		});
		grid2.Children.Add(border);
		grid2.Children.Add(fWButton);
		FrameworkElementFactory visualTree = new FrameworkElementFactory(grid2.GetType());
		ControlTemplate controlTemplate = new ControlTemplate(typeof(ListBoxItem));
		controlTemplate.VisualTree = visualTree;
		controlTemplate.Seal();
		Setter setter = new Setter();
		setter.Property = Control.TemplateProperty;
		setter.Value = controlTemplate;
		Style style = new Style(typeof(ListBoxItem));
		style.Setters.Add(setter);
		groupParam.listBox.ItemContainerStyle = style;
	}

}
