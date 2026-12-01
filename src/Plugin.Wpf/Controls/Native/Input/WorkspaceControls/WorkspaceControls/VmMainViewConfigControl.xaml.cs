using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using SunEyeVision.SourceCommon.Log;
using SunEyeVision.SourceModel.Model;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls;

/// <summary>
/// 主窗工作区宿主，同构对应原厂 <c>VMControls.WPF.Release.VmMainViewConfigControl</c>
/// （token 0x02000005：6 个依赖属性、<c>SectionChanged</c> 事件、48 个方法，基类 <c>VMWpfUserControl</c>）。
/// </summary>
/// <remarks>
/// 原厂该类型是主窗绑定与工作区之间的唯一接缝：向主窗暴露选中模块/缩放/锁定/参数页状态，
/// 向上抛选中变化（<c>SectionChanged</c>），向下持有工作区并订阅方案加载与执行回调。
/// 本实现按同一职责重组；未迁移的能力显式报错，不静默降级。
/// </remarks>
public partial class VmMainViewConfigControl : UserControl, INotifyPropertyChanged, IBindSomeProcedures, IDisposable
{
	/// <summary>选中模块（与原厂 <c>SelectedModuleProperty</c> 0x0400000a 对应）。</summary>
	public static readonly DependencyProperty SelectedModuleProperty = DependencyProperty.Register(
		"SelectedModule", typeof(IVmModule), typeof(VmMainViewConfigControl), new PropertyMetadata(null, OnSelectedModuleChanged));

	/// <summary>工作区缩放级别（原厂 <c>ZoomIndexProperty</c> 0x0400000b）。</summary>
	public static readonly DependencyProperty ZoomIndexProperty = DependencyProperty.Register(
		"ZoomIndex", typeof(double), typeof(VmMainViewConfigControl), new PropertyMetadata(1.0));

	/// <summary>工作区锁定（原厂 <c>IsLockWorkAreaProperty</c> 0x0400000c）。</summary>
	public static readonly DependencyProperty IsLockWorkAreaProperty = DependencyProperty.Register(
		"IsLockWorkArea", typeof(bool), typeof(VmMainViewConfigControl), new PropertyMetadata(false));

	/// <summary>参数页展开（原厂 <c>IsOpenParamsProperty</c> 0x0400000d，双向）。</summary>
	public static readonly DependencyProperty IsOpenParamsProperty = DependencyProperty.Register(
		"IsOpenParams", typeof(bool), typeof(VmMainViewConfigControl), new PropertyMetadata(false));

	/// <summary>进度遮罩（原厂 <c>IsShowProgressMaskProperty</c> 0x0400000e；主窗标题栏按钮按它取反）。</summary>
	public static readonly DependencyProperty IsShowProgressMaskProperty = DependencyProperty.Register(
		"IsShowProgressMask", typeof(bool), typeof(VmMainViewConfigControl), new PropertyMetadata(false));

	/// <summary>参数编辑态（原厂 <c>IsParamsEditStateProperty</c> 0x0400000f）。</summary>
	public static readonly DependencyProperty IsParamsEditStateProperty = DependencyProperty.Register(
		"IsParamsEditState", typeof(bool), typeof(VmMainViewConfigControl), new PropertyMetadata(true));

	private string[] proNameList = Array.Empty<string>();

	private bool _eventsHooked;

	public VmMainViewConfigControl()
	{
		InitializeComponent();
		Loaded += VmMainViewConfigControl_Loaded;
		Unloaded += VmMainViewConfigControl_Unloaded;
	}

	/// <summary>选中模块变化事件，对应原厂 <c>MainViewControl_SelectionChanged</c> → <c>SectionChanged</c>。</summary>
	public event EventHandler SectionChanged;

	public event PropertyChangedEventHandler PropertyChanged;

	/// <summary>底层窗口句柄（原厂 <c>get_WinformHandle</c>/<c>set_WinformHandle</c>）。</summary>
	public IntPtr WinformHandle { get; set; }

	public IVmModule SelectedModule
	{
		get => (IVmModule)GetValue(SelectedModuleProperty);
		set => SetValue(SelectedModuleProperty, value);
	}

	public double ZoomIndex
	{
		get => (double)GetValue(ZoomIndexProperty);
		set => SetValue(ZoomIndexProperty, value);
	}

	public bool IsLockWorkArea
	{
		get => (bool)GetValue(IsLockWorkAreaProperty);
		set => SetValue(IsLockWorkAreaProperty, value);
	}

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

	public bool IsParamsEditState
	{
		get => (bool)GetValue(IsParamsEditStateProperty);
		set => SetValue(IsParamsEditStateProperty, value);
	}

	/// <summary>锁定工作区（原厂 <c>LockWorkArea</c>）。</summary>
	public void LockWorkArea()
	{
		IsLockWorkArea = true;
	}

	/// <summary>解锁工作区（原厂 <c>UnlockWorkArea</c>）。</summary>
	public void UnlockWorkArea()
	{
		IsLockWorkArea = false;
	}

	/// <summary>设置参数页是否可编辑（原厂 <c>SetParamTabEditable</c>）。</summary>
	public void SetParamTabEditable(bool editable)
	{
		IsParamsEditState = editable;
	}

	/// <summary>取底层窗口句柄（原厂 <c>GetBaseHandle</c>）。</summary>
	public IntPtr GetBaseHandle()
	{
		if (WinformHandle != IntPtr.Zero)
		{
			return WinformHandle;
		}
		Window window = Window.GetWindow(this);
		return window == null ? IntPtr.Zero : new WindowInteropHelper(window).Handle;
	}

	/// <summary>
	/// 绑定部分流程（原厂 <c>IBindSomeProcedures.BindSomeProcedures</c>）。
	/// 原厂按流程名子集切换工作区显示；本方工作区当前直连 <c>Solution.Children</c>，尚无按名过滤能力，
	/// 因此显式报错而不是按全量显示冒充成功。
	/// </summary>
	public void BindSomeProcedures(List<string> nameList)
	{
		proNameList = nameList == null ? Array.Empty<string>() : nameList.ToArray();
		throw new NotSupportedException("多流程子集绑定尚未迁移：工作区暂不支持按流程名过滤显示。");
	}

	public void Dispose()
	{
		UnhookEvents();
	}

	private void VmMainViewConfigControl_Loaded(object sender, RoutedEventArgs e)
	{
		mainViewControl.Solution = VmSolution.Instance;
		mainViewControl.SelectionChanged += MainViewControl_SelectionChanged;
		HookEvents();
	}

	private void VmMainViewConfigControl_Unloaded(object sender, RoutedEventArgs e)
	{
		mainViewControl.SelectionChanged -= MainViewControl_SelectionChanged;
		UnhookEvents();
	}

	private void HookEvents()
	{
		if (_eventsHooked)
		{
			return;
		}
		_eventsHooked = true;
		VmSolution.InstanceChanged += Instance_InstanceChanged;
		VmSolution.OnSolutionLoadBeginCallBack += VmSolution_OnSolutionLoadBeginCallBack;
		VmSolution.OnSolutionLoadProgressCallBack += VmSolution_OnSolutionLoadProgressCallBack;
		VmSolution.OnExecuteAfterLoadStart += VmSolution_OnExecuteAfterLoadStart;
		VmSolution.OnExecuteAfterLoadFinally += VmSolution_OnExecuteAfterLoadFinally;
		VmSolution.OnModelLoadWarn += VmSolution_OnModelLoadWarn;
		VmSolution.OnProcedureUnRegister += VmSolution_OnProcedureUnRegister;
	}

	private void UnhookEvents()
	{
		if (!_eventsHooked)
		{
			return;
		}
		_eventsHooked = false;
		VmSolution.InstanceChanged -= Instance_InstanceChanged;
		VmSolution.OnSolutionLoadBeginCallBack -= VmSolution_OnSolutionLoadBeginCallBack;
		VmSolution.OnSolutionLoadProgressCallBack -= VmSolution_OnSolutionLoadProgressCallBack;
		VmSolution.OnExecuteAfterLoadStart -= VmSolution_OnExecuteAfterLoadStart;
		VmSolution.OnExecuteAfterLoadFinally -= VmSolution_OnExecuteAfterLoadFinally;
		VmSolution.OnModelLoadWarn -= VmSolution_OnModelLoadWarn;
		VmSolution.OnProcedureUnRegister -= VmSolution_OnProcedureUnRegister;
	}

	private void Instance_InstanceChanged(object sender, EventArgs e)
	{
		mainViewControl.Solution = VmSolution.Instance;
	}

	private void VmSolution_OnSolutionLoadBeginCallBack(object sender, ObjectEventArgs args)
	{
		IsShowProgressMask = true;
	}

	private void VmSolution_OnSolutionLoadProgressCallBack(object sender, ObjectEventArgs args)
	{
		// 原厂用该回调推进加载进度遮罩；具体百分比口径待实机核对，这里只维持遮罩状态。
		IsShowProgressMask = true;
	}

	private void VmSolution_OnExecuteAfterLoadStart(object sender, EventArgs e)
	{
		IsShowProgressMask = true;
	}

	private void VmSolution_OnExecuteAfterLoadFinally(object sender, EventArgs e)
	{
		IsShowProgressMask = false;
	}

	private void VmSolution_OnModelLoadWarn(object sender, ObjectEventArgs args)
	{
		LogHelper.Info("模型加载告警：" + args?.Param);
	}

	private void VmSolution_OnProcedureUnRegister(object sender, ObjectEventArgs args)
	{
		LogHelper.Info("流程已注销：" + args?.Param);
	}

	private void MainViewControl_SelectionChanged(object sender, ObjectEventArgs args)
	{
		if (args?.Param is IVmModule module)
		{
			SelectedModule = module;
		}
		SectionChanged?.Invoke(this, EventArgs.Empty);
	}

	private static void OnSelectedModuleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((VmMainViewConfigControl)d).PropertyChanged?.Invoke(d, new PropertyChangedEventArgs(nameof(SelectedModule)));
	}
}
