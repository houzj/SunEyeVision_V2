using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SunEyeVision.Data;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Util;
using SunEyeVision.Util.Compress;
using SunEyeVision.Util.FileUtils;
using SunEyeVision.ExternalCall.Common;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.Interface;
using SunEyeVision.ModuleFrame;

namespace SunEyeVision.Core;

public class SevProcedure : SevModuleSet, ISevRun, ISevProcedure, ISevModuleSet, ISevFrameBase, IParent, IChildren, IDisposable
{
	public delegate void UpdateCalibResult(string data);

	public delegate void SaveCalibrationData();

	private ImvsSdkDefine.IMVS_PROCESS_INFO procInfo;

	private float processTime;

	internal bool canModuleSelfExecute;

	private bool continousRunEnable = false;

	private bool isGlobalRuning = false;

	private bool isInnerModuleSelfRuning = false;

	/// <summary>
	/// 流程 NG 停止动作（原厂 <c>IMVS_SetProcRunParam</c> 标志位 4；服务端
	/// <c>CiMVSWorkJob::ControlSetRunParamByProcId</c> 转 <c>CProcedureMngForSp::SetStopWhenNgState</c>，
	/// 写流程对象 <c>[proc+0x2a4]</c>）。本产品对象图即状态本体，属性 get/set 仍走平台入口，读写同一字段。
	/// </summary>
	internal bool _IsProcessRunStop = false;

	/// <summary>
	/// 流程执行等待时间（毫秒）。原厂与 NG 停止动作共用 <c>IMVS_SetProcRunParam</c> 命令（0x41f），
	/// 靠标志位 8 区分，服务端 <c>CProcedureMngForSp::SetRunWaitTime</c> 写 <c>[proc+0x2a8]</c>。
	/// 原厂客户端不缓存该值（<c>Apps.XmlUI.ParamTab/TimeOutSet.xaml.cs:38/57</c> 每次读写都问平台），
	/// 本产品没有服务端，故状态落在流程对象上并随方案保存。
	/// </summary>
	internal uint processWaitTime;

	internal ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST forReceiveStore;

	internal List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO>[] forSelfExcuteReceiveStore = new List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO>[SevSolution.MaxModuleCount];

	private int startIndex = 0;

	private int loopCount = 0;

	private readonly object _lockModuleStatus = new object();

	internal bool dataNumForReceiveStore = false;

	internal bool dataNumForSelfStore = false;

	internal int activeCount = 0;

	internal object selfOutLock = new object();

	private bool isBootMode;

	private object calibrationData = null;

	private bool needGetAllModulesCallBack;

	public UpdateCalibResult UpdateResult;

	public SaveCalibrationData SaveCalibDataToUserData;

	/// <summary>
	/// 内部使用
	/// </summary>
	public SevModule SelectedModule { get; set; }

	/// <summary>
	/// 动态io模块标识
	/// </summary>
	public override bool IsDynamicModu => true;

	/// <summary>
	/// 是否虚拟流程
	/// </summary>
	public virtual bool IsVirtual => false;

	/// <summary>
	/// 内部使用
	/// </summary>
	public override string StrModuleName
	{
		get
		{
			if (_StrModuleName == null)
			{
				_StrModuleName = "ProcedureModule";
			}
			return _StrModuleName;
		}
		set
		{
			this.SetProperty(ref _StrModuleName, value, "StrModuleName");
		}
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	public override string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (name != value)
			{
				ServerSDKManager.serverSDKManager.mProcessManager.SetProcessName(ID, value);
				string moduleName = name;
				name = value;
				OnPropertyChanged("Name");
				((ISevSolution)SevSolution.Instance).OnModuleActionChanged("ReName", moduleName, name);
			}
		}
	}

	/// <summary>
	/// 流程ID
	/// </summary>
	public override uint ID
	{
		get
		{
			return procInfo.nProcID;
		}
		set
		{
			if (value != procInfo.nProcID)
			{
				procInfo.nProcID = value;
			}
		}
	}

	/// <summary>
	/// 流程执行耗时
	/// </summary>
	public override float ProcessTime
	{
		get
		{
			return processTime;
		}
		internal set
		{
			if (processTime != value)
			{
				processTime = value;
			}
		}
	}

	/// <summary>
	/// 流程执行等待时间（毫秒）。原厂界面 <c>TimeOutSet</c> 用 0~100000 的滑块编辑，
	/// 标签资源键为 <c>Lang_ProcessTimeOutms</c>，默认 80（XAML StartValue）。
	/// </summary>
	public uint ProcessWaitTime { get; set; } = DefaultProcessWaitTime;

	/// <summary>流程等待时间默认值（毫秒），取自原厂 TimeOutSet.xaml 的 StartValue。</summary>
	public const uint DefaultProcessWaitTime = 80;

	/// <summary>流程等待时间上限（毫秒），取自原厂 TimeOutSet.xaml 的 Maximum。</summary>
	public const uint MaxProcessWaitTime = 100000;

	public override uint ExecuteCount
	{
		get
		{
			return executeCount;
		}
		set
		{
			if (executeCount != value)
			{
				executeCount = value;
			}
		}
	}

	/// <summary>
	/// 连续运行 | 停止执行标志
	/// </summary>
	public override bool ContinuousRunEnable
	{
		get
		{
			return continousRunEnable;
		}
		set
		{
			LogHelper.Info($"进入ContinuousRunEnable初始阶段--校验值外，当前的value为{value},当前的continousRunEnable值为{continousRunEnable}");
			if (value)
			{
				ServerSDKManager.serverSDKManager.mProcessManager.ContinousRunStart(ID);
			}
			else
			{
				ServerSDKManager.serverSDKManager.mProcessManager.RefreshUIStopExecute(ID);
			}
			if (continousRunEnable != value)
			{
				this.SetProperty(ref continousRunEnable, value, "ContinuousRunEnable");
				(Parent as ModelBase).OnPropertyChanged("ContinuousRunEnable");
			}
		}
	}

	/// <summary>
	/// 只是为了令流程按钮变灰(内部使用)
	/// </summary>
	public bool IsGlobalRuning
	{
		get
		{
			return isGlobalRuning;
		}
		set
		{
			if (isGlobalRuning != value)
			{
				this.SetProperty(ref isGlobalRuning, value, "IsGlobalRuning");
				OnPropertyChanged("IsRunning");
			}
		}
	}

	public override bool IsRunning
	{
		get
		{
			return isRunning || isInnerModuleSelfRuning;
		}
		internal set
		{
			base.IsRunning = value;
		}
	}

	/// <summary>
	/// 是否受全局流程控制
	/// </summary>
	public override bool IsForbidden
	{
		get
		{
			if (bInitForbidden)
			{
				try
				{
					uint nShieldFlag = 0u;
					ServerSDKManager.serverSDKManager.mProcessManager.GetProcedureShieldGlobalCtrl(ID, ref nShieldFlag);
					isForbidden = nShieldFlag != 0;
				}
				catch (SevCoreException ex)
				{
					LogHelper.Error(FullName + " Get IsForbidden Error: " + ex.errorMessage);
				}
				catch (Exception ex2)
				{
					LogHelper.Error(FullName + " Get IsForbidden Error: " + ex2.Message);
				}
				bInitForbidden = false;
			}
			return isForbidden;
		}
		set
		{
			if (isForbidden == value)
			{
				return;
			}
			try
			{
				ServerSDKManager.serverSDKManager.mProcessManager.ShieldProcess(ID, value ? 1u : 0u);
				isForbidden = value;
				if (value)
				{
					ServerSDKManager.serverSDKManager.mProcessManager.StopExecute(ID);
				}
				OnPropertyChanged("IsForbidden");
				OnPropertyChanged("IsEnabled");
			}
			catch (SevCoreException ex)
			{
				LogHelper.Error(FullName + " Set IsForbidden Error: " + ex.errorMessage);
			}
			catch (Exception ex2)
			{
				LogHelper.Error(FullName + " Set IsForbidden Error: " + ex2.Message);
			}
		}
	}

	/// <summary>
	/// 流程禁用/启用
	/// </summary>
	public bool IsEnabled
	{
		get
		{
			return !IsForbidden;
		}
		set
		{
			IsForbidden = !value;
		}
	}

	/// <summary>
	/// 流程ng停止运行标识
	/// </summary>
	public bool IsProcessRunStop
	{
		get
		{
			uint nStopAction = 0u;
			ServerSDKManager.serverSDKManager.mProcessManager.GetProcRunParam(ID, ref nStopAction);
			_IsProcessRunStop = nStopAction == 1;
			return _IsProcessRunStop;
		}
		set
		{
			ServerSDKManager.serverSDKManager.mProcessManager.SetProcRunParam(ID, value ? 1u : 0u);
			this.SetProperty(ref _IsProcessRunStop, value, "IsProcessRunStop");
		}
	}

	/// <summary>
	/// NG 停止标识的字段级读写（原厂 <c>IMVS_SetProcRunParam</c> 的落点）。
	/// 与 <see cref="IsProcessRunStop"/> 的区别：属性 getter/setter 会回调 seam，
	/// 而 seam 的实现又要读这个值，直接走属性会形成递归。这里只碰字段，不触发回调。
	/// </summary>
	internal bool StopOnNgValue
	{
		get { return _IsProcessRunStop; }
		set
		{
			if (_IsProcessRunStop != value)
			{
				_IsProcessRunStop = value;
			}
		}
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	public override string UniqueName => Name;

	/// <summary>
	/// 流程内模块是否可自执行，若为false则需流程先执行一次
	/// </summary>
	bool ISevProcedure.CanModuleSelfExecute => canModuleSelfExecute;

	bool ISevRun.IsRunning => IsRunning || ((ISevSolution)SevSolution.Instance).IsContinuousSelfExecute;

	/// <summary>
	/// 实际标志
	/// </summary>
	bool ISevRun.ContinuousRunEnable
	{
		get
		{
			return ContinuousRunEnable;
		}
		set
		{
			if (ContinuousRunEnable != value)
			{
				ContinuousRunEnable = value;
			}
		}
	}

	/// <summary>
	/// CH: 模块结果对象 | EN: Module Result Object
	/// </summary>
	public ProcedureResult ModuResult { get; internal set; }

	/// <summary>
	/// CH: 模块参数对象 | EN: Module Param Object
	/// </summary>
	public ProcedureParam ModuParams { get; internal set; }

	bool ISevProcedure.IsBootMode
	{
		get
		{
			return isBootMode;
		}
		set
		{
			if (isBootMode != value)
			{
				isBootMode = value;
				OnPropertyChanged("IsBootMode");
			}
		}
	}

	object ISevProcedure.CalibrationData
	{
		get
		{
			return calibrationData;
		}
		set
		{
			if (calibrationData != value)
			{
				calibrationData = value;
				OnPropertyChanged("CalibrationData");
			}
		}
	}

	bool ISevProcedure.NeedGetAllModulesCallBack
	{
		get
		{
			return needGetAllModulesCallBack;
		}
		set
		{
			if (needGetAllModulesCallBack != value)
			{
				needGetAllModulesCallBack = value;
				OnModuleParamChanged("NeedGetAllModulesCallBack");
				((ISevSolution)SevSolution.Instance).ResetAllModulesCallBackStatus();
			}
		}
	}

	/// <summary>
	/// 流程开始执行状态回调（EventArgs为VMControls.Interface.ValueEventArgs类型，其中Value属性为流程状态结构体ImvsSdkDefine.IMVS_MODULE_WORK_STAUS）
	/// </summary>
	public event EventHandler OnWorkBeginStatusCallBack;

	/// <summary>
	/// 流程执行结束状态回调（EventArgs为VMControls.Interface.ValueEventArgs类型，其中Value属性为流程状态结构体ImvsSdkDefine.IMVS_MODULE_WORK_STAUS）
	/// </summary>
	public event EventHandler OnWorkEndStatusCallBack;

	private event EventHandler asyncWorkStatusCallBack;

	/// <summary>
	/// 异步回调，VM内部渲染使用
	/// </summary>
	event EventHandler ISevProcedure.AsyncWorkStatusCallBack
	{
		add
		{
			asyncWorkStatusCallBack += value;
		}
		remove
		{
			asyncWorkStatusCallBack -= value;
		}
	}

	[Obsolete("CH: 弃用) | EN: Obsolete)", false)]
	public SevProcedure()
	{
	}

	/// <summary>
	/// 用于独立group的父流程
	/// </summary>
	/// <param name="id"></param>
	/// <param name="str"></param>
	internal SevProcedure(uint id, string str)
	{
		procInfo.nProcID = id;
		name = str;
		ModuParams = new ProcedureParam(ID, this);
		ModuResult = new ProcedureResult(ID, this);
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	public SevProcedure(object param)
		: base(param, "SevProcedure")
	{
		ModuParams = new ProcedureParam(ID, this);
		ModuResult = new ProcedureResult(ID, this);
		SevSolution.Instance.reportModuleStatusCallBack += SevSolution_reportModuleStatusCallBack;
	}

	/// <summary>
	/// 是否有内部模块在自执行
	/// </summary>
	void ISevProcedure.SetInnerModuleIsSelfRuning(bool state)
	{
		if (isInnerModuleSelfRuning != state)
		{
			isInnerModuleSelfRuning = state;
			OnPropertyChanged("IsRunning");
		}
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	void ISevProcedure.SetIoParams()
	{
		ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO_LIST groupIO = new ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO_LIST
		{
			nProcedureId = ID,
			stProcInput = new ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO[1024],
			stProcOutput = new ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO[1024]
		};
		uint inputNum = 0u;
		uint inputNum2 = 0u;
		GetGroupIoList(Inputs, groupIO.stProcInput, ref inputNum);
		groupIO.nInputNum = inputNum;
		GetGroupIoList(Outputs, groupIO.stProcOutput, ref inputNum2);
		groupIO.nOutputNum = inputNum2;
		ServerSDKManager.serverSDKManager.mProcessManager.SetGroupIO(groupIO);
	}

	/// <summary>
	/// 删除流程
	/// </summary>
	void ISevProcedure.DeleteSelf()
	{
		try
		{
			SevModuleSet sevModuleSet;
			if ((sevModuleSet = this) == null)
			{
				return;
			}
			SevSolution.Instance.reportModuleStatusCallBack -= SevSolution_reportModuleStatusCallBack;
			foreach (SevModule module in sevModuleSet.Modules)
			{
				SevSolution.Instance.AllModules.TryRemove(module.ID, out var _);
				SevSolution.MarkModified();
			}
			SevSolution.Instance.Modules.Remove(this);
			SevSolution.Instance.AllModules.TryRemove(ID, out var _);
			SevSolution.MarkModified();
		}
		catch (Exception ex)
		{
			throw SevSolution.GetSevException(ex);
		}
	}

	void ISevProcedure.DeleteRefrence()
	{
		SevSolution.Instance.reportModuleStatusCallBack -= SevSolution_reportModuleStatusCallBack;
	}

	internal void SevSolution_reportModuleStatusCallBack(ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST reportModuleStatusInfo)
	{
		if (dataNumForReceiveStore)
		{
			ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST reportModuleStatusInfo2;
			lock (SevSolution.refreshParamthread)
			{
				dataNumForReceiveStore = false;
				reportModuleStatusInfo2 = forReceiveStore;
			}
			DoReportModuleStatus(reportModuleStatusInfo2);
		}
		List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO> list = null;
		int num = -1;
		lock (_lockModuleStatus)
		{
			if (loopCount > 0)
			{
				num = loopCount;
			}
		}
		if (num <= 0)
		{
			return;
		}
		int curStartIndex = startIndex;
		List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO>[] curLoopData = GetCurLoopData(curStartIndex, num);
		list = new List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO>();
		if (curLoopData != null)
		{
			List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO>[] array = curLoopData;
			foreach (List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO> list2 in array)
			{
				if (list2 != null)
				{
					list.AddRange(list2);
				}
			}
		}
		DoReportModuleStatus(list);
		int num2 = startIndex + num;
		if (num2 >= SevSolution.MaxModuleCount)
		{
			startIndex = num2 - SevSolution.MaxModuleCount;
		}
		else
		{
			startIndex = num2;
		}
		lock (_lockModuleStatus)
		{
			loopCount -= num;
		}
	}

	internal void AddSelfExcuteReceiveData(List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO> iMVS_REPORT_MODULE_STATUS_INFO)
	{
		lock (_lockModuleStatus)
		{
			int num = startIndex + loopCount - 1;
			int num2 = num + 1;
			if (num2 >= SevSolution.MaxModuleCount)
			{
				forSelfExcuteReceiveStore[num2 - SevSolution.MaxModuleCount] = iMVS_REPORT_MODULE_STATUS_INFO;
			}
			else
			{
				forSelfExcuteReceiveStore[num2] = iMVS_REPORT_MODULE_STATUS_INFO;
			}
			loopCount++;
		}
	}

	private List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO>[] GetCurLoopData(int curStartIndex, int curLoopCount)
	{
		if (curStartIndex + curLoopCount > SevSolution.MaxModuleCount)
		{
			int num = SevSolution.MaxModuleCount - curStartIndex;
			int num2 = curLoopCount - num;
			List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO>[] result = forSelfExcuteReceiveStore.Skip(curStartIndex).Take(num).Concat(forSelfExcuteReceiveStore.Take(num2))
				.ToArray();
			for (int i = curStartIndex; i < curStartIndex + num; i++)
			{
				forSelfExcuteReceiveStore[i] = null;
			}
			for (int j = 0; j < num2; j++)
			{
				forSelfExcuteReceiveStore[j] = null;
			}
			return result;
		}
		List<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO>[] result2 = forSelfExcuteReceiveStore.Skip(curStartIndex).Take(curLoopCount).ToArray();
		for (int k = curStartIndex; k < curStartIndex + curLoopCount; k++)
		{
			forSelfExcuteReceiveStore[k] = null;
		}
		return result2;
	}

	private void DoReportModuleStatus(IEnumerable<ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO> iMVS_REPORT_MODULE_STATUS_INFOs)
	{
		if (!(Parent is SevSolution instance))
		{
			return;
		}
		if (this is SevIndependentProcedure)
		{
			instance = SevSolution.Instance;
		}
		foreach (ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO iMVS_REPORT_MODULE_STATUS_INFO in iMVS_REPORT_MODULE_STATUS_INFOs)
		{
			if (instance.AllModules.TryGetValue(iMVS_REPORT_MODULE_STATUS_INFO.nModuleID, out var value))
			{
				value.SetModuleState(iMVS_REPORT_MODULE_STATUS_INFO);
			}
		}
	}

	private void DoReportModuleStatus(ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST reportModuleStatusInfo)
	{
		if (!(Parent is SevSolution instance))
		{
			return;
		}
		if (this is SevIndependentProcedure)
		{
			instance = SevSolution.Instance;
		}
		for (int i = 0; i < reportModuleStatusInfo.nNum; i++)
		{
			ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO moduleState = reportModuleStatusInfo.pstModuleStatuInfo[i];
			if (instance.AllModules.TryGetValue(moduleState.nModuleID, out var value))
			{
				value.SetModuleState(moduleState);
			}
		}
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	internal void Init(ImvsSdkDefine.IMVS_PROCESS_INFO proc)
	{
		procInfo = proc;
		name = SunEyeVision.Util.StringUtil.UTF8GetString(proc.strProcName);
		Parent = SevSolution.Instance;
		IUnRedoService unRedoService = Ioc.Get<IUnRedoService>();
		if (unRedoService != null && !unRedoService.ValiteType("SolutionCreate"))
		{
			IUnRedoService unRedoService2 = Ioc.Get<IUnRedoService>();
			if (unRedoService2 != null && unRedoService2.IsNeedExport())
			{
				try
				{
					string displayName = AppLocalizationService.GetLang("增加") + ":" + FullName;
					Ioc.Get<IUnRedoService>()?.Register(new ProcessUnRedoOperation(Import_Process, Delete_Process, new UnRedo_ProcessData
					{
						FullName = FullName,
						Point = null,
						Calib = null
					}, Update_Process), displayName);
				}
				finally
				{
				}
			}
		}
		try
		{
			byte[] array = UserData["CalibData"];
			if (array == null)
			{
				calibrationData = null;
				return;
			}
			calibrationData = array;
			isBootMode = true;
		}
		catch
		{
		}
	}

	/// <summary>
	/// 流程忙碌
	/// </summary>
	internal void InvokeOnWorkBeginStatusCallBack(object result, uint excuteCount)
	{
		OnWorkBeginStatusCallBack?.Invoke(this, new ValueEventArgs
		{
			Value = result,
			ExecuteCount = excuteCount
		});
	}

	/// <summary>
	/// 流程空闲
	/// </summary>
	internal void InvokeOnWorkEndStatusCallBack(object result, uint excuteCount)
	{
		OnWorkEndStatusCallBack?.Invoke(this, new ValueEventArgs
		{
			Value = result,
			ExecuteCount = excuteCount
		});
	}

	/// <summary>
	/// 流程状态异步回调
	/// </summary>
	internal void OnAsyncWorkStatusCallBack(ValueEventArgs args)
	{
		asyncWorkStatusCallBack?.Invoke(this, args);
	}

	/// <summary>
	/// 更新执行一次按钮状态 回调更新
	/// </summary>
	internal void UpdateRunStatus(bool isRun)
	{
		IsRunning = isRun;
		OnPropertyChanged("IsRunning");
	}

	/// <summary>
	/// 更新全局连续执行按钮状态，连续运行接管 回调更新 zrw 220105
	/// </summary>
	internal void UpdateGlobalRunStatus(bool isRun)
	{
		IsGlobalRuning = isRun;
		IsRunning = isRun;
		if (isRun)
		{
			continousRunEnable = false;
			OnPropertyChanged("ContinuousRunEnable");
			(Parent as ModelBase).OnPropertyChanged("ContinuousRunEnable");
		}
	}

	/// <summary>
	/// 更新流程连续执行按钮
	/// </summary>
	internal void UpdateContinusRunStatusSync(bool isRun)
	{
		IsRunning = isRun;
		OnPropertyChanged("ContinuousRunEnable");
		(Parent as ModelBase).OnPropertyChanged("ContinuousRunEnable");
	}

	internal override void UpdateContinusRunStatus(bool isRun)
	{
		continousRunEnable = isRun;
	}

	/// <summary>
	/// 流程Export为同步方法，里面加了等待（内部使用）
	/// </summary>
	/// <returns></returns>
	protected internal override object Export()
	{
		return SevSolution.Export_Procedure(this);
	}

	/// <summary>
	/// 设置流程IO
	/// </summary>
	internal void SetProcedureRelateIO(ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST m_list)
	{
		ImvsSdkDefine.IMVS_SUBSCRIBE_INFO[] array = m_list.pstSubscribeInfo();
		for (int i = 0; i < m_list.nNum; i++)
		{
			ImvsSdkDefine.IMVS_SUBSCRIBE_INFO iMVS_SUBSCRIBE_INFO = array[i];
			string text = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_SUBSCRIBE_INFO.strSubInput);
			string text2 = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_SUBSCRIBE_INFO.strPubOutput);
			uint nPubModuleID = iMVS_SUBSCRIBE_INFO.nPubModuleID;
			SevIO leafIO = GetLeafIO(text);
			IEnumerable<SevModule> enumerable = null;
			if (Outputs.GetAllLeafIO().Contains(leafIO))
			{
				enumerable = Modules;
				enumerable = enumerable.Concat(SevSolution.Instance.Modules.Where((SevModule p) => p.ID == 13000));
			}
			else
			{
				enumerable = Modules.Concat(new object[1] { Parent }).Concat((Parent as SevModuleSet).Modules).OfType<SevModule>();
				enumerable = enumerable.Concat(SevSolution.Instance.Modules.Where((SevModule p) => p.ID == 13000));
			}
			if (iMVS_SUBSCRIBE_INFO.nIsPubConstant == 1)
			{
				SevConstantIO relateIO = new SevConstantIO
				{
					Name = text2,
					TypeName = leafIO.TypeName,
					Root = this
				};
				leafIO.RelateIO = relateIO;
				continue;
			}
			SevModule sevModule = enumerable.FirstOrDefault((SevModule p) => p.ID == nPubModuleID);
			SevIO sevIO = null;
			sevIO = sevModule.GetLeafIO(text2);
			if (sevIO == null && sevModule.ID == 13000)
			{
				sevModule.InitGlobalIo();
				sevIO = sevModule.GetLeafIO(text2);
			}
			leafIO.RelateIO = sevIO;
		}
	}

	/// <summary>
	/// 流程订阅逻辑:走流程结果配置接口
	/// </summary>
	/// <param name="source"></param>
	/// <param name="target"></param>
	internal void SubscribeForProcedure(SevIO source, SevIO target)
	{
		Subscribe(source, target, IfDelete: false);
	}

	/// <summary>
	/// 流程订阅逻辑:走流程结果配置接口
	/// </summary>
	/// <param name="source"></param>
	/// <param name="target"></param>
	internal void UnSubscribeForProcedure(SevIO source, SevIO target)
	{
		Subscribe(source, target, IfDelete: true);
	}

	/// <summary>
	/// 主动获取流程结果
	/// </summary>
	internal override void RefreshResult()
	{
		if (ExecuteCount == 0)
		{
			UpdateProcedureExecuteCount();
		}
		uint num = 0u;
		IEnumerable<uint> enumerable = leafIOsWithoutTimeStamp.Values?.Select((SevIO p) => p.ExecuteCount);
		if (enumerable != null && enumerable.Count() > 0)
		{
			num = enumerable.Max();
		}
		if ((ReportResultEnable && isRunning) || IsForbidden || num == ExecuteCount)
		{
			return;
		}
		ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST_Class iMVS_QUERY_MODULE_RES_INFO_LIST_Class = null;
		try
		{
			iMVS_QUERY_MODULE_RES_INFO_LIST_Class = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleRecentlyResult(ID, ExecuteCount);
			if (iMVS_QUERY_MODULE_RES_INFO_LIST_Class == null)
			{
				return;
			}
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX[] array = iMVS_QUERY_MODULE_RES_INFO_LIST_Class.pastModuResultList();
			uint num2 = ((iMVS_QUERY_MODULE_RES_INFO_LIST_Class.nNum > 0) ? array[0].nExecuteCount : 0u);
			if (num2 == 0)
			{
				return;
			}
			int num3 = 0;
			for (int num4 = iMVS_QUERY_MODULE_RES_INFO_LIST_Class.nNum - 1; num4 >= 0; num4--)
			{
				if (array[num4].nExecuteCount == num2 && (array[num4].bIsSelfExecute != 1 || num4 == 0))
				{
					ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data result = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(array[num4]);
					SevSolution.MModuleManager_OnModuleResultCallBack(ref result, isCallBack: false);
					num3++;
				}
			}
			ExecuteCount = num2;
			Inputs.SetExecuteCount(num2);
			Outputs.SetExecuteCount(num2);
		}
		catch (SevCoreException ex)
		{
			LogHelper.Error(ErrorCodeInfo.GetErrorInfo(ex.errorCode));
		}
		finally
		{
			iMVS_QUERY_MODULE_RES_INFO_LIST_Class?.Release();
		}
	}

	internal void UpdateProcedureExecuteCount()
	{
		IntPtr pstModuleResBuff = IntPtr.Zero;
		try
		{
			ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST? iMVS_QUERY_MODULE_RES_INFO_LIST = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleHistoryResult(ID, 0, 1u, ref pstModuleResBuff);
			if (iMVS_QUERY_MODULE_RES_INFO_LIST.HasValue)
			{
				ExecuteCount = ((iMVS_QUERY_MODULE_RES_INFO_LIST.Value.nNum > 0) ? iMVS_QUERY_MODULE_RES_INFO_LIST.Value.pastModuResultList()[0].nExecuteCount : 0u);
			}
		}
		catch (SevCoreException ex)
		{
			LogHelper.Error(ErrorCodeInfo.GetErrorInfo(ex.errorCode));
		}
		finally
		{
			if (IntPtr.Zero != pstModuleResBuff)
			{
				ServerSDKManager.serverSDKManager.mModuleManager.ReleaseModuleHistoryResult(ref pstModuleResBuff);
			}
		}
	}

	/// <summary>
	/// 删除流程（撤销重做）
	/// </summary>
	private void Delete_Process(UnRedo_ProcessData data, IUnRedoParams unRedoParams)
	{
		object obj = SevSolution.Instance[data.FullName];
		if (obj != null)
		{
			(obj as SevProcedure).Dispose();
		}
	}

	/// <summary>
	/// 导入流程（撤销重做）
	/// </summary>
	private void Import_Process(UnRedo_ProcessData data, IUnRedoParams unRedoParams)
	{
		if (data.Path != null)
		{
			SevSolution.ImportProFile(ref data.Path, null, isForceIgnoreGlobal: true, 1u);
		}
		else
		{
			((ISevSolution)SevSolution.Instance).CreateProcedure();
		}
	}

	private void Update_Process(UnRedo_ProcessData data)
	{
		object obj = SevSolution.Instance[data.FullName];
		if (obj != null)
		{
			data.Path = (string)(obj as SevProcedure).Export();
		}
	}

	/// <summary>
	/// 流程复制
	/// </summary>
	private void procedureInfoCopy(SevProcedure oldProcedure)
	{
		foreach (SevModule preModule in oldProcedure.PreModules)
		{
			int num = 2;
			byte[] array = preModule.UserData["SourceIndex" + oldProcedure.Name];
			if (array != null)
			{
				num = ExternalCallHelper.BytesToStruct<int>(array, 0, array.Length);
			}
			preModule.UserData["SourceIndex" + Name] = ExternalCallHelper.StructToBytes(num);
			int num2 = 0;
			byte[] array2 = preModule.UserData["TargetIndex" + oldProcedure.Name];
			if (array2 != null)
			{
				num2 = ExternalCallHelper.BytesToStruct<int>(array2, 0, array2.Length);
			}
			preModule.UserData["TargetIndex" + Name] = ExternalCallHelper.StructToBytes(num2);
			if (!preModule.NextModules.Contains(this))
			{
				preModule.NextModules.Add(this);
			}
		}
		InitDynamicIO();
		Dictionary<object, object> dictionary = new Dictionary<object, object>();
		dictionary[oldProcedure] = this;
		PasteIO(oldProcedure.Inputs, Inputs, dictionary);
		PasteIO(oldProcedure.Outputs, Outputs, dictionary);
	}

	/// <summary>
	/// 流程配置解订阅
	/// </summary>
	private void Subscribe(SevIO source, SevIO target, bool IfDelete)
	{
		if (!IsSuitable(target.TypeName, source.TypeName))
		{
			return;
		}
		if (target.IsLeafNode && source.IsLeafNode)
		{
			ImvsSdkDefine.IMVS_CUSTOM_SUBSCRIBE_INFO customOutputSubscribeInfo = new ImvsSdkDefine.IMVS_CUSTOM_SUBSCRIBE_INFO
			{
				strInputParamName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(source.Name, 256),
				strOutputParamName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(target.Name, 256),
				nIfDelete = (IfDelete ? 1 : 0),
				nOutputType = source.ValueTypeIndex,
				nSubProcessID = (int)ID,
				nPubModuleID = (int)target.Root.ID
			};
			ServerSDKManager.serverSDKManager.mSevInterfaceManager.SetCustomOutputSubscribeInfo(customOutputSubscribeInfo);
			return;
		}
		if (source.Childs.Count == target.Childs.Count)
		{
			if (IfDelete)
			{
				for (int i = 0; i < target.Childs.Count; i++)
				{
					if (source.Childs[i].RelateIO == target.Childs[i])
					{
						source.Childs[i].RelateIO = null;
					}
				}
			}
			else
			{
				for (int j = 0; j < target.Childs.Count; j++)
				{
					source.Childs[j].RelateIO = target.Childs[j];
				}
			}
			return;
		}
		string lang = AppLocalizationService.GetLang("SubscriptionsNotAligned");
		throw new Exception(lang);
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	private void GetGroupIoList(SevIOCollection inputs, ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO[] stGroupInput, ref uint inputNum)
	{
		IEnumerable<DynamicSevIO> enumerable = inputs.GetAllLeafIO().OfType<DynamicSevIO>();
		foreach (DynamicSevIO item in enumerable)
		{
			if (inputNum >= 1024)
			{
				throw new SevCoreException(0, "输入输出数量超出最大限制！");
			}
			AddFilterToList(ref stGroupInput[inputNum], item);
			inputNum++;
		}
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	private void AddFilterToList(ref ImvsSdkDefine.IMVS_PROCEDURE_IO_INFO iMVS_GROUP_IO_INFO, SevIO item)
	{
		switch (item.TypeName)
		{
		case "int":
			iMVS_GROUP_IO_INFO.nValueType = 1u;
			break;
		case "float":
			iMVS_GROUP_IO_INFO.nValueType = 2u;
			break;
		case "string":
			iMVS_GROUP_IO_INFO.nValueType = 3u;
			break;
		case "image":
			iMVS_GROUP_IO_INFO.nValueType = 4u;
			break;
		case "pointset":
			iMVS_GROUP_IO_INFO.nValueType = 5u;
			break;
		case "byte":
			iMVS_GROUP_IO_INFO.nValueType = 6u;
			break;
		case "double":
			iMVS_GROUP_IO_INFO.nValueType = 7u;
			break;
		default:
			throw new Exception();
		}
		iMVS_GROUP_IO_INFO.strParamName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(item.Name, 128);
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	protected override void CreateToModuleSet(ModelBase sevModuleSet, string typeName, uint SetNodeType, uint mID)
	{
		InitBase();
		Init(ServerSDKManager.serverSDKManager.mProcessManager.SyncAddOneProcess(AppLocalizationService.GetLang("Lang_Process")));
		InitIO();
		SevSolution.Instance.Modules.Add(this);
	}

	/// <summary>
	/// CH: 执行一次 | EN: run once
	/// </summary>
	public override void Run()
	{
		try
		{
			ServerSDKManager.serverSDKManager.mProcessManager.SyncExecuteOnce(ID);
		}
		catch (SevCoreException ex)
		{
			IsRunning = false;
			throw ex;
		}
	}

	/// <summary>
	/// CH: 执行一次 | EN: run once
	/// </summary>
	/// <param name="bIsRespondToUI">接口执行期间是否尝试响应界面操作，在UI线程中设置为true可避免阻塞界面，在非UI线程中设置为false可减小耗时波动</param>
	public void Run(bool bIsRespondToUI)
	{
		try
		{
			ServerSDKManager.serverSDKManager.mProcessManager.SyncExecuteOnce(ID, null, bIsWait: true, bIsRespondToUI);
		}
		catch (SevCoreException ex)
		{
			IsRunning = false;
			throw ex;
		}
	}

	/// <summary>
	/// CH: 执行一次 | EN: run once
	/// </summary>
	/// <param name="strCommand">触发字符串</param>
	/// <param name="bIsWait">是否等待执行结束</param>
	/// <param name="bIsRespondToUI">接口执行期间是否尝试响应界面操作，在UI线程中设置为true可避免阻塞界面，在非UI线程中设置为false可减小耗时波动</param>
	public void Run(string strCommand, bool bIsWait = true, bool bIsRespondToUI = true)
	{
		if (!CSevObjectBase.GetIsSDKMode())
		{
			IsRunning = true;
		}
		try
		{
			ServerSDKManager.serverSDKManager.mProcessManager.SyncExecuteOnce(ID, strCommand, bIsWait, bIsRespondToUI);
		}
		catch (SevCoreException ex)
		{
			LogHelper.Info($"调用流程执行接口异常，当前流程ID为{ID}，设置流程isRunning状态为false");
			IsRunning = false;
			throw ex;
		}
		finally
		{
		}
	}

	/// <summary>
	/// CH: 执行一次带执行次数 | EN: run once with execute count
	/// </summary>
	/// <param name="strCommand">触发字符串</param>
	/// <param name="nExecuteCount">执行次数</param>
	/// <param name="bIsWait">是否等待执行结束</param>
	/// <param name="bIsRespondToUI">接口执行期间是否尝试响应界面操作，在UI线程中设置为true可避免阻塞界面，在非UI线程中设置为false可减小耗时波动</param>
	public void Run(string strCommand, ref uint nExecuteCount, bool bIsWait = true, bool bIsRespondToUI = true)
	{
		try
		{
			ServerSDKManager.serverSDKManager.mProcessManager.SyncExecuteOnceEX(ID, strCommand, ref nExecuteCount, bIsWait, bIsRespondToUI);
		}
		catch (Exception ex)
		{
			IsRunning = false;
			throw ex;
		}
	}

	/// <summary>
	/// CH: 执行一次点对点模式 | EN: run once in point to point model
	/// </summary>
	/// <param name="nTimeout">超时时间</param>
	/// <param name="bIsRespondToUI">接口执行期间是否尝试响应界面操作，在UI线程中设置为true可避免阻塞界面，在非UI线程中设置为false可减小耗时波动</param>
	public void RunP2P(uint nTimeout, bool bIsRespondToUI = true)
	{
		try
		{
			ServerSDKManager.serverSDKManager.mProcessManager.SyncExecuteOnceP2P(ID, nTimeout, bIsRespondToUI);
		}
		catch (SevCoreException ex)
		{
			IsRunning = false;
			throw ex;
		}
	}

	/// <summary>
	/// CH: 同步执行一次 | EN: run once synchronize
	/// </summary>
	public void SyncRun()
	{
		try
		{
			ServerSDKManager.serverSDKManager.mProcessManager.SyncExecuteOnceGetEx(ID);
		}
		catch (SevCoreException ex)
		{
			IsRunning = false;
			throw ex;
		}
	}

	/// <summary>
	/// 拷贝流程
	/// </summary>
	public override void CopyProcedure()
	{
		SevSolution.mbExportProcedureEndFlag = false;
		string strPath = (string)Export();
		if (strPath != null)
		{
			object obj = SevSolution.ImportProFile(ref strPath, null, isForceIgnoreGlobal: false, 0u, isFromCopy: true);
			if (obj != null)
			{
				SevProcedure sevProcedure = obj as SevProcedure;
				sevProcedure.procedureInfoCopy(this);
			}
		}
		else
		{
			((ISevSolution)SevSolution.Instance).CreateProcedure();
		}
	}

	/// <summary>
	///  CH: 导出*.prc文件 | EN:Save *.prc File
	/// </summary>
	/// <param name="strPath">CH: 文件路径 | EN:File Path</param>
	/// <param name="strPassword">CH: 密码 | EN:Password</param>
	/// <param name="initDir">CH: 文件夹路径 | EN:Folder Path</param>
	/// <returns>CH: 文件路径 | EN:File Path</returns>
	[Obsolete("CH: 弃用,推荐(SaveAs(string path, string passWord = null)) | EN: Obsolete,recommend(SaveAs(string path, string password = null))", false)]
	public override string ExportFile(string path = null, string password = null, bool isExportAs = false, string initDir = null)
	{
		string text = "";
		bool flag = false;
		if (password == null)
		{
			if (ModuleFilePassword != null)
			{
				text = ModuleFilePassword;
			}
		}
		else
		{
			text = password;
		}
		if (path == null)
		{
			path = ((isExportAs || ModuleFilePath == null) ? ServerSDKManager.serverSDKManager.mCollectionManager.OpenExportDialog("Lang_ProcessFile", "|*." + AppFileExtension.Process, initDir) : ModuleFilePath);
		}
		if (path != null)
		{
			LogHelper.Info("Export procedure path: " + path);
			try
			{
				ServerSDKManager.serverSDKManager.mCollectionManager.SyncExportProcess(ID, path, text);
				if (string.IsNullOrEmpty(ModuleFilePath))
				{
					ModuleFilePassword = text;
					ModuleFilePath = path;
				}
				if (flag)
				{
					string directoryName = Path.GetDirectoryName(path);
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
					string text2 = directoryName + "\\" + fileNameWithoutExtension + "\\";
					if (Directory.Exists(text2))
					{
						Directory.Delete(text2, recursive: true);
					}
					Directory.CreateDirectory(text2);
					foreach (SevModule module in Modules)
					{
						FileUtil.DeepCopy(((ISevModule)module).ModuleDir, text2 + ((ISevModule)module).ModuleTypeName + "\\", overwrite: true);
					}
					CompressUtil.ZipFiles(text2, directoryName + "\\" + fileNameWithoutExtension + ".modules", zipFinishRemoved: true);
				}
				return path;
			}
			catch (SevCoreException ex)
			{
				string text3 = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
				text3 = text3 + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
				LogHelper.Error("Export procedure error:" + text3);
				throw ex;
			}
		}
		LogHelper.Error("Export procedure path is empty.");
		return null;
	}

	/// <summary>
	/// CH: 释放 | EN: Dispose
	/// </summary>
	public override void Dispose()
	{
		if (disposedValue)
		{
			return;
		}
		SevSolution.Instance.reportModuleStatusCallBack -= SevSolution_reportModuleStatusCallBack;
		string path = "";
		IUnRedoService unRedoService = Ioc.Get<IUnRedoService>();
		if (unRedoService != null && unRedoService.IsNeedExport())
		{
			try
			{
				Ioc.Get<IUnRedoService>()?.GetExportMessage("lang_DeleteProcess");
				path = (string)Export();
			}
			finally
			{
				Ioc.Get<IUnRedoService>()?.GetExportMessage("");
			}
		}
		LogHelper.Info("Delete Procedure:" + ID);

		// 原厂 CModuleRstDispatcher::WaitProcedureFree：删除流程前等该流程本次执行的结果分发完成，
		// 避免已投递的回调访问正在释放的模块对象（ModuleFrame/02355_1800d5750:37-160 按 (流程,执行号) 等待）。
		if (!SevResultDispatcher.WaitProcedureFree(ID, ExecuteCount, 3000))
		{
			LogHelper.Info($"流程 {ID} 第{ExecuteCount}次执行的结果分发未在 3000ms 内完成，继续删除");
		}

		((ISevSolution)SevSolution.Instance).OnModuleActionChanged("DeleteProcedure", FullName, string.Empty);

		// 结果缓存与图像共享内存按模块归属清理（图像槽生命周期 = 模块，原厂 BufferNodeNum 轮转同义）。
		foreach (KeyValuePair<uint, SevModule> pair in SevSolution.Instance.AllModules)
		{
			if (ReferenceEquals(pair.Value.Root, this))
			{
				SevModuleResultCache.Clear(pair.Key);
			}
		}

		RemoveFromAllModules();
		Dictionary<uint, List<uint?>> nModuleIDList = new Dictionary<uint, List<uint?>>();
		GetAllModulesIDFroVar(ref nModuleIDList);
		ClearVarBindResultRelation(nModuleIDList);
		for (int num = PreModules.Count - 1; num >= 0; num--)
		{
			PreModules[num].NextModules.Remove(this);
		}
		// 先让平台按 ID 删流程，再拆本体：原厂服务端删的是自己的记录，客户端对象随后才由客户端移除；
		// 本产品没有服务端、平台 seam 直接在对象图上按 ID 找流程，若先移除就成了「删不存在的流程」
		// 并回 -536870122（服务端 CiMVSWorkJob::DeleteOneProcedure 的查不到判据），删除链会失败。
		ServerSDKManager.serverSDKManager.mProcessManager.DeleteOneProcess(ID);
		CommonDispose();
		SevSolution.Instance.Modules.Remove(this);
		string displayName = AppLocalizationService.GetLang("Lang_Delet") + ":" + FullName;
		Ioc.Get<IUnRedoService>()?.Register(new ProcessUnRedoOperation(Delete_Process, Import_Process, new UnRedo_ProcessData
		{
			Path = path,
			FullName = FullName,
			Point = null,
			Calib = null
		}), displayName);
		disposedValue = true;
	}

	/// <summary>
	/// CH: 设置流程时间间隔 | EN: Set procedure continuous run interval
	/// </summary>
	/// <param name="nInterval">时间间隔(ms)</param>
	public void SetContinousRunInterval(uint nInterval)
	{
		ServerSDKManager.serverSDKManager.mProcessManager.SetContinousRunInterval(ID, nInterval);
	}

	/// <summary>
	/// CH: 获取当前流程中所有模块列表 | EN: Get All Module list in this Procedure
	/// </summary>
	public ModuleInfoList GetAllModuleList()
	{
		try
		{
			ImvsSdkDefine.IMVS_MODULE_INFO_LIST value = ServerSDKManager.serverSDKManager.mProcessManager.GetModuleListInProcess(ID).Value;
			ModuleInfoList result = new ModuleInfoList
			{
				nNum = value.nNum,
				astModuleInfo = new ModuInfo[2064]
			};
			for (int i = 0; i < value.nNum; i++)
			{
				result.astModuleInfo[i].nModuleID = value.astModuleInfo[i].nNodeID;
				result.astModuleInfo[i].nProcessID = value.astModuleInfo[i].nProcessID;
				result.astModuleInfo[i].pDisplayName = value.astModuleInfo[i].strDisplayName;
				result.astModuleInfo[i].pModuleName = value.astModuleInfo[i].strModuleName;
			}
			return result;
		}
		catch (Exception ex)
		{
			throw SevSolution.GetSevException(ex);
		}
	}

	/// <summary>
	/// CH: 获取流程第一层级模块列表（不包含Group内部模块） | EN: Get first layer Module list in Procedure (Module in Group is not included)
	/// </summary>
	public ModuleInfoList GetProcedureModuleList()
	{
		try
		{
			ImvsSdkDefine.IMVS_NODE_TREE_INFO value = ServerSDKManager.serverSDKManager.mProcessManager.GetFirstLayerModuleTree(ID, 1u).Value;
			ModuleInfoList result = new ModuleInfoList
			{
				nNum = (uint)value.nChildNodeNum,
				astModuleInfo = new ModuInfo[2064]
			};
			for (int i = 0; i < value.nChildNodeNum; i++)
			{
				value.astChildNodeInfo[i].nProcessID = ID;
				result.astModuleInfo[i].nModuleID = value.astChildNodeInfo[i].nNodeID;
				result.astModuleInfo[i].nProcessID = value.astChildNodeInfo[i].nProcessID;
				result.astModuleInfo[i].pDisplayName = value.astChildNodeInfo[i].strDisplayName;
				result.astModuleInfo[i].pModuleName = value.astChildNodeInfo[i].strModuleName;
			}
			return result;
		}
		catch (Exception ex)
		{
			throw SevSolution.GetSevException(ex);
		}
	}

	/// <summary>
	/// CH: 获取流程内模块是否全部执行正常 | EN: Is all modules execute normally
	/// </summary>
	/// <returns>是否正常 1正常 0异常 默认为1</returns>
	public uint GetIsExecuteNormal()
	{
		int num = (int)(ID - 10000);
		if (num < 0 || num >= 1000)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		return ServerSDKManager.serverSDKManager.mProcessManager.mProcedureNormalFlag[num];
	}

	/// <summary>
	/// CH: 获取流程内模块运行错误信息 | EN: Get Module Run Error Info In Procedure
	/// </summary>
	/// <returns>错误信息数组，数量上限16个</returns>
	public ModuRunErrorInfo[] GetModuErrorInfoList()
	{
		ImvsSdkDefine.IMVS_MODULE_RUN_ERROR_INFO_LIST pstErrorInfoList = default;
		ServerSDKManager.serverSDKManager.mModuleManager.GetModuErrorInfoList(ID, ref pstErrorInfoList);
		ModuRunErrorInfo[] array = new ModuRunErrorInfo[pstErrorInfoList.nNum];
		for (int i = 0; i < pstErrorInfoList.nNum; i++)
		{
			array[i].nModuleID = pstErrorInfoList.stModuErrorInfo[i].nModuleID;
			array[i].nErrorCode = pstErrorInfoList.stModuErrorInfo[i].nErrorCode;
			array[i].strModuleName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(pstErrorInfoList.stModuErrorInfo[i].strModuleName);
			array[i].strDisplayName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(pstErrorInfoList.stModuErrorInfo[i].strDisplayName);
		}
		return array;
	}

	/// <summary>
	/// CH: 设置流程运行策略 | EN: Set procedure run policy
	/// </summary>
	/// <param name="stPrcRunPolicy">运行策略信息</param>
	public void SetProcedureRunPolicy(ProcedureRunPolicy stPrcRunPolicy)
	{
		try
		{
			List<SevProcedure> list = SevSolution.Instance.Modules.OfType<SevProcedure>().ToList();
			int num = list.Count;
			while (num > 0)
			{
				ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY iMVS_PROCEDURE_RUN_POLICY = new ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY
				{
					nCustomIndex = list.Count - num
				};
				iMVS_PROCEDURE_RUN_POLICY = ServerSDKManager.serverSDKManager.mSevInterfaceManager.GetProcedureRunPolicy().Value;
				num -= 32;
				for (int i = 0; i < iMVS_PROCEDURE_RUN_POLICY.stCustomRunPolicy.nNum; i++)
				{
					ImvsSdkDefine.IMVS_PROCEDURE_CUSTOM_RUN_POLICY iMVS_PROCEDURE_CUSTOM_RUN_POLICY = iMVS_PROCEDURE_RUN_POLICY.stCustomRunPolicy.stPolicyList[i];
					if (iMVS_PROCEDURE_CUSTOM_RUN_POLICY.nProcessID == ID)
					{
						iMVS_PROCEDURE_CUSTOM_RUN_POLICY.nThreadNum = stPrcRunPolicy.nThreadNum;
						iMVS_PROCEDURE_CUSTOM_RUN_POLICY.chCpuCore = stPrcRunPolicy.chCpuCore;
					}
				}
				ServerSDKManager.serverSDKManager.mSevInterfaceManager.SetProcedureRunPolicy(iMVS_PROCEDURE_RUN_POLICY);
			}
		}
		catch (Exception ex)
		{
			throw SevSolution.GetSevException(ex);
		}
	}

	/// <summary>
	/// 导入流程
	/// </summary>
	/// <param name="strPath">路径</param>
	/// <param name="strPassword">密码(预留)</param>
	/// <param name="bIsOverrideGlobal">是否覆盖全局模块，true:覆盖全局模块,false:忽略全局模块</param>
	/// <returns></returns>
	public static SevProcedure Load(string strPath, string strPassword = "", bool bIsOverrideGlobal = true)
	{
		try
		{
			TempSevSolution.Init();
			ImvsSdkDefine.IMVS_SYNC_IMPORT_PROCESS_INFO? stInfo = ServerSDKManager.serverSDKManager.mProcessManager.SyncImportProcess(strPath, strPassword, bIsOverrideGlobal, 0u);
			return (SevProcedure)SevSolution.Instance.Modules.FirstOrDefault((SevModule p) => p.ID == stInfo.Value.nProcID);
		}
		catch (Exception ex)
		{
			throw SevExceptionTool.GetSevException(ex);
		}
	}

	/// <summary>
	/// 导出流程
	/// </summary>
	/// <param name="strPath">路径</param>
	/// <param name="strPassword">密码(预留)</param>
	/// <returns></returns>
	public override string SaveAs(string strPath, string strPassword = null)
	{
		ServerSDKManager.serverSDKManager.mCollectionManager.SyncExportProcess(ID, strPath, strPassword);
		return null;
	}

	[Obsolete("CH: 弃用,推荐(Load(string strPath, string strPassword = \"\", bool bIsOverrideGlobal = true)) | EN: Obsolete,recommend(Load(string strPath, string strPassword = \"\", bool bIsOverrideGlobal = true))", false)]
	public static SevProcedure ImportProcess(string strPath, string strPassword = "")
	{
		if (SevSolution.Instance.IsRunning)
		{
			int errCode = -536870127;
			SevCoreException ex = new SevCoreException(errCode);
			throw ex;
		}
		ImvsSdkDefine.IMVS_SYNC_IMPORT_PROCESS_INFO? stInfo = ServerSDKManager.serverSDKManager.mProcessManager.SyncImportProcess(strPath, strPassword, bIsOverrideGlobal: true, 0u);
		return (SevProcedure)SevSolution.Instance.Modules.FirstOrDefault((SevModule p) => p.ID == stInfo.Value.nProcID);
	}

	/// <summary>
	/// 导出流程
	/// </summary>
	/// <param name="strPath">流程路径</param>
	/// <param name="strPassword">流程密码</param>
	[Obsolete("CH: 弃用,推荐(SaveAs(string path, string passWord = null)) | EN: Obsolete,recommend(SaveAs(string path, string password = null))", false)]
	public void ExportProcess(string strPath, string strPassword = "")
	{
		ServerSDKManager.serverSDKManager.mCollectionManager.SyncExportProcess(ID, strPath, strPassword);
	}

	[Obsolete("CH: 弃用,推荐(ProcedureResult.GetOutputInt(string strParam)) | EN: Obsolete,recommend(ProcedureResult.GetOutputInt(string strParam))", false)]
	public IntResultInfo GetIntOutputResult(string strParam)
	{
		try
		{
			IntResultInfo result = default;
			uint num = 75064u;
			uint num2 = 75000u;
			bool flag = false;
			string text = "%" + strParam + "%";
			while (!flag && num2 < num)
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(num2);
				if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
				{
					if (iMVS_MODULE_RESULT_INFO_LIST_EX.Value.nCycleID == ID)
					{
						ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(iMVS_MODULE_RESULT_INFO_LIST_EX.Value);
						for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
						{
							if ((iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == strParam || iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == text) && iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType == 1)
							{
								result.nValueNum = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum;
								result.nValueStatus = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueStatus;
								result.pIntValue = new int[result.nValueNum];
								result.pIntValue = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pIntValue;
							}
						}
						flag = true;
					}
					else
					{
						num2++;
					}
				}
				else
				{
					num2++;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			throw SevSolution.GetSevException(ex);
		}
	}

	[Obsolete("CH: 弃用,推荐(ProcedureResult.GetOutputFloat(string strParam)) | EN: Obsolete,recommend(ProcedureResult.GetOutputFloat(string strParam))", false)]
	public FloatResultInfo GetFloatOutputResult(string strParam)
	{
		try
		{
			FloatResultInfo result = default;
			uint num = 75064u;
			uint num2 = 75000u;
			bool flag = false;
			string text = "%" + strParam + "%";
			while (!flag && num2 < num)
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(num2);
				if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
				{
					if (iMVS_MODULE_RESULT_INFO_LIST_EX.Value.nCycleID == ID)
					{
						ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(iMVS_MODULE_RESULT_INFO_LIST_EX.Value);
						for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
						{
							if ((iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == strParam || iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == text) && iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType == 2)
							{
								result.nValueNum = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum;
								result.nValueStatus = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueStatus;
								result.pFloatValue = new float[result.nValueNum];
								result.pFloatValue = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pFloatValue;
							}
						}
						flag = true;
					}
					else
					{
						num2++;
					}
				}
				else
				{
					num2++;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			throw SevSolution.GetSevException(ex);
		}
	}

	[Obsolete("CH: 弃用,推荐(ProcedureResult.GetOutputString(string strParam)) | EN: Obsolete,recommend(ProcedureResult.GetOutputString(string strParam))", false)]
	public StringResultInfo GetStringOutputResult(string strParam)
	{
		try
		{
			StringResultInfo result = default;
			uint num = 75064u;
			uint num2 = 75000u;
			bool flag = false;
			string text = "%" + strParam + "%";
			while (!flag && num2 < num)
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(num2);
				if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
				{
					if (iMVS_MODULE_RESULT_INFO_LIST_EX.Value.nCycleID == ID)
					{
						ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(iMVS_MODULE_RESULT_INFO_LIST_EX.Value);
						for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
						{
							if ((iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == strParam || iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == text) && iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType == 3)
							{
								result.nValueNum = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum;
								result.nValueStatus = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueStatus;
								result.astStringValue = new StringValueInfo[result.nValueNum];
								for (int j = 0; j < result.nValueNum; j++)
								{
									result.astStringValue[j].strValue = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pStringValue[j].strValue;
								}
							}
						}
						flag = true;
					}
					else
					{
						num2++;
					}
				}
				else
				{
					num2++;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			throw SevSolution.GetSevException(ex);
		}
	}

	[Obsolete("CH: 弃用 | EN: Obsolete", false)]
	public ImageResultInfo GetImageOutputResult(string strParam)
	{
		try
		{
			ImageResultInfo result = default;
			uint num = 75064u;
			uint num2 = 75000u;
			bool flag = false;
			string text = "%" + strParam + "%";
			while (!flag && num2 < num)
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(num2);
				if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
				{
					if (iMVS_MODULE_RESULT_INFO_LIST_EX.Value.nCycleID == ID)
					{
						ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(iMVS_MODULE_RESULT_INFO_LIST_EX.Value);
						for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
						{
							if ((iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == strParam || iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == text) && iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType == 4)
							{
								result.nValueNum = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum;
								result.nValueStatus = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueStatus;
								result.pstImageValue = new BaseDataInfo[result.nValueNum];
								for (int j = 0; j < result.nValueNum; j++)
								{
									byte[] data = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pImageValue[j].GetData(bUseMemPool: false);
									result.pstImageValue[j].nLen = (uint)(data?.Length ?? 0);
									result.pstImageValue[j].pData = data;
								}
							}
						}
						flag = true;
					}
					else
					{
						num2++;
					}
				}
				else
				{
					num2++;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			throw SevSolution.GetSevException(ex);
		}
	}

	[Obsolete("CH: 弃用 | EN: Obsolete", false)]
	public PointsetResultInfo GetPointsetOutputResult(string strParam)
	{
		try
		{
			PointsetResultInfo result = default;
			uint num = 75064u;
			uint num2 = 75000u;
			bool flag = false;
			string text = "%" + strParam + "%";
			while (!flag && num2 < num)
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(num2);
				if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
				{
					if (iMVS_MODULE_RESULT_INFO_LIST_EX.Value.nCycleID == ID)
					{
						ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(iMVS_MODULE_RESULT_INFO_LIST_EX.Value);
						for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
						{
							if ((iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == strParam || iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName == text) && iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nParamType == 5)
							{
								result.nValueNum = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum;
								result.nValueStatus = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueStatus;
								result.pstChunkValue = new BaseDataInfo[result.nValueNum];
								for (int j = 0; j < result.nValueNum; j++)
								{
									result.pstChunkValue[j].nLen = (uint)(iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pChunkValue[j].GetData()?.Length).Value;
									result.pstChunkValue[j].pData = new byte[result.pstChunkValue[j].nLen];
									result.pstChunkValue[j].pData = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].pChunkValue[j].GetData();
								}
							}
						}
						flag = true;
					}
					else
					{
						num2++;
					}
				}
				else
				{
					num2++;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			throw SevSolution.GetSevException(ex);
		}
	}

	/// <summary>
	/// 把一键标定引导数据存储到userdata
	/// </summary>
	void ISevProcedure.SaveCalibData()
	{
		if (calibrationData == null)
		{
			UserData["CalibData"] = null;
		}
		else
		{
			SaveCalibDataToUserData?.Invoke();
		}
	}
}
