using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// OK/NG 阈值滑块（原厂 <c>VM.ModuleControl.OkNgSlider : UserControl</c>，VM.ModuleControl.dll）。
/// 证据：myLibs\VM.ModuleControl.dll → OkNgSlider.xaml + OkNgSlider.xaml.cs:1-120。
///
/// 原厂属性面：Value（double，0-100，双向）、RectMargin（Thickness）、RecColor（Brush）。
/// 用法见 BatchTrainPage.xaml:607：<c>Value="{Binding OKStandard, Mode=TwoWay}"</c>。
/// 与原厂的差异：原厂刻度轨道/滑块图片取自 VM.PcUI 的 SliderArrangeDictionary + Apps.ColorFun 主题，
/// 本仓未迁该视觉资源，这里用系统 Slider 承载同一数值语义（NG/OK 标签与数值输入框按原厂布局保留）。
/// </summary>
public class OkNgSlider : UserControl
{
	public static readonly DependencyProperty RectMarginProperty = DependencyProperty.Register(
		"RectMargin", typeof(Thickness), typeof(OkNgSlider), new PropertyMetadata(new Thickness(0)));

	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
		"Value", typeof(double), typeof(OkNgSlider), new PropertyMetadata(50.0));

	public static readonly DependencyProperty RecColorProperty = DependencyProperty.Register(
		"RecColor", typeof(Brush), typeof(OkNgSlider), new PropertyMetadata(new SolidColorBrush(Color.FromRgb(0xF7, 0x69, 0x00))));

	private readonly Slider slider = new Slider
	{
		Minimum = 0,
		Maximum = 100,
		SmallChange = 1,
		LargeChange = 10,
		IsSnapToTickEnabled = true,
		TickFrequency = 1,
		VerticalAlignment = VerticalAlignment.Center
	};

	private readonly TextBox valueBox = new TextBox
	{
		Width = 30,
		Height = 24,
		FontSize = 12,
		HorizontalContentAlignment = HorizontalAlignment.Center,
		VerticalContentAlignment = VerticalAlignment.Center
	};

	public OkNgSlider()
	{
		Grid grid = new Grid();
		grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(24) });
		grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(25) });
		grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(24) });
		grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(22) });
		grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(22) });

		TextBlock ngLabel = new TextBlock { Text = "NG", FontSize = 10, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(2, 0, 0, -12) };
		TextBlock okLabel = new TextBlock { Text = "OK", FontSize = 10, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 0, 2, -12) };
		TextBlock minLabel = new TextBlock { Text = "0", FontSize = 12, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(2, 0, 0, 0) };
		TextBlock maxLabel = new TextBlock { Text = "100", FontSize = 12, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 0, 2, 0) };

		Grid.SetRow(ngLabel, 0);
		Grid.SetColumn(ngLabel, 0);
		Grid.SetRow(okLabel, 0);
		Grid.SetColumn(okLabel, 2);
		Grid.SetRow(valueBox, 0);
		Grid.SetColumn(valueBox, 1);
		Grid.SetRow(slider, 1);
		Grid.SetColumn(slider, 0);
		Grid.SetColumnSpan(slider, 3);
		Grid.SetRow(minLabel, 2);
		Grid.SetColumn(minLabel, 0);
		Grid.SetRow(maxLabel, 2);
		Grid.SetColumn(maxLabel, 2);

		grid.Children.Add(ngLabel);
		grid.Children.Add(okLabel);
		grid.Children.Add(valueBox);
		grid.Children.Add(slider);
		grid.Children.Add(minLabel);
		grid.Children.Add(maxLabel);
		Content = grid;

		slider.SetBinding(Slider.ValueProperty, new Binding(nameof(Value)) { Source = this, Mode = BindingMode.TwoWay });
		valueBox.SetBinding(TextBox.TextProperty, new Binding(nameof(Value))
		{
			Source = this,
			Mode = BindingMode.TwoWay,
			UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
			Converter = new DoubleTextConverter()
		});
	}

	public Thickness RectMargin
	{
		get => (Thickness)GetValue(RectMarginProperty);
		set => SetValue(RectMarginProperty, value);
	}

	public double Value
	{
		get => (double)GetValue(ValueProperty);
		set => SetValue(ValueProperty, value);
	}

	public Brush RecColor
	{
		get => (Brush)GetValue(RecColorProperty);
		set => SetValue(RecColorProperty, value);
	}

	/// <summary>数值框与 double 的往返转换（原厂在 TextChanged 里做同样的取整解析）。</summary>
	private sealed class DoubleTextConverter : IValueConverter
	{
		public object Convert(object value, System.Type targetType, object parameter, CultureInfo culture)
		{
			return value is double number ? number.ToString("0.##", culture) : string.Empty;
		}

		public object ConvertBack(object value, System.Type targetType, object parameter, CultureInfo culture)
		{
			if (value is string text && double.TryParse(text, NumberStyles.Float, culture, out double number))
			{
				return number;
			}
			return Binding.DoNothing;
		}
	}
}
