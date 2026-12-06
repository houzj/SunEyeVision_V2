using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 导出结果回调（原厂 <c>iMVS_6000PlatformSDKCS.delegateResExportCallBack</c>）。
/// 由脚本宿主在调用 <c>IMVS_SetResExportCallBack</c> 时注册，平台回传导出结果结构指针与用户上下文。
/// 来源：Applications/GlobalScript/iMVS-6000PlatformSDKCS.dll（反编译见 docs/07-工具逆向/decompiled/Managed/）。
/// </summary>
[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
public delegate void delegateResExportCallBack(IntPtr pstResExportPlatformInfo, IntPtr pUser);
