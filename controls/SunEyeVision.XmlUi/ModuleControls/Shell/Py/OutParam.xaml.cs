using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.Localization;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.XmlUi.ModuleControls.Shell.Py;

/// <summary>
/// 原厂 PyShellModuleControl/OutParam.xaml.cs（167 行）整文件迁移，方法体逐行照搬。
/// 改动仅限命名空间/类型名（Apps.* → SunEyeVision.*）。与原厂声明相比仅省去
/// IComponentConnector / IStyleConnector 两个接口（XAML 编译器已在 OutParam.g.cs 声明）。
/// SwitchToDisplay 里的 Param=2 与原厂一致（PyShellRun.AddVariableCompleted 只对 1 有分支）。
/// </summary>
public partial class OutParam : UserControl, INotifyPropertyChanged
{
	public delegate void AddVariableCompletedHandler(object sender, ObjectEventArgs e);

	public string _varname = "";

	public string _vartype = "";

	public string _varinitvalue = "";

	public string VarName
	{
		get
		{
			return _varname;
		}
		set
		{
			if (_varname != value)
			{
				_varname = value;
				if (PropertyChanged != null)
				{
					PropertyChanged(this, new PropertyChangedEventArgs("VarName"));
				}
			}
		}
	}

	public string VarType
	{
		get
		{
			return _vartype;
		}
		set
		{
			if (_vartype != value)
			{
				_vartype = value;
				if (PropertyChanged != null)
				{
					PropertyChanged(this, new PropertyChangedEventArgs("VarType"));
				}
			}
		}
	}

	public string VarInitValue
	{
		get
		{
			return _varinitvalue;
		}
		set
		{
			if (_varinitvalue != value)
			{
				_varinitvalue = value;
				if (PropertyChanged != null)
				{
					PropertyChanged(this, new PropertyChangedEventArgs("VarInitValue"));
				}
			}
		}
	}

	public event AddVariableCompletedHandler AddVariableCompleted;

	public event PropertyChangedEventHandler PropertyChanged;

	public OutParam()
	{
		InitializeComponent();
		Loaded += OutParam_Loaded;
		Unloaded += OutParam_Unloaded;
	}

	private void OutParam_Loaded(object sender, RoutedEventArgs e)
	{
		if (DataContext is ShellModuleDynamicIO shellModuleDynamicIO)
		{
			shellModuleDynamicIO.LoadDisplayValueType("OutputValueTypes");
		}
	}

	private void OutParam_Unloaded(object sender, RoutedEventArgs e)
	{
		if (DataContext is ShellModuleDynamicIO shellModuleDynamicIO)
		{
			shellModuleDynamicIO.SaveDisplayValueType("OutputValueTypes");
		}
	}

	private void RaisePropertyChangedEvent(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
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
		if (AddVariableCompleted != null)
		{
			ObjectEventArgs e = new ObjectEventArgs();
			e.Param = 2;
			AddVariableCompleted(ButEdit, e);
		}
	}

	private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (sender is ScrollViewer scrollViewer)
		{
			double num = Math.Abs(e.Delta / 2);
			double num2 = 0.0;
			num2 = ((e.Delta <= 0) ? Math.Min(scrollViewer.ScrollableHeight, scrollViewer.VerticalOffset + num) : Math.Max(0.0, scrollViewer.VerticalOffset - num));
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
}
