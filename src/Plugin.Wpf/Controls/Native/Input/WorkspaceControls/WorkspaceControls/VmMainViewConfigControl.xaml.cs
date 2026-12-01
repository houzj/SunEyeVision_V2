using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.Base;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.ErrorCodes;
using SunEyeVision.SourceCommon.PlatformSDKCS;
using SunEyeVision.SourceCommon.Log;
using SunEyeVision.SourceModel.Model;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls;

/// <summary>
/// 主窗工作区宿主，按原厂 <c>VMControls.WPF.Release.VmMainViewConfigControl</c> 同构迁移。
/// </summary>
/// <remarks>
/// 证据：<c>ilspy</c> 反编译 <c>VMControls.WPF.Release.dll</c>（SHA-256 <c>1dd76c51…91332</c>，
/// MVID <c>60eb9c1d-902a-4e2f-8266-75e5c188c129</c>）→
/// <c>VMControls.WPF.Release/VmMainViewConfigControl.xaml</c>（4 行）与
/// <c>VmMainViewConfigControl.xaml.cs</c>（512 行）。
/// 行为逐项对齐：21 个方案回调订阅、遮罩/进度/加载标志、选中回填、单/多/部分流程绑定、
/// 工作区锁定与参数页可编辑、Win32 句柄转发、错误与告警弹窗。
/// 差异仅两处并已注明：基类改为 <see cref="UserControl"/>（原厂 <c>VMWpfUserControl</c> 只重写 DefaultStyleKey），
/// 以及构造函数不再调用 <c>TempVmSolution.Init()</c>（宿主启动阶段已完成一次初始化）。
/// </remarks>
public partial class VmMainViewConfigControl : UserControl, INotifyPropertyChanged, IBindSomeProcedures, IDisposable
{
	public static readonly DependencyProperty SelectedModuleProperty = DependencyProperty.Register(
		"SelectedModule", typeof(IVmModule), typeof(VmMainViewConfigControl), new PropertyMetadata(null));

	public static readonly DependencyProperty ZoomIndexProperty = DependencyProperty.Register(
		"ZoomIndex", typeof(double), typeof(VmMainViewConfigControl), new PropertyMetadata(1.0));

	public static readonly DependencyProperty IsLockWorkAreaProperty = DependencyProperty.Register(
		"IsLockWorkArea", typeof(bool), typeof(VmMainViewConfigControl), new PropertyMetadata(false));

	public static readonly DependencyProperty IsOpenParamsProperty = DependencyProperty.Register(
		"IsOpenParams", typeof(bool), typeof(VmMainViewConfigControl), new PropertyMetadata(false));

	public static readonly DependencyProperty IsShowProgressMaskProperty = DependencyProperty.Register(
		"IsShowProgressMask", typeof(bool), typeof(VmMainViewConfigControl), new PropertyMetadata(false));

	/// <summary>参数列表编辑状态属性。</summary>
	public static readonly DependencyProperty IsParamsEditStateProperty = DependencyProperty.Register(
		"IsParamsEditState", typeof(bool), typeof(VmMainViewConfigControl), new PropertyMetadata(true));

	private string[] proNameList;

	public IVmModule SelectedModule
	{
		get => (IVmModule)GetValue(SelectedModuleProperty);
		set => SetValue(SelectedModuleProperty, value);
	}

	/// <summary>缩放比例。</summary>
	public double ZoomIndex
	{
		get => (double)GetValue(ZoomIndexProperty);
		set => SetValue(ZoomIndexProperty, value);
	}

	/// <summary>是否锁定工作区。</summary>
	public bool IsLockWorkArea
	{
		get => (bool)GetValue(IsLockWorkAreaProperty);
		set => SetValue(IsLockWorkAreaProperty, value);
	}

	/// <summary>是否打开参数列表（内部使用）。</summary>
	public bool IsOpenParams
	{
		get => (bool)GetValue(IsOpenParamsProperty);
		set => SetValue(IsOpenParamsProperty, value);
	}

	public bool IsShowProgressMask
	{
		get => (bool)GetValue(IsShowProgressMaskProperty);
		set => SetValue(IsShowProgressMaskProperty, value);
	}

	/// <summary>参数列表编辑状态。</summary>
	public bool IsParamsEditState
	{
		get => (bool)GetValue(IsParamsEditStateProperty);
		set => SetValue(IsParamsEditStateProperty, value);
	}

	/// <summary>Winform 窗口句柄，转发给工作区内的参数配置控件。</summary>
	public IntPtr WinformHandle
	{
		get => (mainViewControl.ProcedureConfigUI as ProcedureConfigControl)?.WinformHandle ?? IntPtr.Zero;
		set
		{
			if (mainViewControl.ProcedureConfigUI is ProcedureConfigControl procedureConfigControl)
			{
				procedureConfigControl.WinformHandle = value;
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	/// <summary>选中变化，转发工作区的 <c>MainViewControl.SelectionChanged</c>。</summary>
	public event ToolItemGrid.GetToolItemBackgroudData SectionChanged;

	public VmMainViewConfigControl()
	{
		InitializeComponent();
		if (mainViewControl != null)
		{
			mainViewControl.Solution = VmSolution.Instance;
		}
		VmSolution.RestoreDefaultDisplay += VmSolution_RestoreDefaultDisplay;
		Loaded += VmMainViewConfigControl_Loaded;
		Unloaded += VmMainViewConfigControl_Unloaded;
	}

	public void NotifyPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private void VmMainViewConfigControl_Loaded(object sender, RoutedEventArgs e)
	{
		// 原厂先解绑再绑定，保证重复 Loaded 不会重复订阅。
		VmMainViewConfigControl_Unloaded(sender, e);
		VmSolution.OnSolutionLoadBeginCallBack += VmSolution_OnSolutionLoadBeginCallBack;
		VmSolution.OnSolutionLoadEndCallBack += VmSolution_OnEndCallBack;
		VmSolution.OnSolutionLoadProgressCallBack += VmSolution_OnSolutionLoadProgressCallBack;
		VmSolution.OnExecuteAfterLoadStart += VmSolution_OnExecuteAfterLoadStart;
		VmSolution.OnExecuteAfterLoadFinally += VmSolution_OnExecuteAfterLoadFinally;
		VmSolution.OnModelLoadWarn += VmSolution_OnModelLoadWarn;
		VmSolution.OnSolutionSaveBeginCallBack += VmSolution_OnProgressBeginCallBack;
		VmSolution.OnSolutionSaveEndCallBack += VmSolution_OnEndCallBack;
		VmSolution.OnSolutionSaveProgressCallBack += VmSolution_OnSolutionLoadProgressCallBack;
		VmSolution.OnProcessImportBeginCallBack += VmSolution_OnProgressBeginCallBack;
		VmSolution.OnProcessImportEndCallBack += VmSolution_OnEndCallBack;
		VmSolution.OnProcessImportProgressCallBack += VmSolution_OnSolutionLoadProgressCallBack;
		VmSolution.OnProcessExportBeginCallBack += VmSolution_OnProgressBeginCallBack;
		VmSolution.OnProcessExportProgressCallBack += VmSolution_OnSolutionLoadProgressCallBack;
		VmSolution.OnProcessExportEndCallBack += VmSolution_OnEndCallBack;
		VmSolution.OnProcedureUnRegister += VmSolution_OnProcedureUnRegister;
		VmSolution.OnGroupImportBeginCallBack += VmSolution_OnProgressBeginCallBack;
		VmSolution.OnGroupImportEndCallBack += VmSolution_OnEndCallBack;
		VmSolution.OnGroupImportProgressCallBack += VmSolution_OnSolutionLoadProgressCallBack;
		VmSolution.OnGroupExportBeginCallBack += VmSolution_OnProgressBeginCallBack;
		VmSolution.OnGroupExportEndCallBack += VmSolution_OnEndCallBack;
		VmSolution.OnGroupExportProgressCallBack += VmSolution_OnSolutionLoadProgressCallBack;
		if (mainViewControl == null)
		{
			return;
		}
		mainViewControl.SelectionChanged += MainViewControl_SelectionChanged;
		mainViewControl.Solution = VmSolution.Instance;
		if (proNameList != null)
		{
			if (proNameList.Length == 1)
			{
				BindSingleProcedure(proNameList[0]);
			}
			else if (proNameList.Length > 1)
			{
				((IBindSomeProcedures)this).BindSomeProcedures(proNameList.ToList());
			}
		}
	}

	private void VmSolution_RestoreDefaultDisplay(object sender, EventArgs e)
	{
		Dispatcher.Invoke(() =>
		{
			mainViewControl.Solution = VmSolution.Instance;
		});
	}

	private void VmMainViewConfigControl_Unloaded(object sender, RoutedEventArgs e)
	{
		VmSolution.OnSolutionLoadBeginCallBack -= VmSolution_OnSolutionLoadBeginCallBack;
		VmSolution.OnSolutionLoadEndCallBack -= VmSolution_OnEndCallBack;
		VmSolution.OnSolutionLoadProgressCallBack -= VmSolution_OnSolutionLoadProgressCallBack;
		VmSolution.OnExecuteAfterLoadStart -= VmSolution_OnExecuteAfterLoadStart;
		VmSolution.OnExecuteAfterLoadFinally -= VmSolution_OnExecuteAfterLoadFinally;
		VmSolution.OnModelLoadWarn -= VmSolution_OnModelLoadWarn;
		VmSolution.OnSolutionSaveBeginCallBack -= VmSolution_OnProgressBeginCallBack;
		VmSolution.OnSolutionSaveEndCallBack -= VmSolution_OnEndCallBack;
		VmSolution.OnSolutionSaveProgressCallBack -= VmSolution_OnSolutionLoadProgressCallBack;
		VmSolution.OnProcessImportBeginCallBack -= VmSolution_OnProgressBeginCallBack;
		VmSolution.OnProcessImportEndCallBack -= VmSolution_OnEndCallBack;
		VmSolution.OnProcessImportProgressCallBack -= VmSolution_OnSolutionLoadProgressCallBack;
		VmSolution.OnProcessExportBeginCallBack -= VmSolution_OnProgressBeginCallBack;
		VmSolution.OnProcessExportProgressCallBack -= VmSolution_OnSolutionLoadProgressCallBack;
		VmSolution.OnProcessExportEndCallBack -= VmSolution_OnEndCallBack;
		VmSolution.OnProcedureUnRegister -= VmSolution_OnProcedureUnRegister;
		VmSolution.OnGroupImportBeginCallBack -= VmSolution_OnProgressBeginCallBack;
		VmSolution.OnGroupImportEndCallBack -= VmSolution_OnEndCallBack;
		VmSolution.OnGroupImportProgressCallBack -= VmSolution_OnSolutionLoadProgressCallBack;
		VmSolution.OnGroupExportBeginCallBack -= VmSolution_OnProgressBeginCallBack;
		VmSolution.OnGroupExportEndCallBack -= VmSolution_OnEndCallBack;
		VmSolution.OnGroupExportProgressCallBack -= VmSolution_OnSolutionLoadProgressCallBack;
	}

	/// <summary>释放资源。</summary>
	public void Dispose()
	{
		VmMainViewConfigControl_Unloaded(null, null);
		VmSolution.RestoreDefaultDisplay -= VmSolution_RestoreDefaultDisplay;
		mainViewControl?.Dispose();
		Content = null;
	}

	private void VmSolution_OnExecuteAfterLoadFinally(object sender, EventArgs args)
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			IsShowProgressMask = false;
		}));
	}

	private void VmSolution_OnExecuteAfterLoadStart(object sender, EventArgs args)
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			if (mainViewControl != null)
			{
				IsShowProgressMask = true;
				mainViewControl.MaskMessage = SunEyeVision.Plugin.Wpf.Native.Common.Localization.AppLocalizationService.GetLang("Lang_CalculatorCInitial");
			}
		}));
	}

	private void VmSolution_OnSolutionLoadProgressCallBack(object sender, ObjectEventArgs args)
	{
		uint progress = (uint)args.Param;
		Dispatcher.BeginInvoke((Action)(() =>
		{
			if (mainViewControl != null)
			{
				mainViewControl.Progress = progress;
			}
		}));
	}

	private void VmSolution_OnEndCallBack(object sender, EndEventArgs e)
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			IsShowProgressMask = false;
			if (mainViewControl != null)
			{
				mainViewControl.MaskMessage = null;
				mainViewControl.IsLoadingFlag = false;
			}
			if (e != null && e.ErrorCode != 0 && e.ErrorCode != -536870093)
			{
				string text = SunEyeVision.Plugin.Wpf.Native.Common.Localization.AppLocalizationService.GetLang("errCode:") + $"{e.ErrorCode:X}" + "\r\n";
				text = text + SunEyeVision.Plugin.Wpf.Native.Common.Localization.AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(e.ErrorCode);
				HikMessageBox.Show(e.BoxTitle, text, MessageIcons.Error);
			}
		}));
	}

	private void VmSolution_OnProcedureUnRegister(object sender, ObjectEventArgs args)
	{
		uint id = (uint)args.Param;
		Dispatcher.Invoke(() =>
		{
			((IVmProcedure)(VmProcedure)VmSolution.Instance.Modules.FirstOrDefault((VmModule p) => p.ID == id))?.DeleteSelf();
		});
	}

	private void VmSolution_OnSolutionLoadBeginCallBack(object sender, ObjectEventArgs args)
	{
		string message = (string)args.Param;
		if (CVmObjectBase.GetIsSDKMode())
		{
			Dispatcher.Invoke(() =>
			{
				BindMultiProcedure();
			});
		}
		Dispatcher.BeginInvoke((Action)(() =>
		{
			if (mainViewControl != null)
			{
				IsShowProgressMask = true;
				mainViewControl.MaskMessage = message;
				mainViewControl.IsLoadingFlag = true;
			}
		}));
	}

	private void VmSolution_OnProgressBeginCallBack(object sender, ObjectEventArgs args)
	{
		string message = (string)args.Param;
		Dispatcher.BeginInvoke((Action)(() =>
		{
			if (mainViewControl != null)
			{
				IsShowProgressMask = true;
				mainViewControl.MaskMessage = message;
				mainViewControl.IsLoadingFlag = true;
			}
		}));
	}

	private void VmSolution_OnModelLoadWarn(object sender, ObjectEventArgs args)
	{
		string message = (string)args.Param;
		Dispatcher.BeginInvoke((Action)(() =>
		{
			HikMessageBox.Show(message, MessageIcons.Warning);
		}));
	}

	private void Instance_InstanceChanged(object sender, EventArgs e)
	{
		Dispatcher.Invoke(() =>
		{
			mainViewControl.Solution = VmSolution.Instance;
		});
	}

	private void MainViewControl_SelectionChanged(object sender, ObjectEventArgs e)
	{
		SetCurrentValue(SelectedModuleProperty, e.Param);
		SectionChanged?.Invoke(this, e);
	}

	/// <summary>根据流程名称绑定单流程。</summary>
	public void BindSingleProcedure(string name)
	{
		if (mainViewControl?.ProcedureConfigUI is ProcedureConfigControl procedureConfigControl)
		{
			procedureConfigControl.ShowSingleProcedure(name);
			proNameList = null;
		}
		else
		{
			proNameList = new string[1] { name };
		}
	}

	/// <summary>绑定多流程。</summary>
	public void BindMultiProcedure()
	{
		if (mainViewControl?.ProcedureConfigUI is ProcedureConfigControl procedureConfigControl)
		{
			procedureConfigControl.ShowMultiProcedure();
		}
		proNameList = null;
	}

	/// <summary>绑定部分流程。</summary>
	void IBindSomeProcedures.BindSomeProcedures(List<string> nameList)
	{
		if (mainViewControl?.ProcedureConfigUI is ProcedureConfigControl procedureConfigControl)
		{
			procedureConfigControl.ShowSomeProcedure(nameList);
			proNameList = null;
		}
		else
		{
			proNameList = nameList.ToArray();
		}
	}

	/// <summary>锁定工作区。</summary>
	public void LockWorkArea()
	{
		IsLockWorkArea = true;
	}

	/// <summary>解除锁定工作区。</summary>
	public void UnlockWorkArea()
	{
		IsLockWorkArea = false;
	}

	/// <summary>流程、Group 运行参数页中的添加、删除、编辑按钮是否可见。</summary>
	public void SetParamTabEditable(bool isEditable)
	{
		IsParamsEditState = isEditable;
	}

	/// <summary>初始化（COM 组件）。</summary>
	public long GetBaseHandle()
	{
		if (VmSolution.Instance == null)
		{
			return 0L;
		}
		return VmSolution.Instance.BaseHandle.ToInt64();
	}
}
