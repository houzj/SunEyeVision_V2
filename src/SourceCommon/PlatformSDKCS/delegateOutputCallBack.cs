using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
public delegate void delegateOutputCallBack(IntPtr pstOutputPlatformInfo, IntPtr pUser);
