using System.Runtime.CompilerServices;

// 脚本宿主与平台 SDK 同属框架层内部：seam（SevPlatformHost / NativeMethods）保持 internal，
// 只对脚本宿主程序集开放，避免把平台实现细节暴露成公开 API。
[assembly: InternalsVisibleTo("SunEyeVision.GlobalScript")]
