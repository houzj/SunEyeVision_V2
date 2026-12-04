using System;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Core;

/// <summary>
/// 把服务端上报的对象注册事件落成客户端对象图（原厂：服务端 Register 上报 → 客户端建代理对象）。
///
/// 进程内模式用不到它（对象本来就在同一个图里）；远端模式这是**唯一**的建图入口：
/// 服务端加载方案时按原厂顺序上报「流程注册(769) / 模块注册(1)」，这里按上报的 id 建对象，
/// 不再二次向服务端发创建命令，两侧 id 因此保持一致。
/// </summary>
internal static class SevPlatformReportApplier
{
	private static readonly object Sync = new object();

	private static bool _installed;

	/// <summary>绑定平台上报事件（幂等，由 SevSolution 静态构造调用一次）。</summary>
	internal static void Install()
	{
		lock (Sync)
		{
			if (_installed)
			{
				return;
			}
			_installed = true;
			CSevObjectBase.OnProcessRegisterCallBack += OnProcessRegistered;
			CSevObjectBase.OnModuleRegisterCallBack += OnModuleRegistered;
		}
	}

	private static void OnProcessRegistered(ImvsSdkDefine.IMVS_PROCESS_INFO info)
	{
		try
		{
			SevSolution solution = SevSolution.Instance;
			if (solution == null || info.nProcID == 0u || solution.GetModule(info.nProcID) != null)
			{
				return;
			}
			solution.AddModuleByInfo(info);
			LogHelper.Info($"上报建流程：{info.nProcID} {StringUtil.UTF8GetString(info.strProcName)}");
		}
		catch (Exception ex)
		{
			LogHelper.Error("按上报建流程失败：" + ex.Message);
		}
	}

	private static void OnModuleRegistered(ImvsSdkDefine.IMVS_MODULE_INFO info)
	{
		try
		{
			SevSolution solution = SevSolution.Instance;
			if (solution == null || info.nNodeID == 0u || solution.GetModule(info.nNodeID) != null)
			{
				return;
			}
			SevModule parent = solution.GetModule(info.nProcessID);
			if (parent is not SevModuleSet set)
			{
				LogHelper.Error($"上报建模块失败：父节点 {info.nProcessID} 不存在或不是容器");
				return;
			}
			SevModule created = set.AddModuleByInfo(info);
			if (created == null)
			{
				LogHelper.Error($"上报建模块失败：{info.nNodeID} {StringUtil.UTF8GetString(info.strModuleName)}");
				return;
			}
			// AddModuleByInfo 只进集合不设父节点；不设会在改名/连线查询时出现空 Parent。
			created.PreAddModuleTo(set);
			LogHelper.Info($"上报建模块：{info.nNodeID} {StringUtil.UTF8GetString(info.strDisplayName)}");
		}
		catch (Exception ex)
		{
			LogHelper.Error("按上报建模块失败：" + ex.Message);
		}
	}
}
