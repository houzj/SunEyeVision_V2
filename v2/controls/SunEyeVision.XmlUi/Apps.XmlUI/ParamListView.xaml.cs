using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using SunEyeVision.Localization;

namespace SunEyeVision.XmlUi;

public partial class ParamListView : ItemsControl, IComponentConnector
{
	private double CustomParamCHWidth = 89.0;

	/// <summary>当前 DataContext 对应的参数视图（切换页签时重建）。</summary>
	private CollectionViewSource _viewSource;

	public static readonly DependencyProperty CustomParamENWidthProperty = DependencyProperty.Register("CustomParamENWidth", typeof(double), typeof(ParamListView), new PropertyMetadata(170.0, CustomParamENWidthChanged));

	public static readonly DependencyProperty ChildLeftWidthProperty = DependencyProperty.Register("ChildLeftWidth", typeof(double), typeof(ParamListView), new PropertyMetadata(89.0));

	public static readonly DependencyProperty ChildMarginProperty = DependencyProperty.Register("ChildMargin", typeof(Thickness), typeof(ParamListView), new PropertyMetadata(new Thickness(32.0, 1.0, 32.0, 0.0)));

	public static readonly DependencyProperty ChildHeaderMarginProperty = DependencyProperty.Register("ChildHeaderMargin", typeof(Thickness), typeof(ParamListView), new PropertyMetadata(new Thickness(32.0, 0.0, 0.0, 8.0)));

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
		if (d is ParamListView paramListView)
		{
			double num = ((AppLocalizationService.GetLang("Language") == "English") ? paramListView.CustomParamENWidth : paramListView.CustomParamCHWidth);
			if (paramListView.ChildLeftWidth != num)
			{
				paramListView.ChildLeftWidth = num;
			}
		}
	}

	public ParamListView()
	{
		InitializeComponent();
		// 原件在根标签用 ItemsSource="{Binding Source={StaticResource src}}"；.NET 10 下根标签的
		// StaticResource 会早于 Resources 建立而失败，改为在 DataContext 就绪后取同名
		// CollectionViewSource 的 View（该资源定义见 GlobalResources.xaml，绑定同一 Collection 并分组）。
		DataContextChanged += ParamListView_DataContextChanged;
		ChildLeftWidth = ((AppLocalizationService.GetLang("Language") == "English") ? CustomParamENWidth : CustomParamCHWidth);
	}

	private void ParamListView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		// 原件用资源 src（CollectionViewSource，Source={Binding Collection}，按 GroupName 分组）。
		// 资源字典里的实例会沿用第一次解析时的 DataContext，切换页签后仍是旧页签的集合；
		// 这里每次 DataContext 变化都重建一份绑定到当前 DataContext 的视图，语义与原件一致。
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
