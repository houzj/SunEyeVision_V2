using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows;
using System.Windows.Forms.Design;
using System.Windows.Forms.Integration;
using System.Windows.Media;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.WPF.Editors;

public class BrushEditor : UITypeEditor
{
	public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
	{
		return UITypeEditorEditStyle.DropDown;
	}

	public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
	{
		if (provider == null)
		{
			return base.EditValue(context, null, value);
		}
		IWindowsFormsEditorService edSvc = provider.GetService(typeof(IWindowsFormsEditorService)) as IWindowsFormsEditorService;
		if (context == null)
		{
			return base.EditValue(null, provider, value);
		}
		if (edSvc == null)
		{
			return base.EditValue(context, provider, value);
		}
		ElementHost elementHost = new ElementHost
		{
			Height = -10
		};
		ColorPicker colorPicker = (ColorPicker)(elementHost.Child = new ColorPicker
		{
			ColorPickerToggleButtonVisibility = Visibility.Collapsed
		});
		colorPicker.IsOpen = true;
		if (value is SolidColorBrush solidColorBrush)
		{
			colorPicker.SelectedColor = solidColorBrush.Color;
		}
		RoutedEventHandler value2 = (object s, RoutedEventArgs e) =>
		{
			edSvc.CloseDropDown();
		};
		colorPicker.Closed += value2;
		edSvc.DropDownControl(elementHost);
		colorPicker.Closed -= value2;
		return new SolidColorBrush(colorPicker.SelectedColor ?? Colors.Transparent);
	}

	public override bool GetPaintValueSupported(ITypeDescriptorContext context)
	{
		return true;
	}

	public override void PaintValue(PaintValueEventArgs e)
	{
		if (!(e.Value is SolidColorBrush { Color: { A: var a }, Color: { R: var r }, Color: { G: var g }, Color: var color4 }))
		{
			return;
		}
		using SolidBrush brush = new SolidBrush(System.Drawing.Color.FromArgb(a, r, g, color4.B));
		e.Graphics.FillRectangle(brush, e.Bounds);
	}
}
