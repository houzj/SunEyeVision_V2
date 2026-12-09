using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace SunEyeVision.FrontendUI.Design.Editors;

public partial class CellAlignEditorPanel : Control, IComponentConnector, IStyleConnector
{
	private RadioButton V1;
	private RadioButton V2;
	private RadioButton V3;
	private RadioButton H1;
	private RadioButton H2;
	private RadioButton H3;
	private string curVerticalAlignment = "Top";

	private string curHorizontalAlignment = "Left";

	public static readonly DependencyProperty CellAlignProperty = DependencyProperty.Register("CellAlign", typeof(string), typeof(CellAlignEditorPanel), new PropertyMetadata(null, OnCellAlignChanged));







	private bool avoidDoCellAlign = false;

	public string CellAlign
	{
		get
		{
			return (string)GetValue(CellAlignProperty);
		}
		set
		{
			SetValue(CellAlignProperty, value);
		}
	}

	private static void OnCellAlignChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CellAlignEditorPanel cellAlignEditorPanel = d as CellAlignEditorPanel;
		if (!cellAlignEditorPanel.avoidDoCellAlign)
		{
			string align = e.NewValue as string;
			if (cellAlignEditorPanel.V1 != null)
			{
				cellAlignEditorPanel.DoOnCellAlignChanged(align);
			}
		}
	}

	private void DoOnCellAlignChanged(string align)
	{
		if (align == null)
		{
			V1.IsChecked = true;
			H1.IsChecked = true;
			return;
		}
		IEnumerable<string> source = align.Split(';').Take(2);
		if (Enum.TryParse<VerticalAlignment>(source.First(), out var result))
		{
			switch (result)
			{
			case VerticalAlignment.Top:
				V1.IsChecked = true;
				break;
			case VerticalAlignment.Center:
				V2.IsChecked = true;
				break;
			case VerticalAlignment.Bottom:
				V3.IsChecked = true;
				break;
			}
			curVerticalAlignment = source.First();
		}
		if (Enum.TryParse<HorizontalAlignment>(source.Last(), out var result2))
		{
			switch (result2)
			{
			case HorizontalAlignment.Left:
				H1.IsChecked = true;
				break;
			case HorizontalAlignment.Center:
				H2.IsChecked = true;
				break;
			case HorizontalAlignment.Right:
				H3.IsChecked = true;
				break;
			}
			curHorizontalAlignment = source.Last();
		}
	}

	public CellAlignEditorPanel()
	{
		InitializeComponent();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		V1 = Template.FindName("V1", this) as RadioButton;
		V2 = Template.FindName("V2", this) as RadioButton;
		V3 = Template.FindName("V3", this) as RadioButton;
		H1 = Template.FindName("H1", this) as RadioButton;
		H2 = Template.FindName("H2", this) as RadioButton;
		H3 = Template.FindName("H3", this) as RadioButton;
		DoOnCellAlignChanged(CellAlign);
	}

	private void V1_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		RadioButton radioButton = sender as RadioButton;
		if (radioButton.IsChecked != true)
		{
			if (radioButton.GroupName == "V")
			{
				curVerticalAlignment = radioButton.Tag as string;
			}
			else
			{
				curHorizontalAlignment = radioButton.Tag as string;
			}
			avoidDoCellAlign = true;
			CellAlign = $"{curVerticalAlignment};{curHorizontalAlignment}";
			avoidDoCellAlign = false;
		}
	}
}
