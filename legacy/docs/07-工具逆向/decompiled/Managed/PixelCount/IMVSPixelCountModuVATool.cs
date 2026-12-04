using VM.Core;
using VM.PlatformSDKCS;

namespace IMVSPixelCountModuVACs;

/// \addtogroup 像素统计
/// @{
/// <summary>
/// @~chinese 像素统计工具 @~english Pixel Count Tool
/// </summary>
public class IMVSPixelCountModuVATool : VmModule
{
	/// @endcond
	private CModuleResultBase _result;

	/// <summary>
	/// @~chinese 模块结果对象 @~english Module Result Object
	/// </summary>
	public PixelCountVAResult ModuResult
	{
		get
		{
			_result = new PixelCountVAResult();
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(ID);
			if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX stModuleResult = iMVS_MODULE_RESULT_INFO_LIST_EX.Value;
				ServerSDKManager.serverSDKManager.mModuleResultManager.SetModuleResult(ref stModuleResult, ref _result, ModuResultMemType);
			}
			return (PixelCountVAResult)_result;
		}
	}

	/// <summary>
	/// @~chinese 模块参数对象 @~english Module Param Object
	/// </summary>
	public PixelCountVAParam ModuParams { get; set; }

	/// @cond
	public IMVSPixelCountModuVATool()
	{
		ModuParams = new PixelCountVAParam(ID);
	}

	public IMVSPixelCountModuVATool(object param)
		: base(param, "IMVSPixelCountModuVA")
	{
		ModuParams = new PixelCountVAParam(ID);
	}

	public IMVSPixelCountModuVATool(ISubjectModel proxyModule)
		: base(proxyModule)
	{
		ModuParams = new PixelCountVAParam(ID);
	}

	/// <summary>
	/// @~chinese 模块自执行 @~english Module Self Run
	/// </summary>
	public new void Run()
	{
		ServerSDKManager.serverSDKManager.mModuleManager.SyncSelfRun(ID);
	}
}
