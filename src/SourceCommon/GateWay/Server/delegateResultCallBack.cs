using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.GateWay.Server;

[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
public delegate void delegateResultCallBack(int nModuleId, int nAddressId, IntPtr pRstData, int nRstDataLen, IntPtr pUserData);
