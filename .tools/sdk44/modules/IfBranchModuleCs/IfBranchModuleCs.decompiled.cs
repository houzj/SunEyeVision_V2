using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Apps.Localization;
using VM.Controls;
using VM.Core;
using VM.PlatformSDKCS;
using VMControls.BaseInterface;
using VMControls.Interface;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: AssemblyTitle("IfBranchModuleCs")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("")]
[assembly: AssemblyProduct("IfBranchModuleCs")]
[assembly: AssemblyCopyright("Copyright ©  2021")]
[assembly: AssemblyTrademark("")]
[assembly: ComVisible(false)]
[assembly: Guid("d29c6533-3c58-48f7-8a8b-5a76ad219f20")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: TargetFramework(".NETFramework,Version=v4.6.1", FrameworkDisplayName = ".NET Framework 4.6.1")]
[assembly: AssemblyVersion("1.0.0.0")]
namespace IfBranchModuleCs;

/// \addtogroup 条件分支
/// @{
/// <summary>
/// @~chinese 条件分支工具 @~english Condition-Branch Tool
/// </summary>
public class IfBranchModuleTool : VmModule
{
	/// @endcond
	private CModuleResultBase _result;

	private string NewParamValue = "";

	/// <summary>
	/// @~chinese 模块结果对象 @~english Module Result Object
	/// </summary>
	public IfBranchResult ModuResult
	{
		get
		{
			_result = new IfBranchResult();
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(ID);
			if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX stModuleResult = iMVS_MODULE_RESULT_INFO_LIST_EX.Value;
				ServerSDKManager.serverSDKManager.mModuleResultManager.SetModuleResult(ref stModuleResult, ref _result, ModuResultMemType);
			}
			return (IfBranchResult)_result;
		}
	}

	/// <summary>
	/// @~chinese 模块参数对象 @~english Module Param Object
	/// </summary>
	public IfBranchParam ModuParams { get; set; }

	/// @cond
	public override bool IsDynamicModu => true;

	public override bool IsContainsModel => true;

	protected override bool IsGression => true;

	/// @cond
	public IfBranchModuleTool()
	{
		ModuParams = new IfBranchParam(ID);
	}

	public IfBranchModuleTool(object param)
		: base(param, "IfBranchModule")
	{
		ModuParams = new IfBranchParam(ID);
	}

	public IfBranchModuleTool(ISubjectModel proxyModule)
		: base(proxyModule)
	{
		ModuParams = new IfBranchParam(ID);
	}

	/// <summary>
	/// @~chinese 模块自执行 @~english Module Self Run
	/// </summary>
	public new void Run()
	{
		ServerSDKManager.serverSDKManager.mModuleManager.SyncSelfRun(ID);
	}

	public override byte[] GetModel()
	{
		byte[] result = null;
		try
		{
			result = ((IUserBytesData)Params)["IfBranchText"];
		}
		catch
		{
		}
		return result;
	}

	public override void ImportModel(object model)
	{
		try
		{
			if (model is byte[] value)
			{
				((IUserBytesData)Params)["IfBranchText"] = value;
			}
		}
		catch
		{
		}
	}

	protected override void ModuleOperate(object objPram)
	{
		Params["NextModuleListChange"] = "";
	}

	protected override void PasteFinish(VmModule oldMode, object moduMap)
	{
		base.PasteFinish(oldMode, moduMap);
		if (!string.IsNullOrEmpty(NewParamValue))
		{
			object value = (moduMap as Dictionary<object, object>).Where((KeyValuePair<object, object> p) => p.Key == oldMode).FirstOrDefault().Value;
			if (value != null && value is VmModule vmModule)
			{
				((IUserStringData)vmModule.Params)["NewIdList"] = NewParamValue;
			}
		}
		NewParamValue = "";
	}

	protected override void Paste(VmModule oldMode, object moduMap)
	{
		base.Paste(oldMode, moduMap);
		ModuleOperate(null);
		string text = ((IUserStringData)oldMode.Params)["IfBranchText"];
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split(';');
		string text2 = "";
		Dictionary<object, object> source = moduMap as Dictionary<object, object>;
		string id;
		for (int i = 0; i < array.Length - 1; i++)
		{
			string[] array2 = array[i].Split(':');
			id = array2[4];
			object value = source.Where((KeyValuePair<object, object> p) => (p.Key as VmModule).ID.ToString() == id).FirstOrDefault().Value;
			if (value != null)
			{
				string text3 = (value as VmModule).ID.ToString();
				text2 = text2 + text3 + ";";
			}
			else
			{
				text2 += "-1 ;";
			}
		}
		if (!string.IsNullOrEmpty(text2))
		{
			object value2 = source.Where((KeyValuePair<object, object> p) => p.Key == oldMode).FirstOrDefault().Value;
			if (value2 != null && value2 is VmModule vmModule)
			{
				((IUserStringData)vmModule.Params)["NewIdList"] = text2;
				NewParamValue = text2;
			}
		}
	}

	protected override bool SpModuleCheck(object objParam)
	{
		base.SpModuleCheck(objParam);
		bool flag = objParam != null && (bool)objParam;
		if (((IVmModule)(IsParastic ? HostModule : this)).NextModules.Count >= 32)
		{
			string strMsg = AppLocalizationService.GetLang("分支类") + " " + AppLocalizationService.GetLang("Lang_Connect") + AppLocalizationService.GetLang("超限") + " :" + $"{32}";
			if (flag)
			{
				HikMessageBox.Show(strMsg);
			}
			return false;
		}
		return true;
	}
}
/// \addtogroup 条件分支
/// @{
/// <summary>
/// @~chinese 条件分支参数 @~english Condition-Branch Param
/// </summary>
public class IfBranchParam : CModuleParamBase
{
	/// @endcond
	/// <summary>
	/// @~chinese 条件判断 @~english Branch State
	/// </summary>
	public enum BranchStateEnum
	{
		/// <summary>
		/// @~chinese OK @~english OK
		/// </summary>
		BranchState_OK = 1,
		/// <summary>
		/// @~chinese NG @~english NG
		/// </summary>
		BranchState_NG
	}

	/// @cond
	private string MIN_NAME = "_Min";

	private string MAX_NAME = "_Max";

	private string STATE_NAME = "_State";

	private int INT_MIN_VALUE = -999999999;

	private int INT_MAX_VALUE = 999999999;

	private double FLOAT_MIN_VALUE = -100000.0;

	private double FLOAT_MAX_VALUE = 100000.0;

	/// @cond
	/// <summary>
	/// @~chinese 构造函数 @~english Constructor
	/// </summary>
	public IfBranchParam(uint moduleID)
		: base(moduleID)
	{
	}

	/// <summary>
	/// 获取整型条件项的最小值
	/// </summary>
	/// <param name="strName">条件项名称</param>
	/// <returns>条件项最小值</returns>
	public int GetIntMinValue(string strName)
	{
		if (string.IsNullOrEmpty(strName))
		{
			throw new VmException(-536870902);
		}
		string text = strName;
		text += MIN_NAME;
		return new ParamItem(this, text, INT_MAX_VALUE, INT_MIN_VALUE).GetIntValue();
	}

	/// <summary>
	/// 设置整型条件项的最小值
	/// </summary>
	/// <param name="strName"> 条件项名称 </param>
	/// <param name="nMin"> 条件项值 </param>
	public void SetIntMinValue(string strName, int nMin)
	{
		if (string.IsNullOrEmpty(strName))
		{
			throw new VmException(-536870902);
		}
		string text = strName;
		text += MIN_NAME;
		new ParamItem(this, text, INT_MAX_VALUE, INT_MIN_VALUE).SetIntValue(nMin);
	}

	/// <summary>
	/// 获取浮点条件项的最小值
	/// </summary>
	/// <param name="strName"> 条件项名称 </param>
	/// <returns> 条件项最小值 </returns>
	public double GetFloatMinValue(string strName)
	{
		if (string.IsNullOrEmpty(strName))
		{
			throw new VmException(-536870902);
		}
		string text = strName;
		text += MIN_NAME;
		return new ParamItem(this, text, FLOAT_MAX_VALUE, FLOAT_MIN_VALUE).GetDoubleValue();
	}

	/// <summary>
	/// 设置浮点条件项的最小值
	/// </summary>
	/// <param name="strName"> 条件项名称 </param>
	/// <param name="dMin"> 条件项值 </param>
	public void SetFloatMinValue(string strName, double dMin)
	{
		if (string.IsNullOrEmpty(strName))
		{
			throw new VmException(-536870902);
		}
		string text = strName;
		text += MIN_NAME;
		new ParamItem(this, text, FLOAT_MAX_VALUE, FLOAT_MIN_VALUE).SetDoubleValue(dMin);
	}

	/// <summary>
	/// 获取整型条件项的最大值
	/// </summary>
	/// <param name="strName"> 条件项名称 </param>
	/// <returns> 条件项最大值 </returns>
	public int GetIntMaxValue(string strName)
	{
		if (string.IsNullOrEmpty(strName))
		{
			throw new VmException(-536870902);
		}
		string text = strName;
		text += MAX_NAME;
		return new ParamItem(this, text, INT_MAX_VALUE, INT_MIN_VALUE).GetIntValue();
	}

	/// <summary>
	/// 设置整型条件项的最大值
	/// </summary>
	/// <param name="strName"> 条件项名称 </param>
	/// <param name="nMax"> 条件项值 </param>
	public void SetIntMaxValue(string strName, int nMax)
	{
		if (string.IsNullOrEmpty(strName))
		{
			throw new VmException(-536870902);
		}
		string text = strName;
		text += MAX_NAME;
		new ParamItem(this, text, INT_MAX_VALUE, INT_MIN_VALUE).SetIntValue(nMax);
	}

	/// <summary>
	/// 获取浮点条件项的最大值
	/// </summary>
	/// <param name="strName"> 条件项名称 </param>
	/// <returns> 条件项最大值 </returns>
	public double GetFloatMaxValue(string strName)
	{
		if (string.IsNullOrEmpty(strName))
		{
			throw new VmException(-536870902);
		}
		string text = strName;
		text += MAX_NAME;
		return new ParamItem(this, text, FLOAT_MAX_VALUE, FLOAT_MIN_VALUE).GetDoubleValue();
	}

	/// <summary>
	/// 设置浮点条件项的最大值
	/// </summary>
	/// <param name="strName"> 条件项名称 </param>
	/// <param name="dMax"> 条件项值 </param>
	public void SetFloatMaxValue(string strName, double dMax)
	{
		if (string.IsNullOrEmpty(strName))
		{
			throw new VmException(-536870902);
		}
		string text = strName;
		text += MAX_NAME;
		new ParamItem(this, text, FLOAT_MAX_VALUE, FLOAT_MIN_VALUE).SetDoubleValue(dMax);
	}

	/// <summary>
	/// 获取条件项判断选项
	/// </summary>
	/// <param name="strName"> 条件项名称 </param>
	/// <returns> 条件项判断选项 </returns>
	public BranchStateEnum GetStateValue(string strName)
	{
		if (string.IsNullOrEmpty(strName))
		{
			throw new VmException(-536870902);
		}
		string text = strName;
		text += STATE_NAME;
		return (BranchStateEnum)new ParamItem(this, text, 2.0, 1.0).GetEnumValue();
	}

	/// <summary>
	/// 设置条件项判断选项
	/// </summary>
	/// <param name="strName"> 条件项名称 </param>
	/// <param name="eState"> 条件项中的判断项 </param>
	public void SetStateValue(string strName, BranchStateEnum eState)
	{
		if (string.IsNullOrEmpty(strName))
		{
			throw new VmException(-536870902);
		}
		string text = strName;
		text += STATE_NAME;
		new ParamItem(this, text, 2.0, 1.0).SetEnumValue((int)eState);
	}
}
/// \addtogroup 条件分支
/// @{
/// <summary>
/// @~chinese 条件分支结果 @~english Condition-Branch Result
/// </summary>
public class IfBranchResult : CModuleResultBase
{
	/// @endcond
	/// <summary>
	/// @~chinese 模块状态 @~english ModuStatus
	/// </summary>
	public int ModuStatus { get; internal set; }

	/// <summary>
	/// @~chinese 分支路线 @~english BranchMatch
	/// </summary>
	public string BranchMatch { get; internal set; }

	/// @cond
	/// <summary>
	/// @~chinese 构造函数 @~english Constructor
	/// </summary>
	public IfBranchResult()
	{
		ModuStatus = 0;
		BranchMatch = "";
	}
}
