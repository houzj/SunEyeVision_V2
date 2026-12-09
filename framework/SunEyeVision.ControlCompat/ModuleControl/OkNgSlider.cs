using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// OK/NG 阈值滑块（原厂 <c>VM.ModuleControl.OkNgSlider : UserControl</c>，VM.ModuleControl.dll）。
/// 证据：myLibs\VM.ModuleControl.dll → OkNgSlider.xaml + OkNgSlider.xaml.cs:1-127。
/// 属性面（Value / RectMargin / RecColor）、刻度/滑块样式、输入校验与 Thumb 拖动事件均按原厂；
/// 原厂 XAML 见同目录 OkNgSlider.xaml（仅替换资源程序集名）。
/// </summary>
public partial class OkNgSlider : UserControl
{
	public delegate void ThumbMouseLeftButtonDown(object sender, MouseButtonEventArgs e);

	public delegate void ThumbMouseLeftButtonUp(object sender, MouseButtonEventArgs e);

	private Regex re = new Regex("^[0-9]*$");

	private static Thickness _RectMargin = new Thickness(0.0);

	public static readonly DependencyProperty RectMarginProperty = DependencyProperty.Register("RectMargin", typeof(Thickness), typeof(OkNgSlider), new PropertyMetadata(_RectMargin));

	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(double), typeof(OkNgSlider), new PropertyMetadata(50.0));

	public static readonly DependencyProperty RecColorProperty = DependencyProperty.Register("RecColor", typeof(Brush), typeof(OkNgSlider), new PropertyMetadata((Brush)new BrushConverter().ConvertFromString("#FFF76900")));

	public Thickness RectMargin
	{
		get
		{
			return (Thickness)GetValue(RectMarginProperty);
		}
		set
		{
			SetValue(RectMarginProperty, value);
		}
	}

	public double Value
	{
		get
		{
			return (double)GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	public Brush RecColor
	{
		get
		{
			return (Brush)GetValue(RecColorProperty);
		}
		set
		{
			SetValue(RecColorProperty, value);
		}
	}

	private int RecWidth => 60;

	public event ThumbMouseLeftButtonDown OnThumbMouseLeftButtonDown;

	public event ThumbMouseLeftButtonUp OnThumbMouseLeftButtonUp;

	public OkNgSlider()
	{
		InitializeComponent();
	}

	private void slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		int num = (RecWidth - (int)e.NewValue) / 2;
		if (num < 0)
		{
			num = 0;
		}
		RectMargin = new Thickness(num);
	}

	private void Thumb_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (OnThumbMouseLeftButtonDown != null)
		{
			OnThumbMouseLeftButtonDown(sender, e);
		}
	}

	private void Thumb_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (OnThumbMouseLeftButtonUp != null)
		{
			OnThumbMouseLeftButtonUp(sender, e);
		}
	}

	private void text_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		e.Handled = !re.IsMatch(e.Text);
	}

	private void text_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Space)
		{
			e.Handled = true;
		}
	}

	private void text_TextChanged(object sender, TextChangedEventArgs e)
	{
		TextBox textBox = sender as TextBox;
		TextChange[] array = new TextChange[e.Changes.Count];
		e.Changes.CopyTo(array, 0);
		int offset = array[0].Offset;
		if (array[0].AddedLength > 0)
		{
			string text = textBox.Text;
			if (!re.IsMatch(text))
			{
				textBox.Text = textBox.Text.Remove(offset, array[0].AddedLength);
				textBox.Select(offset, 0);
			}
		}
	}
}
