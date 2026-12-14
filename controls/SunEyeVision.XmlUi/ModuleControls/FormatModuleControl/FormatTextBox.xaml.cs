using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using SunEyeVision.Data;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.XmlUi.ModuleControls.FormatModuleControl;

public partial class FormatTextBox : UserControl, IComponentConnector
{
	public delegate void TBFoucsChanged(object sender, TextBoxFocusEventArgs e);

	public delegate void TBDoubleClick(object sender, TextBoxFocusEventArgs e);

	public static readonly DependencyProperty ActWidthValueProperty = DependencyProperty.Register("ActWidth", typeof(double), typeof(FormatTextBox), new PropertyMetadata(20.0));

	public static readonly DependencyProperty TargetValueProperty = DependencyProperty.Register("TargetValue", typeof(string), typeof(FormatTextBox), new PropertyMetadata(""));

	public static readonly DependencyProperty IsReadOnlyProperty = DependencyProperty.Register("IsReadOnly", typeof(bool), typeof(FormatTextBox), new PropertyMetadata(true));

	public double ActWidth
	{
		get
		{
			return (double)GetValue(ActWidthValueProperty);
		}
		set
		{
			SetValue(ActWidthValueProperty, value);
		}
	}

	public string TargetValue
	{
		get
		{
			return (string)GetValue(TargetValueProperty);
		}
		set
		{
			SetValue(TargetValueProperty, value);
		}
	}

	public bool IsReadOnly
	{
		get
		{
			return (bool)GetValue(IsReadOnlyProperty);
		}
		set
		{
			SetValue(IsReadOnlyProperty, value);
		}
	}

	public event TBFoucsChanged OnTBFoucsChanged;

	public event TBDoubleClick OnTBDoubleClick;

	public FormatTextBox()
	{
		InitializeComponent();
		tb.TextChanged += (object s, TextChangedEventArgs e) =>
		{
			DoFocusChange();
		};
	}

	private void DoFocusChange()
	{
		if (OnTBFoucsChanged != null)
		{
			TextBoxFocusEventArgs e = new TextBoxFocusEventArgs
			{
				Text = tb.Text,
				IsFocus = tb.IsFocused,
				SelectionStart = tb.CaretIndex
			};
			OnTBFoucsChanged(null, e);
		}
	}

	private void tb_SelectionChanged(object sender, RoutedEventArgs e)
	{
		DoFocusChange();
	}

	private void tb_TextChanged(object sender, TextChangedEventArgs e)
	{
		FormattedText formattedText = new FormattedText(tb.Text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, new Typeface(tb.FontFamily, tb.FontStyle, tb.FontWeight, tb.FontStretch), myControl.FontSize, Brushes.Black);
		double actWidth = 12.0 + formattedText.Width;
		ActWidth = actWidth;
	}

	private void tb_GotFocus(object sender, RoutedEventArgs e)
	{
		tb.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DEDEDE"));
		// 原厂此处经 DataContext(FormatTextInfo).MyItemState / GetParentNode<Format>().CurrentInfo 更新选中单元。
		// 本仓未迁移原厂 FormatTextInfo 解析类族；保留聚焦视觉，剥离对原厂解析类的依赖（算法不管）。
	}

	private void tb_LostFocus(object sender, RoutedEventArgs e)
	{
		tb.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ECECEC"));
	}

	private void myControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		// 原厂此处按 FormatTextInfo.TextInfoType(Text/Pair) 设置自动聚焦与前景色。
		// 本仓未迁移原厂 FormatTextInfo/TextType 解析类族；剥离对原厂解析类的依赖，保留事件签名（算法不管）。
	}
}
