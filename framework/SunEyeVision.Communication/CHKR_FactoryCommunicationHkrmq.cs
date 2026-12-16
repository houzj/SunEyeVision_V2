namespace SunEyeVision.Communication;

/// <summary>
/// 原厂 CHKR_FactoryCommunicationBase（抽象工厂基类）。
/// ctor @0x1800016f0、析构 @0x1800016e0；唯一虚方法 HKR_CreateCommunicaton。
/// 无参版 @0x180005180：`(*(*this+0x10))(this, *(this+8))` —— 用工厂内保存的类型码转调有参版。
/// </summary>
public abstract class CHKR_FactoryCommunicationBase
{
    /// <summary>原厂工厂保存的类型码（无参 HKR_CreateCommunicaton @0x180005180 读 this+8）。</summary>
    protected readonly int TypeCode;

    protected CHKR_FactoryCommunicationBase(int typeCode) => TypeCode = typeCode;

    /// <summary>原厂 vtable HKR_CreateCommunicaton(int) 有参版。</summary>
    public abstract CHKR_CommunicationBase? HKR_CreateCommunicaton(int mode);

    /// <summary>原厂无参版 @0x180005180：用 TypeCode 转调有参版。</summary>
    public CHKR_CommunicationBase? HKR_CreateCommunicaton() => HKR_CreateCommunicaton(TypeCode);
}

/// <summary>
/// 原厂 CHKR_FactoryCommunicationHkrmq。
/// 有参 HKR_CreateCommunicaton(int) @0x1800090c0：switch(mode) 造 6 种对象，
/// operator_new(0x20) 失败返回 null（→ CreateHandleEx 返回 0xe000000a）。
/// </summary>
public sealed class CHKR_FactoryCommunicationHkrmq : CHKR_FactoryCommunicationBase
{
    /// <summary>原厂 ctor @0x180009090 / 0x1800090a0 / 0x1800020d0：仅写 vftable。</summary>
    private readonly CHKR_HkrmqLoadLibrary _loader;

    public CHKR_FactoryCommunicationHkrmq(int typeCode, CHKR_HkrmqLoadLibrary loader)
        : base(typeCode)
    {
        _loader = loader;
    }

    /// <summary>
    /// 原厂 CHKR_FactoryCommunicationHkrmq::HKR_CreateCommunicaton(int) @0x1800090c0：
    ///   case 0x1e → CHKR_CommunicationHkrmqPairS
    ///   case 0x1f → CHKR_CommunicationHkrmqPairC
    ///   case 0x20 → CHKR_CommunicationHkrmqRep
    ///   case 0x21 → CHKR_CommunicationHkrmqReq
    ///   case 0x22 → CHKR_CommunicationHkrmqPub
    ///   case 0x23 → CHKR_CommunicationHkrmqSub
    ///   其它 → null（原厂 pCVar1 初值 0）。
    /// </summary>
    public override CHKR_CommunicationBase? HKR_CreateCommunicaton(int mode)
    {
        HkrmqMode m = (HkrmqMode)mode;
        return m switch
        {
            HkrmqMode.PairS => new CHKR_CommunicationHkrmqPairS(_loader),
            HkrmqMode.PairC => new CHKR_CommunicationHkrmqPairC(_loader),
            HkrmqMode.Rep => new CHKR_CommunicationHkrmqRep(_loader),
            HkrmqMode.Req => new CHKR_CommunicationHkrmqReq(_loader),
            HkrmqMode.Pub => new CHKR_CommunicationHkrmqPub(_loader),
            HkrmqMode.Sub => new CHKR_CommunicationHkrmqSub(_loader),
            _ => null,
        };
    }
}
