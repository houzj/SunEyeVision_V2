using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.GateWay.Server;

[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
public delegate void delegateEventCallBack(GatewaySdkDefine.eEVENT_TYPE nEventType, IntPtr pEventData, IntPtr pUserData, int nDataLen);
