using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using SunEyeVision.PcUi.Commom;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.Wpf.Base;

namespace SunEyeVision.Controls.Wpf;

/// <summary>
/// SingleModuleSetControl.xaml 的交互逻辑
/// </summary>
/// <summary>
/// SingleModuleSetControl
/// </summary>
public partial class SingleModuleSetControl : ServiceProvideControl, IComponentConnector
{
	public static readonly DependencyProperty ModuleSourceProperty = DependencyProperty.Register("ModuleSource", typeof(ISevModuleSet), typeof(SingleModuleSetControl), new PropertyMetadata(null, OnModuleSourceChanged));

	public static readonly DependencyProperty SelectedItemProperty = DependencyProperty.Register("SelectedItem", typeof(object), typeof(SingleModuleSetControl), new PropertyMetadata(null));

	public static readonly DependencyProperty IsOpenParamsProperty = DependencyProperty.Register("IsOpenParams", typeof(bool), typeof(SingleModuleSetControl), new PropertyMetadata(false));

	/// <summary>
	/// 参数列表编辑状态属性
	/// </summary>
	public static readonly DependencyProperty IsParamsEditStateProperty = DependencyProperty.Register("IsParamsEditState", typeof(bool), typeof(SingleModuleSetControl), new PropertyMetadata(true));

	public ObservableCollection<object> SingleCollection { get; } = new ObservableCollection<object>();

	/// <summary>
	/// 数据源模块
	/// </summary>
	public ISevModuleSet ModuleSource
	{
		get
		{
			return (ISevModuleSet)GetValue(ModuleSourceProperty);
		}
		set
		{
			SetValue(ModuleSourceProperty, value);
		}
	}

	public object SelectedItem
	{
		get
		{
			return GetValue(SelectedItemProperty);
		}
		set
		{
			SetValue(SelectedItemProperty, value);
		}
	}

	/// <summary>
	/// 是否打开参数列表
	/// </summary>
	public bool IsOpenParams
	{
		get
		{
			return (bool)GetValue(IsOpenParamsProperty);
		}
		set
		{
			SetValue(IsOpenParamsProperty, value);
		}
	}

	/// <summary>
	/// 参数列表编辑状态
	/// </summary>
	public bool IsParamsEditState
	{
		get
		{
			return (bool)GetValue(IsParamsEditStateProperty);
		}
		set
		{
			SetValue(IsParamsEditStateProperty, value);
		}
	}

	private static void OnModuleSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SingleModuleSetControl singleModuleSetControl = d as SingleModuleSetControl;
		ISevModuleSet sevModuleSet = e.OldValue as ISevModuleSet;
		ISevModuleSet sevModuleSet2 = e.NewValue as ISevModuleSet;
		if (singleModuleSetControl != null)
		{
			if (sevModuleSet != null)
			{
				singleModuleSetControl.SingleCollection.Clear();
			}
			if (sevModuleSet2 != null)
			{
				singleModuleSetControl.SingleCollection.Clear();
				singleModuleSetControl.SingleCollection.Add(sevModuleSet2.GetParent<ISevProcedure>());
			}
		}
	}

	public SingleModuleSetControl()
	{
		InitializeComponent();
		CurrentUIHelper.Instance.Dispatcher.Invoke(() =>
		{
		});
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
	}

	private void GridSplitter_DragStarted(object sender, DragStartedEventArgs e)
	{
	}
}
