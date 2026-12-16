namespace SunEyeVision.Communication;

// 6 个模式子类 ctor 函数体（scommunication/functions/0x180009210.c ~ 0x1800093a0.c）逐字同构：
//   uVar1 = -2;
//   CHKR_CommunicationHkrmq::CHKR_CommunicationHkrmq(this);   // 基构造
//   *(vftable*)this = 自身 vftable;
//   if (this+0x18 == 0) (*DAT_18001d780)(this+0x18, workerMode, in_R8, in_R9, uVar1);
// DAT_18001d780 = HKR_MQ_Create（0x180009520 抓），第二参 = CCommFactory::CreateMQWorker 的 mode。
// workerMode 值证据：SMQComm 0x18001a320 switch；mode0=PairClient/1=PairServer/2=Publish/
// 3=Subject/4=Response/5=Require。
//
// 【停手补证】ctor 中 in_R8/in_R9 是 Ghidra 未解析的传入寄存器（原厂 HKR_MQ_Create 第 3/4 参），
// 保留为 0 占位，不猜测其语义；uVar1=-2 原样保留。公共尾部收敛于基类 CreateMqHandle。

/// <summary>原厂 CHKR_CommunicationHkrmqPairS ctor @0x180009210 → HKR_MQ_Create(mode=1) PairServer。</summary>
public sealed class CHKR_CommunicationHkrmqPairS : CHKR_CommunicationHkrmq
{
    private const int WorkerMode = (int)MqWorkerMode.PairServer; // 1，@0x180009210
    public CHKR_CommunicationHkrmqPairS(CHKR_HkrmqLoadLibrary loader) : base(loader) => CreateMqHandle(WorkerMode);
}

/// <summary>原厂 CHKR_CommunicationHkrmqPairC ctor @0x180009260 → HKR_MQ_Create(mode=0) PairClient。</summary>
public sealed class CHKR_CommunicationHkrmqPairC : CHKR_CommunicationHkrmq
{
    private const int WorkerMode = (int)MqWorkerMode.PairClient; // 0，@0x180009260
    public CHKR_CommunicationHkrmqPairC(CHKR_HkrmqLoadLibrary loader) : base(loader) => CreateMqHandle(WorkerMode);
}

/// <summary>原厂 CHKR_CommunicationHkrmqRep ctor @0x1800092b0 → HKR_MQ_Create(mode=4) Response。</summary>
public sealed class CHKR_CommunicationHkrmqRep : CHKR_CommunicationHkrmq
{
    private const int WorkerMode = (int)MqWorkerMode.Response; // 4，@0x1800092b0
    public CHKR_CommunicationHkrmqRep(CHKR_HkrmqLoadLibrary loader) : base(loader) => CreateMqHandle(WorkerMode);
}

/// <summary>原厂 CHKR_CommunicationHkrmqReq ctor @0x180009300 → HKR_MQ_Create(mode=5) Require。</summary>
public sealed class CHKR_CommunicationHkrmqReq : CHKR_CommunicationHkrmq
{
    private const int WorkerMode = (int)MqWorkerMode.Require; // 5，@0x180009300
    public CHKR_CommunicationHkrmqReq(CHKR_HkrmqLoadLibrary loader) : base(loader) => CreateMqHandle(WorkerMode);
}

/// <summary>原厂 CHKR_CommunicationHkrmqPub ctor @0x180009350 → HKR_MQ_Create(mode=2) Publish。</summary>
public sealed class CHKR_CommunicationHkrmqPub : CHKR_CommunicationHkrmq
{
    private const int WorkerMode = (int)MqWorkerMode.Publish; // 2，@0x180009350
    public CHKR_CommunicationHkrmqPub(CHKR_HkrmqLoadLibrary loader) : base(loader) => CreateMqHandle(WorkerMode);
}

/// <summary>原厂 CHKR_CommunicationHkrmqSub ctor @0x1800093a0 → HKR_MQ_Create(mode=3) Subject。</summary>
public sealed class CHKR_CommunicationHkrmqSub : CHKR_CommunicationHkrmq
{
    private const int WorkerMode = (int)MqWorkerMode.Subject; // 3，@0x1800093a0
    public CHKR_CommunicationHkrmqSub(CHKR_HkrmqLoadLibrary loader) : base(loader) => CreateMqHandle(WorkerMode);
}
