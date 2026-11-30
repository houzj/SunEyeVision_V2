using System;
using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
public delegate void delegateOutputCallBack(IntPtr pstOutputPlatformInfo, IntPtr pUser);
