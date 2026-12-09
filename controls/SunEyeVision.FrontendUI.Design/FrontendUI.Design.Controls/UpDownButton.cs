using System;
using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.FrontendUI.Design.Controls;

public sealed class UpDownButton : Button
{
	public static readonly DependencyProperty IsUpProperty;

	public bool IsUp
	{
		get
		{
			return (bool)GetValue(IsUpProperty);
		}
		set
		{
			SetValue(IsUpProperty, value);
		}
	}

	static UpDownButton()
	{
		IsUpProperty = DependencyProperty.Register("IsUp", typeof(bool), typeof(UpDownButton), new PropertyMetadata(true));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(UpDownButton), new FrameworkPropertyMetadata(typeof(UpDownButton)));
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		if (sizeInfo != null)
		{
			Size newSize = sizeInfo.NewSize;
			bool flag = false;
			Size previousSize = sizeInfo.PreviousSize;
			double num = Math.Abs(newSize.Width - previousSize.Width) / previousSize.Width;
			double num2 = Math.Abs(newSize.Height - previousSize.Height) / previousSize.Height;
			if (num > num2)
			{
				flag = true;
			}
			if (flag)
			{
				Height = newSize.Width / 1.0;
			}
			else
			{
				Width = newSize.Height * 1.0;
			}
		}
	}
}
