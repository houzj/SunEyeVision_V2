using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Markup;
using SunEyeVision.ColorTheme;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Controls.Wpf.Release;

/// <summary>
/// VmProcedureConfigControl.xaml 的交互逻辑
/// </summary>
/// <summary>
/// VmProcedureConfigControl
/// </summary>
public partial class SevProcedureConfigControl : SevWpfUserControl, IDisposable, IBindSomeProcedures, IComponentConnector
{
	/// <summary>
	/// Winform窗口句柄
	/// </summary>
	public IntPtr WinformHandle
	{
		get
		{
			return procedureConfigControl?.WinformHandle ?? IntPtr.Zero;
		}
		set
		{
			if (procedureConfigControl != null)
			{
				procedureConfigControl.WinformHandle = value;
			}
		}
	}

	public SevProcedureConfigControl()
	{
		try
		{
			AssemblyResolveHelper.GetInstance();
			ColorThemesResourceDictionary.GetInstance(this);
			InitializeComponent();
			InitControl();
			SevSolution.RestoreDefaultDisplay += SevSolution_RestoreDefaultDisplay;
			Loaded += SevProcedureConfigControl_Loaded;
			Unloaded += SevProcedureConfigControl_Unloaded;
		}
		catch (Exception ex)
		{
			SevExceptionUtil.DoneException(ex);
		}
	}

	private void SevProcedureConfigControl_Loaded(object sender, RoutedEventArgs e)
	{
		SevProcedureConfigControl_Unloaded(sender, e);
		SevSolution.OnSolutionLoadBeginCallBack += SevSolution_OnSolutionLoadBeginCallBack;
		SevSolution.OnSolutionLoadEndCallBack += SevSolution_OnEndCallBack;
		SevSolution.OnSolutionLoadProgressCallBack += SevSolution_OnSolutionLoadProgressCallBack;
		SevSolution.OnSolutionSaveBeginCallBack += SevSolution_OnProgressBeginCallBack;
		SevSolution.OnSolutionSaveEndCallBack += SevSolution_OnEndCallBack;
		SevSolution.OnSolutionSaveProgressCallBack += SevSolution_OnSolutionLoadProgressCallBack;
		SevSolution.OnModelLoadWarn += SevSolution_OnModelLoadWarn;
		SevSolution.OnProcessImportBeginCallBack += SevSolution_OnProgressBeginCallBack;
		SevSolution.OnProcessImportEndCallBack += SevSolution_OnEndCallBack;
		SevSolution.OnProcessImportProgressCallBack += SevSolution_OnSolutionLoadProgressCallBack;
		SevSolution.OnProcessExportBeginCallBack += SevSolution_OnProgressBeginCallBack;
		SevSolution.OnProcessExportProgressCallBack += SevSolution_OnSolutionLoadProgressCallBack;
		SevSolution.OnProcessExportEndCallBack += SevSolution_OnEndCallBack;
		SevSolution.OnProcedureUnRegister += SevSolution_OnProcedureUnRegister;
		SevSolution.OnGroupImportBeginCallBack += SevSolution_OnProgressBeginCallBack;
		SevSolution.OnGroupImportEndCallBack += SevSolution_OnEndCallBack;
		SevSolution.OnGroupImportProgressCallBack += SevSolution_OnSolutionLoadProgressCallBack;
		SevSolution.OnGroupExportBeginCallBack += SevSolution_OnProgressBeginCallBack;
		SevSolution.OnGroupExportEndCallBack += SevSolution_OnEndCallBack;
		SevSolution.OnGroupExportProgressCallBack += SevSolution_OnSolutionLoadProgressCallBack;
		if (procedureConfigControl != null)
		{
			procedureConfigControl.Solution = SevSolution.Instance;
		}
	}

	private void SevSolution_RestoreDefaultDisplay(object sender, EventArgs e)
	{
		Init();
	}

	private void SevProcedureConfigControl_Unloaded(object sender, RoutedEventArgs e)
	{
		SevSolution.OnSolutionLoadBeginCallBack -= SevSolution_OnSolutionLoadBeginCallBack;
		SevSolution.OnSolutionLoadEndCallBack -= SevSolution_OnEndCallBack;
		SevSolution.OnSolutionLoadProgressCallBack -= SevSolution_OnSolutionLoadProgressCallBack;
		SevSolution.OnSolutionSaveBeginCallBack -= SevSolution_OnProgressBeginCallBack;
		SevSolution.OnSolutionSaveEndCallBack -= SevSolution_OnEndCallBack;
		SevSolution.OnSolutionSaveProgressCallBack -= SevSolution_OnSolutionLoadProgressCallBack;
		SevSolution.OnModelLoadWarn -= SevSolution_OnModelLoadWarn;
		SevSolution.OnProcessImportBeginCallBack -= SevSolution_OnProgressBeginCallBack;
		SevSolution.OnProcessImportEndCallBack -= SevSolution_OnEndCallBack;
		SevSolution.OnProcessImportProgressCallBack -= SevSolution_OnSolutionLoadProgressCallBack;
		SevSolution.OnProcessExportBeginCallBack -= SevSolution_OnProgressBeginCallBack;
		SevSolution.OnProcessExportProgressCallBack -= SevSolution_OnSolutionLoadProgressCallBack;
		SevSolution.OnProcessExportEndCallBack -= SevSolution_OnEndCallBack;
		SevSolution.OnProcedureUnRegister -= SevSolution_OnProcedureUnRegister;
		SevSolution.OnGroupImportBeginCallBack -= SevSolution_OnProgressBeginCallBack;
		SevSolution.OnGroupImportEndCallBack -= SevSolution_OnEndCallBack;
		SevSolution.OnGroupImportProgressCallBack -= SevSolution_OnSolutionLoadProgressCallBack;
		SevSolution.OnGroupExportBeginCallBack -= SevSolution_OnProgressBeginCallBack;
		SevSolution.OnGroupExportEndCallBack -= SevSolution_OnEndCallBack;
		SevSolution.OnGroupExportProgressCallBack -= SevSolution_OnSolutionLoadProgressCallBack;
	}

	/// <summary>
	/// 释放资源
	/// </summary>
	public void Dispose()
	{
		SevProcedureConfigControl_Unloaded(null, null);
		SevSolution.RestoreDefaultDisplay -= SevSolution_RestoreDefaultDisplay;
		if (procedureConfigControl != null)
		{
			procedureConfigControl.Solution = null;
		}
		Content = null;
	}

	/// <summary>
	/// 控件初始化操作（内部使用）
	/// </summary>
	private void InitControl()
	{
		if (!this.IsInDesignMode())
		{
			TempSevSolution.Init();
			Init();
		}
	}

	private void Instance_InstanceChanged(object sender, EventArgs e)
	{
		Init();
	}

	private void SevSolution_OnSolutionLoadProgressCallBack(object sender, ObjectEventArgs args)
	{
		uint progress = (uint)args.Param;
		Dispatcher.BeginInvoke((Action)(() =>
		{
			procedureConfigControl.Progress = progress;
		}));
	}

	private void SevSolution_OnSolutionLoadBeginCallBack(object sender, ObjectEventArgs args)
	{
		string message = (string)args.Param;
		if (CSevObjectBase.GetIsSDKMode())
		{
			Dispatcher.Invoke(() =>
			{
				BindMultiProcedure();
			});
		}
		Dispatcher.BeginInvoke((Action)(() =>
		{
			procedureConfigControl.MaskMessage = message;
			procedureConfigControl.IsShowProgressMask = true;
			procedureConfigControl.LoadingFlag = true;
		}));
	}

	/// <summary>
	/// 开始保存、导入、导出等（内部使用）
	/// </summary>
	private void SevSolution_OnProgressBeginCallBack(object sender, ObjectEventArgs args)
	{
		string message = (string)args.Param;
		Dispatcher.BeginInvoke((Action)(() =>
		{
			procedureConfigControl.MaskMessage = message;
			procedureConfigControl.IsShowProgressMask = true;
			procedureConfigControl.LoadingFlag = true;
		}));
	}

	/// <summary>
	/// 结束回调（内部使用）
	/// </summary>
	private void SevSolution_OnEndCallBack(object sender, EndEventArgs e)
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			procedureConfigControl.MaskMessage = null;
			procedureConfigControl.IsShowProgressMask = false;
			procedureConfigControl.LoadingFlag = false;
			if (e != null && e.ErrorCode != 0 && e.ErrorCode != -536870093)
			{
				string text = AppLocalizationService.GetLang("errCode:") + $"{e.ErrorCode:X}" + "\r\n";
				text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(e.ErrorCode);
				SevMessageBox.Show(e.BoxTitle, text, MessageIcons.Error);
			}
		}));
	}

	/// <summary>
	/// 警告回调（内部使用）
	/// </summary>
	private void SevSolution_OnModelLoadWarn(object sender, ObjectEventArgs args)
	{
		string message = (string)args.Param;
		Dispatcher.BeginInvoke((Action)(() =>
		{
			SevMessageBox.Show(message, MessageIcons.Warning, MessageButtons.Normal, 1000u);
		}));
	}

	/// <summary>
	/// 流程解注册（内部使用）
	/// </summary>
	private void SevSolution_OnProcedureUnRegister(object sender, ObjectEventArgs args)
	{
		uint id = (uint)args.Param;
		Dispatcher.Invoke(() =>
		{
			((ISevProcedure)(SevProcedure)SevSolution.Instance.Modules.FirstOrDefault((SevModule p) => p.ID == id))?.DeleteSelf();
		});
	}

	private void Init()
	{
		Dispatcher.Invoke(() =>
		{
			procedureConfigControl.Solution = SevSolution.Instance;
		});
	}

	/// <summary>
	/// 初始化（COM组件）
	/// </summary>
	public long GetBaseHandle()
	{
		if (procedureConfigControl == null)
		{
			return 0L;
		}
		return procedureConfigControl.GetBaseHandle();
	}

	/// <summary>
	/// 根据流程名称绑定单流程
	/// </summary>
	public void BindSingleProcedure(string name)
	{
		procedureConfigControl?.ShowSingleProcedure(name);
	}

	/// <summary>
	/// 绑定多流程
	/// </summary>
	public void BindMultiProcedure()
	{
		procedureConfigControl?.ShowMultiProcedure();
	}

	/// <summary>
	/// 绑定部分流程
	/// </summary>
	/// <param name="nameList"></param>
	void IBindSomeProcedures.BindSomeProcedures(List<string> nameList)
	{
		procedureConfigControl?.ShowSomeProcedure(nameList);
	}

	/// <summary>
	/// 锁定工作区
	/// </summary>
	public void LockWorkArea()
	{
		if (procedureConfigControl != null)
		{
			procedureConfigControl.IsLockWorkArea = true;
		}
	}

	/// <summary>
	/// 解除锁定工作区
	/// </summary>
	public void UnlockWorkArea()
	{
		if (procedureConfigControl != null)
		{
			procedureConfigControl.IsLockWorkArea = false;
		}
	}

	/// <summary>
	/// 流程、Group运行参数页中的添加、删除、编辑按钮是否可见
	/// </summary>
	/// <param name="isEditable">是否可见 true:按钮可见,false:按钮不可见</param>
	public void SetParamTabEditable(bool isEditable)
	{
		if (procedureConfigControl != null)
		{
			procedureConfigControl.IsParamsEditState = isEditable;
		}
	}
}
