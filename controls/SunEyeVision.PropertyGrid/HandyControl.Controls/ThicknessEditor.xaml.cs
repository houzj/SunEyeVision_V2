using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.Frontend.Controls;

namespace SunEyeVision.PropertyGrid.Controls;

public partial class ThicknessEditor : UserControl, IComponentConnector
{
	public new static readonly DependencyProperty MarginProperty = DependencyProperty.Register("Margin", typeof(Thickness), typeof(ThicknessEditor), new PropertyMetadata(new Thickness(0.0, 0.0, 0.0, 0.0), MarginDataChanged));

	public static readonly DependencyProperty MarginLeftProperty = DependencyProperty.Register("MarginLeft", typeof(double), typeof(ThicknessEditor), new PropertyMetadata(0.0, MarginLeftDataChanged));

	public static readonly DependencyProperty MarginRightProperty = DependencyProperty.Register("MarginRight", typeof(double), typeof(ThicknessEditor), new PropertyMetadata(0.0, MarginRightDataChanged));

	public static readonly DependencyProperty MarginTopProperty = DependencyProperty.Register("MarginTop", typeof(double), typeof(ThicknessEditor), new PropertyMetadata(0.0, MarginTopDataChanged));

	public static readonly DependencyProperty MarginBottomProperty = DependencyProperty.Register("MarginBottom", typeof(double), typeof(ThicknessEditor), new PropertyMetadata(0.0, MarginBottomDataChanged));

	public new Thickness Margin
	{
		get
		{
			return (Thickness)GetValue(MarginProperty);
		}
		set
		{
			SetValue(MarginProperty, value);
		}
	}

	public double MarginLeft
	{
		get
		{
			return (double)GetValue(MarginLeftProperty);
		}
		set
		{
			SetValue(MarginLeftProperty, value);
		}
	}

	public double MarginRight
	{
		get
		{
			return (double)GetValue(MarginRightProperty);
		}
		set
		{
			SetValue(MarginRightProperty, value);
		}
	}

	public double MarginTop
	{
		get
		{
			return (double)GetValue(MarginTopProperty);
		}
		set
		{
			SetValue(MarginTopProperty, value);
		}
	}

	public double MarginBottom
	{
		get
		{
			return (double)GetValue(MarginBottomProperty);
		}
		set
		{
			SetValue(MarginBottomProperty, value);
		}
	}

	public ThicknessEditor()
	{
		InitializeComponent();
	}

	private static void MarginDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ThicknessEditor thicknessEditor)
		{
			thicknessEditor.MarginLeft = thicknessEditor.Margin.Left;
			thicknessEditor.MarginRight = thicknessEditor.Margin.Right;
			thicknessEditor.MarginTop = thicknessEditor.Margin.Top;
			thicknessEditor.MarginBottom = thicknessEditor.Margin.Bottom;
		}
	}

	private static void MarginLeftDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ThicknessEditor thicknessEditor)
		{
			thicknessEditor.Margin = new Thickness(thicknessEditor.MarginLeft, thicknessEditor.Margin.Top, thicknessEditor.Margin.Right, thicknessEditor.Margin.Bottom);
		}
	}

	private static void MarginRightDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ThicknessEditor thicknessEditor)
		{
			thicknessEditor.Margin = new Thickness(thicknessEditor.Margin.Left, thicknessEditor.Margin.Top, thicknessEditor.MarginRight, thicknessEditor.Margin.Bottom);
		}
	}

	private static void MarginTopDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ThicknessEditor thicknessEditor)
		{
			thicknessEditor.Margin = new Thickness(thicknessEditor.Margin.Left, thicknessEditor.MarginTop, thicknessEditor.Margin.Right, thicknessEditor.Margin.Bottom);
		}
	}

	private static void MarginBottomDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ThicknessEditor thicknessEditor)
		{
			thicknessEditor.Margin = new Thickness(thicknessEditor.Margin.Left, thicknessEditor.Margin.Top, thicknessEditor.Margin.Right, thicknessEditor.MarginBottom);
		}
	}

	private double GetData(int nType)
	{
		double result = double.NaN;
		try
		{
			NumericControl numericControl = null;
			switch (nType)
			{
			case 1:
				numericControl = Top;
				break;
			case 2:
				numericControl = Left;
				break;
			case 4:
				numericControl = Right;
				break;
			case 3:
				numericControl = Bottom;
				break;
			default:
				return result;
			}
			string text = numericControl?.ValueText.Text;
			if (text != null)
			{
				result = Convert.ToDouble(text);
			}
		}
		catch
		{
		}
		return result;
	}

	private bool MinMaxValidationRuleData(int nType)
	{
		bool result = true;
		double num = double.NaN;
		try
		{
			NumericControl numericControl = null;
			switch (nType)
			{
			case 1:
				numericControl = Top;
				break;
			case 2:
				numericControl = Left;
				break;
			case 4:
				numericControl = Right;
				break;
			case 3:
				numericControl = Bottom;
				break;
			}
			if (numericControl == null)
			{
				return false;
			}
			string text = numericControl.ValueText.Text;
			num = Convert.ToDouble(text);
			if (num > numericControl.Maximum || num < numericControl.Minimum)
			{
				result = false;
			}
		}
		catch
		{
		}
		return result;
	}

	private void SameData_Click(object sender, MouseButtonEventArgs e)
	{
		if (!(sender is Button button))
		{
			return;
		}
		double num = double.NaN;
		if (button.Name == "topData")
		{
			if (!MinMaxValidationRuleData(1))
			{
				return;
			}
			num = GetData(1);
		}
		else if (button.Name == "leftData")
		{
			if (!MinMaxValidationRuleData(2))
			{
				return;
			}
			num = GetData(2);
		}
		else if (button.Name == "bottomData")
		{
			if (!MinMaxValidationRuleData(3))
			{
				return;
			}
			num = GetData(3);
		}
		else if (button.Name == "rightData")
		{
			if (!MinMaxValidationRuleData(4))
			{
				return;
			}
			num = GetData(4);
		}
		if (num != double.NaN)
		{
			Margin = new Thickness(num, num, num, num);
			if (!Top.IsReadOnly)
			{
				SetValue(MarginTopProperty, num);
			}
			if (!Bottom.IsReadOnly)
			{
				SetValue(MarginBottomProperty, num);
			}
			if (!Right.IsReadOnly)
			{
				SetValue(MarginRightProperty, num);
			}
			if (!Left.IsReadOnly)
			{
				SetValue(MarginLeftProperty, num);
			}
		}
	}
}
