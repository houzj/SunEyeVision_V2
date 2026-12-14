using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using VM.Core;
using VM.PlatformSDKCS;

namespace ShellModuleCs;

/// \addtogroup 脚本
/// @{
/// <summary>
/// @~chinese 脚本工具 @~english Shell Tool
/// </summary>
public class ShellModuleTool : VmModule
{
	/// @endcond
	private CModuleResultBase _result;

	/// <summary>
	/// @~chinese 模块结果对象 @~english Module Result Object
	/// </summary>
	public ShellResult ModuResult
	{
		get
		{
			_result = new ShellResult(ID, this);
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? moduleResult = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(ID);
			if (moduleResult.HasValue)
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX stModuleResult = moduleResult.Value;
				ServerSDKManager.serverSDKManager.mModuleResultManager.SetModuleResult(ref stModuleResult, ref _result, ModuResultMemType);
				(_result as ShellResult).ModuleResult = moduleResult;
			}
			return (ShellResult)_result;
		}
	}

	/// <summary>
	/// @~chinese 模块参数对象 @~english Module Param Object
	/// </summary>
	public ShellParam ModuParams { get; set; }

	/// @cond
	public override bool ConfigCheck => true;

	public override bool IsDynamicModu => true;

	/// @cond
	public ShellModuleTool()
	{
		ModuParams = new ShellParam(ID);
	}

	public ShellModuleTool(object param)
		: base(param, "ShellModule")
	{
		ModuParams = new ShellParam(ID);
	}

	public ShellModuleTool(ISubjectModel proxyModule)
		: base(proxyModule)
	{
		ModuParams = new ShellParam(ID);
	}

	/// <summary>
	/// @~chinese 模块自执行 @~english Module Self Run
	/// </summary>
	public new void Run()
	{
		ServerSDKManager.serverSDKManager.mModuleManager.SyncSelfRun(ID);
	}

	private void InitDefaultIO()
	{
		if (((IEnumerable<VmIO>)Inputs).Count((VmIO x) => x.CustomVisibleA) <= 0)
		{
			((Collection<VmIO>)(object)Inputs).Add((VmIO)new DynamicVmIO
			{
				Root = this,
				Parent = this,
				Name = "in0",
				TypeName = "int"
			});
		}
		if (((IEnumerable<VmIO>)Outputs).Count((VmIO x) => x.CustomVisibleA) <= 0)
		{
			((Collection<VmIO>)(object)Outputs).Add((VmIO)new DynamicVmIO
			{
				Root = this,
				Parent = this,
				Name = "out0",
				TypeName = "int"
			});
		}
	}
}
