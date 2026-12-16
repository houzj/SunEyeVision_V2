namespace SunEyeVision.Communication;

/// <summary>
/// 原厂 CHKR_CommunicationBase —— 抽象通信基类。
/// 证据：构造函数 @0x180001640（仅写 vftable）、析构 @0x180001620、
/// HKR_DestroyRes @0x180001630（空实现）。
///
/// vtable 槽位由 HKR_COMM_* 顶层薄封装（0x180002f10~0x180003010）实证：
///   +0x00 析构          +0x08 HKR_Init        +0x10 HKR_Write
///   +0x18 HKR_Read      +0x20 HKR_SetOption   +0x28 HKR_GetOption
///   +0x30 HKR_SetOptionList                    +0x38 HKR_GetOptionList
///   +0x40 HKR_GetAvailablePort                 +0x48 HKR_GetLastErrorMsg
///   +0x50 HKR_GetSocketStatus（CreateHandleEx 用它校验新建对象 @0x180002b50）
///   +0x58 HKR_DestroyRes（HKR_COMM_Fini 遍历句柄表逐个调 @0x180003230）
/// C# 用 virtual/abstract 表达同一分派点，槽位序在注释保留。
/// </summary>
public abstract class CHKR_CommunicationBase
{
    /// <summary>
    /// 原厂 this+0x18 MQ/worker 句柄槽。各后端在此保存底层句柄；
    /// Hkrmq 的 HKR_Init/Write/Read/DeInit 均以该槽非 0 为准（@0x180008940/8980/89f0/9060）。
    /// </summary>
    protected nint Handle;

    /// <summary>原厂 vtable+0x08 · HKR_Init（@0x180002f10 顶层 → this.Init(info)）。</summary>
    public abstract int HKR_Init(HkrCommInitInfo info);

    /// <summary>原厂 vtable+0x10 · HKR_Write（@0x180002f30 顶层 → this.Write(info)）。</summary>
    public abstract int HKR_Write(in HkrCommWriteInfo info);

    /// <summary>原厂 vtable+0x18 · HKR_Read（@0x180002f50 顶层 → this.Read(info)）。</summary>
    public abstract int HKR_Read(ref HkrCommReadInfo info);

    /// <summary>原厂 vtable+0x20 · HKR_SetOption（@0x180002f70）。默认空实现照基类形态。</summary>
    public virtual int HKR_SetOption(in HkrCommOptionInfo info) => 0;

    /// <summary>原厂 vtable+0x28 · HKR_GetOption（@0x180002f90）。</summary>
    public virtual int HKR_GetOption(ref HkrCommOptionInfo info) => HkrCommErrorCode.NotSupported;

    /// <summary>原厂 vtable+0x30 · HKR_SetOptionList（@0x180002fb0）。</summary>
    public virtual int HKR_SetOptionList(nint infoList) => 0;

    /// <summary>原厂 vtable+0x38 · HKR_GetOptionList（@0x180002fd0）。</summary>
    public virtual int HKR_GetOptionList(nint infoList) => HkrCommErrorCode.NotSupported;

    /// <summary>原厂 vtable+0x40 · HKR_GetAvailablePort（@0x180002ff0）。</summary>
    public virtual int HKR_GetAvailablePort(ref ushort port) => HkrCommErrorCode.NotSupported;

    /// <summary>原厂 vtable+0x48 · HKR_GetLastErrorMsg（@0x180003010）。</summary>
    public virtual string? HKR_GetLastErrorMsg(int error) => null;

    /// <summary>
    /// 原厂 vtable+0x50 · HKR_GetSocketStatus（Hkrmq 实现 @0x180007580：
    /// this+0x18==0 → -0x1ffffff1，否则 0）。CreateHandleEx 用它校验新建对象。
    /// </summary>
    public virtual int HKR_GetSocketStatus() => Handle == 0 ? HkrCommErrorCode.NoMqHandle : 0;

    /// <summary>
    /// 原厂 vtable+0x58 · HKR_DestroyRes（基类空实现 @0x180001630；
    /// Hkrmq 覆写 @0x180009050）。HKR_COMM_Fini 遍历句柄表逐个调。
    /// </summary>
    public virtual void HKR_DestroyRes()
    {
        // 原厂 0x180001630：return;
    }
}

/// <summary>
/// 原厂 HKR_COMM_INIT_INFO（HKR_Init @0x180008940 仅判空 this+0x18 与 info 非空）。
/// 结构字段未还原（PDB scommunication.pdb GUID 841ccbd4）——停手补证，
/// 仅按使用点保留「非空即合法」语义，不伪造字段。
/// </summary>
public sealed class HkrCommInitInfo
{
    /// <summary>@0x180008940：info==null → -0x1fffffff。此处以是否提供占位来表达非空校验。</summary>
    public static HkrCommInitInfo Create() => new();
}
