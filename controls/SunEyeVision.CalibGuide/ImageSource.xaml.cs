using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.Log;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.Wpf.Base;
using SunEyeVision.Controls.Wpf.GlobalUI;

namespace SunEyeVision.CalibGuide;

public partial class ImageSource : UserControl, INotifyPropertyChanged, IComponentConnector
{
	public static readonly DependencyProperty IsConfigOKProperty = DependencyProperty.Register("IsConfigOK", typeof(bool), typeof(ImageSource), new PropertyMetadata(false));

	public bool IsConfigOK
	{
		get
		{
			return (bool)GetValue(IsConfigOKProperty);
		}
		set
		{
			SetValue(IsConfigOKProperty, value);
		}
	}

	public ISevProcedure CurrentDiagram { get; set; } = null;

	public object Owner { get; set; } = null;

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string proName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(proName));
		}
	}

	public ImageSource()
	{
		InitializeComponent();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		List<SevModule> list = SevSolution.Instance.Modules.ToList();
		foreach (SevModule item in list)
		{
			if (item.StrModuleName == "GlobalCameraModule" && !GlobalCameraManager.Instance.ItemsA.Contains(item))
			{
				GlobalCameraManager.Instance.ItemsA.Add(item);
			}
		}
		List<SevModule> list2 = GlobalCameraManager.Instance.ItemsA.ToList();
		foreach (SevModule item2 in list2)
		{
			if (!SevSolution.Instance.Modules.Contains(item2))
			{
				GlobalCameraManager.Instance.ItemsA.Remove(item2);
				GlobalCameraManager.Instance.CurDeviceA = null;
			}
		}
		GlobalCameraDlg globalCameraDlg = new GlobalCameraDlg();
		GlobalCameraManager.Instance.GetAuthority();
		globalCameraDlg.ShowDialog();
	}

	private void Button_Click_1(object sender, RoutedEventArgs e)
	{
		OpenConfigWindow("ImageSourceModule");
	}

	private void Button_Click_2(object sender, RoutedEventArgs e)
	{
		OpenConfigWindow("ImageSourceModule", 2);
	}

	private void Button_Click_3(object sender, RoutedEventArgs e)
	{
		OpenConfigWindow("ImageSourceModule", 2, 1);
	}

	protected void OpenConfigWindow(string moduleName, int num = 1, int index = 0)
	{
		LogHelper.objLog.Info($"Try to open config window, modulename={moduleName},totalmodulecount={num},index={index}");
		if (num <= 0 || num <= index)
		{
			LogHelper.objLog.Error("Index error.");
			return;
		}
		if (CurrentDiagram == null)
		{
			LogHelper.objLog.Error("CurrentDiagram empty.");
			return;
		}
		List<ISevModule> list = (from a in CurrentDiagram.Children.OfType<ISevModule>()
			where a.ModuleTypeName.Equals(moduleName)
			select a).ToList();
		if (list == null || list.Count != num)
		{
			LogHelper.objLog.Error($"Module found error,count={list?.Count}.");
			return;
		}
		ISevModule vmModule = list[index];
		if (vmModule == null)
		{
			LogHelper.objLog.Error("Module not found.");
			return;
		}
		LogHelper.objLog.Info($"Find module,id={vmModule.ID}.");
		if (Owner == null || !(Owner is DiagramArea diagramArea))
		{
			LogHelper.objLog.Error("Owner not found or type error.");
			return;
		}
		diagramArea.SelectedItem = vmModule;
		diagramArea.ConfigParamsCommand.Execute(vmModule);
		LogHelper.objLog.Info("Open config window done.");
	}
}
