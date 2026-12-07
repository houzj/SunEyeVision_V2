using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using SunEyeVision.GateWay.Localization;

namespace SunEyeVision.GateWay.XmlUI;

public partial class ParamListView : ListView, IComponentConnector
{
	private CollectionViewSource _viewSource;

	private double CustomParamCHWidth = 100.0;

	private double CustomParamENWidth = 170.0;

	public static readonly DependencyProperty ChildLeftWidthProperty = DependencyProperty.Register("ChildLeftWidth", typeof(double), typeof(ParamListView), new PropertyMetadata(100.0));

	public static readonly DependencyProperty ChildMarginProperty = DependencyProperty.Register("ChildMargin", typeof(Thickness), typeof(ParamListView), new PropertyMetadata(new Thickness(10.0, 1.0, 15.0, 0.0)));

	private double CustomParamCHAllWidth = 310.0;

	private double CustomParamENAllWidth = 380.0;

	public static readonly DependencyProperty CustomWidthProperty = DependencyProperty.Register("CustomWidth", typeof(double), typeof(ParamListView), new PropertyMetadata(310.0));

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

	public double CustomWidth
	{
		get
		{
			return (double)GetValue(CustomWidthProperty);
		}
		set
		{
			SetValue(CustomWidthProperty, value);
		}
	}

	public ParamListView()
	{
		InitializeComponent();
		// 原件在根标签用 ItemsSource="{Binding Source={StaticResource src}}"；.NET 10 下根标签的
		// StaticResource 会早于 Resources 建立而失败，改为在 DataContext 就绪后取同名
		// CollectionViewSource 的 View（该资源定义见 globalresources.xaml，绑定同一 Collection 并分组）。
		DataContextChanged += ParamListView_DataContextChanged;
		ChildLeftWidth = ((AppLocalizationService.GetLang("Language") == "English") ? CustomParamENWidth : CustomParamCHWidth);
		CustomWidth = ((AppLocalizationService.GetLang("Language") == "English") ? CustomParamENAllWidth : CustomParamCHAllWidth);
	}

	private void ParamListView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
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
