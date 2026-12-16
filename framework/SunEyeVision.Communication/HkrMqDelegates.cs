using System.Runtime.InteropServices;

namespace SunEyeVision.Communication;

/// <summary>
/// 原厂 SMQComm.dll 的 16 个 HKR_MQ_* 导出委托类型。
/// 由 CHKR_HkrmqLoadLibrary::LoadLibrary @0x180009520 经 GetProcAddress 抓取
/// （原厂只抓这 16 个，缺 GetLastError/GetStrError——照原厂不加载）。
///
/// 【停手补证】原厂 PDB 未还原，Ghidra 对多数导出只留下 1 个形参（如
/// HKR_MQ_Send(longlong*)），签名信息丢失；此处形参按 scommunication 侧真实调用点定性：
///   HKR_MQ_Send      ← 0x180008980 HKR_Write：(*thunk)(handle, data, len, 0)
///   HKR_MQ_Recv      ← 0x1800089f0 HKR_Read ：(*thunk)(handle, buf, &amp;len, timeout)
///   HKR_MQ_RecvEx    ← 0x1800089f0 HKR_Read ：(*thunk)(handle, &amp;ptr)
///   HKR_MQ_Create    ← 6 个模式子类 ctor 0x180009210~0x1800093a0：(*thunk)(&amp;handle, workerMode, r8, r9, -2)
///   HKR_MQ_SetSocketOpt ← 0x180008b00 default：(*thunk)(handle, opt, value, optlen)
/// 指针统一用 nint 承载，返回值按调用方的 (int) 判定保留 int。
/// </summary>
public static class HkrMqDelegates
{
    private const CallingConvention Conv = CallingConvention.Winapi;

    /// <summary>@0x180009520 GetProcAddress("HKR_MQ_Init") → DAT_18001d770；调用于 FUN_180009ba0：(logPath, logLevel)。</summary>
    [UnmanagedFunctionPointer(Conv, CharSet = CharSet.Unicode)]
    public delegate int HKR_MQ_Init(nint pLogPath, int logLevel);

    /// <summary>@0x180009520 GetProcAddress("HKR_MQ_Fini") → DAT_18001d790；调用于 0x180009050/0x180009460。</summary>
    [UnmanagedFunctionPointer(Conv)]
    public delegate void HKR_MQ_Fini();

    /// <summary>
    /// @0x180009520 GetProcAddress("HKR_MQ_Create") → DAT_18001d780；
    /// 6 个模式子类 ctor 调 (*thunk)(this+0x18, workerMode, in_R8, in_R9, -2)。
    /// </summary>
    [UnmanagedFunctionPointer(Conv)]
    public delegate int HKR_MQ_Create(nint pHandle, int workerMode, nint r8, nint r9, nint reserved);

    /// <summary>@0x180009520 GetProcAddress("HKR_MQ_Close") → DAT_18001d788；调用于 0x180009060/0x1800088c0。</summary>
    [UnmanagedFunctionPointer(Conv)]
    public delegate int HKR_MQ_Close(nint handle);

    /// <summary>@0x180009520 GetProcAddress("HKR_MQ_Bind") → DAT_18001d7c8；调用于 0x180008b00 case1。</summary>
    [UnmanagedFunctionPointer(Conv)]
    public delegate int HKR_MQ_Bind(nint handle, nint addr);

    /// <summary>@0x180009520 GetProcAddress("HKR_MQ_Unbind") → DAT_18001d7a0；调用于 0x180008b00 case2。</summary>
    [UnmanagedFunctionPointer(Conv)]
    public delegate int HKR_MQ_Unbind(nint handle, nint addr);

    /// <summary>@0x180009520 GetProcAddress("HKR_MQ_SetSocketOpt") → DAT_18001d7a8；调用于 0x180008b00 default。</summary>
    [UnmanagedFunctionPointer(Conv)]
    public delegate int HKR_MQ_SetSocketOpt(nint handle, int option, nint value, int optLen);

    /// <summary>
    /// @0x180009520 GetProcAddress("HKR_MQ_GetSocketOpt") → DAT_18001d768；
    /// scommunication 侧只加载未见调用点——用途停手补证。
    /// </summary>
    [UnmanagedFunctionPointer(Conv)]
    public delegate int HKR_MQ_GetSocketOpt(nint handle);

    /// <summary>@0x180009520 GetProcAddress("HKR_MQ_Connect") → DAT_18001d7c0；调用于 0x180008b00 case3：(handle, addr, 0)。</summary>
    [UnmanagedFunctionPointer(Conv)]
    public delegate int HKR_MQ_Connect(nint handle, nint addr, int flag);

    /// <summary>@0x180009520 GetProcAddress("HKR_MQ_ConnectEx") → DAT_18001d7b8；调用于 0x180008b00 case0x11。</summary>
    [UnmanagedFunctionPointer(Conv)]
    public delegate int HKR_MQ_ConnectEx(nint handle, nint info);

    /// <summary>@0x180009520 GetProcAddress("HKR_MQ_Disconnect") → DAT_18001d7b0；调用于 0x180008b00 case4。</summary>
    [UnmanagedFunctionPointer(Conv)]
    public delegate int HKR_MQ_Disconnect(nint handle, nint addr);

    /// <summary>@0x180009520 GetProcAddress("HKR_MQ_Send") → DAT_18001d7e0；调用于 0x180008980 HKR_Write：(handle, data, len, 0)。</summary>
    [UnmanagedFunctionPointer(Conv)]
    public delegate int HKR_MQ_Send(nint handle, nint data, int len, int flag);

    /// <summary>@0x180009520 GetProcAddress("HKR_MQ_Recv") → DAT_18001d7d8；调用于 0x1800089f0 HKR_Read：(handle, buf, &amp;len, timeout)。</summary>
    [UnmanagedFunctionPointer(Conv)]
    public delegate int HKR_MQ_Recv(nint handle, nint buffer, nint pLen, int timeout);

    /// <summary>@0x180009520 GetProcAddress("HKR_MQ_RecvEx") → DAT_18001d7d0；调用于 0x1800089f0 HKR_Read 只取指针模式：(handle, &amp;ptr)。</summary>
    [UnmanagedFunctionPointer(Conv)]
    public delegate int HKR_MQ_RecvEx(nint handle, nint pDataPtr);

    /// <summary>@0x180009520 GetProcAddress("HKR_MQ_UpdateLogLevel") → DAT_18001d760；调用于 0x1800027f0 HKR_COMM_UpdateLogLevel。</summary>
    [UnmanagedFunctionPointer(Conv)]
    public delegate void HKR_MQ_UpdateLogLevel(int level);

    /// <summary>@0x180009520 GetProcAddress("HKR_MQ_ReleaseMem") → DAT_18001d798；调用于 0x180008b00 case0x10。</summary>
    [UnmanagedFunctionPointer(Conv)]
    public delegate int HKR_MQ_ReleaseMem(nint handle, nint pMem);
}
