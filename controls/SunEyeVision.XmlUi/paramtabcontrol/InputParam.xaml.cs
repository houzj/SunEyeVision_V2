using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Linq;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Localization;
using SunEyeVision.UIHelper.Extern;

namespace SunEyeVision.XmlUi.ParamTabControl;

public partial class InputParam : UserControl, INotifyPropertyChanged
{
    public delegate void AddVariableCompletedHandler(object sender, ObjectEventArgs e);

    // DataContext=ShellInVarContainerA（原厂 ShellRun.xaml:74）：ItemsA / MaxItemCount / AddCommand
    // 由容器提供，不再做控件层普通 DP。
    public static readonly DependencyProperty IsEditCodeProperty = DependencyProperty.Register(
        nameof(IsEditCode), typeof(bool), typeof(InputParam), new PropertyMetadata(false));
    public bool IsEditCode
    {
        get => (bool)GetValue(IsEditCodeProperty);
        set => SetValue(IsEditCodeProperty, value);
    }

    public static readonly DependencyProperty MoveUpCommandProperty = DependencyProperty.Register(
        nameof(MoveUpCommand), typeof(ICommand), typeof(InputParam), new PropertyMetadata(null));
    public ICommand MoveUpCommand
    {
        get => (ICommand)GetValue(MoveUpCommandProperty);
        set => SetValue(MoveUpCommandProperty, value);
    }

    public static readonly DependencyProperty MoveDownCommandProperty = DependencyProperty.Register(
        nameof(MoveDownCommand), typeof(ICommand), typeof(InputParam), new PropertyMetadata(null));
    public ICommand MoveDownCommand
    {
        get => (ICommand)GetValue(MoveDownCommandProperty);
        set => SetValue(MoveDownCommandProperty, value);
    }

    public static readonly DependencyProperty ItemsOrderKeyProperty = DependencyProperty.Register(
        nameof(ItemsOrderKey), typeof(string), typeof(InputParam), new PropertyMetadata("ItemsAIndexA-In"));
    public string ItemsOrderKey
    {
        get => (string)GetValue(ItemsOrderKeyProperty);
        set => SetValue(ItemsOrderKeyProperty, value);
    }

    public static readonly DependencyProperty DisplayValueTypeKeyProperty = DependencyProperty.Register(
        nameof(DisplayValueTypeKey), typeof(string), typeof(InputParam), new PropertyMetadata("InputValueTypes"));
    public string DisplayValueTypeKey
    {
        get => (string)GetValue(DisplayValueTypeKeyProperty);
        set => SetValue(DisplayValueTypeKeyProperty, value);
    }

    public static readonly DependencyProperty LoadItemsOrderCommandProperty = DependencyProperty.Register(
        nameof(LoadItemsOrderCommand), typeof(ICommand), typeof(InputParam), new PropertyMetadata(null));
    public ICommand LoadItemsOrderCommand
    {
        get => (ICommand)GetValue(LoadItemsOrderCommandProperty);
        set => SetValue(LoadItemsOrderCommandProperty, value);
    }

    public static readonly DependencyProperty LoadDisplayValueTypeCommandProperty = DependencyProperty.Register(
        nameof(LoadDisplayValueTypeCommand), typeof(ICommand), typeof(InputParam), new PropertyMetadata(null));
    public ICommand LoadDisplayValueTypeCommand
    {
        get => (ICommand)GetValue(LoadDisplayValueTypeCommandProperty);
        set => SetValue(LoadDisplayValueTypeCommandProperty, value);
    }

    public static readonly DependencyProperty SaveDisplayValueTypeCommandProperty = DependencyProperty.Register(
        nameof(SaveDisplayValueTypeCommand), typeof(ICommand), typeof(InputParam), new PropertyMetadata(null));
    public ICommand SaveDisplayValueTypeCommand
    {
        get => (ICommand)GetValue(SaveDisplayValueTypeCommandProperty);
        set => SetValue(SaveDisplayValueTypeCommandProperty, value);
    }

    // 条目级数据（CanDeleteA / FilterSelecter / ShellInputVarA）是行模型 ShellScriptVarItem 上的
    // 普通 CLR 属性，XAML 直接 {Binding 属性名}，与原厂 InputParam.xaml 一致；不再注册附加 DP。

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

    public InputParam()
    {
        InitializeComponent();
        Loaded += InputParam_Loaded;
        Unloaded += InputParam_Unloaded;
    }

    private SunEyeVision.XmlParser.ParamTab.ShellModuleDynamicIO? _boundResultContainer;

    private void InputParam_Loaded(object sender, RoutedEventArgs e)
    {
        LoadItemsOrderCommand?.Execute(ItemsOrderKey);
        LoadDisplayValueTypeCommand?.Execute(DisplayValueTypeKey);

        // 原厂 GetLatestResult 的输入段（ShellRun.xaml.cs:444/796 调用，:905-955 方法体）：
        // 打开页时回填输入行，并注册结果回调（原厂 OnLoad 注册 ShellRun.xaml.cs:440-444）。
        _boundResultContainer = DataContext as SunEyeVision.XmlParser.ParamTab.ShellModuleDynamicIO;
        if (_boundResultContainer != null)
        {
            SunEyeVision.XmlParser.ParamTab.ShellVariableResultHelper.RefreshInputVars(null, _boundResultContainer.ItemsA.OfType<SunEyeVision.XmlParser.ParamTab.ShellDynamicIO>());
        }
        SevSolution.OnModuleResultCallbackEvent += OnModuleResultCallback;
    }

    private void InputParam_Unloaded(object sender, RoutedEventArgs e)
    {
        SaveDisplayValueTypeCommand?.Execute(DisplayValueTypeKey);
        SevSolution.OnModuleResultCallbackEvent -= OnModuleResultCallback;
        _boundResultContainer = null;
    }

    // 原厂 OnModuleResultCallBack（ShellRun.xaml.cs:780-786）：Dispatcher 上刷输入段。
    private void OnModuleResultCallback(SunEyeVision.PlatformSDKCS.ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data result)
    {
        SunEyeVision.XmlParser.ParamTab.ShellModuleDynamicIO container = _boundResultContainer;
        if (container == null)
        {
            return;
        }
        Dispatcher?.BeginInvoke(new Action(() =>
        {
            if (_boundResultContainer == container)
            {
                SunEyeVision.XmlParser.ParamTab.ShellVariableResultHelper.RefreshInputVars(result, container.ItemsA.OfType<SunEyeVision.XmlParser.ParamTab.ShellDynamicIO>());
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
        AddVariableCompleted?.Invoke(ButEdit, new ObjectEventArgs { Param = 1 });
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

    private void ContentControl_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Back || e.Key == Key.Delete || e.Key == Key.Left || e.Key == Key.Right || e.Key == Key.Home || e.Key == Key.End)
        {
            return;
        }
        try
        {
            object dataContext = (sender as ContentControl)?.DataContext;
            TextBox textBox = e.OriginalSource as TextBox;
            if (dataContext == null || textBox == null)
            {
                e.Handled = true;
                return;
            }
            string valueTypeA = GetValueTypeA(dataContext);
            string text = textBox.Text;
            switch (valueTypeA)
            {
                case "int":
                    if (string.IsNullOrWhiteSpace(text))
                    {
                        if (!IsPlusOrMinus(e.Key) && !IsNumber(e.Key))
                        {
                            e.Handled = true;
                        }
                    }
                    else if (!IsNumber(e.Key))
                    {
                        if (textBox.CaretIndex == 0 && text[0] != '+' && text[0] != '-' && IsPlusOrMinus(e.Key))
                        {
                            e.Handled = false;
                        }
                        else
                        {
                            e.Handled = true;
                        }
                    }
                    break;
                case "float":
                    if (string.IsNullOrWhiteSpace(text))
                    {
                        if (!IsPlusOrMinus(e.Key) && !IsNumber(e.Key))
                        {
                            e.Handled = true;
                        }
                    }
                    else if (!IsNumber(e.Key))
                    {
                        if (textBox.CaretIndex == 0 && text[0] != '+' && text[0] != '-' && IsPlusOrMinus(e.Key))
                        {
                            e.Handled = false;
                        }
                        else if (textBox.CaretIndex > 0 && textBox.CaretIndex <= textBox.Text.Length && !text.Contains(".") && IsDecimal(e.Key))
                        {
                            e.Handled = false;
                        }
                        else
                        {
                            e.Handled = true;
                        }
                    }
                    break;
                case "string":
                    if (!IsUnderline(e.Key) && !IsNumberOrLetter(e.Key))
                    {
                        e.Handled = true;
                    }
                    break;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private static string GetValueTypeA(object dataContext)
    {
        PropertyInfo property = dataContext.GetType().GetProperty("ValueTypeA");
        return property?.GetValue(dataContext, null) as string;
    }

    private bool IsNumber(Key key)
    {
        bool flag = (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift;
        if ((key >= Key.NumPad0 && key <= Key.NumPad9) || (key >= Key.D0 && key <= Key.D9 && !flag))
        {
            return true;
        }
        return false;
    }

    private bool IsNumberOrLetter(Key key)
    {
        if (IsNumber(key) || (key >= Key.A && key <= Key.Z))
        {
            return true;
        }
        return false;
    }

    private bool IsPlusOrMinus(Key key)
    {
        bool flag = (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift;
        if (key == Key.Add || key == Key.Subtract || ((key == Key.OemPlus) & flag) || (key == Key.OemMinus && !flag))
        {
            return true;
        }
        return false;
    }

    private bool IsDecimal(Key key)
    {
        if ((Keyboard.Modifiers & ModifierKeys.Shift) != ModifierKeys.Shift && (key == Key.Decimal || key == Key.OemPeriod))
        {
            return true;
        }
        return false;
    }

    private bool IsQuotes(Key key)
    {
        if ((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift && key == Key.Oem7)
        {
            return true;
        }
        return false;
    }

    private bool IsUnderline(Key key)
    {
        if ((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift && key == Key.OemMinus)
        {
            return true;
        }
        return false;
    }

    private void mouseRightBtnDown(object sender, MouseButtonEventArgs e)
    {
        TextBox parentObject = GetParentObject<TextBox>((DependencyObject)e.OriginalSource, 1);
        if (parentObject != null)
        {
            parentObject.ContextMenu = null;
        }
    }

    public T GetParentObject<T>(DependencyObject obj, int level) where T : FrameworkElement
    {
        DependencyObject parent = VisualTreeHelper.GetParent(obj);
        int num = 0;
        while (parent != null)
        {
            if (parent is T)
            {
                num++;
                if (num == level)
                {
                    return (T)parent;
                }
            }
            parent = VisualTreeHelper.GetParent(parent);
        }
        return null;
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
        if (!(sender is ItemsControl current))
        {
            return;
        }
        DependencyObject parent = LogicalTreeHelper.GetParent(LogicalTreeHelper.GetParent(current));
        if (parent is ScrollViewer scrollViewer)
        {
            scrollViewer.ScrollToEnd();
            if (e.NewSize.Height < e.PreviousSize.Height)
            {
                scrollViewer.ScrollToRightEnd();
            }
        }
    }
}

// 原厂 ShellModuleControl.ButtonEnableConverter 的逐行等价移植（仅命名空间中立化）。
public class ButtonEnableConverter : IMultiValueConverter
{
    public static ButtonEnableConverter Cvt = new ButtonEnableConverter();

    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (int.TryParse(values[0]?.ToString(), out var result))
        {
            if (parameter?.ToString() == "Up")
            {
                return result >= 1;
            }
            if (parameter?.ToString() == "Down" && int.TryParse(values[1]?.ToString(), out var result2))
            {
                return result != result2 - 1;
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
