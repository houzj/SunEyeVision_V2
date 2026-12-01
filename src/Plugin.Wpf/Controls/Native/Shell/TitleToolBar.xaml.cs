using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls;

namespace SunEyeVision.Plugin.Wpf.Native.Shell;

/// <summary>
/// 标题栏工具栏，按原厂 <c>VisionMasterMain.AppMainWindow.TitleToolBar</c> 迁移
/// （源：<c>libs/VisionMasterMain.dll</c>，ilspy 反编译 <c>TitleToolBar.xaml</c> 205 行、<c>.xaml.cs</c> 33 行）。
/// </summary>
/// <remarks>
/// 与原厂差异仅一处：原厂 <c>Button_Click</c> 调用 <c>MainWindow.SeMenuFocus</c>；
/// 主窗尚未转正（P4），这里用同样的语义就地实现（向上找窗口、向下找参数配置控件、设置焦点元素），
/// 待 P4 时改回调用主窗静态方法。
/// </remarks>
public partial class TitleToolBar : UserControl
{
	public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register(
		"ItemsSource", typeof(IList), typeof(TitleToolBar), new PropertyMetadata(null));

	public IList ItemsSource
	{
		get => (IList)GetValue(ItemsSourceProperty);
		set => SetValue(ItemsSourceProperty, value);
	}

	public TitleToolBar()
	{
		InitializeComponent();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		if (sender is not UIElement element)
		{
			return;
		}
		Window window = Window.GetWindow(element);
		if (window == null)
		{
			return;
		}
		ProcedureConfigControl procedure = FindDescendant<ProcedureConfigControl>(window);
		if (procedure?.curTabControlBase != null)
		{
			FocusManager.SetFocusedElement(procedure.curTabControlBase, element);
		}
	}

	private static T? FindDescendant<T>(DependencyObject root) where T : DependencyObject
	{
		int count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(root);
		for (int i = 0; i < count; i++)
		{
			DependencyObject child = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
			if (child is T match)
			{
				return match;
			}
			T? nested = FindDescendant<T>(child);
			if (nested != null)
			{
				return nested;
			}
		}
		return null;
	}
}
