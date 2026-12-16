using System;
using System.Globalization;

namespace SunEyeVision.ServerCommand;

/// <summary>
/// 原厂命令分发骨架（形态照搬，非等价重写）：
///   PF_M_MsgDeal(hCtx, p2, pData, len)  —— 导出薄包装，校验 len≥0x200，tail-call 全局服务端对象
///   CiMVSWorkJob::ClientMsgDeal(...)    —— 解析命令号 → switch 跳转表(0x1806160BC, 169项) → case
///   case → call [vtable slot]           —— 经虚表槽间接调用 handler（不直接调具体方法）
///
/// 原厂证据：取证-R3-PlatformManager命令服务.md §1.1/1.2；
/// 跳转表数据：原厂命令跳转表-PlatformManager-1000to1168.tsv（从 PE 实读，169项/134唯一handler）。
/// 本文件只实现有原厂证据的部分；无 handler 语义的命令保留跳转表项并标停手补证，不臆造。
/// </summary>
public sealed class CommandDispatcher
{

    private readonly ICiMVSWorkJob _job;

    private CommandDispatcher()
    {
        // 原厂虚表槽在构造期绑定；本仓绑定点由宿主注入（未注入时 handler 调用报停手补证）。
        _job = null; // 未注入虚表，case 调用时报停手补证（不伪造成功）
    }

    /// <summary>
    /// 由宿主绑定原厂 CiMVSWorkJob 虚表实现（对应构造期对象绑定）。
    /// </summary>
    public CommandDispatcher(ICiMVSWorkJob job)
    {
        _job = job ?? throw new ArgumentNullException(nameof(job));
    }

    /// <summary>
    /// 原厂 PF_M_MsgDeal 导出（VA 0x1806A0250）薄包装：
    /// 校验 pData 非空且 len&gt;=0x200，然后把 pData/len 与 out response 一并转给全局服务端对象的 ClientMsgDeal。
    /// </summary>
    public static int PF_M_MsgDeal(object hCtx, object param2, byte[] pData, int len, out byte[] response)
    {
        response = null;
        if (pData == null || len < 0x200)
        {
            // 原厂入参非法返回码 0x0E0000012（R3 报告 :44）
            return unchecked((int)0x0E0000012);
        }
        // 原厂一次性全局初始化（0x1806A027E-029D）在静态构造已完成；
        // tail-call 全局对象 0x1808F6AF0 的 ClientMsgDeal（0x180602DF0）。
        return CiMVSWorkJobHost.Instance.ClientMsgDeal(hCtx, param2, pData, len, out response);
    }

    /// <summary>
    /// 原厂 CiMVSWorkJob::ClientMsgDeal（VA 0x180602DF0）：
    /// 解析命令号 → switch 跳转表（cmd-1000, 索引 0..0xA8）→ case → 虚表槽 handler。
    /// </summary>
    public int ClientMsgDeal(object hCtx, object param2, byte[] pData, int len, out byte[] response)
    {
        response = null;
        // 原厂命令号从报文解析（本仓 pData 前若干字节；精确字段偏移待补证）。
        // 形态保留：先取命令号，再进 switch 分派，不用字典按名查表。
        if (!TryParseCommand(pData, out uint command))
        {
            return unchecked((int)0x0E0000001);
        }

        // 原厂 switch: add eax,-1000; cmp eax,0A8; ja default; jmp [table + eax*4]
        uint index = command - CommandDispatchTable.CommandBase;
        if (index >= CommandDispatchTable.CommandCount)
        {
            return unchecked((int)0x0E0000001);
        }

        // 原厂跳转表项（目标 VA）保留作形态证据；C# 侧经 switch + 虚表槽分派。
        ulong handlerVA = CommandDispatchTable.HandlerVA[index];
        return DispatchByCase(command, handlerVA, hCtx, param2, pData, len, out response);
    }

    /// <summary>
    /// case → 虚表槽间接调用。只实现有原厂 handler 语义的命令；
    /// 其余 164 项保留跳转表证据但无方法体 → 停手补证（禁止按命令号臆造行为）。
    /// </summary>
    private int DispatchByCase(uint command, ulong handlerVA, object hCtx, object param2, byte[] pData, int len, out byte[] response)
    {
        response = null;
        if (_job == null)
        {
            // 原厂虚表槽构造期绑定；未绑定即执行属形态不完整，停手补证，不伪造成功。
            throw new InvalidOperationException("CiMVSWorkJob 虚表未绑定（原厂构造期绑定），停手补证");
        }
        switch (command)
        {
            case 1001: // 原厂 CiMVSWorkJob::ControlRegisterCommandDealer
                return ((ICiMVSWorkJob)_job).ControlRegisterCommandDealer(hCtx, param2, pData, len, out response);

            case 1002: // 原厂 CiMVSWorkJob::ControlUnRegisterCommandDealer
                return ((ICiMVSWorkJob)_job).ControlUnRegisterCommandDealer(hCtx, param2, pData, len, out response);

            case 1003: // 原厂 CiMVSWorkJob::ControlExecuteOnce
                return ((ICiMVSWorkJob)_job).ControlExecuteOnce(hCtx, param2, pData, len, out response);

            case 1004: // 原厂 CiMVSWorkJob::CloseSingleCommandDealer
                return ((ICiMVSWorkJob)_job).CloseSingleCommandDealer(hCtx, param2, pData, len, out response);

            case 1005: // 原厂 CiMVSWorkJob::ControlModuleConnect
                return ((ICiMVSWorkJob)_job).ControlModuleConnect(hCtx, param2, pData, len, out response);

            case 1006: // 原厂 CiMVSWorkJob::ControlModuleDisconnect
                return ((ICiMVSWorkJob)_job).ControlModuleDisconnect(hCtx, param2, pData, len, out response);

            case 1007: // 原厂 CiMVSWorkJob::ControlContineExecuteStart
                return ((ICiMVSWorkJob)_job).ControlContineExecuteStart(hCtx, param2, pData, len, out response);

            case 1008: // 原厂 CiMVSWorkJob::ControlStopExecute
                return ((ICiMVSWorkJob)_job).ControlStopExecute(hCtx, param2, pData, len, out response);

            case 1009: // 原厂 CiMVSWorkJob::ControlSetContineExecuteTimeGap
                return ((ICiMVSWorkJob)_job).ControlSetContineExecuteTimeGap(hCtx, param2, pData, len, out response);

            case 1010: // 原厂 CiMVSWorkJob::ControlSetMaxModuleCount
                return ((ICiMVSWorkJob)_job).ControlSetMaxModuleCount(hCtx, param2, pData, len, out response);

            case 1011: // 原厂 CiMVSWorkJob::SubPubConnectCommandDealerEx
                return ((ICiMVSWorkJob)_job).SubPubConnectCommandDealerEx(hCtx, param2, pData, len, out response);

            case 1012: // 原厂 CiMVSWorkJob::SubPubDisconnectCommandDealerEx
                return ((ICiMVSWorkJob)_job).SubPubDisconnectCommandDealerEx(hCtx, param2, pData, len, out response);

            case 1013: // 原厂 CiMVSWorkJob::SelfExecuteCommandDealer
                return ((ICiMVSWorkJob)_job).SelfExecuteCommandDealer(hCtx, param2, pData, len, out response);

            case 1014: // 原厂 CiMVSWorkJob::ControlGetSoluProgress
                return ((ICiMVSWorkJob)_job).ControlGetSoluProgress(hCtx, param2, pData, len, out response);

            case 1015: // 原厂 CiMVSWorkJob::ControlGetModulesList
                return ((ICiMVSWorkJob)_job).ControlGetModulesList(hCtx, param2, pData, len, out response);

            case 1016: // 原厂 CiMVSWorkJob::ControlModuAlgParamDeal
                return ((ICiMVSWorkJob)_job).ControlModuAlgParamDeal(hCtx, param2, pData, len, out response);

            case 1017: // 原厂 CiMVSWorkJob::ControlCheckSolutionVersion
                return ((ICiMVSWorkJob)_job).ControlCheckSolutionVersion(hCtx, param2, pData, len, out response);

            case 1018: // 原厂 CiMVSWorkJob::SetModuleDisplayName
                return ((ICiMVSWorkJob)_job).SetModuleDisplayName(hCtx, param2, pData, len, out response);

            case 1019: // 原厂 CiMVSWorkJob::ControlAddOneModuleWithProcId
                return ((ICiMVSWorkJob)_job).ControlAddOneModuleWithProcId(hCtx, param2, pData, len, out response);

            case 1020: // 原厂 CiMVSWorkJob::ControlAddOneModuleSync
                return ((ICiMVSWorkJob)_job).ControlAddOneModuleSync(hCtx, param2, pData, len, out response);

            case 1021: // 原厂 CiMVSWorkJob::ControlGetTakeOverState
                return ((ICiMVSWorkJob)_job).ControlGetTakeOverState(hCtx, param2, pData, len, out response);

            case 1022: // 原厂 CiMVSWorkJob::ControlGetPlatformInfo
                return ((ICiMVSWorkJob)_job).ControlGetPlatformInfo(hCtx, param2, pData, len, out response);

            case 1023: // 原厂 CiMVSWorkJob::ControlSetAutoLoadSolu
                return ((ICiMVSWorkJob)_job).ControlSetAutoLoadSolu(hCtx, param2, pData, len, out response);

            case 1024: // 原厂 CiMVSWorkJob::ControlGetAutoLoadSolu
                return ((ICiMVSWorkJob)_job).ControlGetAutoLoadSolu(hCtx, param2, pData, len, out response);

            case 1025: // 原厂 CiMVSWorkJob::AddOneProcedure
                return ((ICiMVSWorkJob)_job).AddOneProcedure(hCtx, param2, pData, len, out response);

            case 1026: // 原厂 CiMVSWorkJob::DeleteOneProcedure
                return ((ICiMVSWorkJob)_job).DeleteOneProcedure(hCtx, param2, pData, len, out response);

            case 1027: // 原厂 CiMVSWorkJob::SetProcedureName
                return ((ICiMVSWorkJob)_job).SetProcedureName(hCtx, param2, pData, len, out response);

            case 1028: // 原厂 CiMVSWorkJob::ControlGetAllProcedure
                return ((ICiMVSWorkJob)_job).ControlGetAllProcedure(hCtx, param2, pData, len, out response);

            case 1029: // 原厂 CiMVSWorkJob::ControlGetModulesByProcId
                return ((ICiMVSWorkJob)_job).ControlGetModulesByProcId(hCtx, param2, pData, len, out response);

            case 1030: // 原厂 CiMVSWorkJob::ControlExecuteOnceByProcId
                return ((ICiMVSWorkJob)_job).ControlExecuteOnceByProcId(hCtx, param2, pData, len, out response);

            case 1031: // 原厂 CiMVSWorkJob::ControlContineExecuteStartByProcId
                return ((ICiMVSWorkJob)_job).ControlContineExecuteStartByProcId(hCtx, param2, pData, len, out response);

            case 1032: // 原厂 CiMVSWorkJob::ControlStopExecuteByProcId
                return ((ICiMVSWorkJob)_job).ControlStopExecuteByProcId(hCtx, param2, pData, len, out response);

            case 1033: // 原厂 CiMVSWorkJob::ControlSetContineExecuteTimeGapByProcId
                return ((ICiMVSWorkJob)_job).ControlSetContineExecuteTimeGapByProcId(hCtx, param2, pData, len, out response);

            case 1034: // 原厂 CiMVSWorkJob::SetProcedureShieldGlobalCtrl
                return ((ICiMVSWorkJob)_job).SetProcedureShieldGlobalCtrl(hCtx, param2, pData, len, out response);

            case 1035: // 原厂 CiMVSWorkJob::GetModuleListByType
                return ((ICiMVSWorkJob)_job).GetModuleListByType(hCtx, param2, pData, len, out response);

            case 1036: // 原厂 CiMVSWorkJob::ControlGetContineExecuteTimeGapByProcId
                return ((ICiMVSWorkJob)_job).ControlGetContineExecuteTimeGapByProcId(hCtx, param2, pData, len, out response);

            case 1037: // 原厂 CiMVSWorkJob::GetProcedureShieldGlobalCtrl
                return ((ICiMVSWorkJob)_job).GetProcedureShieldGlobalCtrl(hCtx, param2, pData, len, out response);

            case 1038: // 原厂 CiMVSWorkJob::SetModuleState
                return ((ICiMVSWorkJob)_job).SetModuleState(hCtx, param2, pData, len, out response);

            case 1039: // 原厂 CiMVSWorkJob::GetModuleState
                return ((ICiMVSWorkJob)_job).GetModuleState(hCtx, param2, pData, len, out response);

            case 1040: // 原厂 CiMVSWorkJob::CopyModuleParam_V320
                return ((ICiMVSWorkJob)_job).CopyModuleParam_V320(hCtx, param2, pData, len, out response);

            case 1041: // 原厂 CiMVSWorkJob::SetProcRunPolicy
                return ((ICiMVSWorkJob)_job).SetProcRunPolicy(hCtx, param2, pData, len, out response);

            case 1042: // 原厂 CiMVSWorkJob::GetProcRunPolicy
                return ((ICiMVSWorkJob)_job).GetProcRunPolicy(hCtx, param2, pData, len, out response);

            case 1043: // 原厂 CiMVSWorkJob::ControlSetRunParam
                return ((ICiMVSWorkJob)_job).ControlSetRunParam(hCtx, param2, pData, len, out response);

            case 1044: // 原厂 CiMVSWorkJob::ControlDeleteGroupAndSons
                return ((ICiMVSWorkJob)_job).ControlDeleteGroupAndSons(hCtx, param2, pData, len, out response);

            case 1045: // 原厂 CiMVSWorkJob::ControlCopyModuleAlgParam
                return ((ICiMVSWorkJob)_job).ControlCopyModuleAlgParam(hCtx, param2, pData, len, out response);

            case 1046: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgNoReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgNoReply(hCtx, param2, pData, len, out response);

            case 1047: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgNoReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgNoReply(hCtx, param2, pData, len, out response);

            case 1048: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgNoReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgNoReply(hCtx, param2, pData, len, out response);

            case 1049: // 原厂 CiMVSWorkJob::ControlResetModuleAlgParam
                return ((ICiMVSWorkJob)_job).ControlResetModuleAlgParam(hCtx, param2, pData, len, out response);

            case 1050: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgWithReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgWithReply(hCtx, param2, pData, len, out response);

            case 1051: // 原厂 CiMVSWorkJob::ClientSetServerReadyEvent
                return ((ICiMVSWorkJob)_job).ClientSetServerReadyEvent(hCtx, param2, pData, len, out response);

            case 1053: // 原厂 CiMVSWorkJob::ControlExecuteOnceByProcIdWithCount
                return ((ICiMVSWorkJob)_job).ControlExecuteOnceByProcIdWithCount(hCtx, param2, pData, len, out response);

            case 1054: // 原厂 CiMVSWorkJob::GetProcedureStatus
                return ((ICiMVSWorkJob)_job).GetProcedureStatus(hCtx, param2, pData, len, out response);

            case 1055: // 原厂 CiMVSWorkJob::ControlSetRunParamByProcId
                return ((ICiMVSWorkJob)_job).ControlSetRunParamByProcId(hCtx, param2, pData, len, out response);

            case 1056: // 原厂 CiMVSWorkJob::ControlGetRunParamByProcId
                return ((ICiMVSWorkJob)_job).ControlGetRunParamByProcId(hCtx, param2, pData, len, out response);

            case 1057: // 原厂 CiMVSWorkJob::ClientGetModuleIdByDisplayName
                return ((ICiMVSWorkJob)_job).ClientGetModuleIdByDisplayName(hCtx, param2, pData, len, out response);

            case 1058: // 原厂 CiMVSWorkJob::ClientGetObjectLimitCount
                return ((ICiMVSWorkJob)_job).ClientGetObjectLimitCount(hCtx, param2, pData, len, out response);

            case 1066: // 原厂 CiMVSWorkJob::SetReportModuResult
                return ((ICiMVSWorkJob)_job).SetReportModuResult(hCtx, param2, pData, len, out response);

            case 1067: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgWithReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgWithReply(hCtx, param2, pData, len, out response);

            case 1068: // 原厂 CiMVSWorkJob::ClientExportModuleData
                return ((ICiMVSWorkJob)_job).ClientExportModuleData(hCtx, param2, pData, len, out response);

            case 1070: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgNoReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgNoReply(hCtx, param2, pData, len, out response);

            case 1071: // 原厂 CiMVSWorkJob::DeleteUiParamByKey
                return ((ICiMVSWorkJob)_job).DeleteUiParamByKey(hCtx, param2, pData, len, out response);

            case 1072: // 原厂 CiMVSWorkJob::ClientExportMultiModuleData
                return ((ICiMVSWorkJob)_job).ClientExportMultiModuleData(hCtx, param2, pData, len, out response);

            case 1073: // 原厂 CiMVSWorkJob::ClientImportMultiModuleData
                return ((ICiMVSWorkJob)_job).ClientImportMultiModuleData(hCtx, param2, pData, len, out response);

            case 1074: // 原厂 CiMVSWorkJob::ClientGetMultiModuConn
                return ((ICiMVSWorkJob)_job).ClientGetMultiModuConn(hCtx, param2, pData, len, out response);

            case 1075: // 原厂 CiMVSWorkJob::ClientGetMultiModuSub
                return ((ICiMVSWorkJob)_job).ClientGetMultiModuSub(hCtx, param2, pData, len, out response);

            case 1076: // 原厂 CiMVSWorkJob::ControlGetAllGlobalModules
                return ((ICiMVSWorkJob)_job).ControlGetAllGlobalModules(hCtx, param2, pData, len, out response);

            case 1077: // 原厂 CiMVSWorkJob::SetNoneReportModuResult
                return ((ICiMVSWorkJob)_job).SetNoneReportModuResult(hCtx, param2, pData, len, out response);

            case 1078: // 原厂 CiMVSWorkJob::ClientCheckCurrentSolModify
                return ((ICiMVSWorkJob)_job).ClientCheckCurrentSolModify(hCtx, param2, pData, len, out response);

            case 1079: // 原厂 CiMVSWorkJob::ClientClearUiParamById
                return ((ICiMVSWorkJob)_job).ClientClearUiParamById(hCtx, param2, pData, len, out response);

            case 1080: // 原厂 CiMVSWorkJob::SetCurrentSolModifyFlag
                return ((ICiMVSWorkJob)_job).SetCurrentSolModifyFlag(hCtx, param2, pData, len, out response);

            case 1081: // 原厂 CiMVSWorkJob::ClientQueryIoBeSub
                return ((ICiMVSWorkJob)_job).ClientQueryIoBeSub(hCtx, param2, pData, len, out response);

            case 1082: // 原厂 CiMVSWorkJob::ControlSaveSolution
                return ((ICiMVSWorkJob)_job).ControlSaveSolution(hCtx, param2, pData, len, out response);

            case 1083: // 原厂 CiMVSWorkJob::ControlLoadSolution
                return ((ICiMVSWorkJob)_job).ControlLoadSolution(hCtx, param2, pData, len, out response);

            case 1084: // 原厂 CiMVSWorkJob::ControlCloseSolution
                return ((ICiMVSWorkJob)_job).ControlCloseSolution(hCtx, param2, pData, len, out response);

            case 1085: // 原厂 CiMVSWorkJob::ControlSaveSolutionLocalhost
                return ((ICiMVSWorkJob)_job).ControlSaveSolutionLocalhost(hCtx, param2, pData, len, out response);

            case 1086: // 原厂 CiMVSWorkJob::ControlLoadSolutionLocalhost
                return ((ICiMVSWorkJob)_job).ControlLoadSolutionLocalhost(hCtx, param2, pData, len, out response);

            case 1087: // 原厂 CiMVSWorkJob::ControlGetSolutionFilePath
                return ((ICiMVSWorkJob)_job).ControlGetSolutionFilePath(hCtx, param2, pData, len, out response);

            case 1088: // 原厂 CiMVSWorkJob::ControlGetServerProcessor
                return ((ICiMVSWorkJob)_job).ControlGetServerProcessor(hCtx, param2, pData, len, out response);

            case 1089: // 原厂 CiMVSWorkJob::ControlReleaseSaveSolSharedMem
                return ((ICiMVSWorkJob)_job).ControlReleaseSaveSolSharedMem(hCtx, param2, pData, len, out response);

            case 1090: // 原厂 CiMVSWorkJob::ControlGetProxyTempPath
                return ((ICiMVSWorkJob)_job).ControlGetProxyTempPath(hCtx, param2, pData, len, out response);

            case 1091: // 原厂 CiMVSWorkJob::ControlExportGroupLocalhost
                return ((ICiMVSWorkJob)_job).ControlExportGroupLocalhost(hCtx, param2, pData, len, out response);

            case 1092: // 原厂 CiMVSWorkJob::ControlImportGroupLocalhost
                return ((ICiMVSWorkJob)_job).ControlImportGroupLocalhost(hCtx, param2, pData, len, out response);

            case 1093: // 原厂 CiMVSWorkJob::ControlReleaseExportGroSharedMem
                return ((ICiMVSWorkJob)_job).ControlReleaseExportGroSharedMem(hCtx, param2, pData, len, out response);

            case 1094: // 原厂 CiMVSWorkJob::NotifyClientLoadSolFinish
                return ((ICiMVSWorkJob)_job).NotifyClientLoadSolFinish(hCtx, param2, pData, len, out response);

            case 1095: // 原厂 CiMVSWorkJob::ControlExportProcedureLocalhost
                return ((ICiMVSWorkJob)_job).ControlExportProcedureLocalhost(hCtx, param2, pData, len, out response);

            case 1096: // 原厂 CiMVSWorkJob::ControlReleaseExportProceSharedMem
                return ((ICiMVSWorkJob)_job).ControlReleaseExportProceSharedMem(hCtx, param2, pData, len, out response);

            case 1097: // 原厂 CiMVSWorkJob::ControlImportProcedureLocalhost
                return ((ICiMVSWorkJob)_job).ControlImportProcedureLocalhost(hCtx, param2, pData, len, out response);

            case 1098: // 原厂 CiMVSWorkJob::ClientSetProcOutputFilter
                return ((ICiMVSWorkJob)_job).ClientSetProcOutputFilter(hCtx, param2, pData, len, out response);

            case 1099: // 原厂 CiMVSWorkJob::ClientGetProcOutputFilter
                return ((ICiMVSWorkJob)_job).ClientGetProcOutputFilter(hCtx, param2, pData, len, out response);

            case 1100: // 原厂 CiMVSWorkJob::ClientDeleteProcOutputFilter
                return ((ICiMVSWorkJob)_job).ClientDeleteProcOutputFilter(hCtx, param2, pData, len, out response);

            case 1101: // 原厂 CiMVSWorkJob::ClearProcOutputFilter
                return ((ICiMVSWorkJob)_job).ClearProcOutputFilter(hCtx, param2, pData, len, out response);

            case 1103: // 原厂 CiMVSWorkJob::ClientClearModuleHistoryResult
                return ((ICiMVSWorkJob)_job).ClientClearModuleHistoryResult(hCtx, param2, pData, len, out response);

            case 1104: // 原厂 CiMVSWorkJob::GetAllProcedureShieldState
                return ((ICiMVSWorkJob)_job).GetAllProcedureShieldState(hCtx, param2, pData, len, out response);

            case 1105: // 原厂 CiMVSWorkJob::GetMultiModuleState
                return ((ICiMVSWorkJob)_job).GetMultiModuleState(hCtx, param2, pData, len, out response);

            case 1106: // 原厂 CiMVSWorkJob::ClientGetAutoSaveSolInfo
                return ((ICiMVSWorkJob)_job).ClientGetAutoSaveSolInfo(hCtx, param2, pData, len, out response);

            case 1107: // 原厂 CiMVSWorkJob::ClientSetAutoSaveSolInfo
                return ((ICiMVSWorkJob)_job).ClientSetAutoSaveSolInfo(hCtx, param2, pData, len, out response);

            case 1108: // 原厂 CiMVSWorkJob::ClientLightSaveSol
                return ((ICiMVSWorkJob)_job).ClientLightSaveSol(hCtx, param2, pData, len, out response);

            case 1110: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgNoReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgNoReply(hCtx, param2, pData, len, out response);

            case 1114: // 原厂 CiMVSWorkJob::ControlExportMultiProcLocal
                return ((ICiMVSWorkJob)_job).ControlExportMultiProcLocal(hCtx, param2, pData, len, out response);

            case 1115: // 原厂 CiMVSWorkJob::ControlImportMultiProcLocal
                return ((ICiMVSWorkJob)_job).ControlImportMultiProcLocal(hCtx, param2, pData, len, out response);

            case 1116: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgNoReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgNoReply(hCtx, param2, pData, len, out response);

            case 1117: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgNoReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgNoReply(hCtx, param2, pData, len, out response);

            case 1118: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgWithReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgWithReply(hCtx, param2, pData, len, out response);

            case 1119: // 原厂 CiMVSWorkJob::SetNewRegisterPwd
                return ((ICiMVSWorkJob)_job).SetNewRegisterPwd(hCtx, param2, pData, len, out response);

            case 1120: // 原厂 CiMVSWorkJob::ModifyRegisterPwd
                return ((ICiMVSWorkJob)_job).ModifyRegisterPwd(hCtx, param2, pData, len, out response);

            case 1121: // 原厂 CiMVSWorkJob::GetProxyP2PAddr
                return ((ICiMVSWorkJob)_job).GetProxyP2PAddr(hCtx, param2, pData, len, out response);

            case 1122: // 原厂 CiMVSWorkJob::SetReportModuResult_V42
                return ((ICiMVSWorkJob)_job).SetReportModuResult_V42(hCtx, param2, pData, len, out response);

            case 1123: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgWithReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgWithReply(hCtx, param2, pData, len, out response);

            case 1124: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgWithReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgWithReply(hCtx, param2, pData, len, out response);

            case 1125: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgWithReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgWithReply(hCtx, param2, pData, len, out response);

            case 1126: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgWithReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgWithReply(hCtx, param2, pData, len, out response);

            case 1127: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgWithReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgWithReply(hCtx, param2, pData, len, out response);

            case 1128: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgWithReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgWithReply(hCtx, param2, pData, len, out response);

            case 1129: // 原厂 CiMVSWorkJob::ClientAddDynamicParam
                return ((ICiMVSWorkJob)_job).ClientAddDynamicParam(hCtx, param2, pData, len, out response);

            case 1130: // 原厂 CiMVSWorkJob::ClientModifyDynamicParam
                return ((ICiMVSWorkJob)_job).ClientModifyDynamicParam(hCtx, param2, pData, len, out response);

            case 1131: // 原厂 CiMVSWorkJob::ClientDeleteDynamicParam
                return ((ICiMVSWorkJob)_job).ClientDeleteDynamicParam(hCtx, param2, pData, len, out response);

            case 1132: // 原厂 CiMVSWorkJob::ClientGetAllDynamicParam
                return ((ICiMVSWorkJob)_job).ClientGetAllDynamicParam(hCtx, param2, pData, len, out response);

            case 1133: // 原厂 CiMVSWorkJob::ClientSetDynamicParamRelation
                return ((ICiMVSWorkJob)_job).ClientSetDynamicParamRelation(hCtx, param2, pData, len, out response);

            case 1134: // 原厂 CiMVSWorkJob::ClientGetDynamicParamRelationByKey
                return ((ICiMVSWorkJob)_job).ClientGetDynamicParamRelationByKey(hCtx, param2, pData, len, out response);

            case 1135: // 原厂 CiMVSWorkJob::ClientDeleteDynamicParamRelation
                return ((ICiMVSWorkJob)_job).ClientDeleteDynamicParamRelation(hCtx, param2, pData, len, out response);

            case 1136: // 原厂 CiMVSWorkJob::ClientSetDynamicRunParamValue
                return ((ICiMVSWorkJob)_job).ClientSetDynamicRunParamValue(hCtx, param2, pData, len, out response);

            case 1137: // 原厂 CiMVSWorkJob::ClientGetDynamicRunParamValue
                return ((ICiMVSWorkJob)_job).ClientGetDynamicRunParamValue(hCtx, param2, pData, len, out response);

            case 1142: // 原厂 CiMVSWorkJob::GetMultiModuleLoadState
                return ((ICiMVSWorkJob)_job).GetMultiModuleLoadState(hCtx, param2, pData, len, out response);

            case 1143: // 原厂 CiMVSWorkJob::ClientDeleteDynamicRelateUserData
                return ((ICiMVSWorkJob)_job).ClientDeleteDynamicRelateUserData(hCtx, param2, pData, len, out response);

            case 1144: // 原厂 CiMVSWorkJob::ClientGetOneModuleInfo
                return ((ICiMVSWorkJob)_job).ClientGetOneModuleInfo(hCtx, param2, pData, len, out response);

            case 1145: // 原厂 CiMVSWorkJob::IsUiParamExist
                return ((ICiMVSWorkJob)_job).IsUiParamExist(hCtx, param2, pData, len, out response);

            case 1146: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgWithReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgWithReply(hCtx, param2, pData, len, out response);

            case 1147: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgNoReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgNoReply(hCtx, param2, pData, len, out response);

            case 1154: // 原厂 CiMVSWorkJob::ModifySubInputName
                return ((ICiMVSWorkJob)_job).ModifySubInputName(hCtx, param2, pData, len, out response);

            case 1155: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgWithReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgWithReply(hCtx, param2, pData, len, out response);

            case 1156: // 原厂 CiMVSWorkJob::AddContainerRelateModule
                return ((ICiMVSWorkJob)_job).AddContainerRelateModule(hCtx, param2, pData, len, out response);

            case 1157: // 原厂 CiMVSWorkJob::GetContainerRelateModuleInfo
                return ((ICiMVSWorkJob)_job).GetContainerRelateModuleInfo(hCtx, param2, pData, len, out response);

            case 1160: // 原厂 CiMVSWorkJob::GetDongleSeries
                return ((ICiMVSWorkJob)_job).GetDongleSeries(hCtx, param2, pData, len, out response);

            case 1161: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgWithReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgWithReply(hCtx, param2, pData, len, out response);

            case 1163: // 原厂 CiMVSWorkJob::SetSaveImageModuleBigfile
                return ((ICiMVSWorkJob)_job).SetSaveImageModuleBigfile(hCtx, param2, pData, len, out response);

            case 1164: // 原厂 CiMVSWorkJob::GetSaveImageModuleBigfile
                return ((ICiMVSWorkJob)_job).GetSaveImageModuleBigfile(hCtx, param2, pData, len, out response);

            case 1165: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgWithReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgWithReply(hCtx, param2, pData, len, out response);

            case 1166: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgWithReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgWithReply(hCtx, param2, pData, len, out response);

            case 1167: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgNoReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgNoReply(hCtx, param2, pData, len, out response);

            case 1168: // 原厂 CiMVSWorkJob::TransmitSdk2ProxyMsgWithReply
                return ((ICiMVSWorkJob)_job).TransmitSdk2ProxyMsgWithReply(hCtx, param2, pData, len, out response);
            default:
                // 原厂跳转表有此项（handlerVA 已读到），但 handler 方法体未取证 → 停手补证。
                // 不返回"成功"伪造执行；用原厂不支持错误码明确暴露缺口。
                return unchecked((int)0x0E0000007);
        }
    }

    /// <summary>
    /// 从报文解析命令号。原厂形态（取证 02119_180602df0_FUN_180602df0.c:524-555）：
    ///   len &lt; 0x200000 短报文 → FUN_18058ce70 拆字段 → atoi(首字段) 得命令号（:535）
    ///   len ≥ 0x200000 长报文 → FUN_180602d20 另一路径（:553）
    /// 这里按短报文路径实现（atoi 首段）；长报文路径函数体未取证，停手补证。
    /// </summary>
    private static bool TryParseCommand(byte[] pData, out uint command)
    {
        command = 0;
        if (pData == null || pData.Length < 4)
        {
            return false;
        }
        // 原厂 :535 atoi(plVar17)，plVar17 = 拆分后的首字段（LEN>0xF 时取 vector 首元素 :531-532）。
        // 本仓 pData 即首字段 ASCII 十进制串，atoi 等价：读到 '-' 或 NUL 为止。
        int end = 0;
        while (end < pData.Length && pData[end] != (byte)'-' && pData[end] != 0)
        {
            end++;
        }
        if (end == 0)
        {
            return false;
        }
        string text = System.Text.Encoding.ASCII.GetString(pData, 0, end);
        return uint.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out command);
    }
}
