using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Threading;
using SunEyeVision.SourceCommon.ErrorCodes;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.Log;
using SunEyeVision.SourceCommon.UtilSpace;
using SunEyeVision.SourceCommon.ExternalCall.Common;
using SunEyeVision.SourceCommon.PlatformSDKCS;
using SunEyeVision.SourceCommon.Utility.SingleInstance;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceModel.Model;

public abstract class VmModuleSet : VmModule, IVmModuleSet, IVmFrameBase, IParent, IChildren, IDisposable
{
	public static string IndexListName = "RunParamIndexListName";

	public static string HeadValuePre = "RunParamValueList_";

	public static string HeadPathPre = "RunParamPathList_";

	public static string GroupIDPre = "RunParamGroupID_";

	private List<string> _unReadyModuleNames;

	private readonly object syncObject = new object();

	private Dictionary<uint, VmModule> _preGenerateModules = new Dictionary<uint, VmModule>();

	private VmModuleCollection<VmModule> _Modules = new VmModuleCollection<VmModule>();

	private const string PreCommentKeyName = "DynamicComment_Items";

	private bool _isCommentLoaded = false;

	private VMCommentCollection<VMCommentInfo> _originCommentSource = new VMCommentCollection<VMCommentInfo>();

	private bool modules_IsLoaded = false;

	private IVmModule localVariablModule = null;

	private bool isLazyVarModule = true;

	private IVmModule procedureCommunicaitonModule = null;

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

	uint IVmModuleSet.UnReadyModuleID
	{
		get
		{
			string unReadyModuleName = ((IVmModuleSet)this).UnReadyModuleName;
			if (!string.IsNullOrEmpty(unReadyModuleName))
			{
				return Modules.FirstOrDefault((VmModule p) => p.Name == unReadyModuleName)?.ID ?? 0;
			}
			return 0u;
		}
	}

	string IVmModuleSet.UnReadyModuleName => UnReadyModuleNames?.FirstOrDefault();

	public VmModuleCollection<VmModule> Modules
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
					Ioc.Get<IUnRedoService>()?.SetIsLaziLoading(isLaziLoading: true);
					LoadModules();
				}
				LoadConnections(_Modules);
				foreach (VmModule module in _Modules)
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

	IList IChildren.Children => Modules;

	IList IVmModuleSet.CommentSource => OriginCommentSource;

	public VMCommentCollection<VMCommentInfo> OriginCommentSource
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
	public IVarModule LocalVariable => ((IVmModuleSet)this).LocalVariablModule as IVarModule;

	/// <summary>
	/// 局部变量模块
	/// </summary>
	IVmModule IVmModuleSet.LocalVariablModule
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
			procedureCommunicaitonModule = (IVmModule)value;
		}
	}

	public VmModuleSet()
	{
	}

	public VmModuleSet(object param, string typeName)
		: base(param, typeName)
	{
	}

	protected VmModuleSet(ImvsSdkDefine.IMVS_MODULE_INFO module)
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
			_unReadyModuleNames = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetString(array).Split(';').Except(new string[1] { "" })
				.ToList();
		}
	}

	internal void ReFlashReadyInfoOfName(VmModule node, string oldName)
	{
		initUnReadyModuleNames();
		if ((!node.IsReady) ?? false)
		{
			int num = -1;
			if ((num = UnReadyModuleNames.IndexOf(oldName)) >= 0)
			{
				UnReadyModuleNames[num] = node.Name;
				UserData["UnReadyModuleNames"] = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetBytesPadZero(string.Join(";", UnReadyModuleNames));
				OnPropertyChanged("UnReadyModuleName");
			}
		}
	}

	internal void ReFlashReadyState(VmModule node)
	{
		RecordToUnReady(node);
	}

	internal void ReFlashLoadFailed()
	{
		initLoadState = false;
		OnPropertyChanged("IsLoadFailed");
	}

	private void RecordToUnReady(VmModule node)
	{
		initUnReadyModuleNames();
		bool? isReady = node.IsReady;
		if (!isReady.HasValue || isReady == true || node.IsOnDispose || node.IsForbidden)
		{
			if (UnReadyModuleNames.Contains(node.Name))
			{
				UnReadyModuleNames.Remove(node.Name);
				UserData["UnReadyModuleNames"] = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetBytesPadZero(string.Join(";", UnReadyModuleNames));
				OnPropertyChanged("UnReadyModuleName");
			}
		}
		else if (!UnReadyModuleNames.Contains(node.Name))
		{
			UnReadyModuleNames.Add(node.Name);
			UserData["UnReadyModuleNames"] = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetBytesPadZero(string.Join(";", UnReadyModuleNames));
			OnPropertyChanged("UnReadyModuleName");
		}
		if (Enumerable.Count(Modules, (VmModule p) => !p.IsOnDispose) == 0)
		{
			IsReady = null;
			return;
		}
		IsReady = !Modules.Any((VmModule p) => !p.IsOnDispose && !p.IsForbidden && p.IsReady == false);
	}

	internal void ResetLazyBuilder()
	{
		_Modules = new VmModuleCollection<VmModule>();
		modules_IsLoaded = false;
		OnPropertyChanged("Modules");
		OnPropertyChanged("Children");
		isLazyVarModule = false;
	}

	void IVmModuleSet.AddCommentSource(object source)
	{
		if (source is VMCommentInfo vMCommentInfo)
		{
			vMCommentInfo.Name = GenerateKeyName();
			OriginCommentSource.Add(vMCommentInfo);
			UserData[vMCommentInfo.Name] = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetBytesPadZero($"{vMCommentInfo.OriginPoint.X},{vMCommentInfo.OriginPoint.Y}#CommentData#{vMCommentInfo.Width}#CommentData#{vMCommentInfo.Height}#CommentData#{vMCommentInfo.Text}#CommentData#{vMCommentInfo.ZIndex}");
		}
	}

	void IVmModuleSet.UpdateCommentSource(object source)
	{
		VMCommentInfo info;
		if ((info = source as VMCommentInfo) != null)
		{
			VMCommentInfo vMCommentInfo = OriginCommentSource.FirstOrDefault((VMCommentInfo x) => x.Name == info.Name);
			vMCommentInfo.OriginPoint = info.OriginPoint;
			vMCommentInfo.Text = info.Text;
			vMCommentInfo.Width = info.Width;
			vMCommentInfo.Height = info.Height;
			vMCommentInfo.ZIndex = info.ZIndex;
			UserData[info.Name] = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetBytesPadZero($"{info.OriginPoint.X},{info.OriginPoint.Y}#CommentData#{info.Width}#CommentData#{info.Height}#CommentData#{info.Text}#CommentData#{info.ZIndex}");
		}
	}

	void IVmModuleSet.DeleteCommentSource(string name = null)
	{
		if (name == null)
		{
			foreach (VMCommentInfo item2 in OriginCommentSource)
			{
				UserData[item2.Name] = null;
			}
			OriginCommentSource = new VMCommentCollection<VMCommentInfo>();
		}
		else
		{
			VMCommentInfo item = OriginCommentSource.FirstOrDefault((VMCommentInfo x) => x.Name == name);
			OriginCommentSource.Remove(item);
			UserData[name] = null;
		}
	}

	private string GenerateKeyName()
	{
		int num = 0;
		if (_originCommentSource.Count > 0)
		{
			num = _originCommentSource.Select((VMCommentInfo x) => int.Parse(x.Name.Replace("DynamicComment_Items", ""))).Max();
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
		VMCommentCollection<VMCommentInfo> vMCommentCollection = new VMCommentCollection<VMCommentInfo>();
		for (int i = 0; i < iMVS_UIPARAM_INFO.nValNum; i++)
		{
			ImvsSdkDefine.IMVS_UIPARAM_VALUE iMVS_UIPARAM_VALUE = iMVS_UIPARAM_INFO.astParamVal[i];
			VMCommentInfo vMCommentInfo = new VMCommentInfo();
			vMCommentInfo.Name = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_UIPARAM_VALUE.strParamName);
			string[] array = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_UIPARAM_VALUE.pParamData).Split(new string[1] { "#CommentData#" }, StringSplitOptions.None);
			if (array.Length == 5)
			{
				string[] array2 = array[0].Split(',');
				vMCommentInfo.OriginPoint = new Point(double.Parse(array2[0]), double.Parse(array2[1]));
				vMCommentInfo.Width = double.Parse(array[1]);
				vMCommentInfo.Height = double.Parse(array[2]);
				vMCommentInfo.Text = array[3];
				vMCommentInfo.ZIndex = int.Parse(array[4]);
				vMCommentCollection.Add(vMCommentInfo);
			}
		}
		OriginCommentSource = vMCommentCollection;
	}

	private void SaveCommentData(VMCommentInfo info)
	{
		string str = $"{info.OriginPoint.X},{info.OriginPoint.Y}#CommentData#{info.Width}#CommentData#{info.Height}#CommentData#{info.Text}";
		UserData[info.Name] = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetBytesPadZero(str);
	}

	public void DeleteInnerModules()
	{
		foreach (VmModule module in Modules)
		{
			VmSolution.Instance.AllModules.TryRemove(module.ID, out var _);
			if (module is VmModuleSet vmModuleSet)
			{
				vmModuleSet.DeleteInnerModules();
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
			VmModuleCollection<VmModule> vmModuleCollection = new VmModuleCollection<VmModule>();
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
					VmModule vmModule = (flag ? _preGenerateModules[proInfo.nNodeID] : CreatModuleByInfo(proInfo));
					if (!flag)
					{
						vmModule.PreAddModuleTo(this);
					}
					vmModuleCollection.Add(vmModule);
				}
				catch (Exception ex)
				{
					string text = proInfo.nNodeID + " " + SunEyeVision.SourceCommon.UtilSpace.StringUtil.UTF8GetString(proInfo.strDisplayName) + ", " + ex.Message;
					text = text + "\r\n" + ex.StackTrace;
					LogHelper.Error("Create module error: " + text);
				}
			}
			if (_preGenerateModules.Count > 0)
			{
				_preGenerateModules = new Dictionary<uint, VmModule>();
			}
			if (!VmSolution.IsLoading && vmModuleCollection.Count > 0)
			{
				ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST? iMVS_REPORT_MODULE_STATUS_INFO_LIST = ServerSDKManager.serverSDKManager.mProcessManager.QueryModuleRunningState(vmModuleCollection.Select((VmModule p) => p.ID).ToArray());
				ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST? iMVS_REPORT_MODULE_STATUS_INFO_LIST2 = iMVS_REPORT_MODULE_STATUS_INFO_LIST;
				ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST valueOrDefault2 = iMVS_REPORT_MODULE_STATUS_INFO_LIST2.GetValueOrDefault();
				if (iMVS_REPORT_MODULE_STATUS_INFO_LIST2.HasValue)
				{
					ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO[] pstModuleStatuInfo = valueOrDefault2.pstModuleStatuInfo;
					for (int num = 0; num < valueOrDefault2.nNum; num++)
					{
						ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO moduleState = pstModuleStatuInfo[num];
						vmModuleCollection[num].SetModuleState(moduleState);
					}
				}
			}
			Modules = vmModuleCollection;
		}
		catch (VmException ex2)
		{
			string text2 = AppLocalizationService.GetLang("errCode:") + $"{ex2.errorCode:X}" + "\r\n";
			text2 = text2 + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex2.errorCode);
			LogHelper.Error("GetFirstLayerModuleTree error: " + text2);
		}
	}

	protected void LoadConnections(VmModuleCollection<VmModule> modules)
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
		foreach (VmModule module in modules)
		{
			astModuleId.anModuleId[num++] = module.ID;
		}
		try
		{
			ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST iMVS_UIPARAM_INFO_LIST = ServerSDKManager.serverSDKManager.mModuleManager.FuzzyQueryUIParamValue(astModuleId, "SourceIndex", bIsFuzzyQuery: true);
			for (int i = 0; i < iMVS_UIPARAM_INFO_LIST.nNum; i++)
			{
				ImvsSdkDefine.IMVS_UIPARAM_INFO paramInfo = iMVS_UIPARAM_INFO_LIST.astUiParamInfo[i];
				VmModule vmModule = modules.FirstOrDefault((VmModule p) => p.ID == paramInfo.nObjectId);
				if (vmModule != null)
				{
					ImvsSdkDefine.IMVS_UIPARAM_VALUE[] astParamVal = paramInfo.astParamVal;
					for (int num2 = 0; num2 < paramInfo.nValNum; num2++)
					{
						ImvsSdkDefine.IMVS_UIPARAM_VALUE iMVS_UIPARAM_VALUE = astParamVal[num2];
						IndexData indexData = new IndexData
						{
							bIsLoad = true
						};
						indexData.strParamKey = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_UIPARAM_VALUE.strParamName);
						indexData.pParamValue = iMVS_UIPARAM_VALUE.pParamData;
						vmModule.SourceIndexList.Add(indexData);
					}
				}
			}
			ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST iMVS_UIPARAM_INFO_LIST2 = ServerSDKManager.serverSDKManager.mModuleManager.FuzzyQueryUIParamValue(astModuleId, "TargetIndex", bIsFuzzyQuery: true);
			for (int num3 = 0; num3 < iMVS_UIPARAM_INFO_LIST2.nNum; num3++)
			{
				ImvsSdkDefine.IMVS_UIPARAM_INFO paramInfo2 = iMVS_UIPARAM_INFO_LIST2.astUiParamInfo[num3];
				VmModule vmModule2 = modules.FirstOrDefault((VmModule p) => p.ID == paramInfo2.nObjectId);
				if (vmModule2 != null)
				{
					ImvsSdkDefine.IMVS_UIPARAM_VALUE[] astParamVal2 = paramInfo2.astParamVal;
					for (int num4 = 0; num4 < paramInfo2.nValNum; num4++)
					{
						ImvsSdkDefine.IMVS_UIPARAM_VALUE iMVS_UIPARAM_VALUE2 = astParamVal2[num4];
						IndexData indexData2 = new IndexData
						{
							bIsLoad = true
						};
						indexData2.strParamKey = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_UIPARAM_VALUE2.strParamName);
						indexData2.pParamValue = iMVS_UIPARAM_VALUE2.pParamData;
						vmModule2.TargetIndexList.Add(indexData2);
					}
				}
			}
			ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST iMVS_UIPARAM_INFO_LIST3 = ServerSDKManager.serverSDKManager.mModuleManager.FuzzyQueryUIParamValue(astModuleId, "Position", bIsFuzzyQuery: false);
			for (int num5 = 0; num5 < iMVS_UIPARAM_INFO_LIST3.nNum; num5++)
			{
				ImvsSdkDefine.IMVS_UIPARAM_INFO paramInfo3 = iMVS_UIPARAM_INFO_LIST3.astUiParamInfo[num5];
				VmModule vmModule3 = modules.FirstOrDefault((VmModule p) => p.ID == paramInfo3.nObjectId);
				ImvsSdkDefine.IMVS_UIPARAM_VALUE[] astParamVal3 = paramInfo3.astParamVal;
				if (vmModule3 != null && paramInfo3.nValNum > 0)
				{
					ImvsSdkDefine.IMVS_UIPARAM_VALUE iMVS_UIPARAM_VALUE3 = astParamVal3[0];
					vmModule3.Position = ExternalCallHelper.BytesToStruct<Point>(iMVS_UIPARAM_VALUE3.pParamData, 0, iMVS_UIPARAM_VALUE3.pParamData.Length);
				}
			}
			ImvsSdkDefine.IMVS_MODULE_ID_LIST stModuleId = new ImvsSdkDefine.IMVS_MODULE_ID_LIST
			{
				anModuleId = new uint[2064],
				nReserved = new uint[4]
			};
			int num6 = 0;
			foreach (VmModule item in modules.Where((VmModule p) => !(p is IVmProcedure)))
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
				VmModule vmModule4 = modules.FirstOrDefault((VmModule p) => p.ID == stateInfo.nModuleId);
				if (vmModule4 != null)
				{
					vmModule4.isForbidden = stateInfo.nEnable == 0;
					vmModule4.bInitForbidden = false;
				}
			}
			LogHelper.Info("加载方案后失败状态 ---VmModuleSet---begin");
			if (!VmSolution.IsLoading && VmSolution._failReflashFlag)
			{
				lock (VmSolution._failFlagObject)
				{
					ImvsSdkDefine.IMVS_MODULE_STATE_LIST value2 = ServerSDKManager.serverSDKManager.mModuleManager.GetMultiObjectLoadState(stModuleId).Value;
					for (int num8 = 0; num8 < value2.nNum; num8++)
					{
						ImvsSdkDefine.IMVS_MODULE_STATE_INFO stateInfo2 = value2.astModuState[num8];
						VmModule vmModule5 = modules.FirstOrDefault((VmModule p) => p.ID == stateInfo2.nModuleId);
						if (vmModule5 != null)
						{
							switch (stateInfo2.nEnable)
							{
							case 1u:
								vmModule5.isLoadFailed = false;
								break;
							case 0u:
								vmModule5.isLoadFailed = true;
								break;
							case 2u:
								vmModule5.isLoadFailed = null;
								break;
							}
							vmModule5.initLoadState = true;
						}
					}
				}
			}
			LogHelper.Info("加载方案后失败状态 ---VmModuleSet---end");
		}
		catch (VmException ex)
		{
			string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
			text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
			LogHelper.Error("LoadConnections error:" + text);
		}
	}

	protected static VmModule CreatModuleByInfo(ImvsSdkDefine.IMVS_PROCESS_INFO proInfo)
	{
		// 流程模块就是 VmProcedure：原厂经字符串工厂（"ProcedureModule"）查表得到该类型，
		// 改名后类型表不再有原厂键，必须直接按类型构造，否则拿到基类 VmModule、流程不会初始化。
		var procedure = new VmProcedure(proInfo)
		{
			StrModuleName = "ProcedureModule"
		};
		return procedure;
	}

	internal static VmModule CreatModuleByInfo(ImvsSdkDefine.IMVS_MODULE_INFO proInfo)
	{
		string text = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetString(proInfo.strModuleName);
		VmModule vmModule = CreateModuleToolRe(text, proInfo);
		vmModule.StrModuleName = text;
		return vmModule;
	}

	internal VmProcedure AddModuleByInfo(ImvsSdkDefine.IMVS_PROCESS_INFO proInfo, object calibData = null)
	{
		List<VmModule> source = Modules.ToList();
		VmModule vmModule = source.FirstOrDefault((VmModule x) => x.Name == SunEyeVision.SourceCommon.UtilSpace.StringUtil.UTF8GetString(proInfo.strProcName) && x.ID == proInfo.nProcID);
		if (vmModule != null)
		{
			return vmModule as VmProcedure;
		}
		Ioc.Get<IUnRedoService>()?.SetIsLaziLoading(isLaziLoading: true);
		VmModule module = CreatModuleByInfo(proInfo);
		if (calibData != null && module is IVmProcedure vmProcedure)
		{
			vmProcedure.CalibrationData = calibData;
			vmProcedure.IsBootMode = true;
			if (calibData is IParent parent)
			{
				parent.Parent = vmProcedure;
			}
		}
		Ioc.Get<IUnRedoService>()?.SetIsLaziLoading(isLaziLoading: false);
		List<VmModule> source2 = Modules.ToList();
		VmModule vmModule2 = source2.FirstOrDefault((VmModule x) => x.Name == module.Name && x.ID == module.ID);
		if (vmModule2 == null)
		{
			Modules.Add(module);
		}
		Ioc.Get<IUnRedoService>()?.SetCopyStatus("true");
		return module as VmProcedure;
	}

	internal VmModule AddModuleByInfo(ImvsSdkDefine.IMVS_MODULE_INFO proInfo)
	{
		VmModule module = CreatModuleByInfo(proInfo);
		List<VmModule> list = Modules.ToList();
		VmModule vmModule = list.FirstOrDefault((VmModule x) => x.Name == module.Name && x.ID == module.ID);
		if (vmModule == null)
		{
			list.Add(module);
		}
		else
		{
			module = vmModule;
		}
		Modules = new VmModuleCollection<VmModule>(list);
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
		if (VmSolution.ModulePathList.Keys.Contains(moduleName))
		{
			assembly = ActivatorWrap.GetAssemblyByFileName(VmSolution.ModulePathList[moduleName] + "\\" + moduleName + "Cs.dll");
			assembly2 = ActivatorWrap.GetAssemblyByFileName(VmSolution.ModulePathList[moduleName] + "\\" + moduleName + "Control.dll");
		}
		if (assembly == null || assembly2 == null)
		{
			if (VmSolution.ModulePathList.Keys.Contains(moduleName))
			{
				dirPath = VmSolution.ModulePathList[moduleName];
			}
			else
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(CurrentPathHelper.Instance.GetCurrentPath() + "\\Module(sp)\\x64");
				DirectoryInfo[] directories = directoryInfo.GetDirectories();
				foreach (DirectoryInfo directoryInfo2 in directories)
				{
					if ((from p in directoryInfo2.GetDirectories()
						select p.Name).Contains(moduleName))
					{
						dirPath = directoryInfo2.FullName + "\\" + moduleName;
						VmSolution.ModulePathList.TryAdd(moduleName, dirPath);
						break;
					}
				}
			}
			if (assembly == null && File.Exists(dirPath + "\\" + moduleName + "Cs.dll"))
			{
				ActivatorWrap.LoadAssembly(dirPath + "\\" + moduleName + "Cs.dll");
				if (assembly == null)
				{
					assembly = ActivatorWrap.GetAssemblyByFileName(VmSolution.ModulePathList[moduleName] + "\\" + moduleName + "Cs.dll");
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

	private static VmModule CreateFaceModule(string moduleName, object proInfo)
	{
		return new VmProxyModule(proInfo, moduleName);
	}

	private static VmModule CreateModuleToolRe(string moduleName, object proInfo)
	{
		Assembly assembly = LoadModuleDLL(moduleName);
		if (assembly == null)
		{
			// 原厂此处经字符串工厂建通用模块；本方直接按类型构造，避免对改名前类型名的依赖。
			return new VmModule(proInfo, moduleName);
		}
		Type type = assembly.GetTypes().FirstOrDefault((Type p) => typeof(VmModule).IsAssignableFrom(p));
		if (type == null)
		{
			// 程序集里没有模块类型（如 GlobalVariableModule 这类伪模块，或本方装配目录与原厂 Module(sp) 结构不同）。
			// 与原厂 assembly==null 的分支同义：按通用模块构造。
			LogHelper.Info($"模块 {moduleName} 的程序集 {assembly.GetName().Name} 中没有 VmModule 派生类型，按通用模块构造。");
			return new VmModule(proInfo, moduleName);
		}
		return ActivatorWrap.CreateInstance(type, new object[1] { proInfo }) as VmModule;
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
	internal void UnSubInnerModule(VmModule preModule)
	{
		Outputs.GetAllLeafIO().ToList().ForEach((VmIO io) =>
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

	public void ImportModule(VmModuleDataInfo moduDataInfo, object dispatcher)
	{
		if (moduDataInfo.strModuTypeName == "IMVSGroup")
		{
			VmSolution.ImportFile(this, moduDataInfo.strPath, null, 1u);
			return;
		}
		(dispatcher as Dispatcher).Invoke(() =>
		{
			ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INFO info = new ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INFO
			{
				nParentNodeID = moduDataInfo.nParentNodeID,
				nModuleID = moduDataInfo.nModuleID,
				strModuDisplayName = SunEyeVision.SourceCommon.UtilSpace.StringUtil.UTF8GetFixLenBytes(moduDataInfo.strModuDisplayName, 256),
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
			Type type = assembly.GetTypes().FirstOrDefault((Type p) => typeof(IVmModule).IsAssignableFrom(p));
			object obj = ActivatorWrap.CreateInstance(type, new object[0]);
			try
			{
				(obj as VmModule).Import(info, this);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				Marshal.FreeHGlobal(info.pData);
			}
			(obj as VmModule).ReFlashReadyState();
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

	protected VmModule GetModuleByProtocol(string moduleInfo)
	{
		if (string.IsNullOrEmpty(moduleInfo))
		{
			return null;
		}
		return Modules.FirstOrDefault((VmModule p) => p != null && p.Name == moduleInfo);
	}

	/// <summary>
	/// 根据模块类型查找当前集合中的目标模块(注：若要查询全局类型模块，请直接使用VmSolution.Instance.Modules查询)
	/// </summary>
	/// <param name="allModules">待填充模块列表</param>
	/// <param name="type">模块类型</param>
	/// <param name="isCurrentLevel">是否本层级查询</param>
	public void GetAllModuleByType(List<VmModule> allModules, string type, bool isCurrentLevel = false)
	{
		if (string.IsNullOrEmpty(type))
		{
			return;
		}
		List<LinkModuleInfo> linkStack = GetLinkStack(type, isCurrentLevel);
		linkStack.ForEach((LinkModuleInfo x) =>
		{
			VmModule vmModule = CreateLinkModuleTrans(x, x.astStackModuleInfo.Count - 1);
			if (vmModule != null)
			{
				allModules.Add(vmModule);
			}
		});
	}

	/// <summary>
	/// 根据ID全方案搜索目标模块
	/// </summary>
	/// <param name="id">传入id</param>
	/// <returns>目标模块</returns>
	public VmModule GetModuleByID(uint id)
	{
		VmModule vmModule = VmSolution.Instance.Modules.FirstOrDefault((VmModule x) => x.ID == id);
		if (vmModule != null)
		{
			return vmModule;
		}
		vmModule = VmSolution.Instance.AllModules.Values?.FirstOrDefault((VmModule x) => x.ID == id);
		if (vmModule != null)
		{
			return vmModule;
		}
		LinkModuleInfo targetModuleInfo = GetLinkStack(id);
		if (targetModuleInfo.astStackModuleInfo == null || Enumerable.Count(targetModuleInfo.astStackModuleInfo) == 0)
		{
			return null;
		}
		VmModule vmModule2 = VmSolution.Instance.Modules.FirstOrDefault((VmModule x) => x.ID == targetModuleInfo.RootID);
		if (vmModule2 == null && VmSolution.VirtualPro != null && targetModuleInfo.RootID == VmSolution.VirtualPro.ID)
		{
			vmModule2 = VmSolution.VirtualPro;
			return ((vmModule2 as VmModuleSet).Modules.FirstOrDefault((VmModule x) => x.ID == targetModuleInfo.ParentID) is VmModuleSet vmModuleSet) ? vmModuleSet.CreateLinkModule(targetModuleInfo, targetModuleInfo.astStackModuleInfo.Count - 1) : null;
		}
		return (vmModule2 as VmModuleSet).CreateLinkModule(targetModuleInfo, targetModuleInfo.astStackModuleInfo.Count - 1);
	}

	public void GetAllModuleByIDs(List<VmModule> allModules, int[] ids)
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
			VmModule vmModule = CreateLinkModuleTrans(x, x.astStackModuleInfo.Count - 1);
			if (vmModule != null)
			{
				allModules.Add(vmModule);
			}
		});
	}

	protected virtual VmModule CreateLinkModuleTrans(LinkModuleInfo moduleInfo, int index)
	{
		return CreateLinkModule(moduleInfo, index);
	}

	internal VmModule CreateLinkModule(LinkModuleInfo moduleInfo, int index)
	{
		ImvsSdkDefine.IMVS_MODULE_INFO proInfo = moduleInfo.astStackModuleInfo[index];
		VmSolution.Instance.AllModules.TryGetValue(proInfo.nNodeID, out var value);
		if (value == null)
		{
			lock (syncObject)
			{
				VmSolution.Instance.AllModules.TryGetValue(proInfo.nNodeID, out value);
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
		return (value as VmModuleSet).CreateLinkModule(moduleInfo, index - 1);
	}

	protected virtual List<LinkModuleInfo> GetLinkStack(string type, bool isCurrentLevel)
	{
		List<LinkModuleInfo> returnInfos = new List<LinkModuleInfo>();
		List<LinkModuleInfo> linkStackInner = GetLinkStackInner(type, ID, (this is VmProcedure) ? 1u : 20u, isCurrentLevel);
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
		if (VmSolution.VirtualPro != null)
		{
			VmModuleCollection<VmModule> modules = VmSolution.VirtualPro.Modules;
			if (modules != null && modules.Count > 0)
			{
				foreach (VmModule item in VmSolution.VirtualPro.Modules)
				{
					List<LinkModuleInfo> allLinkStackInner2 = GetAllLinkStackInner(item.ID, 20u);
					allLinkStackInner2.ForEach((LinkModuleInfo x) =>
					{
						x.ParentID = item.ID;
						x.RootID = VmSolution.VirtualPro.ID;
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
					string text = SunEyeVision.SourceCommon.UtilSpace.StringUtil.UTF8GetString(node.strModuleName);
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
		if (VmSolution.VirtualPro != null)
		{
			VmModuleCollection<VmModule> modules = VmSolution.VirtualPro.Modules;
			if (modules != null && modules.Count > 0)
			{
				foreach (VmModule module in VmSolution.VirtualPro.Modules)
				{
					if (GetLinkStackInner(ref result, id, module.ID, 20u))
					{
						result.ParentID = module.ID;
						result.RootID = VmSolution.VirtualPro.ID;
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
					string text = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetString(item.strModuleName);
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
	public void GetAllModule(List<VmModule> allModules)
	{
		foreach (VmModule module in Modules)
		{
			if (module is VmModuleSet)
			{
				allModules.Add(module);
				(module as VmModuleSet).GetAllModule(allModules);
			}
			else
			{
				allModules.Add(module);
			}
		}
		if (this is VmSolution && VmSolution.VirtualPro?.Modules != null)
		{
			VmSolution.VirtualPro?.GetAllModule(allModules);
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
		if (VmSolution.Instance.AllModules.ContainsKey((uint)ModuleId))
		{
			VmModule vmModule = VmSolution.Instance.AllModules[(uint)ModuleId];
			if (vmModule.GetIO(ioName) == null)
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
			string item = SunEyeVision.SourceCommon.UtilSpace.StringUtil.UTF8GetString(iMVS_MODULE_INFO.strDisplayName);
			string item2 = SunEyeVision.SourceCommon.UtilSpace.StringUtil.UTF8GetString(AllList[iMVS_MODULE_INFO.nProcessID].strModuleName);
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
				string text = SunEyeVision.SourceCommon.UtilSpace.StringUtil.UTF8GetString(value.strModuleName);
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
				object obj = VmSolution.Instance[sub];
				if (obj == null)
				{
					continue;
				}
				if (obj is IMVSGroup iMVSGroup)
				{
					VmModuleDataInfo vmModuleDataInfo = (VmModuleDataInfo)iMVSGroup.Export();
					IVMGroup iVMGroup = VmSolution.LoadGroup(this, vmModuleDataInfo.strPath, null, isFromCopy: true);
					try
					{
						if (File.Exists(vmModuleDataInfo.strPath))
						{
							File.Delete(vmModuleDataInfo.strPath);
						}
					}
					catch
					{
					}
					if (iVMGroup == null)
					{
						throw new Exception(AppLocalizationService.GetLang("Lang_CopyFailed"));
					}
					dictionary[obj] = iVMGroup;
					string displayName = "复制所有模块参数:" + iMVSGroup.FullName + ", " + iVMGroup.FullName;
					Ioc.Get<IUnRedoService>()?.Register(new CopyModuleParamOperation(AllParamData_Redo, AllParamData_Undo, new AllModuleParamData
					{
						SourceModuleID = iMVSGroup.ID,
						TargetMoudleID = iVMGroup.ID
					}), displayName);
					ServerSDKManager.serverSDKManager.mModuleManager.CopyModuleParam(iMVSGroup.ID, iVMGroup.ID);
					((IVmModuleSet)iVMGroup).IsForbidden = ((IVmModuleSet)iMVSGroup).IsForbidden;
					(iVMGroup as VmModule).InitDynamicIO();
					continue;
				}
				if (obj is VmIO vmIO)
				{
					VmModule vmModule = (vmIO.Parent as VmModuleSet)?.GetModuleByProtocol(vmIO.Name.Replace("%", ""));
					obj = ((vmModule == null) ? obj : vmModule);
				}
				object obj3 = null;
				try
				{
					object[] args = ((!(obj is ISubjectModel)) ? new object[1] { this } : new object[2]
					{
						this,
						(obj as VmModule).StrModuleName
					});
					obj3 = ActivatorWrap.CreateInstance(obj.GetType(), args);
				}
				catch (VmException ex)
				{
					if (ex.errorCode == -536870143)
					{
						foreach (object value in dictionary.Values)
						{
							if (value != null)
							{
								(value as VmModule).ModulePaste(dictionary);
							}
						}
					}
					throw ex;
				}
				dictionary[obj] = obj3;
				for (int num = (obj3 as VmModule).Outputs.OfType<DynamicVmIO>().ToList().Count; num >= 1; num--)
				{
					DynamicVmIO item = (obj3 as VmModule).Outputs.OfType<DynamicVmIO>().ToList()[num - 1];
					(obj3 as VmModule).Outputs.Remove(item);
				}
				string displayName2 = "复制所有模块参数:" + (obj as VmModule).FullName + ", " + (obj as VmModule).FullName;
				Ioc.Get<IUnRedoService>()?.Register(new CopyModuleParamOperation(AllParamData_Redo, AllParamData_Undo, new AllModuleParamData
				{
					SourceModuleID = (obj as VmModule).ID,
					TargetMoudleID = (obj3 as VmModule).ID
				}), displayName2);
				ServerSDKManager.serverSDKManager.mModuleManager.CopyModuleParam((obj as VmModule).ID, (obj3 as VmModule).ID);
				(obj3 as VmModule).IsForbidden = (obj as VmModule).IsForbidden;
				if (!(obj3 is IMVSGroup))
				{
					(obj3 as VmModule).RegisterInputIOToIoc();
					(obj3 as VmModule).RegisterOutputIOToIoc();
				}
				(obj3 as VmModule).InitDynamicIO();
			}
			foreach (object value2 in dictionary.Values)
			{
				if (value2 != null)
				{
					(value2 as VmModule).ModulePaste(dictionary);
				}
			}
			foreach (object value3 in dictionary.Values)
			{
				if (value3 != null)
				{
					(value3 as VmModule).ModulePasteFinish(dictionary);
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
		(from p in VmSolution.Instance.AllModules.Values.ToList()
			where p.Parent == this
			select p).ToList().ForEach((VmModule p) =>
		{
			p.IsRunning = isRuning;
		});
	}

	/// <summary>
	/// 设置全局模块运行状态
	/// </summary>
	internal void SetGlobalRunState(bool isRuning)
	{
		(from p in VmSolution.Instance.AllModules.Values.ToList()
			where p.IsGlobalModu && p.Parent == VmSolution.Instance
			select p).ToList().ForEach((VmModule p) =>
		{
			p.IsRunning = isRuning;
		});
	}

	List<string> IVmModuleSet.GetAllDynamicParam()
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
				string item = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_MODULE_PARAM.strParamName);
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
				return (((IVmModuleSet)this).LocalVariablModule as VmModule)?[sub.Remove(0, "[UserVar]".Length + 1)];
			}
			return ((IVmModuleSet)this).LocalVariablModule;
		}
		return base.GetSelfExternNode(sub);
	}

	IVmModule IVmModuleSet.AddLocalVariableModule()
	{
		if (((IVmModuleSet)this).LocalVariablModule != null)
		{
			return localVariablModule;
		}
		localVariablModule = AddOrGetLocalVariableModule(isAdd: true);
		(localVariablModule as VmModule).isSetCallBack = 1;
		return localVariablModule;
	}

	/// <summary>
	/// 获取局部变量模块
	/// </summary>
	/// <returns></returns>
	internal IVmModule AddOrGetLocalVariableModule(bool isAdd = false)
	{
		ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO pstRelateModuleInfo = new ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO
		{
			nContainerModuleId = ID
		};
		if (this is IVmProcedure)
		{
			pstRelateModuleInfo.nContainerModuleType = 1;
		}
		else if (this is IVMGroup)
		{
			pstRelateModuleInfo.nContainerModuleType = 20;
		}
		pstRelateModuleInfo.nRelateModuleType = 25;
		pstRelateModuleInfo.strRelateModuleDefaultName = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes("LocalVariableModule", 256);
		pstRelateModuleInfo.strRelateModuleName = new byte[256];
		int num = 0;
		num = ((!isAdd) ? ServerSDKManager.serverSDKManager.mProcessManager.GetContainerRelateModule(ref pstRelateModuleInfo) : ServerSDKManager.serverSDKManager.mProcessManager.AddContainerRelateModule(ref pstRelateModuleInfo));
		switch (num)
		{
		case -536870142:
			return null;
		default:
			throw new VmException(num);
		case 0:
		{
			// 关联模块名可能未被服务端回填（本方内核只存 id）；按默认名兜底解析，避免空字节数组崩溃。
			string relateName = pstRelateModuleInfo.strRelateModuleName == null
				? "LocalVariableModule"
				: SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetString(pstRelateModuleInfo.strRelateModuleName);
			VmModule vmModule = CreateModuleToolRe("GlobalVariableModule", new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				nNodeID = (uint)pstRelateModuleInfo.nRelateModuleId,
				strModuleName = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes("LocalVariableModule", 64),
				strDisplayName = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(AppLocalizationService.GetLang(relateName), 256),
				nModuleType = 25u
			});
			vmModule.Parent = this;
			if (this is IVmProcedure)
			{
				vmModule.StrModuleName = "ProcessLocalVariableModule";
				vmModule.Name = AppLocalizationService.GetLang("ProcessLocalVariableModule");
			}
			else if (this is IVMGroup)
			{
				vmModule.StrModuleName = "GroupLocalVariableModule";
				vmModule.Name = AppLocalizationService.GetLang("GroupLocalVariableModule");
			}
			return vmModule;
		}
		}
	}

	/// <summary>
	/// 获取流程通信模块
	/// </summary>
	/// <returns></returns>
	internal IVmModule AddOrGetProcedureCommunicaitonModule()
	{
		ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO pstRelateModuleInfo = new ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO
		{
			nContainerModuleId = ID
		};
		if (this is IVmProcedure)
		{
			pstRelateModuleInfo.nContainerModuleType = 1;
		}
		pstRelateModuleInfo.nRelateModuleType = 26;
		string lang = AppLocalizationService.GetLang("ProcedureComm");
		pstRelateModuleInfo.strRelateModuleDefaultName = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(lang, 256);
		pstRelateModuleInfo.strRelateModuleName = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes("ProcedureComm", 256);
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
			throw new VmException(num);
		case 0:
		{
			ImvsSdkDefine.IMVS_MODULE_INFO iMVS_MODULE_INFO = new ImvsSdkDefine.IMVS_MODULE_INFO
			{
				nNodeID = (uint)pstRelateModuleInfo.nRelateModuleId,
				strModuleName = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes("ProcedureComm", 64),
				strDisplayName = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(lang, 64)
			};
			VmModule vmModule = CreateModuleToolRe(SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_MODULE_INFO.strModuleName), iMVS_MODULE_INFO);
			if (vmModule != null)
			{
				vmModule.StrModuleName = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetString(iMVS_MODULE_INFO.strModuleName);
				vmModule.Parent = this;
			}
			return vmModule;
		}
		}
	}
}
