using System.Collections;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.BaseData;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.ModuleControl;

public class FeatureMatchConfigPanal : Control, INotifyPropertyChanged
{
	public static readonly DependencyProperty ParentNodeProperty;

	public static readonly DependencyProperty DecorateProperty;

	public static readonly DependencyProperty SourceProperty;

	protected bool needSaveModelData = false;

	public static readonly DependencyProperty ItemsDataProperty;

	public static readonly DependencyProperty SelectedItemProperty;

	protected bool hasSavedUIData = false;

	public object ParentNode
	{
		get
		{
			return GetValue(ParentNodeProperty);
		}
		set
		{
			SetValue(ParentNodeProperty, value);
		}
	}

	public object Decorate
	{
		get
		{
			return GetValue(DecorateProperty);
		}
		set
		{
			SetValue(DecorateProperty, value);
		}
	}

	public IParamsConfig Source
	{
		get
		{
			return (IParamsConfig)GetValue(SourceProperty);
		}
		set
		{
			SetValue(SourceProperty, value);
		}
	}

	public virtual IParamsConfig OwnerModuleParam { get; protected set; }

	public virtual ISevModule OwnerModule { get; protected set; }

	public IList ItemsData
	{
		get
		{
			return (IList)GetValue(ItemsDataProperty);
		}
		set
		{
			SetValue(ItemsDataProperty, value);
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

	public NonOfParamHandler EditModelMethod
	{
		get
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected Obj, but got Unknown
			return EditModel;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	static FeatureMatchConfigPanal()
	{
		ParentNodeProperty = DependencyProperty.Register("ParentNode", typeof(object), typeof(FeatureMatchConfigPanal), new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsMeasure));
		DecorateProperty = DependencyProperty.Register("Decorate", typeof(object), typeof(FeatureMatchConfigPanal), new PropertyMetadata(null));
		SourceProperty = DependencyProperty.Register("Source", typeof(IParamsConfig), typeof(FeatureMatchConfigPanal), new PropertyMetadata(null, OnSourceChanged));
		ItemsDataProperty = DependencyProperty.Register("ItemsData", typeof(IList), typeof(FeatureMatchConfigPanal), new PropertyMetadata(null));
		// 原厂 VM.ModuleControl/FeatureMatchConfigPanal.cs:166-176 把 ListView.SelectionChanged
		// （featurematchconfigpanal.xaml:104-105）接到 ModelListSelectionChangedCommand，
		// 命令体 :849-852 只做 RefreshPreviewPanel()。本侧宿主已 DataTemplate 化，
		// 以 SelectedItem DP 的 PropertyChanged 回调承接同一条链路：SelectedItem 一旦变更
		// （ListView TwoWay 绑定或 Decorate.SelectedModel 程序化赋值）即刷新模板预览。
		SelectedItemProperty = DependencyProperty.Register("SelectedItem", typeof(object), typeof(FeatureMatchConfigPanal), new PropertyMetadata(null, OnSelectedItemChanged));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FeatureMatchConfigPanal), new FrameworkPropertyMetadata(typeof(FeatureMatchConfigPanal)));
	}

	/// <summary>
	/// 原厂 ModelListSelectionChangedCommandExcute(.tmp/decomp/VM.ModuleControl/VM.ModuleControl/
	/// FeatureMatchConfigPanal.cs:849-852) → RefreshPreviewPanel() 等价链路。
	/// 本族预览源落在 Decorate.SelectedModel/ImageSource（FeatureMatchCommonControl 反编译版），
	/// 故按原厂新版 SelectedModel setter 的做法使缓存失效并通知 ImageSource。
	/// </summary>
	private static void OnSelectedItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FeatureMatchConfigPanal featureMatchConfigPanal = d as FeatureMatchConfigPanal;
		FeaturepatMatchConfigPanalDataDecorate decorate = featureMatchConfigPanal?.Decorate as FeaturepatMatchConfigPanalDataDecorate;
		if (decorate != null)
		{
			decorate.RefreshPreviewPanel();
		}
	}

	private static void OnSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FeatureMatchConfigPanal featureMatchConfigPanal = d as FeatureMatchConfigPanal;
		IParamsConfig paramsConfig = e.OldValue as IParamsConfig;
		IParamsConfig paramsConfig2 = (featureMatchConfigPanal.OwnerModuleParam = e.NewValue as IParamsConfig);
		if (paramsConfig2 is ISevModule ownerModule)
		{
			featureMatchConfigPanal.OwnerModule = ownerModule;
		}
	}

	public FeatureMatchConfigPanal()
	{
		needSaveModelData = false;
	}

	private void EditModel()
	{
	}
}
