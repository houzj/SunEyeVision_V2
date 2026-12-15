using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using SunEyeVision.Data;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Util;
using SunEyeVision.ExternalCall.Common;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.Interface.CustomAttribute;

namespace SunEyeVision.Core;

/// <summary>
/// VmModule3D
/// </summary>
public class SevModule : SevFrameTreeBase, ISevModule, ISevFrameBase, IParent, IDisposable, ISevExternPath, IUserData, ISevRun, IParamsConfig, IUserStringData, IUserBytesData, ICatchCoreInfo, IParamsOperator
{
	private struct IMVS_PATMATCH_POINT_INFO
	{
		public float MatchOutlineX;

		public float MatchOutlineY;

		public float MatchOutlineScore;

		public int MatchOutlineIndex;
	}

	public delegate void RenameDelegate(string oldName, string newName);

	private const string DYNAMIC_OUT_STR = "DynamicOutputParam";

	private const string DYNAMIC_IN_STR = "DynamicInputParam";

	private const string DYNAMIC_DISPLAY_STR = "DynamicDisplayParam";

	public static readonly string[] fTimeStamp = new string[4] { "fArrivalTimeStampLow", "fArrivalTimeStampHigh", "fLeaveTimeStampLow", "fLeaveTimeStampHigh" };

	internal string _StrModuleName;

	private string _ModuleDir;

	protected bool? _IsReady;

	private bool? isRunOK;

	private ImvsSdkDefine.IMVS_MODULE_INFO moduleInfo;

	internal Dictionary<int, SevIO> allIos = new Dictionary<int, SevIO>();

	internal Dictionary<int, SevIO> leafIOsWithoutTimeStamp = new Dictionary<int, SevIO>();

	// 界面参数表 / 运行参数表 / 二进制参数表：原厂都保存在服务端模块对象上。
	// 引擎侧（SevEngineWorld）现在是唯一数据源，客户端投影只转发，不再持有第二份，
	// 否则后端换数据源时会出现「改了一边、另一边还是旧值」。
	internal IDictionary<string, byte[]> UIParams => SevEngineWorld.Instance.UiParams(ID);

	internal IDictionary<string, string> ParamValues => SevEngineWorld.Instance.Params(ID);

	internal IDictionary<string, byte[]> ParamBinary => SevEngineWorld.Instance.BinaryParams(ID);

	internal Dictionary<int, SevIO> leafIOs = new Dictionary<int, SevIO>();

	private bool nextAndPreModules_IsLoaded = false;

	internal bool relateIO_IsLoaded = false;

	private int SubscribeCount = 0;

	internal bool isForbidden = false;

	internal bool bInitForbidden = true;

	private SevProcedure root = null;

	internal bool? isLoadFailed = false;

	internal bool initLoadState = false;

	internal int isSetCallBack = 0;

	protected internal bool disposedValue = false;

	internal bool IsOnDispose = false;

	private Dictionary<string, object> ExternPathStartNodes = new Dictionary<string, object>();

	/// <summary>
	/// 用户数据，UserData[KeyName] = null时，删除该key
	/// </summary>
	private UserData _userData = new UserData();

	/// <summary>
	/// CH: 内部参数 | EN: Internal Param
	/// </summary>
	private ModuleParam _params = new ModuleParam();

	private bool outputs_IsLoaded = false;

	private bool inputs_IsLoaded = false;

	protected bool IsParastic = false;

	protected SevModule HostModule = null;

	internal uint executeCount;

	private float moduleTime;

	private float algorithmTime;

	private bool configAvailable = true;

	internal SevModuleCollection<SevModule> _NextModules = new SevModuleCollection<SevModule>();

	private ObservableCollection<IndexData> _SourceIndexList = new ObservableCollection<IndexData>();

	private ObservableCollection<IndexData> _TargetIndexList = new ObservableCollection<IndexData>();

	private bool reportResultEnable = false;

	private object position;

	internal bool isRunning = false;

	private static Dictionary<uint, uint> HasInserted = new Dictionary<uint, uint>();

	private const string GUIDKey = "GUID";

	/// <summary>
	/// @~chinese 模块结果内存管理类型 @~english Module Result Memory Type
	/// </summary>
	public ModuResultMemoryTypeEnum ModuResultMemType = ModuResultMemoryTypeEnum.Memory_Deep_Copy;

	/// <summary>
	/// 保留上次结果：为 true 时，本轮执行失败不覆盖结果缓存、也不推送回调（原厂 IMVS_KeepModuleLastResult）。
	/// 节点状态条与耗时仍然照常上报，只有「结果内容」保持不变。
	/// </summary>
	public bool KeepLastResult { get; set; }

	/// <summary>
	/// 本轮结果状态自报（原厂 <c>nModuleStatus</c> / <c>ModuStatus</c>）。
	/// null = 未自报，由执行引擎按「执行是否异常」决定（1/0）。
	/// 工具在正常返回后按自身判据设置（原厂 <c>LimitJudge</c> 语义：执行过程正常、结果判 NG），
	/// 引擎据此把模块状态与 <c>ModuStatus</c> 端口写成 NG，而 <c>nModuProcessStatus</c> 仍为正常。
	/// 每轮开始由引擎清回 null，避免上一轮判定残留。
	/// </summary>
	public bool? ReportedResultOk { get; protected set; }

	private int SyncBindingFlag = 0;

	private int MaxConnecion { get; set; } = int.MaxValue;

	internal bool IsActive { get; set; }

	public SevProcedure Root
	{
		get
		{
			if (root == null)
			{
				object obj = Parent;
				while (obj != null && !(obj is SevProcedure))
				{
					obj = (obj as SevFrameTreeBase)?.Parent;
				}
				root = obj as SevProcedure;
			}
			return root;
		}
	}

	/// <summary>
	/// 模块id
	/// </summary>
	public virtual uint ID
	{
		get
		{
			return moduleInfo.nNodeID;
		}
		set
		{
			if (value != moduleInfo.nNodeID)
			{
				moduleInfo.nNodeID = value;
			}
		}
	}

	public override string GUID => guid;

	/// <summary>
	/// 模块显示名称
	/// </summary>
	public override string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (!(name != value))
			{
				return;
			}
			ServerSDKManager.serverSDKManager.mModuleManager.SetModuDisplayName(ID, value);
			string fullName = FullName;
			string text = name;
			name = value;
			foreach (SevModule preModule in PreModules)
			{
				byte[] value2 = preModule.UserData["SourceIndex" + text];
				byte[] value3 = preModule.UserData["TargetIndex" + text];
				preModule.UserData["SourceIndex" + text] = null;
				preModule.UserData["TargetIndex" + text] = null;
				preModule.UserData["SourceIndex" + name] = value2;
				preModule.UserData["TargetIndex" + name] = value3;
			}
			NotifyNameChangedToParent(text);
			OnPropertyChanged("Name");
			((ISevSolution)SevSolution.Instance).OnModuleActionChanged("ReName", fullName, FullName);
		}
	}

	public override string FullName => base.FullName;

	public override string FullGUID => base.FullGUID;

	/// <summary>
	/// 模块名称
	/// </summary>
	public virtual string StrModuleName
	{
		get
		{
			if (_StrModuleName == null)
			{
				_StrModuleName = ((moduleInfo.strModuleName == null) ? null : SunEyeVision.Util.StringUtil.UTF8GetString(moduleInfo.strModuleName));
			}
			return _StrModuleName;
		}
		set
		{
			this.SetProperty(ref _StrModuleName, value, "StrModuleName");
		}
	}

	/// <summary>
	/// 模块订阅是否已完成
	/// </summary>
	public virtual bool? IsReady
	{
		get
		{
			if (!_IsReady.HasValue)
			{
				byte[] array = UserData["IsReady"];
				if (array != null)
				{
					_IsReady = array[0] == 1;
				}
			}
			return _IsReady;
		}
		set
		{
			if (_IsReady != value)
			{
				_IsReady = value;
				if (!value.HasValue)
				{
					UserData["IsReady"] = null;
				}
				else
				{
					UserData["IsReady"] = ((!_IsReady.Value) ? new byte[1] : new byte[1] { 1 });
				}
				NotifyReadyStateToParent();
				OnPropertyChanged("IsReady");
			}
		}
	}

	/// <summary>
	/// 执行是否ok
	/// </summary>
	public bool? IsRunOK
	{
		get
		{
			return isRunOK;
		}
		set
		{
			this.SetProperty(ref isRunOK, value, "IsRunOK");
		}
	}

	public virtual UserData UserData => _userData;

	private UserData InnerUserData { get; } = new UserData
	{
		isUsedForDynamicUIParam = true
	};

	IUserData ISevModule.InnerUserData => InnerUserData;

	public ModuleParam Params => _params;

	/// <summary>
	/// 模块运行参数管理
	/// </summary>
	public SevParamSubManager ParamSubManager { get; private set; }

	private SevIOCollection _Inputs { get; set; } = new SevIOCollection();

	private SevIOCollection _Outputs { get; set; } = new SevIOCollection();

	public virtual SevIOCollection Outputs
	{
		get
		{
			if (!outputs_IsLoaded)
			{
				if (!SevSolution.IsLoading)
				{
					outputs_IsLoaded = true;
					int num = InitOutputDynamicIO();
					if (num != 0)
					{
						outputs_IsLoaded = false;
					}
				}
				else
				{
					LogHelper.Error("未加载完成方案，禁止访问模块输入输出" + new StackTrace().ToString());
				}
			}
			return _Outputs;
		}
		set
		{
			_Outputs = value;
		}
	}

	public virtual SevIOCollection Inputs
	{
		get
		{
			if (!inputs_IsLoaded)
			{
				if (!SevSolution.IsLoading)
				{
					inputs_IsLoaded = true;
					int num = InitInputDynamicIO();
					if (num != 0)
					{
						outputs_IsLoaded = false;
					}
				}
				else
				{
					LogHelper.Error("未加载完成方案，禁止访问模块输入输出" + new StackTrace().ToString());
				}
			}
			return _Inputs;
		}
		set
		{
			_Inputs = value;
		}
	}

	public virtual bool IsContainsModel => false;

	public virtual bool IsGlobalModu => false;

	public virtual bool IsDynamicModu => false;

	public virtual bool IsConfigTriggerSaveModel => false;

	public virtual bool NeedConfirm { get; set; } = false;

	/// <summary>
	/// 是否叠加循环内的值
	/// </summary>
	public virtual bool NeedMergeValueInLoop => true;

	public virtual bool IsImportProcess => false;

	/// <summary>
	/// 流程执行次数
	/// </summary>
	public virtual uint ExecuteCount
	{
		get
		{
			return executeCount;
		}
		set
		{
			this.SetProperty(ref executeCount, value, "ExecuteCount");
		}
	}

	/// <summary>
	/// 模块耗时
	/// </summary>
	public float ModuleTime
	{
		get
		{
			return moduleTime;
		}
		set
		{
			this.SetProperty(ref moduleTime, value, "ModuleTime");
		}
	}

	/// <summary>
	/// 流程执行时间
	/// </summary>
	public virtual float ProcessTime
	{
		get
		{
			if (((ISevFrameBase)this).GetParent<SevProcedure>() != null)
			{
				return ((ISevFrameBase)this).GetParent<SevProcedure>().ProcessTime;
			}
			return 0f;
		}
		internal set
		{
			OnPropertyChanged("ProcessTime");
		}
	}

	/// <summary>
	/// 算法耗时
	/// </summary>
	public float AlgorithmTime
	{
		get
		{
			return algorithmTime;
		}
		set
		{
			this.SetProperty(ref algorithmTime, value, "AlgorithmTime");
		}
	}

	/// <summary>
	/// 权限
	/// 打开配置界面
	/// </summary>
	public bool ConfigAvailable
	{
		get
		{
			try
			{
				byte[] array = UserData["ConfigAvailable"];
				if (array != null)
				{
					configAvailable = ExternalCallHelper.BytesToStruct<bool>(array, 0, array.Length);
				}
			}
			catch (SevCoreException ex)
			{
				string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
				text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
				LogHelper.Error("ConfigAvailable get error:" + text);
				return false;
			}
			return configAvailable;
		}
		set
		{
			if (value != configAvailable)
			{
				this.SetProperty(ref configAvailable, value, "ConfigAvailable");
				try
				{
					UserData["ConfigAvailable"] = ExternalCallHelper.StructToBytes(value);
				}
				catch (SevCoreException ex)
				{
					string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
					text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
					LogHelper.Error("ConfigAvailable set error:" + text);
				}
			}
		}
	}

	/// <summary>
	/// 配置界面打开前检查，密码校验或者模块需要打开前初始化的内容
	/// </summary>
	public virtual bool ConfigCheck => true;

	internal SevModuleCollection<SevModule> NextModules
	{
		get
		{
			if (!nextAndPreModules_IsLoaded)
			{
				nextAndPreModules_IsLoaded = true;
				LoadNextAndPreModules();
			}
			return _NextModules;
		}
		set
		{
			this.SetProperty(ref _NextModules, value, "NextModules");
		}
	}

	private SevModuleCollection<SevModule> _PreModules { get; set; } = new SevModuleCollection<SevModule>();

	internal SevModuleCollection<SevModule> PreModules
	{
		get
		{
			if (!nextAndPreModules_IsLoaded)
			{
				nextAndPreModules_IsLoaded = true;
				LoadNextAndPreModules();
			}
			return _PreModules;
		}
		set
		{
			this.SetProperty(ref _NextModules, value, "PreModules");
		}
	}

	internal ObservableCollection<IndexData> SourceIndexList => _SourceIndexList;

	internal ObservableCollection<IndexData> TargetIndexList => _TargetIndexList;

	/// <summary>
	/// 结果回调使能
	/// </summary>
	public virtual bool ReportResultEnable
	{
		get
		{
			return reportResultEnable;
		}
		internal set
		{
			if (IsActive && reportResultEnable != value)
			{
				if (value)
				{
					RefreshResult();
				}
				reportResultEnable = value;
				((ISevSolution)SevSolution.Instance).ResetAllModulesCallBackStatus();
			}
		}
	}

	/// <summary>
	/// 是否加载失败
	/// </summary>
	public virtual bool? IsLoadFailed
	{
		get
		{
			if (!initLoadState)
			{
				try
				{
					uint nEnableFlag = 1u;
					ServerSDKManager.serverSDKManager.mModuleManager.GetModuleFailedState(ID, ref nEnableFlag);
					switch (nEnableFlag)
					{
					case 1u:
						isLoadFailed = false;
						break;
					case 0u:
						isLoadFailed = true;
						break;
					case 2u:
						isLoadFailed = null;
						break;
					}
				}
				catch (SevCoreException ex)
				{
					LogHelper.Error(FullName + " Get IsForbidden Error: " + ex.errorMessage);
				}
				catch (Exception ex2)
				{
					LogHelper.Error(FullName + " Get IsForbidden Error: " + ex2.Message);
				}
				initLoadState = true;
			}
			return isLoadFailed;
		}
		set
		{
			if (!IsActive)
			{
				OnPropertyChanged("IsLoadFailed");
			}
			else if (isLoadFailed != value)
			{
				isLoadFailed = value;
				NotifyReadyStateToParent();
				OnPropertyChanged("IsLoadFailed");
			}
		}
	}

	/// <summary>
	/// 是否禁用
	/// </summary>
	public virtual bool IsForbidden
	{
		get
		{
			if (bInitForbidden)
			{
				try
				{
					uint nEnableFlag = 1u;
					ServerSDKManager.serverSDKManager.mModuleManager.GetModuleState(ID, ref nEnableFlag);
					isForbidden = nEnableFlag == 0;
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
			if (!IsActive)
			{
				OnPropertyChanged("IsForbidden");
			}
			else if (isForbidden != value)
			{
				try
				{
					ServerSDKManager.serverSDKManager.mModuleManager.EnableModule(ID, (!value) ? 1u : 0u);
					isForbidden = value;
					NotifyReadyStateToParent();
					OnPropertyChanged("IsForbidden");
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
	}

	/// <summary>
	/// 模块位置
	/// </summary>
	public virtual object Position
	{
		get
		{
			return position;
		}
		set
		{
			if (!GetEqualPoint(position, value))
			{
				position = value;
				OnPropertyChanged("Position");
			}
		}
	}

	/// <summary>
	/// 执行标志位
	/// </summary>
	public virtual bool IsRunning
	{
		get
		{
			return isRunning;
		}
		internal set
		{
			if (this.SetProperty(ref isRunning, value, "IsRunning"))
			{
				(this as SevModuleSet)?.SetGlobalRunState(value);
				(Parent as ModelBase)?.OnPropertyChanged("IsRunning");
				if (!(Parent is SevSolution))
				{
					SevSolution.Instance.OnPropertyChanged("IsRunning");
				}
			}
		}
	}

	/// <summary>
	/// 连续运行 | 停止执行标志
	/// </summary>
	public virtual bool ContinuousRunEnable
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override string UniqueName => Name;

	public override string UniqueGUID => GUID;

	uint ISevModule.ModuleType => moduleInfo.nModuleType;

	bool ISevRun.RunEnable
	{
		get
		{
			if (((ISevFrameBase)this).GetParent<ISevProcedure>() is SevIndependentProcedure)
			{
				return false;
			}
			return true;
		}
	}

	bool ISevRun.IsRunning
	{
		get
		{
			int result;
			if (!isRunning)
			{
				SevProcedure sevProcedure = Root;
				if (sevProcedure == null || !sevProcedure.IsRunning)
				{
					result = (((ISevSolution)SevSolution.Instance).IsContinuousSelfExecute ? 1 : 0);
					goto IL_002a;
				}
			}
			result = 1;
			goto IL_002a;
			IL_002a:
			return (byte)result != 0;
		}
	}

	/// <summary>
	/// 模块所在路径
	/// </summary>
	string ISevModule.ModuleDir
	{
		get
		{
			if (_ModuleDir == null)
			{
				if (SevSolution.ModulePathList != null && SevSolution.ModulePathList.ContainsKey(StrModuleName))
				{
					_ModuleDir = SevSolution.ModulePathList[StrModuleName];
				}
				else
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(CurrentPathHelper.Instance.GetCurrentPath() + "\\Module(sp)\\x64");
					DirectoryInfo[] directories = directoryInfo.GetDirectories();
					foreach (DirectoryInfo directoryInfo2 in directories)
					{
						if ((from p in directoryInfo2.GetDirectories()
							select p.Name).Contains(StrModuleName))
						{
							_ModuleDir = directoryInfo2.FullName + "\\" + StrModuleName;
							SevSolution.ModulePathList?.TryAdd(StrModuleName, _ModuleDir);
							break;
						}
					}
				}
			}
			return _ModuleDir;
		}
	}

	IUserData ISevModule.UserData => UserData;

	IParamsConfig ISevModule.Params => Params;

	bool ISevModule.IsActive
	{
		get
		{
			return IsActive;
		}
		set
		{
			IsActive = value;
		}
	}

	/// <summary>
	/// 最大连接数
	/// </summary>
	int ISevModule.MaxConnecion => MaxConnecion;

	ISevModuleSet ISevModule.Root => Root;

	IList ISevModule.Inputs => Inputs;

	IList ISevModule.Outputs => Outputs;

	IList ISevModule.SourceIndexs => SourceIndexList;

	IList ISevModule.TargetIndexs => TargetIndexList;

	IList ISevModule.PreModules => PreModules;

	IList ISevModule.NextModules => NextModules;

	string ISevModule.ModuleTypeName => StrModuleName ?? (GetType().Name.EndsWith("Tool") ? GetType().Name.Remove(GetType().Name.Length - 4) : GetType().Name);

	int ISevModule.SubscribeCount
	{
		get
		{
			return SubscribeCount;
		}
		set
		{
			if (SubscribeCount != value)
			{
				int subscribeCount = SubscribeCount;
				SubscribeCount = value;
				if (subscribeCount == 0 && SubscribeCount == 1)
				{
					ReportResultEnable = true;
				}
				if (subscribeCount == 1 && SubscribeCount == 0)
				{
					ReportResultEnable = false;
				}
			}
		}
	}

	bool ISevModule.IsOnDispose => IsOnDispose;

	public IList FrontModules => GetFrontParamItems();

	byte[] IUserData.this[string key]
	{
		get
		{
			return UserData?[key];
		}
		set
		{
			UserData[key] = value;
		}
	}

	public bool IsEmpty { get; set; } = true;

	protected internal virtual bool IsGression => false;

	/// <summary>
	/// 模块保存加载路径
	/// </summary>
	public string ModuleFilePath { get; internal set; }

	/// <summary>
	/// 模块密码(内部使用)
	/// </summary>
	internal string ModuleFilePassword { get; set; }

	Dictionary<string, byte[]> IParamsOperator.ParamsDictionary { get; set; } = new Dictionary<string, byte[]>();

	string IParamsConfig.XmlPath
	{
		get
		{
			return Params.XmlPath;
		}
		set
		{
			Params.XmlPath = value;
		}
	}

	uint IParamsConfig.TimeOut
	{
		get
		{
			return Params.TimeOut;
		}
		set
		{
			Params.TimeOut = value;
		}
	}

	byte[] IUserBytesData.this[string key]
	{
		get
		{
			return ((IUserBytesData)Params)[key];
		}
		set
		{
			((IUserBytesData)Params)[key] = value;
		}
	}

	string IUserStringData.this[string key]
	{
		get
		{
			return ((IUserStringData)Params)[key];
		}
		set
		{
			((IUserStringData)Params)[key] = value;
		}
	}

	/// <summary>
	/// 模块结果回调（EventArgs为VMControls.Interface.ValueEventArgs类型，其中Value属性为模块结果结构体ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data）
	/// </summary>
	public event EventHandler ModuleResultCallBackArrived;

	private event EventHandler asyncModuleResultCallBackArrived;

	/// <summary>
	/// 异步回调，VM内部渲染使用
	/// </summary>
	event EventHandler ISevModule.AsyncModuleResultCallBackArrived
	{
		add
		{
			asyncModuleResultCallBackArrived += value;
		}
		remove
		{
			asyncModuleResultCallBackArrived -= value;
		}
	}

	public event EventHandler ModuleParamChanged;

	public ISevRangeImageData GetSevIORangeImageValue(SevIO io)
	{
		if (io.TypeName == "IMAGE")
		{
			SevDataType.SevRangeImageData sevRangeImageData = new SevDataType.SevRangeImageData();
			object obj = (io.Childs[0].Value as Array)?.GetValue(0);
			if (obj is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data)
			{
				sevRangeImageData.rangeData = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData(out var lenth);
				sevRangeImageData.rangeDataLenth = lenth;
				string intensityImageIoName = GetIntensityImageIoName(io.Parent as SevIO);
				sevRangeImageData.intensityImageData = GetSevIOImageValue(intensityImageIoName) as SevDataType.SevImageData;
				sevRangeImageData.rangeWidth = (int)(io.Childs[1].Value as Array).GetValue(0);
				sevRangeImageData.rangeHeight = (int)(io.Childs[2].Value as Array).GetValue(0);
				int rangeImageFormat = (int)(io.Childs[3].Value as Array).GetValue(0);
				sevRangeImageData.rangeImageFormat = rangeImageFormat;
				SevIO childIoByName;
				if ((childIoByName = GetChildIoByName(io.Parent as SevIO, ImageSource3DModuleType.RangeAttribute.ToString())) != null)
				{
					sevRangeImageData.xoffset = (int)(childIoByName.Childs[0].Value as Array).GetValue(0);
					sevRangeImageData.yoffset = (int)(childIoByName.Childs[1].Value as Array).GetValue(0);
					sevRangeImageData.zoffset = (int)(childIoByName.Childs[2].Value as Array).GetValue(0);
					sevRangeImageData.xscale = (float)(childIoByName.Childs[3].Value as Array).GetValue(0);
					sevRangeImageData.yscale = (float)(childIoByName.Childs[4].Value as Array).GetValue(0);
					sevRangeImageData.zscale = (float)(childIoByName.Childs[5].Value as Array).GetValue(0);
				}
				return sevRangeImageData;
			}
			return null;
		}
		throw ThrowTypeOfIOError();
	}

	/// <summary>
	/// 获取IO3D图像值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public ISev3DImageData GetSevIO3DImageValue(string sevIOName)
	{
		if (GetIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "IMAGE3D")
			{
				SevDataType.Sev3DImageData sev3DImageData = new SevDataType.Sev3DImageData();
				int num = (int)(io.Childs[0].Value as Array)?.GetValue(0);
				int num2 = num;
				if (num2 == 7)
				{
					sev3DImageData.rangeImageData = GetSevIORangeImageValue(io.Childs[1].Name) as SevDataType.SevRangeImageData;
					return sev3DImageData;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw ThrowNotFindIOError();
	}

	/// <summary>
	/// 获取IO深度图像值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public ISevRangeImageData GetSevIORangeImageValue(string sevIOName)
	{
		if (GetIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "IMAGE")
			{
				SevDataType.SevRangeImageData sevRangeImageData = new SevDataType.SevRangeImageData();
				object obj = (io.Childs[0].Value as Array)?.GetValue(0);
				if (obj is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data)
				{
					if (!string.IsNullOrEmpty(iMVS_MODULE_CHUNK_VALUE_EX_Data.MemoryAddress))
					{
						iMVS_MODULE_CHUNK_VALUE_EX_Data.IsMemory = true;
					}
					sevRangeImageData.rangeData = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData(out var lenth);
					sevRangeImageData.rangeDataLenth = lenth;
					string intensityImageIoName = GetIntensityImageIoName(io.Parent as SevIO);
					sevRangeImageData.intensityImageData = GetSevIOImageValue(intensityImageIoName) as SevDataType.SevImageData;
					sevRangeImageData.rangeWidth = (int)(io.Childs[1].Value as Array).GetValue(0);
					sevRangeImageData.rangeHeight = (int)(io.Childs[2].Value as Array).GetValue(0);
					int rangeImageFormat = (int)(io.Childs[3].Value as Array).GetValue(0);
					sevRangeImageData.rangeImageFormat = rangeImageFormat;
					SevIO childIoByName;
					if ((childIoByName = GetChildIoByName(io.Parent as SevIO, ImageSource3DModuleType.RangeAttribute.ToString())) != null)
					{
						sevRangeImageData.xoffset = (int)(childIoByName.Childs[0].Value as Array).GetValue(0);
						sevRangeImageData.yoffset = (int)(childIoByName.Childs[1].Value as Array).GetValue(0);
						sevRangeImageData.zoffset = (int)(childIoByName.Childs[2].Value as Array).GetValue(0);
						sevRangeImageData.xscale = (float)(childIoByName.Childs[3].Value as Array).GetValue(0);
						sevRangeImageData.yscale = (float)(childIoByName.Childs[4].Value as Array).GetValue(0);
						sevRangeImageData.zscale = (float)(childIoByName.Childs[5].Value as Array).GetValue(0);
					}
					return sevRangeImageData;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw ThrowNotFindIOError();
	}

	/// <summary>
	/// 获取IO RGB图像值
	/// </summary>
	/// <param name="vmIOName"></param>
	/// <returns></returns>
	public SevDataType.RgbdImageData GetSevIORgbdImageValue(string sevIOName)
	{
		if (GetIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "IMAGE")
			{
				SevDataType.RgbdImageData rgbdImageData = new SevDataType.RgbdImageData();
				object obj = (io.Childs[0].Value as Array)?.GetValue(0);
				if (obj is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data)
				{
					rgbdImageData.RangeData = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData(out var lenth);
					rgbdImageData.RangeDataLenth = lenth;
					rgbdImageData.RangeWidth = (int)(io.Childs[1].Value as Array).GetValue(0);
					rgbdImageData.RangeHeight = (int)(io.Childs[2].Value as Array).GetValue(0);
					int rangeImageFormat = (int)(io.Childs[3].Value as Array).GetValue(0);
					rgbdImageData.RangeImageFormat = rangeImageFormat;
					SevIO childIoByName;
					if ((childIoByName = GetChildIoByName(io.Parent as SevIO, ImageSource3DModuleType.RangeAttribute.ToString())) != null)
					{
						rgbdImageData.Xoffset = (int)(childIoByName.Childs[0].Value as Array).GetValue(0);
						rgbdImageData.Yoffset = (int)(childIoByName.Childs[1].Value as Array).GetValue(0);
						rgbdImageData.Zoffset = (int)(childIoByName.Childs[2].Value as Array).GetValue(0);
						rgbdImageData.Xscale = (float)(childIoByName.Childs[3].Value as Array).GetValue(0);
						rgbdImageData.Yscale = (float)(childIoByName.Childs[4].Value as Array).GetValue(0);
						rgbdImageData.Zscale = (float)(childIoByName.Childs[5].Value as Array).GetValue(0);
					}
					rgbdImageData.RgbImageData = GetSevIOImageValue(ImageSource3DModuleType.RGBDRgbImageData.ToString()) as SevDataType.SevImageData;
					rgbdImageData.CameraIntrinsicParam = new SevDataType.CameraIntrinsicParam
					{
						Depth2rgbMatrix = new double[16],
						RgbCamMatrix = new double[9],
						DepthDisCoeffs = new double[5],
						RgbDisCoeffs = new double[5]
					};
					if (GetIOByName("Depth2Rgb", out var io2))
					{
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[0] = (double)(io2.Childs[0].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[1] = (double)(io2.Childs[1].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[2] = (double)(io2.Childs[2].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[3] = (double)(io2.Childs[3].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[4] = (double)(io2.Childs[4].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[5] = (double)(io2.Childs[5].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[6] = (double)(io2.Childs[6].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[7] = (double)(io2.Childs[7].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[8] = (double)(io2.Childs[8].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[9] = (double)(io2.Childs[9].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[10] = (double)(io2.Childs[10].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[11] = (double)(io2.Childs[11].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[12] = (double)(io2.Childs[12].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[13] = (double)(io2.Childs[13].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[14] = (double)(io2.Childs[14].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.Depth2rgbMatrix[15] = (double)(io2.Childs[15].Value as Array).GetValue(0);
					}
					if (GetIOByName("RgbCamMatrix", out var io3))
					{
						rgbdImageData.CameraIntrinsicParam.RgbCamMatrix[0] = (double)(io3.Childs[0].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbCamMatrix[1] = (double)(io3.Childs[1].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbCamMatrix[2] = (double)(io3.Childs[2].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbCamMatrix[3] = (double)(io3.Childs[3].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbCamMatrix[4] = (double)(io3.Childs[4].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbCamMatrix[5] = (double)(io3.Childs[5].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbCamMatrix[6] = (double)(io3.Childs[6].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbCamMatrix[7] = (double)(io3.Childs[7].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbCamMatrix[8] = (double)(io3.Childs[8].Value as Array).GetValue(0);
					}
					if (GetIOByName("RgbDisCoeffs", out var io4))
					{
						rgbdImageData.CameraIntrinsicParam.RgbDisCoeffs[0] = (double)(io4.Childs[0].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbDisCoeffs[1] = (double)(io4.Childs[1].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbDisCoeffs[2] = (double)(io4.Childs[2].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbDisCoeffs[3] = (double)(io4.Childs[3].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.RgbDisCoeffs[4] = (double)(io4.Childs[4].Value as Array).GetValue(0);
					}
					if (GetIOByName("DepthDisCoeffs", out var io5))
					{
						rgbdImageData.CameraIntrinsicParam.DepthDisCoeffs[0] = (double)(io5.Childs[0].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.DepthDisCoeffs[1] = (double)(io5.Childs[1].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.DepthDisCoeffs[2] = (double)(io5.Childs[2].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.DepthDisCoeffs[3] = (double)(io5.Childs[3].Value as Array).GetValue(0);
						rgbdImageData.CameraIntrinsicParam.DepthDisCoeffs[4] = (double)(io5.Childs[4].Value as Array).GetValue(0);
					}
					return rgbdImageData;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw ThrowNotFindIOError();
	}

	/// <summary>
	/// 获取IO 点云图数据
	/// </summary>
	/// <param name="PointcloudParam"></param>
	/// <returns></returns>
	public PointCloudImageData GetSevIOPointCloudImageValue(GetIOPointCloudDataParam PointcloudParam)
	{
		ImageData imageData = new PointCloudImageData();
		ImageData imageData2 = new ImageData();
		if (GetIOByName(PointcloudParam.PcdInputImageData, out var io))
		{
			if (!(io.TypeName == "IMAGE"))
			{
				throw ThrowTypeOfIOError();
			}
			object obj = (io.Childs[0].Value as Array)?.GetValue(0);
			if (obj is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data)
			{
				PointcloudParam.PointMemoryPtr = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData(out var lenth);
				if (!string.IsNullOrEmpty(iMVS_MODULE_CHUNK_VALUE_EX_Data.MemoryAddress))
				{
					imageData2.MemoryAddress = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetRealMemoryAddress();
				}
				imageData2.ImageBuffer = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData();
				imageData2.Size = lenth;
				imageData2.NeedConvertColor = true;
				imageData2.Width = (int)(io.Childs[1].Value as Array).GetValue(0);
				imageData2.Height = (int)(io.Childs[2].Value as Array).GetValue(0);
				int num = (int)(io.Childs[3].Value as Array).GetValue(0);
				imageData2.PixelFormat = ImageData.GetPixelFormatByProtocol((uint)num);
				imageData2.DetailedPixelFormat = (uint)num;
			}
		}
		ImageData imageData3 = new ImageData();
		if (GetIOByName(PointcloudParam.NormalsInputImageData, out var io2))
		{
			if (!(io2.TypeName == "IMAGE"))
			{
				throw ThrowTypeOfIOError();
			}
			object obj2 = (io2.Childs[0].Value as Array)?.GetValue(0);
			if (obj2 is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data2)
			{
				PointcloudParam.NormalMemoryPtr = iMVS_MODULE_CHUNK_VALUE_EX_Data2.GetData(out var lenth2);
				if (!string.IsNullOrEmpty(iMVS_MODULE_CHUNK_VALUE_EX_Data2.MemoryAddress))
				{
					imageData3.MemoryAddress = iMVS_MODULE_CHUNK_VALUE_EX_Data2.GetRealMemoryAddress();
				}
				imageData3.ImageBuffer = iMVS_MODULE_CHUNK_VALUE_EX_Data2.GetData();
				imageData3.Size = lenth2;
				imageData3.NeedConvertColor = true;
				imageData3.Width = (int)(io2.Childs[1].Value as Array).GetValue(0);
				imageData3.Height = (int)(io2.Childs[2].Value as Array).GetValue(0);
				int num2 = (int)(io2.Childs[3].Value as Array).GetValue(0);
				imageData3.PixelFormat = ImageData.GetPixelFormatByProtocol((uint)num2);
				imageData3.DetailedPixelFormat = (uint)num2;
			}
		}
		PointcloudParam.PcdExtInfo = new PcdExtinfoF32();
		if (GetIOByName(PointcloudParam.ExtInfo, out var io3))
		{
			if (!(io3.TypeName == "PCDEXTINFO"))
			{
				throw ThrowTypeOfIOError();
			}
			foreach (SevIO child in io3.Childs)
			{
				if (child.Name.Equals("ExtInfoData"))
				{
					PointcloudParam.PcdExtInfo.CoorType = Convert.ToInt32(GetValue(child.Childs[0].Value));
					PointcloudParam.PcdExtInfo.flag_size = Convert.ToInt32(GetValue(child.Childs[1].Value));
					PointcloudParam.PcdExtInfo.length = (float)GetValue(child.Childs[2].Value);
					PointcloudParam.PcdExtInfo.width = (float)GetValue(child.Childs[3].Value);
					PointcloudParam.PcdExtInfo.flag_height = Convert.ToInt32(GetValue(child.Childs[4].Value));
					PointcloudParam.PcdExtInfo.height = (float)GetValue(child.Childs[5].Value);
					PointcloudParam.PcdExtInfo.flag_area = Convert.ToInt32(GetValue(child.Childs[6].Value));
					PointcloudParam.PcdExtInfo.area = (float)GetValue(child.Childs[7].Value);
					PointcloudParam.PcdExtInfo.flag_density = Convert.ToInt32(GetValue(child.Childs[8].Value));
					PointcloudParam.PcdExtInfo.density = (float)GetValue(child.Childs[9].Value);
					PointcloudParam.PcdExtInfo.flag_volume = Convert.ToInt32(GetValue(child.Childs[10].Value));
					PointcloudParam.PcdExtInfo.volume = (float)GetValue(child.Childs[11].Value);
				}
				if (child.Name.Equals("FlagCenter"))
				{
					PointcloudParam.PcdExtInfo.flag_center = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("Center"))
				{
					PointcloudParam.PcdExtInfo.center.X = (float)GetValue(child.Childs[0].Value);
					PointcloudParam.PcdExtInfo.center.Y = (float)GetValue(child.Childs[1].Value);
					PointcloudParam.PcdExtInfo.center.Z = (float)GetValue(child.Childs[2].Value);
				}
				if (child.Name.Equals("FlagCvx"))
				{
					PointcloudParam.PcdExtInfo.flag_cvx = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("CvxHull"))
				{
					PointcloudParam.PcdExtInfo.cvx_hull[0].X = (float)GetValue(child.Childs[0].Childs[0].Value);
					PointcloudParam.PcdExtInfo.cvx_hull[0].Y = (float)GetValue(child.Childs[0].Childs[1].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[0].Z = (float)GetValue(child.Childs[0].Childs[2].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[1].X = (float)GetValue(child.Childs[0].Childs[3].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[1].Y = (float)GetValue(child.Childs[0].Childs[4].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[1].Z = (float)GetValue(child.Childs[0].Childs[5].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[2].X = (float)GetValue(child.Childs[0].Childs[6].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[2].Y = (float)GetValue(child.Childs[0].Childs[7].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[2].Z = (float)GetValue(child.Childs[0].Childs[8].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[3].X = (float)GetValue(child.Childs[0].Childs[9].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[3].Y = (float)GetValue(child.Childs[0].Childs[10].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[3].Z = (float)GetValue(child.Childs[0].Childs[11].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[4].X = (float)GetValue(child.Childs[0].Childs[12].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[4].Y = (float)GetValue(child.Childs[0].Childs[13].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[4].Z = (float)GetValue(child.Childs[0].Childs[14].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[5].X = (float)GetValue(child.Childs[0].Childs[15].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[5].Y = (float)GetValue(child.Childs[0].Childs[16].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[5].Z = (float)GetValue(child.Childs[0].Childs[17].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[6].X = (float)GetValue(child.Childs[0].Childs[18].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[6].Y = (float)GetValue(child.Childs[0].Childs[19].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[6].Z = (float)GetValue(child.Childs[0].Childs[20].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[7].X = (float)GetValue(child.Childs[0].Childs[21].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[7].Y = (float)GetValue(child.Childs[0].Childs[22].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[7].Z = (float)GetValue(child.Childs[0].Childs[23].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[8].X = (float)GetValue(child.Childs[1].Childs[0].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[8].Y = (float)GetValue(child.Childs[1].Childs[1].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[8].Z = (float)GetValue(child.Childs[1].Childs[2].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[9].X = (float)GetValue(child.Childs[1].Childs[3].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[9].Y = (float)GetValue(child.Childs[1].Childs[4].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[9].Z = (float)GetValue(child.Childs[1].Childs[5].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[10].X = (float)GetValue(child.Childs[1].Childs[6].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[10].Y = (float)GetValue(child.Childs[1].Childs[7].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[10].Z = (float)GetValue(child.Childs[1].Childs[8].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[11].X = (float)GetValue(child.Childs[1].Childs[9].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[11].Y = (float)GetValue(child.Childs[1].Childs[10].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[11].Z = (float)GetValue(child.Childs[1].Childs[11].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[12].X = (float)GetValue(child.Childs[1].Childs[12].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[12].Y = (float)GetValue(child.Childs[1].Childs[13].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[12].Z = (float)GetValue(child.Childs[1].Childs[14].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[13].X = (float)GetValue(child.Childs[1].Childs[15].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[13].Y = (float)GetValue(child.Childs[1].Childs[16].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[13].Z = (float)GetValue(child.Childs[1].Childs[17].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[14].X = (float)GetValue(child.Childs[1].Childs[18].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[14].Y = (float)GetValue(child.Childs[1].Childs[19].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[14].Z = (float)GetValue(child.Childs[1].Childs[20].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[15].X = (float)GetValue(child.Childs[1].Childs[21].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[15].Y = (float)GetValue(child.Childs[1].Childs[22].Value as Array);
					PointcloudParam.PcdExtInfo.cvx_hull[15].Z = (float)GetValue(child.Childs[1].Childs[23].Value as Array);
				}
				if (child.Name.Equals("CvxPntNum"))
				{
					PointcloudParam.PcdExtInfo.cvx_pnt_num = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("FlagRect"))
				{
					PointcloudParam.PcdExtInfo.flag_rect = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("RectPt"))
				{
					PointcloudParam.PcdExtInfo.rect_pt[0].X = (float)GetValue(child.Childs[0].Value);
					PointcloudParam.PcdExtInfo.rect_pt[0].Y = (float)GetValue(child.Childs[1].Value);
					PointcloudParam.PcdExtInfo.rect_pt[0].Z = (float)GetValue(child.Childs[2].Value);
					PointcloudParam.PcdExtInfo.rect_pt[1].X = (float)GetValue(child.Childs[3].Value);
					PointcloudParam.PcdExtInfo.rect_pt[1].Y = (float)GetValue(child.Childs[4].Value);
					PointcloudParam.PcdExtInfo.rect_pt[1].Z = (float)GetValue(child.Childs[5].Value);
					PointcloudParam.PcdExtInfo.rect_pt[2].X = (float)GetValue(child.Childs[6].Value);
					PointcloudParam.PcdExtInfo.rect_pt[2].Y = (float)GetValue(child.Childs[7].Value);
					PointcloudParam.PcdExtInfo.rect_pt[2].Z = (float)GetValue(child.Childs[8].Value);
					PointcloudParam.PcdExtInfo.rect_pt[3].X = (float)GetValue(child.Childs[9].Value);
					PointcloudParam.PcdExtInfo.rect_pt[3].Y = (float)GetValue(child.Childs[10].Value);
					PointcloudParam.PcdExtInfo.rect_pt[3].Z = (float)GetValue(child.Childs[11].Value);
				}
				if (child.Name.Equals("FlagRectRat"))
				{
					PointcloudParam.PcdExtInfo.flag_rect_rat = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("RectRat"))
				{
					PointcloudParam.PcdExtInfo.rect_rat = (float)GetValue(child.Value);
				}
				if (child.Name.Equals("FlagPlane"))
				{
					PointcloudParam.PcdExtInfo.flag_plane = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("PlaneCoe"))
				{
					PointcloudParam.PcdExtInfo.plane_coe.a = (float)GetValue(child.Childs[0].Value);
					PointcloudParam.PcdExtInfo.plane_coe.b = (float)GetValue(child.Childs[1].Value);
					PointcloudParam.PcdExtInfo.plane_coe.c = (float)GetValue(child.Childs[2].Value);
					PointcloudParam.PcdExtInfo.plane_coe.d = (float)GetValue(child.Childs[3].Value);
				}
				if (child.Name.Equals("FlagNormal"))
				{
					PointcloudParam.PcdExtInfo.flag_normal = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("PcdNormal"))
				{
					PointcloudParam.PcdExtInfo.pcd_normal.X = (float)GetValue(child.Childs[0].Value);
					PointcloudParam.PcdExtInfo.pcd_normal.Y = (float)GetValue(child.Childs[1].Value);
					PointcloudParam.PcdExtInfo.pcd_normal.Z = (float)GetValue(child.Childs[2].Value);
				}
				if (child.Name.Equals("FlagRange"))
				{
					PointcloudParam.PcdExtInfo.flag_range = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("Range"))
				{
					PointcloudParam.PcdExtInfo.range.min_x = (float)GetValue(child.Childs[0].Value);
					PointcloudParam.PcdExtInfo.range.min_y = (float)GetValue(child.Childs[1].Value);
					PointcloudParam.PcdExtInfo.range.min_z = (float)GetValue(child.Childs[2].Value);
					PointcloudParam.PcdExtInfo.range.max_x = (float)GetValue(child.Childs[3].Value);
					PointcloudParam.PcdExtInfo.range.max_y = (float)GetValue(child.Childs[4].Value);
					PointcloudParam.PcdExtInfo.range.max_z = (float)GetValue(child.Childs[5].Value);
				}
				if (child.Name.Equals("FlagBbox"))
				{
					PointcloudParam.PcdExtInfo.flag_bbox = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("Bbox"))
				{
					PointcloudParam.PcdExtInfo.bbox[0].X = (float)GetValue(child.Childs[0].Value);
					PointcloudParam.PcdExtInfo.bbox[0].Y = (float)GetValue(child.Childs[1].Value);
					PointcloudParam.PcdExtInfo.bbox[0].Z = (float)GetValue(child.Childs[2].Value);
					PointcloudParam.PcdExtInfo.bbox[1].X = (float)GetValue(child.Childs[3].Value);
					PointcloudParam.PcdExtInfo.bbox[1].Y = (float)GetValue(child.Childs[4].Value);
					PointcloudParam.PcdExtInfo.bbox[1].Z = (float)GetValue(child.Childs[5].Value);
					PointcloudParam.PcdExtInfo.bbox[2].X = (float)GetValue(child.Childs[6].Value);
					PointcloudParam.PcdExtInfo.bbox[2].Y = (float)GetValue(child.Childs[7].Value);
					PointcloudParam.PcdExtInfo.bbox[2].Z = (float)GetValue(child.Childs[8].Value);
					PointcloudParam.PcdExtInfo.bbox[3].X = (float)GetValue(child.Childs[9].Value);
					PointcloudParam.PcdExtInfo.bbox[3].Y = (float)GetValue(child.Childs[10].Value);
					PointcloudParam.PcdExtInfo.bbox[3].Z = (float)GetValue(child.Childs[11].Value);
					PointcloudParam.PcdExtInfo.bbox[4].X = (float)GetValue(child.Childs[12].Value);
					PointcloudParam.PcdExtInfo.bbox[4].Y = (float)GetValue(child.Childs[13].Value);
					PointcloudParam.PcdExtInfo.bbox[4].Z = (float)GetValue(child.Childs[14].Value);
					PointcloudParam.PcdExtInfo.bbox[5].X = (float)GetValue(child.Childs[15].Value);
					PointcloudParam.PcdExtInfo.bbox[5].Y = (float)GetValue(child.Childs[16].Value);
					PointcloudParam.PcdExtInfo.bbox[5].Z = (float)GetValue(child.Childs[17].Value);
					PointcloudParam.PcdExtInfo.bbox[6].X = (float)GetValue(child.Childs[18].Value);
					PointcloudParam.PcdExtInfo.bbox[6].Y = (float)GetValue(child.Childs[19].Value);
					PointcloudParam.PcdExtInfo.bbox[6].Z = (float)GetValue(child.Childs[20].Value);
					PointcloudParam.PcdExtInfo.bbox[7].X = (float)GetValue(child.Childs[21].Value);
					PointcloudParam.PcdExtInfo.bbox[7].Y = (float)GetValue(child.Childs[22].Value);
					PointcloudParam.PcdExtInfo.bbox[7].Z = (float)GetValue(child.Childs[23].Value);
				}
				if (child.Name.Equals("FlagIncircle"))
				{
					PointcloudParam.PcdExtInfo.flag_incircle = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("IncircleCenter"))
				{
					PointcloudParam.PcdExtInfo.incircle_center.X = (float)GetValue(child.Childs[0].Value);
					PointcloudParam.PcdExtInfo.incircle_center.Y = (float)GetValue(child.Childs[1].Value);
					PointcloudParam.PcdExtInfo.incircle_center.Z = (float)GetValue(child.Childs[2].Value);
				}
				if (child.Name.Equals("LongAxis"))
				{
					PointcloudParam.PcdExtInfo.long_axis = (float)GetValue(child.Value);
				}
				if (child.Name.Equals("ShortAxis"))
				{
					PointcloudParam.PcdExtInfo.short_axis = (float)GetValue(child.Value);
				}
				if (child.Name.Equals("FlagOutcircle"))
				{
					PointcloudParam.PcdExtInfo.flag_outcircle = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("OutcircleCenter"))
				{
					PointcloudParam.PcdExtInfo.outcircle_center.X = (float)GetValue(child.Childs[0].Value);
					PointcloudParam.PcdExtInfo.outcircle_center.Y = (float)GetValue(child.Childs[1].Value);
					PointcloudParam.PcdExtInfo.outcircle_center.Z = (float)GetValue(child.Childs[2].Value);
				}
				if (child.Name.Equals("OutcircleRadius"))
				{
					PointcloudParam.PcdExtInfo.outcircle_radius = (float)GetValue(child.Value);
				}
				if (child.Name.Equals("FlagPose"))
				{
					PointcloudParam.PcdExtInfo.flag_pose = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("Pose"))
				{
					PointcloudParam.PcdExtInfo.pose[0].RtmatX[0] = (float)GetValue(child.Childs[0].Value);
					PointcloudParam.PcdExtInfo.pose[0].RtmatX[1] = (float)GetValue(child.Childs[1].Value);
					PointcloudParam.PcdExtInfo.pose[0].RtmatX[2] = (float)GetValue(child.Childs[2].Value);
					PointcloudParam.PcdExtInfo.pose[0].RtmatX[3] = (float)GetValue(child.Childs[3].Value);
					PointcloudParam.PcdExtInfo.pose[1].RtmatX[0] = (float)GetValue(child.Childs[4].Value);
					PointcloudParam.PcdExtInfo.pose[1].RtmatX[1] = (float)GetValue(child.Childs[5].Value);
					PointcloudParam.PcdExtInfo.pose[1].RtmatX[2] = (float)GetValue(child.Childs[6].Value);
					PointcloudParam.PcdExtInfo.pose[1].RtmatX[3] = (float)GetValue(child.Childs[7].Value);
					PointcloudParam.PcdExtInfo.pose[2].RtmatX[0] = (float)GetValue(child.Childs[8].Value);
					PointcloudParam.PcdExtInfo.pose[2].RtmatX[1] = (float)GetValue(child.Childs[9].Value);
					PointcloudParam.PcdExtInfo.pose[2].RtmatX[2] = (float)GetValue(child.Childs[10].Value);
					PointcloudParam.PcdExtInfo.pose[2].RtmatX[3] = (float)GetValue(child.Childs[11].Value);
					PointcloudParam.PcdExtInfo.pose[3].RtmatX[0] = (float)GetValue(child.Childs[12].Value);
					PointcloudParam.PcdExtInfo.pose[3].RtmatX[1] = (float)GetValue(child.Childs[13].Value);
					PointcloudParam.PcdExtInfo.pose[3].RtmatX[2] = (float)GetValue(child.Childs[14].Value);
					PointcloudParam.PcdExtInfo.pose[3].RtmatX[3] = (float)GetValue(child.Childs[15].Value);
				}
				if (child.Name.Equals("FlagClass"))
				{
					PointcloudParam.PcdExtInfo.flag_class = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("ClassType"))
				{
					PointcloudParam.PcdExtInfo.class_type = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("FlagDimension"))
				{
					PointcloudParam.PcdExtInfo.flag_dimension = Convert.ToInt32(GetValue(child.Value));
				}
				if (child.Name.Equals("DimensionScale"))
				{
					PointcloudParam.PcdExtInfo.dimension_scale = Convert.ToInt32(GetValue(child.Value));
				}
			}
		}
		(imageData as PointCloudImageData).SubDatas = new List<ImageData>();
		(imageData as PointCloudImageData).SubDatas.Add(imageData2);
		(imageData as PointCloudImageData).NormalDatas = new List<ImageData>();
		(imageData as PointCloudImageData).NormalDatas.Add(imageData3);
		return (PointCloudImageData)imageData;
	}

	/// <summary>
	/// 获取子节点
	/// Name 获取
	/// </summary>
	/// <param name="parentIo"></param>
	/// <param name="childName"></param>
	/// <returns></returns>
	private SevIO GetChildIoByName(SevIO parentIo, string childName)
	{
		return parentIo?.Children.FirstOrDefault((SevIO a) => a.Name.Contains(childName));
	}

	/// <summary>
	/// 获取图像
	/// Name 获取
	/// </summary>
	/// <param name="parentIo"></param>
	/// <returns></returns>
	private string GetIntensityImageIoName(SevIO parentIo)
	{
		if (parentIo != null)
		{
			foreach (SevIO child in parentIo.Children)
			{
				if (child.Name.Contains(ImageSource3DModuleType.ProfileIntensityImageData.ToString()))
				{
					return child.Name;
				}
			}
		}
		return ImageSource3DModuleType.ProfileIntensityImageData.ToString();
	}

	private object GetValue(object value)
	{
		object result = 0f;
		if (value == null)
		{
			return result;
		}
		IEnumerator enumerator = (value as Array).GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				object current = enumerator.Current;
				if (current != null)
				{
					result = current;
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		return result;
	}

	protected SevIOCollection GetIntputs()
	{
		return _Inputs;
	}

	protected SevIOCollection GetOutputs()
	{
		return _Outputs;
	}

	private bool GetEqualPoint(object oldPoint, object newPoint)
	{
		if (oldPoint != newPoint)
		{
			if (oldPoint is Point point && newPoint is Point point2 && true && point.X == point2.X && point.Y == point2.Y)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	void ISevModule.ModulePaste(object moduMap)
	{
		ModulePaste(moduMap);
	}

	/// <summary>
	/// 自动订阅
	/// </summary>
	/// <param name="target"></param>
	void ISevModule.AutoLinkData(ISevModule source)
	{
		HasInserted = new Dictionary<uint, uint>();
		ReAutoLinkData(source);
	}

	private void ReAutoLinkData(ISevModule source)
	{
		if (!HasInserted.ContainsKey(source.ID))
		{
			HasInserted.Add(source.ID, 0u);
			AutoLinkData(source);
			RefreshNextRelation(source);
		}
	}

	bool ISevModule.IsExistName(string name)
	{
		return allIos.ContainsKey(name.GetHashCode());
	}

	object ISevExternPath.GetExternNode(string sub)
	{
		return GetSelfExternNode(sub);
	}

	protected virtual object GetSelfExternNode(string sub)
	{
		if (sub == null || sub.Length == 0)
		{
			return this;
		}
		string[] array = sub.Split('.');
		object obj = null;
		string key = array[0];
		if (ExternPathStartNodes.ContainsKey(key))
		{
			obj = ExternPathStartNodes[key];
		}
		else
		{
			Hashtable hashtable = ActivatorWrap.TypeTable.Clone() as Hashtable;
			Type type = (from p in hashtable.Values.OfType<Type>()
				where p.IsDefined(typeof(SevExternPathAttribute), inherit: false) && (p.GetCustomAttribute(typeof(SevExternPathAttribute), inherit: false) as SevExternPathAttribute).KeyName == key
				select p).Single();
			hashtable = null;
			obj = ActivatorWrap.CreateInstance(type);
			(obj as ISevExternPath)?.InitNode(this);
			ExternPathStartNodes.Add(key, obj);
		}
		int num = sub.IndexOf('.') + 1;
		if (num != 0)
		{
			string key2 = sub.Substring(num);
			obj = (obj as ISevExternPath).GetExternNode(key2);
			(obj as ISevExternPath)?.InitNode();
		}
		return obj;
	}

	void ISevExternPath.InitNode(object datas)
	{
	}

	void ISevExternPath.PasteNode(object datas)
	{
	}

	/// <summary>
	/// 特殊模块的操作，例如分支，分支字符模块
	/// </summary>
	/// <param name="objParam"></param>
	bool ISevModule.SpModuleCheck(object objParam)
	{
		return SpModuleCheck(objParam);
	}

	private void BindingSynchronization()
	{
	}

	public SevModule()
	{
		_Inputs.Parent = this;
		_Outputs.Parent = this;
		BindingSynchronization();
		InitBase();
	}

	public SevModule(object param, string typeName = null)
	{
		_Inputs.Parent = this;
		_Outputs.Parent = this;
		BindingSynchronization();
		if (param is SevProcedure sevProcedure)
		{
			CreateToModuleSet(sevProcedure, typeName, 1u, sevProcedure.ID);
			ReFlashReadyState();
		}
		else if (param is IMVSGroup iMVSGroup)
		{
			CreateToModuleSet(iMVSGroup, typeName, 20u, iMVSGroup.ID);
			ReFlashReadyState();
		}
		else if (param is SevSolution sevModuleSet)
		{
			CreateToModuleSet(sevModuleSet, typeName, 1u, 10999u);
			ReFlashReadyState();
		}
		else if (param is ImvsSdkDefine.IMVS_MODULE_INFO module)
		{
			Init(module);
		}
		else if (param is ImvsSdkDefine.IMVS_PROCESS_INFO pro)
		{
			Init(pro);
		}
		SevSolution.Instance.AllModules.AddOrUpdate(ID, this, (uint oldKey, SevModule oldValue) => this);
		SevSolution.MarkModified();
		((ISevSolution)SevSolution.Instance)?.InvokeModuleAddedEvent((ISevModule)this);
	}

	internal SevModule(ImvsSdkDefine.IMVS_MODULE_INFO module)
	{
		BindingSynchronization();
		Init(module);
	}

	internal SevModule(ImvsSdkDefine.IMVS_MODULE_INFO module, SevModuleSet sevModuleSet)
	{
		BindingSynchronization();
		Init(module, sevModuleSet);
	}

	public SevModule(ISubjectModel proxyModule)
	{
		HostModule = proxyModule as SevModule;
		InitParasticValue();
	}

	private void InitParasticValue()
	{
		IsParastic = true;
		IsActive = false;
		Parent = HostModule.Parent;
		_params = HostModule.Params;
		_userData = HostModule.UserData;
	}

	private void DeInitParasticValue()
	{
		IsParastic = false;
		HostModule = null;
		Parent = null;
		_params = null;
		_userData = null;
	}

	private void Init(ModelBase sevModuleSet, uint Id, string strDisplayName)
	{
		Inputs.Parent = this;
		Outputs.Parent = this;
		ID = Id;
		name = strDisplayName;
		StrModuleName = "IMVSGroup";
		InitBase();
		InitIO();
		AddModuleTo(sevModuleSet);
	}

	private void Init(ImvsSdkDefine.IMVS_PROCESS_INFO pro)
	{
		if (this is SevProcedure sevProcedure)
		{
			InitBase();
			sevProcedure.Init(pro);
			InitIO();
		}
	}

	private void Init(ImvsSdkDefine.IMVS_MODULE_INFO module, ModelBase sevModuleSet = null)
	{
		moduleInfo = module;
		name = SunEyeVision.Util.StringUtil.UTF8GetString(module.strDisplayName);
		// 先登记再初始化：InitBase / UserData 初始化会经平台 seam 回查本模块（默认参数、GUID 等），
		// 原厂由服务端在创建模块时就已登记，这里把登记提前到初始化之前，避免模块查不到自己。
		SevSolution.Instance.AllModules.AddOrUpdate(ID, this, (uint oldKey, SevModule oldValue) => this);
		SevSolution.MarkModified();
		InitBase();
		InitIO();
		if (sevModuleSet != null)
		{
			AddModuleTo(sevModuleSet);
		}
		if (ServerSDKManager.serverSDKManager.mModuleManager.CheckUIParamExist(ID, "GUID"))
		{
			GUID = new Guid(UserData["GUID"]).ToString();
			OnModuleCreated();
			return;
		}
		Guid guid = Guid.NewGuid();
		UserData["GUID"] = guid.ToByteArray();
		GUID = guid.ToString();
		OnModuleCreated();
	}

	/// <summary>
	/// 模块创建完成回调（ID 与 GUID 已就绪、端口与默认参数已建好）。
	/// 原件由各工具自己的 XxxParam（CModuleParamBase）在构造时建立参数对象并写入派生默认值
	/// （例如 ROI 的 RoiType 二进制参数），这些需要在模块 ID 可用之后执行，故放在这里。
	/// </summary>
	protected virtual void OnModuleCreated()
	{
	}

	private void AddModuleTo(ModelBase set)
	{
		PreAddModuleTo(set);
		(set as IChildren).Children.Add(this);
	}

	internal void PreAddModuleTo(ModelBase set)
	{
		Parent = set;
		if (!IsGlobalModu)
		{
			IUnRedoService unRedoService = Ioc.Get<IUnRedoService>();
			if (unRedoService != null && unRedoService.IsNeedExport())
			{
				object obj = new SevModuleDataInfo
				{
					strModuleFullName = FullName
				};
				string displayName = AppLocalizationService.GetLang("增加") + AppLocalizationService.GetLang("Lang_Modu") + ":" + FullName.Substring(name.LastIndexOf('.') + 1);
				Ioc.Get<IUnRedoService>()?.Register(new ModuleUnRedoOperation(Import_Module, Delete_Module, obj as SevModuleDataInfo, Update_Module), displayName);
			}
		}
		LogHelper.Info("Add module:" + Name);
	}

	protected void InitBase()
	{
		IsActive = true;
		UserData.Parent = this;
		InnerUserData.Parent = this;
		Params.Parent = this;
		Params.TimeOut = 3000u;
		string strModuleName = StrModuleName;
		if (strModuleName != null)
		{
			Params.XmlPath = ((ISevModule)this).ModuleDir + "\\" + strModuleName + "AlgorithmTab.xml";
			ApplyDefaultParams(strModuleName);
		}
		ParamSubManager = new SevParamSubManager(this);
	}

	/// <summary>
	/// 按包内 &lt;模块名&gt;Algorithm.xml 的 DefaultValue 初始化参数表。
	/// 原件由服务端在创建模块时把默认值写进参数表，本产品没有服务端，改在模块初始化时填写。
	/// 这里不能因为「参数表已有若干项」就整体跳过：建模块时服务端会先写入模块状态参数
	/// （如 ImageNumber），一旦提前返回，ImageSourceType 等默认值就永远缺失，
	/// 读取处（ModuleDisplayDecorator.set_SelectedImage）会抛「参数不存在」并静默隐藏本地图片列表。
	/// 逐项 TryAdd 本身幂等，已有值不会被覆盖，因此无需整体跳过。
	/// </summary>
	private void ApplyDefaultParams(string moduleName)
	{
		string moduleDir = ((ISevModule)this).ModuleDir;
		if (string.IsNullOrEmpty(moduleDir))
		{
			return;
		}
		foreach (KeyValuePair<string, string> pair in SevModuleDeclaration.GetDefaultParams(moduleDir, moduleName))
		{
			ParamValues.TryAdd(pair.Key, pair.Value);
		}
		// 界面声明里连带声明的公共参数（Group.xml / AlgorithmTab 的 DefaultValue）：
		// 原厂由服务端建参数，本产品在这里补齐，避免参数页读到「参数不存在」导致整页打不开。
		foreach (KeyValuePair<string, string> pair in SevModuleDeclaration.GetDeclaredDefaults(moduleDir, moduleName))
		{
			ParamValues.TryAdd(pair.Key, pair.Value);
		}
	}

	internal virtual void UpdateContinusRunStatus(bool isRun)
	{
	}

	/// <summary>
	/// 订阅
	/// </summary>
	/// <param name="source">订阅方</param>
	/// <param name="target">被订阅方</param>
	internal virtual void Subscribe(SevIO source, SevIO target)
	{
		if (!IsSuitable(target.TypeName, source.TypeName))
		{
			return;
		}
		if (target.IsLeafNode && source.IsLeafNode)
		{
			ImvsSdkDefine.IMVS_SUBSCRIBE_BASIC_INFO subInfo = GetSubInfo(source);
			ImvsSdkDefine.IMVS_PUBLISH_BASIC_INFO pubInfo = GetPubInfo(target, source.RelateIndex);
			ServerSDKManager.serverSDKManager.mModuleManager.SubscribeResult(subInfo, pubInfo);
			return;
		}
		if (source.Childs.Count == target.Childs.Count)
		{
			for (int i = 0; i < target.Childs.Count; i++)
			{
				source.Childs[i].RelateIO = target.Childs[i];
			}
			return;
		}
		string lang = AppLocalizationService.GetLang("SubscriptionsNotAligned");
		throw new Exception(lang);
	}

	/// <summary>
	/// 解订阅
	/// </summary>
	/// <param name="source">订阅方</param>
	/// <param name="target">被订阅方</param>
	internal virtual void UnSubscribe(SevIO source, SevIO target)
	{
		try
		{
			if (!IsSuitable(target.TypeName, source.TypeName))
			{
				return;
			}
			if (target.IsLeafNode && source.IsLeafNode)
			{
				ImvsSdkDefine.IMVS_SUBSCRIBE_BASIC_INFO subInfo = GetSubInfo(source);
				ImvsSdkDefine.IMVS_PUBLISH_BASIC_INFO pubInfo = GetPubInfo(target, source.RelateIndex);
				ServerSDKManager.serverSDKManager.mModuleManager.UnSubscribeResult(subInfo, pubInfo);
			}
			else
			{
				if (source.Childs.Count != target.Childs.Count)
				{
					return;
				}
				for (int i = 0; i < target.Childs.Count; i++)
				{
					if (source.Childs[i].RelateIO == target.Childs[i])
					{
						source.Childs[i].RelateIO = null;
					}
				}
			}
		}
		catch (Exception)
		{
			LogHelper.Error("UnSubscribe error:" + source.Name + ":" + target.Name);
		}
	}

	/// <summary>
	/// 获取能够订阅该模块的所有模块，一个模块IO只可能被本层和下一层和父节点订阅
	/// 增加参数isGlobalModule全局变量模块可被所有模块订阅 2021-05-08 zrw
	/// </summary>
	/// <returns></returns>
	internal List<SevModule> GetSubScribeVisible(bool isGlobalModule = false)
	{
		if (!isGlobalModule)
		{
			IEnumerable<SevModule> enumerable = (Parent as SevModuleSet).Modules.Concat(new SevModule[1] { Parent as SevModule }).OfType<SevModule>();
			if (this is SevModuleSet sevModuleSet)
			{
				enumerable = enumerable.Concat(sevModuleSet.Modules);
			}
			return enumerable.ToList();
		}
		List<SevModule> list = new List<SevModule>();
		(Parent as SevModuleSet).GetAllModule(list);
		return list;
	}

	/// <summary>
	/// 获取被订阅io信息
	/// </summary>
	/// <returns></returns>
	private static ImvsSdkDefine.IMVS_PUBLISH_BASIC_INFO GetPubInfo(SevIO target, SevIO relateIndex)
	{
		ImvsSdkDefine.IMVS_PUBLISH_BASIC_INFO result = default;
		if (target.Root == null)
		{
			result.nPubModuleID = 990000u;
		}
		else
		{
			result.nPubModuleID = target.Root.ID;
		}
		result.strParamName = target.Name;
		if (relateIndex != null)
		{
			result.strIndexContent = relateIndex.Name;
			if (relateIndex is SevConstantIO)
			{
				result.nIsIndexConstant = 1u;
			}
			else
			{
				result.nIndexModuleID = relateIndex.Root.ID;
			}
		}
		else
		{
			result.nIsIndexConstant = 1u;
			result.strIndexContent = "All";
		}
		if (target is SevConstantIO)
		{
			result.nIsPubConstant = 1u;
			result.nPubModuleID = 0u;
		}
		return result;
	}

	/// <summary>
	/// 获取订阅IO信息
	/// </summary>
	/// <param name="source"></param>
	/// <returns></returns>
	private static ImvsSdkDefine.IMVS_SUBSCRIBE_BASIC_INFO GetSubInfo(SevIO source)
	{
		return new ImvsSdkDefine.IMVS_SUBSCRIBE_BASIC_INFO
		{
			nSubModuleID = source.Root.ID,
			strParamName = source.Name
		};
	}

	/// <summary>
	/// 是否可订阅，如果主动订阅IO类型为string或者两者类型相同，返回true,否则返回false// 增加允许情况，主动订阅IO类型为float,被动订阅IO类型为int---20211214，暂时只有结果显示位置XY使用
	/// </summary>
	/// <param name="targetType">被动订阅IO类型</param>
	/// <param name="sourceType">主动订阅IO类型</param>
	/// <returns></returns>
	internal virtual bool IsSuitable(string targetType, string sourceType)
	{
		if (sourceType == "string" || targetType == sourceType || (sourceType == "float" && targetType == "int"))
		{
			return true;
		}
		return false;
	}

	/// <summary>
	/// 获取所有前序模块，不包括父模块
	/// </summary>
	private List<SevModule> GetAllPreModule(List<SevModule> ls = null)
	{
		if (ls == null)
		{
			ls = new List<SevModule>();
		}
		PreModules.ToList().ForEach((SevModule preModule) =>
		{
			if (!ls.Contains(preModule))
			{
				ls.Add(preModule);
				preModule.GetAllPreModule(ls);
			}
		});
		return ls;
	}

	void ISevModule.InitDynamicIO()
	{
		InitCurrentIO();
	}

	internal void InitCurrentIO()
	{
		if (!inputs_IsLoaded || !outputs_IsLoaded)
		{
			SevIOCollection inputs = Inputs;
			SevIOCollection outputs = Outputs;
		}
	}

	/// <summary>
	/// 解订阅前项
	/// </summary>
	internal void UnSubPreModule(List<SevModule> checkedModules)
	{
		if (checkedModules != null)
		{
			if (checkedModules.Contains(this))
			{
				return;
			}
			checkedModules.Add(this);
		}
		List<SevModule> preModules = GetAllPreModule();
		InitCurrentIO();
		if (this is SevModuleSet)
		{
			Inputs.ToList().ForEach((SevIO io) =>
			{
				if (io.RelateIO != null && "TRIGGER_STRING" != io.RelateIO.Name && !(io.RelateIO is SevConstantIO) && !preModules.Contains(io.RelateIO.Root))
				{
					SevModule sevModule = io.RelateIO.Root;
					if ((sevModule == null || sevModule.ID != 13000) && Parent != io.RelateIO.Root && !(io.RelateIO.Root is IVarModule) && this != io.RelateIO.Root)
					{
						io.RelateIO = null;
					}
				}
			});
			return;
		}
		allIos.Values.ToList().ForEach((SevIO io) =>
		{
			if (io.RelateIO != null && "TRIGGER_STRING" != io.RelateIO.Name && !(io.RelateIO is SevConstantIO) && !preModules.Contains(io.RelateIO.Root))
			{
				SevModule sevModule = io.RelateIO.Root;
				if (sevModule == null || sevModule.ID != 13000)
				{
					SevModule sevModule2 = io.RelateIO.Root;
					if (sevModule2 == null || sevModule2.ID >= 24000)
					{
						SevModule sevModule3 = io.RelateIO.Root;
						if (sevModule3 == null || sevModule3.ID <= 25999)
						{
							return;
						}
					}
					if (Parent != io.RelateIO.Root && this != io.RelateIO.Root)
					{
						io.RelateIO = null;
					}
				}
			}
		});
	}

	/// <summary>
	/// 解订阅后项
	/// </summary>
	/// <param name="module"></param>
	internal void UnSubNextModule(List<SevModule> checkedModules)
	{
		foreach (SevModule nextModule in NextModules)
		{
			if (!checkedModules.Contains(nextModule))
			{
				nextModule.UnSubModule(checkedModules);
			}
		}
	}

	/// <summary>
	/// 解订阅
	/// </summary>
	internal void UnSubModule(List<SevModule> checkedModules = null)
	{
		if (checkedModules == null)
		{
			checkedModules = new List<SevModule>();
		}
		UnSubPreModule(checkedModules);
		UnSubNextModule(checkedModules);
	}

	/// <summary>
	/// 模块已经存在的情况下,重新获取io参数，用于导入流程覆盖全局模块使用
	/// add by zrw 20210513
	/// </summary>
	protected virtual void ReloadModuleData()
	{
	}

	/// <summary>
	/// 模块自定义数据段原文（原厂 <c>MoudleFrame</c> 块内「自定义数据段」里的具名段，如全局变量模块的
	/// <c>V440VarData</c>）。默认无自定义数据；由需要持久化自有结构的模块 override。
	/// 序列化格式归模块自己（Core 不引用 XmlParser，避免反向依赖）。
	/// </summary>
	public virtual string ExportCustomData()
	{
		return null;
	}

	/// <summary>从方案内的自定义数据段还原模块自有结构（与 <see cref="ExportCustomData"/> 成对）。</summary>
	public virtual void ImportCustomData(string data)
	{
	}

	/// <summary>
	/// 方案帧里模块块自定义数据段的统一段名（原厂 13000 块的 <c>V440VarData</c>）。
	/// 文件层按该名写入 UI 参数，模块用 <see cref="GetCustomData"/> 取回自行解析。
	/// </summary>
	public const string VarDataSectionName = "V440VarData";

	/// <summary>取模块自定义数据段原文（文件层按名写入 UI 参数，模块启动时按名取回）。</summary>
	public byte[] GetCustomData(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return null;
		}
		return UIParams != null && UIParams.TryGetValue(name, out byte[] value) ? value : null;
	}

	internal void ReloadModule()
	{
		ReloadModuleData();
	}

	/// <summary>
	/// 通知父节点，名称已修改
	/// </summary>
	private void NotifyNameChangedToParent(string oldName)
	{
		(Parent as SevModuleSet)?.ReFlashReadyInfoOfName(this, oldName);
	}

	/// <summary>
	/// 加载后序或者前序模块
	/// </summary>
	protected virtual void LoadNextAndPreModules()
	{
		List<SevModule> list = (Parent as SevModuleSet).Modules.Where((SevModule x) => !x.nextAndPreModules_IsLoaded).ToList();
		list.Add(this);
		ImvsSdkDefine.IMVS_MODULE_ID_LIST stModuleId = new ImvsSdkDefine.IMVS_MODULE_ID_LIST
		{
			nNum = Enumerable.Count(list),
			anModuleId = new uint[2064]
		};
		int num = 0;
		foreach (SevModule item in list)
		{
			stModuleId.anModuleId[num] = item.ID;
			num++;
			item.nextAndPreModules_IsLoaded = true;
		}
		ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO_LIST multiModuleConnect = ServerSDKManager.serverSDKManager.mModuleManager.GetMultiModuleConnect(stModuleId);
		ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO_LIST iMVS_MODULE_CONNECT_INFO_LIST = multiModuleConnect;
		if (1 == 0)
		{
			return;
		}
		ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO[] pstModuleConnectInfo = iMVS_MODULE_CONNECT_INFO_LIST.pstModuleConnectInfo;
		for (int num2 = 0; num2 < iMVS_MODULE_CONNECT_INFO_LIST.nNum; num2++)
		{
			ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO connectionInfo = pstModuleConnectInfo[num2];
			SevModule sevModule = list[num2];
			int j;
			for (j = 0; j < connectionInfo.nNextModuNum; j++)
			{
				SevModule sevModule2 = (Parent as SevModuleSet).Modules.FirstOrDefault((SevModule p) => p.ID == connectionInfo.anNextModuleId[j]);
				if (!sevModule._NextModules.Contains(sevModule2))
				{
					sevModule._NextModules.Add(sevModule2);
				}
				if (!sevModule2._PreModules.Contains(sevModule))
				{
					sevModule2._PreModules.Add(sevModule);
				}
			}
			sevModule._NextModules.CollectionChanged += sevModule.NextModules_CollectionChanged;
		}
	}

	/// <summary>
	/// 自动连接
	/// </summary>
	private void RefreshNextRelation(ISevModule source)
	{
		foreach (SevModule nextModule in NextModules)
		{
			nextModule.ReAutoLinkData(source);
		}
	}

	/// <summary>
	/// 自动订阅
	/// </summary>
	/// <param name="source"></param>
	/// <param name="needCheckPre">是否需要往前查</param>
	/// <param name="lowerlevel">降低要求的等级</param>
	private void AutoLinkData(ISevModule source, int lowerlevel = 0)
	{
		if (!(source is SevModule sevModule))
		{
			return;
		}
		bool flag = Parent == sevModule;
		SevIOCollection sevIOCollection = (flag ? sevModule.Inputs : sevModule.Outputs);
		Func<SevIO, bool> predicate = (SevIO p) => !p.IsLeafNode && (p.IsForce || p.IsPrefer) && !p.GetAllLeafIO().Any((SevIO pt) => pt.RelateIO != null) && p.AutoSubscribe;
		List<SevIO> list = (from p in sevIOCollection.GetCombinationIO()
			where p.CanSubscribeA && p.Visible && p.AutoSubscribeByOther
			select p).ToList();
		IEnumerable<SevIO> enumerable = list.Where((SevIO p) => p.IsPrefer);
		IEnumerable<SevIO> enumerable2 = Inputs.Where(predicate);
		List<SevIO> list2 = enumerable2.ToList();
		if (enumerable.Count() > 0)
		{
			foreach (SevIO outIO in enumerable)
			{
				list2.AddRange(Inputs.Where((SevIO p) => p.TypeName == outIO.TypeName && p.RelateIO == null));
			}
		}
		foreach (SevIO io in list2)
		{
			if (io.AutoSubscribe)
			{
				SevIO sevIO;
				SevIO sevIO2;
				if (!string.IsNullOrEmpty(io.autoSubscribeName) && (sevIO = list.FirstOrDefault((SevIO p) => p.Name == io.autoSubscribeName)) != null)
				{
					list.Remove(sevIO);
					io.RelateIO = sevIO;
				}
				else if ((sevIO2 = list.FirstOrDefault((SevIO p) => p.TypeName == io.TypeName)) != null)
				{
					list.Remove(sevIO2);
					io.RelateIO = sevIO2;
				}
			}
		}
		Func<SevIO, bool> predicate2 = (SevIO p) => p.IsLeafNode && (p.IsForce || p.IsPrefer) && p.AutoSubscribe && p.RelateIO == null;
		IEnumerable<SevIO> enumerable3 = Inputs.Where(predicate2);
		list2 = enumerable3.ToList();
		if (list2.Count > 0)
		{
			list = sevIOCollection.Where((SevIO p) => p.IsLeafNode && p.CanSubscribeA && p.Visible && p.AutoSubscribeByOther).ToList();
		}
		foreach (SevIO io2 in list2)
		{
			List<SevIO> list3 = list.Where((SevIO p) => p.TypeName == io2.TypeName).ToList();
			SevIO sevIO3;
			if ((sevIO3 = list3.FirstOrDefault((SevIO p) => p.Name == io2.Name || (lowerlevel == 1 && io2.IsForce))) != null)
			{
				list.Remove(sevIO3);
				list3.Remove(sevIO3);
				io2.RelateIO = sevIO3;
			}
		}
		Func<SevIO, bool> predicate3 = (SevIO p) => p.IsLeafNode && (p.IsForce || p.IsPrefer) && IsAngle(p) && p.AutoSubscribe && p.RelateIO == null;
		IEnumerable<SevIO> enumerable4 = Inputs.Where(predicate3);
		list2 = enumerable4.ToList();
		if (list2.Count > 0)
		{
			list = (from p in sevIOCollection.GetAllLeafIO()
				where p.IsLeafNode && IsAngle(p) && p.CanSubscribeA && p.Visible && p.AutoSubscribeByOther
				select p).ToList();
		}
		foreach (SevIO item in list2)
		{
			SevIO sevIO4;
			if (item.AutoSubscribe && (sevIO4 = list.FirstOrDefault()) != null)
			{
				list.Remove(sevIO4);
				item.RelateIO = sevIO4;
			}
		}
		if (flag)
		{
			return;
		}
		list2 = enumerable2.Concat(enumerable3).Concat(enumerable4).ToList();
		if (Enumerable.Count(list2) > 0)
		{
			foreach (SevModule preModule in sevModule.PreModules)
			{
				AutoLinkData(preModule, lowerlevel);
				list2 = enumerable2.Concat(enumerable3).Concat(enumerable4).ToList();
				if (Enumerable.Count(list2) == 0)
				{
					break;
				}
			}
			if (Parent is ISevModuleSet sevModuleSet && Enumerable.Count(list2) != 0)
			{
				AutoLinkData(sevModuleSet as ISevModule, lowerlevel);
			}
		}
		if (lowerlevel == 0)
		{
			list2 = enumerable2.Concat(enumerable3).Concat(enumerable4).ToList();
			if (Enumerable.Count(list2) > 0)
			{
				AutoLinkData(sevModule, 1);
			}
		}
	}

	/// <summary>
	/// 判断参数是否为角度意义
	/// </summary>
	/// <returns></returns>
	private bool IsAngle(SevIO param)
	{
		if (param == null)
		{
			return false;
		}
		if (param.Name == "DetectAngle" || param.Name.Contains("Start") || param.Name.Contains("End") || param.Name.Contains("Extend") || param.Name.Contains("Line"))
		{
			return false;
		}
		if (param.Name.Contains("Angle"))
		{
			return true;
		}
		if (param.Name.Contains("angle"))
		{
			return true;
		}
		return false;
	}

	/// <summary>
	/// 创建模块
	/// </summary>
	/// <param name="vmModuleSet"></param>
	/// <param name="typeName"></param>
	/// <param name="SetNodeType"></param>
	/// <param name="mID"></param>
	protected virtual void CreateToModuleSet(ModelBase sevModuleSet, string typeName, uint SetNodeType, uint mID)
	{
		ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO stSyncAddModuInput = new ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO
		{
			nParentNodeType = SetNodeType,
			nParentNodeID = mID
		};
		_StrModuleName = typeName ?? GetType().Name;
		string strModuleName = _StrModuleName;
		stSyncAddModuInput.strModuleDllName = SunEyeVision.Util.StringUtil.UTF8GetFixLenBytes(strModuleName, 64);
		string lang = AppLocalizationService.GetLang(strModuleName);
		stSyncAddModuInput.strDisplayName = SunEyeVision.Util.StringUtil.UTF8GetFixLenBytes(lang, 256);
		stSyncAddModuInput.nWaitTime = 5000u;
		Init(ServerSDKManager.serverSDKManager.mModuleManager.SyncAddOneModule(stSyncAddModuInput), sevModuleSet);
	}

	private bool InnerParseToBool(string value, string defaultValue = "true")
	{
		return bool.Parse(string.IsNullOrWhiteSpace(value) ? defaultValue : value);
	}

	private bool InnerAnalysisIOInfo(string subinfo, SevIO dynamicSevIO, string value)
	{
		switch (subinfo)
		{
		case "CanSubscribe":
			dynamicSevIO.CanSubscribeA = InnerParseToBool(value);
			break;
		case "IsPrefer":
			dynamicSevIO.IsPrefer = InnerParseToBool(value, "false");
			break;
		case "Visible":
			dynamicSevIO.Visible = InnerParseToBool(value);
			break;
		case "VisibleInResultTree":
			dynamicSevIO.VisibleInResultTree = InnerParseToBool(value);
			break;
		case "AutoSubscribeName":
			dynamicSevIO.autoSubscribeName = value;
			break;
		default:
			return false;
		}
		return true;
	}

	/// <summary>
	/// 解析IO信息
	/// </summary>
	/// <param name="info">sdk提供的IO信息相关结构体</param>
	/// <param name="vmIOCollection">父节点</param>
	protected void AnalysisIOInfo(ImvsSdkDefine.IMVS_MODULE_IO_INFO info, SevIOCollection sevIOCollection)
	{
		string name = Encoding.UTF8.GetString(info.szParamName).TrimEnd(default(char));
		SevIO sevIO = null;
		sevIO = ((!name.StartsWith("%") || !name.EndsWith("%")) ? new SevIO
		{
			Root = this,
			Parent = sevIOCollection.Parent
		} : new DynamicSevIO
		{
			Root = this,
			Parent = sevIOCollection.Parent,
			IsLoading = true
		});
		if (sevIOCollection.FirstOrDefault((SevIO p) => p.Name == name) != null)
		{
			return;
		}
		sevIO.Name = name;
		sevIOCollection.Add(sevIO);
		sevIO.typeName = Encoding.UTF8.GetString(info.szParamType).TrimEnd(default(char));
		char[] array = new char[0];
		string text = Encoding.UTF8.GetString(info.szExtraData).TrimEnd(default(char)).Trim();
		array = ((text.IndexOf(';') <= -1) ? new char[1] { ' ' } : new char[1] { ';' });
		string[] array2 = text.Trim(array).Split(array);
		if (info.nDataType == 1)
		{
			string[] array3 = array2;
			foreach (string text2 in array3)
			{
				int num2 = -1;
				if ((num2 = text2.IndexOf("=")) <= 0)
				{
					continue;
				}
				string text3 = text2.Substring(0, num2).Trim();
				string value = ((text2.Split('=').Count() == 2) ? text2.Split('=')[1] : string.Empty).Trim();
				if (!InnerAnalysisIOInfo(text3, sevIO, value))
				{
					switch (text3)
					{
					case "CustomVisible":
						sevIO.CustomVisibleA = InnerParseToBool(value);
						break;
					case "IsForce":
						sevIO.IsForce = InnerParseToBool(value, "false");
						break;
					case "IsPrivate":
						sevIO.IsPrivate = InnerParseToBool(value, "false");
						break;
					case "IsReturnRelateValue":
						sevIO.IsReturnRelateValue = InnerParseToBool(value);
						break;
					case "AllowAutoSubscribe":
						sevIO.AutoSubscribe = InnerParseToBool(value);
						break;
					case "AllowAutoSubscribeByOther":
						sevIO.AutoSubscribeByOther = InnerParseToBool(value);
						break;
					case "IsResultShow":
						sevIO.IsResultShow = InnerParseToBool(value, "false");
						break;
					}
				}
			}
		}
		else if (info.nDataType == 2)
		{
			string[] array4 = array2;
			foreach (string text4 in array4)
			{
				int num4 = -1;
				if ((num4 = text4.IndexOf("=")) > 0)
				{
					string subinfo = text4.Substring(0, num4).Trim();
					string value2 = ((text4.Split('=').Count() == 2) ? text4.Split('=')[1] : string.Empty).Trim();
					InnerAnalysisIOInfo(subinfo, sevIO, value2);
				}
			}
			int nNum = info.nNum;
			if (nNum > 0 && IntPtr.Zero != info.pstCombInfo)
			{
				for (int num5 = 0; num5 < nNum; num5++)
				{
					ImvsSdkDefine.IMVS_MODULE_IO_INFO info2 = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(info.pstCombInfo + num5 * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
					AnalysisIOInfo(info2, sevIO.Children);
				}
			}
		}
		if (sevIO is DynamicSevIO dynamicSevIO)
		{
			dynamicSevIO.IsLoading = false;
		}
	}

	/// <summary>
	/// 后继模块改变事件
	/// </summary>
	protected void NextModules_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		try
		{
			if (e.OldItems != null)
			{
				foreach (object oldItem in e.OldItems)
				{
					ServerSDKManager.serverSDKManager.mModuleManager.DisConnectOneModule(ID, (oldItem as SevModule).ID);
					if (!IsGlobalModu && !(oldItem as SevModule).IsGlobalModu)
					{
						string displayName = AppLocalizationService.GetLang("Lang_Delet") + AppLocalizationService.GetLang("Lang_Connect") + ":" + FullName.Substring(name.LastIndexOf('.') + 1) + ", " + (oldItem as SevModule).FullName.Substring(name.LastIndexOf('.') + 1);
						Ioc.Get<IUnRedoService>()?.Register(new ConnectionUnRedoAction(DeleteConnection, AddConnection, new UnRedo_ConnectionData
						{
							SourceModuleFullName = FullName,
							TargetModuleFullName = (oldItem as SevModule).FullName
						}), displayName);
					}
					(oldItem as SevModule).PreModules.Remove(this);
					(oldItem as SevModule).UnSubModule();
					ModuleOperate(null);
				}
			}
			if (e.NewItems != null)
			{
				foreach (object newItem in e.NewItems)
				{
					ServerSDKManager.serverSDKManager.mModuleManager.ConnectOneModule(ID, (newItem as SevModule).ID);
					if (!(newItem as SevModule).PreModules.Contains(this))
					{
						(newItem as SevModule).PreModules.Add(this);
					}
					ModuleOperate(null);
				}
			}
			if (e.Action == NotifyCollectionChangedAction.Add)
			{
				SevModule sevModule = (SevModule)e.NewItems[e.NewItems.Count - 1];
				if (!IsGlobalModu && !sevModule.IsGlobalModu)
				{
					string displayName2 = AppLocalizationService.GetLang("Lang_Edit") + AppLocalizationService.GetLang("Lang_Connect") + ":" + FullName.Substring(name.LastIndexOf('.') + 1) + ", " + sevModule.FullName.Substring(name.LastIndexOf('.') + 1);
					Ioc.Get<IUnRedoService>()?.Register(new ConnectionUnRedoAction(AddConnection, DeleteConnection, new UnRedo_ConnectionData
					{
						SourceModuleFullName = FullName,
						TargetModuleFullName = sevModule.FullName
					}), displayName2);
				}
			}
		}
		catch (SevCoreException ex)
		{
			LogHelper.Error(ex.errorMessage);
			throw ex;
		}
		catch (Exception ex2)
		{
			LogHelper.Error(ex2.Message);
		}
	}

	/// <summary>
	/// 移除所有模块
	/// </summary>
	protected void RemoveFromAllModules()
	{
		SevSolution.Instance.AllModules.TryRemove(ID, out var _);
		SevSolution.MarkModified();
		if (!(this is SevModuleSet sevModuleSet))
		{
			return;
		}
		foreach (SevModule module in sevModuleSet.Modules)
		{
			module.RemoveFromAllModules();
		}
	}

	protected void GetAllModulesIDFroVar(ref Dictionary<uint, List<uint?>> nModuleIDList)
	{
		if (nModuleIDList == null)
		{
			nModuleIDList = new Dictionary<uint, List<uint?>>();
		}
		if (this is SevModuleSet sevModuleSet)
		{
			if (Parent != null && Parent is SevModuleSet sevModuleSet2 && nModuleIDList.ContainsKey(sevModuleSet2.ID))
			{
				nModuleIDList[sevModuleSet2.ID].Add(ID);
			}
			if (!nModuleIDList.ContainsKey(ID))
			{
				nModuleIDList.Add(ID, new List<uint?>());
			}
			nModuleIDList[ID].Add(((ISevModuleSet)sevModuleSet).LocalVariablModule?.ID);
			{
				foreach (SevModule module in sevModuleSet.Modules)
				{
					module.GetAllModulesIDFroVar(ref nModuleIDList);
				}
				return;
			}
		}
		if (Parent != null && Parent is ISevModule sevModule && nModuleIDList.ContainsKey(sevModule.ID))
		{
			nModuleIDList[sevModule.ID].Add(ID);
		}
	}

	/// <summary>
	/// 向上汇报模块状态
	/// </summary>
	internal void NotifyReadyStateToParent()
	{
		(Parent as SevModuleSet)?.ReFlashReadyState(this);
	}

	/// <summary>
	/// 同步创建流程
	/// </summary>
	/// <returns></returns>
	internal ImvsSdkDefine.IMVS_PROCESS_INFO CreateToProcessInfo()
	{
		return ServerSDKManager.serverSDKManager.mProcessManager.SyncAddOneProcess(AppLocalizationService.GetLang("Lang_Process"));
	}

	/// <summary>
	/// 主动获取模块结果
	/// </summary>
	internal virtual void RefreshResult()
	{
		if (Root == null)
		{
			return;
		}
		if (Root.ExecuteCount == 0 && (IsRunOK.HasValue || SevSolution.IsTakeOver))
		{
			Root.UpdateProcedureExecuteCount();
		}
		if (IsForbidden || ExecuteCount >= Root.ExecuteCount)
		{
			return;
		}
		ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST_Class iMVS_QUERY_MODULE_RES_INFO_LIST_Class = null;
		try
		{
			iMVS_QUERY_MODULE_RES_INFO_LIST_Class = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleRecentlyResult(ID, Root.ExecuteCount);
			if (iMVS_QUERY_MODULE_RES_INFO_LIST_Class == null)
			{
				return;
			}
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX[] array = iMVS_QUERY_MODULE_RES_INFO_LIST_Class.pastModuResultList();
			uint nExecuteCount = Root.ExecuteCount;
			if (!((ISevSolution)SevSolution.Instance).IsClearLastExecuteResult && iMVS_QUERY_MODULE_RES_INFO_LIST_Class.nNum > 0)
			{
				nExecuteCount = array[0].nExecuteCount;
			}
			if (nExecuteCount != ExecuteCount)
			{
				int num = 0;
				for (int num2 = iMVS_QUERY_MODULE_RES_INFO_LIST_Class.nNum - 1; num2 >= 0; num2--)
				{
					if (array[num2].nExecuteCount == nExecuteCount && (array[num2].bIsSelfExecute != 1 || num2 == 0))
					{
						ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data result = ServerSDKManager.serverSDKManager.mModuleManager.PreProData(array[num2]);
						SevSolution.MModuleManager_OnModuleResultCallBack(ref result, isCallBack: false);
						num++;
					}
				}
				if (num > 1)
				{
					List<SevIO> list = Outputs.leafIOsWithoutTimeStamp.Values.ToList();
					foreach (SevIO item in list)
					{
						if (!item.RaiseValueChanged)
						{
							item.RaiseValueChanged = true;
							if (item.GetCurValueCount() > 0)
							{
								item.InvokeValueChangedEvent();
							}
						}
					}
				}
			}
			ExecuteCount = Root.ExecuteCount;
			Inputs.SetExecuteCount(Root.ExecuteCount);
			Outputs.SetExecuteCount(Root.ExecuteCount);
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

	private void DeleteModuleParamBind(SevModule delModu, SevModule curModu)
	{
		if (delModu == null || curModu == null || curModu.NextModules == null || curModu.NextModules.Count <= 0)
		{
			return;
		}
		foreach (SevModule modu in curModu.NextModules)
		{
			if (modu.Params.Data is IUpdateItemRoot updateItemRoot)
			{
				Expression<Action<object>> expression = (object obj) => modu.RegisterSubParamFunc(obj);
				updateItemRoot.DeleteRunParamBind(delModu, modu, expression);
			}
			DeleteModuleParamBind(delModu, modu);
		}
	}

	/// <summary>
	/// 删除模块
	/// </summary>
	protected virtual void CloseModuleInterface()
	{
		ServerSDKManager.serverSDKManager.mModuleManager.CloseOneModule(ID);
	}

	/// <summary>
	/// 通用释放
	/// </summary>
	protected void CommonDispose()
	{
		for (int num = NextModules.Count - 1; num >= 0; num--)
		{
			NextModules.RemoveAt(num);
		}
		if (Parent is SevModuleSet sevModuleSet)
		{
			sevModuleSet.UnSubInnerModule(this);
		}
		for (int num2 = Inputs.Count - 1; num2 >= 0; num2--)
		{
			Inputs[num2].Dispose();
		}
		for (int num3 = Outputs.Count - 1; num3 >= 0; num3--)
		{
			Outputs[num3].Dispose();
		}
	}

	/// <summary>
	/// 复制粘贴后操作
	/// </summary>
	protected virtual void PasteFinish(SevModule oldMode, object moduMap)
	{
	}

	internal void ToPasteFinish(SevModule oldMode, object moduMap)
	{
		PasteFinish(oldMode, moduMap);
	}

	internal void ModulePasteFinish(object moduMap)
	{
		if (moduMap != null)
		{
			Dictionary<object, object> source = moduMap as Dictionary<object, object>;
			object key = source.Where((KeyValuePair<object, object> p) => p.Value == this).FirstOrDefault().Key;
			if (key != null)
			{
				PasteFinish((SevModule)key, moduMap);
			}
		}
	}

	/// <summary>
	/// 复制粘贴
	/// </summary>
	protected virtual void Paste(SevModule oldMode, object moduMap)
	{
	}

	internal void ToPaste(SevModule oldMode, object moduMap)
	{
		Paste(oldMode, moduMap);
	}

	/// <summary>
	/// 模块粘贴
	/// </summary>
	internal void ModulePaste(object moduMap)
	{
		if (moduMap == null)
		{
			return;
		}
		Dictionary<object, object> dictionary = moduMap as Dictionary<object, object>;
		object key = dictionary.Where((KeyValuePair<object, object> p) => p.Value == this).FirstOrDefault().Key;
		if (key == null)
		{
			return;
		}
		SevModule sevModule = key as SevModule;
		foreach (SevModule oldSource in sevModule.PreModules)
		{
			object value = dictionary.Where((KeyValuePair<object, object> p) => p.Key == oldSource).FirstOrDefault().Value;
			if (value == null)
			{
				if (oldSource.Parent == Parent && oldSource.SpModuleCheck(false))
				{
					int num = 2;
					byte[] array = oldSource.UserData["SourceIndex" + sevModule.Name];
					if (array != null)
					{
						num = ExternalCallHelper.BytesToStruct<int>(array, 0, array.Length);
					}
					oldSource.UserData["SourceIndex" + Name] = ExternalCallHelper.StructToBytes(num);
					int num2 = 0;
					byte[] array2 = oldSource.UserData["TargetIndex" + sevModule.Name];
					if (array2 != null)
					{
						num2 = ExternalCallHelper.BytesToStruct<int>(array2, 0, array2.Length);
					}
					oldSource.UserData["TargetIndex" + Name] = ExternalCallHelper.StructToBytes(num2);
					if (!oldSource.NextModules.Contains(this))
					{
						oldSource.NextModules.Add(this);
					}
				}
			}
			else
			{
				int num3 = 2;
				byte[] array3 = oldSource.UserData["SourceIndex" + sevModule.Name];
				if (array3 != null)
				{
					num3 = ExternalCallHelper.BytesToStruct<int>(array3, 0, array3.Length);
				}
				(value as SevModule).UserData["SourceIndex" + Name] = ExternalCallHelper.StructToBytes(num3);
				int num4 = 0;
				byte[] array4 = oldSource.UserData["TargetIndex" + sevModule.Name];
				if (array4 != null)
				{
					num4 = ExternalCallHelper.BytesToStruct<int>(array4, 0, array4.Length);
				}
				(value as SevModule).UserData["TargetIndex" + Name] = ExternalCallHelper.StructToBytes(num4);
				if (!(value as SevModule).NextModules.Contains(this))
				{
					(value as SevModule).NextModules.Add(this);
				}
			}
		}
		Expression<Func<object>> oldValue = () => GetAllUserData();
		string displayName = AppLocalizationService.GetLang("Lang_Edit") + AppLocalizationService.GetLang("界面数据") + ":" + FullName.Substring(FullName.LastIndexOf(',') + 1) + "ALL_USERDATA";
		Ioc.Get<IUnRedoService>()?.Register(new UserDataUnRedoOperation(UserData.UserData_Redo, UserData.UserData_Undo, new UnRedo_UserData
		{
			ModuleFullName = FullName,
			IsAllUserData = true,
			PropertyKey = "ALL_USERDATA",
			OldValue = oldValue,
			NewValue = null
		}, UserData.UserData_Update), displayName, (IBuilder builder, IUnRedoOperation operation) => UserData.CanRegisterUserData(builder, operation));
		object moduleAllParams = GetModuleAllParams();
		string displayName2 = AppLocalizationService.GetLang("Lang_Edit") + FullName + AppLocalizationService.GetLang("Tab_Params");
		Ioc.Get<IUnRedoService>()?.Register(new ParamUnRedoOperation(Param_Redo, Param_Undo, Param_Update, new UnRedo_ParamsData
		{
			ModuleFullName = FullName,
			OldParamList = moduleAllParams,
			NewParamList = null
		}, IsGression), displayName2);
		if (IsContainsModel)
		{
			IUnRedoService unRedoService = Ioc.Get<IUnRedoService>();
			if (unRedoService != null && unRedoService.IsNeedCache())
			{
				byte[] oldModel = null;
				try
				{
					oldModel = GetModel();
				}
				catch
				{
				}
				string displayName3 = AppLocalizationService.GetLang("Lang_Edit") + FullName + AppLocalizationService.GetLang("模型");
				Ioc.Get<IUnRedoService>()?.Register(new ModelUnRedoOperation(Model_Redo, Model_Undo, Model_Update, new UnRedo_ModelData
				{
					ModuleFullName = FullName,
					OldModel = oldModel,
					NewModel = null
				}), displayName3);
			}
		}
		if (IsForbidden)
		{
			ServerSDKManager.serverSDKManager.mModuleManager.EnableModule(ID, 0u);
			string text = string.Format("{0}:{1}, {2}", AppLocalizationService.GetLang("Lang_Forbidden"), Name, true);
			Ioc.Get<IUnRedoService>()?.Register(new ForbidSetUnRedoOperation(SetNewForbid, SetOldForbid, new UnRedo_ForbidData(FullName, oldValue: false, newValue: true)), displayName2);
		}
		IList<SevIO> list = new List<SevIO>();
		List<SevModule> frontParamItems = GetFrontParamItems();
		foreach (SevIO input in sevModule.Inputs)
		{
			if (input.RelateIO?.Root?.IsGlobalModu ?? false)
			{
				list.Add(input);
				continue;
			}
			SevModule sevModule2 = input.RelateIO?.Root;
			if (sevModule2 == null)
			{
				list.Add(input);
				continue;
			}
			if ((MathHelper.IsNumber(input.SubscriptionInfo) || MathHelper.IsConst(input.SubscriptionInfo)) && input.SubscriptionInfo != "TRIGGER_STRING" && input.SubscriptionInfo != "TRIGGER_STRING[]")
			{
				list.Add(input);
				continue;
			}
			if (!frontParamItems.Contains(sevModule2))
			{
				Dictionary<object, object>.KeyCollection keys = dictionary.Keys;
				if (keys == null || !keys.Contains(sevModule2) || !frontParamItems.Contains(dictionary[sevModule2]))
				{
					list.Add(input);
					continue;
				}
			}
			if (input.RelateIO?.Root != Parent || Parent == sevModule.Parent)
			{
				list.Add(input);
			}
		}
		PasteIO(list, Inputs, dictionary);
		PasteIO(sevModule.Outputs, Outputs, dictionary);
		if (!(this is IMVSGroup))
		{
			ReflashReadyStateToServer();
		}
		if (sevModule.Params.Data != null)
		{
			(sevModule.Params.Data as IUpdateItemRoot)?.UpdateRunParamBind(FullName, dictionary);
		}
		Paste(sevModule, dictionary);
		if (SevSolution.Instance[((ISevFullPath)this).FullPath + ".[Display]"] is ISevExternPath sevExternPath)
		{
			sevExternPath.PasteNode(dictionary);
		}
	}

	private void SetOldForbid(UnRedo_ForbidData data, IUnRedoParams unRedoParams)
	{
		object obj = SevSolution.Instance[data.ModuleName];
		if (obj != null)
		{
			(obj as ISevModule).IsForbidden = data.OldValue;
		}
	}

	private void SetNewForbid(UnRedo_ForbidData data, IUnRedoParams unRedoParams)
	{
		object obj = SevSolution.Instance[data.ModuleName];
		if (obj != null)
		{
			(obj as ISevModule).IsForbidden = data.NewValue;
		}
	}

	/// <summary>
	/// 模块导出
	/// </summary>
	protected internal virtual object Export()
	{
		ImvsSdkDefine.IMVS_EXPORT_MODULE_DATA_INFO? moduleExportData;
		try
		{
			moduleExportData = ServerSDKManager.serverSDKManager.mModuleManager.GetModuleExportData(ID, Name);
		}
		catch (NotImplementedException ex)
		{
			// 原生导出入口尚未托管实现（NativeMethods seam）。导出不可用时只跳过撤销登记，不阻断删除等主流程。
			LogHelper.Error("模块导出入口未实现，本次操作不登记撤销：" + ex.Message);
			return null;
		}
		if (moduleExportData.HasValue)
		{
			SevModuleDataInfo sevModuleDataInfo = new SevModuleDataInfo();
			if (Parent is SevSolution)
			{
				sevModuleDataInfo.nParentNodeID = 10999u;
				sevModuleDataInfo.strParentName = "VmSolution";
			}
			else
			{
				sevModuleDataInfo.nParentNodeID = (Parent as SevModule).ID;
				sevModuleDataInfo.strParentName = (Parent as SevModule).Name;
			}
			sevModuleDataInfo.nModuleID = ID;
			sevModuleDataInfo.strModuleFullName = FullName;
			sevModuleDataInfo.strModuDisplayName = Name;
			sevModuleDataInfo.strModuTypeName = StrModuleName;
			sevModuleDataInfo.nWaitTime = 5000u;
			sevModuleDataInfo.pData = moduleExportData.Value.pData;
			sevModuleDataInfo.nDataLen = moduleExportData.Value.nDataLen;
			return sevModuleDataInfo;
		}
		return null;
	}

	/// <summary>
	/// 设置模块状态
	/// </summary>
	/// <param name="info"></param>
	internal void SetModuleState(ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO info)
	{
		switch (info.nModuProcessStatus)
		{
		case 0u:
		case 5u:
			IsRunOK = info.nModuleStatus == 1;
			break;
		case 1u:
			IsRunOK = false;
			break;
		case 2u:
		case 3u:
			IsRunOK = null;
			break;
		}
		AlgorithmTime = info.fAlgorithmTime;
		ModuleTime = info.fModuleTime;
		ProcessTime = info.fProcessTime;
	}

	/// <summary>
	/// 连线更改时操作
	/// </summary>
	protected internal virtual void ModuleOperate(object objPram)
	{
	}

	/// <summary>
	/// 复制粘贴前模块检验
	/// </summary>
	/// <param name="objParam"></param>
	/// <returns></returns>
	protected internal virtual bool SpModuleCheck(object objParam)
	{
		return true;
	}

	/// <summary>
	/// 解除模块输出与全局变量的绑定关系
	/// </summary>
	protected void ClearVarBindResultRelation(Dictionary<uint, List<uint?>> nModuleIdList)
	{
		SevModule sevModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == 13000);
		if (sevModule != null)
		{
			List<uint?> list = new List<uint?>();
			foreach (KeyValuePair<uint, List<uint?>> nModuleId in nModuleIdList)
			{
				list.Add(nModuleId.Key);
				list.AddRange(nModuleId.Value);
			}
			ServerSDKManager.serverSDKManager.mGlobalModuleManager.UnBindAllVarParam(13000u, list);
		}
		foreach (KeyValuePair<uint, List<uint?>> nModuleId2 in nModuleIdList)
		{
			uint num = 0u;
			if (nModuleId2.Value.Count > 0 && nModuleId2.Value[0].HasValue)
			{
				num = nModuleId2.Value[0].Value;
				if (ServerSDKManager.serverSDKManager.mModuleManager.CheckLocalVariableModule((int)num))
				{
					List<uint?> list2 = new List<uint?>();
					list2.Add(nModuleId2.Key);
					list2.AddRange(nModuleId2.Value);
					ServerSDKManager.serverSDKManager.mGlobalModuleManager.UnBindAllVarParam(num, list2);
				}
			}
		}
	}

	internal object GetModuleAllSubscribe()
	{
		ImvsSdkDefine.IMVS_MODULE_ID_LIST stModuleId = new ImvsSdkDefine.IMVS_MODULE_ID_LIST
		{
			nNum = 1,
			anModuleId = new uint[2064]
		};
		stModuleId.anModuleId[0] = ID;
		ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST multiModuleSubscribe = ServerSDKManager.serverSDKManager.mModuleManager.GetMultiModuleSubscribe(stModuleId);
		return multiModuleSubscribe.Clone();
	}

	internal object GetModuleAllParams()
	{
		ImvsSdkDefine.IMVS_MODULE_PARAM_LIST value = ServerSDKManager.serverSDKManager.mModuleManager.GetParamList(ID).Value;
		return value;
	}

	private void ClearAllSubscribe()
	{
		foreach (SevIO input in Inputs)
		{
			input.ClearSubscribe();
		}
	}

	internal void SetAllSubscribe(object subList)
	{
		if (this is SevProcedure sevProcedure)
		{
			ClearAllSubscribe();
			if (subList is ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST procedureRelateIO)
			{
				sevProcedure.SetProcedureRelateIO(procedureRelateIO);
			}
			return;
		}
		ClearAllSubscribe();
		if (!(subList is ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST))
		{
			return;
		}
		Dictionary<SevIO, SevIO> dictionary = new Dictionary<SevIO, SevIO>();
		ImvsSdkDefine.IMVS_SUBSCRIBE_INFO[] array = iMVS_MODULE_SUBSCRIBE_INFO_LIST.pstSubscribeInfo();
		for (int i = 0; i < iMVS_MODULE_SUBSCRIBE_INFO_LIST.nNum; i++)
		{
			ImvsSdkDefine.IMVS_SUBSCRIBE_INFO subScribeInfo = array[i];
			string text = SunEyeVision.Util.StringUtil.UTF8GetString(subScribeInfo.strSubInput);
			string text2 = SunEyeVision.Util.StringUtil.UTF8GetString(subScribeInfo.strPubOutput);
			SevModule sevModule = (Parent as SevModuleSet).Modules.FirstOrDefault((SevModule p) => p.ID == subScribeInfo.nPubModuleID);
			if (sevModule == null && Parent is IMVSGroup iMVSGroup && iMVSGroup.ID == subScribeInfo.nPubModuleID)
			{
				sevModule = iMVSGroup;
			}
			if (sevModule == null && this is IMVSGroup)
			{
				sevModule = (this as SevModuleSet).Modules.FirstOrDefault((SevModule p) => p.ID == subScribeInfo.nPubModuleID);
			}
			if (sevModule == null && subScribeInfo.nPubModuleID >= 10000)
			{
				sevModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule p) => p.ID == subScribeInfo.nPubModuleID);
			}
			SevIO leafIO = GetLeafIO(text);
			SevIO sevIO = null;
			if (subScribeInfo.nIsPubConstant == 1)
			{
				SevConstantIO relateIO = new SevConstantIO
				{
					Name = text2,
					TypeName = leafIO.TypeName,
					Root = this
				};
				leafIO.RelateIO = relateIO;
			}
			else if (sevModule == null && text2.Contains("TRIGGER_STRING"))
			{
				SevIO relateIO2 = new SevIO
				{
					Name = "TRIGGER_STRING",
					TypeName = "string"
				};
				leafIO.RelateIO = relateIO2;
			}
			else
			{
				sevIO = sevModule.GetLeafIO(text2);
				SevIO combinRoot = leafIO.CombinRoot;
				SevIO combinRoot2 = sevIO.CombinRoot;
				leafIO.RelateIO = sevIO;
			}
		}
		foreach (KeyValuePair<SevIO, SevIO> item in dictionary)
		{
			item.Key.RelateIO = item.Value;
		}
	}

	internal void SetAllParams(object paramList)
	{
		if (paramList is ImvsSdkDefine.IMVS_MODULE_PARAM_LIST stParamList && true && stParamList.nParamNum != 0)
		{
			ServerSDKManager.serverSDKManager.mModuleManager.SetParamList(ID, stParamList);
			if (this is IMVSGroup)
			{
				OnPropertyChanged("IsEnableLoop");
			}
		}
	}

	internal void SetUserData(string property, object value, bool isEnd)
	{
		if (property == "ALL_USERDATA")
		{
			if (this is SevProcedure)
			{
				ServerSDKManager.serverSDKManager.mModuleManager.DeleteAllUIParamValue(ID);
				ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_LIST iMVS_UI_OBJECT_PARAM_INFO_LIST = (ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_LIST)value;
				if (iMVS_UI_OBJECT_PARAM_INFO_LIST == null)
				{
					return;
				}
				ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO[] array = iMVS_UI_OBJECT_PARAM_INFO_LIST.pUIObjParamInfo();
				for (int i = 0; i < iMVS_UI_OBJECT_PARAM_INFO_LIST.nParamNum; i++)
				{
					string text = SunEyeVision.Util.StringUtil.UTF8GetString(array[i].strParamName);
					if (!(text == "IsForbidden"))
					{
						if (array[i].pData == null)
						{
							UserData[text] = null;
						}
						else
						{
							UserData[text] = array[i].pData;
						}
					}
				}
				try
				{
					ReloadFuncChild(this)?.UpdateRootItem(property);
				}
				catch
				{
				}
				OnPropertyChanged("Position");
				return;
			}
			ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleIOBeSubscribed(ID, "");
			ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST2 = (ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST)iMVS_MODULE_SUBSCRIBE_INFO_LIST.Clone();
			ServerSDKManager.serverSDKManager.mModuleManager.DeleteAllUIParamValue(ID);
			ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_LIST iMVS_UI_OBJECT_PARAM_INFO_LIST2 = (ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_LIST)value;
			if (iMVS_UI_OBJECT_PARAM_INFO_LIST2 == null)
			{
				return;
			}
			ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO[] array2 = iMVS_UI_OBJECT_PARAM_INFO_LIST2.pUIObjParamInfo();
			for (int j = 0; j < iMVS_UI_OBJECT_PARAM_INFO_LIST2.nParamNum; j++)
			{
				string key = SunEyeVision.Util.StringUtil.UTF8GetString(array2[j].strParamName);
				if (array2[j].pData == null)
				{
					UserData[key] = null;
				}
				else
				{
					UserData[key] = array2[j].pData;
				}
			}
			try
			{
				ReloadFunc(this)?.UpdateRootItem(property);
			}
			catch
			{
			}
			Position = null;
			OnPropertyChanged("Position");
			return;
		}
		UserData[property] = (byte[])value;
		if (property.Contains("TargetIndex"))
		{
			string text2 = property.Substring("TargetIndex".Length);
			string sub = FullName.Substring(0, FullName.LastIndexOf('.') + 1) + text2;
			((SevModule)SevSolution.Instance[sub])?.OnPropertyChanged("TargetIndex");
		}
		else if (property.Contains("SourceIndex"))
		{
			string text3 = property.Substring("SourceIndex".Length);
			string sub2 = FullName.Substring(0, FullName.LastIndexOf('.') + 1) + text3;
			((SevModule)SevSolution.Instance[sub2])?.OnPropertyChanged("SourceIndex");
		}
		else if (property.Contains("[ParamRoot]"))
		{
			if (isEnd && ExternPathStartNodes.ContainsKey("[Display]"))
			{
				ReloadFunc(this)?.UpdateRootItem(property);
			}
		}
		else if (property.Contains("Position"))
		{
			Position = null;
			OnPropertyChanged("Position");
		}
		else if (property.Contains("IsForbidden"))
		{
			if (value != null)
			{
				byte[] array3 = (byte[])value;
				IsForbidden = ExternalCallHelper.BytesToStruct<bool>(array3, 0, array3.Length);
			}
		}
		else
		{
			OnPropertyChanged(property);
		}
	}

	internal void RecoverSubscribe(ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST m_list)
	{
		ImvsSdkDefine.IMVS_SUBSCRIBE_INFO[] array = m_list.pstSubscribeInfo();
		for (int i = 0; i < m_list.nNum; i++)
		{
			ImvsSdkDefine.IMVS_SUBSCRIBE_INFO subScribeInfo = array[i];
			List<SevModule> subScribeVisible = GetSubScribeVisible();
			SevModule sevModule = subScribeVisible.Single((SevModule p) => p.ID == subScribeInfo.nSubModuleID);
			string text = SunEyeVision.Util.StringUtil.UTF8GetString(subScribeInfo.strSubInput);
			string text2 = SunEyeVision.Util.StringUtil.UTF8GetString(subScribeInfo.strPubOutput);
			string text3 = SunEyeVision.Util.StringUtil.UTF8GetString(subScribeInfo.strIndex);
			uint nIndexModuleID = subScribeInfo.nIndexModuleID;
			uint nIsIndexConstant = subScribeInfo.nIsIndexConstant;
			SevIO leafIO = GetLeafIO(text2);
			SevModule sevModule2 = SevSolution.Instance.Modules.FirstOrDefault((SevModule p) => p.ID == 13000);
			if (sevModule2 != null)
			{
				subScribeVisible.Add(sevModule2);
			}
			SevIO sevIO = null;
			sevIO = sevModule.GetLeafIO(text);
			if (sevIO != null)
			{
				if (sevIO.RelateIO != null)
				{
					continue;
				}
				sevIO.RelateIO = leafIO;
			}
			if (string.IsNullOrEmpty(text3) || !(text3 != "All"))
			{
				continue;
			}
			if (nIsIndexConstant == 1)
			{
				SevConstantIO sevIO2 = new SevConstantIO
				{
					Name = text3
				};
				sevIO.InitRelateIndexIO(sevIO2);
				continue;
			}
			SevModule sevModule3 = subScribeVisible.FirstOrDefault((SevModule p) => p.ID == nIndexModuleID);
			SevIO leafIO2 = sevModule3.GetLeafIO(text3);
			if (leafIO2 == null && sevModule3.ID == 13000)
			{
				sevModule3.InitGlobalIo();
				leafIO2 = sevModule3.GetLeafIO(text3);
			}
			sevIO.InitRelateIndexIO(leafIO2);
		}
	}

	/// <summary>
	/// io初始化
	/// </summary>
	protected internal virtual void InitIO()
	{
		string[] array = fTimeStamp;
		foreach (string text in array)
		{
			if (_Outputs.GetIO(text) == null)
			{
				SevIO item = new SevIO
				{
					Name = text,
					Root = this,
					Parent = this,
					TypeName = "float",
					CustomVisibleA = false,
					CanSubscribeA = false,
					Visible = false,
					VisibleInResultTree = false
				};
				_Outputs.Add(item);
			}
		}
	}

	protected internal virtual int InitOutputDynamicIO()
	{
		int result = 0;
		try
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST moduOutputIOInfo = ServerSDKManager.serverSDKManager.mModuleManager.GetModuOutputIOInfo(ID);
			if (moduOutputIOInfo != null)
			{
				InitDynamicIO(moduOutputIOInfo, _Outputs);
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error($"Get output IO fail:{ex.Message},ID={ID}.");
			LogHelper.Error(ex.ToString());
			if (ex.InnerException != null)
			{
				LogHelper.Error($"Get output IO fail:{ex.InnerException.Message},ID={ID}.");
			}
			result = 1;
		}
		Outputs.OfType<DynamicSevIO>().ToList().ForEach((DynamicSevIO p) =>
		{
			p.SetIsReturnRelateValueProperty(value: false);
		});
		return result;
	}

	protected internal virtual int InitInputDynamicIO()
	{
		int result = 0;
		try
		{
			if (!(this is SevSolution))
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST moduInputIOInfo = ServerSDKManager.serverSDKManager.mModuleManager.GetModuInputIOInfo(ID);
				if (moduInputIOInfo != null)
				{
					InitDynamicIO(moduInputIOInfo, _Inputs);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error($"Get input IO fail:{ex.Message},ID={ID}.");
			LogHelper.Error(ex.ToString());
			if (ex.InnerException != null)
			{
				LogHelper.Error($"Get input IO fail:{ex.InnerException.Message},ID={ID}.");
			}
			result = 1;
		}
		return result;
	}

	/// <summary>
	/// 动态io初始化
	/// </summary>
	protected internal virtual void InitDynamicIO()
	{
		try
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST moduInputIOInfo = ServerSDKManager.serverSDKManager.mModuleManager.GetModuInputIOInfo(ID);
			if (moduInputIOInfo != null)
			{
				InitDynamicIO(moduInputIOInfo, _Inputs);
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error($"Get input IO fail:{ex.Message},ID={ID}.");
		}
		try
		{
			ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST moduOutputIOInfo = ServerSDKManager.serverSDKManager.mModuleManager.GetModuOutputIOInfo(ID);
			if (moduOutputIOInfo != null)
			{
				InitDynamicIO(moduOutputIOInfo, _Outputs);
			}
		}
		catch (Exception ex2)
		{
			LogHelper.Error($"Get output IO fail:{ex2.Message},ID={ID}.");
		}
		_Outputs.OfType<DynamicSevIO>().ToList().ForEach((DynamicSevIO p) =>
		{
			p.SetIsReturnRelateValueProperty(value: false);
		});
	}

	/// <summary>
	/// 重建叶子IO字典（内部使用）
	/// </summary>
	void ISevModule.RebuildLeafIODictionary()
	{
		if (this is ISevModuleSet)
		{
			leafIOs = leafIOs.ToList().ToDictionary((KeyValuePair<int, SevIO> p) => p.Key, (KeyValuePair<int, SevIO> p) => p.Value);
			leafIOsWithoutTimeStamp = leafIOsWithoutTimeStamp.ToList().ToDictionary((KeyValuePair<int, SevIO> p) => p.Key, (KeyValuePair<int, SevIO> p) => p.Value);
		}
		else
		{
			Outputs.leafIOs = Outputs.leafIOs.ToList().ToDictionary((KeyValuePair<int, SevIO> p) => p.Key, (KeyValuePair<int, SevIO> p) => p.Value);
			Outputs.leafIOsWithoutTimeStamp = Outputs.leafIOsWithoutTimeStamp.ToList().ToDictionary((KeyValuePair<int, SevIO> p) => p.Key, (KeyValuePair<int, SevIO> p) => p.Value);
		}
	}

	/// <summary>
	/// 添加io
	/// </summary>
	/// <param name="allIO"></param>
	internal void AddAllIO(SevIO allIO)
	{
		allIos.Add(allIO.Name.GetHashCode(), allIO);
		allIO.PropertyChanged += AllIO_PropertyChanged;
	}

	/// <summary>
	/// 移除io
	/// </summary>
	/// <param name="allIO"></param>
	internal void RemoveAllIO(SevIO allIO)
	{
		allIos.Remove(allIO.Name.GetHashCode());
		allIO.PropertyChanged -= AllIO_PropertyChanged;
	}

	/// <summary>
	/// io变化事件
	/// </summary>
	private void AllIO_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Name")
		{
			KeyValuePair<int, SevIO> keyValuePair = allIos.First((KeyValuePair<int, SevIO> p) => p.Value == sender);
			int key = keyValuePair.Key;
			string text = keyValuePair.Value.Name;
			int hashCode = text.GetHashCode();
			allIos.Remove(key);
			allIos.Add(hashCode, keyValuePair.Value);
			if (leafIOsWithoutTimeStamp.TryGetValue(key, out var _))
			{
				leafIOsWithoutTimeStamp.Remove(key);
				leafIOsWithoutTimeStamp.Add(hashCode, keyValuePair.Value);
			}
			if (leafIOs.TryGetValue(key, out var _))
			{
				leafIOs.Remove(key);
				leafIOs.Add(hashCode, keyValuePair.Value);
			}
		}
	}

	internal void AddLeafIO(SevIO leafIO)
	{
		if (!leafIOs.ContainsKey(leafIO.Name.GetHashCode()))
		{
			leafIOs.Add(leafIO.Name.GetHashCode(), leafIO);
			if (!fTimeStamp.Contains(leafIO.Name))
			{
				leafIOsWithoutTimeStamp.Add(leafIO.Name.GetHashCode(), leafIO);
			}
		}
	}

	internal void RemoveLeafIO(SevIO leafIO)
	{
		leafIOs.Remove(leafIO.Name.GetHashCode());
		if (!fTimeStamp.Contains(leafIO.Name))
		{
			leafIOsWithoutTimeStamp.Remove(leafIO.Name.GetHashCode());
		}
	}

	internal virtual void InitDynamicIO(ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST list, SevIOCollection sevIOCollection)
	{
		if (list != null && list.nNum != 0)
		{
			for (int i = 0; i < list.nNum; i++)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO info = (ImvsSdkDefine.IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(list.pstModuIoInfo + i * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)), typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
				AnalysisIOInfo(info, sevIOCollection);
			}
		}
	}

	private void RemoveDynamicIO(SevIOCollection sevIOCollection)
	{
		for (int num = sevIOCollection.Count; num > 0; num--)
		{
			if (sevIOCollection[num - 1] is DynamicSevIO dynamicSevIO)
			{
				dynamicSevIO.RemoveSelf();
			}
		}
	}

	internal void RemoveDynamicIn()
	{
		RemoveDynamicIO(Inputs);
	}

	internal void RemoveDynamicOut()
	{
		RemoveDynamicIO(Outputs);
	}

	private SevIO GetInput(string name)
	{
		return Inputs[name];
	}

	private SevIO GetOutput(string name)
	{
		return Outputs[name];
	}

	/// <summary>
	/// 复制粘贴io数据
	/// </summary>
	internal void PasteIO(IList<SevIO> oldIo, IList<SevIO> newIo, Dictionary<object, object> modu_map)
	{
		foreach (SevIO oldIoChild in oldIo)
		{
			SevIO sevIO = newIo.FirstOrDefault((SevIO p) => p.Name == oldIoChild.Name);
			if (sevIO == null)
			{
				continue;
			}
			if (oldIoChild.RelateIO != null)
			{
				if (oldIoChild.RelateIO is SevConstantIO)
				{
					SevConstantIO relateIO = new SevConstantIO
					{
						Name = oldIoChild.RelateIO.Name,
						TypeName = oldIoChild.RelateIO.TypeName,
						Root = sevIO.Root
					};
					sevIO.RelateIO = relateIO;
					continue;
				}
				SevModule sevModule = oldIoChild.RelateIO.Root;
				if (sevModule != null && sevModule.ID == 13000)
				{
					sevIO.RelateIO = oldIoChild.RelateIO;
					continue;
				}
				object value = modu_map.Where((KeyValuePair<object, object> p) => p.Key == oldIoChild.RelateIO.Root).FirstOrDefault().Value;
				if (value == null)
				{
					if (oldIoChild.RelateIO.Name.Contains("TRIGGER_STRING"))
					{
						SevIO relateIO2 = new SevIO
						{
							Name = "TRIGGER_STRING",
							TypeName = "string"
						};
						sevIO.RelateIO = relateIO2;
					}
					else if (oldIoChild.RelateIO.Root.Parent == oldIoChild.Root)
					{
						string fullName = oldIoChild.RelateIO.FullName;
						string text = fullName.Substring(fullName.LastIndexOf(oldIoChild.RelateIO.Root.Name));
						string sub = FullName + "." + text;
						SevIO sevIO2 = (SevIO)SevSolution.Instance[sub];
						if (sevIO2 != null)
						{
							sevIO.RelateIO = sevIO2;
						}
					}
					else if (oldIoChild.RelateIO.Root.Parent == sevIO.Root.Parent)
					{
						if (oldIoChild.RelateIO.Root != oldIoChild.Root.Parent)
						{
							sevIO.RelateIO = oldIoChild.RelateIO;
							sevIO.RelateIndex = oldIoChild.RelateIndex;
						}
					}
					else if (oldIoChild.RelateIO.Root == sevIO.Root.Parent)
					{
						sevIO.RelateIO = oldIoChild.RelateIO;
						sevIO.RelateIndex = oldIoChild.RelateIndex;
					}
				}
				else
				{
					sevIO.RelateIO = (value as SevModule).GetIO(oldIoChild.RelateIO.Name);
					if (oldIoChild.RelateIndex == null)
					{
						sevIO.RelateIndex = null;
					}
					else if (oldIoChild.RelateIndex is SevConstantIO)
					{
						SevConstantIO relateIndex = new SevConstantIO
						{
							Name = oldIoChild.RelateIndex.Name,
							TypeName = oldIoChild.RelateIndex.TypeName
						};
						sevIO.RelateIndex = relateIndex;
					}
					else
					{
						sevIO.RelateIndex = (value as SevModule).GetIO(oldIoChild.RelateIndex.Name);
					}
				}
			}
			else
			{
				PasteIO(oldIoChild.Childs, sevIO.Childs, modu_map);
			}
		}
		relateIO_IsLoaded = true;
	}

	internal SevIO GetLeafIO(string name)
	{
		SevIO leafIO = Outputs.GetLeafIO(name);
		if (leafIO == null)
		{
			leafIO = Inputs.GetLeafIO(name);
		}
		return leafIO;
	}

	private SevIO GetIoByPath(string str)
	{
		if (string.IsNullOrEmpty(str) || !str.Contains('.'))
		{
			return null;
		}
		int num = str.IndexOf(' ', 0);
		if (num < 0)
		{
			return null;
		}
		string s = str.Substring(0, num);
		int result = -1;
		if (!int.TryParse(s, out result))
		{
			return null;
		}
		SevModule aroundModule = GetAroundModule(result);
		if (aroundModule == null)
		{
			return null;
		}
		string[] source = str.Split('.');
		string sub = source.Last();
		return aroundModule[sub] as SevIO;
	}

	private SevModule GetAroundModule(int id)
	{
		if (id == 13000)
		{
			return SevSolution.Instance.Modules.FirstOrDefault((SevModule p) => p.ID == id);
		}
		if (Parent is SevModuleSet sevModuleSet)
		{
			if (sevModuleSet.ID == id)
			{
				return sevModuleSet;
			}
			return sevModuleSet.Modules.FirstOrDefault((SevModule p) => p.ID == id);
		}
		return null;
	}

	/// <summary>
	/// 根据名称获取io
	/// </summary>
	private SevIO GetInputIOWithLeafByName(IList<SevIO> inputs, string inputName)
	{
		foreach (SevIO item in inputs.Where((SevIO p) => !p.IsLeafNode))
		{
			if (item.Name == inputName)
			{
				return item;
			}
			SevIO inputIOWithLeafByName = GetInputIOWithLeafByName(item.Childs, inputName);
			if (inputIOWithLeafByName != null)
			{
				return inputIOWithLeafByName;
			}
		}
		return null;
	}

	/// <summary>
	/// 获得本模块指定类型的组合输出
	/// </summary>
	private IEnumerable<SevIO> GetAllCombinationByType(string typeName, SevIOCollection sevIOCollection)
	{
		List<SevIO> list = new List<SevIO>();
		GetAllCombinationByType(sevIOCollection, typeName, list);
		return list;
	}

	/// <summary>
	/// 获得本模块指定类型的组合输入
	/// </summary>
	private void GetAllCombinationByType(IList<SevIO> inputs, string typeName, IList<SevIO> sevIOs)
	{
		foreach (SevIO item in inputs.Where((SevIO p) => !p.IsLeafNode))
		{
			if (item.TypeName == typeName)
			{
				sevIOs.Add(item);
			}
			GetAllCombinationByType(item.Childs, typeName, sevIOs);
		}
	}

	internal void OnModuleResultCallBack(object result, uint excuteCount)
	{
		ModuleResultCallBackArrived?.Invoke(this, new ValueEventArgs
		{
			Value = result,
			ExecuteCount = excuteCount
		});
	}

	internal void OnAsyncModuleResultCallBackArrived(ValueEventArgs args)
	{
		asyncModuleResultCallBackArrived?.Invoke(this, args);
	}

	/// <summary>
	/// 参数变化
	/// </summary>
	/// <param name="key"></param>
	internal virtual void OnModuleParamChanged(string key)
	{
		ModuleParamChanged?.Invoke(this, new ValueEventArgs
		{
			Value = key
		});
	}

	/// <summary>
	/// 模块执行
	/// </summary>
	public virtual void Run()
	{
		if (!((ISevSolution)SevSolution.Instance).IsContinuousSelfExecute)
		{
			((ISevProcedure)Root)?.SetInnerModuleIsSelfRuning(true);
			IsRunning = true;
		}
		try
		{
			ServerSDKManager.serverSDKManager.mModuleManager.SelfRun(moduleInfo.nNodeID);
		}
		catch (SevCoreException ex)
		{
			((ISevProcedure)Root)?.SetInnerModuleIsSelfRuning(false);
			IsRunning = false;
			throw ex;
		}
	}

	/// <summary>
	/// 刷新配置状态
	/// </summary>
	public virtual void ReFlashReadyState()
	{
		IsReady = Inputs.IsReady;
		// 【就绪诊断·临时】两进程下节点红框定位：记录判定结果与未就绪端口（含 IsForce 与 RelateIO 状态），
		// 对照单进程（RemoteBusiness 未开）同一模块的判定差异。
		if (IsReady == false)
		{
			try
			{
				System.Collections.Generic.List<string> unReady = new System.Collections.Generic.List<string>();
				foreach (SevIO io in Inputs)
				{
					if (io != null && !io.IsReady)
					{
						unReady.Add($"{io.Name}(IsForce={io.IsForce},Relate={(io.RelateIO != null)},HasValue={io.Value != null})");
					}
				}
				SunEyeVision.Log.LogHelper.Info(
					$"[就绪诊断] 模块={Name} id={ID} 未就绪={IsReady == false} 端口={string.Join("; ", unReady)}");
			}
			catch (Exception ex)
			{
				SunEyeVision.Log.LogHelper.Error("就绪诊断失败:" + ex.Message);
			}
		}
	}

	/// <summary>
	/// 托管执行入口。
	///
	/// 原厂每个工具的原生模块 dll 导出 <c>Process</c> 完成实际计算，服务端调度时调用它；
	/// 本产品没有原生模块，改由模块类覆写本方法实现同一职责（读输入端口 → 计算 → 写输出端口）。
	/// 基类明确报「未实现」，不静默返回成功，避免把还没迁移执行的工具当成跑通。
	/// </summary>
	public virtual void ExecuteModule()
	{
		throw new NotSupportedException($"模块 {StrModuleName ?? GetType().Name} 未实现执行入口");
	}

	/// <summary>
	/// 由框架填写的输出端口（模块状态、模块耗时等每个模块都有的框架级输出）。
	/// 端口不存在时忽略：不同工具声明的端口集合不同，框架级输出属于「有则填」。
	/// </summary>
	internal void PublishFrameworkOutput(string ioName, object[] values)
	{
		foreach (SevIO io in Outputs)
		{
			if (io.Name == ioName)
			{
				PublishOutputValue(io, values);
				return;
			}
		}
	}

	/// <summary>
	/// 参数值变化钩子。
	///
	/// 原厂由服务端处理参数写入的业务含义（例如图像源把 <c>AddImage</c> 这个写入动作
	/// 解释成「把该路径加入图片列表」，并回写 <c>ImageNumber</c> / <c>ImagePath{i}</c>）；
	/// 本产品没有服务端，需要落地业务含义的模块在这里接住。
	/// 默认不做任何事：参数的存取本身已由参数表完成。
	/// </summary>
	protected virtual void OnParamChanged(string key, string value)
	{
	}

	/// <summary>由参数存储层在写入成功后调用 <see cref="OnParamChanged"/>（同程序集内的入口）。</summary>
	internal void NotifyParamChanged(string key, string value)
	{
		OnParamChanged(key, value);
	}

	/// <summary>
	/// 二进制参数变化钩子。
	///
	/// 与 <see cref="OnParamChanged"/> 对称，用于「一次写入动作需要被模块解释」的命令型参数：
	/// 原厂服务端把 <c>AddVar</c> / <c>ModifyVar</c> / <c>GlobalValueImport</c> 这类参数解释成
	/// 对模块内部数据的修改（全局变量模块由此维护变量表并回写
	/// <c>VarCount</c> / <c>GlobalValueList</c>），本产品没有服务端，由模块在这里接住。
	/// 载荷不回传：模块按主分支既有做法从自己的二进制参数表读取（<c>CommandBytes</c> / <c>ReadBinaryParam</c>），
	/// 保持一条读取路径。
	/// 默认不做任何事：参数的存取本身已由参数表完成。
	/// </summary>
	protected virtual void OnBinaryParamChanged(string key)
	{
	}

	/// <summary>由参数存储层在二进制写入成功后调用 <see cref="OnBinaryParamChanged"/>（同程序集内的入口）。</summary>
	internal void NotifyBinaryParamChanged(string key)
	{
		OnBinaryParamChanged(key);
	}

	/// <summary>
	/// 方案参数恢复完成回调。
	///
	/// 原厂由服务端反序列化模块状态并同步模块内部数据（例如全局变量模块的变量表，
	/// 其真源是模块对象内的 <c>map&lt;name, IMVS_VARIABLE&gt;</c>，方案参数只是它的对外投影）。
	/// 本产品由文件容器直接写参数表，需要在恢复后由模块据此重建内部状态。
	/// 默认不做任何事：只把参数表当唯一状态的模块无需实现。
	/// </summary>
	protected virtual void OnParamsRestored()
	{
	}

	/// <summary>由文件容器在参数恢复完成后调用 <see cref="OnParamsRestored"/>（同程序集内的入口）。</summary>
	internal void NotifyParamsRestored()
	{
		OnParamsRestored();
	}

	/// <summary>
	/// 该参数键是否只承载「命令」语义、不参与方案持久化。
	///
	/// 原厂服务端在参数写入时就把这类参数消费成模块状态（例如全局变量模块的
	/// <c>AddVar</c> / <c>ModifyVar</c> / <c>DeleteVar</c> / 分组命令），命令本身不落盘；
	/// 本产品由模块在 <see cref="OnParamChanged"/> / <see cref="OnBinaryParamChanged"/> 里消费，
	/// 若照常写盘会让方案文件带上一次性命令与无效指针。
	/// 默认返回 false：只把参数当持久状态的模块无需实现。
	/// </summary>
	protected virtual bool IsTransientParam(string key)
	{
		return false;
	}

	/// <summary>由文件容器在写盘前询问参数是否落盘（同程序集内的入口）。</summary>
	internal bool IsTransientParamCore(string key)
	{
		return IsTransientParam(key);
	}

	/// <summary>
	/// 二进制参数是否已存在（例如 ROI 的 RoiType 由参数对象写入，首次创建时需要判断是否要写默认值）。
	/// </summary>
	protected bool HasBinaryParam(string key)
	{
		return ParamBinary.ContainsKey(key);
	}

	/// <summary>
	/// 写入二进制参数的默认值（仅在该参数不存在时写入，已存在则保持原值）。
	/// 原厂这些参数由模块参数对象/原生模块在创建时建立，本产品由工具在 OnModuleCreated 里补。
	/// </summary>
	protected void SetBinaryParamDefault(string key, byte[] value)
	{
		if (!ParamBinary.ContainsKey(key))
		{
			ParamBinary[key] = value ?? Array.Empty<byte>();
		}
	}

	/// <summary>读取字符串参数（不存在返回 false，不抛异常；用于模块自有派生参数）。</summary>
	protected bool TryGetParam(string key, out string value)
	{
		return ParamValues.TryGetValue(key, out value);
	}

	/// <summary>读取二进制参数（不存在返回 false，不抛异常）。</summary>
	protected bool TryGetBinaryParam(string key, out byte[] value)
	{
		return ParamBinary.TryGetValue(key, out value);
	}

	/// <summary>
	/// 写入模块自有的字符串参数（模块内部派生的状态，如模型槽位名/序号），
	/// 不触发 <see cref="OnParamChanged"/>，避免把内部写回当成用户命令再次执行。
	/// </summary>
	protected void SetParamValue(string key, string value)
	{
		ParamValues[key] = value ?? string.Empty;
		SevSolution.MarkModified();
	}

	/// <summary>写入模块自有的二进制参数，不触发 <see cref="OnBinaryParamChanged"/>。</summary>
	protected void SetBinaryParamValue(string key, byte[] value)
	{
		ParamBinary[key] = value ?? Array.Empty<byte>();
		SevSolution.MarkModified();
	}

	/// <summary>
	/// 写入运行时参数：不触发 <see cref="OnParamChanged"/>，也不标记方案已修改。
	/// 原厂服务端在执行过程中更新 <c>CurrentImagePath</c> 这类运行态参数（如图像源执行时切到下一张），
	/// 属于运行状态而非用户编辑，不应让关闭方案时弹出保存提示。
	/// </summary>
	protected void SetRuntimeParamValue(string key, string value)
	{
		ParamValues[key] = value ?? string.Empty;
	}

	/// <summary>写入运行时二进制参数：不触发回调，也不标记方案已修改（与 <see cref="SetRuntimeParamValue"/> 配对）。</summary>
	protected void SetRuntimeBinaryParamValue(string key, byte[] value)
	{
		ParamBinary[key] = value ?? Array.Empty<byte>();
	}

	/// <summary>移除模块自有参数（字符串与二进制同键一并移除，用于模型槽位收缩）。</summary>
	protected void RemoveParam(string key)
	{
		ParamValues.Remove(key);
		ParamBinary.Remove(key);
	}

	/// <summary>
	/// 本轮执行实际写入过的输出端口及固化值，按写入顺序。
	/// 对应原厂每次执行新建一份 <c>CSingleModuleRst</c>、字段在 <c>VM_M_SetString/SetInt/…</c> 写入时才创建
	/// （ModuleFrame/02708_1800f4900 构造只建空容器；02743_1800f9c80 NewFieldResult 按需建字段）。
	/// 平台不按声明补字段：模块没写就没有，NG/异常轮同样只上报已写内容。
	/// 固化时机＝写入时（原厂 02743 写入即固化语义）：执行线程在此刻把 (端口, 值) 快照存下，
	/// 上报构造从快照取，不再回读端口现值（端口在回调写入前保持上一轮回调值）。
	/// </summary>
	private readonly List<(SevIO Io, object[] Values)> executionResultWrites = new List<(SevIO, object[])>();

	/// <summary>执行开始：清空本轮结果写入记录（等价原厂为该次执行新建结果对象）。</summary>
	internal void BeginResultExecution()
	{
		executionResultWrites.Clear();
		// 每轮从「未自报」开始：工具本轮没判 → 引擎按执行是否异常决定状态，
		// 避免上一轮的 NG 判定残留到本轮。
		ReportedResultOk = null;
	}

	/// <summary>本轮实际写入的输出端口与固化值（结果上报只取这些字段）。</summary>
	internal IReadOnlyList<(SevIO Io, object[] Values)> ResultWrites => executionResultWrites;

	/// <summary>
	/// 模块执行线程发布输出结果。
	///
	/// 原厂时序（队员#5 接缝实证，VmSolution.cs:4239-4343）：客户端端口的<b>唯一写入者是结果
	/// 回调</b>（MModuleManager_OnModuleResultCallBack → SetValue → SevIO.SetValueFromServer 带
	/// needRaiseEvent 触发 ValueChanged 驱动 UI），模块执行线程从不直写客户端端口；结果数据在
	/// 写入时即固化（原生 02743 NewFieldResult 写入即建字段）。
	/// 此前本仓在此直写 <c>io.Value</c> 并即时触发 ValueChanged，与回调形成双写，回调清空判据
	/// （module.ExecuteCount vs result.nExecuteCount，VmSolution.cs:4256-4270）因执行线程先行
	/// 推进 io.ExecuteCount 而时序错乱——实测表现为"预编译+执行后 out0=0、in0 显示无结果"。
	/// 现改为：只做类型规整并把 (端口, 固化值) 快照存入结果记录，端口写入与 UI 刷新全部交还回调链。
	/// 端口为空直接报错，避免拼错端口名后静默丢结果。
	/// </summary>
	protected void PublishOutputValue(SevIO io, object[] values)
	{
		if (io == null)
		{
			throw new InvalidOperationException($"模块 {StrModuleName ?? GetType().Name} 的输出端口为空");
		}
		// 原厂端口值的承载类型＝服务端结果结构字段类型（SevIO.SetValueFromServer：
		// string → IMVS_MODULE_STRING_VALUE_EX[]、byte → IMVS_MODULE_BYTEDATA_VALUE_EX_Data[]）。
		// 工具直接给裸 string/byte 时，按原厂类型做判定的读端取不到值——
		// 例如 ImageListPanelBase.GetModuleSel 用 `array.GetValue(0) is IMVS_MODULE_STRING_VALUE_EX`
		// 读 CurImagePath，判定失败会直接 return，执行期缩略图选中项不跟随。
		values = NormalizePortValues(io, values);
		LogHelper.Debug($"固化输出结果:{io.Name},值元素={values?.Length ?? 0},ExecuteCount={ExecuteCount}");
		// 同名端口重复写入＝更新固化值（原厂 02743 NewFieldResult 按名建/更新字段，不产生重复字段）。
		executionResultWrites.RemoveAll(x => x.Io == io);
		executionResultWrites.Add((io, values));
	}

	/// <summary>
	/// 给 string 类型输出端口写值。
	/// 原厂的 string 结果承载类型是 <see cref="ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX"/> 数组，
	/// 由 <see cref="PublishOutputValue"/> 的规整逻辑（<c>NormalizePortValues</c>）统一转换；
	/// 这里只做一层收口，供变量模块等按字符串写入时复用同一链路。
	/// </summary>
	protected void PublishStringOutputValue(SevIO io, params string[] values)
	{
		if (values == null)
		{
			throw new ArgumentNullException(nameof(values));
		}
		PublishOutputValue(io, values.Cast<object>().ToArray());
	}

	/// <summary>
	/// 把工具发布的裸值规整为原厂端口承载类型。
	/// 原厂口径（SevIO.SetValueFromServer 的 nParamType 1-7）：
	/// int/float/double = 裸数组（pIntValue/pFloatValue/pDoubleValue），无需包装；
	/// string/byte = 结构体包装；image/chunk = IMVS_MODULE_CHUNK_VALUE_EX_Data[]（共享内存形态）。
	/// 图像端口的直写契约：本产品工具直接发布 ImageData（单进程形态，无共享内存），
	/// 消费侧 Object.FillImageValue/FillPcdNormalImageValue 对 chunk 结构与 ImageData 双分支判定
	/// （Object.cs:402/448/475/501）；执行计数校验字段（NeedCheckExecuteCount）只影响
	/// 文件/共享内存路径的旧值防护（Byte2ImageSource.GetImageBufferByFileNameDirectly:261-265），
	/// 直写内存 Buffer 路径不消费该字段，故 ImageData 原样放行。
	/// 发布既非 ImageData 也非 chunk 结构的值视为开发期错误，直接报错（不静默放行）。
	/// </summary>
	private static object[] NormalizePortValues(SevIO io, object[] values)
	{
		if (values == null || values.Length == 0)
		{
			return values;
		}
		switch (io.TypeName)
		{
			case "string":
				if (values[0] is ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX)
				{
					return values;
				}
				return Array.ConvertAll(values, value => (object)new ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX
				{
					strValue = value?.ToString() ?? string.Empty,
					nReserved = new uint[4]
				});
			case "byte":
				if (values[0] is ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX_Data)
				{
					return values;
				}
				return Array.ConvertAll(values, value => (object)new ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX_Data
				{
					hexValue = value as byte[] ?? Array.Empty<byte>()
				});
			case "image":
			case "chunk":
				if (values[0] is ImageData or ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data)
				{
					return values;
				}
				throw new InvalidOperationException(
					$"端口 {io.Name}（{io.TypeName}）发布了不支持的值类型 {values[0]?.GetType().Name}："
					+ "image/chunk 端口只接受 ImageData（直写契约）或 IMVS_MODULE_CHUNK_VALUE_EX_Data（原厂形态）。");
			default:
				return values;
		}
	}

	/// <summary>
	/// 强刷状态用于userdata与isready不同步的情况
	/// </summary>
	private void ReflashReadyStateToServer()
	{
		ReFlashReadyState();
		UserData["IsReady"] = ((!IsReady.Value) ? new byte[1] : new byte[1] { 1 });
	}

	/// <summary>
	/// 获取io节点
	/// </summary>
	public override object GetNode(string key)
	{
		if (!(key == "Outputs"))
		{
			if (key == "Inputs")
			{
				return Inputs;
			}
			return GetIO(key);
		}
		return Outputs;
	}

	/// <summary>
	/// 移除输入输出io
	/// </summary>
	public void RemoveIo(string ioName, SevIO io)
	{
		if (ioName == "Input")
		{
			io.RelateIO = null;
			Inputs.Remove(io);
		}
		else if (ioName == "Output")
		{
			Outputs.Remove(io);
		}
	}

	/// <summary>
	/// 强制刷新结果
	/// </summary>
	public void RefreshResultForce()
	{
		if (Root != null && !ReportResultEnable)
		{
			RefreshResult();
		}
	}

	/// <summary>
	/// 初始化全局变量模块的io
	/// </summary>
	public virtual void InitGlobalIo()
	{
	}

	/// <summary>
	/// 获取可订阅模块信息
	/// </summary>
	/// <returns></returns>
	public IEnumerable<SevModule> GetSubscribleModules(bool isOutput)
	{
		IEnumerable<SevModule> enumerable = null;
		if (isOutput)
		{
			enumerable = ((!(this is SevModuleSet)) ? new object[1] { Parent }.Concat((Parent as SevModuleSet).Modules).OfType<SevModule>() : (this as SevModuleSet).Modules);
		}
		else
		{
			enumerable = new object[1] { Parent }.Concat((Parent as SevModuleSet).Modules).OfType<SevModule>();
			if (this is IMVSGroup { IsEnableLoop: not false } iMVSGroup)
			{
				enumerable = enumerable.Concat(iMVSGroup.Modules);
			}
		}
		return enumerable.Concat(SevSolution.Instance.Modules.Where((SevModule p) => p.ID == 13000));
	}

	/// <summary>
	/// 获取所有userdata
	/// </summary>
	/// <returns></returns>
	public object GetAllUserData()
	{
		return ServerSDKManager.serverSDKManager.mModuleManager.GetUIParamValueByObject(ID)?.Clone();
	}

	/// <summary>
	/// 获取模型
	/// </summary>
	/// <returns></returns>
	public virtual byte[] GetModel()
	{
		return null;
	}

	/// <summary>
	/// 导入模型
	/// </summary>
	/// <param name="model"></param>
	public virtual void ImportModel(object model)
	{
	}

	/// <summary>
	/// 导入工具模型/模板文件（原厂 <c>IMVS_ImportModuleData</c> 交给工具自身 ImportModelData 消费）。
	/// 框架负责把数据送到模块；具体格式由工具解释。默认返回 false（工具未实现），不静默成功。
	/// </summary>
	/// <param name="dataType">原厂 0=二进制 1=文件路径</param>
	/// <param name="data">数据块或路径字节（UTF-8）</param>
	public virtual bool ImportModelData(uint dataType, byte[] data)
	{
		return false;
	}

	/// <summary>
	/// 导入流程或Group时做特殊处理
	/// </summary>
	public virtual void ImportProcess()
	{
	}

	/// <summary>
	/// 获取订阅模块列表
	/// </summary>
	/// <returns></returns>
	public List<SevModule> GetRelatedModules()
	{
		List<SevModule> list = new List<SevModule>();
		foreach (SevIO input in Inputs)
		{
			SevModule sevModule = input.RelateIO?.Root;
			if (sevModule != null && !list.Contains(sevModule))
			{
				list.Add(sevModule);
			}
		}
		return list;
	}

	/// <summary>
	/// 从输入和输入中查找一个名为name的IO对象，输入输出默认不同名
	/// </summary>
	/// <param name="name"></param>
	/// <returns></returns>
	public SevIO GetIO(string name)
	{
		if (!string.IsNullOrEmpty(name) && name[0] == '(' && name[name.Length - 1] == ')')
		{
			name = name.Substring(1, name.Length - 2);
		}
		SevIO output = GetOutput(name);
		if (output != null)
		{
			return output;
		}
		return GetInput(name);
	}

	/// <summary>
	/// 根据名称获得组合输入
	/// </summary>
	/// <returns></returns>
	public SevIO GetInputIOWithLeafByName(string inputName)
	{
		return GetInputIOWithLeafByName(Inputs, inputName);
	}

	/// <summary>
	/// 根据名称获得组合输出
	/// </summary>
	/// <returns></returns>
	public SevIO GetOutputIOWithLeafByName(string inputName)
	{
		return GetInputIOWithLeafByName(Outputs, inputName);
	}

	/// <summary>
	/// 获取连接到本模块的连线
	/// </summary>
	/// <returns></returns>
	public IList GetPreModules()
	{
		return PreModules;
	}

	/// <summary>
	/// 获取前置模块
	/// </summary>
	public void DeGetFrontOutputItems(IList allInputDiagramItem)
	{
		IList preModules = GetPreModules();
		foreach (SevModule item in preModules)
		{
			if (!allInputDiagramItem.Contains(item))
			{
				allInputDiagramItem.Add(item);
				item.DeGetFrontOutputItems(allInputDiagramItem);
			}
		}
	}

	/// <summary>
	/// 获取前置模块
	/// </summary>
	public void GetFrontOutputItems(IList allInputDiagramItem)
	{
		DeGetFrontOutputItems(allInputDiagramItem);
		if (Parent != null && !(Parent is SevSolution))
		{
			allInputDiagramItem.Add(Parent);
		}
	}

	/// <summary>
	/// 获取前置模块
	/// </summary>
	/// <param name="predicate"></param>
	/// <returns></returns>
	public List<SevModule> GetFrontParamItems()
	{
		List<SevModule> list = new List<SevModule>();
		GetFrontOutputItems(list);
		return list;
	}

	/// <summary>
	/// 获取本模块后续的连线
	/// </summary>
	/// <returns></returns>
	public IList GetNextModules()
	{
		return NextModules;
	}

	/// <summary>
	/// 获取后置模块
	/// </summary>
	public void DeGetBackOutputItems(IList allInputDiagramItem)
	{
		IList nextModules = GetNextModules();
		foreach (SevModule item in nextModules)
		{
			if (!allInputDiagramItem.Contains(item))
			{
				allInputDiagramItem.Add(item);
				item.DeGetBackOutputItems(allInputDiagramItem);
			}
		}
	}

	/// <summary>
	/// 获取前模块与当前模块之间的所有路径上模块(包括起始自身)
	/// </summary>
	/// <param name="startModule"> 起始模块</param>
	/// <returns></returns>
	public List<SevModule> GetFrontToCurParamItems(SevModule startModule)
	{
		List<SevModule> list = new List<SevModule>();
		List<SevModule> list2 = new List<SevModule>();
		startModule.DeGetBackOutputItems(list2);
		list2.Add(startModule);
		foreach (object frontModule in FrontModules)
		{
			if (list2.Contains(frontModule) && !list.Contains(frontModule) && frontModule is SevModule item)
			{
				list.Add(item);
			}
		}
		return list;
	}

	/// <summary>
	/// 获得前项模块中对应类型的组合输出
	/// </summary>
	/// <param name="typeName"></param>
	/// <returns></returns>
	public IList GetFrontIOWithLeafItemsByName(string typeName)
	{
		List<SevIO> list = new List<SevIO>();
		List<SevModule> frontParamItems = GetFrontParamItems();
		if (SevSolution.Instance.AllModules.ContainsKey(13000u))
		{
			frontParamItems.Add(SevSolution.Instance.AllModules[13000u]);
		}
		ISevModule sevModule = ((this is ISevModuleSet) ? (this as ISevModuleSet).LocalVariablModule : (Parent as ISevModuleSet).LocalVariablModule);
		if (sevModule != null)
		{
			frontParamItems.Add(sevModule as SevModule);
		}
		foreach (SevModule item in frontParamItems)
		{
			if (item == Parent)
			{
				list.AddRange(item.GetAllCombinationByType(typeName, item.Inputs));
			}
			else
			{
				list.AddRange(item.GetAllCombinationByType(typeName, item.Outputs));
			}
		}
		return (from p in list
			where p.CanSubscribeA && p.Visible
			select p.ModulePathName.ToString()).ToList();
	}

	/// <summary>
	/// 导入模块
	/// </summary>
	/// <returns></returns>
	public virtual object Import(ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INFO info, ModelBase moduset)
	{
		ImvsSdkDefine.IMVS_MODULE_INFO created = ServerSDKManager.serverSDKManager.mModuleManager.ImportModuleDataEx(info);
		// 单进程：导入已在对象图里按 created.nNodeID 就地建好节点（原厂由服务端建、客户端再建本地副本），
		// 存在则直接挂到父节点下复用，不再用 info 另建实例（否则同 ID 两个对象，参数会丢）。
		if (SevSolution.Instance.AllModules.TryGetValue(created.nNodeID, out SevModule existing)
			&& existing != null && !ReferenceEquals(existing, this))
		{
			if (existing.Parent == null && moduset != null)
			{
				existing.PreAddModuleTo(moduset);
				(moduset as IChildren)?.Children.Add(existing);
			}
			SevSolution.MarkModified();
			return null;
		}
		Init(created, moduset);
		SevSolution.Instance.AllModules.AddOrUpdate(ID, this, (uint oldKey, SevModule oldValue) => this);
		SevSolution.MarkModified();
		return null;
	}

	/// <summary>
	/// 复制参数
	/// </summary>
	/// <returns></returns>
	public bool PasteParam(object copyInfo)
	{
		try
		{
			string sub = (string)copyInfo;
			object obj = SevSolution.Instance[sub];
			if (obj is SevModule sevModule)
			{
				if (sevModule.StrModuleName != StrModuleName)
				{
					return false;
				}
				if (sevModule == this)
				{
					return false;
				}
				object moduleAllParams = GetModuleAllParams();
				string displayName = AppLocalizationService.GetLang("Lang_Edit") + FullName + AppLocalizationService.GetLang("Tab_Params");
				Ioc.Get<IUnRedoService>()?.Register(new ParamUnRedoOperation(Param_Redo, Param_Undo, Param_Update, new UnRedo_ParamsData
				{
					ModuleFullName = FullName,
					OldParamList = moduleAllParams,
					NewParamList = null
				}), displayName);
				ServerSDKManager.serverSDKManager.mModuleManager.CopyModuleAlgParam(sevModule.ID, ID);
				Dictionary<object, object> dictionary = new Dictionary<object, object>();
				dictionary.Add(sevModule, this);
				if (sevModule.Params.Data != null)
				{
					(sevModule.Params.Data as IUpdateItemRoot)?.UpdateSingleParamBind(sevModule, this);
				}
				return true;
			}
		}
		catch (SevCoreException)
		{
		}
		return false;
	}

	/// <summary>
	/// 重置算法参数
	/// </summary>
	/// <returns></returns>
	public void ResetParam()
	{
		try
		{
			ServerSDKManager.serverSDKManager.mModuleManager.SetDefaultParamList(ID);
		}
		catch (SevCoreException ex)
		{
			throw new Exception(ErrorCodeInfo.GetErrorInfo(ex.errorCode));
		}
	}

	/// <summary>
	/// 释放 dispose
	/// </summary>
	public virtual void Dispose()
	{
		InnerDispose();
	}

	private void InnerDispose()
	{
		try
		{
			IsOnDispose = true;
			if (disposedValue)
			{
				return;
			}
			Dictionary<uint, List<uint?>> nModuleIDList = new Dictionary<uint, List<uint?>>();
			ISevModule sevModule;
			if (this is ISevGroup)
			{
				GetAllModulesIDFroVar(ref nModuleIDList);
			}
			else if ((sevModule = this) != null && sevModule.Parent is SevModuleSet sevModuleSet)
			{
				nModuleIDList.Add(sevModuleSet.ID, new List<uint?>
				{
					(sevModule.Parent as ISevModuleSet).LocalVariablModule?.ID,
					ID
				});
			}
			ClearVarBindResultRelation(nModuleIDList);
			object obj = null;
			if (!IsGlobalModu)
			{
				IUnRedoService unRedoService = Ioc.Get<IUnRedoService>();
				if (unRedoService != null && unRedoService.IsNeedExport())
				{
					obj = Export();
				}
			}
			if (this is SevModuleSet sevModuleSet2)
			{
				sevModuleSet2.DeleteInnerModules();
			}
			SevModuleSet sevModuleSet3 = Parent as SevModuleSet;
			for (int num = PreModules.Count - 1; num >= 0; num--)
			{
				PreModules[num].NextModules.Remove(this);
			}
			DeleteModuleParamBind(this, this);
			if (Params.Data is IUpdateItemRoot)
			{
				RegisterSubParamFunc(this);
			}
			CommonDispose();
			sevModuleSet3.Modules.Remove(this);
			SevSolution.Instance.AllModules.TryRemove(ID, out var _);
			SevSolution.MarkModified();
			CloseModuleInterface();
			IsReady = null;
			disposedValue = true;
			if (obj != null)
			{
				string displayName = AppLocalizationService.GetLang("Lang_Delet") + AppLocalizationService.GetLang("Lang_Modu") + ":" + FullName.Substring(FullName.LastIndexOf('.') + 1);
				Ioc.Get<IUnRedoService>()?.Register(new ModuleUnRedoOperation(Delete_Module, Import_Module, obj as SevModuleDataInfo), displayName);
			}
			LogHelper.Info("Delete module:" + Name);
			((ISevSolution)SevSolution.Instance).OnModuleActionChanged("DeleteModule", FullName, string.Empty);
			if (isLoadFailed != false)
			{
				sevModuleSet3.ReFlashLoadFailed();
			}
		}
		catch (Exception ex)
		{
			IsOnDispose = false;
			throw SevSolution.GetSevException(ex);
		}
	}

	/// <summary>
	/// 重写tostring
	/// </summary>
	/// <returns></returns>
	public override string ToString()
	{
		return UniqueName;
	}

	/// <summary>
	/// 懒加载订阅关系，如果一个模块的其中一个输入需要加载，则加载整个模块的订阅，因为只有以模块为单位的订阅加载
	/// </summary>
	public void LoadModuleRelateIO()
	{
		ImvsSdkDefine.IMVS_MODULE_ID_LIST stModuleId = new ImvsSdkDefine.IMVS_MODULE_ID_LIST
		{
			nNum = 1,
			anModuleId = new uint[2064]
		};
		stModuleId.anModuleId[0] = ID;
		ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST multiModuleSubscribe = ServerSDKManager.serverSDKManager.mModuleManager.GetMultiModuleSubscribe(stModuleId);
		ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST;
		if ((iMVS_MODULE_SUBSCRIBE_INFO_LIST = multiModuleSubscribe) == null)
		{
			LogHelper.Debug($"端口关联装配:{Name}({ID}) 订阅查询返回 null");
			return;
		}
		LogHelper.Debug($"端口关联装配:{Name}({ID}) 订阅行={iMVS_MODULE_SUBSCRIBE_INFO_LIST.nNum}");
		ImvsSdkDefine.IMVS_SUBSCRIBE_INFO[] array = iMVS_MODULE_SUBSCRIBE_INFO_LIST.pstSubscribeInfo();
		for (int i = 0; i < iMVS_MODULE_SUBSCRIBE_INFO_LIST.nNum; i++)
		{
			ImvsSdkDefine.IMVS_SUBSCRIBE_INFO subScribeInfo = array[i];
			string text = SunEyeVision.Util.StringUtil.UTF8GetString(subScribeInfo.strSubInput);
			string text2 = SunEyeVision.Util.StringUtil.UTF8GetString(subScribeInfo.strPubOutput);
			string text3 = SunEyeVision.Util.StringUtil.UTF8GetString(subScribeInfo.strIndex);
			uint nIndexModuleID = subScribeInfo.nIndexModuleID;
			uint nIsIndexConstant = subScribeInfo.nIsIndexConstant;
			SevIO leafIO = GetLeafIO(text);
			if (leafIO == null)
			{
				LogHelper.Debug($"端口关联装配:{Name}({ID}) 输入端口未找到={text}");
				continue;
			}
			IEnumerable<SevModule> subscribleModules = GetSubscribleModules(leafIO.IsOutput);
			SevModule sevModule = subscribleModules.FirstOrDefault((SevModule p) => p.ID == subScribeInfo.nPubModuleID);
			SevIO sevIO = null;
			if (subScribeInfo.nIsPubConstant == 1)
			{
				SevConstantIO sevIO2 = new SevConstantIO
				{
					Name = text2,
					TypeName = leafIO.TypeName,
					Root = this
				};
				leafIO.InitRelateIO(sevIO2);
				continue;
			}
			if (subScribeInfo.nPubModuleID == 990000)
			{
				sevIO = new SevIO
				{
					Name = "TRIGGER_STRING",
					TypeName = "string"
				};
			}
			else if (subScribeInfo.nPubModuleID == 13000)
			{
				sevIO = sevModule.GetLeafIO(text2);
				if (sevIO == null)
				{
					sevModule.InitGlobalIo();
					sevIO = sevModule.GetLeafIO(text2);
				}
			}
			else if (ServerSDKManager.serverSDKManager.mModuleManager.CheckLocalVariableModule((int)subScribeInfo.nPubModuleID))
			{
				ISevModule sevModule2 = null;
				if (!(this is ISevGroup) || leafIO.IsOutput)
				{
					sevModule2 = ((this is ISevModuleSet) ? (this as ISevModuleSet).LocalVariablModule : (Parent as ISevModuleSet).LocalVariablModule);
				}
				else
				{
					sevModule2 = (Parent as ISevModuleSet)?.LocalVariablModule;
				}
				if (sevModule2 != null && sevModule2 is SevModule sevModule3 && sevModule3.ID == subScribeInfo.nPubModuleID)
				{
					sevModule = sevModule3;
					sevModule.InitGlobalIo();
					sevIO = sevModule.GetLeafIO(text2);
				}
			}
			else if (subScribeInfo.nPubModuleID >= 26000 && subScribeInfo.nPubModuleID <= 27999)
			{
				object obj = ((this is SevModuleSet) ? (this as SevModuleSet).ProcedureCommunicaitonModule : (Parent as SevModuleSet).ProcedureCommunicaitonModule);
				if (obj != null && obj is SevModule sevModule4 && sevModule4.ID == subScribeInfo.nPubModuleID)
				{
					sevModule = sevModule4;
					sevIO = sevModule.GetLeafIO(text2);
				}
			}
			else
			{
				sevIO = sevModule?.GetLeafIO(text2);
			}
			if (leafIO.RelateIO != null)
			{
				continue;
			}
			if (sevIO == null)
			{
				LogHelper.Debug(
					$"端口关联装配:{Name}({ID}) 端口={text} 发布模块={subScribeInfo.nPubModuleID}"
					+ $" 未找到发布模块或发布端口={text2}");
			}
			leafIO.InitRelateIO(sevIO);
			if (string.IsNullOrEmpty(text3) || !(text3 != "All"))
			{
				continue;
			}
			if (nIsIndexConstant == 1)
			{
				SevConstantIO sevIO3 = new SevConstantIO
				{
					Name = text3
				};
				leafIO.InitRelateIndexIO(sevIO3);
				continue;
			}
			SevModule sevModule5 = subscribleModules.FirstOrDefault((SevModule p) => p.ID == nIndexModuleID);
			SevIO leafIO2 = sevModule5.GetLeafIO(text3);
			if (leafIO2 == null && sevModule5.ID == 13000)
			{
				sevModule5.InitGlobalIo();
				leafIO2 = sevModule5.GetLeafIO(text3);
			}
			leafIO.InitRelateIndexIO(leafIO2);
		}
	}

	/// <summary>
	/// 设置图像缓存节点数量
	/// </summary>
	/// <param name="nBufferNodeNum">节点数量</param>
	public void SetBufferNodeNum(uint nBufferNodeNum)
	{
		ServerSDKManager.serverSDKManager.mModuleManager.SetImageBufferNodeNum(ID, nBufferNodeNum);
	}

	/// <summary>
	/// 保持模块上次结果
	/// </summary>
	/// <param name="bIsUnchanged">是否保持</param>
	public void KeepModuleLastResult(bool bIsUnchanged)
	{
		ServerSDKManager.serverSDKManager.mModuleManager.KeepModuleLastResult(ID, bIsUnchanged);
	}

	/// <summary>
	/// 二次开发使用，开启模块结果回调
	/// </summary>
	public void EnableResultCallback()
	{
		ServerSDKManager.serverSDKManager.mSolutionManager.SetReportModuleResult_V2(ImvsSdkDefine.IMVS_REPORT_RESULT_TYPE.REPORT_RESULT_TYPE_PART, ID, bIsEnable: true);
		isSetCallBack = 1;
	}

	private SevCoreException ThrowTypeOfIOError()
	{
		return new SevCoreException(-536870911, "The IO With UnMatched Type");
	}

	private SevCoreException ThrowNotFindIOError()
	{
		return new SevCoreException(-536870911, "Cannot Find IO From Name");
	}

	/// <summary>
	/// 获取IO整型值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public int?[] GetSevIOIntValue(string sevIOName)
	{
		InitCurrentIO();
		if (leafIOs.TryGetValue(sevIOName.GetHashCode(), out var value))
		{
			if (value.TypeName.ToLower() == "INT".ToLower())
			{
				return value.Value as int?[];
			}
			throw ThrowTypeOfIOError();
		}
		throw ThrowNotFindIOError();
	}

	/// <summary>
	/// 获取IO单精度值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public float?[] GetSevIOFloatValue(string sevIOName)
	{
		InitCurrentIO();
		if (leafIOs.TryGetValue(sevIOName.GetHashCode(), out var value))
		{
			if (value.TypeName.ToLower() == "FLOAT".ToLower())
			{
				return value.Value as float?[];
			}
			throw ThrowTypeOfIOError();
		}
		throw ThrowNotFindIOError();
	}

	/// <summary>
	/// 获取IO字符串值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public string[] GetSevIOStringValue(string sevIOName)
	{
		InitCurrentIO();
		if (leafIOs.TryGetValue(sevIOName.GetHashCode(), out var value))
		{
			if (value.TypeName.ToLower() == "STRING".ToLower())
			{
				if (value.Value is ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[] array)
				{
					string[] array2 = new string[array.Length];
					int num = 0;
					ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[] array3 = array;
					for (int i = 0; i < array3.Length; i++)
					{
						ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX iMVS_MODULE_STRING_VALUE_EX = array3[i];
						array2[num] = iMVS_MODULE_STRING_VALUE_EX.strValue;
						num++;
					}
					return array2;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw ThrowNotFindIOError();
	}

	private unsafe SevDataType.SevLevelPoint[] GetLevelPointFromData(ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data strs)
	{
		int num = Marshal.SizeOf<IMVS_PATMATCH_POINT_INFO>();
		byte[] data = strs.GetData();
		fixed (byte* ptr = data)
		{
			IMVS_PATMATCH_POINT_INFO* tempExternPoint_Bufferptr = (IMVS_PATMATCH_POINT_INFO*)ptr;
			int num2 = data.Length / num;
			SevDataType.SevLevelPoint[] res = new SevDataType.SevLevelPoint[num2];
			Parallel.For(0, num2, (int i) =>
			{
				IMVS_PATMATCH_POINT_INFO iMVS_PATMATCH_POINT_INFO = tempExternPoint_Bufferptr[i];
				SevDataType.SevLevelPoint sevLevelPoint = new SevDataType.SevLevelPoint
				{
					point = new SevDataType.SevPointData
					{
						x = iMVS_PATMATCH_POINT_INFO.MatchOutlineX,
						y = iMVS_PATMATCH_POINT_INFO.MatchOutlineY
					},
					sevLevelEnum = ((iMVS_PATMATCH_POINT_INFO.MatchOutlineScore == 0f) ? SevLevelEnum.NORMAL : ((iMVS_PATMATCH_POINT_INFO.MatchOutlineScore == 1f) ? SevLevelEnum.BELOWNORMAL : SevLevelEnum.BED))
				};
				res[i] = sevLevelPoint;
			});
			return res;
		}
	}

	/// <summary>
	/// 获取IO点集值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public ISevLevelPoint[][] GetSevIOPointSetValue(string sevIOName)
	{
		InitCurrentIO();
		if (leafIOs.TryGetValue(sevIOName.GetHashCode(), out var value))
		{
			if (value.TypeName.ToLower() == "pointset".ToLower())
			{
				if (value.Value is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[] array)
				{
					SevDataType.SevLevelPoint[][] array2 = new SevDataType.SevLevelPoint[array.Length][];
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] != null)
						{
							array2[i] = GetLevelPointFromData(array[i]);
						}
					}
					return array2;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw ThrowNotFindIOError();
	}

	/// <summary>
	/// 获取IO图像缓存
	/// </summary>
	/// <param name="vmIOName"></param>
	/// <returns></returns>
	public byte[] GetSevIOImageBufferValue(string sevIOName)
	{
		InitCurrentIO();
		if (leafIOs.TryGetValue(sevIOName.GetHashCode(), out var value))
		{
			if (value.TypeName.ToLower() == "image".ToLower())
			{
				if (value.Value is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[] source)
				{
					return source.First().GetData();
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw ThrowNotFindIOError();
	}

	/// <summary>
	/// 通过名称获取对应IO(动态IO的名称存在%号)
	/// </summary>
	/// <param name="vmIOName"></param>
	public bool GetIOByName(string sevIOName, out SevIO io)
	{
		InitCurrentIO();
		if (allIos.TryGetValue(sevIOName.GetHashCode(), out io))
		{
			return true;
		}
		sevIOName = "%" + sevIOName + "%";
		return allIos.TryGetValue(sevIOName.GetHashCode(), out io);
	}

	/// <summary>
	/// 通过名称获取对应输出IO(动态IO的名称存在%号)
	/// </summary>
	/// <param name="vmIOName"></param>
	public bool GetOutputIOByName(string sevIOName, out SevIO io)
	{
		InitCurrentIO();
		if (allIos.TryGetValue(sevIOName.GetHashCode(), out io))
		{
			SevIO obj = io;
			if (obj != null && obj.IsOutput)
			{
				return true;
			}
		}
		else
		{
			sevIOName = "%" + sevIOName + "%";
			if (allIos.TryGetValue(sevIOName.GetHashCode(), out io))
			{
				SevIO obj2 = io;
				if (obj2 != null && obj2.IsOutput)
				{
					return true;
				}
			}
		}
		return false;
	}

	/// <summary>
	/// 校验 IMAGE 输入端口的完整性（原厂 GetInputImage 口径，统一入口）。
	/// <para>
	/// 原厂证据（统一证据库 <c>工具反编译/ToolPackages</c>）：
	/// <c>Measurement-C2CMeasure/native/1800080c0_FUN_1800080c0.c:34-154</c>、
	/// <c>Measurement-L2CMeasure/native/180011d30_FUN_180011d30.c</c>、
	/// <c>Measurement-P2CMeasure/native/180007d00_FUN_180007d00.c:尾部</c>：
	/// 先取 <c>InImage</c>，再读 <c>InImageWidth/Height/PixelFormat</c>，按像元格式算期望缓冲
	/// （0x1000000/0x1080001=1B/px、0x2180014/0x2180021=3B/px），严格断言实际长度==期望；
	/// 不等返回 <c>-0x1ffffcec</c>=0xE0000314，宽或高 &lt;1 记无效，端口未连/无值分别记
	/// <c>-0x1ffffce4</c>=0xE000031C / <c>-0x1ffffce5</c>=0xE000031B。未知格式原厂直接放行。
	/// </para>
	/// <para>
	/// 只校验输入完整性，不读像素参与几何计算（测量输入是上游点/线/圆）。IsPrefer 端口未连接
	/// 或本次无值时按可选语义跳过；IsForce 端口缺图报错，与原厂 IsForce 声明一致。
	/// </para>
	/// </summary>
	protected void ValidateImageInputIntegrity(string portName = "InputImage")
	{
		SevIO port = Inputs[portName];
		if (port == null)
		{
			return;
		}
		bool required = port.IsForce;
		SevIO imageLeaf = port.Children["InImage"];
		SevIO widthLeaf = port.Children["InImageWidth"];
		SevIO heightLeaf = port.Children["InImageHeight"];
		SevIO formatLeaf = port.Children["InImagePixelFormat"];
		if (imageLeaf == null || widthLeaf == null || heightLeaf == null || formatLeaf == null)
		{
			if (required)
			{
				throw new SevCoreException(unchecked((int)0xE000031C),
					$"{Name}.{portName} 输入图像端口缺少 InImage/宽/高/格式子端口（原厂 GetInputImage 返回 0xE000031C）");
			}
			return;
		}

		byte[] buffer = null;
		int width = 0;
		int height = 0;
		uint pixelFormat = 0;
		object raw = imageLeaf.GetValue(ExecuteCount, 0);
		if (raw is ImageData direct)
		{
			buffer = direct.ImageBuffer;
			width = direct.Width;
			height = direct.Height;
			pixelFormat = direct.DetailedPixelFormat != 0u
				? direct.DetailedPixelFormat
				: ImageData.GetPixelFormatProtocolCode(direct.PixelFormat);
		}
		else if (raw is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk)
		{
			buffer = chunk.GetData();
			width = ReadImageInputInt(widthLeaf);
			height = ReadImageInputInt(heightLeaf);
			pixelFormat = (uint)ReadImageInputInt(formatLeaf);
		}
		if (buffer == null || buffer.Length == 0)
		{
			if (required)
			{
				throw new SevCoreException(unchecked((int)0xE000031B),
					$"{Name}.{portName}.InImage 本次执行无图像数据（原厂 GetInputImage 返回 0xE000031B）");
			}
			return;
		}
		if (width < 1 || height < 1)
		{
			throw new SevCoreException(unchecked((int)0xE0000314),
				$"{Name}.{portName} 图像尺寸 {width}x{height} 无效（宽或高 < 1，原厂记 0xE0000314）");
		}

		int bytesPerPixel;
		if (pixelFormat == 0x1000000u || pixelFormat == 0x1080001u)
		{
			bytesPerPixel = 1;
		}
		else if (pixelFormat == 0x2180014u || pixelFormat == 0x2180021u)
		{
			bytesPerPixel = 3;
		}
		else
		{
			// 原厂对未知像元格式直接返回 0，不做长度断言，这里同口径放行。
			return;
		}
		long expected = (long)width * height * bytesPerPixel;
		if (buffer.Length != expected)
		{
			throw new SevCoreException(unchecked((int)0xE0000314),
				$"{Name}.{portName} 图像缓冲区长度 {buffer.Length} 与期望 {expected} 不符"
				+ $"（{width}x{height}，像元格式 0x{pixelFormat:X}，原厂 GetInputImage 返回 0xE0000314）");
		}
	}

	private int ReadImageInputInt(SevIO leaf)
	{
		object value = leaf?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, System.Globalization.CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// 获取IO图像值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public ISevImageData GetSevIOImageValue(string sevIOName)
	{
		if (GetOutputIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "IMAGE")
			{
				SevDataType.SevImageData sevImageData = new SevDataType.SevImageData();
				object obj = (io.Childs[0].Value as Array)?.GetValue(0);
				if (obj is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data)
				{
					sevImageData.data = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData(out var lenth);
					sevImageData.dataLenth = lenth;
					sevImageData.width = (int)(io.Childs[1].Value as Array).GetValue(0);
					sevImageData.height = (int)(io.Childs[2].Value as Array).GetValue(0);
					sevImageData.imageFormat = (int)(io.Childs[3].Value as Array).GetValue(0);
					return sevImageData;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new SevCoreException(-536870881, "Cannot Find IO " + sevIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 统一读「输入图像」端口：把 <see cref="Inputs"/> 里的值还原为 <see cref="ImageData"/>。
	/// <para>
	/// 对标原厂 <c>VmModule.GetVmIOImageValue</c>（本仓对等方法 <see cref="GetSevIOImageValue"/>）：
	/// 上游既可能直传 <see cref="ImageData"/>，也可能经共享内存传
	/// <see cref="ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data"/>。后者须用 chunk 缓冲 +
	/// 宽/高/格式叶子还原，工位工具原先各自写一份导致漏处理、误报「未取到输入图像」。
	/// 本方法把该逻辑集中在框架层一处，所有继承 <see cref="SevModule"/> 的工具共用。
	/// </para>
	/// </summary>
	/// <param name="portName">组合端口名（如 InputImage）；为 null/空时只按 <paramref name="imageLeafName"/> 找顶层叶子。</param>
	/// <param name="imageLeafName">图像叶子名（一般 InImage）。</param>
	/// <param name="widthLeafName">宽度叶子名；为 null 时取图像叶子下同名约定。</param>
	/// <param name="heightLeafName">高度叶子名。</param>
	/// <param name="pixelFormatLeafName">像素格式叶子名。</param>
	protected ImageData ReadInputImageValue(
		string portName = "InputImage",
		string imageLeafName = "InImage",
		string widthLeafName = "InImageWidth",
		string heightLeafName = "InImageHeight",
		string pixelFormatLeafName = "InImagePixelFormat")
	{
		SevIO imageLeaf = ResolveInputImageLeaf(portName, imageLeafName);
		object raw = imageLeaf?.GetValue(ExecuteCount, 0);
		if (raw == null && ExecuteCount != uint.MaxValue)
		{
			// 兜底：轮次计数不匹配时取该端口最新值（宽/高/格式叶子常领先图像叶子一轮）。
			raw = imageLeaf?.GetValue(uint.MaxValue, 0);
		}
		if (raw is ImageData direct && direct.ImageBuffer != null && direct.Width > 0 && direct.Height > 0)
		{
			return direct;
		}
		if (!(raw is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk))
		{
			throw new InvalidOperationException(
				$"{Name}: 未取到输入图像 {portName}.{imageLeafName}，值={(raw == null ? "null" : raw.GetType().Name)}");
		}

		byte[] buffer = chunk.GetData();
		int width = ReadInputImageInt(ResolveInputImageLeaf(portName, widthLeafName), uint.MaxValue);
		int height = ReadInputImageInt(ResolveInputImageLeaf(portName, heightLeafName), uint.MaxValue);
		int pixelFormat = ReadInputImageInt(ResolveInputImageLeaf(portName, pixelFormatLeafName), uint.MaxValue);
		if (buffer == null || buffer.Length == 0 || width <= 0 || height <= 0)
		{
			throw new InvalidOperationException(
				$"{Name}: 未取到输入图像 {portName}.{imageLeafName}，chunk={(buffer == null ? "null" : buffer.Length + " 字节")}，尺寸={width}x{height}，格式={pixelFormat}");
		}
		return new ImageData
		{
			ImageBuffer = buffer,
			Size = buffer.Length,
			Width = width,
			Height = height,
			PixelFormat = ImageData.GetPixelFormatByProtocol((uint)pixelFormat),
			DetailedPixelFormat = (uint)pixelFormat
		};
	}

	private SevIO ResolveInputImageLeaf(string portName, string leafName)
	{
		if (string.IsNullOrEmpty(leafName))
		{
			return null;
		}
		SevIO leaf = string.IsNullOrEmpty(portName) ? null : Inputs[portName]?.Children[leafName];
		return leaf ?? Inputs[leafName];
	}

	private static int ReadInputImageInt(SevIO leaf, uint executeCount)
	{
		object value = leaf?.GetValue(executeCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, System.Globalization.CultureInfo.InvariantCulture);
	}

	public ISevImageData GetImageByteData(string sevIOName, ref byte[] imageByteData, ref string sharedMemAddress)
	{
		if (GetOutputIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "IMAGE")
			{
				SevDataType.SevImageData sevImageData = new SevDataType.SevImageData();
				object obj = (io.Childs[0].Value as Array)?.GetValue(0);
				if (obj is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data)
				{
					if (ModuResultMemoryTypeEnum.Memory_Shallow_Copy == ModuResultMemType)
					{
						if (iMVS_MODULE_CHUNK_VALUE_EX_Data.MemoryType == 0 || 2 == iMVS_MODULE_CHUNK_VALUE_EX_Data.MemoryType)
						{
							sharedMemAddress = iMVS_MODULE_CHUNK_VALUE_EX_Data.MemoryAddress;
						}
					}
					else
					{
						imageByteData = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData(bUseMemPool: false);
					}
					sevImageData.data = IntPtr.Zero;
					sevImageData.dataLenth = 0;
					sevImageData.width = (int)(io.Childs[1].Value as Array).GetValue(0);
					sevImageData.height = (int)(io.Childs[2].Value as Array).GetValue(0);
					sevImageData.imageFormat = (int)(io.Childs[3].Value as Array).GetValue(0);
					return sevImageData;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new SevCoreException(-536870881, "Cannot Find IO " + sevIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO像素图像值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public ISevPixelImageData GetSevIOPixelImageValue(string sevIOName)
	{
		if (GetOutputIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "PIXELIMAGE")
			{
				SevDataType.SevPixelImageData sevPixelImageData = new SevDataType.SevPixelImageData();
				object obj = (io.Childs[0].Children[0].Value as Array)?.GetValue(0);
				int?[] array = io.Childs[1].Childs[1].Value as int?[];
				if (obj is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data)
				{
					sevPixelImageData.imageData = new SevDataType.SevImageData();
					sevPixelImageData.imageData.data = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData(out var lenth);
					sevPixelImageData.imageData.dataLenth = lenth;
					sevPixelImageData.imageData.width = (int)(io.Childs[0].Childs[1].Value as Array).GetValue(0);
					sevPixelImageData.imageData.height = (int)(io.Childs[0].Childs[2].Value as Array).GetValue(0);
					sevPixelImageData.imageData.imageFormat = (int)(io.Childs[0].Childs[3].Value as Array).GetValue(0);
					if (array != null)
					{
						sevPixelImageData.classInfo = new SevDataType.SevClassInfo[array.Length];
						for (int i = 0; i < sevPixelImageData.classInfo.Length; i++)
						{
							SevDataType.SevClassInfo sevClassInfo = new SevDataType.SevClassInfo();
							sevClassInfo.className = ((ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX)(io.Childs[1].Childs[0].Value as Array).GetValue(i)).strValue;
							sevClassInfo.grayValue = (int)(io.Childs[1].Childs[1].Value as Array).GetValue(i);
							sevPixelImageData.classInfo[i] = sevClassInfo;
						}
					}
					return sevPixelImageData;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new SevCoreException(-536870881, "Cannot Find IO " + sevIOName.ToString() + " From Name");
	}

	public ISevPixelImageData GetPixelImageByteData(string sevIOName, ref byte[] imageByteData, ref string sharedMemAddress)
	{
		if (GetOutputIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "PIXELIMAGE")
			{
				SevDataType.SevPixelImageData sevPixelImageData = new SevDataType.SevPixelImageData();
				object obj = (io.Childs[0].Children[0].Value as Array)?.GetValue(0);
				int?[] array = io.Childs[1].Childs[1].Value as int?[];
				if (obj is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data)
				{
					sevPixelImageData.imageData = new SevDataType.SevImageData();
					if (ModuResultMemoryTypeEnum.Memory_Shallow_Copy == ModuResultMemType)
					{
						if (iMVS_MODULE_CHUNK_VALUE_EX_Data.MemoryType == 0 || 2 == iMVS_MODULE_CHUNK_VALUE_EX_Data.MemoryType)
						{
							sharedMemAddress = iMVS_MODULE_CHUNK_VALUE_EX_Data.MemoryAddress;
						}
					}
					else
					{
						imageByteData = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData(bUseMemPool: false);
					}
					sevPixelImageData.imageData.data = IntPtr.Zero;
					sevPixelImageData.imageData.dataLenth = 0;
					sevPixelImageData.imageData.width = (int)(io.Childs[0].Childs[1].Value as Array).GetValue(0);
					sevPixelImageData.imageData.height = (int)(io.Childs[0].Childs[2].Value as Array).GetValue(0);
					sevPixelImageData.imageData.imageFormat = (int)(io.Childs[0].Childs[3].Value as Array).GetValue(0);
					if (array != null)
					{
						sevPixelImageData.classInfo = new SevDataType.SevClassInfo[array.Length];
						for (int i = 0; i < sevPixelImageData.classInfo.Length; i++)
						{
							SevDataType.SevClassInfo sevClassInfo = new SevDataType.SevClassInfo();
							sevClassInfo.className = ((ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX)(io.Childs[1].Childs[0].Value as Array).GetValue(i)).strValue;
							sevClassInfo.grayValue = (int)(io.Childs[1].Childs[1].Value as Array).GetValue(i);
							sevPixelImageData.classInfo[i] = sevClassInfo;
						}
					}
					return sevPixelImageData;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new SevCoreException(-536870881, "Cannot Find IO " + sevIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的ROI值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public ISevROIBox[] GetSevIORoiBoxValue(string sevIOName)
	{
		if (GetOutputIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "ROIBOX")
			{
				if (io.Childs[0].Childs[0].Value is float?[] array)
				{
					float?[] array2 = io.Childs[0].Childs[1].Value as float?[];
					float?[] array3 = io.Childs[1].Value as float?[];
					float?[] array4 = io.Childs[2].Value as float?[];
					float?[] array5 = io.Childs[3].Value as float?[];
					SevDataType.SevROIBox[] array6 = new SevDataType.SevROIBox[array.Length];
					for (int i = 0; i < array6.Length; i++)
					{
						if (array[i].HasValue)
						{
							SevDataType.SevROIBox sevROIBox = new SevDataType.SevROIBox();
							SevDataType.SevPointData sevPoint = new SevDataType.SevPointData();
							sevPoint.x = array[i].Value;
							sevPoint.y = array2[i].Value;
							sevROIBox.centerPoint = sevPoint;
							sevROIBox.width = array3[i].Value;
							sevROIBox.height = array4[i].Value;
							sevROIBox.angle = array5[i].Value;
							array6[i] = sevROIBox;
						}
					}
					return array6;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new SevCoreException(-536870881, "Cannot Find IO " + sevIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的Point值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public ISevPointData[] GetSevIOPointValue(string sevIOName)
	{
		if (GetOutputIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "POINT")
			{
				if (io.Childs[0].Value is float?[] array)
				{
					float?[] array2 = io.Childs[1].Value as float?[];
					SevDataType.SevPointData[] array3 = new SevDataType.SevPointData[array.Length];
					for (int i = 0; i < array3.Length; i++)
					{
						if (array[i].HasValue)
						{
							SevDataType.SevPointData sevPoint = new SevDataType.SevPointData();
							sevPoint.x = array[i].Value;
							sevPoint.y = array2[i].Value;
							array3[i] = sevPoint;
						}
					}
					return array3;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new SevCoreException(-536870881, "Cannot Find IO " + sevIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的Line值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public ISevLineData[] GetSevIOLineValue(string sevIOName)
	{
		if (GetOutputIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "LINE")
			{
				if (io.Childs[0].Childs[0].Value is float?[] array)
				{
					float?[] array2 = io.Childs[0].Childs[1].Value as float?[];
					float?[] array3 = io.Childs[1].Childs[0].Value as float?[];
					float?[] array4 = io.Childs[1].Childs[1].Value as float?[];
					SevDataType.SevLineData[] array5 = new SevDataType.SevLineData[array.Length];
					for (int i = 0; i < array5.Length; i++)
					{
						if (array[i].HasValue)
						{
							SevDataType.SevLineData sevLine = new SevDataType.SevLineData();
							SevDataType.SevPointData sevPoint = new SevDataType.SevPointData();
							sevPoint.x = array[i].Value;
							sevPoint.y = array2[i].Value;
							SevDataType.SevPointData sevPoint2 = new SevDataType.SevPointData();
							sevPoint2.x = array3[i].Value;
							sevPoint2.y = array4[i].Value;
							sevLine.startPoint = sevPoint;
							sevLine.endPoint = sevPoint2;
							array5[i] = sevLine;
						}
					}
					return array5;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new SevCoreException(-536870881, "Cannot Find IO " + sevIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的Line值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public ISevCircle[] GetSevIOCircleValue(string sevIOName)
	{
		if (GetOutputIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "CIRCLE")
			{
				if (io.Childs[0].Value is float?[] array)
				{
					float?[] array2 = io.Childs[1].Childs[0].Value as float?[];
					float?[] array3 = io.Childs[1].Childs[1].Value as float?[];
					SevDataType.SevCircle[] array4 = new SevDataType.SevCircle[array.Length];
					for (int i = 0; i < array4.Length; i++)
					{
						if (array[i].HasValue)
						{
							SevDataType.SevCircle sevCircle = new SevDataType.SevCircle();
							SevDataType.SevPointData sevPoint = new SevDataType.SevPointData();
							sevPoint.x = array2[i].Value;
							sevPoint.y = array3[i].Value;
							sevCircle.centerPoint = sevPoint;
							sevCircle.radius = array[i].Value;
							array4[i] = sevCircle;
						}
					}
					return array4;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new SevCoreException(-536870881, "Cannot Find IO " + sevIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的Ellipse值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public ISevEllipse[] GetSevIOEllipseValue(string sevIOName)
	{
		if (GetOutputIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "ELLIPSE")
			{
				if (io.Childs[0].Childs[0].Value is float?[] array)
				{
					float?[] array2 = io.Childs[0].Childs[1].Value as float?[];
					float?[] array3 = io.Childs[1].Value as float?[];
					float?[] array4 = io.Childs[2].Value as float?[];
					float?[] array5 = io.Childs[3].Value as float?[];
					SevDataType.SevEllipse[] array6 = new SevDataType.SevEllipse[array.Length];
					for (int i = 0; i < array6.Length; i++)
					{
						if (array[i].HasValue)
						{
							SevDataType.SevEllipse sevEllipse = new SevDataType.SevEllipse();
							SevDataType.SevPointData sevPoint = new SevDataType.SevPointData();
							sevPoint.x = array[i].Value;
							sevPoint.y = array2[i].Value;
							sevEllipse.centerPoint = sevPoint;
							sevEllipse.majorradius = array3[i].Value;
							sevEllipse.minorradius = array4[i].Value;
							sevEllipse.angle = array5[i].Value;
							array6[i] = sevEllipse;
						}
					}
					return array6;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new SevCoreException(-536870881, "Cannot Find IO " + sevIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的位置修正值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public ISevFixture[] GetSevIOFixtureValue(string sevIOName)
	{
		if (GetOutputIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "FIXTURE")
			{
				if (io.Childs[0].Childs[0].Value is float?[] array)
				{
					float?[] array2 = io.Childs[0].Childs[1].Value as float?[];
					float?[] array3 = io.Childs[1].Value as float?[];
					float?[] array4 = io.Childs[2].Value as float?[];
					float?[] array5 = io.Childs[3].Value as float?[];
					float?[] array6 = io.Childs[4].Childs[0].Value as float?[];
					float?[] array7 = io.Childs[4].Childs[1].Value as float?[];
					float?[] array8 = io.Childs[5].Value as float?[];
					float?[] array9 = io.Childs[6].Value as float?[];
					float?[] array10 = io.Childs[7].Value as float?[];
					SevDataType.SevFixture[] array11 = new SevDataType.SevFixture[array.Length];
					for (int i = 0; i < array11.Length; i++)
					{
						if (array[i].HasValue)
						{
							SevDataType.SevFixture sevFixture = new SevDataType.SevFixture();
							SevDataType.SevFixturePointInfo sevFixturePointInfo = new SevDataType.SevFixturePointInfo();
							SevDataType.SevPointData sevPoint = new SevDataType.SevPointData();
							sevPoint.x = array[i].Value;
							sevPoint.y = array2[i].Value;
							sevFixturePointInfo.point = sevPoint;
							sevFixturePointInfo.angle = array3[i].Value;
							sevFixturePointInfo.scaleX = array4[i].Value;
							sevFixturePointInfo.scaleY = array5[i].Value;
							sevFixture.fixtureInfo = sevFixturePointInfo;
							SevDataType.SevFixturePointInfo sevFixturePointInfo2 = new SevDataType.SevFixturePointInfo();
							SevDataType.SevPointData sevPoint2 = new SevDataType.SevPointData();
							sevPoint2.x = array6[i].Value;
							sevPoint2.y = array7[i].Value;
							sevFixturePointInfo2.point = sevPoint2;
							sevFixturePointInfo2.angle = array8[i].Value;
							sevFixturePointInfo2.scaleX = array9[i].Value;
							sevFixturePointInfo2.scaleY = array10[i].Value;
							sevFixture.unFixtureInfo = sevFixturePointInfo2;
							array11[i] = sevFixture;
						}
					}
					return array11;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new SevCoreException(-536870881, "Cannot Find IO " + sevIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的ROIAnnulus值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public ISevROIAnnulus[] GetSevIOROIAnnulusValue(string sevIOName)
	{
		if (GetOutputIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "ROIANNULUS")
			{
				if (io.Childs[0].Childs[0].Value is float?[] array)
				{
					float?[] array2 = io.Childs[0].Childs[1].Value as float?[];
					float?[] array3 = io.Childs[1].Value as float?[];
					float?[] array4 = io.Childs[2].Value as float?[];
					float?[] array5 = io.Childs[3].Value as float?[];
					float?[] array6 = io.Childs[4].Value as float?[];
					SevDataType.SevROIAnnulus[] array7 = new SevDataType.SevROIAnnulus[array.Length];
					for (int i = 0; i < array7.Length; i++)
					{
						if (array[i].HasValue)
						{
							SevDataType.SevROIAnnulus sevROIAnnulus = new SevDataType.SevROIAnnulus();
							SevDataType.SevPointData sevPoint = new SevDataType.SevPointData();
							sevPoint.x = array[i].Value;
							sevPoint.y = array2[i].Value;
							sevROIAnnulus.centerPoint = sevPoint;
							sevROIAnnulus.innerRadius = array3[i].Value;
							sevROIAnnulus.outerRadius = array4[i].Value;
							sevROIAnnulus.startAngle = array5[i].Value;
							sevROIAnnulus.angleExtend = array6[i].Value;
							array7[i] = sevROIAnnulus;
						}
					}
					return array7;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new SevCoreException(-536870881, "Cannot Find IO " + sevIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的ContourPoints值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public ISevContourPoints[] GetSevIOContourPointsValue(string sevIOName)
	{
		if (GetOutputIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "CONTOURPOINTS")
			{
				if (io.Childs[1].Value is int?[] array)
				{
					ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[] array2 = io.Childs[0].Value as ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[];
					SevDataType.SevContourPoints[] array3 = new SevDataType.SevContourPoints[array.Length];
					for (int i = 0; i < array3.Length; i++)
					{
						if (array[i].HasValue)
						{
							SevDataType.SevLevelPoint[] levelPointFromData = GetLevelPointFromData(array2[i]);
							SevDataType.SevContourPoints sevContourPoints = new SevDataType.SevContourPoints();
							ISevLevelPoint[] levelPoint = levelPointFromData;
							sevContourPoints.levelPoint = levelPoint;
							sevContourPoints.num = array[i].Value;
							array3[i] = sevContourPoints;
						}
					}
					return array3;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new SevCoreException(-536870881, "Cannot Find IO " + sevIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的Rect值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public ISevRect[] GetSevIORectValue(string sevIOName)
	{
		if (GetOutputIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "Rect")
			{
				if (io.Childs[0].Childs[0].Value is float?[] array)
				{
					float?[] array2 = io.Childs[0].Childs[1].Value as float?[];
					float?[] array3 = io.Childs[1].Value as float?[];
					float?[] array4 = io.Childs[2].Value as float?[];
					SevDataType.SevRect[] array5 = new SevDataType.SevRect[array.Length];
					for (int i = 0; i < array5.Length; i++)
					{
						if (array[i].HasValue)
						{
							SevDataType.SevRect sevRect = new SevDataType.SevRect();
							SevDataType.SevPointData sevPoint = new SevDataType.SevPointData();
							sevPoint.x = array[i].Value;
							sevPoint.y = array2[i].Value;
							sevRect.centerPoint = sevPoint;
							sevRect.width = array3[i].Value;
							sevRect.height = array4[i].Value;
							array5[i] = sevRect;
						}
					}
					return array5;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new SevCoreException(-536870881, "Cannot Find IO " + sevIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的ROIAnnulus值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public ISevClassInfo[] GetSevIOClassInfoValue(string sevIOName)
	{
		if (GetOutputIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "CLASSINFO")
			{
				if (io.Childs[1].Value is int?[] array)
				{
					ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[] array2 = io.Childs[0].Value as ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[];
					SevDataType.SevClassInfo[] array3 = new SevDataType.SevClassInfo[array.Length];
					for (int i = 0; i < array3.Length; i++)
					{
						if (array[i].HasValue)
						{
							SevDataType.SevClassInfo sevClassInfo = new SevDataType.SevClassInfo();
							sevClassInfo.className = array2[i].strValue;
							sevClassInfo.grayValue = array[i].Value;
							array3[i] = sevClassInfo;
						}
					}
					return array3;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new SevCoreException(-536870881, "Cannot Find IO " + sevIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的ROIPolygon值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public ISevROIPolygon[] GetSevIOROIPolygonValue(string sevIOName)
	{
		if (GetOutputIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "ROIPOLYGON")
			{
				if (io.Childs[0].Value is int?[] array)
				{
					float?[] array2 = io.Childs[1].Childs[0].Value as float?[];
					float?[] array3 = io.Childs[1].Childs[1].Value as float?[];
					SevDataType.SevROIPolygon[] array4 = new SevDataType.SevROIPolygon[array.Length];
					int num = 0;
					for (int i = 0; i < array4.Length; i++)
					{
						if (array[i].HasValue)
						{
							SevDataType.SevROIPolygon sevROIPolygon = new SevDataType.SevROIPolygon();
							sevROIPolygon.num = array[i].Value;
							ISevPointData[] points = new SevDataType.SevPointData[sevROIPolygon.num];
							sevROIPolygon.points = points;
							int num2 = sevROIPolygon.num + num;
							int num3 = 0;
							for (int j = num; j < num2; j++)
							{
								SevDataType.SevPointData sevPoint = new SevDataType.SevPointData();
								sevPoint.x = array2[j].Value;
								sevPoint.y = array3[j].Value;
								sevROIPolygon.points[num3] = sevPoint;
								num3++;
							}
							array4[i] = sevROIPolygon;
						}
					}
					return array4;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new SevCoreException(-536870881, "Cannot Find IO " + sevIOName.ToString() + " From Name");
	}

	/// <summary>
	/// 获取IO的Posture值
	/// </summary>
	/// <param name="vmIOName">输出名称</param>
	/// <returns></returns>
	public ISevPosture[] GetSevIOPostureValue(string sevIOName)
	{
		if (GetOutputIOByName(sevIOName, out var io))
		{
			if (io.TypeName == "POSTURE")
			{
				float?[] array = io.Childs[1].Value as float?[];
				float?[] array2 = io.Childs[0].Childs[0].Value as float?[];
				float?[] array3 = io.Childs[0].Childs[1].Value as float?[];
				if (array != null && array2 != null && array3 != null)
				{
					int num = array2.Length;
					int num2 = array3.Length;
					int num3 = array.Length;
					int num4 = ((num > num2) ? num : num2);
					num4 = ((num4 > num3) ? num4 : num3);
					SevDataType.SevPosture[] array4 = new SevDataType.SevPosture[num4];
					SevDataType.SevPosture sevPosture = new SevDataType.SevPosture();
					SevDataType.SevPointData sevPoint = new SevDataType.SevPointData();
					for (int i = 0; i < num4; i++)
					{
						if ((i < num && array2[i].HasValue) || (i < num2 && array3[i].HasValue) || (i < num3 && array[i].HasValue))
						{
							sevPosture = new SevDataType.SevPosture();
							sevPoint = new SevDataType.SevPointData();
							if (i < num && array2[i].HasValue)
							{
								sevPoint.x = array2[i].Value;
							}
							if (i < num2 && array3[i].HasValue)
							{
								sevPoint.y = array3[i].Value;
							}
							sevPosture.point = sevPoint;
							if (i < num3 && array[i].HasValue)
							{
								sevPosture.r = array[i].Value;
							}
							array4[i] = sevPosture;
						}
					}
					return array4;
				}
				return null;
			}
			throw ThrowTypeOfIOError();
		}
		throw new SevCoreException(-536870881, "Cannot Find IO " + sevIOName.ToString() + " From Name");
	}

	/// <summary>
	/// io名称修改回调处理方法
	/// </summary>
	public virtual void InvokeOnModuleIONameChanged(string oldName, string newName)
	{
	}

	/// <summary>
	/// 显示名称修改回调处理方法
	/// </summary>
	public virtual void InvokeOnModuleDisplayParamNameChanged(string oldName, string newName)
	{
	}

	internal void DeleteConnection(UnRedo_ConnectionData data, IUnRedoParams unRedoParams)
	{
		(unRedoParams.Dispatcher as Dispatcher).Invoke(() =>
		{
			string sourceModuleFullName = data.SourceModuleFullName;
			string targetModuleFullName = data.TargetModuleFullName;
			SevModule item = SevSolution.Instance[targetModuleFullName] as SevModule;
			(SevSolution.Instance[sourceModuleFullName] as SevModule)?.NextModules.Remove(item);
		});
	}

	internal void AddConnection(UnRedo_ConnectionData data, IUnRedoParams unRedoParams)
	{
		(unRedoParams.Dispatcher as Dispatcher).Invoke(() =>
		{
			string sourceModuleFullName = data.SourceModuleFullName;
			string targetModuleFullName = data.TargetModuleFullName;
			SevModule item = SevSolution.Instance[targetModuleFullName] as SevModule;
			(SevSolution.Instance[sourceModuleFullName] as SevModule)?.NextModules.Add(item);
		});
	}

	internal void Import_Module(SevModuleDataInfo data, IUnRedoParams unRedoParams)
	{
		string strModuleFullName = data.strModuleFullName;
		string sub = strModuleFullName.Substring(0, strModuleFullName.LastIndexOf('.'));
		object obj = SevSolution.Instance[sub];
		if (obj != null)
		{
			(obj as SevModuleSet).ImportModule(data, unRedoParams.Dispatcher);
		}
	}

	internal void Delete_Module(SevModuleDataInfo data, IUnRedoParams unRedoParams)
	{
		string strModuleFullName = data.strModuleFullName;
		SevProcedure parent = (SevSolution.Instance[strModuleFullName] as ISevFrameBase).GetParent<SevProcedure>();
		(SevSolution.Instance[strModuleFullName] as SevModule)?.Dispose();
		parent?.OnPropertyChanged("WrokState");
	}

	internal void Update_Module(SevModuleDataInfo data)
	{
		string strModuleFullName = data.strModuleFullName;
		object obj = SevSolution.Instance[strModuleFullName];
		if (obj != null)
		{
			SevModuleDataInfo sevModuleDataInfo = (obj as SevModule).Export() as SevModuleDataInfo;
			if (sevModuleDataInfo == null)
			{
				// 导出入口不可用时返回 null（见 Export 内说明），此处不做重放，避免空引用。
				return;
			}
			data.strModuleFullName = sevModuleDataInfo.strModuleFullName;
			data.nDataLen = sevModuleDataInfo.nDataLen;
			data.nModuleID = sevModuleDataInfo.nModuleID;
			data.nParentNodeID = sevModuleDataInfo.nParentNodeID;
			data.nWaitTime = sevModuleDataInfo.nWaitTime;
			data.pData = sevModuleDataInfo.pData;
			data.strModuDisplayName = sevModuleDataInfo.strModuDisplayName;
			data.strModuTypeName = sevModuleDataInfo.strModuTypeName;
			data.strParentName = sevModuleDataInfo.strParentName;
			data.strPath = sevModuleDataInfo.strPath;
		}
	}

	internal void RegisterInputIOToIoc()
	{
		Expression<Func<object>> oldValue = () => GetModuInputIOInfoClone(ID);
		string displayName = AppLocalizationService.GetLang("Lang_Edit") + AppLocalizationService.GetLang("界面数据") + ":" + FullName.Substring(FullName.LastIndexOf(',') + 1) + "ALL_IO";
		Ioc.Get<IUnRedoService>()?.Register(new DynamicIOUnRedoOperation(IOData_Redo, IOData_Undo, new UnRedo_DynamicIOData
		{
			ModuleID = ID,
			IsAllIO = true,
			IsInput = true,
			FullName = FullName,
			OldValue = oldValue,
			NewValue = null
		}, IOData_Update), displayName, (IBuilder builder, IUnRedoOperation operation) => CanRegisterDynamicIOData(builder, operation));
	}

	internal void RegisterOutputIOToIoc()
	{
		Expression<Func<object>> oldValue = () => GetModuOutputIOInfoClone(ID);
		string displayName = AppLocalizationService.GetLang("Lang_Edit") + AppLocalizationService.GetLang("界面数据") + ":" + FullName.Substring(FullName.LastIndexOf(',') + 1) + "ALL_IO";
		Ioc.Get<IUnRedoService>()?.Register(new DynamicIOUnRedoOperation(IOData_Redo, IOData_Undo, new UnRedo_DynamicIOData
		{
			ModuleID = ID,
			IsAllIO = true,
			IsInput = false,
			FullName = FullName,
			OldValue = oldValue,
			NewValue = null
		}, IOData_Update), displayName, (IBuilder builder, IUnRedoOperation operation) => CanRegisterDynamicIOData(builder, operation));
	}

	private object GetModuOutputIOInfoClone(uint id)
	{
		return ServerSDKManager.serverSDKManager.mModuleManager.GetModuOutputIOInfo(id);
	}

	private object GetModuInputIOInfoClone(uint id)
	{
		return ServerSDKManager.serverSDKManager.mModuleManager.GetModuInputIOInfo(id);
	}

	private ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST ConvertIODataToStruct(object obj)
	{
		if (obj == null)
		{
			return new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		}
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST_EX iMVS_MODULE_IO_INFO_LIST_EX = obj as ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST_EX;
		return iMVS_MODULE_IO_INFO_LIST_EX.GetSourceValue();
	}

	private bool CanRegisterDynamicIOData(IBuilder builder, IUnRedoOperation unRedoOperation)
	{
		IUnRedoDataDone<UnRedo_DynamicIOData> unRedoDone = unRedoOperation as IUnRedoDataDone<UnRedo_DynamicIOData>;
		if (builder.Actions.FirstOrDefault((IUnRedoActionOperation p) => p is IUnRedoDataDone<UnRedo_DynamicIOData> unRedoDataDone && unRedoDataDone.Data.IsAllIO && unRedoDataDone.Data.ModuleID == unRedoDone.Data.ModuleID && unRedoDataDone.Data.IsInput == unRedoDone.Data.IsInput) != null)
		{
			return false;
		}
		IRootParam rootParam = builder as IRootParam;
		if (rootParam.RootOperType != "ModifyConfig" && rootParam.RootOperType != "DeleteModule" && rootParam.RootOperType != "CopyModule")
		{
			return false;
		}
		if (unRedoDone.Data.OldValue is Expression<Func<object>> expression)
		{
			unRedoDone.Data.OldValue = expression.Compile()();
		}
		return true;
	}

	private void IOData_Undo(UnRedo_DynamicIOData data, IUnRedoParams unRedoParams)
	{
		(unRedoParams.Dispatcher as Dispatcher).Invoke(() =>
		{
			if (SevSolution.Instance[data.FullName] is SevModule sevModule)
			{
				if (data.IsInput)
				{
					ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleIOBeSubscribed(sevModule.ID, "");
					ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST cloneList = (ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST)iMVS_MODULE_SUBSCRIBE_INFO_LIST.Clone();
					sevModule.RemoveDynamicIn();
					ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST iMVS_MODULE_IO_INFO_LIST = ((data.OldValue is ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST) ? ((ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST)data.OldValue) : new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST());
					iMVS_MODULE_IO_INFO_LIST.nIoClass = 1;
					ServerSDKManager.serverSDKManager.mModuleManager.SetModuInputIOInfo(data.ModuleID, iMVS_MODULE_IO_INFO_LIST);
					sevModule.InitDynamicIO(iMVS_MODULE_IO_INFO_LIST, sevModule.Inputs);
					Done_IOData(sevModule, isInput: true, cloneList, data.IsReloadEnd);
				}
				else
				{
					ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST2 = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleIOBeSubscribed(sevModule.ID, "");
					ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST cloneList2 = (ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST)iMVS_MODULE_SUBSCRIBE_INFO_LIST2.Clone();
					sevModule.RemoveDynamicOut();
					ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST iMVS_MODULE_IO_INFO_LIST2 = ((data.OldValue is ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST) ? ((ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST)data.OldValue) : new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST());
					iMVS_MODULE_IO_INFO_LIST2.nIoClass = 2;
					ServerSDKManager.serverSDKManager.mModuleManager.SetModuOutputIOInfo(data.ModuleID, iMVS_MODULE_IO_INFO_LIST2);
					sevModule.InitDynamicIO(iMVS_MODULE_IO_INFO_LIST2, sevModule.Outputs);
					Done_IOData(sevModule, isInput: false, cloneList2, data.IsReloadEnd);
				}
			}
		});
	}

	private void IOData_Redo(UnRedo_DynamicIOData data, IUnRedoParams unRedoParams)
	{
		SevModule module = SevSolution.Instance[data.FullName] as SevModule;
		if (module == null)
		{
			return;
		}
		(unRedoParams.Dispatcher as Dispatcher).Invoke(() =>
		{
			if (data.IsInput)
			{
				ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleIOBeSubscribed(module.ID, "");
				ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST cloneList = (ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST)iMVS_MODULE_SUBSCRIBE_INFO_LIST.Clone();
				module.RemoveDynamicIn();
				ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST iMVS_MODULE_IO_INFO_LIST = ((data.NewValue is ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST) ? ((ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST)data.NewValue) : new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST());
				iMVS_MODULE_IO_INFO_LIST.nIoClass = 1;
				ServerSDKManager.serverSDKManager.mModuleManager.SetModuInputIOInfo(data.ModuleID, iMVS_MODULE_IO_INFO_LIST);
				module.InitDynamicIO(iMVS_MODULE_IO_INFO_LIST, module.Inputs);
				Done_IOData(module, isInput: true, cloneList, data.IsReloadEnd);
			}
			else
			{
				ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST2 = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleIOBeSubscribed(module.ID, "");
				ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST cloneList2 = (ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST)iMVS_MODULE_SUBSCRIBE_INFO_LIST2.Clone();
				module.RemoveDynamicOut();
				ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST iMVS_MODULE_IO_INFO_LIST2 = ((data.NewValue is ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST) ? ((ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST)data.NewValue) : new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST());
				iMVS_MODULE_IO_INFO_LIST2.nIoClass = 2;
				ServerSDKManager.serverSDKManager.mModuleManager.SetModuOutputIOInfo(data.ModuleID, iMVS_MODULE_IO_INFO_LIST2);
				module.InitDynamicIO(iMVS_MODULE_IO_INFO_LIST2, module.Outputs);
				Done_IOData(module, isInput: false, cloneList2, data.IsReloadEnd);
			}
		});
	}

	private void IOData_Update(UnRedo_DynamicIOData data)
	{
		if (SevSolution.Instance[data.FullName] is SevModule)
		{
			if (data.IsInput)
			{
				data.NewValue = GetModuInputIOInfoClone(data.ModuleID);
			}
			else
			{
				data.NewValue = GetModuOutputIOInfoClone(data.ModuleID);
			}
		}
	}

	internal void Set_SubParams(SubscribeParamData data, IUnRedoParams unRedoParams)
	{
		try
		{
			string moduleName = data.ModuleName;
			SevModule module = SevSolution.Instance[moduleName] as SevModule;
			IList<ISubParam> obj = data.ParamData as IList<ISubParam>;
			if (obj != null)
			{
				obj.ToList().ForEach((ISubParam x) =>
				{
					module.SetRunParamBind(x);
				});
			}
			IUpdateItemRoot obj2 = module.Params.Data as IUpdateItemRoot;
			if (obj2 != null)
			{
				IList<ISubParam> obj3 = data.ParamData as IList<ISubParam>;
				obj2.UpdateRunParamStatus((obj3 != null) ? obj3.Select((ISubParam x) => x.ParamName).ToList() : null);
			}
		}
		catch (Exception)
		{
		}
	}

	internal void Delete_SubParams(SubscribeParamData data, IUnRedoParams unRedoParams)
	{
		try
		{
			string moduleName = data.ModuleName;
			object obj = SevSolution.Instance[moduleName];
		}
		catch (Exception)
		{
		}
	}

	internal bool CanRegisterSubParam(IBuilder builder, IUnRedoOperation unRedoOperation)
	{
		IUnRedoDataDone<SubscribeParamData> subData = unRedoOperation as IUnRedoDataDone<SubscribeParamData>;
		IEnumerable<IUnRedoActionOperation> source = builder.Actions.Where((IUnRedoActionOperation p) => p is IUnRedoDataDone<SubscribeParamData> { Data: var data } && data?.ModuleName == subData.Data?.ModuleName);
		if (source.Count() != 0)
		{
			return false;
		}
		if (subData.Data.ParamData is Expression<Func<object>> expression)
		{
			subData.Data.ParamData = expression.Compile()();
			if (subData.Data.ParamData is IList<ISubParam> { Count: 0 })
			{
				return false;
			}
		}
		return true;
	}

	private void Param_Undo(UnRedo_ParamsData data, IUnRedoParams unRedoParams)
	{
		try
		{
			object obj = SevSolution.Instance[data.ModuleFullName];
			(obj as SevModule)?.SetAllParams(data.OldParamList);
		}
		catch
		{
		}
	}

	private void Param_Redo(UnRedo_ParamsData data, IUnRedoParams unRedoParams)
	{
		try
		{
			object obj = SevSolution.Instance[data.ModuleFullName];
			(obj as SevModule)?.SetAllParams(data.NewParamList);
		}
		catch
		{
		}
	}

	private void Param_Update(UnRedo_ParamsData data)
	{
		object newParamList = ((SevModule)SevSolution.Instance[data.ModuleFullName])?.GetModuleAllParams();
		data.NewParamList = newParamList;
	}

	private void Model_Undo(UnRedo_ModelData data, IUnRedoParams unRedoParams)
	{
		object obj = SevSolution.Instance[data.ModuleFullName];
		(obj as SevModule)?.ImportModel(data.OldModel);
	}

	private void Model_Redo(UnRedo_ModelData data, IUnRedoParams unRedoParams)
	{
		object obj = SevSolution.Instance[data.ModuleFullName];
		(obj as SevModule)?.ImportModel(data.NewModel);
	}

	private void Model_Update(UnRedo_ModelData data)
	{
		byte[] newModel = ((SevModule)SevSolution.Instance[data.ModuleFullName])?.GetModel();
		data.NewModel = newModel;
	}

	private void Done_IOData(SevModule module, bool isInput, ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST cloneList = null, bool isReloadEnd = true)
	{
		if (module is ISevGroup iSevGroup)
		{
			iSevGroup.SetIoParams();
		}
		if (module is ISevProcedure sevProcedure)
		{
			sevProcedure.SetIoParams();
		}
		if (cloneList != null)
		{
			module.RecoverSubscribe(cloneList);
		}
		IUpdateItemRoot updateItemRoot = ReloadFunc(module, isReloadEnd);
		string text = (isInput ? "DynamicInputParam" : "DynamicOutputParam");
		updateItemRoot?.UpdatDynamicIO(text);
	}

	private IUpdateItemRoot ReloadFunc(SevModule module, bool isReloadEnd = true)
	{
		IUpdateItemRoot updateItemRoot = ReloadFuncChild(module, isReloadEnd);
		updateItemRoot?.UpdatDynamicIO("DynamicDisplayParam");
		return updateItemRoot;
	}

	private IUpdateItemRoot ReloadFuncChild(SevModule module, bool isReloadEnd = true)
	{
		if (isReloadEnd && module.ExternPathStartNodes.ContainsKey("[Display]"))
		{
			object obj = module.ExternPathStartNodes["[Display]"];
			(obj as IReload)?.Reload();
		}
		return module.Params.Data as IUpdateItemRoot;
	}

	private void RegisterSubParamFunc(object module)
	{
		SevModule curModule = module as SevModule;
		Expression<Func<object>> paramData = () => (curModule.Params.Data as IUpdateItemRoot).GetAllRunParamBind(curModule.FullName);
		string displayName = AppLocalizationService.GetLang("Lang_Edit") + curModule.FullName + AppLocalizationService.GetLang("Tab_Params");
		Ioc.Get<IUnRedoService>()?.Register(new SubParamUnRedoOperation(curModule.Delete_SubParams, curModule.Set_SubParams, new SubscribeParamData
		{
			ModuleName = curModule.FullName,
			ParamData = paramData
		}), displayName, (IBuilder builder, IUnRedoOperation operation) => curModule.CanRegisterSubParam(builder, operation));
	}

	private void SetRunParamBind(ISubParam subParam)
	{
		if (subParam.ParamName.Length <= 0 || subParam.CurValue == null)
		{
			return;
		}
		if ((MathHelper.IsNumber(subParam.CurValue) || MathHelper.IsConst(subParam.CurValue)) && subParam.CurValue != "TRIGGER_STRING" && subParam.CurValue != "TRIGGER_STRING[]")
		{
			ParamSubManager.SetModuleParamBinding(subParam.ParamName, subParam.Type, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_CONSTANT, subParam.CurValue);
			return;
		}
		if (subParam.CurValue.Equals(SevSolution.ExternIO.Name + "[]") || subParam.CurValue == SevSolution.ExternIO.Name)
		{
			ParamSubManager.SetModuleParamBinding(subParam.ParamName, subParam.Type, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_GLOBAL, "", 0u, SevSolution.ExternIO.Name);
			return;
		}
		string text = "";
		int num = subParam.CurValue.IndexOf('[', 0);
		if (num > 0)
		{
			text = subParam.CurValue.Substring(num);
			text = text.Replace("[", "").Replace("]", "");
			subParam.CurValue = subParam.CurValue.Remove(subParam.CurValue.IndexOf('[', 0));
		}
		SevIO sevIO = GetIoByPath(subParam.CurValue);
		if (sevIO == null)
		{
			sevIO = SevSolution.Instance[subParam.CurValue] as SevIO;
		}
		if (sevIO == null)
		{
			return;
		}
		if (text.Contains('.'))
		{
			SevIO ioByPath = GetIoByPath(text);
			if (ioByPath != null)
			{
				ParamSubManager.SetModuleParamBinding(subParam.ParamName, subParam.Type, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_VARIABLE, "", sevIO.Root.ID, sevIO.Name, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_INDEX_TYPE.SUBSCRIBE_INDEX_VARIABLE, "", ioByPath.Root.ID, ioByPath.Name);
			}
		}
		else if (MathHelper.IsNumber(text))
		{
			ParamSubManager.SetModuleParamBinding(subParam.ParamName, subParam.Type, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_VARIABLE, "", sevIO.Root.ID, sevIO.Name, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_INDEX_TYPE.SUBSCRIBE_INDEX_CONSTANT, text);
		}
		else
		{
			ParamSubManager.SetModuleParamBinding(subParam.ParamName, subParam.Type, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_VARIABLE, "", sevIO.Root.ID, sevIO.Name, ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_INDEX_TYPE.SUBSCRIBE_INDEX_ALL, "All");
		}
	}

	/// <summary>
	/// 导出数据到文件
	/// </summary>
	[Obsolete("CH: 弃用,推荐(SaveAs(string path, string passWord = null)) | EN: Obsolete,recommend(SaveAs(string path, string password = null))", false)]
	public virtual string ExportFile(string path = null, string passWord = null, bool isExportAs = false, string initDir = null)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// 保存方案，与ExportFile功能一致
	/// </summary>
	/// <returns></returns>
	public virtual string Save()
	{
		return ExportFile();
	}

	/// <summary>
	/// 数据另存为
	/// </summary>
	/// <param name="path">存储路径</param>
	/// <param name="passWord">存储密码</param>
	/// <returns></returns>
	public virtual string SaveAs(string path, string passWord = null)
	{
		return ExportFile(path, (passWord == null) ? ModuleFilePassword : passWord);
	}

	bool ICatchCoreInfo.IsModelTrigger()
	{
		return SevSolution.IsParamModifyExecute && SevSolution.IsModelModifyExecute;
	}

	void IParamsOperator.GetParamsForConfig()
	{
		((IParamsOperator)this).ParamsDictionary = new Dictionary<string, byte[]>();
		ImvsSdkDefine.IMVS_MODULE_PARAM_LIST value = ServerSDKManager.serverSDKManager.mModuleManager.GetParamList(ID).Value;
		for (int i = 0; i < value.nParamNum; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_PARAM iMVS_MODULE_PARAM = value.stModuleParamList[i];
			((IParamsOperator)this).ParamsDictionary.Add(SunEyeVision.Util.StringUtil.UTF8GetString(iMVS_MODULE_PARAM.strParamName), iMVS_MODULE_PARAM.strParamValue);
		}
	}

	void IParamsOperator.DisposeParamsDict()
	{
		((IParamsOperator)this).ParamsDictionary = null;
	}
}
