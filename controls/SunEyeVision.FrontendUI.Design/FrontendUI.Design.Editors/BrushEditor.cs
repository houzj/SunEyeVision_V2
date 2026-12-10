using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows;
using System.Windows.Forms.Design;
using System.Windows.Forms.Integration;
using System.Windows.Media;
using SunEyeVision.Frontend.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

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
		if (context == null)
		{
			return base.EditValue(null, provider, value);
		}
		IWindowsFormsEditorService edSvc = provider.GetService(typeof(IWindowsFormsEditorService)) as IWindowsFormsEditorService;
		if (edSvc == null)
		{
			return base.EditValue(context, provider, value);
		}
		ElementHost elementHost = new ElementHost
		{
			Height = -10
		};
		ColorPickerControlView colorPickerControlView = new ColorPickerControlView();
		colorPickerControlView.PopupButton.IsDropDownOpen = true;
		elementHost.Child = colorPickerControlView;
		if (value is SolidColorBrush currentColor)
		{
			colorPickerControlView.CurrentColor = currentColor;
		}
		RoutedEventHandler value2 = (object s, RoutedEventArgs e) =>
		{
			edSvc.CloseDropDown();
		};
		colorPickerControlView.Closed += value2;
		edSvc.DropDownControl(elementHost);
		colorPickerControlView.Closed -= value2;
		return colorPickerControlView.CurrentColor;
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
