using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.GateWay.Server;

[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
public delegate void delegateRecvEventCallBack(int nRecvEventId, IntPtr pEventName, IntPtr pEventType, int nNum, IntPtr pData, IntPtr pUserData);
