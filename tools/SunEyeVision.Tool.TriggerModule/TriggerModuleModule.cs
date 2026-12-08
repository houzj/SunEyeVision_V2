using System;
using System.Diagnostics;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.TriggerModule;

/// <summary>
/// 触发模块（原厂 Logic/TriggerModule）。
///
/// 执行取证（TriggerModule.dll，SHA-256 c3470d7ff9c54706cc0d93476ad76e3b47f345b310608561fbd739f814e06d11）：
/// Process（0x18000a070）读成员 +0x80（参数 TriggerProcedureID）调用
/// VM_M_TryRunProcedureOnceById(id, "", 0)；失败记日志并置 ModuStatus=0，成功置 1。
/// 该导入只投递（MODULEFRAME 侧异步执行）。
/// 本平台等价入口：ProcessManager.SyncExecuteOnce(id, command, bIsWait:false)
/// （NativeMethods.IMVS_ExecuteOnce_V30 → SevPlatformHost.ExecuteProcedureAsync，同为投递语义）。
/// </summary>
public class TriggerModuleModule : SevModule
{
	public TriggerModuleModule(object param)
		: base(param, "TriggerModule")
	{
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();

		string text = TryGetParam(TriggerProcedure.ParamKey, out string value) ? value : null;
		int procedureId = TriggerProcedure.ParseId(text);
		TriggerProcedure.EnsureSelected(procedureId);

		try
		{
			ServerSDKManager.serverSDKManager.mProcessManager
				.SyncExecuteOnce((uint)procedureId, null, bIsWait: false);
		}
		catch (SevCoreException ex)
		{
			throw new InvalidOperationException($"触发流程 {procedureId} 失败：{ex.Message}", ex);
		}

		PublishOutputValue(Outputs["ModuStatus"], new object[] { 1 });
		watch.Stop();
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
	}
}
