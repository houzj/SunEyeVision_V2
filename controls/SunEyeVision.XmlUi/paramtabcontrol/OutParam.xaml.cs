using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using SunEyeVision.Core;
using SunEyeVision.Localization;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.XmlUi.ParamTabControl;

public partial class OutParam : UserControl, INotifyPropertyChanged
{
    public delegate void AddVariableCompletedHandler(object sender, ObjectEventArgs e);

    // DataContext=ShellOutVarContainerA（原厂 ShellRun.xaml:82）：ItemsA / MaxItemCount /
    // HiddenCount / AddCommand 由容器提供，不再做控件层普通 DP。
    public static readonly DependencyProperty IsEditCodeProperty = DependencyProperty.Register(
        nameof(IsEditCode), typeof(bool), typeof(OutParam), new PropertyMetadata(false));
    public bool IsEditCode
    {
        get => (bool)GetValue(IsEditCodeProperty);
        set => SetValue(IsEditCodeProperty, value);
    }

    public static readonly DependencyProperty MoveUpCommandProperty = DependencyProperty.Register(
        nameof(MoveUpCommand), typeof(ICommand), typeof(OutParam), new PropertyMetadata(null));
    public ICommand MoveUpCommand
    {
        get => (ICommand)GetValue(MoveUpCommandProperty);
        set => SetValue(MoveUpCommandProperty, value);
    }

    public static readonly DependencyProperty MoveDownCommandProperty = DependencyProperty.Register(
        nameof(MoveDownCommand), typeof(ICommand), typeof(OutParam), new PropertyMetadata(null));
    public ICommand MoveDownCommand
    {
        get => (ICommand)GetValue(MoveDownCommandProperty);
        set => SetValue(MoveDownCommandProperty, value);
    }

    public static readonly DependencyProperty ItemsOrderKeyProperty = DependencyProperty.Register(
        nameof(ItemsOrderKey), typeof(string), typeof(OutParam), new PropertyMetadata("ItemsAIndexA-Out"));
    public string ItemsOrderKey
    {
        get => (string)GetValue(ItemsOrderKeyProperty);
        set => SetValue(ItemsOrderKeyProperty, value);
    }

    public static readonly DependencyProperty DisplayValueTypeKeyProperty = DependencyProperty.Register(
        nameof(DisplayValueTypeKey), typeof(string), typeof(OutParam), new PropertyMetadata("OutputValueTypes"));
    public string DisplayValueTypeKey
    {
        get => (string)GetValue(DisplayValueTypeKeyProperty);
        set => SetValue(DisplayValueTypeKeyProperty, value);
    }

    public static readonly DependencyProperty LoadItemsOrderCommandProperty = DependencyProperty.Register(
        nameof(LoadItemsOrderCommand), typeof(ICommand), typeof(OutParam), new PropertyMetadata(null));
    public ICommand LoadItemsOrderCommand
    {
        get => (ICommand)GetValue(LoadItemsOrderCommandProperty);
        set => SetValue(LoadItemsOrderCommandProperty, value);
    }

    public static readonly DependencyProperty LoadDisplayValueTypeCommandProperty = DependencyProperty.Register(
        nameof(LoadDisplayValueTypeCommand), typeof(ICommand), typeof(OutParam), new PropertyMetadata(null));
    public ICommand LoadDisplayValueTypeCommand
    {
        get => (ICommand)GetValue(LoadDisplayValueTypeCommandProperty);
        set => SetValue(LoadDisplayValueTypeCommandProperty, value);
    }

    public static readonly DependencyProperty SaveDisplayValueTypeCommandProperty = DependencyProperty.Register(
        nameof(SaveDisplayValueTypeCommand), typeof(ICommand), typeof(OutParam), new PropertyMetadata(null));
    public ICommand SaveDisplayValueTypeCommand
    {
        get => (ICommand)GetValue(SaveDisplayValueTypeCommandProperty);
        set => SetValue(SaveDisplayValueTypeCommandProperty, value);
    }

    // 条目级数据（CanDeleteA / ShellOutputVarA）是行模型 ShellScriptVarItem 上的
    // 普通 CLR 属性，XAML 直接 {Binding 属性名}，与原厂 OutParam.xaml 一致；不再注册附加 DP。

    public string _varname = "";
    public string _vartype = "";
    public string _varinitvalue = "";

    public string VarName
    {
        get => _varname;
        set
        {
            if (_varname != value)
            {
                _varname = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VarName)));
            }
        }
    }

    public string VarType
    {
        get => _vartype;
        set
        {
            if (_vartype != value)
            {
                _vartype = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VarType)));
            }
        }
    }

    public string VarInitValue
    {
        get => _varinitvalue;
        set
        {
            if (_varinitvalue != value)
            {
                _varinitvalue = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VarInitValue)));
            }
        }
    }

    public event AddVariableCompletedHandler AddVariableCompleted;
    public event PropertyChangedEventHandler PropertyChanged;

    // 原厂 ShellRun.OnLoad / OnUnload 注册结果回调时持有当前输出容器（ShellRun.xaml.cs:441/771）。
    private ShellModuleDynamicIO _boundResultContainer;

    public OutParam()
    {
        InitializeComponent();
        Loaded += OutParam_Loaded;
        Unloaded += OutParam_Unloaded;
    }

    private void OutParam_Loaded(object sender, RoutedEventArgs e)
    {
        LoadItemsOrderCommand?.Execute(ItemsOrderKey);
        LoadDisplayValueTypeCommand?.Execute(DisplayValueTypeKey);

        // 原厂 GetLatestResult 的输出段（ShellRun.xaml.cs:956-970）：打开页时用 IO 当前值回填。
        _boundResultContainer = DataContext as ShellModuleDynamicIO;
        if (_boundResultContainer != null)
        {
            ShellVariableResultHelper.RefreshOutputVars(_boundResultContainer.ItemsA.OfType<ShellDynamicIO>());
        }
        // 原厂 OnLoad 注册 OnModuleResultCallBack（ShellRun.xaml.cs:440-444）。
        SevSolution.OnModuleResultCallbackEvent += OnModuleResultCallback;
    }

    private void OutParam_Unloaded(object sender, RoutedEventArgs e)
    {
        SaveDisplayValueTypeCommand?.Execute(DisplayValueTypeKey);

        // 原厂 ShellControl_Unloaded 注销回调（ShellRun.xaml.cs:759-773）。
        SevSolution.OnModuleResultCallbackEvent -= OnModuleResultCallback;
        _boundResultContainer = null;
    }

    // 原厂 OnModuleResultCallBack（ShellRun.xaml.cs:780-786）：Dispatcher 上调用 GetRealResult 的输出段。
    private void OnModuleResultCallback(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data result)
    {
        ShellModuleDynamicIO container = _boundResultContainer;
        if (container == null)
        {
            return;
        }
        Dispatcher?.BeginInvoke(new Action(() =>
        {
            if (_boundResultContainer == container)
            {
                ShellVariableResultHelper.RefreshOutputVars(result, container.ItemsA.OfType<ShellDynamicIO>());
            }
        }));
    }

    private void RaisePropertyChangedEvent(string name)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    private void ParamSwitch_Click(object sender, RoutedEventArgs e)
    {
        if (ButEdit.IsChecked.Value)
        {
            ButEdit.Content = AppLocalizationService.GetLang("Lang_OK");
            editConCtrl.Visibility = Visibility.Visible;
            displayConCtrl.Visibility = Visibility.Collapsed;
        }
        else
        {
            SwitchToDisplay();
        }
    }

    public void SwitchToDisplay()
    {
        if (ButEdit.IsChecked == true)
        {
            ButEdit.IsChecked = false;
        }
        editConCtrl.Visibility = Visibility.Collapsed;
        displayConCtrl.Visibility = Visibility.Visible;
        AddVariableCompleted?.Invoke(ButEdit, new ObjectEventArgs { Param = 2 });
    }

    private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (sender is ScrollViewer scrollViewer)
        {
            double num = Math.Abs(e.Delta / 2);
            double num2 = e.Delta <= 0
                ? Math.Min(scrollViewer.ScrollableHeight, scrollViewer.VerticalOffset + num)
                : Math.Max(0.0, scrollViewer.VerticalOffset - num);
            if (num2 != scrollViewer.VerticalOffset)
            {
                scrollViewer.ScrollToVerticalOffset(num2);
                e.Handled = true;
            }
        }
    }

    private void TxtName_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Space && sender != null && sender is TextBox)
        {
            e.Handled = true;
        }
    }

    private void ButtonUp_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            MoveUpCommand?.Execute(button.Tag);
        }
    }

    private void ButtonDown_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            MoveDownCommand?.Execute(button.Tag);
        }
    }

    private void listInputVars_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (sender is ItemsControl current)
        {
            DependencyObject parent = LogicalTreeHelper.GetParent(LogicalTreeHelper.GetParent(current));
            if (parent is ScrollViewer scrollViewer)
            {
                scrollViewer.ScrollToEnd();
            }
        }
    }
}

// 原厂 ShellModuleControl.OutButtonEnableConverter 的逐行等价移植（仅命名空间中立化）。
public class OutButtonEnableConverter : IMultiValueConverter
{
    public static OutButtonEnableConverter Cvt = new OutButtonEnableConverter();

    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (int.TryParse(values[0]?.ToString(), out var result))
        {
            if (parameter?.ToString() == "Up" && int.TryParse(values[1]?.ToString(), out var result2))
            {
                return result - result2 >= 1;
            }
            if (parameter?.ToString() == "Down" && int.TryParse(values[1]?.ToString(), out var result3))
            {
                return result != result3 - 1;
            }
        }
        return false;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        return null;
    }
}
