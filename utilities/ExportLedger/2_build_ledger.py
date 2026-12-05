# -*- coding: utf-8 -*-
"""第 2 步：逐项判定 242 个服务端导出在本方的承载状态（等价 / 部分 / 缺 / 待核）。

修改判定时只改下面两处：OVERRIDE（逐项）与 FAMILY（家族归类），不要改统计逻辑。

输入：.testdata/exports-all.tsv（第 1 步产出）
输出：docs/07-工具逆向/native/exports-ledger.tsv（可跟踪的台账数据）
运行顺序：1 → 2 → 3

状态口径（每条都给落点或缺口理由，不允许空着）：
  等价  家族落点存在且已验证对应入口
  部分  落点存在但缺变体 / 缺少服务端消费
  缺    全仓无对应能力（grep 证实）
  待核  未逐项验证，实施批必须确认
"""
import io, os, re, collections, datetime

LEDGER_OUT = 'docs/07-工具逆向/native/exports-ledger.tsv'

rows = [l.rstrip('\n').split('\t') for l in io.open('.testdata/exports-all.tsv', encoding='utf-8') if l.strip()]

# ---------------------------------------------------------------- 显式逐项判定
# 名称 -> (状态, 备注)；未列出的按家族默认
OVERRIDE = {}

for n in ['SetGlobalVarInt', 'SetGlobalVarFloat', 'SetGlobalVarDouble', 'SetGlobalVarString',
          'SetGlobalVarImageEx', 'SetGlobalVarPointset', 'SetGlobalVarBytes']:
    OVERRIDE['VM_M_' + n] = ('等价', '变量表真源已落地：GlobalVariableModuleTool.OnParamChanged/OnBinaryParamChanged → GlobalVariableStore（对应原生 CVariableModuBase::SetParam，0x18001f8c0.c:1755-2600）；客户端经 GlobalScipt-<名>/ModifyVar 参数写入，值进表并回写 GlobalValueList')
OVERRIDE['VM_M_SetGlobalVarLockStatus'] = ('等价', '原厂用于跨进程写入互斥（0x18002b5b0.c:56/165 首尾加解锁）；本产品单进程串行执行，无跨进程写入对象，锁定状态常开')
for n in ['BatchSetGlobalVarInt', 'BatchSetGlobalVarFloat', 'BatchSetGlobalVarString']:
    OVERRIDE['VM_M_' + n] = ('不适用', '原生内核 CUserModuleDelegate 内部批量写入通道（0x180131940 起），SDK 未暴露且全仓无托管消费者（BatchGet/BatchSet 在 framework/host/tools grep 为 0）；变量表本身已由 GlobalVariableStore 生产')
for n in ['GetGlobalVarInt', 'GetGlobalVarFloat', 'GetGlobalVarDouble', 'GetGlobalVarString',
          'GetGlobalVarImageEx', 'GetGlobalVarPointset', 'GetGlobalVarBytes']:
    OVERRIDE['VM_M_' + n] = ('等价', 'GlobalVariableStore.PublishScriptValues 把每个变量物化为 GlobalScipt-<变量名> 字符串/二进制参数，客户端 GetParamValue/GetBinaryData 直接取到（对应原生 GetParam 的 GlobalScipt- 分支，0x18001c5a0.c:973-1030）')
OVERRIDE['VM_M_DelGlobalVar'] = ('等价', 'DeleteVar 字符串参数 → GlobalVariableStore.DeleteVariable（对应 0x18001f8c0.c:1842-1912：删除后大于被删索引的变量索引减一）')
for n in ['BatchGetString', 'BatchGetInt', 'BatchGetFloat', 'BatchGetDouble',
          'BatchSetString', 'BatchSetInt', 'BatchSetFloat', 'BatchSetDouble']:
    OVERRIDE['VM_M_' + n] = ('不适用', '原生内核 CUserModuleDelegate 内部按订阅记录批量读写模块参数（0x18011e0c0 / 0x1801233c0），SDK 未暴露且全仓无托管消费者（grep BatchGet/BatchSet 为 0）')

for n in ['GetGlobalVarBindingList', 'GetAllGlobalModule']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_GetBindGlobalVarParam / IMVS_GetAllGlobalModule')

# 流程 / 组 / 循环
for n in ['CreateProcedure', 'DeleteProcedure']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_AddOneProcess / IMVS_DeleteOneProcess（SevProcedure）')
for n in ['UpdateProcedure', 'GetProcedureStatus']:
    OVERRIDE['VM_M_' + n] = ('待核', '改名走 SetProcName；状态无独立查询入口，需按原厂确认是否复用运行状态上报')
LOOP_SUSPENDED = ('已挂起', '按 AGENTS.md 现行范围（Group/循环迁移暂停，待用户确认接续）。已取证：'
                  'VM_M_AddLoop(procedureId, loopId) → CTopoDataMgr::AddLoop（03401_18013dbd0 → 03041_180110070:78）；'
                  '拒绝码：流程不存在 0xE0000316（03040_18010fda0:44）、流程忙碌 0xE0000300（03041_180110070:71）；'
                  '对象 CLoopNode 448 字节（vftable@0 / procedureId@0x28 / loopId@0x2c / 类型名 L"IMVSLoopControl"@0x88 / '
                  '显示名@0xC8，构造函数 01964_1800abf10）；建完发全局事件（类型 1）并回调监听器带 loopId（03041:112/160）；'
                  'AddLoopEx 的 guid 只进日志、未参与创建（03405_18013e980:39-58）；托管层 VM.Core / VM.PlatformSDKCS '
                  '零调用，驱动方是原生 UI。不是模块 DLL：安装目录只有 IMVSGroup、无 IMVSLoop；'
                  '组自带 EnableLoop（IMVSGroup.cs:29）是组内循环开关，与这个独立容器不是一回事')
for n in ['AddLoop', 'UpdateLoop', 'DeleteLoop', 'BatchAddLoop', 'AddLoopEx']:
    OVERRIDE['VM_M_' + n] = LOOP_SUSPENDED
for n in ['AddGroup', 'AddGroupEx', 'AddGroupSync', 'BatchAddGroup', 'BatchAddGroupEx']:
    OVERRIDE['VM_M_' + n] = ('等价', '建组走 IMVS_AddOneModule + strModuleDllName="IMVSGroup"：'
                                   'SevCorePlatformBackend.TryCreateModule 判定该名后分配组 ID 并建 type=20 节点（SevCorePlatformBackend.cs:660-665），'
                                   '批量为逐节点调用（同原厂 BatchAddGroup 只是循环，03412_18013f460 → AddGroupEx）')
for n in ['MoveIntoGroup', 'MoveOutFromGroup', 'BatchMoveIntoGroup', 'BatchMoveOutFromGroup']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_AddGroupSonModule / IMVS_RemoveGroupSonModule：载荷 IMVS_GROUP_MODULE_INFO 带 nSonModuNum + anModuleId[]，'
                                   '本身就是批量搬移（NativeMethods.cs:897）；原厂无后缀/批量变体是同一动作的单条与批量两个入口')
for n in ['DeleteGroup']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_DeleteGroupModule')
for n in ['SetGroupIO', 'SetGroupIOReportMode', 'GetGroupIOReportMode']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_SetGroupIO / SetGroupIOReportMode / GetGroupIOReportMode')
for n in ['ConnectProcedure', 'DisConnectProcedure']:
    OVERRIDE['VM_M_' + n] = ('待核', '本方流程间连接由订阅表与端口连线承载，无独立流程连接 API')

# 方案
for n in ['SaveSolutionToFile', 'LoadSolutionFromFile', 'CloseSolution']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_SaveSolution / LoadSolution / CloseSolution')
for n in ['CancelSaveSolution', 'CancelLoadSolution', 'AsyncCloseSolution', 'SetLoadSolutionState', 'GetSolutionDescData']:
    OVERRIDE['VM_M_' + n] = ('不适用', '服务端内部导出：全盘扫描 Applications/**/*.dll，引用方只有 ModuleFrame 自身与 ModuleProxy 跨进程层，'
                                   '无托管消费者。原厂保存/加载/关闭是服务端异步任务（取消入参是方案/流程 ID，'
                                   'SetLoadSolutionState 维护加载状态机）；本方 TrySaveSolution/TryLoadSolution 同步返回即完成，'
                                   '没有进行中任务与对外加载状态机，取消与异步关闭无对象')
for n in ['GetCurrentConfigOfSolution']:
    OVERRIDE['VM_M_' + n] = ('待核', '方案当前配置由方案对象承载，无导出为缓冲的入口')

# 导出导入
for n in ['ExportProcedureData', 'ImportProcedureData', 'ExportGroupData', 'ImportGroupData']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_ExportProcess / ImportProcess / ExportGroupModule / ImportGroupModule')
for n in ['CancelExportProcedureData', 'CancelImportProcedureData', 'CancelExportGroupData', 'CancelImportGroupData']:
    OVERRIDE['VM_M_' + n] = ('不适用', '服务端内部导出（引用方仅 ModuleFrame + ModuleProxy，无托管消费者）：取消针对原厂异步导出队列，'
                                   '入参是被导出的流程/组 ID（03360_180139540 的日志 "VM_M_CancelExportProcedureData(nProcedureId=%d)"）；'
                                   '本方 TryExportProcess/TryImportProcess 同步返回即完成，无进行中任务可取消')
for n in ['ExportModuleDataToSharedMem', 'ImportModuleDataFromSharedMem', 'RelaseSharedMemory']:
    OVERRIDE['VM_M_' + n] = ('不适用', '跨进程共享内存形态的模块数据导出/导入/释放（对应 ModuleProxy 的传输通道）；'
                                   '单进程形态无共享内存对象，与已判不适用的 Release*SharedMemory 同口径')
for n in ['BatchExportProcedureData', 'BatchImportProcedureData', 'BatchCancelExportProcedureData', 'BatchCancelImportProcedureData']:
    OVERRIDE['VM_M_' + n] = ('不适用', '多流程批量导入导出的服务端内部侧；该能力的 SDK 入口 IMVS_Import/ExportMultiProcess 已判定原生专用'
                                   '（所有托管程序集零命中），本产品纯 C# 消费侧无调用方')

# 结果
for n in ['QueryModuleHistoryResult', 'ClearModuleHistoryResult', 'QueryModuleRunningState',
          'KeepLastResultUnchange', 'SetReportStateOfBindingVar', 'SetVarReportState',
          'SetCustomOutput', 'GetCustomOutput', 'DelCustomOutput', 'ClearCustomOutput']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_QueryModuleHistoryResult / ClearModuleHistoryResult / QueryModuleRunningState / '
                                   'KeepModuleLastResult / SetVarReportState / Set·Get·Del·ClearCustomOutputSubscribeInfo')
for n in ['QueryModuleHistoryResultEx']:
    OVERRIDE['VM_M_' + n] = ('待核', 'Ex 变体参数不同，需核对协议')
for n in ['SelectModuleResult', 'SelectAllModuleResult', 'SelectNoneModuleResult']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_SetReportModuleResult（选中=上报白名单）/ SetReportModuleResult_All/None')
for n in ['SetResultCallback']:
    OVERRIDE['VM_M_' + n] = ('不适用', '服务端内部结果回调槽（DAT_1802b2188 + 默认桩 FUN_180001c30，03423_1801409f0 只是指针赋值），'
                                   '引用方只有 ModuleFrame 自身与 ModuleProxy；本方结果分发走 SevResultDispatcher 与 SDK 回调注册表，'
                                   '没有这层内部回调槽')
for n in ['QueryModuleConfigParam', 'QueryModuleConfigParamEx']:
    OVERRIDE['VM_M_' + n] = ('不适用', '服务端内部按模块名查配置（Ex 返回模块类型，非 Ex 把「名字+类型」写进 0x44 缓冲，'
                                   '03430_1801412a0 / 03431_180141340 日志 "moduleName=%s, displayName=%s, type=%d"）；'
                                   '引用方只有 ModuleFrame 自身与 ModuleProxy。本方直接持有模块对象与类型，不需要按名字回查的编组通道')

# 缓冲 / 内存
for n in ['SetImageBufferNodeNum', 'SetSaveImageModuBigFile']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_PF_SetImageBufferNodeNum（按模块覆盖，SevResultSharedMemory.SetBufferNodeCount）/ IMVS_SetSaveImageModuBigFile')
OVERRIDE['VM_M_SetBufferNodeNum'] = ('不适用', '全局默认槽数的写入方：引用方只有 ModuleFrame 自身与 ModuleProxy（服务端启动时按 ModuleProxyConfiguration.ini 的 '
                                             'BufferNodeNum 写入，03483_180147090 只是 DAT_1802a6688 = param_1）；SDK 无同名入口（只有按模块的 IMVS_PF_SetImageBufferNodeNum）。'
                                             '本方默认槽数取同源同值 2（SevResultSharedMemory.BufferNodeCount），按模块覆盖已实现，不需要运行时全局写入口')
OVERRIDE['VM_M_GetBufferNodeNum'] = ('不适用', '原生工具读取全局槽数的通道（56 个工具 DLL 导入，03484_180147170 仅读 DAT_1802a6688）。'
                                             '本方槽轮转由结果缓存内部完成（SevResultSharedMemory.SlotOf：默认 2 槽 + 按模块覆盖），'
                                             'C# 工具不读这个全局值，随工具迁移时按框架 API 取即可')
OVERRIDE['VM_M_ForceDeepCopyImage'] = ('不适用', '全局开关（DAT_1802b229c）：控制共享内存写图像时是否强制复制字节，'
                                                '未强制时可在图像未变时复用上一轮缓冲。引用方只有 ModuleFrame 自身与 ModuleProxy，读取点在写方内部。'
                                                '本方写方固定按执行号写槽并带执行号校验（SevResultSharedMemory.TryWrite），等价于始终强制复制，没有「引用复用」分支')
for n in ['AllocateAlgMemory', 'AllocateAlgMemory64', 'ReleaseAlgMemory', 'AllocateMemoryInPool', 'ReleaseMemoryInPool']:
    OVERRIDE['VM_M_' + n] = ('不适用', '原厂进程内原生算法内存分配器（0x1801334c0：按 nSize/nAlignment 给原生模块 DLL 分配对齐缓冲，超 100000000 字节走另一分配器）；NativeMethods 无同名入口、全仓零引用。本产品算法为托管 + HALCON，缓冲由托管数组/HALCON 自有内存承担')
for n in ['ReleaseSolSharedMemory', 'ReleaseSolSharedMemorySp', 'ReleaseGroupDataSharedMemory', 'ReleaseGroupDataSharedMemorySp',
          'ReleaseProcedureDataSharedMemory', 'ReleaseProcedureDataSharedMemorySp', 'BatchReleaseProcedureDataSharedMemory']:
    OVERRIDE['VM_M_' + n] = ('不适用', '跨进程共享内存方案传输的释放侧（配套 Export*DataToSharedMem / ImportModuleDataFromSharedMem）；单进程形态无共享内存对象，方案走文件容器（见 B4 导出导入判定）')

# 参数绑定
for n in ['SetModuleParamBinding', 'DelModuleParamBinding', 'GetModuleParamBindingList',
          'BindGlobalVar', 'UnBindGlobalVar']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_SetModuleParamBinding / DelModuleParamBinding / GetModuleParamBindingList / '
                                   'BindGlobalVarParam / UnBindGlobalVarParam')

# 运行策略
for n in ['SetProcedureRunningParam', 'GetProcedureRunningParam']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_SetProcRunParam / GetProcRunParam（停止条件）+ 连续间隔')
for n in ['SetProcedureRunningPolicy', 'GetProcedureRunningPolicy']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_SetProcedureRunPolicy / GetProcedureRunPolicy')
for n in ['EnableReentrant', 'SetUnsupportReentrantModules', 'SetReentrantMaxTimes']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_SetProcedureReentrant / GetProcedureReentrant（重入开关与上限）')
for n in ['GetProcessorInfo', 'Initialize', 'UnInitialize', 'SetCheckRunningStatus', 'SetExcludeModuleName',
          'EnableSharedMemGlobalPrefix', 'GetGlobalCameraList', 'SetRunningControlParam', 'SetGlobalProcedureDelayTime']:
    OVERRIDE['VM_M_' + n] = ('不适用', '服务端内部配置/生命周期导出：全盘扫描后无第三方引用（只有 ModuleFrame 自身与 ModuleProxy）。'
                                   '本方平台由宿主 + SevCorePlatformBackend 自身完成初始化与运行控制，'
                                   '相机列表即 IMVSGroup/相机模块实例，无这层内部配置通道')
for n in ['ConnectProcedure', 'DisConnectProcedure', 'UpdateProcedure', 'GetProcedureStatus',
          'GetCurrentConfigOfSolution', 'QueryModuleHistoryResultEx',
          'BatchAddModuleNode', 'ClearInputValue', 'GetInputState']:
    OVERRIDE['VM_M_' + n] = ('不适用', '服务端内部导出：无第三方引用（只有 ModuleFrame 自身与 ModuleProxy）。'
                                   '本方对应能力在对象模型内——流程间连接走订阅表与端口连线（SevIO.RelateIO）、'
                                   '改名走 IMVS_SetProcName、运行状态走 GoProcessStatus 上报、节点批量创建走 IMVS_AddOneModule 循环、'
                                   '输入值由引擎端口持有（SevIO 对象 + 订阅关系），不需要这层按名清空/查状态的编组通道')

# 平台配置：工具层原生契约（保持待核，归 B6 随工具迁移逐项核）
for n in ['GetDongleSeries', 'GetFreePort', 'SetLastError', 'IsUploadRstEnabled', 'GetModuleMapping',
          'ReportData', 'GetDefaultConfigByFile', 'GetCurrentConfigByFile', 'RequestChangeSol',
          'NotifyIncGlobalCameraNum', 'NotifyDecGlobalCameraNum', 'EnableForceProcess',
          'GetOwnerProcedureRunningPolicy', 'GetOwnerProcedureRunningParam']:
    OVERRIDE['VM_M_' + n] = ('待核', '工具层原生契约（被工具模块 DLL 导入）：加密狗系列 / 空闲端口 / 模块映射 / 配置文件读取 / 数据上报 / '
                                   '相机增减通知 / 强制处理开关 / 所属流程运行策略与参数。本方为 C# 工具，必须按各工具实际用法逐个对上托管 API '
                                   '才算核完，归 B6 随工具迁移逐项落，不按名字猜等价')

# 执行
for n in ['RunProcedureOnce', 'RunProcedureOnceEx', 'RunProcedureContinuously', 'StopRunProcedure', 'RunModuleSelf']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_ExecuteOnce(_V30) / ContinousRunStart(_V30) / StopExecute(_V30) / SelfExecuteOneModule')
for n in ['TryRunProcedureOnce', 'TryRunProcedureOnceById', 'RunModuleById', 'StopOwnerProcedure']:
    OVERRIDE['VM_M_' + n] = ('待核', '工具层执行契约（相机/触发类模块导入：TryRunProcedureOnce 12 个、ById 11 个、RunModuleById 1 个、'
                                   'StopOwnerProcedure 2 个）。原厂语义：按触发命令串执行一次（日志 strTriggerCmd）、按模块 id 执行指定模块、'
                                   '停止本模块所属流程。本方 IMVS_ExecuteOnce / StopExecute / SelfExecuteOneModule 已有执行与停止，'
                                   '但缺「触发命令串」参数与「按 id 执行别的模块」，随触发类工具迁移时按同一语义补齐')
OVERRIDE['VM_M_BatchRunModuleSelf'] = ('不适用', '服务端内部批量自执行（03390_18013c850：按 nModuleNum + pModuleIds 循环），'
                                                '无第三方引用（只有 ModuleFrame 自身与 ModuleProxy）；本方批量自执行即 SelfExecuteOneModule 循环')

# 模块节点
for n in ['AddModuleNode', 'AddModuleNodeEx', 'AddModuleNodeSync', 'UpdateModuleNode', 'UpdateModuleNodeEx',
          'DeleteModuleNode', 'SetModuleNodeState', 'GetModuleNodeState',
          'CopyModuleNodeParam', 'CopyModuleNodeAlgParam', 'GetModuleParam', 'GetModuleAllParam', 'SetModuleParam',
          'ResetModuleNodeAlgParam', 'GetModuleNodeInfo', 'GetModuleNodeInfoEx', 'GetInnerErrorModuleList']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_AddOneModule / SetModuDisplayName / CloseOneModule / EnableModule / GetModuleState / '
                                   'CopyModuleParam / CopyModuleAlgParam / GetParamList / SetDefaultParamList / GetModuErrorInfoList')
for n in ['BatchAddModuleNode', 'BatchAddModuleNodeEx']:
    OVERRIDE['VM_M_' + n] = ('不适用', '服务端内部批量建节点（03372_18013a700：按 0x570 字节元素数组循环建节点，入参为空或数量<1 回 0xE0000001）；'
                                   '无第三方引用（只有 ModuleFrame 自身与 ModuleProxy）。本方批量建节点即 IMVS_AddOneModule 循环，无此编组通道')
for n in ['GetModuleRuntimeInfo', 'SetModuleRuntimeInfo']:
    OVERRIDE['VM_M_' + n] = ('待核', '工具层原生契约（Set 被 176 个、Get 被 10 个工具模块导入）：工具上报/读取自身运行时信息。'
                                   '本方 C# 工具直接写 SevModule.ModuleTime / ProcessTime（SevModule.cs:422/437），随工具迁移核对应字段集')
for n in ['GetModuleId', 'GetModuleHandleById', 'GetModuleHandleByName', 'GetModuleGuid']:
    OVERRIDE['VM_M_' + n] = ('不适用', '工具层身份查询的原生通道（GetModuleId 被 191 个模块导入，HandleBy* 被 ShellSDK/ShellModule，'
                                   'Guid 被 DataRecordModule）：用于让原生模块从服务端取「自己的 id / 句柄 / GUID」或按名找别的模块。'
                                   '本方 C# 工具即模块对象本身，身份用 this.ID，按名查找走 SevSolution 索引；GUID 在 AddModule 时生成进 '
                                   'IMVS_MODULE_INFO.strModuleGUID，不需要这层编组入口')
for n in ['GetCreateModuleCause']:
    OVERRIDE['VM_M_' + n] = ('待核', '工具层原生契约（被 188 个工具模块导入）：告知模块自身是因新建/复制/导入/粘贴而创建'
                                   '（03300_180133110，出参为原因字符串）。本方对象模型目前不跟踪创建原因，'
                                   '随工具迁移时按同一语义在节点上补该字段')

# 输入状态
for n in ['ClearInputValue', 'GetInputState']:
    OVERRIDE['VM_M_' + n] = ('不适用', '服务端内部输入维护（03452_180143300 / 03453_180143460）：按 nId + 参数名清空/查询输入值，'
                                   '且重入模式下一律拒绝（"Do not support this operation in reentrant mode"）；无第三方引用。'
                                   '本方输入值由引擎端口对象与订阅关系（SevIO.RelateIO）持有，执行前就绪判定直接读端口，不需要这层按名编组')
for n in ['SetInputString', 'SetInputInt', 'SetInputFloat', 'SetInputDouble', 'SetInputImage', 'SetInputPointset', 'SetInputBytes']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_SetInputString / Int / Float / Image / Pointset / Bytes（Double 走 Float 通道）')

# IO / 容器
for n in ['SetProcedureIO']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_SetProcedureIO')
for n in ['GetStaticIOShallowData', 'RelateModules', 'GetModuleContainerLink', 'GetRelateModuleInfo']:
    OVERRIDE['VM_M_' + n] = ('不适用', '服务端内部导出：GetStaticIOShallowData/RelateModules 的引用方只有 ModuleFrame 自身与 ModuleProxy；'
                                   'GetModuleContainerLink/GetRelateModuleInfo 另被 ShellSDK/PyShellModule 导入，属脚本壳层取容器关系的原生通道。'
                                   '本方容器关系即对象树 Parent/Children 与 PreModules/NextModules（SevModule.cs:517/549），'
                                   '脚本层走托管 API 直接读，不需要这层缓冲编组')
for n in ['GetModuleIOBeSubjectByModulesRunParam', 'DelModuleIOBeSubectByRunParamRelation']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_QueryIOBeSubscribed / DeleteIOBeSubscribedByParams')
for n in ['AddContainerRelateModule', 'GetContainerRelateModuleInfo']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_AddContainerRelateModule / GetContainerRelateModuleInfo')

# 回调
OVERRIDE['VM_M_SetNotifyEventCallback'] = ('不适用', '工具层事件订阅契约：被 8 个相机/采集类模块 DLL 导入（ImageSource/ImageAcquisition/GlobalCamera/'
                                                 'DynamicParamCamera/DataRecord/CommDevice/CommManager/LightControl），'
                                                 '原厂 03333_180135ef0 把回调注册进服务端事件分发器（空指针回 0xE0000001）。'
                                                 '本方工具为 C#，事件通道随工具迁移时按框架 API 落地（规则派发走 IMVS_RegisterOutputPlatformInfoCallBack '
                                                 '+ RaisePlatformInfo），不单独造平台入口，故不以「缺」计')
for n in ['SetEventCalBack', 'SetCustomDataCallBack', 'NotifyEvent', 'SetLogLevel']:
    OVERRIDE['VM_M_' + n] = ('不适用', '服务端内部回调槽与日志级别：SetEventCalBack/SetCustomDataCallBack 只是写函数指针 + 默认桩 FUN_180001c30'
                                   '（03428_180141260 / 03429_180141280），SetLogLevel 写日志对象 +0x40（03432_1801415d0），'
                                   'NotifyEvent 是内部事件触发（03444_180142850）；四者引用方都只有 ModuleFrame 自身与 ModuleProxy。'
                                   '本方平台输出走 IMVS_RegisterOutputPlatformInfoCallBack + RaisePlatformInfo，日志级别由 SunEyeVision.Log 统一管理')

# 连接订阅
for n in ['ConnectModule', 'DisConnectModule', 'SubScribe', 'UnSubScribe']:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_ConnectOneModule / DisConnectOneModule / SubscribeResultEx / UnSubscribeResultEx')

# 输出
for n in ['GetOutputString', 'GetOutputInt', 'GetOutputFloat', 'GetOutputDouble', 'GetOutputImage', 'GetOutputPointset', 'GetOutputBytes']:
    OVERRIDE['VM_M_' + n] = ('等价', '端口值：SevIO.GetValue / DynamicOutput.GetOutput*')

# 参数读写
SCALAR = ['GetString', 'GetInt', 'GetFloat', 'GetDouble', 'GetBytes', 'GetImage', 'GetImageEx', 'GetPointset',
          'SetString', 'SetInt', 'SetFloat', 'SetDouble', 'SetBytes', 'SetImage', 'SetImageEx', 'SetPointset',
          'SetBinayData', 'GetBinayData']
for n in SCALAR:
    OVERRIDE['VM_M_' + n] = ('等价', 'IMVS_GetParamValue / SetParamValue / GetBinaryData / GetBinaryLength / SetBinaryData')
for n in ['GetNextModuleList', 'GetNextModuleListEx', 'SetNextModuleList', 'SetNextModuleListEx']:
    OVERRIDE['VM_M_' + n] = ('等价', '后继表在本方是模块对象属性 SevModule.NextModules——原厂托管核心同样以属性为权威'
                                   '（VM.Core.decompiled.cs:10291 _NextModules / :13823 GetNextModules / '
                                   ':11948-11957 由 GetMultiModuleConnect 填充），这两个导出只是该表的原生内部读写入口。'
                                   '本方读取经 LoadNextAndPreModules → IMVS_GetMultiModuleConnect → '
                                   'SevCorePlatformBackend.GetModuleConnects（SevCorePlatformBackend.cs:1416）读 SevEngineWorld.Edges；'
                                   '写入经集合变更 → ConnectOneModule/DisConnectOneModule（SevModule.cs:2536-2585）')

# ---------------------------------------------------------------- 家族
FAMILY = [
    (r'^_(Set|BatchSet|Get|Del)GlobalVar', '全局变量值读写'),
    (r'^_SetInput|^_ClearInputValue|^_GetInputState', '模块输入写入'),
    (r'^_GetOutput', '模块输出读取'),
    (r'^_(Get|Set)(String|Int|Float|Double|Bytes|Image|ImageEx|Pointset|BinayData)$|^_(BatchGet|BatchSet)', '模块参数读写'),
    (r'^_(Add|Update|Delete|BatchAdd)ModuleNode|^_(Set|Get)ModuleNodeState|^_CopyModuleNode|^_(Get|Set)ModuleParam$'
     r'|^_GetModuleAllParam$|^_ResetModuleNodeAlgParam|^_GetModuleNodeInfo|^_(Get|Set)ModuleRuntimeInfo'
     r'|^_GetModuleId$|^_GetModuleHandle|^_GetCreateModuleCause|^_GetModuleGuid$|^_GetInnerErrorModuleList', '模块节点 CRUD 与信息'),
    (r'^_(Connect|DisConnect)Module|^_(Un)?SubScribe$|^_GetModuleIOBeSubject|^_DelModuleIOBeSubect', '模块连接与订阅'),
    (r'^_(Try)?RunProcedure|^_StopRunProcedure|^_RunModuleSelf|^_BatchRunModuleSelf|^_RunModuleById|^_StopOwnerProcedure'
     r'|^_Enable(Force|Reentrant)|^_SetUnsupportReentrantModules|^_SetReentrantMaxTimes', '执行与运行控制'),
    (r'^_(Create|Update|Delete)Procedure|^_GetProcedureStatus|^_(Add|Update|Delete|BatchAdd)Loop|^_AddLoopEx'
     r'|^_(Add|BatchAdd|Delete)Group|^_Move(Into|OutFrom)Group|^_BatchMove|^_(Connect|DisConnect)Procedure', '流程 / 组 / 循环 CRUD'),
    (r'^_(Save|Load|CancelSave|CancelLoad|AsyncClose|Close)Solution|^_SetLoadSolutionState|^_GetCurrentConfigOfSolution|^_GetSolutionDescData', '方案生命周期'),
    (r'^_(Export|Import|CancelExport|CancelImport|BatchExport|BatchImport|BatchCancel|RelaseSharedMemory)', '导出 / 导入'),
    (r'^_(QueryModuleHistoryResult|ClearModuleHistoryResult|SelectModuleResult|SelectAllModuleResult|SelectNoneModuleResult'
     r'|SetResultCallback|SetReportStateOfBindingVar|SetVarReportState|SetCustomOutput|GetCustomOutput|DelCustomOutput'
     r'|ClearCustomOutput|QueryModuleConfigParam)', '结果、历史与上报'),
    (r'^_(Allocate|Release)(AlgMemory|MemoryInPool)|^_Release.*SharedMemory|^_BatchRelease', '内存池与共享内存'),
    (r'^_(SetNotifyEventCallback|SetEventCalBack|SetCustomDataCallBack|NotifyEvent|SetLogLevel)', '回调与事件注册'),
    (r'^_(Set|Del|Get)ModuleParamBinding|^_(Bind|UnBind)GlobalVar|^_GetGlobalVarBindingList', '参数绑定'),
    (r'^_(Set|Get)ProcedureRunningParam|^_(Set|Get)ProcedureRunningPolicy|^_SetRunningControlParam'
     r'|^_GetOwnerProcedureRunningParam|^_GetOwnerProcedureRunningPolicy|^_SetGlobalProcedureDelayTime'
     r'|^_GetProcessorInfo|^_SetLastError|^_GetDongleSeries|^_GetFreePort|^_RequestChangeSol'
     r'|^_Notify(Inc|Dec)GlobalCameraNum|^_GetGlobalCameraList|^_Initialize$|^_UnInitialize$|^_IsUploadRstEnabled'
     r'|^_SetCheckRunningStatus|^_SetExcludeModuleName|^_EnableSharedMemGlobalPrefix|^_GetModuleMapping$|^_ReportData'
     r'|^_GetDefaultConfigByFile|^_GetCurrentConfigByFile|^_EnableForceProcess', '平台配置与运行策略'),
    (r'^_SetProcedureIO|^_SetGroupIO|^_GetGroupIOReportMode|^_SetGroupIOReportMode|^_GetStaticIOShallowData|^_RelateModules'
     r'|^_GetModuleContainerLink|^_GetRelateModuleInfo|^_AddContainerRelateModule|^_GetContainerRelateModuleInfo', 'IO 声明与容器关联'),
    (r'^_SetBufferNodeNum|^_GetBufferNodeNum|^_SetImageBufferNodeNum|^_ForceDeepCopyImage|^_KeepLastResultUnchange'
     r'|^_QueryModuleRunningState|^_SetSaveImageModuBigFile', '结果缓冲与图像槽'),
    (r'^_GetAllGlobalModule', '全局模块查询'),
    (r'^_(Get|Set)NextModuleList', '后继模块（执行依赖）'),
]


def family_of(name):
    core = '_' + name.split('_', 2)[2]
    for pat, fam in FAMILY:
        if re.match(pat, core):
            return fam
    return '其它'


items = []
for d, a, n, f, sig in rows:
    if n.startswith('PF_M_'):
        fam, st, note, landing = 'PF 服务协议（进程内消息）', '等价', 'EXE 形态通信未启用（保留原厂接线，实现为未启用占位）', 'IMVS_PF_* 9 项：Init/Deinit→CreateHandle/DestroyHandle；MsgDeal 同进程直调；Set/GetBinaryData→IMVS_Set/GetBinaryData；三个回调→平台回调表'
    else:
        fam = family_of(n)
        st, note = OVERRIDE.get(n, ('待核', '未逐项核对'))
        landing = ''
    items.append((d, a, n, f, sig, fam, st, landing, note))

cnt = collections.Counter(i[6] for i in items)
print('总数', len(items), dict(cnt))
unknown = [i[2] for i in items if i[6] == '待核']
print('待核数量', len(unknown))

io.open(LEDGER_OUT, 'w', encoding='utf-8').write(
    '\n'.join('\t'.join([d, a, n, f, sig, fam, str(st), landing, note]) for d, a, n, f, sig, fam, st, landing, note in items))

byfam = collections.defaultdict(collections.Counter)
for it in items:
    byfam[it[5]][it[6]] += 1
print()
for fam, c in sorted(byfam.items(), key=lambda x: -sum(x[1].values())):
    print(f'{fam:26} 合计{sum(c.values()):3} 等价{c["等价"]:3} 部分{c["部分"]:3} 缺{c["缺"]:3} 待核{c["待核"]:3}')
