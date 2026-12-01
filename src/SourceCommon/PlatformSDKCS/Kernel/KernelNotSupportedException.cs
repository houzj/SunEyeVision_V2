using System;

namespace SunEyeVision.SourceCommon.PlatformSDKCS.Kernel;

/// <summary>
/// 托管内核尚未实现某个原厂内核导出函数时抛出。
/// </summary>
/// <remarks>
/// 原厂把平台能力放在闭源原生库 <c>iMVS-6000PlatformSDK.dll</c>，本产品不随包分发。
/// 托管内核按调用点逐个重写；尚未重写的函数调用即抛本异常，不返回错误码、不返回默认数据，
/// 让缺失的能力在调用点立即可见。
/// </remarks>
public sealed class KernelNotSupportedException : NotSupportedException
{
	/// <summary>未实现的原厂内核函数名。</summary>
	public string FunctionName { get; }

	private KernelNotSupportedException(string functionName, string reason)
		: base($"托管内核尚未实现原厂内核函数 {functionName}：{reason}")
	{
		FunctionName = functionName;
	}

	/// <summary>为导出函数生成"未实现"异常。</summary>
	public static KernelNotSupportedException For(string functionName)
	{
		return new KernelNotSupportedException(functionName, "调用点需要的能力尚未在托管内核中重写。");
	}

	/// <summary>为已登记但不能在进程内完成的能力生成"不支持"异常。</summary>
	public static KernelNotSupportedException Because(string functionName, string reason)
	{
		return new KernelNotSupportedException(functionName, reason);
	}
}
