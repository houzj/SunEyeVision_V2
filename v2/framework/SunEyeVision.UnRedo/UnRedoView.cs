using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using SunEyeVision.Controls;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Localization;

namespace SunEyeVision.UnRedo;

/// <summary>
/// 撤销记录视图（标题栏「撤销记录」弹出窗的内容，IUnRedoService.GetUnRedoView 返回）。
///
/// 原件该视图来自 redesign/unredodispaly.xaml，随程序集编译为 BAML 资源，反编译只能拿到
/// 代码后置；下列元素与行为按代码后置引用的契约重建，行为与原厂一致：
///   ScrollViewer.PreviewMouseWheel → 垂直滚动（原件同名处理逻辑）
///   撤销/重做两个按钮 → model.Undo/Redo，且打开模块配置时给出同一条提示
///   列表 → 绑定 IUnRedoSchedule.EnumEntrysA（撤销栈 + 重做栈合并展示），按层深度左缩进
/// 视觉细节（颜色/间距）沿用宿主主题资源，不还原原件像素值。
/// </summary>
public class UnRedoView : UserControl
{
	private readonly IUnRedoSchedule model;

	private int redoCount;

	private int undoCount;

	public UnRedoView(IUnRedoSchedule unRedoSchedule)
	{
		model = unRedoSchedule;
		DataContext = model;
		BuildLayout();
	}

	private void BuildLayout()
	{
		Grid root = new Grid();
		root.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		root.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		StackPanel buttons = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right,
			Margin = new Thickness(0.0, 4.0, 8.0, 4.0)
		};
		Button undoButton = new Button
		{
			Content = "\u21b6",
			Width = 28.0,
			Height = 24.0,
			ToolTip = AppLocalizationService.GetLang("Lang_Undo")
		};
		undoButton.Click += Undo_click;
		buttons.Children.Add(undoButton);
		Button redoButton = new Button
		{
			Content = "\u21b7",
			Width = 28.0,
			Height = 24.0,
			Margin = new Thickness(4.0, 0.0, 0.0, 0.0),
			ToolTip = AppLocalizationService.GetLang("Lang_Redo")
		};
		redoButton.Click += Redo_click;
		buttons.Children.Add(redoButton);
		Grid.SetRow(buttons, 0);
		root.Children.Add(buttons);
		ScrollViewer scrollViewer = new ScrollViewer
		{
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
		};
		scrollViewer.PreviewMouseWheel += ScrollViewer_PreviewMouseWheel;
		TreeView treeView = new TreeView
		{
			BorderThickness = new Thickness(0.0),
			Background = Brushes.Transparent
		};
		treeView.SetBinding(ItemsControl.ItemsSourceProperty, new Binding("EnumEntrysA"));
		Style itemStyle = new Style(typeof(TreeViewItem));
		itemStyle.Setters.Add(new Setter(FrameworkElement.MarginProperty, new Binding
		{
			RelativeSource = new RelativeSource(RelativeSourceMode.Self),
			Converter = new LeftMarginMultiplierConverter
			{
				Length = 16.0
			}
		}));
		treeView.ItemContainerStyle = itemStyle;
		DataTemplate itemTemplate = new DataTemplate(typeof(IUnRedoOperation));
		FrameworkElementFactory text = new FrameworkElementFactory(typeof(TextBlock));
		text.SetBinding(TextBlock.TextProperty, new Binding("DisplayNameA"));
		text.SetValue(TextBlock.FontSizeProperty, 13.0);
		text.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
		itemTemplate.VisualTree = text;
		treeView.ItemTemplate = itemTemplate;
		scrollViewer.Content = treeView;
		Grid.SetRow(scrollViewer, 1);
		root.Children.Add(scrollViewer);
		Content = root;
	}

	private void Undo_click(object sender, RoutedEventArgs e)
	{
		if (undoCount > 0)
		{
			return;
		}
		try
		{
			undoCount++;
			if (model.IsOpenParam)
			{
				SevMessageBox.Show("打开模块配置时，不能执行撤消重做", MessageIcons.Warning, isTranslate: true);
			}
			else
			{
				model.Undo(Dispatcher);
			}
		}
		finally
		{
			undoCount--;
		}
	}

	private void Redo_click(object sender, RoutedEventArgs e)
	{
		if (redoCount > 0)
		{
			return;
		}
		try
		{
			redoCount++;
			if (model.IsOpenParam)
			{
				SevMessageBox.Show("打开模块配置时，不能执行撤消重做", MessageIcons.Warning, isTranslate: true);
			}
			else
			{
				model.Redo(Dispatcher);
			}
		}
		finally
		{
			redoCount--;
		}
	}

	private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (sender is ScrollViewer scrollViewer)
		{
			double num = Math.Abs(e.Delta / 2);
			double num2 = ((e.Delta <= 0) ? Math.Min(scrollViewer.ScrollableHeight, scrollViewer.VerticalOffset + num) : Math.Max(0.0, scrollViewer.VerticalOffset - num));
			if (num2 != scrollViewer.VerticalOffset)
			{
				scrollViewer.ScrollToVerticalOffset(num2);
				e.Handled = true;
			}
		}
	}
}
