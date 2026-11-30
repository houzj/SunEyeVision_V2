using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.SourceCommon.GateWay.Data.Common;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlUI.ParamTab;

public partial class SubTreeView : UserControl, IComponentConnector, IStyleConnector
{
	public delegate void TreeNodeDoubleClick(object sender, ObjectEventArgs e);

	public delegate void TreeNodeSingleClick(object sender, ObjectEventArgs e);

	public static readonly DependencyProperty TForegroundProperty = DependencyProperty.Register("TForeground", typeof(Brush), typeof(SubTreeView), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#808080"))));

	public static readonly DependencyProperty TBackgroundProperty = DependencyProperty.Register("TBackground", typeof(Brush), typeof(SubTreeView), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E7E5E4"))));

	public static readonly DependencyProperty IsMultiCheckProperty = DependencyProperty.Register("IsMultiCheck", typeof(bool), typeof(SubTreeView), new PropertyMetadata(false));

	public Brush TForeground
	{
		get
		{
			return (Brush)GetValue(TForegroundProperty);
		}
		set
		{
			SetValue(TForegroundProperty, value);
		}
	}

	public Brush TBackground
	{
		get
		{
			return (Brush)GetValue(TBackgroundProperty);
		}
		set
		{
			SetValue(TBackgroundProperty, value);
		}
	}

	public bool IsMultiCheck
	{
		get
		{
			return (bool)GetValue(IsMultiCheckProperty);
		}
		set
		{
			SetValue(IsMultiCheckProperty, value);
		}
	}

	public event TreeNodeDoubleClick OnTreeNodeDoubleClick;

	public event TreeNodeSingleClick OnTreeNodeSingleClick;

	public SubTreeView()
	{
		InitializeComponent();
	}

	private void TextBlock_MouseDown(object sender, MouseButtonEventArgs e)
	{
		if (sender is TreeViewItem treeViewItem && treeViewItem.Items.Count == 0 && OnTreeNodeDoubleClick != null)
		{
			ObjectEventArgs e2 = new ObjectEventArgs();
			e2.Param = (sender as FrameworkElement).DataContext;
			ObjectEventArgs e3 = e2;
			OnTreeNodeDoubleClick(sender, e3);
		}
	}

	private void TextBlock_MouseLButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (sender is TreeViewItem treeViewItem && treeViewItem.Items.Count == 0 && OnTreeNodeSingleClick != null)
		{
			ObjectEventArgs e2 = new ObjectEventArgs();
			e2.Param = (sender as FrameworkElement).DataContext;
			ObjectEventArgs e3 = e2;
			OnTreeNodeSingleClick(sender, e3);
		}
	}
}
