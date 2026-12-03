using System;
using SunEyeVision.SourceCommon.Log;

namespace SunEyeVision.Plugin.Wpf.Native.Shell.Data;

/// <summary>
/// 原厂 <c>VisionMaster.EncryptAPI</c> 的占位。
///
/// 用户已明确：加密/授权不接原厂实现，先占位、后续自研，且不得因加密或校验导致启动失败。
/// 本平台授权由加密占位（PlatformKernel.Protection 的 12 个导出）承载，此处只回答"未取得授权限制"，
/// 并把每次调用写入日志，避免被误当成已实现的授权链路。
/// </summary>
internal static class EncryptAPI
{
    /// <summary>
    /// 原厂 <c>EncryptAPI.GetLicenseTime</c>：把授权剩余信息写进 <paramref name="ptr"/> 指向的结构体。
    /// 占位实现返回 0（成功）且不写入结构体，调用方读到零值（授权类型 UNDEFINE、0 天），不阻塞启动。
    /// </summary>
    internal static int GetLicenseTime(EncryptDefine.AUTH_MACHINE_TYPE machineType, string param, IntPtr ptr)
    {
        LogHelper.Info($"授权时间查询走占位（machineType={machineType}），未接入原厂 EncryptAPI。");
        return 0;
    }
}
