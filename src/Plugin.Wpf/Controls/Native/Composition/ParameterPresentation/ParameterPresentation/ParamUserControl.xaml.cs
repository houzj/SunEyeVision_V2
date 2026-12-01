using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SunEyeVision.Plugin.Wpf.Adapters.Fields;

namespace SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation;

// 原厂 Apps.XmlUI.ParamUserControl.xaml.cs 整类还原。
// 模板选择走 UserTempConverter（DisplayType 字符串 → 基座模板字典），不再自研 TryFindResource。
// 原厂 ParamUserControl.xaml.cs:45-57（SetDefaultBinding）、:28-43（ExternDisplayType）、
// :59-72（按行对象程序集动态合并 DataTemplate/ParamUserControlDataTemplate.xaml）。
public partial class ParamUserControl : ContentControl
{
	public static readonly DependencyProperty ExternDisplayTypeProperty = DependencyProperty.Register("ExternDisplayType", typeof(string), typeof(ParamUserControl), new PropertyMetadata(null, ExternDisplayTypeChanged));

	private static readonly UserTempConverter userTempConverter = new UserTempConverter();

	public string ExternDisplayType
	{
		get
		{
			return (string)GetValue(ExternDisplayTypeProperty);
		}
		set
		{
			SetValue(ExternDisplayTypeProperty, value);
		}
	}

	private static void ExternDisplayTypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ParamUserControl paramUserControl)
		{
			if (e.NewValue is string)
			{
				paramUserControl.SetBinding(ContentControl.ContentTemplateProperty, new Binding("ExternDisplayType")
				{
					Converter = userTempConverter,
					Source = paramUserControl
				});
			}
			else
			{
				paramUserControl.SetDefaultBinding();
			}
		}
	}

	private void SetDefaultBinding()
	{
		SetBinding(ContentControl.ContentTemplateProperty, new Binding("DisplayType")
		{
			Converter = userTempConverter
		});
	}

	public ParamUserControl()
	{
		InitializeComponent();
		SetDefaultBinding();
		// 原厂经 globalresources.xaml ParamItemTemplate 内 i:Interaction 触发行选中命令；
		// 本方保留既有代码触发适配（等价行为，避免引入 Interactivity 依赖）。
		PreviewMouseDown += (_, args) =>
		{
			if (Content is NativeParameterRow row && row.ParamItemSelectedCommand.CanExecute(args))
			{
				row.ParamItemSelectedCommand.Execute(args);
			}
		};
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.Property == ContentControl.ContentProperty && Content != null)
		{
			Assembly assembly = Content.GetType().Assembly;
			// 原厂排除 Apps.XmlParser 与 WindowsBase；本方参数行模型程序集为 SunEyeVision.SourceParameter。
			if (assembly.GetName().Name != "SunEyeVision.SourceParameter" && assembly.GetName().Name != "WindowsBase" && !UserTempConverter.ExternAssembly.Contains(assembly))
			{
				UserTempConverter.ExternAssembly.Add(assembly);
				string uriString = $"/{assembly.GetName().Name};component/DataTemplate/ParamUserControlDataTemplate.xaml";
				(Resources["userTempConverter"] as UserTempConverter).ResourceDictionary.MergedDictionaries.Add((ResourceDictionary)Application.LoadComponent(new Uri(uriString, UriKind.Relative)));
			}
		}
	}
}
