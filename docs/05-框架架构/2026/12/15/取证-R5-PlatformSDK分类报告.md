# 取证-R5：iMVS-6000PlatformSDK.dll 715 导出全量分类与入口级对照

- 取证日期：2026-12-15
- 取证边界：**只取证，不改代码**。本报告与 `取证-R5-PlatformSDK715对照.tsv` 为本次仅有的两个产出。
- 判定铁律：以二进制导出表为准；承载状态以本仓三个 seam 文件（`NativeMethods.cs` / `ImvsPlatformSDK_API.cs` / `SevPlatformHost.cs`）机械同名检索为证；无证据处标「待补证」，不推测、不伪造成功。
- 证据来源：
  - 原厂导出表：`docs/05-框架架构/2026/12/15/原厂服务层导出清单-iMVS-6000PlatformSDK.dll.txt`（715 行 = 715 导出，逐行序号即本文引用的 `导出清单.txt:N`）。
  - 本仓 seam：`framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/{NativeMethods,ImvsPlatformSDK_API,SevPlatformHost}.cs`（行号为本次读取时的行号）。
  - 反编译伪代码：`.testdata/rea/imvs6000-pseudocode/*.c`。
  - 迁移总表自述：`docs/05-框架架构/2026/12/15/服务完整迁移总计划-原厂工作模式-20261215.md:25`（原文「227导出…209实现/0缺口/9挂起」，与实测 715 冲突，见 §5）。

---

## 1. 导出总数与符号形态（纠正总表数字）

| 项 | 原厂实测 | 迁移总表声称 | 结论 |
|---|---|---|---|
| 导出数 | **715** | 227 | 总表数字错误；715 已由导出清单逐行核实 |
| `??` 前缀（构造/析构/RTTI/运算符） | **59** | — | 与「59 C++符号」吻合 |
| `?` 前缀（C++ 成员方法） | **165** | — | 归入「C导出」口径 |
| 裸 C 导出 | **491** | — | — |
| 合计 | 59+165+491 = **715** | — | 任务给出的「656 C导出 + 59 C++符号」中 656 = 165+491，口径自洽 |

说明：`?`/`??` 前缀为 MSVC C++ 修饰名，共 224 个；本仓托管 seam 不提供一一对应的 P/Invoke（本仓以 C# 托管类等价实现），机械判定为「未承载（C++类成员符号）」，非「缺口」——它们是 DLL 内部类的导出残留。

---

## 2. 能力域分类统计（715 全量，机械分类）

分类规则按导出名关键词机械匹配，优先级顺序见 `取证-R5-PlatformSDK715对照.tsv`「能力域」列。同一导出只落一域，合计 715。

| 能力域 | 数量 | 占比 | 说明 |
|---|---:|---:|---|
| 参数读写 | 183 | 25.6% | `Get/SetParamValue`、`UIParam`、`DynamicParam`、`Input*`、C++ `ParamItem::Set/Get*` |
| 图像点集数据 | 178 | 24.9% | `SetInputImage/Pointset`、`GetOutput*`、`*ToolInstance`、C++ 动态 IO 数组 |
| 其它 | 144 | 20.1% | 加密狗/FTP/版本/窗口/服务器路径/日志等杂项 + C++ 构造析构 RTTI |
| 方案加载保存 | 60 | 8.4% | `Load/SaveSolution`、`Import/Export*`、`SyncLoad/Save`、进度/版本 |
| 流程执行 | 53 | 7.4% | `ExecuteOnce*`、`ContinousRun/Execute`、`Stop/Subscribe/CallBack`、状态查询 |
| 模块查询 | 51 | 7.1% | `GetAllModuleList`、`GetModuleState`、`Process/Procedure` 增删改查 |
| 回调订阅 | 20 | 2.8% | `RegisterResultCallBack`、`SubscribeResultEx`、`Report*` |
| 句柄管理 | 14 | 2.0% | `Create/DestroyHandle`、`*Instance`、`DisposeResource` |
| 全局变量 | 12 | 1.7% | `GlobalVar/Config/Encoding`、`BindVar`、`VarReportState` |
| **合计** | **715** | 100% | — |

---

## 3. 本仓承载状态总览（715 全量）

| 承载状态 | 数量 | 说明 |
|---|---:|---|
| 已承载-同名 seam | 223 | 导出名与 `NativeMethods.cs` public static 方法逐一同名，附行号 |
| 已承载-但返回不支持（实质未实现/挂起） | 20 | 入口存在，函数体显式回 `0xE0000007`/`NotSupported`；逐条列于 §6 |
| 已承载-门面 CS(`_CS`) | 12 | 经 `ImvsPlatformSDK_API.cs` 门面承载，非同名 P/Invoke |
| 已承载-别名（裸名导出→`IMVS_` 前缀 seam） | 6 | `LoadSolution`/`SetServerPath` 等裸名映射到本仓 `IMVS_` 入口 |
| 未承载-C++类成员符号 | 224 | 59 `??` + 165 `?`，本仓以 C# 托管类等价，非 P/Invoke 缺口 |
| 未承载-无同名 seam（`*ToolInstance`） | 154 | 工具工厂导出，本仓工具为 C# 等价实现（tools/），待补证映射 |
| 未承载-无同名 seam/门面 | 76 | 多为 `IMVS_PF_*_U/_V30/_V32`、`IMVS_SyncExecuteOne*` 等变体 |
| **已承载合计** | **261** | 223+20+12+6 |
| **未承载合计** | **454** | 224+154+76 |

按符号形态交叉：C 导出 491 中已承载 261、未承载 230；C++ 符号 224 全部未承载（等价实现，非 P/Invoke 缺口）。

---

## 4. 与「客户+服务模式执行链」直接相关的导出

任务点名的几个名字在本地导出表中并不存在，据实纠正：`IMVS_ExecuteSolution`（无此导出，最接近为方案级 `IMVS_PF_ExecuteOnce`/`IMVS_LoadSolution`）、`GetProcedureStatus`（最接近 `IMVS_PF_GetProcessWorkStatus`、`IMVS_QueryModuleRunningState`）、`SubscribeResult`（实际为 `IMVS_SubscribeResultEx`、`IMVS_PF_RegisterResultCallBack*`）。全量 53 条「流程执行」已在 TSV 标「执行链相关=是」，核心如下：

| 导出（序号） | 能力域 | 本仓承载 | 证据 |
|---|---|---|---|
| IMVS_ExecuteOnce (428) | 流程执行 | 已承载-同名seam | `NativeMethods.cs:222` |
| IMVS_ExecuteOnce_V30 (431) | 流程执行 | 已承载-同名seam | `NativeMethods.cs:261` |
| IMVS_ExecuteOnce4GlobalScript (429) | 流程执行 | 已承载-同名seam | `NativeMethods.cs:507` |
| IMVS_ContinousRunStart (405) | 流程执行 | 已承载-同名seam | `NativeMethods.cs:229` |
| IMVS_ContinousRunStart_V30 (407) | 流程执行 | 已承载-同名seam | `NativeMethods.cs:268` |
| IMVS_StopExecute / _V30 (693/695) | 流程执行 | 已承载-同名seam | `NativeMethods.cs:179/168` |
| IMVS_SubscribeResultEx (696) | 流程执行 | 已承载-同名seam | `NativeMethods.cs:156` |
| IMVS_PF_ExecuteOnce (550) | 流程执行 | 已承载-门面CS | `ImvsPlatformSDK_API.cs:52` → `SevPlatformHost.ExecuteAllProcedures()` |
| IMVS_PF_ExecuteOnce_V30 (553) | 流程执行 | 已承载-门面CS | `ImvsPlatformSDK_API.cs:58` → `SevPlatformHost.ExecuteProcedure(nProcessID)` |
| IMVS_PF_ContinousExecute / _V30 (543/544) | 流程执行 | 已承载-门面CS | `ImvsPlatformSDK_API.cs:64/70` |
| IMVS_PF_StopExecute / _V30 (620/621) | 流程执行 | 已承载-门面CS | `ImvsPlatformSDK_API.cs:76/82` |
| IMVS_PF_RegisterResultCallBack / _V32 (591/597) | 回调订阅→执行链 | 已承载-门面CS | `ImvsPlatformSDK_API.cs:18/33` |
| IMVS_PF_GetProcessWorkStatus (578) | 流程执行 | 已承载-同名seam | `NativeMethods.cs:853` |
| IMVS_QueryModuleRunningState (629) | 流程执行 | 已承载-同名seam | `NativeMethods.cs:1441` |
| **IMVS_SyncExecuteOne / _V30 (698/699)** | 流程执行 | **未承载** | `导出清单.txt:698/699`，三文件无同名 |
| IMVS_PF_ExecuteOnceEX_V30 (551) | 流程执行 | **挂起（返回不支持）** | `NativeMethods.cs:2654`，`:2661` 回 `NotSupported` |

### 4.1 执行链原厂语义（反编译，双向印证）

- 导出体 `IMVS_ExecuteOnce_V30`：`.testdata/rea/imvs6000-pseudocode/05346_180647860_IMVS_ExecuteOnce_V30.c:12-40`，先查句柄对象表（`:17` 比对 `puVar3[2]==param_1`），命中后 `:39` 调 `FUN_180670060(&DAT_180ca02d0,param_2,param_3)`；未命中回 `0xe0000006`（`:19/23/29/32/44`）。
- 客户端体 `CClientManager::PF_ExecuteOnce_V30`：`04934_180621140_FUN_180621140.c:29`（日志符号），`:64` 同样调 `FUN_180670060`。
- 服务端体 `CServerManager::SM_ExecuteOnce_V30`：`05825_180670060_FUN_180670060.c:25`（日志符号）；`:27` `param_2<1` 回 `-0x1fffffff`（入参校验）；`:40` `local_438=param_2`（流程 ID 落入命令 key）；`:42/46` 拼 `"%d-%u"` 或 `"%d-%u-%s"`；`:53` `FUN_1806c0160` 下发（即 `SendCommand`）。**执行路径唯一经服务端 SendCommand，无本地直调分支**。
- 本仓 seam 已把这条链改为「单进程本地直调 + 双进程远端」：`ImvsPlatformSDK_API.cs:58` → `SevPlatformHost.ExecuteProcedure`（R6 取证 `SevPlatformHost.cs:5798-5819`，本地 `:5817-5818` `ExecuteProcedureCore`，远端 `:5805-5815` `CommandExecuteOnce`）。**这是设计替换，非入口缺口**；但语义等价性（返回码、并发、结果缓存）仍须逐函数对照，属下一阶段工作。

---

## 5. 与迁移总表「209实现/0缺口/9挂起」的差异

- 总表（`服务完整迁移总计划…md:25`）自述基于「227导出」，实测 715，基数已错。
- 本次机械对照：C 导出 491 中已承载 261（含 20 挂起、12 门面、6 别名）、未承载 230；C++ 符号 224 全为等价实现。
- 「0 缺口」不成立：**C 导出中至少 230 个在本仓三文件无同名 seam/门面**（其中 154 个 `*ToolInstance` 有工具层 C# 等价线索但待补证，76 个变体入口无承载，见 TSV）。
- 「9 挂起」与本次机械检出的 **20 个显式返回不支持** 数量不符；20 条逐条证据见 §6，差额原因待与原口径制定者对账（口径可能只统计某子集）。

---

## 6. 挂起/显式返回不支持的 20 条（逐条证据）

| 序号 | 导出 | 证据（seam 行号 → 不支持返回行号） |
|---:|---|---|
| 397 | IMVS_CheckServerPasswordStatus | `NativeMethods.cs:3029` → `:3032` |
| 401 | IMVS_ClearModuleHistoryResult | `:1997` → `:2000` |
| 411 | IMVS_CtrlCallBackModuResult | `:348` → `:358` |
| 412 | IMVS_DataDecryptByDongle | `:2439` → `:2442` |
| 413 | IMVS_DataEncryptByDongle | `:2432` → `:2435` |
| 421 | IMVS_DeleteOneProcess | `:753` → `:759` |
| 451 | IMVS_GenerateFileToWindows | `:3125` → `:3128` |
| 467 | IMVS_GetCustomOutputSubscribeInfo | `:447` → `:460` |
| 468 | IMVS_GetDataForExportOperator | `:1521` → `:1526` |
| 470 | IMVS_GetDongleSeries | `:2481` → `:2484` |
| 475 | IMVS_GetEncryptionFromDongle | `:2425` → `:2428` |
| 497 | IMVS_GetParamList | `:1864` → `:1876` |
| 521 | IMVS_ImportModuleData | `:1555` → `:1583` |
| 534 | IMVS_ModifyServerPassword | `:3054` → `:3057` |
| 551 | IMVS_PF_ExecuteOnceEX_V30 | `:2654` → `:2661` |
| 566 | IMVS_PF_GetDongleAuthority | `:2802` → `:2805` |
| 607 | IMVS_PF_SetImageBufferNodeNum | `:2732` → `:2739` |
| 628 | IMVS_QueryModuleHistoryResult | `:1497` → `:1508` |
| 651 | IMVS_SetFilePathFromWindows | `:3109` → `:3112` |
| 682 | IMVS_SetServerPassword | `:3042` → `:3045` |

其中部分有原厂「空壳」证据支撑（如 `IMVS_CtrlCallBackModuResult` 原厂函数体仅 `return -0x1ffffff9`，见 `NativeMethods.cs:358` 注记引 `05300_180644f30:9`），属**有意复刻的挂起**；其余为「证据先行、不伪造成功」的显式降级，需区分对待，不可一概判为缺口。

---

## 7. 真实缺口数与建议

**结论**：本仓并非「209实现/0缺口」。按入口级机械口径：
- **真实入口缺口 = 230 个 C 导出**（154 `*ToolInstance` + 76 其他变体），需在工具层/门面层补证或补载；
- **挂起/降级 20 个**（入口在、语义未实现或有意复刻空壳）；
- **C++ 符号 224 个** 以 C# 托管类等价承载，非 P/Invoke 缺口，但需逐类做语义等价核验。

**建议（按优先级，均为后续任务，本次不改代码）**：
1. **正名基数**：将迁移总表 `…md:25` 的「227导出/209实现/0缺口/9挂起」订正为「715导出/261已承载/230入口缺口/20挂起/224 C++等价」，并声明 656+59 的口径。
2. **执行链优先**：对 `IMVS_SyncExecuteOne/_V30`（698/699，未承载）与 `IMVS_PF_ExecuteOnceEX_V30`（551，挂起）做原厂反编译取证，判定是否属客户+服务模式必备路径；补齐或书明豁免。
3. **变体入口清单化**：对 76 个 `_U/_V30/_V32` 等变体逐条确认是编码/版本差异还是独立语义，避免「同名 seam 已覆盖」的误判。
4. **工具层补证**：对 154 个 `*ToolInstance` 建立「C导出→tools/C# 工具」映射台账，证实等价则标等价、否则列缺口。
5. **挂起对账**：将本取证 20 条挂起与总表「9挂起」口径对账，明确哪些是原厂空壳复刻（豁免）、哪些是待实现（缺口）。
6. **语义对照**：入口齐备≠语义齐备。以 `IMVS_ExecuteOnce_V30` 为样板，对 53 条执行链导出逐条做「原厂伪代码 vs 本仓 seam 函数体」语义对照，输出返回码/并发/缓存差异表。

---

## 8. 产出与复核

- 逐导出对照表：`docs/05-框架架构/2026/12/15/取证-R5-PlatformSDK715对照.tsv`（715 数据行 + 1 表头；列：序号/导出名/符号类型/能力域/执行链相关/本仓承载状态/证据文件行号/备注）。
- 本报告：同目录 `取证-R5-PlatformSDK分类报告.md`。
- 复核方式：TSV 序号 = 导出清单行号；承载状态证据列给出 `文件:行号`，可直接跳转本仓文件核对；标注「待补证」处即当前无证据，不得据此认定已实现。
