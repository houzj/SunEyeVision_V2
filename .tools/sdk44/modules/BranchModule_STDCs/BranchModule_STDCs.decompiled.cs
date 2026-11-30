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
[assembly: AssemblyTitle("BranchModule_STDCs")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("Microsoft")]
[assembly: AssemblyProduct("BranchModule_STDCs")]
[assembly: AssemblyCopyright("Copyright © Microsoft 2020")]
[assembly: AssemblyTrademark("")]
[assembly: ComVisible(false)]
[assembly: Guid("a2951f76-5b59-45e7-947f-e4e8c0bc425a")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: TargetFramework(".NETFramework,Version=v4.6.1", FrameworkDisplayName = ".NET Framework 4.6.1")]
[assembly: AssemblyVersion("1.0.0.0")]
namespace BranchModule_STDCs;

/// \addtogroup 分支模块
/// @{
/// <summary>
/// @~chinese 分支模块工具 @~english Branch Tool
/// </summary>
public class BranchModule_STDTool : VmModule
{
	/// @endcond
	private CModuleResultBase _result;

	private string NewParamValue = "";

	/// <summary>
	/// @~chinese 模块结果对象 @~english Module Result Object
	/// </summary>
	public BranchResult ModuResult
	{
		get
		{
			_result = new BranchResult();
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(ID);
			if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX stModuleResult = iMVS_MODULE_RESULT_INFO_LIST_EX.Value;
				ServerSDKManager.serverSDKManager.mModuleResultManager.SetModuleResult(ref stModuleResult, ref _result, ModuResultMemType);
			}
			return (BranchResult)_result;
		}
	}

	/// <summary>
	/// @~chinese 模块参数对象 @~english Module Param Object
	/// </summary>
	public BranchParam ModuParams { get; set; }

	/// @cond
	protected override bool IsGression => true;

	/// @cond
	public BranchModule_STDTool()
	{
		ModuParams = new BranchParam(ID);
	}

	public BranchModule_STDTool(object param)
		: base(param, "BranchModule_STD")
	{
		ModuParams = new BranchParam(ID);
	}

	public BranchModule_STDTool(ISubjectModel proxyModule)
		: base(proxyModule)
	{
		ModuParams = new BranchParam(ID);
	}

	/// <summary>
	/// @~chinese 模块自执行 @~english Module Self Run
	/// </summary>
	public new void Run()
	{
		ServerSDKManager.serverSDKManager.mModuleManager.SyncSelfRun(ID);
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
				((IUserStringData)vmModule.Params)["ModuleInfoList"] = NewParamValue;
			}
		}
		NewParamValue = "";
	}

	protected override void Paste(VmModule oldMode, object moduMap)
	{
		base.Paste(oldMode, moduMap);
		ModuleOperate(null);
		string text = ((IUserStringData)oldMode.Params)["ModuleInfoList"];
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split('$');
		string text2 = "";
		Dictionary<object, object> source = moduMap as Dictionary<object, object>;
		string id;
		for (int i = 0; i < array.Length - 1; i++)
		{
			string[] array2 = array[i].Split('#');
			id = array2[0];
			string text3 = array2[1];
			object value = source.Where((KeyValuePair<object, object> p) => (p.Key as VmModule).ID.ToString() == id).FirstOrDefault().Value;
			if (value != null)
			{
				string text4 = (value as VmModule).ID.ToString();
				text2 = text2 + text4 + "#" + text3 + "$";
			}
		}
		if (!string.IsNullOrEmpty(text2))
		{
			object value2 = source.Where((KeyValuePair<object, object> p) => p.Key == oldMode).FirstOrDefault().Value;
			if (value2 != null && value2 is VmModule vmModule)
			{
				((IUserStringData)vmModule.Params)["ModuleInfoList"] = text2;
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
/// \addtogroup 分支模块
/// @{
/// <summary>
/// @~chinese 分支模块参数 @~english Branch Param
/// </summary>
public class BranchParam : CModuleParamBase
{
	/// <summary>
	/// @~chinese 索引选择 @~english Index Selection
	/// </summary>
	public enum IndexUserSetEnum
	{
		/// <summary>
		/// @~chinese 按值索引 @~english Index by Value
		/// </summary>
		IndexByValue,
		/// <summary>
		/// @~chinese 按位索引 @~english Index by Bit
		/// </summary>
		IndexByBit
	}

	private InputItem inputint;

	private ParamItem indexUserSet;

	public List<int> Inputint
	{
		set
		{
			inputint.SetInputValue(value);
		}
	}

	/// <summary>
	/// @~chinese 索引选择 @~english Index Selection
	/// </summary>
	public IndexUserSetEnum IndexUserSet
	{
		get
		{
			return (IndexUserSetEnum)indexUserSet.GetEnumValue();
		}
		set
		{
			indexUserSet.SetEnumValue((int)value);
		}
	}

	/// @cond
	/// <summary>
	/// @~chinese 构造函数 @~english Constructor
	/// </summary>
	public BranchParam(uint moduleID)
		: base(moduleID)
	{
		inputint = new InputItem(this, InputItem.InputType.INPUT_TYPE_INT, new string[1] { "inputint" });
		indexUserSet = new ParamItem(this, "IndexUserSet");
	}
}
/// \addtogroup 分支模块
/// @{
/// <summary>
/// @~chinese 分支模块结果 @~english Branch Result
/// </summary>
public class BranchResult : CModuleResultBase
{
	/// @endcond
	/// <summary>
	/// @~chinese 传输标志 @~english outputint
	/// </summary>
	public int outputint { get; internal set; }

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
	public BranchResult()
	{
		outputint = 0;
		ModuStatus = 0;
		BranchMatch = "";
	}
}
