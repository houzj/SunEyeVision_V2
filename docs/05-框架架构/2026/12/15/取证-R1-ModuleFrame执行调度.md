# 取证-R1-ModuleFrame 执行与调度能力取证报告

- 取证对象：`C:\Program Files\VisionMaster4.4.0\Applications\ModuleProxy\x64\ModuleFrame.dll`
  - SHA256：`7e3d66eb7bfec86c2b3ce937ecc2dc8c34f6a9f1da2b25b06cfc8dc0c7b58ccb`
  - 架构 x86_64 / PE DLL，Ghidra 12.1.4 反编译
  - PDB 引用：`ModuleFrame.pdb` GUID `087431c2-a357-4798-a6b9-a192cf5cb3c0`, age 2（REA 不接纳外部 PDB，符号以二进制为准）
- 取证范围：缺口台账"执行"类 26 项导出（台账 `ModuleFrame缺口台账-分类-20261215.tsv:148-173`）
- 取证工具：REA CLI（ghidra provider，`rea decompile-all` + 快照 `r1-modframe-snapshot-20261215.bin`）
- 反编译伪代码落盘位置（证据库，绝对引用）：
  - 26 导出包装函数：`E:\逆向证据库\analysis\decompiled\r1-modframe-vmm-20261215-functions\`（233 个 VM_M_* 全量）
  - 引擎核心 FUN_18004xxx：`E:\逆向证据库\analysis\decompiled\r1-modframe-core-20261215-functions\`
  - 引擎核心 FUN_18012xxx：`E:\逆向证据库\analysis\decompiled\r1-modframe-core2-20261215-functions\`
  - 执行/上报 FUN_1800d/ddxxx：`E:\逆向证据库\analysis\decompiled\r1-modframe-core3-20261215-functions\`
  - 共享内存写回 FUN_1800cexxx：`E:\逆向证据库\analysis\decompiled\r1-modframe-report-20261215-functions\`
- 纪律声明：本报告所有结论均来自上述二进制反编译证据，逐项给出 file:line 或函数地址；无函数体者明确标"停手补证"。不做等价/同构设计。

---

## 结论摘要

1. **26/26 项执行导出全部找到原厂函数体**（均为 export 级包装函数，已落盘 .c 伪代码）。
2. **执行号（nExecuteCount）传播链已完整还原**，跨越 5 个原厂函数、3 个类，最终写入共享内存，全程有 file:line 证据：
   `CControlDelegate::RunProcedureOnceEx` 预取 → `CUserModuleDelegate::RunProcedureById` 调度 → `CProcedure::StartRun` → worker 递增 `+0xe4` 全局计数并写入过程 `+0xe0` → `CModuleRstCache::WriteSharedMemCount` / `WriteExecuteCountInSharedMemory` 写回共享内存。
3. **原厂类名/方法名证据确凿**：`CControlDelegate`、`CUserModuleDelegate`、`CProcedure`、`CModuleRstCache`（见 §三）。
4. 未找到函数体者：无（26 项导出全有）。但部分**内部被调函数的深层语义**（如 `FUN_1800dd010` 之后的模块级拓扑遍历）仅取到入口证据，标"部分确证/待补证"（见 §四）。

---

## 一、26 项执行导出的函数体证据表

所有包装函数统一模式：`FUN_18001dbc0(2)` 判日志级别 → `FUN_18001db50()` 取 logger → `FUN_180015b40()` 打印带 `"[%s@%d] ... <方法名>(...)"` 的日志 → 单例守卫 `DAT_1802b22c0`/`FUN_18003fe10()` → 调用核心 → `FUN_18008f870()` 打印 `"return code: %s"` → `return`。日志字符串是原厂函数名/语义的逐字证据。

| # | 导出名 | 地址 | 伪代码文件 (+行) | 签名 / 关键语义 | 核心被调（原厂类名方法） |
|---|--------|------|------------------|-----------------|--------------------------|
| 1 | VM_M_BatchRunModuleSelf | 0x18013c850 | `r1-modframe-vmm.../0x18013c850.c:15,38,72` | `undefined4 (longlong pModuleIds,int nModuleNum)`；校验 `pModuleIds==0||nModuleNum<1` 返回 `0xe0000001`；逐个记录模块 ID；日志 "nModuleNum = [%d]" | `FUN_1800442e0` = `CControlDelegate::BatchRunNodesSelf` |
| 2 | VM_M_DelModuleIOBeSubectByRunParamRelation | 0x18013c050 | `.../0x18013c050.c:15` | `(moduleId, pszVarParamName)`；删除模块 IO 受运行参数绑定的关系 | `FUN_1800bd270`→`FUN_1800c0c50` |
| 3 | VM_M_EnableForceProcess | 0x180132a50 | `.../0x180132a50.c:15` | `(bForce:byte)`；日志 "EnableForceProcess(bForce=%d)" | `FUN_180124830` |
| 4 | VM_M_EnableReentrant | 0x180146d60 | `.../0x180146d60.c:15` | `(enable:char)`；无核心调用（仅日志+返回），疑似直接置全局态或内联 | 无独立核心调用（内联/全局写） |
| 5 | VM_M_GetModuleIOBeSubjectByModulesRunParam | 0x18013bf20 | `.../0x18013bf20.c:15` | `(moduleId, pszVarParamName, out)`；查询模块 IO 受运行参数约束列表 | `FUN_1800bd270`→`FUN_1800c0730` |
| 6 | VM_M_GetOwnerProcedureRunningParam | 0x1801360b0 | `.../0x1801360b0.c:15` | `(hModule, out)`；日志 "hModule=0x%x" | `FUN_180129a00` |
| 7 | VM_M_GetOwnerProcedureRunningPolicy | 0x180135ba0 | `.../0x180135ba0.c:15` | `(hModule, out)`；日志 "...return code: %s" | `FUN_180128d70` = `CUserModuleDelegate::GetOwnerProcedureRunningPolicy` |
| 8 | VM_M_GetProcedureRunningParam | 0x18013cbb0 | `.../0x18013cbb0.c:15` | `(procedureId, out)`；日志字段 "running interval=%d, running continuously=%d, stopWhenNG=%d, waitTime=%d, flag=%s" | `FUN_180045780` = `CControlDelegate::GetProcedureRunningParam` |
| 9 | VM_M_GetProcedureRunningPolicy | 0x1801418e0 | `.../0x1801418e0.c:15` | `(policyStruct)`；策略查询 | `FUN_1800eca40`→`FUN_1800ecec0`→`FUN_180107a70` |
| 10 | VM_M_GetProcessorInfo | 0x180141a70 | `.../0x180141a70.c:15` | `(uint* out)`；日志 "Logical processor number is %d" | 无核心调用（内联系统 API） |
| 11 | VM_M_QueryModuleRunningState | 0x180147230 | `.../0x180147230.c:15` | `(nArrySize, arr, out)`；日志 "Get module[%d] running state failed" | `FUN_1800d8ff0`→`FUN_1800d9740` |
| 12 | VM_M_RunModuleById | 0x180135f80 | `.../0x180135f80.c:15,49` | `(hModule, nRunModuleId, out)`；日志 "hModule=0x%x, nRunModuleId=%d" | `FUN_180129480` = `CUserModuleDelegate::RunModuleById` |
| 13 | VM_M_RunModuleSelf | 0x18013c740 | `.../0x18013c740.c:15,43` | `(moduleId)`；日志 "moduleId=%d" | `FUN_180043f80` = `CControlDelegate::RunNodeSelf` |
| 14 | VM_M_RunProcedureContinuously | 0x18013c480 | `.../0x18013c480.c:15,74` | `(procedureId, interval, triggerCmd)`；日志 "...(procedureId=%d, interval=%d, triggerCmd=%s)" | `FUN_180043b90` |
| 15 | VM_M_RunProcedureOnce | 0x18013c180 | `.../0x18013c180.c:15,74,83` | `(procedureId, triggerCmd)`；日志 "[Run once]...(procedureId=%d, triggerCmd=%s)" | `FUN_180058190`(单例)→`FUN_1801285e0` = `CUserModuleDelegate::RunProcedureById` |
| 16 | VM_M_RunProcedureOnceEx | 0x18013c360 | `.../0x18013c360.c:15,44` | `(procedureId, pExeCount*, ...)`；日志 "(procedureId=%d)" | `FUN_180043920` = `CControlDelegate::RunProcedureOnceEx` |
| 17 | VM_M_SetCheckRunningStatus | 0x1801452b0 | `.../0x1801452b0.c:15` | `(undefined4*)`；**函数体极短（26 行）、无日志无核心调用**，疑为空壳/直接返回 | 无（见 §四停手补证） |
| 18 | VM_M_SetModuleRuntimeInfo | 0x180132b60 | `.../0x180132b60.c:15` | `(void)`；日志 "(...)" | `FUN_1801249d0` |
| 19 | VM_M_SetProcedureRunningParam | 0x18013ca20 | `.../0x18013ca20.c:15` | `(procedureId, param*)`；日志 "...running interval=%d, stopWhenNG=%d, waitTime=%d, flag=%s" | `FUN_180045610` = `CControlDelegate::SetProcedureRunningParam` |
| 20 | VM_M_SetProcedureRunningPolicy | 0x180141750 | `.../0x180141750.c:15` | `(policyStruct)`；策略设置 | `FUN_180107a70`→`FUN_1800eca40`→`FUN_1800ecaf0` |
| 21 | VM_M_SetReentrantMaxTimes | 0x180146f70 | `.../0x180146f70.c:15` | `(nMaxTimes:int)`；日志 "nMaxTimes=%d" | `FUN_1800e88e0` |
| 22 | VM_M_SetRunningControlParam | 0x180141630 | `.../0x180141630.c:15` | `(char*)`；日志 "enableUploadRst=%d, enableBranch=%d" | `FUN_18008ec00` |
| 23 | VM_M_SetUnsupportReentrantModules | 0x180146e60 | `.../0x180146e60.c:15` | `(pData)`；日志 "pData=%s" | `FUN_1800e88e0`→`FUN_1800eac70` |
| 24 | VM_M_StopOwnerProcedure | 0x1801361d0 | `.../0x1801361d0.c:15,46` | `(hModule)`；日志 "hModule=0x%x" | `FUN_180129af0`=`CUserModuleDelegate::StopOwnerProcedure` |
| 25 | VM_M_StopRunProcedure | 0x18013c630 | `.../0x18013c630.c:15,43` | `(procedureId)`；日志 "procedureId=%d" | `FUN_180043cd0` = `CControlDelegate::StopRunProcedure` |
| 26 | VM_M_TryRunProcedureOnce | 0x180132050 | `.../0x180132050.c:15,67` | `(triggerCmd 等)`；尝试执行，失败不抛 | `FUN_180123b00` |

> 注：26 项地址来自 `decompile-index.json`（全量 233 导出索引），逐文件头 `// address:` 与伪代码内注释 `/* 0x13c180 174 VM_M_RunProcedureOnce */`（末段数字为导出序号）交叉验证。

---

## 二、执行号（nExecuteCount）传播链完整还原

执行号在服务端（`ModuleProxy` / ModuleFrame.dll）生成、递增、并经共享内存写回客户端。链路全程有证据，按调用顺序：

### 步骤 1 — 预取当前执行号并 +1，作为出参返回（RunProcedureOnceEx）
`E:\...\r1-modframe-core-20261215-functions\0x180043920.c`（`FUN_180043920` = `CControlDelegate::RunProcedureOnceEx`）：
- `:70` `FUN_180108f30(&DAT_1802b2890,&local_68,param_2);` — 由 procedureId 取过程对象 → `local_68`
- `:102` `uVar9 = *(int *)(local_68 + 0xe0) + 1;` — **取过程对象 +0xe0 的当前执行号并 +1**（这就是新的 nExecuteCount）
  - 特例 `:101-106`：若全局 `DAT_1802b229e != '\0'` 则 `uVar9 = 0`
- `:107-109` `if (param_4 != (uint *)0x0) *param_4 = uVar9;` — **执行号经出参回传给调用方**
- `:120-121` 日志 `"[%s@%d] Trigger cmd: %s, execute count: %u"` / `"CControlDelegate::RunProcedureOnceEx"` — 原厂逐字证据
- `:148` `uVar9 = FUN_1801285e0();` — 进入调度

### 步骤 2 — 过程调度（RunProcedureById）
`E:\...\r1-modframe-core2-20261215-functions\0x1801285e0.c`（`FUN_1801285e0` = `CUserModuleDelegate::RunProcedureById`）：
- `:15-16` 签名 `(procedureId, triggerCmd, ...)`；`:91` `FUN_180108f30(...,&local_150,param_2)` 由 ID 解析过程对象
- `:98-99` 日志 "Can not find any procedure from the procedure Id %d" / `"CUserModuleDelegate::RunProcedureById"`
- `:106` `FUN_1800dd010(local_150, param_4, param_5, param_3)` — **进入单过程执行**
- 模块/流程调度顺序：`:197-381` 遍历 `local_160` 链表（procedure 列表），对每个过程：
  - `:243-244` 取 `*(int *)(lVar5 + 0x50)`（过程 ID）；若为 `10999` 或 `100000` 跳过
  - `:256` 检查 `*(char *)(lVar5 + 0xe8)`（是否被排除）；`:258` `FUN_1800e4370` 判断前置节点
  - `:263/273` 对每个目标过程调用 `FUN_1800dd010(lVar5, ...)`（实际启动）
  - `:327-329` 日志 "has preceded node, ignore run operation"；`:347-348` "is excluded, ignore run operation"
  - 静默模式：`:175` `strstr(cmd,"##RunProcedureSilently##")`，`:270` 注入该命令字
  - `:382-385` 汇总：`local_163`（是否至少一个成功）+ `iVar15`（成功计数）决定返回 `0xe000031d` 或继续；`:388` 静默模式强制返回 0
- 类名证据 `:99,122,187,218,301,329,348` 均为 `"CUserModuleDelegate::RunProcedureById"`

### 步骤 3 — 过程启动（CProcedure::StartRun）
`E:\...\r1-modframe-core3-20261215-functions\0x1800dd010.c`（`FUN_1800dd010` = `CProcedure::StartRun`）：
- `:38` `iVar5 = _Mtx_lock(param_1 + 0x100)` — 过程对象互斥锁
- `:42-43` 检查状态 `DAT_1802a66bc`/`*(char *)(param_1 + 0xe8)`；watchdog 错误时 `:170` 日志 "Watch dog status is in error state, cant not run procedure" / `"CProcedure::StartRun"`
- `:47` `FUN_1800de9b0(param_1)` 前置检查；`:64` `FUN_1800e2ab0(param_1)` 启动准备
- `:66-76` `ResetEvent` 三个事件句柄（+0x80/+0x88/+0x90）
- `:85-106` 注册工作线程回调：`FUN_1800dd6c0` 作为 `CProcedure::*` 成员函数指针绑定（`std::_Func_impl<... CProcedure::* ...>`，`:95-98`），投入线程池 `FUN_18015aed0`
- 日志字符串 `"CProcedure::StartRun"`（`:170` 区段）

### 步骤 4 — 执行号真正递增（worker 线程）
`E:\...\r1-modframe-core3-20261215-functions\0x1800dd6c0.c`（FUN_1800dd6c0 = CProcedure 工作线程体）：
- `:169` `FUN_180108f30(&DAT_1802b2890,&local_108,*(int *)(param_1 + 0x50))` — 按过程 ID 取全局过程对象
- `:172-177` **关键递增（带锁）**：
  ```
  LOCK();
  piVar18 = (int *)(local_108 + 0xe4);
  iVar14 = *piVar18;
  *piVar18 = *piVar18 + 1;
  UNLOCK();
  *(int *)(param_1 + 0xe0) = iVar14 + 1;
  ```
  即：全局过程对象偏移 `+0xe4` 的执行号计数器原子 +1，新值写回当前过程对象偏移 `+0xe0`。
  - 这与步骤 1 的 `*(int *)(local_68 + 0xe0)`（RunProcedureOnceEx 预取）是**同一字段**，构成闭环。
- `:275` `FUN_1800cead0(uVar16, *(int *)(param_1 + 0x50), *(int *)(param_1 + 0xe0));` — **把 (procedureId, 执行号) 交给结果缓存上报**；`:279` 触发 `"ProcessWorkFinish"` 通知

### 步骤 5 — 结果/执行号写回共享内存
`E:\...\r1-modframe-report-20261215-functions\0x1800cead0.c`（`FUN_1800cead0` = `CModuleRstCache::WriteSharedMemCount`）：
- `:15` 签名 `(param_1, procedureId=param_2, executeCount=param_3)`
- `:46-55` 按过程 ID 取模块的共享内存名列表，逐个 `FUN_1800cee00(param_1, plVar11, param_3)`（param_3=执行号）
- `:134-136` 日志 `"Procedure %d write execute count %d, image size %d, use time %lf"`，实参含 `param_3`（执行号）— 原厂逐字证据

`E:\...\r1-modframe-report-20261215-functions\0x1800cee00.c`（`FUN_1800cee00` = `CModuleRstCache::WriteExecuteCountInSharedMemory`）：
- 日志逐字证据：`"[%s@%d] param error, pSharedMemName=%llp, nExecuteCount=%d"`、`"Write execute count, shared memory name %s, %d->%d"`、`"OpenMapping fail, name %s"`、`"SHM_MapView fail, name %s, len %d"`、`"SHM_UnMapView fail"` — 均署名 `"CModuleRstCache::WriteExecuteCountInSharedMemory"`
- 语义：`OpenMapping`/`SHM_MapView` 打开命名共享内存 → 写入执行号（`%d->%d` 旧→新）→ `SHM_UnMapView` 解除映射

### 链路总览（带地址）
```
VM_M_RunProcedureOnceEx(0x18013c360)
  └─ CControlDelegate::RunProcedureOnceEx  FUN_180043920  (:102 取 +0xe0 +1；:108 出参；:148 调度)
       └─ CUserModuleDelegate::RunProcedureById  FUN_1801285e0  (:106 启动；:197-381 过程集合遍历/前置节点/排除判断)
            └─ CProcedure::StartRun  FUN_1800dd010  (:85-106 绑定并投递 worker)
                 └─ worker  FUN_1800dd6c0  (:172-177 +0xe4 原子+1 → +0xe0；:275 上报)
                      └─ CModuleRstCache::WriteSharedMemCount  FUN_1800cead0  (:134 日志)
                           └─ CModuleRstCache::WriteExecuteCountInSharedMemory  FUN_1800cee00  (写命名共享内存)
```
客户端回灌侧（旁证，非本 DLL）：`D:\MyWork\SunEyeVision_V2\.tools\sdk44\VMCore\VM.Core.decompiled.cs:8020-8074` 的 `MProcessManager_OnWorkStatusCallBack` 以 `workStatusInfo.nExecuteCount` 更新 `proc.ExecuteCount` 并触发 `OnWorkEndStatusCallBack`/`OnModuleResultCallBack`；SDK 侧 `IMVS_PF_ExecuteOnceEX_V30(..., ref uint pnExecuteCount)`（`VM.PlatformSDKCS.decompiled.cs:27768,28687`）以出参接收执行号，与服务端出参链一致。

---

## 三、原厂类名 / 方法名 / 调用链（逐字证据）

反编译日志字符串中的原厂符号（在对应 .c 文件中逐字出现）：

- `CControlDelegate::RunProcedureOnceEx`（`0x180043920.c:79,121`）
- `CControlDelegate::StopRunProcedure`（`0x180043cd0.c`）
- `CControlDelegate::RunNodeSelf`（`0x180043f80.c`，RunModuleSelf 核心）
- `CControlDelegate::BatchRunNodesSelf` / `CControlDelegate::BatchRunNodesSelfByOrder`（`0x1800442e0.c`）
- `CControlDelegate::GetProcedureRunningParam` / `SetProcedureRunningParam`（`0x180045780.c` / `0x180045610.c`）
- `CControlDelegate::WaitSilentExecFinish`、`CancelExportGroupData`、`ImportGroupData` 等（同一 delegate 家族）
- `CUserModuleDelegate::RunProcedureById`（`0x1801285e0.c:99,122,187,218,301,329,348`）
- `CUserModuleDelegate::RunModuleById`、`StopOwnerProcedure`、`GetOwnerProcedureRunningPolicy`（core2 各函数）
- `CProcedure::StartRun`（`0x1800dd010.c` 线程绑定 `:95-98` 与日志）
- `CModuleRstCache::WriteSharedMemCount`（`0x1800cead0.c:134`）
- `CModuleRstCache::WriteExecuteCountInSharedMemory`（`0x1800cee00.c`）

**迁移含义**：执行能力原厂以 `CControlDelegate`（流程级控制）、`CUserModuleDelegate`（模块/过程级执行）、`CProcedure`（过程运行态）、`CModuleRstCache`（结果缓存/共享内存写回）四类对象协作实现。C# 迁移必须保持这些类名、方法名、调用链与执行号字段语义（`+0xe4` 全局计数、`+0xe0` 过程当前号、`nExecuteCount` 出参与共享内存写回），禁止以"等价的 C# 执行器"重写。

---

## 四、确证 / 部分确证 / 停手补证

### 已确证（有完整函数体）
- 26 项执行导出全部有函数体伪代码（§一表），地址与签名确凿。
- 执行号传播链 5 步全通（§二），每一跳有 `.c:line` 与函数地址。
- 四个原厂类名与十余方法名逐字证据（§三）。

### 部分确证（仅入口证据，深层语义待补证）
- `VM_M_SetCheckRunningStatus`（0x1801452b0）：函数体仅 26 行、无日志串、无 FUN_ 核心调用（`r1-modframe-vmm.../0x1801452b0.c`）。需补证其是否直接写全局标志/为空实现——**待补证，禁止臆测**。
- `FUN_1800dd010` 之后的过程内模块拓扑调度（`FUN_1800e2ab0`、`FUN_1800dd6c0` 内 `FUN_1800e2310/0e27c0`、结果合并 `FUN_1800ca230` 等）：已取到入口与调用点，但模块级"按连接顺序执行 / 结果回灌每一模块"的完整遍历未在本次逐行展开——**模块调度顺序细粒度待补证**。
- `VM_M_EnableReentrant`（0x180146d60）、`VM_M_GetProcessorInfo`（0x180141a70）：包装函数体无独立核心调用，疑内联/系统 API，**待补证其直接写入的状态位置**。

### 未找到函数体
- 无。26 项执行导出函数体均已找到并落盘。

---

## 五、对本仓迁移的逐项建议（保持原厂形态，禁止等价重写）

1. **入口层**：本仓 30 入口级承载缺失的执行导出（台账 26 项）应按 `VM_M_*` 原名、原签名补齐 P/Invoke 或导出映射；签名以 §一"签名"列为准（如 `VM_M_RunProcedureOnceEx(procedureId, out uint nExecuteCount, ...)`）。
2. **类名/方法名对齐**：新增 C# 类型必须使用原厂名 `CControlDelegate`、`CUserModuleDelegate`、`CProcedure`、`CModuleRstCache`，方法名逐字对齐 §三（如 `RunProcedureOnceEx`、`RunProcedureById`、`StartRun`、`WriteSharedMemCount`、`WriteExecuteCountInSharedMemory`）。不得改名、不得合并。
3. **执行号字段语义**：在过程对象上保留 `+0xe0` 等价的"当前执行号"字段与全局 `+0xe4` 等价的"自增计数器"，严格复现"LOCK 内读取旧值→+1→解锁→写回过程 +0xe0"的顺序（`0x1800dd6c0.c:172-177`）。`RunProcedureOnceEx` 必须在调度前预取 `当前号+1` 并经出参返回（`:102-109`）。禁止用本地随机号/时间戳替代。
4. **共享内存写回**：结果落地必须走 `WriteSharedMemCount → WriteExecuteCountInSharedMemory` 两步：按命名共享内存 `OpenMapping/SHM_MapView → 写执行号 → SHM_UnMapView`（`0x1800cee00.c`），禁止绕开共享内存直接回传。
5. **调度顺序**：`RunProcedureById` 的过程集合遍历、前置节点判断（10999/100000 跳过）、排除标志 `+0xe8`、静默命令字 `##RunProcedureSilently##` 必须按 `0x1801285e0.c:175,243-273,327-348` 复刻；细粒度模块拓扑待 §四补证后再落地，期间停手。
6. **错误码**：保留原厂返回值语义，如 `0xe0000316`（找不到过程）、`0xe000031d`（部分过程未成功）、`0xe0000001`（BatchRun 参数非法）、`-0x1ffffd00`（watchdog/状态错误），不得替换为 C# 异常体系。
7. **停手纪律**：`SetCheckRunningStatus`、`EnableReentrant`、`GetProcessorInfo` 及模块级调度细粒度——在未取得更深函数体证据前不设计、不实现，列为补证项。

---

## 附：证据文件清单（可复核）

- 导出/索引：`E:\逆向证据库\analysis\decompiled\r1-modframe-vmm-20261215-functions\decompile-index.json`（233 项 name↔address）
- 26 包装函数：`r1-modframe-vmm-20261215-functions\0x<addr>.c`
- 执行号预取：`r1-modframe-core-20261215-functions\0x180043920.c`
- 过程调度：`r1-modframe-core2-20261215-functions\0x1801285e0.c`
- 过程启动：`r1-modframe-core3-20261215-functions\0x1800dd010.c`
- 计数递增+上报：`r1-modframe-core3-20261215-functions\0x1800dd6c0.c`（:172-177, :275-279）
- 共享内存写回：`r1-modframe-report-20261215-functions\0x1800cead0.c`（:134-136）、`0x1800cee00.c`
- 控制/执行引擎核心：`r1-modframe-core-20261215-functions\`（`0x180043b90` Continuously、`0x180043cd0` Stop、`0x180043f80` RunNodeSelf、`0x1800442e0` BatchRunNodesSelf 等）
