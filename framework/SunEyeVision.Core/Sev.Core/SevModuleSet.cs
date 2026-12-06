using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Threading;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Util;
using SunEyeVision.ExternalCall.Common;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Core;

public abstract class SevModuleSet : SevModule, ISevModuleSet, ISevFrameBase, IParent, IChildren, IDisposable
{
	public static string IndexListName = "RunParamIndexListName";

	public static string HeadValuePre = "RunParamValueList_";

	public static string HeadPathPre = "RunParamPathList_";

	public static string GroupIDPre = "RunParamGroupID_";

	private List<string> _unReadyModuleNames;

	private readonly object syncObject = new object();

	private Dictionary<uint, SevModule> _preGenerateModules = new Dictionary<uint, SevModule>();

	private SevModuleCollection<SevModule> _Modules = new SevModuleCollection<SevModule>();

	private const string PreCommentKeyName = "DynamicComment_Items";

	private bool _isCommentLoaded = false;

	private SevCommentCollection<SevCommentInfo> _originCommentSource = new SevCommentCollection<SevCommentInfo>();

	private bool modules_IsLoaded = false;

	private ISevModule localVariablModule = null;

	private bool isLazyVarModule = true;

	private ISevModule procedureCommunicaitonModule = null;

	public override bool IsRunning
	{
		get
		{
			return isRunning;
		}
		internal set
		{
			base.IsRunning = value;
		}
	}

	private List<string> UnReadyModuleNames
	{
		get
		{
			if (_unReadyModuleNames == null)
			{
				initUnReadyModuleNames();
			}
			return _unReadyModuleNames;
		}
	}

	uint ISevModuleSet.UnReadyModuleID
	{
		get
		{
			string unReadyModuleName = ((ISevModuleSet)this).UnReadyModuleName;
			if (!string.IsNullOrEmpty(unReadyModuleName))
			{
				return Modules.FirstOrDefault((SevModule p) => p.Name == unReadyModuleName)?.ID ?? 0;
			}
			return 0u;
		}
	}

	string ISevModuleSet.UnReadyModuleName => UnReadyModuleNames?.FirstOrDefault();

	public SevModuleCollection<SevModule> Modules
	{
		get
		{
			if (!modules_IsLoaded)
			{
				lock (syncObject)
				{
				if (modules_IsLoaded)
				{
					return _Modules;
				}
				// 与 VmModuleSet.get_Modules 逐行一致（VM.Core/VmModuleSet.cs:92-116）：
				// 不预置 loaded 标记、不预建集合，由 LoadModules 末尾的 `Modules = collection` 置位。
				Ioc.Get<IUnRedoService>()?.SetIsLaziLoading(isLaziLoading: true);
				LoadModules();
				}
				LoadConnections(_Modules);
				foreach (SevModule module in _Modules)
				{
					if (module.IsImportProcess)
					{
						module.ImportProcess();
					}
				}
				Ioc.Get<IUnRedoService>()?.SetIsLaziLoading(isLaziLoading: false);
			}
			return _Modules;
		}
		set
		{
			if (_Modules != value)
			{
				_Modules = value;
				modules_IsLoaded = true;
				OnPropertyChanged("Modules");
				OnPropertyChanged("Children");
			}
		}
	}

	/// <summary>
	/// 加载路径专用：把集合标记为「已加载」，由方案文件还原填充子节点。
	/// 原厂由服务端在建图前先建空表，客户端还原途中不会向引擎要树；进程内模式下若不先标记，
	/// <see cref="Modules"/> 懒加载会回调引擎的 GetFirstLayerModuleTree，引擎再读回本集合，
	/// 形成无限递归（表现为方案加载窗口一直不关）。
	/// </summary>
	internal void MarkModulesKnownEmpty()
	{
		if (_Modules == null)
		{
			_Modules = new SevModuleCollection<SevModule>();
		}
		modules_IsLoaded = true;
	}

	IList IChildren.Children => Modules;

	IList ISevModuleSet.CommentSource => OriginCommentSource;

	public SevCommentCollection<SevCommentInfo> OriginCommentSource
	{
		get
		{
			if (!_isCommentLoaded)
			{
				_isCommentLoaded = true;
				LoadCommentData();
			}
			return _originCommentSource;
		}
		set
		{
			if (_originCommentSource != value)
			{
				_originCommentSource = value;
				OnPropertyChanged("CommentSource");
			}
		}
	}

	/// <summary>
	/// 二次开发对外局部变量
	/// </summary>
	public IVarModule LocalVariable => ((ISevModuleSet)this).LocalVariablModule as IVarModule;

	/// <summary>
	/// 局部变量模块
	/// </summary>
	ISevModule ISevModuleSet.LocalVariablModule
	{
		get
		{
			if (localVariablModule == null && isLazyVarModule)
			{
				localVariablModule = AddOrGetLocalVariableModule();
				isLazyVarModule = false;
			}
			return localVariablModule;
		}
	}

	/// <summary>
	/// 流程通信模块
	/// </summary>
	public object ProcedureCommunicaitonModule
	{
		get
		{
			if (procedureCommunicaitonModule == null)
			{
				procedureCommunicaitonModule = AddOrGetProcedureCommunicaitonModule();
			}
			return procedureCommunicaitonModule;
		}
		set
		{
			procedureCommunicaitonModule = (ISevModule)value;
		}
	}

	public SevModuleSet()
	{
	}

	public SevModuleSet(object param, string typeName)
		: base(param, typeName)
	{
	}

	protected SevModuleSet(ImvsSdkDefine.IMVS_MODULE_INFO module)
		: base(module)
	{
	}

	public override void ReFlashReadyState()
	{
	}

	private void initUnReadyModuleNames()
	{
		if (_unReadyModuleNames == null)
		{
			byte[] array = UserData["UnReadyModuleNames"];
			if (array == null)
			{
				_unReadyModuleNames = new List<string>();
				return;
			}
			_unReadyModuleNames = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(array).Split(';').Except(new string[1] { "" })
				.ToList();
		}
	}

	internal void ReFlashReadyInfoOfName(SevModule node, string oldName)
	{
		initUnReadyModuleNames();
		if ((!node.IsReady) ?? false)
		{
			int num = -1;
			if ((num = UnReadyModuleNames.IndexOf(oldName)) >= 0)
			{
				UnReadyModuleNames[num] = node.Name;
				UserData["UnReadyModuleNames"] = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetBytesPadZero(string.Join(";", UnReadyModuleNames));
				OnPropertyChanged("UnReadyModuleName");
			}
		}
	}

	internal void ReFlashReadyState(SevModule node)
	{
		RecordToUnReady(node);
	}

	internal void ReFlashLoadFailed()
	{
		initLoadState = false;
		OnPropertyChanged("IsLoadFailed");
	}

	private void RecordToUnReady(SevModule node)
	{
		initUnReadyModuleNames();
		bool? isReady = node.IsReady;
		if (!isReady.HasValue || isReady == true || node.IsOnDispose || node.IsForbidden)
		{
			if (UnReadyModuleNames.Contains(node.Name))
			{
				UnReadyModuleNames.Remove(node.Name);
				UserData["UnReadyModuleNames"] = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetBytesPadZero(string.Join(";", UnReadyModuleNames));
				OnPropertyChanged("UnReadyModuleName");
			}
		}
		else if (!UnReadyModuleNames.Contains(node.Name))
		{
			UnReadyModuleNames.Add(node.Name);
			UserData["UnReadyModuleNames"] = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetBytesPadZero(string.Join(";", UnReadyModuleNames));
			OnPropertyChanged("UnReadyModuleName");
		}
		if (Enumerable.Count(Modules, (SevModule p) => !p.IsOnDispose) == 0)
		{
			IsReady = null;
			return;
		}
		IsReady = !Modules.Any((SevModule p) => !p.IsOnDispose && !p.IsForbidden && p.IsReady == false);
	}

	/// <summary>
	/// 按子模块聚合本集合的就绪状态（与 RecordToUnReady 尾部同一判据）：
	/// 无未删除子模块 → null（原厂「等待添加模块」）；否则任一可见子模块未就绪即为 false。
	/// </summary>
	internal void RefreshReadyState()
	{
		if (Enumerable.Count(Modules, (SevModule p) => !p.IsOnDispose) == 0)
		{
			IsReady = null;
			return;
		}
		IsReady = !Modules.Any((SevModule p) => !p.IsOnDispose && !p.IsForbidden && p.IsReady == false);
	}

	internal void ResetLazyBuilder()
	{
		_Modules = new SevModuleCollection<SevModule>();
		modules_IsLoaded = false;
		OnPropertyChanged("Modules");
		OnPropertyChanged("Children");
		isLazyVarModule = false;
	}

	void ISevModuleSet.AddCommentSource(object source)
	{
		if (source is SevCommentInfo sevCommentInfo)
		{
			sevCommentInfo.Name = GenerateKeyName();
			OriginCommentSource.Add(sevCommentInfo);
			UserData[sevCommentInfo.Name] = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetBytesPadZero($"{sevCommentInfo.OriginPoint.X},{sevCommentInfo.OriginPoint.Y}#CommentData#{sevCommentInfo.Width}#CommentData#{sevCommentInfo.Height}#CommentData#{sevCommentInfo.Text}#CommentData#{sevCommentInfo.ZIndex}");
		}
	}

	void ISevModuleSet.UpdateCommentSource(object source)
	{
		SevCommentInfo info;
		if ((info = source as SevCommentInfo) != null)
		{
			SevCommentInfo sevCommentInfo = OriginCommentSource.FirstOrDefault((SevCommentInfo x) => x.Name == info.Name);
			sevCommentInfo.OriginPoint = info.OriginPoint;
			sevCommentInfo.Text = info.Text;
			sevCommentInfo.Width = info.Width;
			sevCommentInfo.Height = info.Height;
			sevCommentInfo.ZIndex = info.ZIndex;
			UserData[info.Name] = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetBytesPadZero($"{info.OriginPoint.X},{info.OriginPoint.Y}#CommentData#{info.Width}#CommentData#{info.Height}#CommentData#{info.Text}#CommentData#{info.ZIndex}");
		}
	}

	void ISevModuleSet.DeleteCommentSource(string name = null)
	{
		if (name == null)
		{
			foreach (SevCommentInfo item2 in OriginCommentSource)
			{
				UserData[item2.Name] = null;
			}
			OriginCommentSource = new SevCommentCollection<SevCommentInfo>();
		}
		else
		{
			SevCommentInfo item = OriginCommentSource.FirstOrDefault((SevCommentInfo x) => x.Name == name);
			OriginCommentSource.Remove(item);
			UserData[name] = null;
		}
	}

	private string GenerateKeyName()
	{
		int num = 0;
		if (_originCommentSource.Count > 0)
		{
			num = _originCommentSource.Select((SevCommentInfo x) => int.Parse(x.Name.Replace("DynamicComment_Items", ""))).Max();
		}
		return string.Format("{0}{1}", "DynamicComment_Items", num + 1);
	}

	private void LoadCommentData()
	{
		ImvsSdkDefine.IMVS_MODULE_ID_LIST astModuleId = new ImvsSdkDefine.IMVS_MODULE_ID_LIST
		{
			anModuleId = new uint[2064],
			nReserved = new uint[4]
		};
		astModuleId.nNum = 1;
		astModuleId.anModuleId[0] = ID;
		ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST iMVS_UIPARAM_INFO_LIST = ServerSDKManager.serverSDKManager.mModuleManager.FuzzyQueryUIParamValue(astModuleId, "DynamicComment_Items", bIsFuzzyQuery: true);
		if (iMVS_UIPARAM_INFO_LIST.nNum <= 0)
		{
			return;
		}
		ImvsSdkDefine.IMVS_UIPARAM_INFO iMVS_UIPARAM_INFO = iMVS_UIPARAM_INFO_LIST.astUiParamInfo[0];
		if (iMVS_UIPARAM_INFO.nValNum <= 0)
		{
			return;
		}
		SevCommentCollection<SevCommentInfo> sevCommentCollection = new SevCommentCollection<SevCommentInfo>();
		for (int i = 0; i < iMVS_UIPARAM_INFO.nValNum; i++)
		{
			ImvsSdkDefine.IMVS_UIPARAM_VALUE iMVS_UIPARAM_VALUE = iMVS_UIPARAM_INFO.astParamVal[i];
			SevCommentInfo sevCommentInfo = new SevCommentInfo();
			sevCommentInfo.Name = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_UIPARAM_VALUE.strParamName);
			string[] array = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_UIPARAM_VALUE.pParamData).Split(new string[1] { "#CommentData#" }, StringSplitOptions.None);
			if (array.Length == 5)
			{
				string[] array2 = array[0].Split(',');
				sevCommentInfo.OriginPoint = new Point(double.Parse(array2[0]), double.Parse(array2[1]));
				sevCommentInfo.Width = double.Parse(array[1]);
				sevCommentInfo.Height = double.Parse(array[2]);
				sevCommentInfo.Text = array[3];
				sevCommentInfo.ZIndex = int.Parse(array[4]);
				sevCommentCollection.Add(sevCommentInfo);
			}
		}
		OriginCommentSource = sevCommentCollection;
	}

	private void SaveCommentData(SevCommentInfo info)
	{
		string str = $"{info.OriginPoint.X},{info.OriginPoint.Y}#CommentData#{info.Width}#CommentData#{info.Height}#CommentData#{info.Text}";
		UserData[info.Name] = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetBytesPadZero(str);
	}

	public void DeleteInnerModules()
	{
		foreach (SevModule module in Modules)
		{
			SevSolution.Instance.AllModules.TryRemove(module.ID, out var _);
			SevSolution.MarkModified();
			if (module is SevModuleSet sevModuleSet)
			{
				sevModuleSet.DeleteInnerModules();
			}
		}
	}

	/// <summary>
	/// 加载模块
	/// </summary>
	protected virtual void LoadModules()
	{
		LoadModules(1u);
	}

	protected void LoadModules(uint parentCode)
	{
		try
		{
			LogHelper.Info("GetFirstLayerModuleTree获取前");
			ImvsSdkDefine.IMVS_NODE_TREE_INFO? firstLayerModuleTree = ServerSDKManager.serverSDKManager.mProcessManager.GetFirstLayerModuleTree(ID, parentCode);
			LogHelper.Info("GetFirstLayerModuleTree获取后");
			SevModuleCollection<SevModule> sevModuleCollection = new SevModuleCollection<SevModule>();
			ImvsSdkDefine.IMVS_NODE_TREE_INFO? iMVS_NODE_TREE_INFO = firstLayerModuleTree;
			ImvsSdkDefine.IMVS_NODE_TREE_INFO valueOrDefault = iMVS_NODE_TREE_INFO.GetValueOrDefault();
			if (!iMVS_NODE_TREE_INFO.HasValue)
			{
				return;
			}
			for (int i = 0; i < valueOrDefault.nChildNodeNum; i++)
			{
				ImvsSdkDefine.IMVS_MODULE_INFO proInfo = valueOrDefault.astChildNodeInfo[i];
				try
				{
					bool flag = _preGenerateModules.ContainsKey(proInfo.nNodeID);
					SevModule sevModule = (flag ? _preGenerateModules[proInfo.nNodeID] : CreatModuleByInfo(proInfo));
					if (!flag)
					{
						sevModule.PreAddModuleTo(this);
					}
					sevModuleCollection.Add(sevModule);
				}
				catch (Exception ex)
				{
					string text = proInfo.nNodeID + " " + SunEyeVision.Util.StringUtil.UTF8GetString(proInfo.strDisplayName) + ", " + ex.Message;
					text = text + "\r\n" + ex.StackTrace;
					// 反射建模块抛的是 TargetInvocationException，真实原因在 InnerException，逐层落日志。
					for (Exception inner = ex.InnerException; inner != null; inner = inner.InnerException)
					{
						text = text + "\r\n  --> " + inner.GetType().FullName + ": " + inner.Message
							+ "\r\n" + inner.StackTrace;
					}
					LogHelper.Error("Create module error: " + text);
				}
			}
			if (_preGenerateModules.Count > 0)
			{
				_preGenerateModules = new Dictionary<uint, SevModule>();
			}
			if (!SevSolution.IsLoading && sevModuleCollection.Count > 0)
			{
				ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST? iMVS_REPORT_MODULE_STATUS_INFO_LIST = ServerSDKManager.serverSDKManager.mProcessManager.QueryModuleRunningState(sevModuleCollection.Select((SevModule p) => p.ID).ToArray());
				ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST? iMVS_REPORT_MODULE_STATUS_INFO_LIST2 = iMVS_REPORT_MODULE_STATUS_INFO_LIST;
				ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST valueOrDefault2 = iMVS_REPORT_MODULE_STATUS_INFO_LIST2.GetValueOrDefault();
				if (iMVS_REPORT_MODULE_STATUS_INFO_LIST2.HasValue)
				{
					ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO[] pstModuleStatuInfo = valueOrDefault2.pstModuleStatuInfo;
					for (int num = 0; num < valueOrDefault2.nNum; num++)
					{
						ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO moduleState = pstModuleStatuInfo[num];
						sevModuleCollection[num].SetModuleState(moduleState);
					}
				}
			}
			Modules = sevModuleCollection;
			// 原厂客户端在集合建好后由子模块状态聚合出流程就绪（RecordToUnReady 的尾部逻辑）。
			// 懒加载建投影时没有“子模块状态变化”事件，需显式算一次，否则状态栏停在「等待添加模块」。
			RefreshReadyState();
			// 投影构建会经过参数写入（SevSolution.MarkModified），但这不是用户编辑；
			// 不清会让从引导页打开方案时误弹「是否保存已有方案?」。
			SevSolution.ClearModified();
		}
		catch (SevCoreException ex2)
		{
			string text2 = AppLocalizationService.GetLang("errCode:") + $"{ex2.errorCode:X}" + "\r\n";
			text2 = text2 + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex2.errorCode);
			// 带上集合身份与加载标志：这条错误多是「装载途中再次进入 LoadModules」，
			// 没有集合名/ID 时无法判断是哪层容器、哪个入口触发的递归。
			LogHelper.Error(
				$"LoadModules 失败: 集合={Name}({ID}) 类型={GetType().Name}"
				+ $" 已加载={modules_IsLoaded} 装载中={SevSolution.IsLoading} 子模块={Modules?.Count ?? 0} " + text2
				+ "\r\n" + ex2.StackTrace);
		}
	}

	protected void LoadConnections(SevModuleCollection<SevModule> modules)
	{
		if (modules == null || modules.Count == 0)
		{
			return;
		}
		ImvsSdkDefine.IMVS_MODULE_ID_LIST astModuleId = new ImvsSdkDefine.IMVS_MODULE_ID_LIST
		{
			anModuleId = new uint[2064],
			nReserved = new uint[4]
		};
		astModuleId.nNum = modules.Count;
		int num = 0;
		foreach (SevModule module in modules)
		{
			astModuleId.anModuleId[num++] = module.ID;
		}
		try
		{
			ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST iMVS_UIPARAM_INFO_LIST = ServerSDKManager.serverSDKManager.mModuleManager.FuzzyQueryUIParamValue(astModuleId, "SourceIndex", bIsFuzzyQuery: true);
			for (int i = 0; i < iMVS_UIPARAM_INFO_LIST.nNum; i++)
			{
				ImvsSdkDefine.IMVS_UIPARAM_INFO paramInfo = iMVS_UIPARAM_INFO_LIST.astUiParamInfo[i];
				SevModule sevModule = modules.FirstOrDefault((SevModule p) => p.ID == paramInfo.nObjectId);
				if (sevModule != null)
				{
					ImvsSdkDefine.IMVS_UIPARAM_VALUE[] astParamVal = paramInfo.astParamVal;
					for (int num2 = 0; num2 < paramInfo.nValNum; num2++)
					{
						ImvsSdkDefine.IMVS_UIPARAM_VALUE iMVS_UIPARAM_VALUE = astParamVal[num2];
						IndexData indexData = new IndexData
						{
							bIsLoad = true
						};
						indexData.strParamKey = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_UIPARAM_VALUE.strParamName);
						indexData.pParamValue = iMVS_UIPARAM_VALUE.pParamData;
						sevModule.SourceIndexList.Add(indexData);
					}
				}
			}
			ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST iMVS_UIPARAM_INFO_LIST2 = ServerSDKManager.serverSDKManager.mModuleManager.FuzzyQueryUIParamValue(astModuleId, "TargetIndex", bIsFuzzyQuery: true);
			for (int num3 = 0; num3 < iMVS_UIPARAM_INFO_LIST2.nNum; num3++)
			{
				ImvsSdkDefine.IMVS_UIPARAM_INFO paramInfo2 = iMVS_UIPARAM_INFO_LIST2.astUiParamInfo[num3];
				SevModule sevModule2 = modules.FirstOrDefault((SevModule p) => p.ID == paramInfo2.nObjectId);
				if (sevModule2 != null)
				{
					ImvsSdkDefine.IMVS_UIPARAM_VALUE[] astParamVal2 = paramInfo2.astParamVal;
					for (int num4 = 0; num4 < paramInfo2.nValNum; num4++)
					{
						ImvsSdkDefine.IMVS_UIPARAM_VALUE iMVS_UIPARAM_VALUE2 = astParamVal2[num4];
						IndexData indexData2 = new IndexData
						{
							bIsLoad = true
						};
						indexData2.strParamKey = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_UIPARAM_VALUE2.strParamName);
						indexData2.pParamValue = iMVS_UIPARAM_VALUE2.pParamData;
						sevModule2.TargetIndexList.Add(indexData2);
					}
				}
			}
			ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST iMVS_UIPARAM_INFO_LIST3 = ServerSDKManager.serverSDKManager.mModuleManager.FuzzyQueryUIParamValue(astModuleId, "Position", bIsFuzzyQuery: false);
			for (int num5 = 0; num5 < iMVS_UIPARAM_INFO_LIST3.nNum; num5++)
			{
				ImvsSdkDefine.IMVS_UIPARAM_INFO paramInfo3 = iMVS_UIPARAM_INFO_LIST3.astUiParamInfo[num5];
				SevModule sevModule3 = modules.FirstOrDefault((SevModule p) => p.ID == paramInfo3.nObjectId);
				ImvsSdkDefine.IMVS_UIPARAM_VALUE[] astParamVal3 = paramInfo3.astParamVal;
				if (sevModule3 != null && paramInfo3.nValNum > 0)
				{
					ImvsSdkDefine.IMVS_UIPARAM_VALUE iMVS_UIPARAM_VALUE3 = astParamVal3[0];
					sevModule3.Position = ExternalCallHelper.BytesToStruct<Point>(iMVS_UIPARAM_VALUE3.pParamData, 0, iMVS_UIPARAM_VALUE3.pParamData.Length);
				}
			}
			ImvsSdkDefine.IMVS_MODULE_ID_LIST stModuleId = new ImvsSdkDefine.IMVS_MODULE_ID_LIST
			{
				anModuleId = new uint[2064],
				nReserved = new uint[4]
			};
			int num6 = 0;
			foreach (SevModule item in modules.Where((SevModule p) => !(p is ISevProcedure)))
			{
				stModuleId.anModuleId[num6++] = item.ID;
			}
			stModuleId.nNum = num6;
			if (num6 <= 0)
			{
				return;
			}
			ImvsSdkDefine.IMVS_MODULE_STATE_LIST value = ServerSDKManager.serverSDKManager.mModuleManager.GetMultiModuEnableState(stModuleId).Value;
			for (int num7 = 0; num7 < value.nNum; num7++)
			{
				ImvsSdkDefine.IMVS_MODULE_STATE_INFO stateInfo = value.astModuState[num7];
				SevModule sevModule4 = modules.FirstOrDefault((SevModule p) => p.ID == stateInfo.nModuleId);
				if (sevModule4 != null)
				{
					sevModule4.isForbidden = stateInfo.nEnable == 0;
					sevModule4.bInitForbidden = false;
				}
			}
			LogHelper.Info("加载方案后失败状态 ---SevModuleSet---begin");
			if (!SevSolution.IsLoading && SevSolution._failReflashFlag)
			{
				lock (SevSolution._failFlagObject)
				{
					ImvsSdkDefine.IMVS_MODULE_STATE_LIST value2 = ServerSDKManager.serverSDKManager.mModuleManager.GetMultiObjectLoadState(stModuleId).Value;
					for (int num8 = 0; num8 < value2.nNum; num8++)
					{
						ImvsSdkDefine.IMVS_MODULE_STATE_INFO stateInfo2 = value2.astModuState[num8];
						SevModule sevModule5 = modules.FirstOrDefault((SevModule p) => p.ID == stateInfo2.nModuleId);
						if (sevModule5 != null)
						{
							switch (stateInfo2.nEnable)
							{
							case 1u:
								sevModule5.isLoadFailed = false;
								break;
							case 0u:
								sevModule5.isLoadFailed = true;
								break;
							case 2u:
								sevModule5.isLoadFailed = null;
								break;
							}
							sevModule5.initLoadState = true;
						}
					}
				}
			}
			LogHelper.Info("加载方案后失败状态 ---SevModuleSet---end");
		}
		catch (SevCoreException ex)
		{
			string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
			text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
			LogHelper.Error("LoadConnections error:" + text);
		}
	}

	protected static SevModule CreatModuleByInfo(ImvsSdkDefine.IMVS_PROCESS_INFO proInfo)
	{
		string text = "ProcedureModule";
		SevModule sevModule = CreateModuleToolRe(text, proInfo);
		if (sevModule != null)
		{
			sevModule.StrModuleName = text;
		}
		return sevModule;
	}

	internal static SevModule CreatModuleByInfo(ImvsSdkDefine.IMVS_MODULE_INFO proInfo)
	{
		string text = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(proInfo.strModuleName);
		// 组是客户端容器：原厂由 IMVSGroupCs.dll 提供 IMVSGroup 类型，本方该类型在 Core 里
		// （IMVSGroup.cs），安装包不部署同名程序集。缺了它 CreateModuleToolRe 会回退成普通
		// SevModule，组的子模块就永远不展开（保存时组为空、子模块与附件丢失，2026-12-06 桌面实测）。
		// 与 SevSolution.AddModuleByInfo 的类型 20 分支保持同一口径。
		if (proInfo.nModuleType == 20u)
		{
			SevModule group = new IMVSGroup(proInfo);
			group.StrModuleName = text;
			return group;
		}
		SevModule sevModule = CreateModuleToolRe(text, proInfo);
		sevModule.StrModuleName = text;
		return sevModule;
	}

	internal SevProcedure AddModuleByInfo(ImvsSdkDefine.IMVS_PROCESS_INFO proInfo, object calibData = null)
	{
		List<SevModule> source = Modules.ToList();
		// 同 AddModuleByInfo(IMVS_MODULE_INFO)：ID 在原厂契约里唯一，按 ID 判重。
		SevModule sevModule = source.FirstOrDefault((SevModule x) => x.ID == proInfo.nProcID);
		if (sevModule != null)
		{
			return sevModule as SevProcedure;
		}
		Ioc.Get<IUnRedoService>()?.SetIsLaziLoading(isLaziLoading: true);
		SevModule module = CreatModuleByInfo(proInfo);
		if (calibData != null && module is ISevProcedure sevProcedure)
		{
			sevProcedure.CalibrationData = calibData;
			sevProcedure.IsBootMode = true;
			if (calibData is IParent parent)
			{
				parent.Parent = sevProcedure;
			}
		}
		Ioc.Get<IUnRedoService>()?.SetIsLaziLoading(isLaziLoading: false);
		List<SevModule> source2 = Modules.ToList();
		SevModule sevModule2 = source2.FirstOrDefault((SevModule x) => x.Name == module.Name && x.ID == module.ID);
		if (sevModule2 == null)
		{
			Modules.Add(module);
		}
		Ioc.Get<IUnRedoService>()?.SetCopyStatus("true");
		return module as SevProcedure;
	}

	internal SevModule AddModuleByInfo(ImvsSdkDefine.IMVS_MODULE_INFO proInfo)
	{
		// 先取集合快照，再创建实例。原厂前提是「集合已加载过」才创建模块（打开方案/建流程时
		// Modules 已经加载）；本方新建流程后 Modules 仍是未加载状态，若沿用「先创建后取集合」，
		// Modules.ToList() 会在实例建好之后触发 LoadModules，而 LoadModules 只复用
		// _preGenerateModules 里的实例、对普通创建会再造一个同 ID 实例：
		// 新建实例进集合，先前的实例留在 AllModules 索引里，一个节点分裂成两份
		// （删除删掉索引里那份、状态栏读到集合里那份未关联的副本判未就绪）。
		List<SevModule> list = Modules.ToList();
		SevModule module = CreatModuleByInfo(proInfo);
		SevModule sevModule = list.FirstOrDefault((SevModule x) => x.ID == module.ID);
		if (sevModule == null)
		{
			list.Add(module);
		}
		else
		{
			module = sevModule;
		}
		Modules = new SevModuleCollection<SevModule>(list);
		// 新建的模块只进了集合、没设 Parent：删除时按 Parent 摘节点会摘不掉，
		// 导致该名称的序号仍被占用（表现为删了再建，序号继续往上走）。
		if (module.Parent == null)
		{
			module.PreAddModuleTo(this);
		}
		return module;
	}

	/// <summary>
	/// 根据模块类型，加载模块dll
	/// </summary>
	/// <param name="moduleName"></param>
	public static Assembly LoadModuleDLL(string moduleName)
	{
		string dirPath = string.Empty;
		Assembly assembly = null;
		Assembly assembly2 = null;
		if (SevSolution.ModulePathList.Keys.Contains(moduleName))
		{
			assembly = ActivatorWrap.GetAssemblyByFileName(SevSolution.ModulePathList[moduleName] + "\\" + moduleName + "Cs.dll");
			assembly2 = ActivatorWrap.GetAssemblyByFileName(SevSolution.ModulePathList[moduleName] + "\\" + moduleName + "Control.dll");
		}
		if (assembly == null || assembly2 == null)
		{
			if (SevSolution.ModulePathList.Keys.Contains(moduleName))
			{
				dirPath = SevSolution.ModulePathList[moduleName];
			}
			else
			{
				// 模块包根目录与原厂一致：<CurrentPath>\Module(sp)d（工具箱也扫这里，单一来源）。
				DirectoryInfo directoryInfo = new DirectoryInfo(CurrentPathHelper.Instance.GetCurrentPath() + "\\Module(sp)\\x64");
				DirectoryInfo[] directories = directoryInfo.GetDirectories();
				foreach (DirectoryInfo directoryInfo2 in directories)
				{
					if ((from p in directoryInfo2.GetDirectories()
						select p.Name).Contains(moduleName))
					{
						dirPath = directoryInfo2.FullName + "\\" + moduleName;
						SevSolution.ModulePathList.TryAdd(moduleName, dirPath);
						break;
					}
				}
			}
			if (assembly == null && File.Exists(dirPath + "\\" + moduleName + "Cs.dll"))
			{
				ActivatorWrap.LoadAssembly(dirPath + "\\" + moduleName + "Cs.dll");
				if (assembly == null)
				{
					assembly = ActivatorWrap.GetAssemblyByFileName(SevSolution.ModulePathList[moduleName] + "\\" + moduleName + "Cs.dll");
				}
			}
			if (assembly2 == null)
			{
				string text = dirPath + "\\Librarys.Config";
				if (File.Exists(text))
				{
					string[] libs = GetLibs(text);
					libs.ToList().ForEach((string p) =>
					{
						string text2 = dirPath + "\\" + p;
						if (File.Exists(text2))
						{
							ActivatorWrap.LoadAssembly(text2);
						}
					});
				}
				if (File.Exists(dirPath + "\\" + moduleName + "Control.dll"))
				{
					ActivatorWrap.LoadAssembly(dirPath + "\\" + moduleName + "Control.dll");
				}
			}
		}
		return assembly;
	}

	private static SevModule CreateFaceModule(string moduleName, object proInfo)
	{
		return ActivatorWrap.CreateInstance("SunEyeVision.Core.SevProxyModule", new object[2] { proInfo, moduleName }) as SevModule;
	}

	private static SevModule CreateModuleToolRe(string moduleName, object proInfo)
	{
		// 模块 ctor 会写默认界面参数/二进制参数，此时节点还没进方案对象图；
		// 标记构造期，让服务端参数表按 ID 暂存，模块登记时并入。
		uint constructId = proInfo is ImvsSdkDefine.IMVS_MODULE_INFO constructInfo ? constructInfo.nNodeID : 0u;
		SevEngineWorld.Instance.BeginConstruct(constructId);
		try
		{
			return CreateModuleToolReCore(moduleName, proInfo);
		}
		finally
		{
			SevEngineWorld.Instance.EndConstruct(constructId);
		}
	}

	private static SevModule CreateModuleToolReCore(string moduleName, object proInfo)
	{
		Assembly assembly = LoadModuleDLL(moduleName);
		if (assembly == null)
		{
			// 流程容器在原厂由 Global\ProcedureModule 包提供；本产品不依赖原厂包，
			// 直接用 Core 里的 SevProcedure 承载（它本身就是 ISevProcedure 实现）。
			if (moduleName == "ProcedureModule")
			{
				return ActivatorWrap.CreateInstance("SunEyeVision.Core.SevProcedure", new object[1] { proInfo }) as SevModule;
			}
			// 全局/局部变量模块在原厂由 Global 下的插件包提供；本产品不带该插件包，
			// 由变量程序集里的托管实现承载同一套模块 ID / 端口 / 参数命令。
			// 局部变量模块新建后按容器改名为 ProcessLocalVariableModule / GroupLocalVariableModule，
			// 方案重开时按该名重建，而这两个名字不在 ModulePathGenerate.txt 里，
			// 不在此收敛就会退化成普通 SevModule，丢掉变量表能力。
			if (moduleName == "GlobalVariableModule"
				|| moduleName == "LocalVariableModule"
				|| moduleName == "ProcessLocalVariableModule"
				|| moduleName == "GroupLocalVariableModule")
			{
				return ActivatorWrap.CreateInstance("SunEyeVision.XmlParser.Variable.SevGlobalVariableModule", new object[1] { proInfo }) as SevModule;
			}
			// 相机管理/通信管理在原厂由 Global 下的插件包提供；本产品不带该插件包，
			// 由 XmlParser 里的托管实现承载同一模块身份、参数命令与改名通知。
			// 原件证据：GlobalCameraModuleCs.dll（sha256 ac55d46c…9a90）、
			// CommManagerModuleCs.dll（sha256 ddfd8cc8…7d9f）已逐语句迁移到
			// SunEyeVision.XmlParser.GlobalModules。
			if (moduleName == "GlobalCameraModule")
			{
				return ActivatorWrap.CreateInstance("SunEyeVision.XmlParser.GlobalModules.SevGlobalCameraModule", new object[1] { proInfo }) as SevModule;
			}
			if (moduleName == "CommManagerModule")
			{
				return ActivatorWrap.CreateInstance("SunEyeVision.XmlParser.GlobalModules.SevCommManagerModule", new object[1] { proInfo }) as SevModule;
			}
			// 流程通信模块在原厂是原生 ProcedureComm.dll（Global\ProcedureComm），参数由模块自己应答，
			// 不在 XML 声明里（见 SevProcedureCommModule 的取证注释）；本产品用托管类承载同一协议。
			if (moduleName == "ProcedureComm" && proInfo is ImvsSdkDefine.IMVS_MODULE_INFO commInfo)
			{
				return new SevProcedureCommModule(commInfo);
			}
			return ActivatorWrap.CreateInstance("SunEyeVision.Core.SevModule", new object[2] { proInfo, moduleName }) as SevModule;
		}
		Type type = assembly.GetTypes().FirstOrDefault((Type p) => typeof(SevModule).IsAssignableFrom(p));
		return ActivatorWrap.CreateInstance(type, new object[1] { proInfo }) as SevModule;
	}

	/// <summary>
	/// 获取公共外部库路径
	/// </summary>
	/// <param name="libPath">Librarys.Config路径</param>
	/// <returns></returns>
	internal static string[] GetLibs(string libPath)
	{
		TextReader textReader = null;
		string text = null;
		try
		{
			textReader = File.OpenText(libPath);
			text = textReader.ReadToEnd();
		}
		catch (Exception ex)
		{
			throw new Exception("加载动态库配置文件异常:" + ex.Message + "\r\n配置文件:" + libPath);
		}
		finally
		{
			textReader?.Close();
		}
		text = text.Trim().Replace("\n", "");
		return text.Split('\r');
	}

	/// <summary>
	/// (输出)解订阅内部模块
	/// </summary>
	internal void UnSubInnerModule(SevModule preModule)
	{
		Outputs.GetAllLeafIO().ToList().ForEach((SevIO io) =>
		{
			if (io.RelateIO != null && preModule == io.RelateIO.Root)
			{
				io.RelateIO = null;
			}
		});
	}

	protected internal override object Export()
	{
		return null;
	}

	public override object Import(ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INFO info, ModelBase moduset)
	{
		return null;
	}

	public void ImportModule(SevModuleDataInfo moduDataInfo, object dispatcher)
	{
		if (moduDataInfo.strModuTypeName == "IMVSGroup")
		{
			SevSolution.ImportFile(this, moduDataInfo.strPath, null, 1u);
			return;
		}
		(dispatcher as Dispatcher).Invoke(() =>
		{
			ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INFO info = new ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INFO
			{
				nParentNodeID = moduDataInfo.nParentNodeID,
				nModuleID = moduDataInfo.nModuleID,
				strModuDisplayName = SunEyeVision.Util.StringUtil.UTF8GetFixLenBytes(moduDataInfo.strModuDisplayName, 256),
				nWaitTime = moduDataInfo.nWaitTime,
				pData = Marshal.AllocHGlobal((int)moduDataInfo.nDataLen)
			};
			Marshal.Copy(moduDataInfo.pData, 0, info.pData, (int)moduDataInfo.nDataLen);
			info.nDataLen = moduDataInfo.nDataLen;
			Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly p) => string.Equals(p.GetName().Name, moduDataInfo.strModuTypeName + "Cs"));
			if (assembly == null)
			{
				throw new Exception("未加载DLL");
			}
			Type type = assembly.GetTypes().FirstOrDefault((Type p) => typeof(ISevModule).IsAssignableFrom(p));
			object obj = ActivatorWrap.CreateInstance(type, new object[0]);
			try
			{
				(obj as SevModule).Import(info, this);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				Marshal.FreeHGlobal(info.pData);
			}
			(obj as SevModule).ReFlashReadyState();
		});
	}

	public override object GetNode(string key)
	{
		object obj = null;
		if (!string.IsNullOrEmpty(key) && key.First() == '(' && key.Last() == ')')
		{
			obj = base.GetNode(key);
		}
		else
		{
			obj = GetModuleByProtocol(key);
			if (obj == null)
			{
				obj = base.GetNode(key);
			}
		}
		return obj;
	}

	protected SevModule GetModuleByProtocol(string moduleInfo)
	{
		if (string.IsNullOrEmpty(moduleInfo))
		{
			return null;
		}
		return Modules.FirstOrDefault((SevModule p) => p != null && p.Name == moduleInfo);
	}

	/// <summary>
	/// 根据模块类型查找当前集合中的目标模块(注：若要查询全局类型模块，请直接使用VmSolution.Instance.Modules查询)
	/// </summary>
	/// <param name="allModules">待填充模块列表</param>
	/// <param name="type">模块类型</param>
	/// <param name="isCurrentLevel">是否本层级查询</param>
	public void GetAllModuleByType(List<SevModule> allModules, string type, bool isCurrentLevel = false)
	{
		if (string.IsNullOrEmpty(type))
		{
			return;
		}
		List<LinkModuleInfo> linkStack = GetLinkStack(type, isCurrentLevel);
		linkStack.ForEach((LinkModuleInfo x) =>
		{
			SevModule sevModule = CreateLinkModuleTrans(x, x.astStackModuleInfo.Count - 1);
			if (sevModule != null)
			{
				allModules.Add(sevModule);
			}
		});
	}

	/// <summary>
	/// 根据ID全方案搜索目标模块
	/// </summary>
	/// <param name="id">传入id</param>
	/// <returns>目标模块</returns>
	public SevModule GetModuleByID(uint id)
	{
		SevModule sevModule = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == id);
		if (sevModule != null)
		{
			return sevModule;
		}
		sevModule = SevSolution.Instance.AllModules.Values?.FirstOrDefault((SevModule x) => x.ID == id);
		if (sevModule != null)
		{
			return sevModule;
		}
		LinkModuleInfo targetModuleInfo = GetLinkStack(id);
		if (targetModuleInfo.astStackModuleInfo == null || Enumerable.Count(targetModuleInfo.astStackModuleInfo) == 0)
		{
			return null;
		}
		SevModule sevModule2 = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == targetModuleInfo.RootID);
		if (sevModule2 == null && SevSolution.VirtualPro != null && targetModuleInfo.RootID == SevSolution.VirtualPro.ID)
		{
			sevModule2 = SevSolution.VirtualPro;
			return ((sevModule2 as SevModuleSet).Modules.FirstOrDefault((SevModule x) => x.ID == targetModuleInfo.ParentID) is SevModuleSet sevModuleSet) ? sevModuleSet.CreateLinkModule(targetModuleInfo, targetModuleInfo.astStackModuleInfo.Count - 1) : null;
		}
		return (sevModule2 as SevModuleSet).CreateLinkModule(targetModuleInfo, targetModuleInfo.astStackModuleInfo.Count - 1);
	}

	public void GetAllModuleByIDs(List<SevModule> allModules, int[] ids)
	{
		if (ids == null || ids.Length == 0)
		{
			return;
		}
		List<LinkModuleInfo> allLinkStack = GetAllLinkStack();
		List<LinkModuleInfo> list = new List<LinkModuleInfo>();
		foreach (int item in ids)
		{
			LinkModuleInfo item2 = allLinkStack.FirstOrDefault((LinkModuleInfo x) => x.ID == item);
			if (item2.RootID != 0)
			{
				list.Add(item2);
			}
		}
		list.ForEach((LinkModuleInfo x) =>
		{
			SevModule sevModule = CreateLinkModuleTrans(x, x.astStackModuleInfo.Count - 1);
			if (sevModule != null)
			{
				allModules.Add(sevModule);
			}
		});
	}

	protected virtual SevModule CreateLinkModuleTrans(LinkModuleInfo moduleInfo, int index)
	{
		return CreateLinkModule(moduleInfo, index);
	}

	internal SevModule CreateLinkModule(LinkModuleInfo moduleInfo, int index)
	{
		ImvsSdkDefine.IMVS_MODULE_INFO proInfo = moduleInfo.astStackModuleInfo[index];
		SevSolution.Instance.AllModules.TryGetValue(proInfo.nNodeID, out var value);
		if (value == null)
		{
			lock (syncObject)
			{
				SevSolution.Instance.AllModules.TryGetValue(proInfo.nNodeID, out value);
				if (value == null)
				{
					Ioc.Get<IUnRedoService>()?.SetForbidRecord(isForbid: true);
					value = CreatModuleByInfo(proInfo);
					value.PreAddModuleTo(this);
					_preGenerateModules.Add(value.ID, value);
					Ioc.Get<IUnRedoService>()?.SetForbidRecord(isForbid: false);
				}
			}
		}
		if (index == 0)
		{
			return value;
		}
		return (value as SevModuleSet).CreateLinkModule(moduleInfo, index - 1);
	}

	protected virtual List<LinkModuleInfo> GetLinkStack(string type, bool isCurrentLevel)
	{
		List<LinkModuleInfo> returnInfos = new List<LinkModuleInfo>();
		List<LinkModuleInfo> linkStackInner = GetLinkStackInner(type, ID, (this is SevProcedure) ? 1u : 20u, isCurrentLevel);
		linkStackInner.ForEach((LinkModuleInfo x) =>
		{
			x.RootID = ID;
			returnInfos.Add(x);
		});
		return returnInfos;
	}

	private List<LinkModuleInfo> GetAllLinkStack()
	{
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
					List<LinkModuleInfo> allLinkStackInner = GetAllLinkStackInner(proList.astProcessInfo[i].nProcID, 1u);
					allLinkStackInner.ForEach((LinkModuleInfo x) =>
					{
						x.RootID = proList.astProcessInfo[i].nProcID;
						linkInfos.Add(x);
					});
				}
			}
		}
		if (SevSolution.VirtualPro != null)
		{
			SevModuleCollection<SevModule> modules = SevSolution.VirtualPro.Modules;
			if (modules != null && modules.Count > 0)
			{
				foreach (SevModule item in SevSolution.VirtualPro.Modules)
				{
					List<LinkModuleInfo> allLinkStackInner2 = GetAllLinkStackInner(item.ID, 20u);
					allLinkStackInner2.ForEach((LinkModuleInfo x) =>
					{
						x.ParentID = item.ID;
						x.RootID = SevSolution.VirtualPro.ID;
						linkInfos.Add(x);
					});
				}
			}
		}
		return linkInfos;
	}

	private List<LinkModuleInfo> GetAllLinkStackInner(uint nodeID, uint nObjectType)
	{
		List<LinkModuleInfo> listInfo = new List<LinkModuleInfo>();
		ImvsSdkDefine.IMVS_NODE_TREE_INFO? firstLayerModuleTree = ServerSDKManager.serverSDKManager.mProcessManager.GetFirstLayerModuleTree(nodeID, nObjectType);
		if (firstLayerModuleTree.HasValue && firstLayerModuleTree.HasValue)
		{
			ImvsSdkDefine.IMVS_NODE_TREE_INFO? iMVS_NODE_TREE_INFO = firstLayerModuleTree;
			ImvsSdkDefine.IMVS_NODE_TREE_INFO valueOrDefault = iMVS_NODE_TREE_INFO.GetValueOrDefault();
			if (iMVS_NODE_TREE_INFO.HasValue)
			{
				for (int i = 0; i < valueOrDefault.nChildNodeNum; i++)
				{
					ImvsSdkDefine.IMVS_MODULE_INFO node = valueOrDefault.astChildNodeInfo[i];
					if (node.nModuleType == 20)
					{
						List<LinkModuleInfo> allLinkStackInner = GetAllLinkStackInner(node.nNodeID, 20u);
						allLinkStackInner.ForEach((LinkModuleInfo x) =>
						{
							x.astStackModuleInfo.Add(node);
							listInfo.Add(x);
						});
					}
					LinkModuleInfo item = default;
					item.astStackModuleInfo = new List<ImvsSdkDefine.IMVS_MODULE_INFO>();
					item.ID = node.nNodeID;
					item.astStackModuleInfo.Add(node);
					listInfo.Add(item);
				}
			}
		}
		return listInfo;
	}

	protected List<LinkModuleInfo> GetLinkStackInner(string type, uint nodeID, uint nObjectType, bool isCurrentLevel)
	{
		List<LinkModuleInfo> listInfo = new List<LinkModuleInfo>();
		ImvsSdkDefine.IMVS_NODE_TREE_INFO? firstLayerModuleTree = ServerSDKManager.serverSDKManager.mProcessManager.GetFirstLayerModuleTree(nodeID, nObjectType);
		if (firstLayerModuleTree.HasValue && firstLayerModuleTree.HasValue)
		{
			ImvsSdkDefine.IMVS_NODE_TREE_INFO? iMVS_NODE_TREE_INFO = firstLayerModuleTree;
			ImvsSdkDefine.IMVS_NODE_TREE_INFO valueOrDefault = iMVS_NODE_TREE_INFO.GetValueOrDefault();
			if (iMVS_NODE_TREE_INFO.HasValue)
			{
				for (int i = 0; i < valueOrDefault.nChildNodeNum; i++)
				{
					ImvsSdkDefine.IMVS_MODULE_INFO node = valueOrDefault.astChildNodeInfo[i];
					string text = SunEyeVision.Util.StringUtil.UTF8GetString(node.strModuleName);
					if (text == "IMVSGroup" && !isCurrentLevel)
					{
						List<LinkModuleInfo> linkStackInner = GetLinkStackInner(type, node.nNodeID, 20u, isCurrentLevel: false);
						linkStackInner.ForEach((LinkModuleInfo x) =>
						{
							x.astStackModuleInfo.Add(node);
							listInfo.Add(x);
						});
					}
					if (!(text != type))
					{
						LinkModuleInfo item = default;
						item.astStackModuleInfo = new List<ImvsSdkDefine.IMVS_MODULE_INFO>();
						item.ID = node.nNodeID;
						item.astStackModuleInfo.Add(node);
						listInfo.Add(item);
					}
				}
			}
		}
		return listInfo;
	}

	private LinkModuleInfo GetLinkStack(uint id)
	{
		LinkModuleInfo result = new LinkModuleInfo
		{
			astStackModuleInfo = new List<ImvsSdkDefine.IMVS_MODULE_INFO>()
		};
		ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? allProcessList = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllProcessList();
		if (allProcessList.HasValue && allProcessList.HasValue)
		{
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? iMVS_PROCESS_INFO_LIST = allProcessList;
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST valueOrDefault = iMVS_PROCESS_INFO_LIST.GetValueOrDefault();
			if (iMVS_PROCESS_INFO_LIST.HasValue)
			{
				for (int i = 0; i < valueOrDefault.nNum; i++)
				{
					if (GetLinkStackInner(ref result, id, valueOrDefault.astProcessInfo[i].nProcID, 1u))
					{
						result.RootID = valueOrDefault.astProcessInfo[i].nProcID;
						result.ID = id;
						return result;
					}
				}
			}
		}
		if (SevSolution.VirtualPro != null)
		{
			SevModuleCollection<SevModule> modules = SevSolution.VirtualPro.Modules;
			if (modules != null && modules.Count > 0)
			{
				foreach (SevModule module in SevSolution.VirtualPro.Modules)
				{
					if (GetLinkStackInner(ref result, id, module.ID, 20u))
					{
						result.ParentID = module.ID;
						result.RootID = SevSolution.VirtualPro.ID;
						result.ID = id;
						return result;
					}
				}
			}
		}
		return result;
	}

	private bool GetLinkStackInner(ref LinkModuleInfo moduleInfo, uint id, uint nodeID, uint nObjectType)
	{
		ImvsSdkDefine.IMVS_NODE_TREE_INFO? firstLayerModuleTree = ServerSDKManager.serverSDKManager.mProcessManager.GetFirstLayerModuleTree(nodeID, nObjectType);
		if (firstLayerModuleTree.HasValue && firstLayerModuleTree.HasValue)
		{
			ImvsSdkDefine.IMVS_NODE_TREE_INFO? iMVS_NODE_TREE_INFO = firstLayerModuleTree;
			ImvsSdkDefine.IMVS_NODE_TREE_INFO valueOrDefault = iMVS_NODE_TREE_INFO.GetValueOrDefault();
			if (iMVS_NODE_TREE_INFO.HasValue)
			{
				IEnumerable<ImvsSdkDefine.IMVS_MODULE_INFO> source = valueOrDefault.astChildNodeInfo.Where((ImvsSdkDefine.IMVS_MODULE_INFO x) => x.nNodeID == id);
				if (source.Count() > 0)
				{
					moduleInfo.astStackModuleInfo.Add(source.First());
					return true;
				}
				for (int num = 0; num < valueOrDefault.nChildNodeNum; num++)
				{
					ImvsSdkDefine.IMVS_MODULE_INFO item = valueOrDefault.astChildNodeInfo[num];
					string text = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(item.strModuleName);
					if (text == "IMVSGroup" && GetLinkStackInner(ref moduleInfo, id, item.nNodeID, 20u))
					{
						moduleInfo.astStackModuleInfo.Add(item);
						return true;
					}
				}
			}
		}
		return false;
	}

	[Obsolete("CH: 弃用，使用会产生严重性能问题) | EN: Obsolete)", false)]
	public void GetAllModule(List<SevModule> allModules)
	{
		foreach (SevModule module in Modules)
		{
			if (module is SevModuleSet)
			{
				allModules.Add(module);
				(module as SevModuleSet).GetAllModule(allModules);
			}
			else
			{
				allModules.Add(module);
			}
		}
		if (this is SevSolution && SevSolution.VirtualPro?.Modules != null)
		{
			SevSolution.VirtualPro?.GetAllModule(allModules);
		}
	}

	/// <summary>
	/// 获取订阅全局变量的模块
	/// </summary>
	/// <param name="FullName">模块全名称</param>
	/// <param name="ModuleId">模块ID</param>
	/// <returns></returns>
	public string GetGlobalVariabelInputModule(int ModuleId, string ioName, ref Dictionary<uint, ImvsSdkDefine.IMVS_MODULE_INFO> allList)
	{
		if (allList == null || allList.Count <= 0)
		{
			allList = GetAllModuleList();
		}
		List<string> list = new List<string>();
		GetInputModuleFullName(ModuleId, allList, list);
		list.Reverse();
		string text = string.Join(".", list.ToArray());
		if (SevSolution.Instance.AllModules.ContainsKey((uint)ModuleId))
		{
			SevModule sevModule = SevSolution.Instance.AllModules[(uint)ModuleId];
			if (sevModule.GetIO(ioName) == null)
			{
				return "";
			}
		}
		return string.IsNullOrEmpty(text) ? "" : (text + "." + ioName);
	}

	public void GetInputModuleFullName(int ModuleId, Dictionary<uint, ImvsSdkDefine.IMVS_MODULE_INFO> AllList, List<string> NameList)
	{
		if (AllList.ContainsKey((uint)ModuleId))
		{
			ImvsSdkDefine.IMVS_MODULE_INFO iMVS_MODULE_INFO = AllList[(uint)ModuleId];
			string item = SunEyeVision.Util.StringUtil.UTF8GetString(iMVS_MODULE_INFO.strDisplayName);
			string item2 = SunEyeVision.Util.StringUtil.UTF8GetString(AllList[iMVS_MODULE_INFO.nProcessID].strModuleName);
			NameList.Add(item);
			if (iMVS_MODULE_INFO.nProcessID < 20000)
			{
				NameList.Add(item2);
			}
			if (iMVS_MODULE_INFO.nProcessID >= 20000)
			{
				GetInputModuleFullName((int)iMVS_MODULE_INFO.nProcessID, AllList, NameList);
			}
		}
	}

	private static Dictionary<uint, ImvsSdkDefine.IMVS_MODULE_INFO> GetAllModuleList(object param = null)
	{
		Dictionary<uint, ImvsSdkDefine.IMVS_MODULE_INFO> dictionary = new Dictionary<uint, ImvsSdkDefine.IMVS_MODULE_INFO>();
		ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? allProcessList = ServerSDKManager.serverSDKManager.mSolutionManager.GetAllProcessList();
		if (allProcessList.HasValue && allProcessList.HasValue)
		{
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST? iMVS_PROCESS_INFO_LIST = allProcessList;
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST valueOrDefault = iMVS_PROCESS_INFO_LIST.GetValueOrDefault();
			if (iMVS_PROCESS_INFO_LIST.HasValue)
			{
				for (int i = 0; i < valueOrDefault.nNum; i++)
				{
					ImvsSdkDefine.IMVS_PROCESS_INFO iMVS_PROCESS_INFO = valueOrDefault.astProcessInfo[i];
					ImvsSdkDefine.IMVS_MODULE_INFO value = new ImvsSdkDefine.IMVS_MODULE_INFO
					{
						nNodeID = iMVS_PROCESS_INFO.nProcID,
						strModuleName = iMVS_PROCESS_INFO.strProcName
					};
					dictionary.Add(iMVS_PROCESS_INFO.nProcID, value);
					GetSolAllModule(iMVS_PROCESS_INFO.nProcID, 1u, dictionary);
				}
			}
		}
		else
		{
			dictionary = null;
		}
		return dictionary;
	}

	private static void GetSolAllModule(uint nObjectID, uint nObjectType, Dictionary<uint, ImvsSdkDefine.IMVS_MODULE_INFO> moduleList)
	{
		ImvsSdkDefine.IMVS_NODE_TREE_INFO? firstLayerModuleTree = ServerSDKManager.serverSDKManager.mProcessManager.GetFirstLayerModuleTree(nObjectID, nObjectType);
		if (firstLayerModuleTree.HasValue && firstLayerModuleTree.HasValue)
		{
			ImvsSdkDefine.IMVS_NODE_TREE_INFO? iMVS_NODE_TREE_INFO = firstLayerModuleTree;
			ImvsSdkDefine.IMVS_NODE_TREE_INFO valueOrDefault = iMVS_NODE_TREE_INFO.GetValueOrDefault();
			if (!iMVS_NODE_TREE_INFO.HasValue)
			{
				return;
			}
			for (int i = 0; i < valueOrDefault.nChildNodeNum; i++)
			{
				ImvsSdkDefine.IMVS_MODULE_INFO value = valueOrDefault.astChildNodeInfo[i];
				string text = SunEyeVision.Util.StringUtil.UTF8GetString(value.strModuleName);
				value.nProcessID = nObjectID;
				if (text == "IMVSGroup")
				{
					moduleList.Add(value.nNodeID, value);
					GetSolAllModule(value.nNodeID, 20u, moduleList);
				}
				else
				{
					moduleList.Add(value.nNodeID, value);
				}
			}
		}
		else
		{
			moduleList = null;
		}
	}

	public object ProcedurePaste(object copyInfos)
	{
		if (copyInfos != null)
		{
			IList list = copyInfos as IList;
			Dictionary<object, object> dictionary = new Dictionary<object, object>();
			foreach (object item2 in list)
			{
				string sub = (string)item2;
				object obj = SevSolution.Instance[sub];
				if (obj == null)
				{
					continue;
				}
				if (obj is IMVSGroup iMVSGroup)
				{
					SevModuleDataInfo sevModuleDataInfo = (SevModuleDataInfo)iMVSGroup.Export();
					ISevGroup iSevGroup = SevSolution.LoadGroup(this, sevModuleDataInfo.strPath, null, isFromCopy: true);
					try
					{
						if (File.Exists(sevModuleDataInfo.strPath))
						{
							File.Delete(sevModuleDataInfo.strPath);
						}
					}
					catch
					{
					}
					if (iSevGroup == null)
					{
						throw new Exception(AppLocalizationService.GetLang("Lang_CopyFailed"));
					}
					dictionary[obj] = iSevGroup;
					string displayName = "复制所有模块参数:" + iMVSGroup.FullName + ", " + iSevGroup.FullName;
					Ioc.Get<IUnRedoService>()?.Register(new CopyModuleParamOperation(AllParamData_Redo, AllParamData_Undo, new AllModuleParamData
					{
						SourceModuleID = iMVSGroup.ID,
						TargetMoudleID = iSevGroup.ID
					}), displayName);
					ServerSDKManager.serverSDKManager.mModuleManager.CopyModuleParam(iMVSGroup.ID, iSevGroup.ID);
					((ISevModuleSet)iSevGroup).IsForbidden = ((ISevModuleSet)iMVSGroup).IsForbidden;
					(iSevGroup as SevModule).InitDynamicIO();
					continue;
				}
				if (obj is SevIO sevIO)
				{
					SevModule sevModule = (sevIO.Parent as SevModuleSet)?.GetModuleByProtocol(sevIO.Name.Replace("%", ""));
					obj = ((sevModule == null) ? obj : sevModule);
				}
				object obj3 = null;
				try
				{
					object[] args = ((!(obj is ISubjectModel)) ? new object[1] { this } : new object[2]
					{
						this,
						(obj as SevModule).StrModuleName
					});
					obj3 = ActivatorWrap.CreateInstance(obj.GetType(), args);
				}
				catch (SevCoreException ex)
				{
					if (ex.errorCode == -536870143)
					{
						foreach (object value in dictionary.Values)
						{
							if (value != null)
							{
								(value as SevModule).ModulePaste(dictionary);
							}
						}
					}
					throw ex;
				}
				dictionary[obj] = obj3;
				for (int num = (obj3 as SevModule).Outputs.OfType<DynamicSevIO>().ToList().Count; num >= 1; num--)
				{
					DynamicSevIO item = (obj3 as SevModule).Outputs.OfType<DynamicSevIO>().ToList()[num - 1];
					(obj3 as SevModule).Outputs.Remove(item);
				}
				string displayName2 = "复制所有模块参数:" + (obj as SevModule).FullName + ", " + (obj as SevModule).FullName;
				Ioc.Get<IUnRedoService>()?.Register(new CopyModuleParamOperation(AllParamData_Redo, AllParamData_Undo, new AllModuleParamData
				{
					SourceModuleID = (obj as SevModule).ID,
					TargetMoudleID = (obj3 as SevModule).ID
				}), displayName2);
				ServerSDKManager.serverSDKManager.mModuleManager.CopyModuleParam((obj as SevModule).ID, (obj3 as SevModule).ID);
				(obj3 as SevModule).IsForbidden = (obj as SevModule).IsForbidden;
				if (!(obj3 is IMVSGroup))
				{
					(obj3 as SevModule).RegisterInputIOToIoc();
					(obj3 as SevModule).RegisterOutputIOToIoc();
				}
				(obj3 as SevModule).InitDynamicIO();
			}
			foreach (object value2 in dictionary.Values)
			{
				if (value2 != null)
				{
					(value2 as SevModule).ModulePaste(dictionary);
				}
			}
			foreach (object value3 in dictionary.Values)
			{
				if (value3 != null)
				{
					(value3 as SevModule).ModulePasteFinish(dictionary);
				}
			}
			return dictionary;
		}
		return null;
	}

	internal void AllParamData_Undo(AllModuleParamData data, IUnRedoParams unRedoParams)
	{
	}

	internal void AllParamData_Redo(AllModuleParamData data, IUnRedoParams unRedoParams)
	{
		ServerSDKManager.serverSDKManager.mModuleManager.CopyModuleParam(data.SourceModuleID, data.TargetMoudleID);
	}

	public virtual void CopyProcedure()
	{
	}

	/// <summary>
	/// 设置子节点运行状态
	/// </summary>
	internal void SetChildRunState(bool isRuning)
	{
		(from p in SevSolution.Instance.AllModules.Values.ToList()
			where p.Parent == this
			select p).ToList().ForEach((SevModule p) =>
		{
			p.IsRunning = isRuning;
		});
	}

	/// <summary>
	/// 设置全局模块运行状态
	/// </summary>
	internal void SetGlobalRunState(bool isRuning)
	{
		(from p in SevSolution.Instance.AllModules.Values.ToList()
			where p.IsGlobalModu && p.Parent == SevSolution.Instance
			select p).ToList().ForEach((SevModule p) =>
		{
			p.IsRunning = isRuning;
		});
	}

	List<string> ISevModuleSet.GetAllDynamicParam()
	{
		ImvsSdkDefine.IMVS_MODULE_PARAM_LIST? allDynamicParam = ServerSDKManager.serverSDKManager.mModuleManager.GetAllDynamicParam(ID);
		List<string> list = new List<string>();
		ImvsSdkDefine.IMVS_MODULE_PARAM_LIST? iMVS_MODULE_PARAM_LIST = allDynamicParam;
		ImvsSdkDefine.IMVS_MODULE_PARAM_LIST valueOrDefault = iMVS_MODULE_PARAM_LIST.GetValueOrDefault();
		if (iMVS_MODULE_PARAM_LIST.HasValue)
		{
			for (int i = 0; i < valueOrDefault.nParamNum; i++)
			{
				ImvsSdkDefine.IMVS_MODULE_PARAM iMVS_MODULE_PARAM = valueOrDefault.stModuleParamList[i];
				string item = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_MODULE_PARAM.strParamName);
				list.Add(item);
			}
		}
		return list;
	}

	protected override object GetSelfExternNode(string sub)
	{
		if (sub == null || sub.Length == 0)
		{
			return this;
		}
		if (sub.StartsWith("[UserVar]"))
		{
			if (sub.Contains('.'))
			{
				return (((ISevModuleSet)this).LocalVariablModule as SevModule)?[sub.Remove(0, "[UserVar]".Length + 1)];
			}
			return ((ISevModuleSet)this).LocalVariablModule;
		}
		return base.GetSelfExternNode(sub);
	}

	ISevModule ISevModuleSet.AddLocalVariableModule()
	{
		if (((ISevModuleSet)this).LocalVariablModule != null)
		{
			return localVariablModule;
		}
		localVariablModule = AddOrGetLocalVariableModule(isAdd: true);
		(localVariablModule as SevModule).isSetCallBack = 1;
		return localVariablModule;
	}

	/// <summary>
	/// 按模块名在本容器下创建模块（清理台账 #3：原先由控件层反射 Core 类型完成）。
	/// 与加载时 <see cref="CreatModuleByInfo(ImvsSdkDefine.IMVS_MODULE_INFO)"/> 同一口径：
	/// 组由 <see cref="IMVSGroup"/> 承载，其余由通用 <see cref="SevModule"/> 承载；
	/// 构造函数接收父容器，经 <c>CreateToModuleSet</c> → <c>IMVS_SyncAddOneModule</c> 由平台分配 ID。
	/// </summary>
	ISevModule ISevModuleSet.AddModuleByName(string moduleName)
	{
		if (string.IsNullOrEmpty(moduleName))
		{
			throw new ArgumentException("模块名不能为空", nameof(moduleName));
		}
		SevModule created = string.Equals(moduleName, "IMVSGroup", StringComparison.Ordinal)
			? new IMVSGroup(this)
			: new SevModule(this, moduleName);
		return created;
	}

	/// <summary>
	/// 获取局部变量模块
	/// </summary>
	/// <returns></returns>
	internal ISevModule AddOrGetLocalVariableModule(bool isAdd = false)
	{
		ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO pstRelateModuleInfo = new ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO
		{
			nContainerModuleId = ID
		};
		if (this is ISevProcedure)
		{
			pstRelateModuleInfo.nContainerModuleType = 1;
		}
		else if (this is ISevGroup)
		{
			pstRelateModuleInfo.nContainerModuleType = 20;
		}
		pstRelateModuleInfo.nRelateModuleType = 25;
		pstRelateModuleInfo.strRelateModuleDefaultName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes("LocalVariableModule", 256);
		pstRelateModuleInfo.strRelateModuleName = new byte[256];
		int num = 0;
		num = ((!isAdd) ? ServerSDKManager.serverSDKManager.mProcessManager.GetContainerRelateModule(ref pstRelateModuleInfo) : ServerSDKManager.serverSDKManager.mProcessManager.AddContainerRelateModule(ref pstRelateModuleInfo));
		switch (num)
		{
		case -536870142:
			return null;
		default:
			throw new SevCoreException(num);
		case 0:
		{
			uint relateModuleId = (uint)pstRelateModuleInfo.nRelateModuleId;
			// 原厂模块状态在服务端，客户端随时可以新建一个包装对象；本产品的对象就是状态本体，
			// 方案里已经存在同一 ID 的局部变量模块时必须直接复用，重建会把已装载的变量表覆盖成空表。
			SevSolution solution = SevSolution.Instance;
			SevModule exist = null;
			if (solution?.AllModules != null)
			{
				solution.AllModules.TryGetValue(relateModuleId, out exist);
			}
			if (exist != null)
			{
				return exist;
			}
			SevModule sevModule = CreateModuleToolRe("GlobalVariableModule", new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				nNodeID = relateModuleId,
				strModuleName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes("LocalVariableModule", 64),
				strDisplayName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(AppLocalizationService.GetLang(SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(pstRelateModuleInfo.strRelateModuleName)), 256),
				nModuleType = 25u
			});
			sevModule.Parent = this;
			// 原厂由服务端把模块挂到容器的模块清单里；本产品的容器清单在内存中，必须显式加入，
			// 否则方案保存时遍历不到这个局部变量模块。
			((IChildren)this).Children.Add(sevModule);
			if (this is ISevProcedure)
			{
				sevModule.StrModuleName = "ProcessLocalVariableModule";
				sevModule.Name = AppLocalizationService.GetLang("ProcessLocalVariableModule");
			}
			else if (this is ISevGroup)
			{
				sevModule.StrModuleName = "GroupLocalVariableModule";
				sevModule.Name = AppLocalizationService.GetLang("GroupLocalVariableModule");
			}
			return sevModule;
		}
		}
	}

	/// <summary>
	/// 获取流程通信模块
	/// </summary>
	/// <returns></returns>
	internal ISevModule AddOrGetProcedureCommunicaitonModule()
	{
		ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO pstRelateModuleInfo = new ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO
		{
			nContainerModuleId = ID
		};
		if (this is ISevProcedure)
		{
			pstRelateModuleInfo.nContainerModuleType = 1;
		}
		pstRelateModuleInfo.nRelateModuleType = 26;
		string lang = AppLocalizationService.GetLang("ProcedureComm");
		pstRelateModuleInfo.strRelateModuleDefaultName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(lang, 256);
		pstRelateModuleInfo.strRelateModuleName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes("ProcedureComm", 256);
		int num = 0;
		num = ServerSDKManager.serverSDKManager.mProcessManager.GetContainerRelateModule(ref pstRelateModuleInfo);
		if (num != 0)
		{
			num = ServerSDKManager.serverSDKManager.mProcessManager.AddContainerRelateModule(ref pstRelateModuleInfo);
		}
		switch (num)
		{
		case -536870142:
			return null;
		default:
			throw new SevCoreException(num);
		case 0:
		{
			ImvsSdkDefine.IMVS_MODULE_INFO iMVS_MODULE_INFO = new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				nNodeID = (uint)pstRelateModuleInfo.nRelateModuleId,
				strModuleName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes("ProcedureComm", 64),
				strDisplayName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(lang, 64)
			};
			SevModule sevModule = CreateModuleToolRe(SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_MODULE_INFO.strModuleName), iMVS_MODULE_INFO);
			if (sevModule != null)
			{
				sevModule.StrModuleName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_MODULE_INFO.strModuleName);
				sevModule.Parent = this;
			}
			return sevModule;
		}
		}
	}
}
