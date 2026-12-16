// 原厂 CiMVSWorkJob 命令处理方法虚表接口（形态照搬，非等价重写）。
// 方法名逐字来自 handler 内嵌日志字符串，证据：原厂命令handler完整映射-134项.tsv
// 签名 (context, param2, commandData, dataLength, out response) 对应原厂 handler 7 参（含输出缓冲 pOutBuf/pOutLen）；
// 精确参数类型待各 handler 函数体取证后逐字细化（停手补证）。
namespace SunEyeVision.ServerCommand;

public interface ICiMVSWorkJob
{
    // 命令 1156
    int AddContainerRelateModule(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1025
    int AddOneProcedure(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1101
    int ClearProcOutputFilter(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1129
    int ClientAddDynamicParam(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1078
    int ClientCheckCurrentSolModify(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1103
    int ClientClearModuleHistoryResult(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1079
    int ClientClearUiParamById(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1131
    int ClientDeleteDynamicParam(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1135
    int ClientDeleteDynamicParamRelation(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1143
    int ClientDeleteDynamicRelateUserData(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1100
    int ClientDeleteProcOutputFilter(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1068
    int ClientExportModuleData(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1072
    int ClientExportMultiModuleData(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1132
    int ClientGetAllDynamicParam(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1106
    int ClientGetAutoSaveSolInfo(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1134
    int ClientGetDynamicParamRelationByKey(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1137
    int ClientGetDynamicRunParamValue(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1057
    int ClientGetModuleIdByDisplayName(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1074
    int ClientGetMultiModuConn(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1075
    int ClientGetMultiModuSub(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1058
    int ClientGetObjectLimitCount(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1144
    int ClientGetOneModuleInfo(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1099
    int ClientGetProcOutputFilter(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1073
    int ClientImportMultiModuleData(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1108
    int ClientLightSaveSol(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1130
    int ClientModifyDynamicParam(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1081
    int ClientQueryIoBeSub(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1107
    int ClientSetAutoSaveSolInfo(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1133
    int ClientSetDynamicParamRelation(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1136
    int ClientSetDynamicRunParamValue(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1098
    int ClientSetProcOutputFilter(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1051
    int ClientSetServerReadyEvent(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1004
    int CloseSingleCommandDealer(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1020
    int ControlAddOneModuleSync(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1019
    int ControlAddOneModuleWithProcId(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1017
    int ControlCheckSolutionVersion(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1084
    int ControlCloseSolution(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1007
    int ControlContineExecuteStart(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1031
    int ControlContineExecuteStartByProcId(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1045
    int ControlCopyModuleAlgParam(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1044
    int ControlDeleteGroupAndSons(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1003
    int ControlExecuteOnce(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1030
    int ControlExecuteOnceByProcId(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1053
    int ControlExecuteOnceByProcIdWithCount(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1091
    int ControlExportGroupLocalhost(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1114
    int ControlExportMultiProcLocal(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1095
    int ControlExportProcedureLocalhost(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1076
    int ControlGetAllGlobalModules(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1028
    int ControlGetAllProcedure(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1024
    int ControlGetAutoLoadSolu(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1036
    int ControlGetContineExecuteTimeGapByProcId(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1029
    int ControlGetModulesByProcId(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1015
    int ControlGetModulesList(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1022
    int ControlGetPlatformInfo(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1090
    int ControlGetProxyTempPath(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1056
    int ControlGetRunParamByProcId(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1088
    int ControlGetServerProcessor(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1014
    int ControlGetSoluProgress(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1087
    int ControlGetSolutionFilePath(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1021
    int ControlGetTakeOverState(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1092
    int ControlImportGroupLocalhost(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1115
    int ControlImportMultiProcLocal(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1097
    int ControlImportProcedureLocalhost(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1083
    int ControlLoadSolution(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1086
    int ControlLoadSolutionLocalhost(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1016
    int ControlModuAlgParamDeal(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1005
    int ControlModuleConnect(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1006
    int ControlModuleDisconnect(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1001
    int ControlRegisterCommandDealer(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1093
    int ControlReleaseExportGroSharedMem(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1096
    int ControlReleaseExportProceSharedMem(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1089
    int ControlReleaseSaveSolSharedMem(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1049
    int ControlResetModuleAlgParam(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1082
    int ControlSaveSolution(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1085
    int ControlSaveSolutionLocalhost(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1023
    int ControlSetAutoLoadSolu(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1009
    int ControlSetContineExecuteTimeGap(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1033
    int ControlSetContineExecuteTimeGapByProcId(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1010
    int ControlSetMaxModuleCount(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1043
    int ControlSetRunParam(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1055
    int ControlSetRunParamByProcId(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1008
    int ControlStopExecute(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1032
    int ControlStopExecuteByProcId(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1002
    int ControlUnRegisterCommandDealer(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1040
    int CopyModuleParam_V320(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1026
    int DeleteOneProcedure(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1071
    int DeleteUiParamByKey(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1104
    int GetAllProcedureShieldState(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1157
    int GetContainerRelateModuleInfo(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1160
    int GetDongleSeries(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1035
    int GetModuleListByType(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1039
    int GetModuleState(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1142
    int GetMultiModuleLoadState(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1105
    int GetMultiModuleState(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1042
    int GetProcRunPolicy(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1037
    int GetProcedureShieldGlobalCtrl(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1054
    int GetProcedureStatus(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1121
    int GetProxyP2PAddr(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1164
    int GetSaveImageModuleBigfile(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1145
    int IsUiParamExist(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1120
    int ModifyRegisterPwd(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1154
    int ModifySubInputName(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1094
    int NotifyClientLoadSolFinish(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1013
    int SelfExecuteCommandDealer(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1080
    int SetCurrentSolModifyFlag(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1018
    int SetModuleDisplayName(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1038
    int SetModuleState(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1119
    int SetNewRegisterPwd(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1077
    int SetNoneReportModuResult(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1041
    int SetProcRunPolicy(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1027
    int SetProcedureName(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1034
    int SetProcedureShieldGlobalCtrl(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1066
    int SetReportModuResult(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1122
    int SetReportModuResult_V42(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1163
    int SetSaveImageModuleBigfile(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1011
    int SubPubConnectCommandDealerEx(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1012
    int SubPubDisconnectCommandDealerEx(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1046,1047,1048,1070,1110,1116,1117,1147,1167
    int TransmitSdk2ProxyMsgNoReply(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

    // 命令 1050,1067,1118,1123,1124,1125,1126,1127,1128,1146,1155,1161,1165,1166,1168
    int TransmitSdk2ProxyMsgWithReply(object context, object param2, byte[] commandData, int dataLength, out byte[] response);

}