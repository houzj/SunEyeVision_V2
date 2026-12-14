using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SunEyeVision.Data;
using SunEyeVision.ErrorCode;
using SunEyeVision.Identity;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.Util;
using SunEyeVision.VersionControl;
using SunEyeVision.Controls;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.Controls.Interface;
using SunEyeVision.ModuleFrame;

namespace SunEyeVision.Core;

public class SevSolution : SevModuleSet, ISevSolution, IChildren, IZoomIndex, ISevRun, ISevEngineGraph
{
	public enum ContinuousRunStatus
	{
		EndOnce,
		StartOnce
	}

	public delegate void ContinuousRunStatusCallBack(ContinuousRunStatus stat, uint procID);

	public delegate void ModuleInfoCallBack(object sender, ModuInfo cameraInfo);

	internal struct WaitNotifyPage
	{
		internal bool IsRunning;

		internal uint FunID;

		internal int OperID;
	}

	private const uint DEFAULT_PROCESS_ID = 100000u;

	private const uint GLOBAL_ID = 70000u;

	private bool isDisplayProgress;

	private bool isGlobalRuning = false;

	private bool _IsContinuousSelfExecute = false;

	private bool _isSaving = false;

	private bool gloalScriptContinusRunEnable = false;

	private Dictionary<uint, uint> dictProcessIDStopStatus = new Dictionary<uint, uint>();

	private static bool isLoading;

	internal static bool _failReflashFlag;

	internal static object _failFlagObject;

	private static bool isTakeOver;

	private static object SolObj;

	private static uint nGroupId;

	private static string strGroupName;

	internal static Thread refreshParamthread;

	private static bool dataNumForReceiveStore;

	private static uint nProcessId;

	private static string strProcessName;

	/// <summary>
	/// 流程模块加载完成标记
	/// </summary>
	private static bool mbImportProcedureEndFlag;

	/// <summary>
	/// 组模块加载完成标记
	/// </summary>
	private static bool mbImportGroupEndFlag;

	/// <summary>
	/// 正在加载的Group的上级
	/// </summary>
	private ISevModuleSet importGroupModuleSet;

	private SevModule importedGroupModule;

	private SevProcedure importedProcedure;

	internal static bool mbExportProcedureEndFlag;

	internal static int MaxModuleCount;

	/// <summary>
	/// 流程升级标志
	/// </summary>
	internal static bool mbUpgradeProcedureEndFlag;

	/// <summary>
	/// Group升级标志
	/// </summary>
	internal static bool mbUpgradeGroupEndFlag;

	internal bool IsDispose = false;

	/// <summary>
	/// 所有生成的模块，包含流程和组模块
	/// </summary>
	internal ConcurrentDictionary<uint, SevModule> AllModules = new ConcurrentDictionary<uint, SevModule>();

	private static readonly object ModuleIdLock = new object();

	/// <summary>
	/// 原厂 ID 段（<c>ImvsSdkDefine</c> 常量）：流程 10000–10999、普通 Group 21000–21999、
	/// 普通模块独立池。分段依据见 acceptance/原厂ID与命名体系完整取证 6.9–6.13：
	/// 实机流程 <c>pId=10001</c>、组 <c>id=21000</c>、模块 <c>id=0..9</c> 为方案级单池且删除后补洞。
	/// </summary>
	/// <summary>
	/// 普通模块 ID 起点：与原厂一致从 0 起（原厂实测首个模块 id=0，且托管层对 ID 不做
	/// 「== 0 即未提供」的判空，查不到对象才报「模块不存在」）。
	/// </summary>
	private const uint MODULE_ID_MIN = 0u;

	private const uint MODULE_ID_MAX = 9999u;

	private const uint PROCEDURE_ID_MIN = 10000u;

	private const uint PROCEDURE_ID_MAX = 10999u;

	private const uint GROUP_ID_MIN = 21000u;

	private const uint GROUP_ID_MAX = 21999u;

	/// <summary>
	/// 分配新的普通模块 ID（原厂由服务端统一分配，客户端只接收 <c>nNodeID</c>）。
	///
	/// 原厂行为（实机取证 6.9–6.13）：模块 ID 是**方案级单池**，从 0 起，跨流程/跨组连续，
	/// 且**取最小空闲槽位**——删除后 ID 立刻被复用（实测 <c>CLOSE id=3</c> 后新建得到 <c>id=3</c>）。
	/// 因此这里不用递增计数器，改为扫已用集合找最小空位。
	/// </summary>
	internal static uint NextModuleId()
	{
		lock (ModuleIdLock)
		{
			return AllocateFreeId(MODULE_ID_MIN, MODULE_ID_MAX);
		}
	}

	/// <summary>分配流程 ID：原厂流程固定在 10000–10999 段（实机 <c>pId=10001</c>）。</summary>
	public static uint NextProcedureId()
	{
		lock (ModuleIdLock)
		{
			return AllocateFreeId(PROCEDURE_ID_MIN, PROCEDURE_ID_MAX);
		}
	}

	/// <summary>分配普通 Group ID：原厂 Group 固定在 21000–21999 段（实机 <c>id=21000</c>）。</summary>
	public static uint NextGroupId()
	{
		lock (ModuleIdLock)
		{
			return AllocateFreeId(GROUP_ID_MIN, GROUP_ID_MAX);
		}
	}

	/// <summary>
	/// 在指定区间内取最小未占用 ID（原厂「补空洞」语义）。区间耗尽时抛异常——
	/// 不静默回绕，避免与既有节点撞号（rule-015 报错优先）。
	/// </summary>
	private static uint AllocateFreeId(uint min, uint max)
	{
		ConcurrentDictionary<uint, SevModule> map = Instance?.AllModules;
		for (uint id = min; id <= max; id++)
		{
			if (map == null || !map.ContainsKey(id))
			{
				return id;
			}
		}
		throw new InvalidOperationException(
			$"模块 ID 区间 [{min}, {max}] 已用尽，无法分配新节点。请检查是否异常创建了大量节点。");
	}

	/// <summary>
	/// 在 <paramref name="parent"/> 的直接子模块里，按「基础名 + 序号」取最小未占用序号（从 1 起）。
	///
	/// 原厂行为（实机取证 6.9–6.13）：名称后缀**只看直接父容器内同类节点**，与外部流程无关；
	/// 也取最小空闲，删除后序号被复用（实测删「图像源3」后新建仍是「图像源3」）。
	/// 客户端只传基础名（<c>display=[图像源]</c>），序号由服务端生成——本方法即对应的服务端侧逻辑。
	/// </summary>
	public static string NextNameIn(SevModuleSet parent, string baseName)
	{
		if (string.IsNullOrEmpty(baseName))
		{
			return baseName;
		}
		HashSet<int> used = new HashSet<int>();
		if (parent != null)
		{
			foreach (SevModule child in parent.Modules)
			{
				string name = child?.Name;
				if (string.IsNullOrEmpty(name)
					|| !name.StartsWith(baseName, StringComparison.Ordinal)
					|| name.Length == baseName.Length)
				{
					continue;
				}
				if (int.TryParse(name.Substring(baseName.Length), out int index) && index > 0)
				{
					used.Add(index);
				}
			}
		}
		for (int n = 1; n < 10000; n++)
		{
			if (!used.Contains(n))
			{
				return baseName + n;
			}
		}
		throw new InvalidOperationException($"名称「{baseName}」的序号已用尽，无法生成新名称。");
	}

	public static SevIO ExternIO;

	private int proceZoomIndex = 9;

	/// <summary>
	/// 标识导入流程是否忽略全局模块
	/// </summary>
	internal static bool IsIgnoreGlobalModule;

	public static bool IsParamModifyExecute;

	public static bool IsModelModifyExecute;

	private static SevSolution instance;

	private static Dictionary<uint, WaitNotifyPage> _waitNotifyPages;

	private static Thread refreshNotifyPageThread;

	private static object waitNotifyLock;

	private static Dictionary<uint, int> _waitDoneProcedureCache;

	private static Thread refreshProcessTimeThread;

	private static object currentObj;

	internal static ConcurrentDictionary<uint, bool> _updateContinueStatus;

	/// <summary>
	/// 方案执行事件标志
	/// </summary>
	private static bool mbSolRunFlag;

	private static int mnSolRunErrorde;

	private bool isOnExecuteAfterLoad;

	private static DogStateEnum _DogState;

	private static string _strDogState;

	private static string _strDongleSerialNo;

	private static int _softLanguage;

	/// <summary>
	/// 相机数量
	/// </summary>
	private static int _cameraNum;

	/// <summary>
	/// 加密狗剩余时间(小时数)
	/// </summary>
	private static int _RemainTime;

	private static int _MemeryUsed;

	private static int _CPUUsed;

	private static int _NetUsed;

	private static Thread callbackthread;

	private static bool isCallBackThreadAlive;

	private static object threadLock;

	private static int callbackNumForReceiveStore;

	private static int callbackNumForSendStore;

	private static int maxCallBackStoreLen;

	private static object[] callbackReceiveStore;

	private static object[] callbackSendStore;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static bool IsCallBackCacheEnable__BackingField;

	/// <summary>
	/// 一键标定相关数据，导入一键标定流程时使用
	/// </summary>
	internal object importCalibData = null;

	private object customModule;

	private static bool isClearLastExecuteResult;

	private static bool isOpenSetValueToDisplay;

	private bool? isSubscribeInWindow = null;

	internal static SevSolution VirtualSol { get; }

	public static ConcurrentDictionary<string, string> ModulePathList { get; }

	/// <summary>
	/// 虚拟流程，用于存放独立group
	/// </summary>
	internal static SevIndependentProcedure VirtualPro { get; }

	/// <summary>
	/// 全局运行标志位
	/// </summary>
	private bool IsGlobalRuning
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
			}
		}
	}

	/// <summary>
	/// 辅助标志，由单独运行流程导致
	/// </summary>
	internal bool InternalContinousRunEnable => AllModules.Values.OfType<SevProcedure>().Any((SevProcedure p) => p.ContinuousRunEnable);

	/// <summary>
	/// 是否正在保存方案
	/// </summary>
	private bool IsSaving => _isSaving;

	/// <summary>
	/// 是否正在加载方案
	/// </summary>
	internal static bool IsLoading => isLoading;

	/// <summary>
	/// 方案是否有未保存的修改。
	/// 原厂由原生服务端在每次改动时置位、保存/加载时清零；本产品没有服务端，
	/// 改由内核在参数写入与模块增删处调用 <see cref="MarkModified"/> 置位，
	/// 保存成功与加载结束时清零，供 IMVS_GetSolModifyInfo（自动保存、关闭提示）读取。
	/// </summary>
	public bool IsModified { get; private set; }

	/// <summary>标记方案已修改（加载过程中产生的写入不计入）。</summary>
	public static void MarkModified()
	{
		if (!isLoading && instance != null)
		{
			instance.IsModified = true;
		}
	}

	/// <summary>清除修改标记（保存成功、加载完成、新建方案时调用）。</summary>
	public static void ClearModified()
	{
		if (instance != null)
		{
			instance.IsModified = false;
		}
	}

	#region ISevEngineGraph —— 引擎侧访问契约（显式实现，不改变原公开面）

	SevModule ISevEngineGraph.FindModule(uint moduleId)
	{
		return AllModules != null && AllModules.TryGetValue(moduleId, out SevModule module) ? module : null;
	}

	IReadOnlyList<SevModule> ISevEngineGraph.EnumerateModules()
	{
		return AllModules == null ? Array.Empty<SevModule>() : new List<SevModule>(AllModules.Values);
	}

	int ISevEngineGraph.ModuleCount => AllModules?.Count ?? 0;

	IEnumerable<SevModule> ISevEngineGraph.RootModules => Modules;

	string ISevEngineGraph.SolutionPath => this.SolutionPath;

	bool ISevEngineGraph.IsModified => this.IsModified;

	void ISevEngineGraph.MarkModified() => MarkModified();

	void ISevEngineGraph.ClearModified() => ClearModified();

	uint ISevEngineGraph.AllocateModuleId() => NextModuleId();

	void ISevEngineGraph.NotifyProcedureImported(SevProcedure procedure, int errorCode) => NotifyProcedureImported(procedure, errorCode);

	void ISevEngineGraph.NotifyGroupImported(SevModule group, int errorCode) => NotifyGroupImported(group, errorCode);

	int ISevEngineGraph.MaxModuleCount => MaxModuleCount;

	uint ISevEngineGraph.AutoSaveSolState
	{
		get => this.AutoSaveSolState;
		set => this.AutoSaveSolState = value;
	}

	bool ISevEngineGraph.ProcedureReentrantEnable
	{
		get => this.ProcedureReentrantEnable;
		set => this.ProcedureReentrantEnable = value;
	}

	uint ISevEngineGraph.ProcedureReentrantNum
	{
		get => this.ProcedureReentrantNum;
		set => this.ProcedureReentrantNum = value;
	}

	bool ISevEngineGraph.ModuleResultBufferEnable
	{
		get => this.ModuleResultBufferEnable;
		set => this.ModuleResultBufferEnable = value;
	}

	uint ISevEngineGraph.ModuleResultBufferNum
	{
		get => this.ModuleResultBufferNum;
		set => this.ModuleResultBufferNum = value;
	}

	ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY ISevEngineGraph.ProcedureRunPolicy
	{
		get => this.ProcedureRunPolicy;
		set => this.ProcedureRunPolicy = value;
	}

	#endregion

	/// <summary>
	/// 全流程百分比
	/// </summary>
	internal int ProceZoomIndex
	{
		get
		{
			byte[] array = ((ISevModule)this).UserData["ProceZoomIndex"];
			if (array == null)
			{
				return proceZoomIndex;
			}
			return int.Parse(SunEyeVision.Util.StringUtil.UTF8GetString(array));
		}
		set
		{
			if (proceZoomIndex != value)
			{
				proceZoomIndex = value;
				try
				{
					((ISevModule)this).UserData["ProceZoomIndex"] = SunEyeVision.Util.StringUtil.UTF8GetBytesPadZero(proceZoomIndex.ToString());
				}
				catch (Exception ex)
				{
					SevMessageBox.Show(ex.Message);
				}
				OnPropertyChanged("PartentZoomIndex");
			}
		}
	}

	internal static bool FailReflashFlag => _failReflashFlag;

	/// <summary>
	/// 是否接管
	/// </summary>
	internal static bool IsTakeOver => isTakeOver;

	/// <summary>
	/// 方案密码(内部使用)
	/// </summary>
	private string SolutionPassword
	{
		get
		{
			return ModuleFilePassword;
		}
		set
		{
			ModuleFilePassword = value;
		}
	}

	/// <summary>
	/// 流程ID
	/// </summary>
	public override uint ID
	{
		get
		{
			return 70000u;
		}
		set
		{
			throw new Exception("预留,未实现");
		}
	}

	/// <summary>
	/// 运行标志位（所有流程标志位的或）
	/// </summary>
	public override bool IsRunning
	{
		get
		{
			bool flag = Instance.AllModules.Values.Where((SevModule p) => p != null && p.Parent == this).OfType<SevProcedure>().Any((SevProcedure p) => p.IsRunning);
			Ioc.Get<IUnRedoService>()?.SetRunningStatus(flag);
			return flag;
		}
	}

	/// <summary>
	/// 连续运行 | 停止执行标志
	/// </summary>
	public override bool ContinuousRunEnable
	{
		get
		{
			return GloalScriptContinusRunEnable || InternalContinousRunEnable || _IsContinuousSelfExecute;
		}
		set
		{
			if (GloalScriptContinusRunEnable != value)
			{
				GloalScriptContinusRunEnable = value;
			}
			if (!value)
			{
				((ISevSolution)this).IsContinuousSelfExecute = value;
			}
			if (!value)
			{
				Modules.OfType<SevProcedure>().ToList().ForEach((SevProcedure p) =>
				{
					p.ContinuousRunEnable = value;
				});
			}
		}
	}

	/// <summary>
	/// 全局脚本连续运行|停止运行标志位
	/// </summary>
	public bool GloalScriptContinusRunEnable
	{
		get
		{
			return gloalScriptContinusRunEnable;
		}
		set
		{
			if (gloalScriptContinusRunEnable == value)
			{
				return;
			}
			if (value)
			{
				ServerSDKManager.serverSDKManager.mGlobalModuleManager.GlobalScriptStartContinueRun();
				foreach (SevProcedure item in Modules.OfType<SevProcedure>())
				{
					if (dictProcessIDStopStatus.ContainsKey(item.ID))
					{
						dictProcessIDStopStatus[item.ID] = 0u;
					}
					else
					{
						dictProcessIDStopStatus.Add(item.ID, 0u);
					}
				}
			}
			else
			{
				ServerSDKManager.serverSDKManager.mGlobalModuleManager.GlobalScriptStopRun();
				dictProcessIDStopStatus.Clear();
			}
			gloalScriptContinusRunEnable = value;
			Modules.OfType<SevProcedure>().ToList().ForEach((SevProcedure x) =>
			{
				x.IsGlobalRuning = value;
			});
			OnPropertyChanged("IsRunning");
			OnPropertyChanged("ContinuousRunEnable");
			OnPropertyChanged("GloalScriptContinusRunEnable");
		}
	}

	/// <summary>
	/// 方案路径
	/// </summary>
	public string SolutionPath
	{
		get
		{
			return ModuleFilePath;
		}
		private set
		{
			ModuleFilePath = value;
		}
	}

	/// <summary>当前方案密码（平台 seam 读取方案信息用，不对界面公开）。</summary>
	internal string PlatformPassword => SolutionPassword;

	/// <summary>
	/// 当前方案路径是否包含密码
	/// </summary>
	public bool IsHasPassword
	{		get
		{
			if (!string.IsNullOrEmpty(SolutionPassword))
			{
				return true;
			}
			return false;
		}
	}

	/// <summary>
	/// 路径获取对象
	/// </summary>
	public override object this[string sub]
	{
		get
		{
			if (sub == null)
			{
				return null;
			}
			if (sub.Length == 0)
			{
				return this;
			}
			if (sub.Contains("[Params]"))
			{
				return sub;
			}
			string[] array = sub.Split('.');
			string procInfo = array[0];
			SevModule sevModule = Modules.FirstOrDefault((SevModule p) => p.Name == procInfo);
			if (sevModule == null && procInfo == VirtualPro.Name)
			{
				sevModule = VirtualPro;
			}
			if (procInfo == "[UserVar]")
			{
				sevModule = AllModules.Values?.FirstOrDefault((SevModule p) => p != null && ((ISevModule)p).ModuleType == 5);
			}
			if (sub.Contains('.'))
			{
				return sevModule?[sub.Remove(0, array[0].Length + 1)];
			}
			return sevModule;
		}
	}

	/// <summary>
	/// 方案模块名称
	/// </summary>
	public override string StrModuleName
	{
		get
		{
			if (_StrModuleName == null)
			{
				_StrModuleName = "SolutionModule";
			}
			return _StrModuleName;
		}
		set
		{
		}
	}

	public static SevSolution Instance
	{
		get
		{
			return instance;
		}
		private set
		{
			if (instance == value)
			{
				return;
			}
			instance.AllModules.Values.ToList().ForEach((SevModule p) =>
			{
				if (p != null)
				{
					p.IsActive = false;
				}
			});
			SevSolution param = instance;
			instance = value;
			RestoreDefaultDisplay?.Invoke(SolObj, new ObjectEventArgs
			{
				Param = param
			});
		}
	}

	object ISevSolution.this[string sub] => this[sub];

	IList IChildren.Children => Modules;

	bool ISevRun.IsRunning => IsRunning || IsGlobalRuning || gloalScriptContinusRunEnable || _IsContinuousSelfExecute;

	bool ISevSolution.IsContinuousSelfExecute
	{
		get
		{
			return _IsContinuousSelfExecute;
		}
		set
		{
			if (_IsContinuousSelfExecute != value)
			{
				_IsContinuousSelfExecute = value;
				Modules.OfType<SevProcedure>().ToList().ForEach((SevProcedure x) =>
				{
					x.IsGlobalRuning = value;
				});
				OnPropertyChanged("IsRunning");
				OnPropertyChanged("ContinuousRunEnable");
				OnPropertyChanged("IsContinuousSelfExecute");
			}
		}
	}

	int IZoomIndex.PartentZoomIndex
	{
		get
		{
			return ProceZoomIndex;
		}
		set
		{
			ProceZoomIndex = value;
		}
	}

	bool ISevSolution.IsLoading => IsLoading;

	bool ISevSolution.IsSaving => IsSaving;

	bool ISevSolution.IsTakeOver => IsTakeOver;

	bool ISevSolution.IsIgnoreGlobalModule
	{
		get
		{
			return IsIgnoreGlobalModule;
		}
		set
		{
			IsIgnoreGlobalModule = value;
		}
	}

	bool ISevSolution.IsSolutionModified => IsSolModifyInfo();

	/// <summary>
	/// 获取句柄（内部使用）
	/// </summary>
	public IntPtr BaseHandle => CSevObjectBase.mhandle;

	/// <summary>
	/// 是否正在静默执行
	/// </summary>
	public bool IsOnExecuteAfterLoad
	{
		get
		{
			return isOnExecuteAfterLoad;
		}
		set
		{
			if (isOnExecuteAfterLoad != value)
			{
				isOnExecuteAfterLoad = value;
				OnPropertyChanged("IsOnExecuteAfterLoad");
			}
		}
	}

	public static DogStateEnum DogState
	{
		get
		{
			return _DogState;
		}
		set
		{
			if (_DogState != value)
			{
				_DogState = value;
				instance.OnPropertyChanged("DogState");
			}
		}
	}

	public static string StrDogState
	{
		get
		{
			return _strDogState;
		}
		set
		{
			if (_strDogState != value)
			{
				_strDogState = value;
				instance.OnPropertyChanged("StrDogState");
			}
		}
	}

	public static string StrDongleSerialNo
	{
		get
		{
			return _strDongleSerialNo;
		}
		set
		{
			if (_strDongleSerialNo != value)
			{
				_strDongleSerialNo = value;
				instance.OnPropertyChanged("StrDongleSerialNo");
			}
		}
	}

	public static int SoftLanguage
	{
		get
		{
			return _softLanguage;
		}
		set
		{
			if (_softLanguage != value)
			{
				_softLanguage = value;
				instance.OnPropertyChanged("SoftLanguage");
			}
		}
	}

	public static int CameraNum
	{
		get
		{
			return _cameraNum;
		}
		set
		{
			if (_cameraNum != value)
			{
				_cameraNum = value;
				instance.OnPropertyChanged("CameraNum");
			}
		}
	}

	public static int RemainTime
	{
		get
		{
			return _RemainTime;
		}
		set
		{
			if (_RemainTime != value)
			{
				_RemainTime = value;
				instance.OnPropertyChanged("RemainTime");
			}
		}
	}

	/// <summary>
	/// 内存使用率
	/// </summary>
	public static int MemeryUsed
	{
		get
		{
			return _MemeryUsed;
		}
		set
		{
			if (_MemeryUsed != value)
			{
				_MemeryUsed = value;
				instance.OnPropertyChanged("MemeryUsed");
			}
		}
	}

	/// <summary>
	/// CPU使用率
	/// </summary>
	public static int CPUUsed
	{
		get
		{
			return _CPUUsed;
		}
		set
		{
			if (_CPUUsed != value)
			{
				_CPUUsed = value;
				instance.OnPropertyChanged("CPUUsed");
			}
		}
	}

	/// <summary>
	/// 方案自动保存开关（1=开启、0=关闭）。
	/// 原厂由服务端保存并经 IMVS_Get/SetAutoSaveSolState 读写；本产品没有服务端，
	/// 状态挂在方案对象图上，设置页（SolutionItemsData.SaveSolTimerEnable）读写同一份值。
	/// </summary>
	public uint AutoSaveSolState { get; set; }

	/// <summary>流程可重入开关（运行策略页 IsProcesMulti）。原厂存在服务端，本产品挂在方案对象图上。</summary>
	public bool ProcedureReentrantEnable { get; set; }

	/// <summary>流程可重入次数（运行策略页 ProcessMutiNum）。</summary>
	public uint ProcedureReentrantNum { get; set; } = 5u;

	/// <summary>流程运行策略（运行策略页 ProcRunPolicy）。原厂存在服务端，本产品挂在方案对象图上。</summary>
	public ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY ProcedureRunPolicy { get; set; }

	/// <summary>模块结果缓存开关（运行策略页，与流程可重入联动）。</summary>
	public bool ModuleResultBufferEnable { get; set; }

	/// <summary>模块结果缓存数量。</summary>
	public uint ModuleResultBufferNum { get; set; } = 5u;

	/// <summary>
	/// 网络使用率
	/// </summary>
	public static int NetUsed
	{
		get
		{
			return _NetUsed;
		}
		set
		{
			if (_NetUsed != value)
			{
				_NetUsed = value;
				instance.OnPropertyChanged("NetUsed");
			}
		}
	}

	/// <summary>
	/// 是否开启回调数据缓存
	/// </summary>
	public static bool IsCallBackCacheEnable
	{
		[CompilerGenerated]
		get
		{
			return IsCallBackCacheEnable__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IsCallBackCacheEnable__BackingField = value;
		}
	}

	[ParsePropertyVisible]
	object ISevSolution.CustomModule
	{
		get
		{
			return customModule;
		}
		set
		{
			customModule = value;
		}
	}

	/// <summary>
	/// 流程执行结束后是否清空上一次执行结果
	/// </summary>
	bool ISevSolution.IsClearLastExecuteResult
	{
		get
		{
			return isClearLastExecuteResult;
		}
		set
		{
			isClearLastExecuteResult = value;
		}
	}

	/// <summary>
	/// VmIO值改变时是否通知界面
	/// </summary>
	bool ISevSolution.IsOpenSetValueToDisplay
	{
		get
		{
			return isOpenSetValueToDisplay;
		}
		set
		{
			isOpenSetValueToDisplay = value;
		}
	}

	/// <summary>
	/// 是否默认开启悬浮订阅窗口
	/// </summary>
	bool ISevSolution.IsSubscribeInWindow
	{
		get
		{
			if (!isSubscribeInWindow.HasValue)
			{
				byte[] array = null;
				bool result = false;
				try
				{
					array = Instance.UserData["IsSubscribeInWindow"];
					if (array != null)
					{
						bool.TryParse(ByteUtil.GetStringFromByte(array), out result);
					}
					isSubscribeInWindow = result;
				}
				catch (Exception)
				{
				}
			}
			return isSubscribeInWindow ?? false;
		}
		set
		{
			isSubscribeInWindow = value;
			OnPropertyChanged("IsSubscribeInWindow");
			try
			{
				byte[] value2 = null;
				if (isSubscribeInWindow.HasValue)
				{
					value2 = ByteUtil.GetBytes(isSubscribeInWindow.ToString());
				}
				Instance.UserData["IsSubscribeInWindow"] = value2;
			}
			catch (Exception)
			{
			}
		}
	}

	public event ContinuousRunStatusCallBack OnContinuousRunStatusCallBack;

	public static event EventHandler InstanceChanged;

	public static event EventHandler RestoreDefaultDisplay;

	public static event ObjectEventHandler OnSolutionLoadBeginCallBack;

	public static event EndEventHandler OnSolutionLoadEndCallBack;

	public static event ObjectEventHandler OnModelLoadWarn;

	public static event ObjectEventHandler OnSolutionSaveBeginCallBack;

	public static event EndEventHandler OnSolutionSaveEndCallBack;

	public static event ObjectEventHandler OnGlobalScriptReportCallBack;

	public static event EventHandler OnExecuteAfterLoadStart;

	public static event ObjectEventHandler OnExecuteAfterLoad;

	public static event EventHandler OnExecuteAfterLoadFinally;

	public static event ObjectEventHandler OnReportModuleData;

	/// <summary>
	/// 模块方案加载进度
	/// </summary>
	public static event ObjectEventHandler OnSolutionLoadProgressCallBack;

	public static event ObjectEventHandler OnSolutionSaveProgressCallBack;

	public static event EventHandler OnTakeOverEnd;

	public static event ObjectEventHandler OnProcessImportBeginCallBack;

	public static event EndEventHandler OnProcessImportEndCallBack;

	public static event ObjectEventHandler OnProcessImportProgressCallBack;

	public static event ObjectEventHandler OnProcessExportBeginCallBack;

	public static event ObjectEventHandler OnProcessExportProgressCallBack;

	public static event EndEventHandler OnProcessExportEndCallBack;

	public static event ObjectEventHandler OnGroupImportBeginCallBack;

	public static event EndEventHandler OnGroupImportEndCallBack;

	public static event ObjectEventHandler OnGroupImportProgressCallBack;

	public static event ObjectEventHandler OnGroupExportBeginCallBack;

	public static event EndEventHandler OnGroupExportEndCallBack;

	public static event ObjectEventHandler OnGroupExportProgressCallBack;

	public static event ObjectEventHandler OnProxyCrashNoticeCallBack;

	public static event ObjectEventHandler OnServerStatusCallBack;

	public static event ObjectEventHandler OnProcedureUnRegister;

	public static event ObjectEventHandler OnProcedureUpgradeBeginCallBack;

	public static event ObjectEventHandler OnProcedureUpgradeEndCallBack;

	public static event ObjectEventHandler OnGroupUpgradeBeginCallBack;

	public static event ObjectEventHandler OnGroupUpgradeEndCallBack;

	/// <summary>
	/// 流程工作状态
	/// </summary>
	public static event WorkStatusCallBack OnWorkStatusEvent;

	/// <summary>
	/// 加密狗状态
	/// </summary>
	public static event DongleCallBack OnDongleEvent;

	/// <summary>
	/// 开始加载方案
	/// </summary>
	public static event ModuleSolutionLoadBeginCallBack OnSolutionLoadBeginEvent;

	/// <summary>
	/// 方案加载结束
	/// </summary>
	public static event ModuleSolutionLoadEndCallBack OnSolutionLoadEndEvent;

	/// <summary>
	/// 模块方案加载进度
	/// </summary>
	public static event ModuleSolutionLoadProcessCallBack OnSolutionLoadProgressEvent;

	/// <summary>
	/// 服务状态回调 (目前服务异常时触发，状态对应错误码，VM单进程版本不触发此事件)
	/// </summary>
	public static event ServerStatusCallBack OnServerStatusEvent;

	/// <summary>
	/// 代理崩溃 (VM单进程版本不触发此事件)
	/// </summary>
	public static event ProxyCrashNotice OnProxyCrashEvent;

	/// <summary>
	/// 流程解注册状态信息
	/// </summary>
	public static event ProcedureUnRegisterCallBack OnProcedureUnRegisterEvent;

	/// <summary>
	/// 方案加载时模块错误警告信息
	/// </summary>
	public static event ModelLoadWarn OnModelLoadWarnEvent;

	/// <summary>
	/// 连续执行开始状态信息
	/// </summary>
	public static event ModuleStartContinuouslyProcessStatusCallBack OnProcessStatusStartEvent;

	/// <summary>
	/// 连续执行结束状态信息
	/// </summary>
	public static event ModuleStopRunProcessStatusCallBack OnProcessStatusStopEvent;

	/// <summary>
	/// 模块结果信息回调
	/// </summary>
	public static event ModuleResultExDataCallBack OnModuleResultCallbackEvent;

	/// <summary>
	/// 接收数据回调 (设备ID(1字节) AddressID(1字节) 数据)
	/// </summary>
	public static event CommunicationDataCallBack OnCommunicationRecvCallBackEvent;

	/// <summary>
	/// 通信状态回调 (状态 设备ID(1字节))
	/// </summary>
	public static event CommunicationDataCallBack OnCommunicationStatusCallBackEvent;

	/// <summary>
	/// 相机取图开始信息回调 需要在MVS中开启相机Event中的Frame Start
	/// </summary>
	public static event CameraCollectCallBack OnCameraCollectStartCallBackEvent;

	/// <summary>
	/// 相机取图结束信息回调
	/// </summary>
	public static event CameraCollectCallBack OnCameraCollectCallBackEvent;

	/// <summary>
	/// 相机连接状态回调（相机断线后，打开全局相机模块配置界面需要较长时间，请耐心等待！）
	/// </summary>
	public static event CameraConnectStatusCallBack OnCameraConnectStatusCallBackEvent;

	/// <summary>
	/// 相机模块添加事件
	/// </summary>
	public static event ModuleInfoCallBack OnGlobalCameraModuleAddedEvent;

	/// <summary>
	/// 相机模块删除事件
	/// </summary>
	public static event ModuleInfoCallBack OnGlobalCameraModuleDeletedEvent;

	/// <summary>
	/// 相机连接状态回调
	/// </summary>
	private event EventHandler<EventArgs> OnCameraConnectStatusCallBackEventF;

	event EventHandler<EventArgs> ISevSolution.OnCameraConnectStatusCallBackEvent
	{
		add
		{
			OnCameraConnectStatusCallBackEventF += value;
		}
		remove
		{
			OnCameraConnectStatusCallBackEventF -= value;
		}
	}

	/// <summary>
	/// 通信状态回调 (状态 设备ID(1字节))
	/// </summary>
	private event EventHandler<EventArgs> OnCommunicationStatusCallBackEventF;

	event EventHandler<EventArgs> ISevSolution.OnCommunicationStatusCallBackEvent
	{
		add
		{
			OnCommunicationStatusCallBackEventF += value;
		}
		remove
		{
			OnCommunicationStatusCallBackEventF -= value;
		}
	}

	/// <summary>
	/// 通信连接状态回调
	/// </summary>
	public static event CommuConnectCallBack OnCommuConnectCallBackEvent;

	internal event ReportModuleStatusCallBack reportModuleStatusCallBack;

	/// <summary>
	/// 相机模块重命名事件
	/// </summary>
	private static event EventHandler OnGlobalCameraModuleRenamedEvent;

	event EventHandler ISevSolution.OnGlobalCameraModuleRenamedEvent
	{
		add
		{
			OnGlobalCameraModuleRenamedEvent += value;
		}
		remove
		{
			OnGlobalCameraModuleRenamedEvent -= value;
		}
	}

	/// <summary>
	/// 新增模块事件
	/// </summary>
	private static event EventHandler OnModuleAddedEvent;

	event EventHandler ISevSolution.OnModuleAddedEvent
	{
		add
		{
			OnModuleAddedEvent += value;
		}
		remove
		{
			OnModuleAddedEvent -= value;
		}
	}

	private static event EventHandler ModuleActionEvnetChangedCallBack;

	event EventHandler ISevSolution.ModuleActionEvnetChangedCallBack
	{
		add
		{
			ModuleActionEvnetChangedCallBack += value;
		}
		remove
		{
			ModuleActionEvnetChangedCallBack -= value;
		}
	}

	/// <summary>
	/// 通过GUID路径获取对象,IO还是名字
	/// </summary>
	/// <returns></returns>
	public override object GetObjectByGUIDPath(string sub)
	{
		if (sub == null)
		{
			return null;
		}
		if (sub.Length == 0)
		{
			return this;
		}
		if (sub.Contains("[Params]"))
		{
			return sub;
		}
		string[] array = sub.Split('.');
		string procInfo = array[0];
		SevModule sevModule = Modules.FirstOrDefault((SevModule p) => p.GUID == procInfo);
		if (sevModule == null && procInfo == VirtualPro.Name)
		{
			sevModule = VirtualPro;
		}
		if (sub.Contains('.'))
		{
			return sevModule?.GetObjectByGUIDPath(sub.Remove(0, array[0].Length + 1));
		}
		return sevModule;
	}

	private void ResetInstance()
	{
		instance.AllModules.Values.ToList().ForEach((SevModule p) =>
		{
			if (p != null)
			{
				p.IsActive = false;
			}
			if (p is ISevProcedure sevProcedure)
			{
				sevProcedure.DeleteRefrence();
			}
		});
		RestoreDefaultDisplay?.Invoke(SolObj, new ObjectEventArgs());
		instance.AllModules = new ConcurrentDictionary<uint, SevModule>();
		// 方案切换：结果缓存与分发队列必须一起清空，否则上一个方案的历史结果会串到新方案。
		SevModuleResultCache.ClearAll();
		instance.ModuleFilePassword = null;
		instance.ModuleFilePath = null;
		instance.gloalScriptContinusRunEnable = false;
		ResetLazyBuilder();
		instance.isSubscribeInWindow = null;
	}

	static SevSolution()
	{
		// 平台查询 → 本地对象图：原厂由原生服务端回答，本产品直接读对象图。
		// 后端只读扁平索引（不做懒加载），避免 LoadModules 与查树互递归。
		// 原厂口径：引擎只在服务端，客户端与对象模型层都不注册后端。
		// 后端由宿主（远程客户端）或服务端（引擎本身）各自注册；未注册时平台调用会明确报错，不静默兜底。
		_failReflashFlag = true;
		_failFlagObject = new object();
		SolObj = new object();
		nGroupId = 0u;
		strGroupName = "";
		refreshParamthread = null;
		dataNumForReceiveStore = false;
		nProcessId = 0u;
		strProcessName = "";
		mbImportProcedureEndFlag = true;
		mbImportGroupEndFlag = true;
		mbExportProcedureEndFlag = true;
		MaxModuleCount = 2048;
		mbUpgradeProcedureEndFlag = true;
		mbUpgradeGroupEndFlag = true;
		VirtualSol = new SevSolution();
		ExternIO = new SevIO
		{
			Name = "TRIGGER_STRING",
			TypeName = "string"
		};
		ModulePathList = new ConcurrentDictionary<string, string>();
		IsIgnoreGlobalModule = false;
		IsParamModifyExecute = false;
		IsModelModifyExecute = true;
		instance = new SevSolution();
		_waitNotifyPages = new Dictionary<uint, WaitNotifyPage>();
		refreshNotifyPageThread = null;
		waitNotifyLock = new object();
		_waitDoneProcedureCache = new Dictionary<uint, int>();
		refreshProcessTimeThread = null;
		currentObj = new object();
		_updateContinueStatus = new ConcurrentDictionary<uint, bool>();
		mbSolRunFlag = false;
		mnSolRunErrorde = 0;
		_DogState = DogStateEnum.Default;
		_softLanguage = -1;
		_RemainTime = int.MaxValue;
		_MemeryUsed = -1;
		_CPUUsed = -1;
		_NetUsed = -1;
		callbackthread = null;
		isCallBackThreadAlive = true;
		threadLock = new object();
		callbackNumForReceiveStore = 0;
		callbackNumForSendStore = 0;
		maxCallBackStoreLen = 10000;
		callbackReceiveStore = new object[maxCallBackStoreLen];
		callbackSendStore = new object[maxCallBackStoreLen];
		IsCallBackCacheEnable__BackingField = false;
		isClearLastExecuteResult = false;
		isOpenSetValueToDisplay = true;
		string text = "";
		string currentPath = CurrentPathHelper.Instance.GetCurrentPath();
		using (StreamReader streamReader = new StreamReader(currentPath + "ModulePathGenerate.txt"))
		{
			while ((text = streamReader.ReadLine()) != null)
			{
				if (string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				string[] array = text.Split(new string[1] { " # " }, StringSplitOptions.None);
				if (array.Length < 2)
				{
					// 配置格式错误直接报错（原先会抛越界异常，掩盖真实原因）。
					throw new FormatException("ModulePathGenerate.txt 行格式错误（需要\"名称 # 相对路径 # 显示类型\"）：" + text);
				}
				ModulePathList.TryAdd(array[0], currentPath + array[1]);
			}
		}
		VirtualPro = new SevIndependentProcedure(100000u, "流程100000");
		VirtualPro.Parent = VirtualSol;
		refreshParamthread = new Thread(() =>
		{
			while (true)
			{
				if (dataNumForReceiveStore)
				{
					lock (refreshParamthread)
					{
						dataNumForReceiveStore = false;
					}
					instance.reportModuleStatusCallBack?.Invoke(default);
					VirtualPro.SevSolution_reportModuleStatusCallBack(default);
				}
				Thread.Sleep(15);
			}
		})
		{
			IsBackground = true,
			Priority = ThreadPriority.BelowNormal
		};
		refreshParamthread.Start();
		CallBackExecutAndProcessTime();
		CreateCallBackQueue();
		CallBackWaitNotify();
	}

	private static void CallBackWaitNotify()
	{
		refreshNotifyPageThread = new Thread(() =>
		{
			while (true)
			{
				try
				{
					if (_waitNotifyPages.Count > 0)
					{
						Queue<WaitNotifyPage> queue = new Queue<WaitNotifyPage>();
						lock (waitNotifyLock)
						{
							foreach (WaitNotifyPage value2 in _waitNotifyPages.Values)
							{
								queue.Enqueue(value2);
							}
							_waitNotifyPages = new Dictionary<uint, WaitNotifyPage>();
						}
						while (queue.Count > 0)
						{
							WaitNotifyPage waitNotifyPage = queue.Dequeue();
							instance.AllModules.TryGetValue(waitNotifyPage.FunID, out var value);
							if (value == null)
							{
								LogHelper.Error($"未从instance.AllModules捕获到流程{waitNotifyPage.FunID}");
							}
							else if (waitNotifyPage.OperID == 0)
							{
								(value as SevProcedure).UpdateRunStatus(waitNotifyPage.IsRunning);
							}
							else
							{
								(value as SevProcedure).UpdateContinusRunStatusSync(waitNotifyPage.IsRunning);
							}
						}
					}
				}
				catch (Exception ex)
				{
					LogHelper.Error(ex.Message + ex.StackTrace);
				}
				SpinWait.SpinUntil(() => false, 30);
			}
		})
		{
			IsBackground = true,
			Priority = ThreadPriority.BelowNormal
		};
		refreshNotifyPageThread.Start();
	}

	private static void CallBackExecutAndProcessTime()
	{
		refreshProcessTimeThread = new Thread(() =>
		{
			while (true)
			{
				if (_waitDoneProcedureCache.Count > 0)
				{
					Dictionary<uint, int> dictionary = null;
					lock (currentObj)
					{
						dictionary = _waitDoneProcedureCache;
						_waitDoneProcedureCache = new Dictionary<uint, int>();
					}
					dictionary.Keys.ToList().ForEach((uint x) =>
					{
						try
						{
							instance.AllModules.TryGetValue(x, out var value);
							value?.OnPropertyChanged("ProcessTime");
							value?.OnPropertyChanged("ExecuteCount");
						}
						catch (Exception)
						{
							LogHelper.Error("发送PopertyChanged--ProcessTime和ExecuteCount出现异常");
						}
					});
				}
				Thread.Sleep(150);
			}
		})
		{
			IsBackground = true,
			Priority = ThreadPriority.BelowNormal
		};
		refreshProcessTimeThread.Start();
	}


	/// <summary>全局变量模块的固定 ID（原厂客户端按 ID=13000 查找，见 SevModuleExtern.GetGlobalVarModule）。</summary>
	public const uint GlobalVariableModuleId = 13000u;

	/// <summary>通信模块固定 ID（原厂 PlatformSdkFunction.cs:31 的 uGlobalCommModuleID=11000；CommSet 按该 ID 查找）。</summary>
	public const uint CommManagerModuleId = 11000u;

	/// <summary>相机模块固定 ID（按原厂千位步长推定；原厂相机包不在现有样本中，待补证）。</summary>
	public const uint GlobalCameraModuleId = 12000u;

	/// <summary>控制器（光源）模块固定 ID（TitleMenueItemData.LightSet 按该 ID 查找）。</summary>
	public const uint LightControllerModuleId = 14000u;

	/// <summary>
	/// 确保方案里有全局变量模块（ID 13000）。
	/// 原厂由服务端随方案创建、客户端只按 ID 查找；本产品按原厂固定 ID 补齐，
	/// 模块包缺失或类型不匹配时直接抛错，不退化成基类空壳（否则全局变量表永远挂不上）。
	/// </summary>
	public SevModule EnsureGlobalVariableModule()
	{
		return EnsureGlobalModule("GlobalVariableModule", GlobalVariableModuleId);
	}

	/// <summary>
	/// 确保方案里有指定名字的全局模块（挂在方案根，不进流程）。
	///
	/// 两种进程形态：
	/// 1. 模式 2（RemoteBusiness=1，客户端只是代理）：由服务端按原厂 1020 <c>IMVS_AddOneModule</c> 建模块，
	///    父容器 = 方案根（1 / 10999，与 SevModule(object param) 的 CreateToModuleSet 同口径），
	///    客户端按应答的 <c>IMVS_MODULE_INFO</c> 建同 ID 投影；
	/// 2. 单进程：引擎侧补建模块与端口声明，再走原厂通道 LoadGlobleModules 建客户端节点。
	///
	/// 注意：这里绝不能再以 Modules 属性为参数调 LoadGlobleModules —— 懒加载进行中回读该属性会递归。
	/// </summary>
	public SevModule EnsureGlobalModule(string moduleName, uint preferredId)
	{
		if (string.IsNullOrEmpty(moduleName))
		{
			throw new ArgumentException("全局模块名不能为空", nameof(moduleName));
		}
		SevModule exist = Modules.FirstOrDefault(module => module != null && module.ID == preferredId);
		if (exist != null)
		{
			return exist;
		}
		if (ServerSDKAPI.IsRemoteBusinessMode)
		{
			return CreateGlobalModuleRemote(moduleName, preferredId);
		}
		SevEngineWorld world = SevEngineWorld.Instance;
		if (world.Get(preferredId) == null)
		{
			string moduleDir = null;
			ModulePathList?.TryGetValue(moduleName, out moduleDir);
			// 模块类型取包声明：GlobalVariableModule.xml=5、CommManagerModule.xml=3、GlobalCameraModule.xml=6。
			uint declaredType = SevModuleDeclaration.GetModuleType(moduleDir, moduleName);
			SevEngineModule engineModule = world.Add(preferredId, moduleName, moduleName, 0u, declaredType);
			SevEngineWorld.FillPorts(engineModule, moduleDir);
		}
		// 懒加载已完成（上面访问过 Modules）：用局部集合走原厂通道，再并入 Modules。
		SevModuleCollection<SevModule> globals = new SevModuleCollection<SevModule>();
		LoadGlobleModules(globals, coverGlobalmodu: false);
		foreach (SevModule item in globals)
		{
			Modules.Add(item);
		}
		SevModule module = Modules.FirstOrDefault(p => p != null && p.ID == preferredId);
		if (module == null || !module.IsGlobalModu)
		{
			throw new SevCoreException(-536870911,
				$"{moduleName} 创建失败：Module(sp)/x64/Global/{moduleName} 未部署或类型不匹配");
		}
		return module;
	}

	/// <summary>
	/// 服务端装载补建全局模块对象。模式 2 下客户端由 LoadGlobleModules 建投影，
	/// 服务端此前只有引擎表节点；缺模块对象时变量/通信模块的业务二进制参数
	/// （如 <c>GlobalScipt-&lt;名&gt;</c>）既无人发布也无人处理，脚本读写全局变量会返回「参数不存在」。
	/// 仅在服务端进程（无远端连接）补建，避免客户端出现第二份投影。
	/// </summary>
	internal void AttachGlobalModuleObjectForServer(uint id, string moduleName, uint moduleType)
	{
		if (id == 0u || string.IsNullOrEmpty(moduleName) || ServerSDKAPI.HasRemoteClient)
		{
			return;
		}
		if (Modules.Any(module => module != null && module.ID == id))
		{
			return;
		}
		ImvsSdkDefine.IMVS_MODULE_INFO info = new ImvsSdkDefine.IMVS_MODULE_INFO
		{
			nNodeID = id,
			strModuleName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(moduleName, 64),
			strDisplayName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(moduleName, 256),
			nModuleType = moduleType,
			strModuleGUID = new byte[256],
			nReserved = new uint[4]
		};
		SevModule created = SevModuleSet.CreatModuleByInfo(info);
		if (created == null)
		{
			SunEyeVision.Log.LogHelper.Error($"[方案装载] 服务端补建全局模块失败 id={id} name={moduleName}");
			return;
		}
		if (!created.IsGlobalModu)
		{
			// 包缺失时 CreateModuleToolReCore 会退化成普通 SevModule，模块不会从方案变量表
			// 建立 GlobalScipt-<名> 取值通道；这里直接暴露，避免脚本读值静默失败。
			SunEyeVision.Log.LogHelper.Error(
				$"[方案装载] 服务端补建全局模块类型不符 id={id} name={moduleName} 实际类型={created.GetType().FullName}");
			return;
		}
		created.PreAddModuleTo(this);
		Modules.Add(created);
		// 装载后变量表是否真的物化成 GlobalScipt-<名> 通道，决定脚本（PlatformSdkFunction.cs:336
		// 读 13000 的 GlobalScipt-<名>）能否取到值，故与模块对象一并记录。
		IDictionary<string, byte[]> binary = SevEngineWorld.Instance.BinaryParams(id);
		int scriptChannels = binary.Keys.Count(key => key.StartsWith("GlobalScipt-", StringComparison.Ordinal));
		SunEyeVision.Log.LogHelper.Info(
			$"[方案装载] 服务端补建全局模块对象 id={id} type={created.GetType().Name} 二进制参数={binary.Count} 取值通道={scriptChannels}");
	}

	/// <summary>
	/// 模式 2 下建全局模块：服务端负责建模块与端口（原厂 1020 <c>IMVS_AddOneModule</c>），
	/// 客户端按应答的 <c>IMVS_MODULE_INFO</c> 建同 ID 投影节点。客户端引擎不持有该模块，
	/// 参数/界面参数读写经平台命令回服务端（1016 / 1060 / 3027）。
	/// </summary>
	private SevModule CreateGlobalModuleRemote(string moduleName, uint preferredId)
	{
		if (!ServerSDKAPI.HasRemoteClient)
		{
			throw new SevCoreException(-536870911,
				$"模式 2 下 {moduleName} 必须由服务端创建，但当前未连上服务端（RemoteBusiness=1 且无客户端连接）。");
		}
		ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO input = new ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO
		{
			nParentNodeType = 1u,
			nParentNodeID = 10999u,
			strModuleDllName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(moduleName, 64),
			strDisplayName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(moduleName, 256),
			nWaitTime = 5000u
		};
		ImvsSdkDefine.IMVS_MODULE_INFO info = new ImvsSdkDefine.IMVS_MODULE_INFO
		{
			strModuleName = new byte[64],
			strDisplayName = new byte[256],
			strModuleGUID = new byte[256],
			nReserved = new uint[4]
		};
		int code = ServerSDKAPI.IMVS_AddOneModule(CSevObjectBase.mhandle, ref input, ref info);
		if (code != 0)
		{
			throw new SevCoreException(code,
				$"服务端创建 {moduleName} 失败：0x{code:X8}（Module(sp)/x64/Global/{moduleName} 未部署或服务端未就绪）。");
		}
		if (info.nNodeID != preferredId)
		{
			// 服务端按固定 ID 建模块（11000 通信 / 13000 变量 / 14000 控制器…）；ID 不一致说明
			// 服务端没有该模块名的固定号或已被别的模块占用，直接暴露，避免客户端按错 ID 查不到。
			throw new SevCoreException(-536870911,
				$"服务端为 {moduleName} 分配的 ID={info.nNodeID} 与预期 {preferredId} 不一致。");
		}
		// 与服务端同 ID 的投影节点：类型映射与加载通道 LoadGlobleModules 同一入口，
		// 端口/内部表仍由该模块自身按服务端参数重建。
		SevModule created = SevModuleSet.CreatModuleByInfo(info);
		if (created == null || !created.IsGlobalModu)
		{
			throw new SevCoreException(-536870911,
				$"{moduleName} 投影创建失败：Module(sp)/x64/Global/{moduleName} 未部署或类型不匹配");
		}
		created.PreAddModuleTo(this);
		Modules.Add(created);
		return created;
	}

	private SevSolution()
	{
	}

	/// <summary>
	/// 该类型模块是否加载
	/// </summary>
	/// <param name="moduleType"></param>
	/// <returns></returns>
	bool ISevSolution.IsModuleTypeLoaded(string moduleType)
	{
		return AllModules.Values.Any((SevModule p) => p.StrModuleName == moduleType);
	}

	/// <summary>
	/// 返回路径列表(内部使用)
	/// </summary>
	/// <returns></returns>
	List<string> ISevSolution.GetAllModulePathList()
	{
		List<string> list = new List<string>();
		ICollection<SevModule> values = instance.AllModules.Values;
		return (from p in values.OfType<ISevModule>()
			select p.ModuleDir).Distinct().ToList();
	}

	List<ISevModule> ISevSolution.GetAllModule()
	{
		ICollection<SevModule> values = instance.AllModules.Values;
		return values.OfType<ISevModule>().ToList();
	}

	/// <summary>
	/// 关闭全部模块回调(已弃用)
	/// </summary>
	[Obsolete("CH: 弃用,推荐(DisableModulesCallback()) | EN: Obsolete,recommend(DisableModulesCallback())", false)]
	void ISevSolution.CloseAllModulesCallBack()
	{
		List<SevModule> list = new List<SevModule>();
		GetAllModule(list);
		List<SevModule> list2 = list.Where((SevModule p) => p.ReportResultEnable)?.ToList();
		foreach (SevModule item in list2)
		{
			((ISevModule)item).SubscribeCount = 0;
			item.ReportResultEnable = false;
		}
	}

	/// <summary>
	/// 重置所有模块回调状态
	/// </summary>
	void ISevSolution.ResetAllModulesCallBackStatus()
	{
		try
		{
			List<SevModule> list = Instance.AllModules.Values.ToList();
			foreach (SevProcedure item in list.OfType<SevProcedure>())
			{
				ISevProcedure sevProcedure;
				if ((sevProcedure = item) != null && sevProcedure.NeedGetAllModulesCallBack)
				{
					ServerSDKManager.serverSDKManager.mSolutionManager.SetAllReportModuleResult();
					return;
				}
			}
			List<uint> list2 = list?.Where((SevModule p) => p.ReportResultEnable)?.Select((SevModule p) => p.ID)?.ToList();
			if (list2 == null || list2.Count == 0)
			{
				ServerSDKManager.serverSDKManager.mSolutionManager.SetNoneReportModuleResult();
				return;
			}
			ImvsSdkDefine.IMVS_REPORT_MODULE_RES_INFO_LIST reportModuleResult = new ImvsSdkDefine.IMVS_REPORT_MODULE_RES_INFO_LIST
			{
				nNum = list2.Count,
				anReportModuIds = new uint[2064]
			};
			for (int num = 0; num < list2.Count; num++)
			{
				reportModuleResult.anReportModuIds[num] = list2[num];
			}
			ServerSDKManager.serverSDKManager.mSolutionManager.SetReportModuleResult(reportModuleResult);
		}
		catch (Exception ex)
		{
			if (ex is SevCoreException ex2)
			{
				LogHelper.Error(ErrorCodeInfo.GetErrorInfo(ex2.errorCode) + "Error Code = " + ex2.errorCode);
			}
		}
	}

	void ISevSolution.Import(string path)
	{
		Import(path);
	}

	void ISevSolution.Import(string path, string password)
	{
		Import(path, password);
	}

	void ISevSolution.SetServerReadyEvent()
	{
		TempSevSolution.Init();
		try
		{
			ServerSDKManager.serverSDKManager.mSolutionManager.SetServerReadyEvent();
		}
		catch (Exception)
		{
		}
	}

	void ISevSolution.Export(string path, string password, bool bDisplayProgress)
	{
		Export(path, password, bDisplayProgress);
	}

	void ISevSolution.ExportAs(string path, string password, bool bDisplayProgress)
	{
		ExportAs(path, password, bDisplayProgress);
	}

	ISevProcedure ISevSolution.CreateProcedure()
	{
		ImvsSdkDefine.IMVS_PROCESS_INFO data = CreateToProcessInfo();
		return ChangToProcess(data);
	}

	/// <summary>
	/// 新建方案(内部使用)
	/// </summary>
	void ISevSolution.CreatNewInstance()
	{
		TempSevSolution.Init();
		SolutionPassword = "";
		ServerSDKManager.serverSDKManager.mSolutionManager.CloseSolution();
		Instance = new SevSolution();
		// 原厂路径：CreatNewProcedure → new SevProcedure(this) → CreateToModuleSet
		// → SyncAddOneModule（服务端分配 id 并回填显示名，默认流程自动编号为「流程1」）。
		// 此前改用 CreateProcedure() 走本地创建，绕过了服务端，流程既没有服务端 id、也不会编号。
		Instance.CreatNewProcedure();
	}

	bool ISevSolution.CheckBeforeRun(ref string message)
	{
		return CheckBeforeRun(ref message);
	}

	/// <summary>
	/// 显示进度条(内部使用)
	/// </summary>
	void ISevSolution.DisplayProgress(string message)
	{
		Instance.DisplayProgress(message);
	}

	/// <summary>
	/// 关闭进度条(内部使用)
	/// </summary>
	void ISevSolution.CloseProgress()
	{
		Instance.CloseProgress();
	}

	private static void CheckSol(string path, string password)
	{
		if (string.IsNullOrEmpty(path))
		{
			throw new SevCoreException(-536870397, "(SevSolution.Load(string path)) path:" + AppLocalizationService.GetLang("Lang_ParamErr"));
		}
		uint nHasPwd = 0u;
		uint nValidFormat = 0u;
		ServerSDKManager.serverSDKManager.mSolutionManager.CheckSolution(path, ref nHasPwd, ref nValidFormat);
		if (nHasPwd == 1 && string.IsNullOrEmpty(password))
		{
			throw new SevCoreException(-536868864, "(SevSolution.Load(string path)) " + AppLocalizationService.GetLang("请输入密码"));
		}
	}

	private static bool InternalExport(string path = null, string password = null, bool bDisplayProgress = true, bool isExportAs = false, string initDir = null)
	{
		try
		{
			TempSevSolution.Init();
			if (Instance._isSaving)
			{
				return false;
			}
			Instance._isSaving = true;
			LogHelper.Debug($"InternalExport_isSaving_{Instance._isSaving}");
			string text = "";
			Instance.isDisplayProgress = bDisplayProgress;
			if (password == null)
			{
				if (Instance.SolutionPassword != null)
				{
					text = Instance.SolutionPassword;
				}
			}
			else
			{
				text = password;
			}
			if (path == null)
			{
				path = ((isExportAs || Instance.ModuleFilePath == null) ? ServerSDKManager.serverSDKManager.mCollectionManager.OpenExportDialog("Lang_SolutionFile", "|*." + AppFileExtension.Solution, initDir) : Instance.ModuleFilePath);
			}
			if (string.IsNullOrEmpty(path))
			{
				Instance._isSaving = false;
				return false;
			}
			ServerSDKManager.serverSDKManager.mSolutionManager.SyncSaveSolution(path, text, IntPtr.Zero, 0u);
			Instance.SolutionPassword = text;
			Instance.SolutionPath = path;
			return true;
		}
		catch (Exception ex)
		{
			Instance._isSaving = false;
			LogHelper.Debug($"InternalExport0_isSaving_{Instance._isSaving}");
			Instance.SolutionPath = string.Empty;
			throw ex;
		}
	}

	private string BaseSave()
	{
		return base.Save();
	}

	private string BaseSaveAs(string path, string passWord)
	{
		return base.SaveAs(path, passWord);
	}

	internal static IMVSGroup internalImportIndependentGroup(string path, string password = null)
	{
		try
		{
			TempSevSolution.Init();
			ImvsSdkDefine.IMVS_MODULE_INFO proInfo = ServerSDKManager.serverSDKManager.mCollectionManager.ImportIndependentGroup(100000u, path, password, 0u);
			string str = "IMVSGroup";
			proInfo.strModuleName = SunEyeVision.Util.StringUtil.UTF8GetFixLenBytes(str, 64);
			// 单进程：导入已在进程内按 proInfo.nNodeID 就地建好节点（原厂由服务端建、客户端再建一份本地副本），
			// 存在则直接复用，避免同一 ID 出现两个实例、参数丢失。
			IMVSGroup iMVSGroup = null;
			if (Instance != null && Instance.AllModules.TryGetValue(proInfo.nNodeID, out SevModule created))
			{
				iMVSGroup = created as IMVSGroup;
			}
			if (iMVSGroup == null)
			{
				iMVSGroup = SevModuleSet.CreatModuleByInfo(proInfo) as IMVSGroup;
			}
			iMVSGroup.Parent = VirtualPro;
			iMVSGroup.ModuleFilePath = path;
			iMVSGroup.ModuleFilePassword = password;
			if (!VirtualPro.Modules.Contains(iMVSGroup))
			{
				VirtualPro.Modules.Add(iMVSGroup);
			}
			return iMVSGroup;
		}
		catch (Exception ex)
		{
			throw GetSevException(ex);
		}
	}

	internal static SevProcedure InternalImportProcedure(string strPath, string strPassword, bool isForceIgnoreGlobal = true, uint nIdAllocateWay = 0u, object calibData = null)
	{
		TempSevSolution.Init();
		string strPath2 = strPath;
		return ImportProFile(ref strPath2, strPassword, isForceIgnoreGlobal, nIdAllocateWay, isFromCopy: false, isFromCalibration: true, calibData) as SevProcedure;
	}

	private static void Delete_Process(UnRedo_ProcessData data, IUnRedoParams unRedoParams)
	{
		object obj = Instance[data.FullName];
		if (data.Path == null)
		{
			data.Path = (string)(obj as SevProcedure).Export();
		}
		if (obj != null)
		{
			(obj as SevProcedure).Dispose();
		}
	}

	private static void Import_Process(UnRedo_ProcessData data, IUnRedoParams unRedoParams)
	{
		if (data.Path != null)
		{
			ImportProFile(ref data.Path, null, isForceIgnoreGlobal: true, 1u);
		}
		else
		{
			((ISevSolution)instance).CreateProcedure();
		}
	}

	internal static object Export_Procedure(SevProcedure sevProcedure)
	{
		sevProcedure.UserData["CalibData"] = null;
		string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
		if (!Directory.Exists(baseDirectory + "\\TempFiles"))
		{
			Directory.CreateDirectory(baseDirectory + "\\TempFiles");
		}
		string text = baseDirectory + "TempFiles\\0." + AppFileExtension.Process;
		string text2 = "." + AppFileExtension.Process;
		string directoryName = Path.GetDirectoryName(text);
		string text3 = text;
		string text4 = null;
		if (File.Exists(text3))
		{
			for (uint num = 1u; num <= 800; num++)
			{
				text3 = directoryName + "\\" + num + text2;
				if (!File.Exists(text3))
				{
					text4 = text3;
					break;
				}
			}
		}
		else
		{
			text4 = text3;
		}
		string text5 = text4;
		LogHelper.Info("Export proPath: " + text5);
		try
		{
			mbExportProcedureEndFlag = false;
			ServerSDKManager.serverSDKManager.mCollectionManager.ExportProcess(sevProcedure.ID, text5, "");
			SyncWaitor.Wait(ref mbExportProcedureEndFlag);
		}
		catch (SevCoreException ex)
		{
			if (ex.errorCode != 0 && ex.errorCode == -536870093)
			{
				string text6 = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
				text6 = text6 + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
				SevMessageBox.Show(text6, MessageIcons.Error);
			}
			text5 = null;
		}
		return text5;
	}

	internal static IMVSGroup internalImportGroup(ISevModuleSet moduleSet, string strPath = null, string strPassword = null, uint nIdAllocateWay = 0u, bool isFromCopy = false)
	{
		TempSevSolution.Init();
		if (!mbImportGroupEndFlag)
		{
			return null;
		}
		SevModule obj = moduleSet as SevModule;
		if (obj == null || obj.disposedValue)
		{
			return null;
		}
		string text = null;
		bool flag = true;
		if (strPath == null)
		{
			string initPath = ConfigurationHelper.INIGetStringValue("OpenGroup");
			text = ServerSDKManager.serverSDKManager.mCollectionManager.OpenImportDialog("Group文件", "|*." + AppFileExtension.Group, initPath);
			if (File.Exists(text))
			{
				ConfigurationHelper.INISetStringValue("OpenGroup", Path.GetDirectoryName(text));
			}
		}
		else
		{
			text = strPath;
			flag = false;
		}
		if (!string.IsNullOrEmpty(text))
		{
			ImvsSdkDefine.IMVS_FILE_VERSION_INFO pstVersionInfo = default;
			if (ServerSDKAPI.IMVS_GetGroVersion(CSevObjectBase.mhandle, text, "", ref pstVersionInfo) == 0)
			{
				string lang = AppLocalizationService.GetLang("Lang_version");
				if (string.Compare(pstVersionInfo.strCurrentVesionInfo, "V4.0.0") < 0)
				{
					SevMessageBox.Show(AppLocalizationService.GetLang("Lang_SolVersion_OutOfDate") + "\r\n" + AppLocalizationService.GetLang("版本信息") + pstVersionInfo.strCurrentVesionInfo, MessageIcons.Error);
					return null;
				}
				if (string.Compare(pstVersionInfo.strCurrentVesionInfo, lang) < 0)
				{
					string compatibleToolPath = PlatformIdentity.GetOwnPath(PlatformIdentity.CompatibleToolExecutableName);
					if (!File.Exists(compatibleToolPath) || !File.Exists(compatibleToolPath + ".config"))
					{
						SevMessageBox.Show(PlatformIdentity.CompatibleToolExecutableName + AppLocalizationService.GetLang("Lang_FileNotEixt"), MessageIcons.Ok, MessageButtons.NoButton, 3000u);
						return null;
					}
					mbUpgradeGroupEndFlag = false;
					OnGroupUpgradeBeginCallBack?.Invoke(SolObj, new ObjectEventArgs
					{
						Param = (AppLocalizationService.GetLang("group_upgrade") ?? "")
					});
					string text2 = Path.GetDirectoryName(text) + "\\" + Path.GetFileNameWithoutExtension(text) + "_";
					int? num = null;
					string text3;
					do
					{
						text3 = text2 + lang + ((!num.HasValue) ? "" : $"_{num}") + Path.GetExtension(text);
						num = (num ?? 0) + 1;
					}
					while (File.Exists(text3));
					// 只终止本产品安装目录内的兼容工具进程；同名的原厂 CompatibleTool 进程不终止。
					PlatformIdentity.KillOwnProcesses(PlatformIdentity.CompatibleToolProcessName, 10000);
					string text4 = text3;
					Process process = new Process();
					process.StartInfo.FileName = compatibleToolPath;
					process.StartInfo.WorkingDirectory = AppDomain.CurrentDomain.SetupInformation.ApplicationBase;
					// 原厂数据契约：兼容工具的命令行首参固定为 "VMGroup"，改名会让该工具不认。
					process.StartInfo.Arguments = "VMGroup;\"" + text + "\";;\"" + text3 + "\";" + lang;
					process.StartInfo.UseShellExecute = false;
					process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
					process.StartInfo.CreateNoWindow = true;
					process.StartInfo.RedirectStandardOutput = true;
					process.StartInfo.RedirectStandardError = true;
					process.Start();
					process.WaitForExit();
					string strMsg = process.StandardOutput.ReadToEnd();
					OnGroupUpgradeEndCallBack?.Invoke(SolObj, null);
					if (!File.Exists(text4))
					{
						SevMessageBox.Show(AppLocalizationService.GetLang("group_upgrade_fail") ?? "", strMsg, MessageIcons.Error);
						return null;
					}
					text = text4;
					SevMessageBox.Show(AppLocalizationService.GetLang("group_upgraded") + "\r\n" + Path.GetFileName(text), MessageIcons.Ok);
				}
			}
		}
		if (text != null)
		{
			if (!isFromCopy)
			{
				Ioc.Get<IUnRedoService>()?.Register(new RootOperation(), AppLocalizationService.GetLang("Lang_ImportGroup") + ": " + text);
			}
			SevModuleSet sevModuleSet = moduleSet as SevModuleSet;
			try
			{
				LogHelper.Info("Import group path: " + text);
				instance.importGroupModuleSet = moduleSet;
				// 先置等待标志再发起导入：本产品导入在进程内同步完成并立刻回调，
				// 若在调用之后才清零，会把刚置上的完成标志冲掉，导致 Wait 永远等不到。
				mbImportGroupEndFlag = false;
				if (moduleSet is IMVSGroup)
				{
					ServerSDKManager.serverSDKManager.mCollectionManager.ImportGroup(sevModuleSet.Root.ID, sevModuleSet.ID, text, strPassword ?? "", nIdAllocateWay);
				}
				else
				{
					ServerSDKManager.serverSDKManager.mCollectionManager.ImportGroup(sevModuleSet.ID, 0u, text, strPassword ?? "", nIdAllocateWay);
				}
				SyncWaitor.Wait(ref mbImportGroupEndFlag);
				instance.importGroupModuleSet = null;
				if (instance.importedGroupModule != null)
				{
					IMVSGroup iMVSGroup = instance.importedGroupModule as IMVSGroup;
					if (iMVSGroup != null)
					{
						iMVSGroup.Parent = moduleSet;
						IUnRedoService unRedoService = Ioc.Get<IUnRedoService>();
						if (unRedoService != null && unRedoService.IsNeedExport())
						{
							object obj2 = new SevModuleDataInfo
							{
								strModuleFullName = iMVSGroup.FullName
							};
							string displayName = AppLocalizationService.GetLang("增加") + AppLocalizationService.GetLang("Lang_Modu") + ":" + iMVSGroup.FullName.Substring(iMVSGroup.FullName.LastIndexOf('.') + 1);
							Ioc.Get<IUnRedoService>()?.Register(new ModuleUnRedoOperation(iMVSGroup.Import_Module, iMVSGroup.Delete_Module, obj2 as SevModuleDataInfo, iMVSGroup.Update_Module), displayName);
						}
						LogHelper.Info("Add module:" + iMVSGroup.Name);
					}
					instance.importedGroupModule = null;
					iMVSGroup.ModuleFilePath = text;
					iMVSGroup.ModuleFilePassword = strPassword;
					return iMVSGroup;
				}
			}
			catch (SevCoreException ex)
			{
				string text5 = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
				text5 = text5 + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ImportGroupFail"), text5, MessageIcons.Error);
				LogHelper.Error("Import group error:" + text);
			}
		}
		else
		{
			LogHelper.Error("Import group path is empty.");
		}
		return null;
	}

	/// <summary>
	/// 导入Group时特殊处理
	/// </summary>
	private void ModifyImportGroup(IMVSGroup Group)
	{
		foreach (SevModule module in Group.Modules)
		{
			if (module is IMVSGroup iMVSGroup)
			{
				ModifyImportGroup(iMVSGroup);
			}
			else if (module.IsImportProcess)
			{
				module.ImportProcess();
			}
		}
	}

	/// <summary>
	/// 方案另存为
	/// </summary>
	private static void ExportAs(string path, string password = null, bool bDisplayProgress = true)
	{
		try
		{
			TempSevSolution.Init();
			if (Instance._isSaving)
			{
				return;
			}
			Instance._isSaving = true;
			LogHelper.Debug($"ExportAs_isSaving_{Instance._isSaving}");
			Instance.isDisplayProgress = bDisplayProgress;
			string strPassword = "";
			if (password == null)
			{
				if (Instance.SolutionPassword != null)
				{
					strPassword = Instance.SolutionPassword;
				}
			}
			else
			{
				strPassword = password;
			}
			ServerSDKManager.serverSDKManager.mSolutionManager.SyncSaveSolution(path, strPassword, IntPtr.Zero, 0u);
		}
		catch (SevCoreException ex)
		{
			Instance._isSaving = false;
			LogHelper.Debug($"ExportAs1_isSaving_{Instance._isSaving}");
			string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
			text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
			if (bDisplayProgress)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_SolSaveFail"), text, MessageIcons.Error);
			}
			LogHelper.Error("ExportAs error:" + text);
		}
		catch (Exception ex2)
		{
			Instance._isSaving = false;
			LogHelper.Debug($"ExportAs2_isSaving_{Instance._isSaving}");
			if (bDisplayProgress)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_SolSaveFail"), ex2.Message, MessageIcons.Error);
			}
			LogHelper.Error("ExportAs error:" + ex2.Message);
		}
	}

	private void CreatNewProcedure()
	{
		new SevProcedure(this);
	}

	internal override void UpdateContinusRunStatus(bool isRun)
	{
		gloalScriptContinusRunEnable = isRun;
		AllModules.Values.OfType<SevProcedure>().ToList().ForEach((SevProcedure x) =>
		{
			x.UpdateGlobalRunStatus(isRun);
		});
		OnPropertyChanged("IsRunning");
		OnPropertyChanged("ContinuousRunEnable");
		OnPropertyChanged("GloalScriptContinusRunEnable");
	}

	/// <summary>
	/// 加载流程
	/// </summary>
	private SevProcedure ChangToProcess(ImvsSdkDefine.IMVS_PROCESS_INFO data, object calibData = null)
	{
		SevModule sevModule = SevModuleSet.CreatModuleByInfo(data);
		if (calibData != null)
		{
			if (calibData is IParent)
			{
				(calibData as IParent).Parent = sevModule;
			}
			(sevModule as ISevProcedure).NeedGetAllModulesCallBack = true;
			(sevModule as ISevProcedure).CalibrationData = calibData;
		}
		(sevModule as ISevProcedure).IsBootMode = calibData != null;
		Modules.Add(sevModule);
		return sevModule as SevProcedure;
	}

	/// <summary>
	/// 运行前检查
	/// </summary>
	private bool CheckBeforeRun(ref string message)
	{
		IEnumerable<SevProcedure> source = instance.Modules.OfType<SevProcedure>();
		ISevProcedure sevProcedure;
		if ((sevProcedure = source.FirstOrDefault((SevProcedure x) => ((IChildren)x).Children.Count == 0)) != null)
		{
			message = sevProcedure.Name + ":" + AppLocalizationService.GetLang("等待添加组件");
			return false;
		}
		string sevModuleName = "";
		ISevProcedure sevProcedure2;
		if ((sevProcedure2 = source.FirstOrDefault((SevProcedure x) =>
		{
			ISevModule sevModule;
			if ((sevModule = (from p in ((IChildren)x).Children.OfType<ISevModule>()
				where !p.IsForbidden
				select p).FirstOrDefault((ISevModule p) => (!p.IsReady) ?? false)) != null)
			{
				sevModuleName = sevModule.ID + " " + sevModule.Name;
				return true;
			}
			return false;
		})) != null)
		{
			message = sevProcedure2.Name + ":" + sevModuleName + " " + AppLocalizationService.GetLang("Param not Complete");
			return false;
		}
		return true;
	}

	private static string UnRedoMaskMessage()
	{
		return string.IsNullOrEmpty(Ioc.Get<IUnRedoService>()?.GetExportMessage()) ? "流程导出中" : Ioc.Get<IUnRedoService>()?.GetExportMessage();
	}

	/// <summary>
	/// 加载流程(内部使用)
	/// </summary>
	protected override void LoadModules()
	{
		SevModuleCollection<SevModule> sevModuleCollection = new SevModuleCollection<SevModule>();
		try
		{
			LoadProcedures(sevModuleCollection);
			LoadGlobleModules(sevModuleCollection);
		}
		catch
		{
		}
		finally
		{
			Modules = sevModuleCollection;
		}
	}

	/// <summary>
	/// 加载流程
	/// </summary>
	private void LoadProcedures(SevModuleCollection<SevModule> moduleList)
	{
		try
		{
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? allProcessList = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllProcessList();
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? iMVS_PROCESS_INFO_LIST = allProcessList;
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST valueOrDefault = iMVS_PROCESS_INFO_LIST.GetValueOrDefault();
			if (!iMVS_PROCESS_INFO_LIST.HasValue)
			{
				return;
			}
			for (int i = 0; i < valueOrDefault.nNum; i++)
			{
				ImvsSdkDefine.IMVS_PROCESS_INFO proInfo = valueOrDefault.astProcessInfo[i];
				SevModule sevModule = SevModuleSet.CreatModuleByInfo(proInfo);
				sevModule.PreAddModuleTo(this);
				moduleList.Add(sevModule);
				if (!_updateContinueStatus.TryGetValue(sevModule.ID, out var value))
				{
					continue;
				}
				sevModule.UpdateContinusRunStatus(value);
				lock (waitNotifyLock)
				{
					if (_waitNotifyPages.ContainsKey(sevModule.ID))
					{
						_waitNotifyPages[sevModule.ID] = new WaitNotifyPage
						{
							OperID = 1,
							FunID = sevModule.ID,
							IsRunning = value
						};
					}
					else
					{
						_waitNotifyPages.Add(sevModule.ID, new WaitNotifyPage
						{
							OperID = 1,
							FunID = sevModule.ID,
							IsRunning = value
						});
					}
				}
			}
		}
		catch (SevCoreException ex)
		{
			if (ex.errorCode != -536869120)
			{
				throw ex;
			}
		}
	}

	/// <summary>
	/// 加载全局模块(内部使用)
	/// </summary>
	internal void LoadGlobleModules(SevModuleCollection<SevModule> moduleList, bool coverGlobalmodu = false)
	{
		try
		{
			ImvsSdkDefine.IMVS_MODULE_INFO_LIST? allGlobalModule = ServerSDKManager.serverSDKManager.mGlobalModuleManager.GetAllGlobalModule();
			ImvsSdkDefine.IMVS_MODULE_INFO_LIST? iMVS_MODULE_INFO_LIST = allGlobalModule;
			ImvsSdkDefine.IMVS_MODULE_INFO_LIST valueOrDefault = iMVS_MODULE_INFO_LIST.GetValueOrDefault();
			if (!iMVS_MODULE_INFO_LIST.HasValue)
			{
				return;
			}
			for (int i = 0; i < valueOrDefault.nNum; i++)
			{
				ImvsSdkDefine.IMVS_MODULE_INFO proInfo = valueOrDefault.astModuleInfo[i];
				if (Enumerable.Count(moduleList, (SevModule p) => p.ID == proInfo.nNodeID) > 0)
				{
					if (coverGlobalmodu)
					{
						moduleList.FirstOrDefault((SevModule p) => p.ID == proInfo.nNodeID)?.ReloadModule();
					}
				}
				else
				{
					SevModule sevModule = SevModuleSet.CreatModuleByInfo(proInfo);
					sevModule.PreAddModuleTo(this);
					moduleList.Add(sevModule);
				}
			}
		}
		catch (SevCoreException ex)
		{
			if (ex.errorCode != -536869120)
			{
				throw ex;
			}
		}
	}

	/// <summary>
	/// 取方案级全局变量模块（ID 13000）；不存在时创建并挂到方案下。
	///
	/// 创建只有一处：<see cref="EnsureGlobalVariableModule"/>（加载、工程与窗口路径共用）。
	/// </summary>

	private void DisplayProgress(string message)
	{
		OnSolutionLoadBeginCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = message
		});
	}

	private void CloseProgress()
	{
		EndEventArgs e = new EndEventArgs();
		e.ErrorCode = 0;
		OnSolutionLoadEndCallBack?.Invoke(SolObj, e);
	}

	protected override List<LinkModuleInfo> GetLinkStack(string type, bool isCurrentLevel)
	{
		if (isCurrentLevel)
		{
			return null;
		}
		List<LinkModuleInfo> linkInfos = new List<LinkModuleInfo>();
		ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? allProcessList = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllProcessList();
		if (allProcessList.HasValue && allProcessList.HasValue)
		{
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? iMVS_PROCESS_INFO_LIST = allProcessList;
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST proList = iMVS_PROCESS_INFO_LIST.GetValueOrDefault();
			if (iMVS_PROCESS_INFO_LIST.HasValue)
			{
				int i;
				for (i = 0; i < proList.nNum; i++)
				{
					List<LinkModuleInfo> linkStackInner = GetLinkStackInner(type, proList.astProcessInfo[i].nProcID, 1u, isCurrentLevel: false);
					linkStackInner.ForEach((LinkModuleInfo x) =>
					{
						x.RootID = proList.astProcessInfo[i].nProcID;
						linkInfos.Add(x);
					});
				}
			}
		}
		return linkInfos;
	}

	protected override SevModule CreateLinkModuleTrans(LinkModuleInfo moduleInfo, int index)
	{
		SevModuleSet sevModuleSet = Instance.Modules.FirstOrDefault((SevModule x) => x.ID == moduleInfo.RootID) as SevModuleSet;
		if (sevModuleSet == null && VirtualPro.ID == moduleInfo.RootID)
		{
			sevModuleSet = VirtualPro;
			return (sevModuleSet.Modules.FirstOrDefault((SevModule x) => x.ID == moduleInfo.ParentID) is SevModuleSet sevModuleSet2) ? sevModuleSet2.CreateLinkModule(moduleInfo, index) : null;
		}
		return sevModuleSet?.CreateLinkModule(moduleInfo, index);
	}

	/// <summary>
	/// CH: 获取加密狗信息 目前仅用于校验加密狗 | EN: Get information of dongle. Currently only used to check dongle.
	/// </summary>
	public static void GetDongleInfo()
	{
		int num = ServerSDKAPI.IMVS_GetDongleInfo();
		if (num != 0)
		{
			throw new SevCoreException(num);
		}
	}

	/// <summary>
	/// CH: 导入方案,功能与Import一致 | EN: Load solution
	/// </summary>
	/// <param name="path">方案路径</param>
	/// <param name="password">方案密码</param>
	/// <param name="isSilentExecute">是否静默执行</param>
	public static void Load(string path, string password = null, bool isSilentExecute = false)
	{
		try
		{
			TempSevSolution.Init();
			CheckSol(path, password);
			Import(path, password);
			// 模式 2（UI 客户端）：IMVS_LoadSolution 已先让服务端按同一文件建图（原厂 SM_LoadSolution 0x43e），
			// 客户端此时建的只是投影，不能再镜像一次，否则同一节点在服务端登记两次。
			if (!ServerSDKAPI.IsRemoteBusinessMode)
			{
				SevSolutionMirror.MirrorToRemote(Instance);
			}
			if (CSevObjectBase.GetIsSDKMode())
			{
				if (isSilentExecute)
				{
					ServerSDKManager.serverSDKManager.mSolutionManager.SilentExecute(1);
				}
				else
				{
					ServerSDKManager.serverSDKManager.mSolutionManager.SetServerReadyEvent();
				}
			}
		}
		catch (Exception ex)
		{
			throw SevExceptionTool.GetSevException(ex);
		}
	}

	/// <summary>
	/// CH: 保存方案 | EN: Save Solution
	/// </summary>
	/// <returns>CH: 文件路径 | EN:File Path</returns>
	public new static string Save()
	{
		return instance.BaseSave();
	}

	/// <summary>
	///  CH: 另存方案 | EN: Save as Solution
	/// </summary>
	/// <returns></returns>
	public new static string SaveAs(string path, string passWord = null)
	{
		return instance.BaseSaveAs(path, passWord);
	}

	/// <summary>
	/// CH:异步执行一次 | EN:Async Run once
	/// </summary>
	public override void Run()
	{
		IsGlobalRuning = true;
		LogHelper.Info("全局点击Run设置IsGlobalRuning为true");
		try
		{
			ServerSDKManager.serverSDKManager.mGlobalModuleManager.GlobalScriptStartRunOnce();
		}
		catch (Exception ex)
		{
			IsGlobalRuning = false;
			throw ex;
		}
		IsGlobalRuning = false;
		LogHelper.Info("全局点击Run设置IsGlobalRuning为false");
	}

	/// <summary>
	/// CH:开启全部模块结果回调 | EN: Enable all module result callback
	/// </summary>
	public void EnableModulesCallback()
	{
		TempSevSolution.Init();
		ServerSDKManager.serverSDKManager.mSolutionManager.SetReportModuleResult_V2(ImvsSdkDefine.IMVS_REPORT_RESULT_TYPE.REPORT_RESULT_TYPE_ALL);
	}

	/// <summary>
	/// CH:关闭全部模块结果回调 | EN: Unenbale all module result callback
	/// </summary>
	public void DisableModulesCallback()
	{
		TempSevSolution.Init();
		ServerSDKManager.serverSDKManager.mSolutionManager.SetReportModuleResult_V2(ImvsSdkDefine.IMVS_REPORT_RESULT_TYPE.REPORT_RESULT_TYPE_NONE);
		Instance.AllModules.Values?.ToList().ForEach((SevModule x) =>
		{
			x.isSetCallBack = 0;
		});
	}

	/// <summary>
	///  CH: 加载*.prc文件 | EN:Load *.prc File (内部使用)
	/// </summary>
	/// <param name="strPath">CH: 文件路径 | EN:File Path</param>
	/// <param name="strPassword">CH: 密码 | EN:Password</param>
	/// <returns></returns>
	[Obsolete("CH: 弃用,推荐(VmProcedure.Load(string strPath, string strPassword = \"\")) | EN: Obsolete,recommend(VmProcedure.Load(string strPath, string strPassword = \"\"))", false)]
	public static SevProcedure LoadProcedure(string strPath, string strPassword = null, object calibData = null)
	{
		return InternalImportProcedure(strPath, strPassword, isForceIgnoreGlobal: true, 0u, calibData);
	}

	ISevProcedure ISevSolution.LoadProcedure(string strPath, string strPassword, object calibData)
	{
		return InternalImportProcedure(strPath, strPassword, isForceIgnoreGlobal: true, 0u, calibData);
	}

	/// <summary>
	///  CH: 加载*.gro文件(独立Group) | EN:Load *.gro File(Independent Group)
	/// </summary>
	/// <param name="strPath">CH: 文件路径 | EN:File Path</param>
	/// <param name="strPassword">CH: 密码 | EN:Password</param>
	/// <returns></returns>  
	public static IMVSGroup LoadIndependentGroup(string strPath, string strPassword = null)
	{
		return internalImportIndependentGroup(strPath, strPassword);
	}

	/// <summary>
	///  CH: 加载*.gro文件 | EN:Load *.gro File
	/// </summary>
	/// <param name="moduleSet">CH: 父模块 | EN:Parent Module</param>
	/// <param name="strPath">CH: 文件路径 | EN:File Path</param>
	/// <param name="strPassword">CH: 密码 | EN:Password</param>
	/// <returns></returns>
	public static IMVSGroup LoadGroup(ISevModuleSet moduleSet, string strPath = null, string strPassword = null, bool isFromCopy = false)
	{
		return internalImportGroup(moduleSet, strPath, strPassword, 0u, isFromCopy);
	}

	/// <summary>
	///  CH: 导出*.sol文件 | EN:Save *.sol File
	/// </summary>
	/// <param name="strPath">CH: 文件路径 | EN:File Path</param>
	/// <param name="strPassword">CH: 密码 | EN:Password</param>
	/// <param name="initDir">CH: 文件夹路径 | EN:Folder Path</param>
	/// <returns>CH: 文件路径 | EN:File Path</returns>
	public override string ExportFile(string path = null, string passWord = null, bool isExportAs = false, string initDir = null)
	{
		InternalExport(path, passWord, bDisplayProgress: true, isExportAs, initDir);
		return Instance.ModuleFilePath;
	}

	/// <summary>
	/// 获取VM内部异常，用于规范抛出去的异常
	/// </summary>
	/// <returns></returns>
	public static SevCoreException GetSevException(Exception ex)
	{
		for (Exception current = ex; current != null; current = current.InnerException)
		{
			if (current is SevCoreException sevCoreException)
			{
				return sevCoreException;
			}
		}
		// 原实现找不到 SevCoreException 时返回 null，`throw null` 会变成 NullReferenceException，
		// 把真实异常（例如未实现的原生入口）掩盖成“空引用”。这里改为保留原始异常。
		return new SevCoreException(ex ?? new Exception("未知错误"));
	}

	/// <summary>
	/// 启动新建方案(内部使用)
	/// </summary>
	public static void StartNewInstance()
	{
		TempSevSolution.Init();
		Instance = new SevSolution();
		// 原厂路径：SyncAddOneProcess → 服务端建立首个流程并回填 id/显示名（默认编号「流程1」）。
		// 此前改用 CreateProcedure 在本地创建，绕过了服务端，流程没有服务端身份。
		ServerSDKManager.serverSDKManager.mProcessManager.SyncAddOneProcess(
			AppLocalizationService.GetLang("Lang_Process"));
	}

	/// <summary>
	/// (内部使用)
	/// </summary>
	public static bool GetSolutionTakeState()
	{
		TempSevSolution.Init();
		ImvsSdkDefine.IMVS_STATUS_TAKEOVER_INFO iMVS_STATUS_TAKEOVER_INFO = default;
		int nRet = 0;
		iMVS_STATUS_TAKEOVER_INFO = ServerSDKManager.serverSDKManager.mSevInterfaceManager.GetTakeoverStatus(ref nRet, isThrow: false).Value;
		while (true)
		{
			switch (nRet)
			{
			case -536870899:
				break;
			default:
				return false;
			case 0:
				switch (iMVS_STATUS_TAKEOVER_INFO.nTakeoverStatus)
				{
				case 1u:
				{
					ImvsSdkDefine.IMVS_PLATFORM_DETAILED_INFO iMVS_PLATFORM_DETAILED_INFO = default;
					iMVS_PLATFORM_DETAILED_INFO = ServerSDKManager.serverSDKManager.mSevInterfaceManager.GetPlatformDetailedInfo().Value;
					string solutionPath = SunEyeVision.Util.StringUtil.UTF8GetString(iMVS_PLATFORM_DETAILED_INFO.strSolutionPath);
					string solutionPassword = SunEyeVision.Util.StringUtil.UTF8GetString(iMVS_PLATFORM_DETAILED_INFO.strPassWord);
					instance.SolutionPath = solutionPath;
					instance.SolutionPassword = solutionPassword;
					OnTakeOverEnd?.Invoke(null, null);
					break;
				}
				}
				isTakeOver = iMVS_STATUS_TAKEOVER_INFO.nTakeoverStatus == 1;
				return isTakeOver;
			}
			iMVS_STATUS_TAKEOVER_INFO = ServerSDKManager.serverSDKManager.mSevInterfaceManager.GetTakeoverStatus(ref nRet, isThrow: false).Value;
			Thread.Sleep(200);
		}
	}

	/// <summary>
	/// 创建空方案(内部使用)
	/// </summary>
	public static void CreatSolInstance()
	{
		try
		{
			TempSevSolution.Init();
			ServerSDKManager.serverSDKManager.mSolutionManager.CloseSolution();
			Instance = new SevSolution();
			ServerSDKManager.serverSDKManager.mProcessManager.SyncAddOneProcess(AppLocalizationService.GetLang("Lang_Process"));
		}
		catch (SevCoreException ex)
		{
			string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
			text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
			LogHelper.Error("CreatSolInstance error: " + text);
		}
		catch (Exception ex2)
		{
			LogHelper.Error("CreatSolInstance error: \r\n" + ex2.StackTrace);
		}
	}

	/// <summary>
	/// 创建空方案For独立Group(内部使用)
	/// </summary>
	public static void CreatSolInstanceForIndependentGroup()
	{
		try
		{
			TempSevSolution.Init();
			Instance = new SevSolution();
		}
		catch (Exception ex)
		{
			throw GetSevException(ex);
		}
	}

	/// <summary>
	/// 释放所有资源，仅在退出程序前执行一次，避免在析构函数中调用
	/// </summary>
	public override void Dispose()
	{
		if (CSevObjectBase.GetIsSDKMode())
		{
			LogHelper.Info("DestoryThirdHandle.");
			bool isDisposeEnd = false;
			Task.Run(() =>
			{
				ServerSDKManager.serverSDKManager.mSevInterfaceManager.DestoryThirdHandle();
				isDisposeEnd = true;
			});
			SyncWaitor.Wait(ref isDisposeEnd);
		}
		else
		{
			base.Dispose();
			Dispose(isTakeOver: false);
			IsDispose = true;
			isTakeOver = false;
		}
		customModule = null;
	}

	/// <summary>
	/// Dispose(内部使用)
	/// </summary>
	/// <param name="isTakeOver"></param>
	public void Dispose(bool isTakeOver)
	{
		LogHelper.Info("DestoryHandle.");
		ServerSDKManager.serverSDKManager.mSevInterfaceManager.DestoryHandle(isTakeOver ? 1 : 0);
	}

	/// <summary>
	/// CH:设置默认打开方案 | EN: Set Default Open Solution
	/// <param name="solInfo">CH: 方案信息 | EN:Solution Info</param>
	/// </summary>
	public void SetAutoLoadSolution(ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO solInfo)
	{
		solInfo.strPassWord = SunEyeVision.Util.StringUtil.UTF8GetFixLenBytes(SolutionPassword, 32);
		solInfo.strSolutionPath = SunEyeVision.Util.StringUtil.UTF8GetFixLenBytes(SolutionPath, 780);
		ServerSDKManager.serverSDKManager.mSevInterfaceManager.SetAutoLoadSolution(solInfo);
	}

	/// <summary>
	/// CH:方案是否含有密码 | EN: Soution has password
	/// </summary>
	/// <param name="path">CH:方案路径 | EN:solution path</param>
	/// <returns> 有密码，返回true;无密码,返回false</returns>
	public bool HasPassword(string path)
	{
		try
		{
			uint nHasPwd = 0u;
			uint nValidFormat = 0u;
			ServerSDKManager.serverSDKManager.mSolutionManager.CheckSolution(path, ref nHasPwd, ref nValidFormat);
			if (1 == nHasPwd)
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			throw GetSevException(ex);
		}
	}

	/// <summary>
	/// CH:获取当前方案版本 |EN:Get solution version
	/// </summary>
	/// <returns> 方案版本号</returns>
	public string GetSolutionVersion(string strPath, string strPassWord)
	{
		try
		{
			TempSevSolution.Init();
			string text = ServerSDKManager.serverSDKManager.mSolutionManager.GetSolutionVersion(strPath, strPassWord);
			if ("V4.2.1" == text)
			{
				text = "V4.2.0";
			}
			return text;
		}
		catch (Exception ex)
		{
			throw GetSevException(ex);
		}
	}

	/// <summary>
	/// CH:关闭方案 |EN:Close solution
	/// </summary>
	public void CloseSolution()
	{
		TempSevSolution.Init();
		ServerSDKManager.serverSDKManager.mSolutionManager.CloseSolution();
	}

	/// <summary>
	/// CH:删除流程 |EN:Delete procedure
	/// </summary>
	/// <param name="strProcedureName">CH:流程名 |EN:procedure name</param>
	public void DeleteOneProcedure(string strProcedureName)
	{
		try
		{
			TempSevSolution.Init();
			if (strProcedureName == null || "" == strProcedureName)
			{
				SevCoreException ex = new SevCoreException(-536870911);
				throw ex;
			}
			SevProcedure sevProcedure = (SevProcedure)Instance[strProcedureName];
			if (sevProcedure == null)
			{
				SevCoreException ex2 = new SevCoreException(-536870122);
				throw ex2;
			}
			sevProcedure.Dispose();
		}
		catch (Exception ex3)
		{
			throw GetSevException(ex3);
		}
	}

	/// <summary>
	/// CH:判断方案是否修改|EN:Solution is modify
	/// </summary>
	/// <returns> 方案修改，返回true;方案未修改,返回false</returns>
	public bool IsSolModifyInfo()
	{
		return ServerSDKManager.serverSDKManager.mSolutionManager.IsSolModifyInfo();
	}

	/// <summary>
	/// CH:禁用一个流程 |EN:Disable procedure
	/// </summary>
	/// <param name="strProcessName">CH:流程名称|EN:Procedure name</param>
	public void DisableProcedure(string strProcessName)
	{
		TempSevSolution.Init();
		if (strProcessName == null || "" == strProcessName)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		SevProcedure sevProcedure = (SevProcedure)Instance[strProcessName];
		if (sevProcedure == null)
		{
			SevCoreException ex2 = new SevCoreException(-536870122);
			throw ex2;
		}
		sevProcedure.IsForbidden = true;
	}

	/// <summary>
	/// CH:启用一个流程 |EN:Enable procedure
	/// </summary>
	/// <param name="strProcessName">CH:流程名称|EN:Procedure name</param>
	public void EnableProcedure(string strProcessName)
	{
		try
		{
			TempSevSolution.Init();
			if (strProcessName == null || "" == strProcessName)
			{
				SevCoreException ex = new SevCoreException(-536870911);
				throw ex;
			}
			SevProcedure sevProcedure = (SevProcedure)Instance[strProcessName];
			if (sevProcedure == null)
			{
				SevCoreException ex2 = new SevCoreException(-536870122);
				throw ex2;
			}
			sevProcedure.IsForbidden = false;
		}
		catch (Exception ex3)
		{
			throw GetSevException(ex3);
		}
	}

	/// <summary>
	/// CH:流程是否禁用|EN:Procedure is disabled
	/// </summary>
	/// <param name="strProcessName">流程名称</param>
	/// <returns> 流程禁用，返回true;流程启用,返回false </returns>
	public bool IsProcedureDisable(string strProcessName)
	{
		try
		{
			TempSevSolution.Init();
			if (strProcessName == null || "" == strProcessName)
			{
				SevCoreException ex = new SevCoreException(-536870911);
				throw ex;
			}
			SevProcedure sevProcedure = (SevProcedure)Instance[strProcessName];
			if (sevProcedure == null)
			{
				SevCoreException ex2 = new SevCoreException(-536870122);
				throw ex2;
			}
			return !sevProcedure.IsForbidden;
		}
		catch (Exception ex3)
		{
			throw GetSevException(ex3);
		}
	}

	/// <summary>
	/// CH:获取当前方案中所有流程列表|EN:Get procedure list from solution
	/// </summary>
	/// <returns> 流程列表</returns>
	public ProcessInfoList GetAllProcedureList()
	{
		try
		{
			TempSevSolution.Init();
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST value = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllProcessList().Value;
			ProcessInfoList result = new ProcessInfoList
			{
				nNum = value.nNum,
				astProcessInfo = new ProcessInfo[1000]
			};
			for (int i = 0; i < value.nNum; i++)
			{
				result.astProcessInfo[i].nProcessID = value.astProcessInfo[i].nProcID;
				result.astProcessInfo[i].pProcessName = value.astProcessInfo[i].strProcName;
			}
			return result;
		}
		catch (Exception ex)
		{
			throw GetSevException(ex);
		}
	}

	/// <summary>
	/// CH:获取当前方案中所有流程对象|EN:Get procedure objects from solution
	/// </summary>
	/// <returns> 流程对象</returns>
	public void GetAllProcedureObjects(ref List<SevProcedure> procedures)
	{
		if (procedures == null)
		{
			procedures = new List<SevProcedure>();
		}
		try
		{
			TempSevSolution.Init();
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST value = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllProcessList().Value;
			procedures.Clear();
			for (int i = 0; i < value.nNum; i++)
			{
				string sub = Encoding.UTF8.GetString(value.astProcessInfo[i].strProcName).TrimEnd(default(char));
				SevProcedure item = (SevProcedure)this[sub];
				procedures.Add(item);
			}
		}
		catch (Exception ex)
		{
			throw GetSevException(ex);
		}
	}

	/// <summary>
	/// 获取模块全路径信息列表
	/// </summary>
	/// <returns></returns>
	public List<FullMoudleInfo> GetFullModuleList(string ID = null)
	{
		List<FullMoudleInfo> list = new List<FullMoudleInfo>();
		ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? allProcessList = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllProcessList();
		if (allProcessList.HasValue && allProcessList.HasValue)
		{
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? iMVS_PROCESS_INFO_LIST = allProcessList;
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST valueOrDefault = iMVS_PROCESS_INFO_LIST.GetValueOrDefault();
			if (iMVS_PROCESS_INFO_LIST.HasValue && valueOrDefault.nNum != 0)
			{
				if (!string.IsNullOrEmpty(ID))
				{
					ImvsSdkDefine.IMVS_PROCESS_INFO iMVS_PROCESS_INFO = valueOrDefault.astProcessInfo.FirstOrDefault((ImvsSdkDefine.IMVS_PROCESS_INFO x) => x.nProcID.ToString() == ID);
					GetInnerFullModuleList(list, iMVS_PROCESS_INFO.nProcID, 1u, iMVS_PROCESS_INFO.nProcID, SunEyeVision.Util.StringUtil.UTF8GetString(iMVS_PROCESS_INFO.strProcName));
					return list;
				}
				for (int num = 0; num < valueOrDefault.nNum; num++)
				{
					ImvsSdkDefine.IMVS_PROCESS_INFO iMVS_PROCESS_INFO2 = valueOrDefault.astProcessInfo[num];
					GetInnerFullModuleList(list, iMVS_PROCESS_INFO2.nProcID, 1u, iMVS_PROCESS_INFO2.nProcID, SunEyeVision.Util.StringUtil.UTF8GetString(iMVS_PROCESS_INFO2.strProcName));
				}
			}
		}
		return list;
	}

	private void GetInnerFullModuleList(List<FullMoudleInfo> resultMoudleInfo, uint nodeID, uint nObjectType, uint processID, string path = null)
	{
		ImvsSdkDefine.IMVS_NODE_TREE_INFO? firstLayerModuleTree = ServerSDKManager.serverSDKManager.mProcessManager.GetFirstLayerModuleTree(nodeID, nObjectType);
		if (!firstLayerModuleTree.HasValue || !firstLayerModuleTree.HasValue)
		{
			return;
		}
		ImvsSdkDefine.IMVS_NODE_TREE_INFO? iMVS_NODE_TREE_INFO = firstLayerModuleTree;
		ImvsSdkDefine.IMVS_NODE_TREE_INFO valueOrDefault = iMVS_NODE_TREE_INFO.GetValueOrDefault();
		if (!iMVS_NODE_TREE_INFO.HasValue)
		{
			return;
		}
		for (int i = 0; i < valueOrDefault.nChildNodeNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_INFO iMVS_MODULE_INFO = valueOrDefault.astChildNodeInfo[i];
			FullMoudleInfo item = default;
			string text = SunEyeVision.Util.StringUtil.UTF8GetString(iMVS_MODULE_INFO.strModuleName);
			item.ID = iMVS_MODULE_INFO.nNodeID;
			item.Name = SunEyeVision.Util.StringUtil.UTF8GetString(iMVS_MODULE_INFO.strDisplayName);
			item.ParentID = nodeID;
			item.ProcessID = processID;
			item.FullName = path;
			if (text == "IMVSGroup")
			{
				GetInnerFullModuleList(resultMoudleInfo, item.ID, 20u, processID, path + "." + item.Name);
			}
			resultMoudleInfo.Add(item);
		}
	}

	public ModuleInfoList GetAllModuleList()
	{
		try
		{
			TempSevSolution.Init();
			ImvsSdkDefine.IMVS_MODULE_INFO_LIST value = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllModuleList().Value;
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
			throw GetSevException(ex);
		}
	}

	/// <summary>
	/// CH:设置模块结果缓存配置|EN:Set module result chcahe num
	/// </summary>
	/// <param name="bBufferEnable">CH:缓存使能|EN:Cache enable</param>
	/// <param name="nBufferNum">CH:缓存结果数量|EN:Cache num</param>
	public void SetModuleResultBuffer(bool bBufferEnable, uint nBufferNum)
	{
		try
		{
			TempSevSolution.Init();
			ServerSDKManager.serverSDKManager.mSevInterfaceManager.SetModuleResultBuffer(bBufferEnable, nBufferNum);
		}
		catch (Exception ex)
		{
			throw GetSevException(ex);
		}
	}

	/// <summary>
	/// CH:获取模块结果缓存配置|EN:Get module result chcahe num
	/// </summary>
	/// <param name="bBufferEnable">CH:缓存使能|EN:Cache enable</param>
	/// <param name="nBufferNum">CH:缓存结果数量|EN:Cache num</param>
	public void GetModuleResultBuffer(ref bool bBufferEnable, ref uint nBufferNum)
	{
		try
		{
			TempSevSolution.Init();
			ServerSDKManager.serverSDKManager.mSevInterfaceManager.GetModuleResultBuffer(ref bBufferEnable, ref nBufferNum);
		}
		catch (Exception ex)
		{
			throw GetSevException(ex);
		}
	}

	/// <summary>
	/// CH:设置连续运行时间间隔|EN:Set continue run interval
	/// </summary>
	/// <param name="nMillSecond">CH:时间间隔|EN:Time interval</param>
	public void SetRunInterval(uint nMillSecond)
	{
		TempSevSolution.Init();
		ServerSDKManager.serverSDKManager.mSolutionManager.SetcontinousRunInterval(nMillSecond);
	}

	public uint GetModuleCount()
	{
		uint result = 0u;
		try
		{
			TempSevSolution.Init();
			result = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllModuleList().Value.nNum;
		}
		catch (SevCoreException ex)
		{
			string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
			text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
			LogHelper.Error("GetModuleCount error: " + text);
		}
		catch (Exception ex2)
		{
			LogHelper.Error("GetModuleCount error: " + ex2.Message);
			throw GetSevException(ex2);
		}
		return result;
	}

	/// <summary>
	/// CH:同步执行一次 | EN:Synchronize run once
	/// </summary>
	public void SyncRun()
	{
		IsGlobalRuning = true;
		try
		{
			TempSevSolution.Init();
			mbSolRunFlag = false;
			mnSolRunErrorde = 0;
			ServerSDKManager.serverSDKManager.mGlobalModuleManager.GlobalScriptStartRunOnce();
		}
		catch (Exception ex)
		{
			IsGlobalRuning = false;
			throw GetSevException(ex);
		}
		uint nShieldFlag = 0u;
		ServerSDKManager.serverSDKManager.mProcessManager.GetAllProcedureShieldState(ref nShieldFlag);
		if (1 == nShieldFlag)
		{
			SevCoreException ex2 = new SevCoreException(-536870115);
			throw ex2;
		}
		IsGlobalRuning = false;
		SyncWaitor.Wait(ref mbSolRunFlag);
		if (mnSolRunErrorde != 0)
		{
			throw new SevCoreException(mnSolRunErrorde);
		}
	}

	void ISevSolution.InvokeGlobalCameraModuleAddedOrDeleted(ISevModule module, int type, object arsg)
	{
		ModuInfo cameraInfo = new ModuInfo
		{
			nModuleID = module.ID,
			nProcessID = 0u,
			pDisplayName = SunEyeVision.Util.StringUtil.UTF8GetBytesPadZero(module.Name),
			pModuleName = SunEyeVision.Util.StringUtil.UTF8GetBytesPadZero(module.ModuleTypeName)
		};
		switch (type)
		{
		case 1:
			OnGlobalCameraModuleAddedEvent?.Invoke(module, cameraInfo);
			break;
		case 2:
			OnGlobalCameraModuleDeletedEvent?.Invoke(module, cameraInfo);
			break;
		case 3:
			OnGlobalCameraModuleRenamedEvent?.Invoke(module, arsg as NameChangedEventArgs);
			break;
		}
	}

	/// <summary>
	/// 导入方案
	/// </summary>
	[Obsolete("CH: 弃用,推荐(Load(string path, string password = null)) | EN: Obsolete,recommend(Load(string path, string password = null))", false)]


	public static void Import(string path, string password)
	{
		TempSevSolution.Init();
		bool isReportSilent = !(Ioc.Get<IUnRedoService>()?.IsInUnRedo() ?? false);
		try
		{
			// 原厂 SyncLoadSolution（发命令后 SyncWaitor 自旋等上报）只适用于无 UI 的 SDK 场景。
			// 宿主里有 UI：自旋的线程等不到「必须由 UI 线程处理」的上报，会与 UI 线程互等（窗口未响应）。
			// 因此宿主走非阻塞 LoadSolution，加载收尾由上报（19/1/769/20 或进程内后端上报）驱动。
			if (CSevObjectBase.GetIsSDKMode())
			{
				ServerSDKManager.serverSDKManager.mSolutionManager.SyncLoadSolution(path, password ?? "", isReportSilent);
			}
			else
			{
				ServerSDKManager.serverSDKManager.mSolutionManager.LoadSolution(path, password ?? "");
			}
		}
		catch (SevCoreException ex)
		{
			if (ex.errorCode != 0 && ex.errorCode != -536870093)
			{
				throw ex;
			}
			if (CSevObjectBase.GetIsSDKMode())
			{
				throw ex;
			}
		}
		catch (Exception ex2)
		{
			throw ex2;
		}
	}



	[Obsolete("CH: 弃用,推荐(Load(string path, string password = null))| EN: Obsolete,recommend(Load(string path, string password = null))", false)]
	public static void Import(string path)
	{
		TempSevSolution.Init();
		CheckSol(path, null);
		Import(path, null);
	}

	/// <summary>
	/// 保存方案
	/// </summary>
	[Obsolete("CH: 弃用,推荐(SaveAs(string path, string password = null)) | EN: Obsolete,recommend(SaveAs(string path, string password = null))", false)]
	public static bool Export(string path = null, string password = null, bool bDisplayProgress = true, bool isExportAs = false, string initDir = null)
	{
		try
		{
			bool flag = InternalExport(path, password, bDisplayProgress, isExportAs, initDir);
			if (flag)
			{
				ClearModified();
			}
			return flag;
		}
		catch (SevCoreException ex)
		{
			Instance._isSaving = false;
			LogHelper.Debug($"Export_isSaving_{Instance._isSaving}");
			Instance.SolutionPath = string.Empty;
			string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
			text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
			if (bDisplayProgress)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_SolSaveFail"), text, MessageIcons.Error);
			}
			LogHelper.Error("Export error:" + text);
			return false;
		}
		catch (Exception ex2)
		{
			Instance._isSaving = false;
			LogHelper.Debug($"Export_isSaving_{Instance._isSaving}");
			Instance.SolutionPath = string.Empty;
			if (bDisplayProgress)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_SolSaveFail"), ex2.Message, MessageIcons.Error);
			}
			LogHelper.Error("Export error:" + ex2.Message);
			return false;
		}
	}

	/// <summary>
	/// 导入流程
	/// </summary>   
	[Obsolete("CH: 弃用,推荐(VmProcedure.Load(string strPath, string strPassword = \"\")) | EN: Obsolete,recommend(VmProcedure.Load(string strPath, string strPassword = \"\"))", false)]
	public static object ImportProFile(string strPath, string strPassword = null, bool isForceIgnoreGlobal = true, uint nIdAllocateWay = 0u)
	{
		return InternalImportProcedure(strPath, strPassword, isForceIgnoreGlobal, nIdAllocateWay);
	}

	/// <summary>
	/// CH: 应调用本类ImportProcedure方法 | EN:Should Use ImportProcedure Method Replace in this Class 
	/// </summary>
	/// <param name="strPath"></param>
	/// <param name="isForceIgnoreGlobal">默认忽略全局变量</param>
	/// <param name="nIdAllocateWay"></param>
	/// <param name="isFromCalib">是否来源于copy</param>
	/// <param name="isFromCalibration">是否来源于一键标定</param>
	/// <param name="calibData">一键标定引导数据</param>
	/// <returns></returns>
	[Obsolete("CH: 弃用,推荐(VmProcedure.Load(string strPath, string strPassword = \"\")) | EN: Obsolete,recommend(VmProcedure.Load(string strPath, string strPassword = \"\"))", false)]
	public static object ImportProFile(ref string strPath, string strPassword = null, bool isForceIgnoreGlobal = true, uint nIdAllocateWay = 0u, bool isFromCopy = false, bool isFromCalibration = false, object calibData = null)
	{
		TempSevSolution.Init();
		if (!mbImportProcedureEndFlag)
		{
			return null;
		}
		bool flag = IsIgnoreGlobalModule & isForceIgnoreGlobal;
		bool flag2 = (string.IsNullOrEmpty(strPath) ? true : false);
		bool flag3 = false;
		if (flag2)
		{
			string initPath = ConfigurationHelper.INIGetStringValue("OpenProcess");
			strPath = ServerSDKManager.serverSDKManager.mCollectionManager.OpenImportDialog("Lang_ProcessFile", "|*." + AppFileExtension.Process, initPath);
			if (File.Exists(strPath))
			{
				ConfigurationHelper.INISetStringValue("OpenProcess", Path.GetDirectoryName(strPath));
			}
		}
		if (strPath != null)
		{
			if (flag2)
			{
				Ioc.Get<IUnRedoService>()?.Register(new RootOperation(), AppLocalizationService.GetLang("Lang_ImportProcess") ?? "");
			}
			try
			{
				LogHelper.Info("Import procedure path: " + strPath);
				if (!flag2 & isFromCopy)
				{
					SyncWaitor.Wait(ref mbExportProcedureEndFlag);
				}
				bool flag4 = false;
				if (!string.IsNullOrEmpty(strPath))
				{
					string lang = AppLocalizationService.GetLang("Lang_version");
					string prcVersion = ServerSDKManager.serverSDKManager.mProcessManager.GetPrcVersion(strPath, string.Empty);
					flag3 = true;
					if (string.Compare(prcVersion, "V4.0.0") < 0)
					{
						SevMessageBox.Show(AppLocalizationService.GetLang("Lang_SolVersion_OutOfDate") + "\r\n" + AppLocalizationService.GetLang("版本信息") + prcVersion, MessageIcons.Error);
						return null;
					}
					if (string.Compare(prcVersion, lang) < 0)
					{
						string compatibleToolPath = PlatformIdentity.GetOwnPath(PlatformIdentity.CompatibleToolExecutableName);
						if (!File.Exists(compatibleToolPath) || !File.Exists(compatibleToolPath + ".config"))
						{
							SevMessageBox.Show(PlatformIdentity.CompatibleToolExecutableName + AppLocalizationService.GetLang("Lang_FileNotEixt"), MessageIcons.Ok, MessageButtons.NoButton, 3000u);
							return null;
						}
						mbUpgradeProcedureEndFlag = false;
						OnProcedureUpgradeBeginCallBack?.Invoke(SolObj, new ObjectEventArgs
						{
							Param = (AppLocalizationService.GetLang("procedure_upgrade") ?? "")
						});
						string text = Path.GetDirectoryName(strPath) + "\\" + Path.GetFileNameWithoutExtension(strPath) + "_";
						int? num = null;
						string text2;
						do
						{
							text2 = text + lang + ((!num.HasValue) ? "" : $"_{num}") + Path.GetExtension(strPath);
							num = (num ?? 0) + 1;
						}
						while (File.Exists(text2));
						// 只终止本产品安装目录内的兼容工具进程；同名的原厂 CompatibleTool 进程不终止。
						PlatformIdentity.KillOwnProcesses(PlatformIdentity.CompatibleToolProcessName, 10000);
						string text3 = text2;
						Process process = new Process();
						process.StartInfo.FileName = compatibleToolPath;
						process.StartInfo.WorkingDirectory = AppDomain.CurrentDomain.SetupInformation.ApplicationBase;
						process.StartInfo.Arguments = "VMProcedure;\"" + strPath + "\";;\"" + text2 + "\";" + lang;
						process.StartInfo.UseShellExecute = false;
						process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
						process.StartInfo.CreateNoWindow = true;
						process.StartInfo.RedirectStandardOutput = true;
						process.StartInfo.RedirectStandardError = true;
						process.Start();
						process.WaitForExit();
						string strMsg = process.StandardOutput.ReadToEnd();
						OnProcedureUpgradeEndCallBack?.Invoke(SolObj, null);
						if (!File.Exists(text3))
						{
							flag4 = false;
							SevMessageBox.Show(AppLocalizationService.GetLang("procedure_upgrade_fail") ?? "", strMsg, MessageIcons.Error);
							return null;
						}
						strPath = text3;
						flag4 = true;
					}
				}
				// 先置等待标志再发起导入：本产品导入在进程内同步完成并立刻回调，
				// 若在调用之后才清零，会把刚置上的完成标志冲掉，导致 Wait 永远等不到。
				mbImportProcedureEndFlag = false;
				ServerSDKManager.serverSDKManager.mCollectionManager.ImportProcess(strPath, "", isFromCopy ? 2u : (flag ? 1u : 0u), nIdAllocateWay);
				if (calibData != null)
				{
					instance.importCalibData = calibData;
				}
				SyncWaitor.Wait(ref mbImportProcedureEndFlag);
				if (flag4)
				{
					SevMessageBox.Show(AppLocalizationService.GetLang("procedure_upgraded") + "\r\n" + Path.GetFileName(strPath), MessageIcons.Ok);
				}
				if (instance.importedProcedure != null)
				{
					SevProcedure sevProcedure = instance.importedProcedure;
					if (sevProcedure != null)
					{
						if (!isFromCalibration)
						{
							IUnRedoService unRedoService = Ioc.Get<IUnRedoService>();
							if (unRedoService != null && unRedoService.IsNeedExport())
							{
								try
								{
									string displayName = AppLocalizationService.GetLang("增加") + ":" + sevProcedure.FullName;
									Ioc.Get<IUnRedoService>()?.Register(new ProcessUnRedoOperation(Import_Process, Delete_Process, new UnRedo_ProcessData
									{
										Path = null,
										FullName = sevProcedure.FullName,
										Point = null,
										Calib = null
									}), displayName);
									Ioc.Get<IUnRedoService>()?.ModifyDisplayInfo(strPath);
								}
								finally
								{
									Ioc.Get<IUnRedoService>()?.GetExportMessage("");
								}
							}
						}
						LogHelper.Info("Add module:" + sevProcedure.Name);
					}
					instance.importedProcedure = null;
					sevProcedure.ModuleFilePath = strPath;
					sevProcedure.ModuleFilePassword = strPassword;
					return sevProcedure;
				}
			}
			catch (SevCoreException ex)
			{
				string text4 = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
				text4 = text4 + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
				if (flag2 || ex.errorCode == -536869094 || ex.errorCode == -536870396 || !flag3)
				{
					SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ImportProcessFail"), text4, MessageIcons.Error);
				}
				LogHelper.Error("Import procedure error:" + strPath);
			}
			catch (Exception ex2)
			{
				LogHelper.Error("Import procedure error:" + ex2.Message + "\r\n" + ex2.StackTrace);
				return null;
			}
		}
		else
		{
			LogHelper.Error("Import procedure path is empty.");
			Ioc.Get<IUnRedoService>()?.RemoveEmptyOperation();
		}
		return null;
	}

	/// <summary>
	/// Group导入
	/// </summary>
	/// <param name="moduleSet"></param>
	/// <param name="strPath"></param>
	/// <param name="strPassword"></param>
	/// <param name="nIdAllocateWay"></param>
	/// <returns></returns>
	[Obsolete("CH: 弃用,推荐(LoadGroup(IVmModuleSet moduleSet, string strPath = null, string strPassword = null, bool isFromCopy = false)) | EN: Obsolete,recommend(ImportGroup(IVmModuleSet moduleSet, string strPath = null, string strPassword = null, bool isFromCopy = false))", false)]
	public static ISevGroup ImportFile(ISevModuleSet moduleSet, string strPath = null, string strPassword = null, uint nIdAllocateWay = 0u)
	{
		return internalImportGroup(moduleSet, strPath, strPassword, nIdAllocateWay);
	}

	/// <summary>
	/// 停止上报所有模块结果
	/// </summary>
	[Obsolete("CH: 弃用,推荐(DisableModulesCallback()) | EN: Obsolete,recommend(DisableModulesCallback())", false)]
	public void StopReportModuleResults()
	{
		TempSevSolution.Init();
		ServerSDKManager.serverSDKManager.mSolutionManager.SetNoneReportModuleResult();
	}

	/// <summary>
	/// 上报所有模块结果
	/// </summary>
	[Obsolete("CH: 弃用,推荐(EnableModulesCallback()) | EN: Obsolete,recommend(EnableModulesCallback())", false)]
	public void ReportAllModuleResults()
	{
		TempSevSolution.Init();
		ServerSDKManager.serverSDKManager.mSolutionManager.SetAllReportModuleResult();
	}

	/// <summary>
	/// 上报指定模块结果
	/// </summary>
	[Obsolete("CH: 弃用,推荐(XXmodule.EnableResultCallback()) | EN: Obsolete,recommend(XXmodule.EnableResultCallback())", false)]
	public void ReportModuleResults(List<uint> moduleIds)
	{
		try
		{
			TempSevSolution.Init();
			ImvsSdkDefine.IMVS_REPORT_MODULE_RES_INFO_LIST reportModuleResult = new ImvsSdkDefine.IMVS_REPORT_MODULE_RES_INFO_LIST
			{
				nNum = moduleIds.Count,
				anReportModuIds = new uint[2064]
			};
			for (int i = 0; i < moduleIds.Count; i++)
			{
				reportModuleResult.anReportModuIds[i] = moduleIds[i];
			}
			ServerSDKManager.serverSDKManager.mSolutionManager.SetReportModuleResult(reportModuleResult);
		}
		catch (Exception ex)
		{
			throw GetSevException(ex);
		}
	}

	/// <summary>
	/// 按工具类型全名建模块（服务端动作）。原厂按 <c>Module(sp)</c> 目录名加载模块 DLL，
	/// 本产品工具以程序集类型标识（与 ToolBoxItemData 创建节点同一条路径），故需类型全名。
	/// </summary>
	public SevModule CreateModuleByType(uint parentId, string typeFullName, ImvsSdkDefine.IMVS_MODULE_INFO info)
	{
		if (string.IsNullOrWhiteSpace(typeFullName))
		{
			return null;
		}
		SevModuleSet parent;
		if (parentId == 0u)
		{
			parent = this;
		}
		else if (AllModules.TryGetValue(parentId, out SevModule existing) && existing is SevModuleSet set)
		{
			parent = set;
		}
		else
		{
			return null;
		}
		info.nProcessID = parent.ID;
		// 工具程序集不在 Librarys.Config 的类型表里（该表只列框架程序集），
		// 按“程序集全名 + 类型全名”从基准目录直接加载；找不到就返回 null，不做静默回退。
		Type type = ResolveType(typeFullName);
		if (type == null)
		{
			// 模块包没被加载过（例如按类型全名直接建模块，未走 CreateModuleToolRe）。
			// 按原厂发布契约用模块名（= 目录名）加载 <模块名>Cs.dll，再解析一次。
			string moduleName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(info.strModuleName);
			if (!string.IsNullOrEmpty(moduleName))
			{
				LoadModuleDLL(moduleName);
				type = ResolveType(typeFullName);
			}
		}
		if (type == null)
		{
			throw new TypeLoadException("找不到工具类型：" + typeFullName);
		}
		// 工具模块按原厂契约是单参构造 (object proInfo)；此处仍先试 2 参再退回 1 参，
		// 兼容尚未改成单参的旧工具包，不静默降级成基类空壳。
		object instance;
		try
		{
			instance = Activator.CreateInstance(type, new object[] { info, null });
		}
		catch (MissingMethodException)
		{
			instance = Activator.CreateInstance(type, new object[] { info });
		}
		if (instance is not SevModule module)
		{
			return null;
		}
		module.PreAddModuleTo(parent);
		((IChildren)parent).Children.Add(module);
		InitPorts(module);
		return module;
	}

	/// <summary>
	/// 解析工具类型：先查已加载程序集，再按类型全名推断程序集名从基准目录加载。
	/// 只做“按名加载”，不做任何隐式替换。
	/// </summary>
	private static Type ResolveType(string typeFullName)
	{
		foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
		{
			Type found = assembly.GetType(typeFullName, throwOnError: false);
			if (found != null)
			{
				return found;
			}
		}
		int index = typeFullName.LastIndexOf('.');
		if (index <= 0)
		{
			return null;
		}
		string assemblyName = typeFullName.Substring(0, index);
		string path = Path.Combine(AppContext.BaseDirectory, assemblyName + ".dll");
		if (!File.Exists(path))
		{
			return null;
		}
		return Assembly.LoadFrom(path).GetType(typeFullName, throwOnError: false);
	}

	/// <summary>
	/// 建模块后补端口：端口由平台按模块声明的 Categorys/Input|Output 应答
	/// （SevModule.cs:3415-3500 的 InitInputDynamicIO/InitOutputDynamicIO）。
	/// 原厂服务端建模块时即完成这一步，本产品建模块走的工厂链没有触发，这里显式补。
	/// </summary>
	private static void InitPorts(SevModule module)
	{
		if (module == null)
		{
			return;
		}
		module.InitInputDynamicIO();
		module.InitOutputDynamicIO();
	}

	/// <summary>
	/// 按导出容器导入模块（服务端动作，对应原厂 ImportMultiModuleData）。
	/// <paramref name="parentId"/> 为 0 时作为新流程挂到方案根；否则挂到该流程/组下。
	/// 节点 ID 全部重新分配，避免与现有对象图冲突。
	/// </summary>
	public bool ImportModules(uint parentId, byte[] payload, out uint importedId, out string importedName)
	{
		importedId = 0u;
		importedName = null;
		SevModule parent = null;
		if (parentId != 0u && (parent = GetModule(parentId)) == null)
		{
			return false;
		}
		if (!SevSolutionFileStore.ImportInto(parent, payload, out SevModule imported) || imported == null)
		{
			return false;
		}
		importedId = imported.ID;
		importedName = imported.Name;
		return true;
	}

	/// <summary>删除模块（服务端动作）：先从父集合摘除，再从对象图索引移除并释放。</summary>
	public bool DeleteModule(uint id)
	{
		// 原厂删除走服务端：先由引擎侧移除模块与其连接，客户端投影随后同步摘除。
		SevEngineWorld.Instance.Remove(id);
		if (!AllModules.TryGetValue(id, out SevModule module) || module == null)
		{
			// 原厂 CTopoDataMgr::DeleteModule（.testdata/rea/moduleframe-pseudocode/
			// 03024_18010ad10:61-69）对不存在的模块记一条
			// "Delete module failed, not found, id=%d" 日志，随后仍返回 0：删除是幂等的。
			SunEyeVision.Log.LogHelper.Error($"删除模块失败：模块不存在 id={id}");
			return true;
		}
		// 先递归删除子节点：删流程/组时子模块若留在索引里会变成取不到父节点的幽灵节点。
		if (module is SevModuleSet set)
		{
			uint[] childIds = new uint[set.Modules.Count];
			for (int i = 0; i < set.Modules.Count; i++)
			{
				childIds[i] = set.Modules[i].ID;
			}
			foreach (uint childId in childIds)
			{
				DeleteModule(childId);
			}
		}
		if (module.Parent is IChildren owner)
		{
			owner.Children.Remove(module);
		}
		AllModules.TryRemove(id, out SevModule _);
		// 节点已从图里摘除；释放本身失败不能回滚删除（否则索引与集合不一致），
		// 但要记日志暴露问题，不静默吞掉。
		try
		{
			module.Dispose();
		}
		catch (Exception ex)
		{
			SunEyeVision.Log.LogHelper.Error("模块释放失败（节点已从对象图移除）：" + module.Name + " " + ex.Message);
		}
		MarkModified();
		return true;
	}

	/// <summary>流程是否正在执行（删流程前判忙碌，对齐原厂 <c>0xE0000300</c>）。</summary>
	public static bool IsProcedureRunning(uint processId)
	{
		return SevExecutionEngine.IsProcedureRunning(processId);
	}

	/// <summary>按 ID 取模块（服务端命令按 moduleId 定位节点）。</summary>
	public SevModule GetModule(uint id)
	{
		// 原厂服务端对象图包含方案根对象（VmSolution.ID = GLOBAL_ID = 70000），
		// 模块粘贴/添加后 VmModule.cs:2908/3815 会往根对象写 IsReady。
		// 我方根对象没有进 AllModules，导致 SetMultiModuUiParam 按 70000 查不到而报对象不存在。
		if (id == GLOBAL_ID)
		{
			return Instance;
		}
		return AllModules.TryGetValue(id, out SevModule module) ? module : null;
	}

	/// <summary>
	/// 在指定流程/组下建模块（服务端动作：原厂由引擎按 <c>IMVS_MODULE_INFO</c> 在父节点下创建并分配 ID）。
	/// 供进程外服务宿主使用；客户端界面仍走各自的内部工厂链。
	/// <paramref name="parentId"/> 为 0 时挂到方案根。
	/// </summary>
	public SevModule CreateModule(uint parentId, ImvsSdkDefine.IMVS_MODULE_INFO info)
	{
		if (info.strDisplayName == null)
		{
			info.strDisplayName = new byte[256];
		}
		if (info.strModuleName == null)
		{
			info.strModuleName = new byte[64];
		}
		if (info.strModuleGUID == null)
		{
			info.strModuleGUID = new byte[256];
		}
		if (info.nReserved == null)
		{
			info.nReserved = new uint[4];
		}
		SevModuleSet parent;
		if (parentId == 0u)
		{
			parent = this;
		}
		else if (AllModules.TryGetValue(parentId, out SevModule module) && module is SevModuleSet set)
		{
			parent = set;
		}
		else
		{
			return null;
		}
		info.nProcessID = parent.ID;
		// 组必须由 IMVSGroup 承载（原厂 Group 是 SevModuleSet 派生，可容纳子模块）；
		// 走普通工厂只会得到不可展开的普通节点，之后按组 ID 建子模块必然失败。
		SevModule created = info.nModuleType == 20u
			? new IMVSGroup(info)
			: parent.AddModuleByInfo(info);
		if (created != null && info.nModuleType == 20u)
		{
			created.PreAddModuleTo(parent);
		}
		// IMVSGroup 走 Init(ModelBase,uint,string) 重载，那条路径不登记 AllModules
		// （原厂服务端创建时就已登记）。不补这一步，后续按组 ID 建子模块/写参数全部落空。
		if (created != null)
		{
			AllModules.AddOrUpdate(created.ID, created, (uint _, SevModule _) => created);
		}
		InitPorts(created);
		return created;
	}

	/// <summary>
	/// 创建流程（内部使用）
	/// </summary>
	[Obsolete("CH: 弃用 | EN: Obsolet", false)]
	public SevProcedure CreateProcedure(ImvsSdkDefine.IMVS_PROCESS_INFO info, object calibData = null)
	{
		if (Enumerable.Count(Instance.Modules, (SevModule p) => p.ID == info.nProcID) == 0)
		{
			Ioc.Get<IUnRedoService>()?.SetIsLaziLoading(isLaziLoading: true);
			SevProcedure result = ChangToProcess(info, calibData);
			Ioc.Get<IUnRedoService>()?.SetIsLaziLoading(isLaziLoading: false);
			return result;
		}
		return null;
	}

	/// <summary>
	/// 获取VM内部异常，用于规范抛出去的异常
	/// </summary>
	/// <returns></returns>
	[Obsolete("CH: 弃用,推荐(GetVmException(Exception ex)) | EN: Obsolete,recommend(GetVmException(Exception ex))", false)]
	public static SevCoreException GetSevException1(Exception ex)
	{
		SevCoreException result = null;
		while (ex != null)
		{
			if (ex is SevCoreException)
			{
				result = (SevCoreException)ex;
				break;
			}
			ex = ex.InnerException;
		}
		return result;
	}

	/// <summary>
	/// 载入独立Group
	/// </summary>
	/// <param name="strPath"></param>
	/// <param name="strPassword"></param>
	/// <returns></returns>
	[Obsolete("CH: 弃用,推荐(LoadIndependentGroup(string strPath, string strPassword = null)) | EN: Obsolete,recommend(LoadIndependentGroup(string strPath, string strPassword = null))", false)]
	public static IMVSGroup ImportIndependentGroup(string strPath, string strPassword = null)
	{
		return internalImportIndependentGroup(strPath, strPassword);
	}

	/// <summary>
	/// 静默执行，在OnExecuteAfterLoad中需要调用，否则出错
	/// </summary>
	public void SilentExecute(int bIfAllModu = 0)
	{
		LogHelper.Info("sileentExecute ------begin");
		OnExecuteAfterLoadStart?.Invoke(instance, null);
		LogHelper.Info("OnExecuteAfterLoadStart ------end");
		IsOnExecuteAfterLoad = true;
		try
		{
			LogHelper.Info("ServerSDKManager.serverSDKManager.mSolutionManager.SilentExecute ------beigin");
			ServerSDKManager.serverSDKManager.mSolutionManager.SilentExecute(bIfAllModu);
			LogHelper.Info("ServerSDKManager.serverSDKManager.mSolutionManager.SilentExecute ------end");
		}
		catch (SevCoreException sevException)
		{
			LogHelper.Error("(SevSolution.SilentExecute)");
			ShowMessage.ShowSevExceptionMessage(sevException, 3000u);
		}
		catch (Exception ex)
		{
			LogHelper.Error("(SevSolution.SilentExecute)" + ex.Message);
			SevMessageBox.Show(ex.Message, MessageIcons.Error);
		}
		IsOnExecuteAfterLoad = false;
		LogHelper.Info("OnExecuteAfterLoadFinally ------beigin");
		OnExecuteAfterLoadFinally?.Invoke(instance, null);
		LogHelper.Info("OnExecuteAfterLoadFinally ------end");
	}

	internal static void MSolutionManager_OnExecuteAfterLoad(ImvsSdkDefine.IMVS_EXECUTE_STATE_AFTER_LOAD_INFO stExecuteState)
	{
		OnExecuteAfterLoad?.Invoke(null, new ObjectEventArgs
		{
			Param = (stExecuteState.nStatus == 0)
		});
	}

	internal static void MSolutionManager_OnDongleCallBack(ImvsSdkDefine.IMVS_DONGLE_INFO moduleInfo)
	{
		OnDongleEvent?.Invoke(moduleInfo);
		CameraNum = moduleInfo.nCameraNum;
		RemainTime = moduleInfo.nRemainTime;
		switch (moduleInfo.nDongleStatus)
		{
		case 0:
		{
			DogState = DogStateEnum.NORMAL;
			string text = SunEyeVision.Util.StringUtil.UTF8GetString(moduleInfo.strDongleType);
			UIVersionControlManagerCS.DongleSeriesEnum nDongleSeries = (UIVersionControlManagerCS.DongleSeriesEnum)moduleInfo.nDongleSeries;
			// 原件由服务端推送加密狗状态，界面据此判断 PRO 能力：
			// 运行界面设计器 SubRoot.cs:270 用 IsDongleLowerThanConfig(ProLevel) 决定是否隐藏
			// 「SubRootTemplateType / SplitEditor」属性并禁用 ShowSplitterTipsExtension（「分页布局区域」提示）。
			// 本方默认的 DefaultVersionControlManager.GetSeries() 恒返回 MaxLevel，会把真实等级盖掉，
			// 因此这里把推送等级记为当前等级，并改用返回该等级的 SevVersionControlManager。
			UIVersionControlManagerCS.curDongleSeries = nDongleSeries;
			UIVersionControlManagerCS.VersionControlManager = new SevVersionControlManager(ServerSDKManager.serverSDKManager.mSolutionManager);
			// 界面层（FrontendUI.Design 的 SubRoot/CustomTitleBar、ComprehensiveConfigManager）读的是
			// SunEyeVision.UIVersionControlManager 程序集里那份同名类型，这里同步写入推送等级。
			SunEyeVision.UIVersionControlManager.UIVersionControlManagerCS.curDongleSeries =
				(SunEyeVision.UIVersionControlManager.UIVersionControlManagerCS.DongleSeriesEnum)(int)nDongleSeries;
			StrDogState = text + "(" + nDongleSeries.ToString() + ")";
			StrDongleSerialNo = SunEyeVision.Util.StringUtil.UTF8GetString(moduleInfo.strDongleSerialNo) ?? "";
			SoftLanguage = moduleInfo.nSoftLanguage;
			break;
		}
		case -536869120:
		case -536869116:
		case -536869115:
		case -536869114:
		case -536869093:
			DogState = DogStateEnum.UNDETECTED;
			break;
		case -536869119:
		case -536869118:
		case -536869117:
		case -536869113:
			DogState = DogStateEnum.OVERDUE;
			break;
		}
	}

	internal static void MSolutionManager_OnProxyCrashNotice(ImvsSdkDefine.IMVS_PROXY_CRASH_SP_INFO proxyCrashInfo)
	{
		LogHelper.Error("底层代理崩溃回调通知");
		if (proxyCrashInfo.nHasSolStatu == 0)
		{
			instance.GloalScriptContinusRunEnable = false;
			instance.Modules.OfType<SevProcedure>().ToList().ForEach((SevProcedure x) =>
			{
				x.UpdateContinusRunStatus(isRun: false);
			});
			instance.AllModules.Clear();
		}
		OnProxyCrashNoticeCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = proxyCrashInfo.nHasSolStatu
		});
		OnProxyCrashEvent?.Invoke(proxyCrashInfo);
	}

	internal static void MSolutionManager_OnServerStatusCallBack(ImvsSdkDefine.IMVS_SERVER_INFO serverInfo)
	{
		OnServerStatusCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = serverInfo.nServerStatus
		});
		OnServerStatusEvent?.Invoke(serverInfo);
	}

	internal static void MSolutionManager_OnResourceUsagePushCallBack(ImvsSdkDefine.IMVS_RESOURCE_USAGE_INFO resourceInfo)
	{
		MemeryUsed = resourceInfo.nMemUsage;
		CPUUsed = resourceInfo.nCPUUsage;
		NetUsed = resourceInfo.nNetWorkUsage;
	}

	/// <summary>
	///             保存方案开始
	/// </summary>
	internal static void MSolutionManager_OnSolutionSaveBeginCallBack(ImvsSdkDefine.IMVS_SOLUTION_SAVE_BEGEIN_INFO solutionSaveBeginInfo)
	{
		if (Instance.isDisplayProgress)
		{
			OnSolutionSaveBeginCallBack?.Invoke(SolObj, new ObjectEventArgs
			{
				Param = "方案保存中"
			});
		}
	}

	/// <summary>
	/// 保存方案结束
	/// </summary>
	internal static void MSolutionManager_OnSolutionSaveEndCallBack(ImvsSdkDefine.IMVS_SOLUTION_SAVE_END_INFO solutionSaveEndInfo)
	{
		if (Instance.isDisplayProgress)
		{
			EndEventArgs e = new EndEventArgs();
			e.ClientType = solutionSaveEndInfo.nClientType;
			e.ErrorCode = (int)solutionSaveEndInfo.nStatus;
			if (solutionSaveEndInfo.nStatus != 0)
			{
				e.BoxTitle = AppLocalizationService.GetLang("Lang_SolSaveFail");
			}
			OnSolutionSaveEndCallBack?.Invoke(SolObj, e);
		}
		Instance._isSaving = false;
		LogHelper.Debug($"MSolutionManager_OnSolutionSaveEndCallBack_{Instance._isSaving}");
	}

	/// <summary>
	/// 保存方案进度
	/// </summary>
	internal static void MSolutionManager_OnSolutionSaveProgressCallBack(ImvsSdkDefine.IMVS_SOLUTION_SAVE_PROCESS_INFO solutionSaveProcessInfo)
	{
		if (Instance.isDisplayProgress)
		{
			OnSolutionSaveProgressCallBack?.Invoke(SolObj, new ObjectEventArgs
			{
				Param = solutionSaveProcessInfo.nProcess
			});
		}
	}

	/// <summary>
	/// 加载方案进度
	/// </summary>
	internal static void MSolutionManager_OnSolutionLoadProgressCallBack(ImvsSdkDefine.IMVS_SOLUTION_LOAD_PROCESS_INFO solutionLoadProcessInfo)
	{
		OnSolutionLoadProgressCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = solutionLoadProcessInfo.nProcess
		});
		OnSolutionLoadProgressEvent?.Invoke(solutionLoadProcessInfo);
	}

	/// <summary>
	/// 方案加载开始
	/// </summary>
	/// <summary>
	/// 本次加载是否由文件还原直接建好客户端对象图（单进程形态）。加载结束时据此决定是否失效缓存。
	/// </summary>
	internal static bool GraphRestoredFromFile { get; set; }

	internal static void MSolutionManager_OnSolutionLoadBeginCallBack(ImvsSdkDefine.IMVS_SOLUTION_LOAD_BEGEIN_INFO solutionLoadBeginInfo)
	{
		isLoading = true;
		// 方案切换前先失效模块缓存：否则界面在服务端加载完成前访问 Modules 会把「旧图/空图」
		// 缓存住（modules_IsLoaded=true），加载完成后不再重新拉，画布永远是旧的。
		instance?.ResetLazyBuilder();
		OnSolutionLoadBeginCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = "方案加载中"
		});
		OnSolutionLoadBeginEvent?.Invoke(solutionLoadBeginInfo);
	}

	/// <summary>
	/// 方案加载结束
	/// </summary>
	internal static void MSolutionManager_OnSolutionLoadEndCallBack(ImvsSdkDefine.IMVS_SOLUTION_LOAD_END_INFO solutionLoadEndInfo)
	{
		isLoading = false;
		_failReflashFlag = true;
		EndEventArgs e = new EndEventArgs();
		e.ClientType = solutionLoadEndInfo.nClientType;
		e.ErrorCode = (int)solutionLoadEndInfo.nStatus;
		if (e.ErrorCode != -536870093)
		{
			_failReflashFlag = false;
		}
		if (solutionLoadEndInfo.nStatus == 0)
		{
			ClearModified();
		}
		try
		{
			if (e.ErrorCode == 0 || e.ErrorCode == -536870093)
			{
				string strPassword = "";
				Instance.SolutionPath = ServerSDKManager.serverSDKManager.mSolutionManager.GetSolutionPath(out strPassword);
				Instance.SolutionPassword = strPassword;
			}
			else
			{
				Instance.SolutionPath = null;
				Instance.SolutionPassword = null;
			}
		}
		catch (SevCoreException)
		{
			instance.SolutionPath = SunEyeVision.Util.StringUtil.UTF8GetString(solutionLoadEndInfo.strSolPath);
		}
		if (solutionLoadEndInfo.nStatus != 0 && !_failReflashFlag)
		{
			e.BoxTitle = AppLocalizationService.GetLang("Lang_SolLoadErr");
			Instance = new SevSolution();
		}
		try
		{
			if (!CSevObjectBase.GetIsSDKMode())
			{
				((ISevSolution)instance).ResetAllModulesCallBackStatus();
			}
		}
		catch (Exception ex2)
		{
			if (ex2 is SevCoreException ex3)
			{
				LogHelper.Error(ErrorCodeInfo.GetErrorInfo(ex3.errorCode) + "Error Code = " + ex3.errorCode);
			}
		}
		LogHelper.Info("加载方案后失败状态 ------begin");
		if (_failReflashFlag)
		{
			ImvsSdkDefine.IMVS_MODULE_ID_LIST stModuleId = new ImvsSdkDefine.IMVS_MODULE_ID_LIST
			{
				anModuleId = new uint[2064],
				nReserved = new uint[4]
			};
			int num = 0;
			foreach (SevModule value2 in Instance.AllModules.Values)
			{
				stModuleId.anModuleId[num++] = value2.ID;
			}
			stModuleId.nNum = num;
			if (num > 0)
			{
				lock (_failFlagObject)
				{
					ImvsSdkDefine.IMVS_MODULE_STATE_LIST value = ServerSDKManager.serverSDKManager.mModuleManager.GetMultiObjectLoadState(stModuleId).Value;
					for (int i = 0; i < value.nNum; i++)
					{
						ImvsSdkDefine.IMVS_MODULE_STATE_INFO stateInfo = value.astModuState[i];
						SevModule sevModule = Instance.AllModules.Values.FirstOrDefault((SevModule p) => p.ID == stateInfo.nModuleId);
						if (sevModule != null)
						{
							switch (stateInfo.nEnable)
							{
							case 1u:
								sevModule.isLoadFailed = false;
								sevModule.OnPropertyChanged("IsLoadFailed");
								break;
							case 0u:
								sevModule.isLoadFailed = true;
								sevModule.OnPropertyChanged("IsLoadFailed");
								break;
							case 2u:
								sevModule.isLoadFailed = null;
								sevModule.OnPropertyChanged("IsLoadFailed");
								break;
							}
							sevModule.initLoadState = true;
						}
					}
				}
			}
		}
		LogHelper.Info("加载方案后失败状态 ------end");
		// 原厂由服务端在加载结束时给出每个模块/流程的状态（GetMultiObjectLoadState）。
		// 本方等价：本次加载成功则所有模块标记为已判定、非失败；每个流程按子模块聚合一次就绪
		// （不依赖“界面是否打开过该流程”），页签 WorkState 打开即是 Ready，不再亮红点。
		if (e.ErrorCode == 0 && Instance != null)
		{
			foreach (SevModule module in Instance.AllModules.Values)
			{
				module.isLoadFailed = false;
				module.initLoadState = true;
			}
			foreach (SevProcedure procedure in Instance.Modules.OfType<SevProcedure>())
			{
				procedure.RefreshReadyState();
			}
		}
		// 原厂：加载由服务端完成，客户端对象图是空的，这里失效缓存让下一次访问按服务端树重建。
		// 本产品：文件还原已经把客户端对象图建好（SevSolutionFileStore.Load），再失效会让
		// Modules 懒加载按引擎树把同一批模块再建一遍，实测「Add module:图像源1」出现 3 次、
		// 画布上图像源节点被后建的实例覆盖。因此只有在本次加载没有文件还原时（SDK/远程形态）才失效。
		if (!GraphRestoredFromFile)
		{
			Instance?.ResetLazyBuilder();
		}
		GraphRestoredFromFile = false;
		OnSolutionLoadEndCallBack?.Invoke(SolObj, e);
		OnSolutionLoadEndEvent?.Invoke(solutionLoadEndInfo);
	}

	/// <summary>
	/// 方案加载警告信息
	/// </summary>
	internal static void MSolutionManager_OnModelLoadWarn(ImvsSdkDefine.IMVS_LOAD_MODULE_ERROR_INFO_LIST moduleInfoList)
	{
		if (moduleInfoList.nModuleNum != 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < moduleInfoList.nModuleNum; i++)
			{
				ImvsSdkDefine.IMVS_LOAD_MODULE_ERROR_INFO iMVS_LOAD_MODULE_ERROR_INFO = moduleInfoList.astLoadModuErrInfo[i];
				stringBuilder.Append(iMVS_LOAD_MODULE_ERROR_INFO.nModuleID).Append(" ").Append(SunEyeVision.Util.StringUtil.UTF8GetString(iMVS_LOAD_MODULE_ERROR_INFO.strModuleName))
					.Append(" ")
					.Append(AppLocalizationService.GetLang("errInfo:"))
					.Append(ErrorCodeInfo.GetErrorInfo(iMVS_LOAD_MODULE_ERROR_INFO.nErrorCode))
					.Append("\r\n");
			}
			OnModelLoadWarn?.Invoke(SolObj, new ObjectEventArgs
			{
				Param = stringBuilder.ToString()
			});
		}
		OnModelLoadWarnEvent?.Invoke(moduleInfoList);
	}

	/// <summary>
	/// 加载方案通知界面获取
	/// </summary>



	internal static void MSolutionManager_OnUIGlobalProcessObjectIDCallBack(ImvsSdkDefine.IMVS_GLOBAL_PROCESS_UI_OBJECT_INFO uiGlobalProcessObjectInfo)
	{
		LogHelper.Info("通知获取界面数据回调开始");
		_updateContinueStatus = new ConcurrentDictionary<uint, bool>();
		LogHelper.Info("开始获取界面数据");
		Instance = new SevSolution();
		LogHelper.Info("结束获取界面数据");
		LogHelper.Info("通知获取界面数据回调结束");
	}

	/// <summary>
	/// 全局脚本回调
	/// </summary>
	internal static void MSolutionManager_OnGlobalScriptRecvDataCallBack(ImvsSdkDefine.IMVS_GLOBALSCRIPT_REPORTDATA_INFO globalScrptReportInfo)
	{
		object obj = UTF8Marshaler.GetInstance("cookie").MarshalNativeToManaged(globalScrptReportInfo.pData);
		if (obj == null)
		{
			return;
		}
		if (obj is string text && text.Contains("execute error"))
		{
			if (mbSolRunFlag)
			{
				return;
			}
			string[] array = text.Split(':');
			if (array.Length > 1)
			{
				uint result = 0u;
				if (uint.TryParse(array[1], out result))
				{
					mnSolRunErrorde = (int)result;
				}
				else
				{
					int.TryParse(array[1], out mnSolRunErrorde);
				}
			}
			mbSolRunFlag = true;
		}
		else
		{
			OnGlobalScriptReportCallBack?.Invoke(null, new ObjectEventArgs
			{
				Param = obj
			});
		}
	}

	/// <summary>
	/// 全局/局部变量上报事件
	/// </summary>
	internal static void MSolutionManager_OnVarValueChangeCallBack(ImvsSdkDefine.IMVS_VAR_REPORT_VALUE_INFO varChangeInfo)
	{
		if (!instance.AllModules.TryGetValue(varChangeInfo.nModuleID, out var value) || varChangeInfo.pData == IntPtr.Zero)
		{
			return;
		}
		try
		{
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX resultInfo = (ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX)Marshal.PtrToStructure(varChangeInfo.pData, typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX));
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data iMVS_MODULE_RESULT_INFO_LIST_EX_Data = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(resultInfo);
			Dictionary<int, SevIO> dictionary = value.Outputs.leafIOs;
			Dictionary<int, SevIO> dictionary2 = value.Outputs.leafIOsWithoutTimeStamp;
			List<SevIO> list = new List<SevIO>();
			for (int i = 0; i < iMVS_MODULE_RESULT_INFO_LIST_EX_Data.nResultNum; i++)
			{
				int hashCode = iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].strParamName.GetHashCode();
				if (!dictionary2.ContainsKey(hashCode))
				{
					continue;
				}
				SevIO sevIO = dictionary2[hashCode];
				sevIO._value = null;
				sevIO._valueList.Clear();
				sevIO.isNull = true;
				if (iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i].nValueNum > 0)
				{
					try
					{
						sevIO.SetValueFromServer(iMVS_MODULE_RESULT_INFO_LIST_EX_Data.pInfo[i]);
					}
					catch (Exception ex)
					{
						LogHelper.Error("SetValueFromServer exception:" + ex.ToString());
					}
				}
				while (sevIO.CombinRoot != null)
				{
					sevIO = sevIO.CombinRoot;
				}
				if (!list.Contains(sevIO))
				{
					list.Add(sevIO);
				}
			}
			(value as IVarModule).VarValueReport(list);
		}
		catch (Exception ex2)
		{
			LogHelper.Error("OnVarValueChangeCallBack is error:" + ex2.ToString());
		}
	}

	/// <summary>
	/// 上报事件
	/// </summary>
	internal static void MSolutionManager_OnReportDataToSev(ImvsSdkDefine.IMVS_ALGORITHM_INIT_RESULT_INFO algResultInfou)
	{
		OnReportModuleData?.Invoke(null, new ObjectEventArgs
		{
			Param = algResultInfou
		});
	}

	/// <summary>
	/// 关闭方案
	/// </summary>
	internal static void MSolutionManager_OnCloseSolutionCallBack(ImvsSdkDefine.IMVS_CLOSE_SOLUTION_STATUS_INFO closeSolInfo)
	{
		if (closeSolInfo.nClientType != 0)
		{
			Instance = new SevSolution();
		}
	}

	/// <summary>
	/// 流程解注册
	/// </summary>
	internal static void MSolutionManager_OnProcedureUnRegister(ImvsSdkDefine.IMVS_PROCEDURE_UNREGISTER_INFO procUnregisterInfo)
	{
		if (procUnregisterInfo.nClientType != 0)
		{
			OnProcedureUnRegister?.Invoke(SolObj, new ObjectEventArgs
			{
				Param = procUnregisterInfo.nProcessID
			});
		}
		OnProcedureUnRegisterEvent?.Invoke(procUnregisterInfo);
	}

	/// <summary>
	/// 数据队列上报
	/// </summary>
	internal static void MSolutionManager_DataQueueReportData(ImvsSdkDefine.IMVS_REPORT_DATAQUEUE_INFO dataqueueInfo)
	{
	}

	/// <summary>
	/// 通信数据接收
	/// </summary>
	internal static void MSolutionManager_OnCommuRecvData(ImvsSdkDefine.IMVS_COMMU_REPORT_DATA_INFO reportData)
	{
		OnCommunicationRecvCallBackEvent?.Invoke(reportData);
	}

	/// <summary>
	/// 通信设备状态
	/// </summary>
	internal static void MSolutionManager_OnCommuStatus(ImvsSdkDefine.IMVS_COMMU_REPORT_DATA_INFO reportData)
	{
		OnCommunicationStatusCallBackEvent?.Invoke(reportData);
		instance.OnCommunicationStatusCallBackEventF?.Invoke(instance, new ObjectEventArgs
		{
			Param = reportData
		});
	}

	/// <summary>
	/// 相机取图结束信息
	/// </summary>
	internal static void MSolutionManager_OnCameraCollect(ImvsSdkDefine.IMVS_CAMERA_COLLECT_INFO cameraCollectInfo)
	{
		OnCameraCollectCallBackEvent?.Invoke(cameraCollectInfo);
	}

	/// <summary>
	/// 相机取图开始信息
	/// </summary>
	internal static void MSolutionManager_OnCameraCollectStart(ImvsSdkDefine.IMVS_CAMERA_COLLECT_INFO cameraCollectStartInfo)
	{
		OnCameraCollectStartCallBackEvent?.Invoke(cameraCollectStartInfo);
	}

	/// <summary>
	/// 相机连接状态
	/// </summary>
	internal static void MSolutionManager_OnCameraConnectStatus(ImvsSdkDefine.IMVS_CAMERA_CONNECT_STATUS_INFO cameraConnectStatusInfo)
	{
		OnCameraConnectStatusCallBackEvent?.Invoke(cameraConnectStatusInfo);
		instance.OnCameraConnectStatusCallBackEventF?.Invoke(instance, new ObjectEventArgs
		{
			Param = cameraConnectStatusInfo
		});
	}

	/// <summary>
	/// 通信连接状态
	/// </summary>
	internal static void MSolutionManager_OnCommuConnect(ImvsSdkDefine.IMVS_COMMUNICATION_CONNECT_INFO connectCollectInfo)
	{
		OnCommuConnectCallBackEvent?.Invoke(connectCollectInfo);
	}

	/// <summary>
	/// 接管方案时，运行状态回调
	/// </summary>
	internal static void MProcessManager_OnProcessExecuteStatusCallBack(ImvsSdkDefine.IMVS_PROC_CONTIEXECUTE_INFO_LIST statusInfo)
	{
		uint statusNum = statusInfo.nNum;
		if (statusNum < 1)
		{
			return;
		}
		Task.Run(() =>
		{
			try
			{
				bool flag = false;
				if (statusInfo.stProcExecuteInfo[statusNum - 1].nProcessID == 10999)
				{
					statusNum--;
					while (statusNum != instance.AllModules.Values.OfType<SevProcedure>().Count() && !instance.IsDispose)
					{
						Thread.Sleep(1);
					}
					if (statusInfo.stProcExecuteInfo[statusNum].nProcRunStatus == 1)
					{
						flag = true;
						instance.UpdateContinusRunStatus(isRun: true);
					}
				}
				else
				{
					while (statusNum != instance.AllModules.Values.OfType<SevProcedure>().Count() && !instance.IsDispose)
					{
						Thread.Sleep(1);
					}
				}
				for (int i = 0; i < statusNum; i++)
				{
					if (statusInfo.stProcExecuteInfo[i].nProcRunStatus == 1 && !flag && instance.AllModules.ContainsKey(statusInfo.stProcExecuteInfo[i].nProcessID))
					{
						(instance.AllModules[statusInfo.stProcExecuteInfo[i].nProcessID] as SevProcedure)?.UpdateContinusRunStatus(isRun: true);
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.Error("OnProcessExecuteStatusCallBack异常信息：" + ex.Message);
				LogHelper.Error("OnProcessExecuteStatusCallBack堆栈信息：" + ex.StackTrace);
			}
		});
	}

	/// <summary>
	/// 流程停止回调
	/// </summary>
	internal static void MProcessManager_OnModuleStopRunProcessStatusCallBack(ImvsSdkDefine.IMVS_STATUS_PROCESS_STOP_INFO statusInfo)
	{
		OnProcessStatusStopEvent?.Invoke(statusInfo);
		_updateContinueStatus.AddOrUpdate(statusInfo.nProcessID, addValue: false, (uint oldKey, bool oldValue) => false);
		try
		{
			if (instance.dictProcessIDStopStatus.ContainsKey(statusInfo.nProcessID))
			{
				instance.dictProcessIDStopStatus[statusInfo.nProcessID] = statusInfo.nStopAction;
			}
			if ((statusInfo.nStopAction == 2 || statusInfo.nStopAction == 3 || statusInfo.nStopAction == 1) && instance.AllModules.ContainsKey(statusInfo.nProcessID))
			{
				(instance.AllModules[statusInfo.nProcessID] as SevProcedure)?.UpdateContinusRunStatus(isRun: false);
				lock (waitNotifyLock)
				{
					if (_waitNotifyPages.ContainsKey(statusInfo.nProcessID))
					{
						LogHelper.Info($"入队MProcessManager_OnModuleStopRunProcessStatusCallBack流程停止回调流程ID为{statusInfo.nProcessID}空闲状态为0");
						_waitNotifyPages[statusInfo.nProcessID] = new WaitNotifyPage
						{
							OperID = 1,
							FunID = statusInfo.nProcessID,
							IsRunning = false
						};
					}
					else
					{
						LogHelper.Info($"入队MProcessManager_OnModuleStopRunProcessStatusCallBack流程停止回调流程ID为{statusInfo.nProcessID}空闲状态为0");
						_waitNotifyPages.Add(statusInfo.nProcessID, new WaitNotifyPage
						{
							OperID = 1,
							FunID = statusInfo.nProcessID,
							IsRunning = false
						});
					}
				}
			}
			if (instance.dictProcessIDStopStatus.Count > 0 && instance.dictProcessIDStopStatus.FirstOrDefault((KeyValuePair<uint, uint> x) => x.Value == 0 || x.Value == 1).Key == 0)
			{
				instance.GloalScriptContinusRunEnable = false;
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("OnModuleStopRunProcessStatusCallBack exception：" + ex.ToString());
		}
	}

	/// <summary>
	/// 单个流程连续运行开始回调
	/// </summary>
	internal static void MProcessManager_OnProcessStartContinuousStatusCallBack(ImvsSdkDefine.IMVS_STATUS_PROCESS_START_CONTINUOUSLY_INFO statusInfo)
	{
		try
		{
			OnProcessStatusStartEvent?.Invoke(statusInfo);
			_updateContinueStatus.AddOrUpdate(statusInfo.nProcessID, addValue: true, (uint oldKey, bool oldValue) => true);
			if (!instance.AllModules.TryGetValue(statusInfo.nProcessID, out var value))
			{
				return;
			}
			LogHelper.Info($"连续执行开始回调MProcessManager_OnProcessStartContinuousStatusCallBack，给对应流程{statusInfo.nProcessID}的执行状态设置为true");
			(value as SevProcedure)?.UpdateContinusRunStatus(isRun: true);
			lock (waitNotifyLock)
			{
				if (_waitNotifyPages.ContainsKey(value.ID))
				{
					LogHelper.Info($"入队连续执行开始回调{value.ID}isRuning为true");
					_waitNotifyPages[value.ID] = new WaitNotifyPage
					{
						OperID = 1,
						FunID = value.ID,
						IsRunning = true
					};
				}
				else
				{
					LogHelper.Info($"入队连续执行开始回调{value.ID}isRuning为true");
					_waitNotifyPages.Add(value.ID, new WaitNotifyPage
					{
						OperID = 1,
						FunID = value.ID,
						IsRunning = true
					});
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("OnProcessStartContinuousStatusCallBack exception：" + ex.ToString());
		}
	}

	/// <summary>
	/// 所有流程连续运行回调 调用所有流程连续运行会进入该回调
	/// </summary>
	internal static void MSolutionManager_OnModuleContinousRunStatusCallBack(ImvsSdkDefine.IMVS_STATUS_START_RUN_INFO statusInfo)
	{
		try
		{
			if (!Instance.GloalScriptContinusRunEnable)
			{
				Instance.AllModules.Values.OfType<SevProcedure>().ToList().ForEach((SevProcedure x) =>
				{
					if (!x.IsForbidden)
					{
						x.UpdateContinusRunStatus(isRun: true);
						lock (waitNotifyLock)
						{
							if (_waitNotifyPages.ContainsKey(x.ID))
							{
								_waitNotifyPages[x.ID] = new WaitNotifyPage
								{
									OperID = 1,
									FunID = x.ID,
									IsRunning = true
								};
							}
							else
							{
								_waitNotifyPages.Add(x.ID, new WaitNotifyPage
								{
									OperID = 1,
									FunID = x.ID,
									IsRunning = true
								});
							}
						}
					}
				});
				return;
			}
			Instance.AllModules.Values.OfType<SevProcedure>().ToList().ForEach((SevProcedure x) =>
			{
				if (!x.IsForbidden)
				{
					lock (waitNotifyLock)
					{
						if (_waitNotifyPages.ContainsKey(x.ID))
						{
							_waitNotifyPages[x.ID] = new WaitNotifyPage
							{
								OperID = 0,
								FunID = x.ID,
								IsRunning = true
							};
						}
						else
						{
							_waitNotifyPages.Add(x.ID, new WaitNotifyPage
							{
								OperID = 0,
								FunID = x.ID,
								IsRunning = true
							});
						}
					}
				}
			});
		}
		catch (Exception ex)
		{
			LogHelper.Error("OnModuleContinousRunStatusCallBack exception：" + ex.ToString());
		}
	}

	/// <summary>
	/// 模块状态 OK或者NG
	/// </summary>
	internal static void MModuleManager_OnReportModuleStatusCallBack(ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST reportModuleStatusInfo)
	{
		lock (refreshParamthread)
		{
			SevModule value = null;
			instance.AllModules.TryGetValue(reportModuleStatusInfo.nProcID, out value);
			if (value == null && reportModuleStatusInfo.nProcID == VirtualPro.ID)
			{
				value = VirtualPro;
			}
			if (value == null)
			{
				return;
			}
			(value as SevProcedure).forReceiveStore = reportModuleStatusInfo;
			if (reportModuleStatusInfo.nNum > 0 && reportModuleStatusInfo.pstModuleStatuInfo[0].bIsSelfRun == 1)
			{
				(value as SevProcedure).forReceiveStore = reportModuleStatusInfo;
				if (reportModuleStatusInfo.nNum > 0 && reportModuleStatusInfo.pstModuleStatuInfo[0].bIsSelfRun == 1)
				{
					(value as SevProcedure).AddSelfExcuteReceiveData(reportModuleStatusInfo.pstModuleStatuInfo.Where((ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO p) => p.bIsSelfRun == 1).ToList());
				}
				(value as SevProcedure).dataNumForSelfStore = true;
			}
			(value as SevProcedure).dataNumForReceiveStore = true;
			dataNumForReceiveStore = true;
		}
	}

	/// <summary>
	/// 流程工作状态空闲忙碌回调
	/// </summary>
	internal static void MProcessManager_OnWorkStatusCallBack(ImvsSdkDefine.IMVS_MODULE_WORK_STAUS workStatusInfo)
	{
		try
		{
			OnWorkStatusEvent?.Invoke(workStatusInfo);
			if (instance.AllModules.Values.OfType<SevProcedure>().Count() <= 0)
			{
				return;
			}
			instance.OnContinuousRunStatusCallBack?.Invoke((ContinuousRunStatus)workStatusInfo.nWorkStatus, workStatusInfo.nProcessID);
			if (!instance.AllModules.ContainsKey(workStatusInfo.nProcessID))
			{
				return;
			}
			SevModule proc = instance.AllModules[workStatusInfo.nProcessID];
			if (proc == null)
			{
				return;
			}
			if (workStatusInfo.nExecuteCount != 0)
			{
				if (workStatusInfo.nWorkStatus == 0)
				{
					proc.ExecuteCount = workStatusInfo.nExecuteCount;
					(proc as SevProcedure).ProcessTime = workStatusInfo.fProcessTime;
					lock (currentObj)
					{
						if (!_waitDoneProcedureCache.ContainsKey(workStatusInfo.nProcessID))
						{
							_waitDoneProcedureCache.Add(workStatusInfo.nProcessID, 0);
						}
					}
					(proc as SevProcedure).canModuleSelfExecute = true;
					List<SevModule> list = instance.AllModules.Values?.Where((SevModule p) => p.Parent == proc)?.ToList();
					if (list != null)
					{
						foreach (SevModule item in list)
						{
							if (item is IMVSGroup { ReportResultEnable: false } iMVSGroup)
							{
								iMVSGroup.RaiseGroupSubModuleValueChanged();
							}
						}
					}
					(proc as SevProcedure)?.InvokeOnWorkEndStatusCallBack(workStatusInfo, workStatusInfo.nExecuteCount);
				}
				else
				{
					if (isClearLastExecuteResult && workStatusInfo.nExecuteCount > 1)
					{
						List<SevModule> list2 = instance.AllModules.Values?.Where((SevModule p) => p.Root == proc)?.ToList();
						if (list2 != null)
						{
							foreach (SevModule item2 in list2)
							{
								List<SevIO> list3 = item2.Outputs.leafIOsWithoutTimeStamp.Values.ToList();
								foreach (SevIO item3 in list3)
								{
									item3.SetNoneValueWithoutRaiseEvent();
								}
								item2.IsEmpty = true;
							}
						}
					}
					(proc as SevProcedure)?.InvokeOnWorkBeginStatusCallBack(workStatusInfo, workStatusInfo.nExecuteCount);
				}
				Tuple<SevModule, ValueEventArgs> data = new Tuple<SevModule, ValueEventArgs>(proc, new ValueEventArgs
				{
					Value = workStatusInfo,
					ExecuteCount = workStatusInfo.nExecuteCount
				});
				instance.EnqueueForCallBack(data);
			}
			proc.OnModuleResultCallBack(workStatusInfo, workStatusInfo.nExecuteCount);
			LogHelper.Info($"---MProcessManager_OnWorkStatusCallBack回调入队前判断---流程ID为{workStatusInfo.nProcessID}空闲状态为{workStatusInfo.nWorkStatus}");
			if (proc.ContinuousRunEnable || Instance.ContinuousRunEnable)
			{
				return;
			}
			lock (waitNotifyLock)
			{
				if (_waitNotifyPages.ContainsKey(workStatusInfo.nProcessID))
				{
					int operID = ((_waitNotifyPages[workStatusInfo.nProcessID].OperID != 0) ? 2 : 0);
					_waitNotifyPages[workStatusInfo.nProcessID] = new WaitNotifyPage
					{
						OperID = operID,
						FunID = workStatusInfo.nProcessID,
						IsRunning = (workStatusInfo.nWorkStatus == 1)
					};
				}
				else
				{
					_waitNotifyPages.Add(workStatusInfo.nProcessID, new WaitNotifyPage
					{
						OperID = 0,
						FunID = workStatusInfo.nProcessID,
						IsRunning = (workStatusInfo.nWorkStatus == 1)
					});
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("ErrorOnWorkStatusCallBack" + ex.Message + ex.StackTrace);
		}
	}

	/// <summary>
	/// 方案执行结束
	/// </summary>
	internal static void MSolutionManager_OnSolutionRunEndCallBack()
	{
		mbSolRunFlag = true;
	}

	/// <summary>
	/// 设置流程回调延时
	/// </summary>
	public static void SetProcedureDelayTime(uint millseconds)
	{
		ServerSDKManager.serverSDKManager.mSolutionManager.SetExecuteDelayTime(millseconds);
	}

	internal static void MModuleManager_OnModuleResultCallBack(ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data result, bool isCallBack)
	{
		try
		{
			if (!instance.AllModules.TryGetValue(result.nModuleID, out var value))
			{
				return;
			}
			if (isCallBack && value is IMVSGroup module && result.pInfo.Any((ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data p) => p.strParamName == "StartIndex"))
			{
				int num = result.pInfo.Single((ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data p) => p.strParamName == "StartIndex").pIntValue[0];
				int num2 = result.pInfo.Single((ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data p) => p.strParamName == "EndIndex").pIntValue[0];
				int num3 = result.pInfo.Single((ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data p) => p.strParamName == "LoopIndex").pIntValue[0];
				uint nStatus = result.nStatus;
				int num4 = num3 - num + 1;
				if (num4 > 0)
				{
					bool value2 = num3 + 1 == num2 || nStatus == 5 || nStatus == 2;
					SetValue(module, ref result, value2);
					return;
				}
			}
			SetValue(value, ref result, null, isCallBack);
		}
		catch (Exception ex)
		{
			LogHelper.Error("异常信息：" + ex.Message);
			LogHelper.Error("堆栈信息：" + ex.StackTrace);
		}
	}

	/// <summary>模块结果回调</summary>
	internal static void MModuleManager_OnModuleResultCallBack(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data result)
	{
		OnModuleResultCallbackEvent?.Invoke(result);
		MModuleManager_OnModuleResultCallBack(ref result, isCallBack: true);
		FunctionCameraManager.Execute("GetFrameMeanCount");
	}

	/// <summary>
	/// 设置模块结果回调的值到VMIO
	/// </summary>
	/// <param name="module">回调模块</param>
	/// <param name="result">回调结果结构体</param>
	/// <param name="isLoopEnd">是否循环结束，null-非循环结果，true-循环结束，false-循环未结束</param>
	/// <param name="isCallBack">是否回调结果</param>
	private static void SetValue(SevModule module, ref ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data result, bool? isLoopEnd = null, bool isCallBack = true)
	{
		bool flag = module is ISevModuleSet;
		module.InitCurrentIO();
		Dictionary<int, SevIO> dictionary = (flag ? module.leafIOs : module.Outputs.leafIOs);
		Dictionary<int, SevIO> dictionary2 = (flag ? module.leafIOsWithoutTimeStamp : module.Outputs.leafIOsWithoutTimeStamp);
		bool flag2 = false;
		bool flag3 = false;
		if (result.pInfo.Any((ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data p) => p.strParamName == "ModuInLoop"))
		{
			int num = result.pInfo.Single((ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data p) => p.strParamName == "ModuInLoop").pIntValue[0];
			flag2 = num == 1 || num == 2;
			flag3 = num == 2;
		}
		if (isLoopEnd.HasValue)
		{
			flag2 = true;
		}
		bool flag4 = result.bIsSelfExecute == 1;
		// 原厂原样判据（VmSolution.cs:4256-4270）。依赖原厂时序：子模块执行号由本方法写入段
		// 推进（下方 module.executeCount = result.nExecuteCount），回调到达时 module.ExecuteCount
		// 落后于 result.nExecuteCount → 判据命中 → 每轮结果先清空该模块全部输出端口再写本轮。
		// （执行开始不得推进子模块执行号，见 SevExecutionEngine.ExecuteOne 注释。）
		if (((module.ExecuteCount != result.nExecuteCount || (flag4 && !flag2)) | flag3) || !module.NeedMergeValueInLoop || module is SevProcedure)
		{
			foreach (SevIO value in dictionary2.Values)
			{
				value._ExecuteCount = result.nExecuteCount;
				value._value = null;
				value._valueList.Clear();
				value.isNull = true;
				value.RaiseValueChanged = !flag2 | flag4;
			}
		}
		module.executeCount = result.nExecuteCount;
		List<int> list = new List<int>();
		for (int num2 = 0; num2 < result.nResultNum; num2++)
		{
			int hashCode = result.pInfo[num2].strParamName.GetHashCode();
			if (dictionary2.ContainsKey(hashCode))
			{
				SevIO.SetValueFromServer(dictionary2[hashCode], ref result.pInfo[num2], isCallBack);
				dictionary2[hashCode].isNull = false;
			}
			list.Add(hashCode);
		}
		foreach (int key in dictionary2.Keys)
		{
			if (dictionary2[key] != null && dictionary2[key].TypeName != null)
			{
				if (isLoopEnd == false)
				{
					dictionary2[key].RaiseValueChanged = false;
				}
				else if (!list.Contains(key))
				{
					dictionary2[key].SetValueFromDefault();
				}
			}
		}
		if (isLoopEnd == true)
		{
			if (!(module.Parent is IMVSGroup))
			{
				if (module.ReportResultEnable)
				{
					foreach (SevIO value2 in dictionary.Values)
					{
						if (!value2.RaiseValueChanged)
						{
							value2.RaiseValueChanged = true;
							if (value2.GetCurValueCount() > 0)
							{
								value2.InvokeValueChangedEvent();
							}
						}
					}
				}
				IMVSGroup iMVSGroup = module as IMVSGroup;
				iMVSGroup.RaiseGroupSubModuleValueChanged();
			}
			module.IsEmpty = false;
			if (isCallBack)
			{
				module.OnModuleResultCallBack(result, result.nExecuteCount);
				Tuple<SevModule, ValueEventArgs> data = new Tuple<SevModule, ValueEventArgs>(module, new ValueEventArgs
				{
					Value = result,
					ExecuteCount = result.nExecuteCount
				});
				instance.EnqueueForCallBack(data);
			}
		}
		else if (!isLoopEnd.HasValue)
		{
			module.Inputs.SetExecuteCount(result.nExecuteCount);
			module.Outputs.SetExecuteCount(result.nExecuteCount);
			module.IsEmpty = false;
			if (isCallBack)
			{
				module.OnModuleResultCallBack(result, result.nExecuteCount);
				Tuple<SevModule, ValueEventArgs> data2 = new Tuple<SevModule, ValueEventArgs>(module, new ValueEventArgs
				{
					Value = result,
					ExecuteCount = result.nExecuteCount
				});
				instance.EnqueueForCallBack(data2);
			}
			if (result.bIsSelfExecute == 1 && !((ISevSolution)Instance).IsContinuousSelfExecute)
			{
				((ISevProcedure)module.Root)?.SetInnerModuleIsSelfRuning(false);
				module.IsRunning = false;
			}
		}
	}

	private static void CreateCallBackQueue()
	{
		callbackthread = new Thread(() =>
		{
			while (isCallBackThreadAlive)
			{
				if (callbackNumForReceiveStore > 0)
				{
					object[] array = callbackSendStore;
					lock (threadLock)
					{
						callbackSendStore = callbackReceiveStore;
						callbackNumForSendStore = callbackNumForReceiveStore;
						callbackNumForReceiveStore = 0;
						callbackReceiveStore = array;
					}
					for (int i = 0; i < callbackNumForSendStore; i++)
					{
						DequeueForCallBack(callbackSendStore[i]);
						callbackSendStore[i] = null;
					}
					callbackNumForSendStore = 0;
				}
				SpinWait.SpinUntil(() => false, 1);
			}
		})
		{
			IsBackground = true,
			Priority = ThreadPriority.BelowNormal
		};
		callbackthread.Start();
	}

	private static void DequeueForCallBack(object data)
	{
		if (data is Tuple<SevIO, ValueEventArgs> tuple)
		{
			tuple.Item1.OnValueChanged(tuple.Item2);
		}
		else if (data is Tuple<SevModule, ValueEventArgs> tuple2)
		{
			if (tuple2.Item2.Value is ImvsSdkDefine.IMVS_MODULE_WORK_STAUS)
			{
				(tuple2.Item1 as SevProcedure)?.OnAsyncWorkStatusCallBack(tuple2.Item2);
			}
			else
			{
				tuple2.Item1.OnAsyncModuleResultCallBackArrived(tuple2.Item2);
			}
		}
	}

	internal void EnqueueForCallBack(object data)
	{
		if (IsCallBackCacheEnable)
		{
			lock (threadLock)
			{
				if (callbackNumForReceiveStore < maxCallBackStoreLen)
				{
					callbackReceiveStore[callbackNumForReceiveStore] = data;
					callbackNumForReceiveStore++;
				}
				else
				{
					LogHelper.Error("CallBackStore overflow!!!");
				}
				return;
			}
		}
		DequeueForCallBack(data);
	}

	/// <summary>
	/// 扩大回调缓存队列长度（必须在程序未加载任何方案时调用）
	/// </summary>
	/// <param name="newLength"></param>
	public static void ExpandCallBackQueueLength(int newLength)
	{
		lock (threadLock)
		{
			if (newLength > maxCallBackStoreLen)
			{
				maxCallBackStoreLen = newLength;
				callbackNumForReceiveStore = 0;
				callbackNumForSendStore = 0;
				callbackReceiveStore = new object[maxCallBackStoreLen];
				callbackSendStore = new object[maxCallBackStoreLen];
			}
		}
	}

	/// <summary>
	/// 关闭回调缓存队列（必须在程序未加载任何方案时调用）
	/// </summary>
	public static void ShutDownCallBackQueue()
	{
		if (callbackthread != null)
		{
			isCallBackThreadAlive = false;
			callbackthread = null;
		}
	}

	/// <summary>
	/// 流程导入开始
	/// </summary>
	internal static void MProcessManager_OnProcessImportBeginCallBack(ImvsSdkDefine.IMVS_IMPORT_PROCESS_BEGIN_INFO processImportBeginInfo)
	{
		OnProcessImportBeginCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = "Lang_ProcessImporting"
		});
	}

	/// <summary>
	/// 流程导入进度
	/// </summary>
	internal static void MProcessManager_OnProcessImportProgressCallBack(ImvsSdkDefine.IMVS_IMPORT_PROCESS_PROGRESS_INFO processImportProgressInfo)
	{
		OnProcessImportProgressCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = processImportProgressInfo.nProgress
		});
	}

	/// <summary>
	/// 流程导入UI数据
	/// </summary>
	internal static void MProcessManager_OnProcessImportUiDataCallBack(ImvsSdkDefine.IMVS_IMPORT_PROCESS_GET_UIDATA_INFO processImportUiDataInfo)
	{
		nProcessId = processImportUiDataInfo.nProcessId;
		strProcessName = SunEyeVision.Util.StringUtil.UTF8GetString(processImportUiDataInfo.strProcessName);
	}

	/// <summary>
	/// 流程导入结束
	/// </summary>
	internal static void MProcessManager_OnProcessImportEndCallBack(ImvsSdkDefine.IMVS_IMPORT_PROCESS_END_INFO processImportEndInfo)
	{
		EndEventArgs e = new EndEventArgs();
		e.ClientType = processImportEndInfo.nClientType;
		e.ErrorCode = processImportEndInfo.nErrorCode;
		if (processImportEndInfo.nErrorCode != 0)
		{
			e.BoxTitle = AppLocalizationService.GetLang("Lang_LoopAddErr");
		}
		OnProcessImportEndCallBack?.Invoke(SolObj, e);
		if (processImportEndInfo.nErrorCode == 0)
		{
			Instance.LoadGlobleModules(Instance.Modules);
			ImvsSdkDefine.IMVS_PROCESS_INFO proInfo = new ImvsSdkDefine.IMVS_PROCESS_INFO
			{
				nProcID = processImportEndInfo.nProcessId,
				strProcName = processImportEndInfo.strProcessName,
				nModuleType = 1u
			};
			Instance.importedProcedure = instance.AddModuleByInfo(proInfo, Instance.importCalibData);
			if (Instance.importCalibData != null)
			{
				Instance.importCalibData = null;
			}
		}
		mbImportProcedureEndFlag = true;
	}

	/// <summary>
	/// 流程导出开始
	/// </summary>
	internal static void MProcessManager_OnProcessExportBeginCallBack(ImvsSdkDefine.IMVS_EXPORT_PROCESS_BEGIN_INFO processExportBeginInfo)
	{
		OnProcessExportBeginCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = UnRedoMaskMessage()
		});
	}

	/// <summary>
	/// 流程导出进度
	/// </summary>
	internal static void MProcessManager_OnProcessExportProgressCallBack(ImvsSdkDefine.IMVS_EXPORT_PROCESS_PROGRESS_INFO processExportProgressInfo)
	{
		OnProcessExportProgressCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = processExportProgressInfo.nProgress
		});
	}

	/// <summary>
	/// 流程导出结束
	/// </summary>
	internal static void MProcessManager_OnProcessExportEndCallBack(ImvsSdkDefine.IMVS_EXPORT_PROCESS_END_INFO processExportEndInfo)
	{
		EndEventArgs e = new EndEventArgs();
		e.ClientType = processExportEndInfo.nClientType;
		e.ErrorCode = processExportEndInfo.nErrorCode;
		if (processExportEndInfo.nErrorCode != 0)
		{
			e.BoxTitle = AppLocalizationService.GetLang("Lang_ProcessExportFail");
		}
		OnProcessExportEndCallBack?.Invoke(SolObj, e);
		mbExportProcedureEndFlag = true;
	}

	/// <summary>
	/// Group导入开始
	/// </summary>
	internal static void MModuleManager_OnImportGroupBeginCallBack(ImvsSdkDefine.IMVS_IMPORT_GROUP_BEGIN_INFO groupImportBeginInfo)
	{
		OnGroupImportBeginCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = AppLocalizationService.GetLang("Lang_GroupImporting")
		});
	}

	/// <summary>
	/// Group导入进度
	/// </summary>
	internal static void MModuleManager_OnImportGroupProcessCallBack(ImvsSdkDefine.IMVS_IMPORT_GROUP_PROGRESS_INFO groupImportProcessInfo)
	{
		OnGroupImportProgressCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = groupImportProcessInfo.nProgress
		});
	}

	/// <summary>
	/// Group导入UI数据
	/// </summary>
	internal static void MModuleManager_OnImportGroupUiDataCallBack(ImvsSdkDefine.IMVS_IMPORT_GROUP_GET_UIDATA_INFO groupImportUiDataInfo)
	{
		nGroupId = groupImportUiDataInfo.nGroupId;
		strGroupName = SunEyeVision.Util.StringUtil.UTF8GetString(groupImportUiDataInfo.strGroupName);
	}

	/// <summary>
	/// Group导入结束
	/// </summary>
	internal static void MModuleManager_OnImportGroupEndCallBack(ImvsSdkDefine.IMVS_IMPORT_GROUP_END_INFO groupImportEndInfo)
	{
		EndEventArgs e = new EndEventArgs();
		e.ClientType = groupImportEndInfo.nClientType;
		e.ErrorCode = groupImportEndInfo.nErrorCode;
		if (groupImportEndInfo.nErrorCode != 0)
		{
			e.BoxTitle = AppLocalizationService.GetLang("Lang_GroupImportError");
		}
		OnGroupImportEndCallBack?.Invoke(SolObj, e);
		if (groupImportEndInfo.nErrorCode == 0)
		{
			ImvsSdkDefine.IMVS_MODULE_INFO proInfo = new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				nNodeID = groupImportEndInfo.nGroupNewId,
				nProcessID = groupImportEndInfo.nProcessId,
				strDisplayName = groupImportEndInfo.strGroupNewName,
				strModuleName = SunEyeVision.Util.StringUtil.UTF8GetBytesPadZero("IMVSGroup")
			};
			if (Instance != null && Instance.importGroupModuleSet != null)
			{
				Instance.importedGroupModule = (Instance.importGroupModuleSet as SevModuleSet).AddModuleByInfo(proInfo);
				if (Instance.importedGroupModule != null)
				{
					Instance.importedGroupModule.Parent = Instance.importGroupModuleSet as SevModuleSet;
					Instance.importedGroupModule.NotifyReadyStateToParent();
				}
			}
		}
		mbImportGroupEndFlag = true;
	}

	/// <summary>
	/// 进程内「流程导入完成」通知（原厂由服务端回推 <c>IMVS_IMPORT_PROCESS_END_INFO</c>）。
	/// 节点已由导入实现建好，这里只设置结果、置等待标志并通知界面，不重复建节点；
	/// 与 <see cref="MProcessManager_OnProcessImportEndCallBack"/> 的差别仅在于后者还要按 info 新建节点（原厂服务端负责那一步）。
	/// </summary>
	internal static void NotifyProcedureImported(SevProcedure procedure, int errorCode)
	{
		EndEventArgs e = new EndEventArgs
		{
			ClientType = 0u,
			ErrorCode = errorCode
		};
		if (errorCode != 0)
		{
			e.BoxTitle = AppLocalizationService.GetLang("Lang_LoopAddErr");
		}
		OnProcessImportEndCallBack?.Invoke(SolObj, e);
		if (Instance != null)
		{
			Instance.importedProcedure = procedure;
			// 与原厂链路一致：全局模块来自当前方案，不从导入文件里带（文件导入只补流程自身内容）。
			Instance.LoadGlobleModules(Instance.Modules);
		}
		mbImportProcedureEndFlag = true;
	}

	/// <summary>
	/// 进程内「组导入完成」通知（原厂由服务端回推 <c>IMVS_IMPORT_GROUP_END_INFO</c>），语义同 <see cref="NotifyProcedureImported"/>。
	/// </summary>
	internal static void NotifyGroupImported(SevModule group, int errorCode)
	{
		EndEventArgs e = new EndEventArgs
		{
			ClientType = 0u,
			ErrorCode = errorCode
		};
		if (errorCode != 0)
		{
			e.BoxTitle = AppLocalizationService.GetLang("Lang_GroupImportError");
		}
		OnGroupImportEndCallBack?.Invoke(SolObj, e);
		if (Instance != null)
		{
			Instance.importedGroupModule = group;
		}
		mbImportGroupEndFlag = true;
	}

	/// <summary>
	/// Gorup导出开始
	/// </summary>
	internal static void MModuleManager_OnExportGroupBeginCallBack(ImvsSdkDefine.IMVS_EXPORT_GROUP_BEGIN_INFO groupExportBeginInfo)
	{
		OnGroupExportBeginCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = "Group导出中"
		});
	}

	/// <summary>
	/// Group导出进度
	/// </summary>
	internal static void MModuleManager_OnExportGroupProcessCallBack(ImvsSdkDefine.IMVS_EXPORT_GROUP_PROGRESS_INFO groupExportProcessInfo)
	{
		OnGroupExportProgressCallBack?.Invoke(SolObj, new ObjectEventArgs
		{
			Param = groupExportProcessInfo.nProgress
		});
	}

	/// <summary>
	/// Group导出进度
	/// </summary>
	internal static void MModuleManager_OnExportGroupEndCallBack(ImvsSdkDefine.IMVS_EXPORT_GROUP_END_INFO groupExportEndInfo)
	{
		EndEventArgs e = new EndEventArgs();
		e.ClientType = groupExportEndInfo.nClientType;
		e.ErrorCode = groupExportEndInfo.nErrorCode;
		if (groupExportEndInfo.nErrorCode != 0)
		{
			e.BoxTitle = AppLocalizationService.GetLang("Lang_GroupExportFail");
		}
		OnGroupExportEndCallBack?.Invoke(SolObj, e);
	}

	void ISevSolution.InvokeModuleAddedEvent(ISevModule module)
	{
		OnModuleAddedEvent?.Invoke(module, null);
	}

	void ISevSolution.OnModuleActionChanged(string actionName, string moduleName, string newModuleName)
	{
		ModuleActionEvnetChangedCallBack?.Invoke(this, new ModuleActionEventArgs
		{
			ActionName = actionName,
			ModuleName = moduleName,
			NewModuleName = newModuleName
		});
	}
}
