using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using SunEyeVision.Localization;

namespace SunEyeVision.XmlUi;

public partial class ContainerFidScroller : ItemsControl, IComponentConnector
{
	private double CustomParamCHWidth = 120.0;

	/// <summary>当前 DataContext 对应的参数视图（切换页签时重建）。</summary>
	private CollectionViewSource _viewSource;

	public static readonly DependencyProperty CustomParamENWidthProperty = DependencyProperty.Register("CustomParamENWidth", typeof(double), typeof(ContainerFidScroller), new PropertyMetadata(200.0, CustomParamENWidthChanged));

	public static readonly DependencyProperty ChildLeftWidthProperty = DependencyProperty.Register("ChildLeftWidth", typeof(double), typeof(ContainerFidScroller), new PropertyMetadata(89.0));

	public static readonly DependencyProperty ChildMarginProperty = DependencyProperty.Register("ChildMargin", typeof(Thickness), typeof(ContainerFidScroller), new PropertyMetadata(new Thickness(32.0, 1.0, 32.0, 0.0)));

	public static readonly DependencyProperty ChildHeaderMarginProperty = DependencyProperty.Register("ChildHeaderMargin", typeof(Thickness), typeof(ContainerFidScroller), new PropertyMetadata(new Thickness(32.0, 0.0, 0.0, 8.0)));

	public object Instance => this;

	public double CustomParamENWidth
	{
		get
		{
			return (double)GetValue(CustomParamENWidthProperty);
		}
		set
		{
			SetValue(CustomParamENWidthProperty, value);
		}
	}

	public double ChildLeftWidth
	{
		get
		{
			return (double)GetValue(ChildLeftWidthProperty);
		}
		set
		{
			SetValue(ChildLeftWidthProperty, value);
		}
	}

	public Thickness ChildMargin
	{
		get
		{
			return (Thickness)GetValue(ChildMarginProperty);
		}
		set
		{
			SetValue(ChildMarginProperty, value);
		}
	}

	public Thickness ChildHeaderMargin
	{
		get
		{
			return (Thickness)GetValue(ChildHeaderMarginProperty);
		}
		set
		{
			SetValue(ChildHeaderMarginProperty, value);
		}
	}

	private static void CustomParamENWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ContainerFidScroller containerFidScroller)
		{
			double num = ((AppLocalizationService.GetLang("Language") == "English") ? containerFidScroller.CustomParamENWidth : containerFidScroller.CustomParamCHWidth);
			if (containerFidScroller.ChildLeftWidth != num)
			{
				containerFidScroller.ChildLeftWidth = num;
			}
		}
	}

	public ContainerFidScroller()
	{
		InitializeComponent();
		// 同 ParamListView：根标签的 StaticResource 在 .NET 10 下早于 Resources 解析而失败，
		// 改为 DataContext 就绪后取同名 CollectionViewSource 的 View。
		DataContextChanged += ContainerFidScroller_DataContextChanged;
		ChildLeftWidth = ((AppLocalizationService.GetLang("Language") == "English") ? CustomParamENWidth : CustomParamCHWidth);
	}

	private void ContainerFidScroller_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		// 与 ParamListView 同一原因：资源里的 CollectionViewSource 会沿用首次解析的 DataContext，
		// 这里按当前 DataContext 重建视图，保证切换页签/切换模块后显示的是当前集合。
		if (_viewSource != null)
		{
			BindingOperations.ClearBinding(_viewSource, CollectionViewSource.SourceProperty);
			_viewSource = null;
		}
		if (e.NewValue == null)
		{
			ItemsSource = null;
			return;
		}
		CollectionViewSource viewSource = new CollectionViewSource();
		viewSource.GroupDescriptions.Add(new PropertyGroupDescription("GroupName"));
		BindingOperations.SetBinding(viewSource, CollectionViewSource.SourceProperty, new Binding("Collection") { Source = e.NewValue });
		_viewSource = viewSource;
		ItemsSource = viewSource.View;
	}
}
