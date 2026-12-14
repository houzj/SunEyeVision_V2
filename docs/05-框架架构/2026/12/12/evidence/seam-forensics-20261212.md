# 接缝层 S1-S8 复核取证底稿 — 2026-12-12 01:41

> 只读取证，未改任何产品码（.cs/.xaml/.csproj）、未改框架层矩阵、未跑 build、未 commit。
> 对照底稿：`docs/collaboration/handoff/层间接缝对照取证-20261211.md`（11:04 快照，52 行）。
> 现行框架矩阵：`docs/05-框架架构/2026/12/11/框架全层迁移举证清单矩阵-20261211-154200.md` + 同名 `.html` §3 F1-F18。

## A. 本轮最重要的三项变化（相对 11:04 底稿）

### A1. F2 结果固化快照已落地——底稿「偏差2 S3 结果固化时机」已消除

底稿说 `BuildResultRecord` 在 `SevExecutionEngine.cs:488` 回读 `io.Value` 端口现值（读端副作用会污染结果）。复核当前代码：

- `SevExecutionEngine.cs:447`：`foreach ((SevIO io, object[] values) in module.ResultWrites)` —— 遍历**写入时固化值快照**。
- `SevExecutionEngine.cs:504-505`：`BuildResultItem(string ioName, string typeName, object[] publishedValues, …)`，值来自 `publishedValues`，**不再回读 `io.Value`**。:496-498 注释写明「不再回读 io.Value 现值——端口现值属于上一轮回调写入」。
- `SevModule.cs:4129`：`executionResultWrites` 由 `List<SevIO>` 改为 `List<(SevIO Io, object[] Values)>`；`:4156-4172` `PublishOutputValue` 只做类型规整 + 存 `(端口, 固化值)` 快照，**不再 `io.Value = values`、不再 `InvokeValueChangedEvent()`**（git diff 可证）。
- `SevExecutionEngine.cs:267`：`module.BeginResultExecution()` 每轮清空快照（等价原厂每次执行新建 CSingleModuleRst，02708/02743）。
- git blame：上述改动为 12-05 `ac9571ebd` + 12-12 未提交工作树（"固化时机＝写入时"注释）；底稿 11:04 所述 `:488 端口现值` 已不存在。

结论：出0=0 的第三分叉（结果记录取端口现值）已由 F2 修复，对齐原厂 02743「写入即固化」。

### A2. 回灌入口归一为 SDK 事件，双订阅者全部触发

- `SevExecutionEngine.cs:425-428`：`SevResultDispatcher.EnqueueModuleResult(…, () => ServerSDKManager.serverSDKManager.mModuleManager.RaiseModuleResultCallBack(record))`。
- 底稿时期是直调 `SevSolution.MModuleManager_OnModuleResultCallBack(record)`，导致参数页 ShellRun 订阅者不触发；现改走 SDK 事件（框架矩阵 F2「Raise 订阅者=2」、F4「白名单」印证）。
- `TempSevSolution.cs:19` 与 `controls/SunEyeVision.XmlUi/ModuleControls/Shell/ShellRun.xaml.cs:454` 均订阅 `OnModuleResultCallBack`，:772-776 → `GetRealResult` :793-847。

结论：出0 第一分叉（执行线程直写 vs 只由回调写）已消除——端口值唯一写入者是回调链（`SevSolution.SetValue` → `SevIO.SetValueFromServer`）。

### A3. S6 原厂托管侧证据从「不足」补齐（四路径命中）

底稿说 `UserGlobalScript`/`m_operateHandle`/`DefaultExecuteProcess`「analysis/decompiled 与 legacy Managed 均无」。本轮四路径查全：

- 路径②本机 SDK：`C:\Program Files\VisionMaster4.4.0\Applications\GlobalScript\GlobalUserScript\UserGlobalScript.cs`（Process→`DefaultExecuteProcess()`）；`Applications\GlobalScript\GlobalScript.txt`（注释「Single run, each flow execute once」）；`Applications\GlobalScript\VM.GlobalScript.Methods.dll`。
- 路径③仓内反编译：`docs/07-工具逆向/decompiled/Managed/VM.GlobalScript.Project/GlobalUserScript/UserGlobalScript.cs:15,19`（`m_operateHandle == IntPtr.Zero`、`DefaultExecuteProcess()`）；`Methods/VM.GlobalScript.Methods/UserGlobalMethods.cs:72-112`（`DefaultExecuteProcess`：单次走 `IMVS_PF_ExecuteOnce_CS`、连续走 `IMVS_PF_ContinousExecute_CS`）；`Methods/UserGlobalScript.cs:16-26`（Process 驱动多流程）；`Methods/VM.GlobalScript.Methods/PlatformSdkFunction.cs:15`（`m_operateHandle` 字段）。
- 路径①统一库：`E:\逆向证据库\analysis\`（可达，含 decompiled/）未见独立 GlobalScript 反编译分区，但路径②③已足够。
- 本仓对齐：`framework/SunEyeVision.GlobalScript/SevGlobalScriptHost.cs:21/42/48/60`（Start/RunOnce/StartContinuous/SetParams 对应原厂 `IMVS_*4GlobalScript` 命令）；`SevExecutionEngine.cs:313-340` `ExecuteSolutionOnce`（每流程一次，对齐 DefaultExecuteProcess 单次语义）。

结论：偏差5 由「原厂证据不足」转绿。

## B. 偏差6（ShellModule.dll 原生伪代码缺位）四路径零命中记录

原厂引用 `CMyAlgorithmManager::Process @0x180016860`（`tools/SunEyeVision.Tool.ShellModule/ShellModuleModule.cs:131-133` 注释）的**原生伪代码**本轮仍未找到：

1. **路径①** `E:\逆向证据库\analysis\`：可达；`analysis/decompiled/` 分区清单（Apps.*/VM.*/iMVS-6000PlatformSDKCS.PublicAudit 等）无 ShellModule；`grep -rln 180016860` / `CMyAlgorithmManager` 零命中。
2. **路径②** `C:\Program Files\VisionMaster4.4.0\`：`Applications\Module(sp)\x64\Logic\ShellModule\` 有 `ShellModule.dll` / `ShellModuleCLR.dll` 二进制，但**无原生反编译 .c 源码**；`Development\V4.x\ComControls\Assembly\...` 同为二进制。
3. **路径③** `.testdata\rea\` + `docs/07-工具逆向/decompiled` + `docs/07-工具逆向/native`：native 分区仅 ImageSourceModule / GlobalVariableModule / ModuleFrame / PlatformManager / SMQComm / schcommunication / iMVS-6000PlatformSDK；`grep 180016860` 命中的 `CMyAlgorithmManager` 均为 `SetParam`(0x1800145f0, ImageSourceModule) 或 `GlobalVariableModule` 函数，**非 Process**。
4. **路径④别名** Hik*/Vm* 全组合：仅 `.tmp/t114-decomp/ShellClr/ShellModuleCLR/ShellModule.cs:267-285` 有**托管** ShellModuleCLR.dll 反编译（`OnProcess`：:278 `SetIntValue("ModuStatus",1)` 成功、:284 `ModuStatus 0` 失败），使用 `Hik.Script.Methods/Hik.Script.Support` 别名——但位于 **.tmp 临时区（非正式区）且为托管实现，不是原生 0x180016860 伪代码**。

结论：原生伪代码仍缺位 → 黄。`ModuStatus=1 成功` 语义有托管反编译旁证（临时区），但不足以把原生证据判绿；建议正式入库 `ShellModule.dll` 原生反编译后回核。

## C. 未随框架迁移修复的等价改造（绿*，有证据）

### C1. 偏差1 S4 执行号推进时机 + 写前清补丁

- `SevExecutionEngine.cs:264`（blame 12-03 `e0a8dbbd`）仍在执行开始推进 `module.ExecuteCount = context.ExecuteCount`；:258-263 注释说明单进程工具经 `SevIO.GetValue` 按「模块执行号==端口执行号」取上游值，执行开始必须推进。
- 原厂清空判据 `SevSolution.cs:5031`（`module.ExecuteCount != result.nExecuteCount`）因两侧相等不命中 → `SevIO.cs:1216-1248 SetValueFromServer` 写前清 `_valueList.Clear()`（:1223）按替换语义落库。
- `SevSolution.cs:5030` 注释「执行开始不得推进子模块执行号」与实际 :264 矛盾（注释瑕疵，记录不改码）；`SetValue<T>`（SevIO.cs:1186-1214）在 `_valueList.Count != 0` 时 Add 累积，故写前清仍必要。
- 风险已收敛：F2 后结果值写入时固化 + 端口唯一写入者是回调，权威值不再依赖执行线程/回调竞态。判定绿*（等价有证据）。

### C2. 偏差3 S7 引擎侧不承载结果值

- `framework/SunEyeVision.Core/Sev.Core/SevEngineWorld.cs:12-59` `SevEnginePort` 仅声明（Name/TypeName/IsForce/IsPrefer/ExtraData/Children/Relate/Ready），无 Value；`:353-360 FillPorts` 按模块 XML 灌声明；调用点 `SevSolutionFileStore.cs:879`。
- 本仓执行取值全靠 `SevModule` 端口 + 执行号匹配（`SevIO.cs:981-1011 GetValue`，计数失配 :983-990 拒绝）。
- 但 F1 已消除根因：`SevCorePlatformBackend.cs:1739-1786` 单进程重建 RelateIO 关系表（常量订阅构造 SevConstantIO + ApplyPortRelation），框架矩阵 F1「日志固化 %out0% 值=[10]，用户确认现在都有值了」。F10 用户裁定单进程（RemoteBusiness=0）。判定绿*（等价适配有证据）。

## D. 已补齐的等价改造（绿）

### D1. 偏差4 S1 参数页预编译链精简

- `framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/ShellScriptVarItem.cs:1682` `CompileShellCode()` → :1689 `SetParamUnit()` → :1700 `WriteBinaryParam(module, CompileTriggerKey, ShellContent)`（:1765 `SetShellContent`）→ :1745-1762 `WaitCompileResult` 轮询（:1768 `CompilePollCount => 12`、:1771 `CompilePollIntervalMilliseconds => 500`）→ :1712-1742 `IsCompileResultOK` 首行判据。
- `ButtonSelecter_Shell.cs`（95 行）现有 `CompileShellCode(out bool)` / `ExecuteFunction`，原厂 `ButtonSelecter_Shell.cs:429` 注释在 `ShellScriptVarItem.cs:1046,1696` 保留。12×500ms 轮询确认保留 → 绿。

## E. 出0 数据流五步 + 三分叉现状

- 步骤1：`ShellModuleModule.cs:119-121` bridge → `WriteOutputValue` :196-228 → `PublishOutputValue`（SevModule.cs:4156-4172，现只固化快照，不直写端口）。
- 步骤2：`:403-405` `BuildResultRecord` → `Cache.Add`；`:447/:504` 取固化值（F2 修复）。
- 步骤3：`:425-428` Dispatcher 独立线程 → SDK 事件 → 双订阅者（F2 归一）。
- 步骤4：`SevSolution.cs:5008-5112 SetValue`，清空判据 :5027-5041、写值 :5049 `SetValueFromServer`、EnqueueForCallBack :5098；`SevIO.cs:1223` 写前清仍在。
- 步骤5：`ShellRun.xaml.cs:454` 订阅 → :793-847 `GetRealResult` → `ShellVariableResultHelper.cs:356 GetIOResultByCallBack` → UI 显示。
- 分叉1（直写 vs 回调）：已消除（A2）。分叉2（执行号时机）：仍等价（C1）。分叉3（结果取端口现值）：已消除（A1/F2）。

## F. 原厂/本仓对照证据索引（file:line）

| 接缝 | 原厂证据 | 本仓证据 |
|---|---|---|
| S1 | legacy decompiled `ShellRun.xaml.cs:441,800-845`；`ButtonSelecter_Shell.cs:365-380,429`；`ShellDynamicIO.cs:117` | XmlUi `ShellRun.xaml.cs:454,772-776,793-847`；`ShellVariableResultHelper.cs:356`；`ButtonSelecter_Shell.cs`(95行)；`ShellScriptVarItem.cs:1682-1771` |
| S2 | `ModuleParam.cs:164`；`VM.PlatformSDKCS/ModuleManager.cs:571-574`；`CModuleParamBase.cs:33-35`；native `imagesource/0x1800145f0.c` | `Sev.Core/ModuleParam.cs:164`；`PlatformSDKCS/ModuleManager.cs:740-743`；`CModuleParamBase.cs:23,46-55`；`SevCorePlatformBackend.cs:2090-2103` |
| S3 | `moduleframe/02859_180100090.c:612-655`；`03276_180131220_VM_M_SetInt.c`；`02708_1800f4900.c`、`02743_1800f9c80.c` | `SevExecutionEngine.cs:256-306`；`ShellModuleModule.cs:83-149`；`SevModule.cs:4129,4156-4172` |
| S4 | `VM.Core/VmSolution.cs:4191-4343`（legacy decompiled）；native 2065 分发 | `SevExecutionEngine.cs:367-429,438-493`；`SevModuleResultCache.cs`；`SevResultDispatcher.cs`；`SevSolution.cs:4962-4997,5008-5112`；`TempSevSolution.cs:19` |
| S5 | `imvs6000/05329_1806467b0_IMVS_LoadSolution.c`；`VmSolution.cs:2937` | `SevSolutionFileStore.cs:432,531-534,879`；`SevEngineWorld.cs:353-360` |
| S6 | SDK `Applications/GlobalScript/GlobalUserScript/UserGlobalScript.cs` + `GlobalScript.txt`；decompiled `UserGlobalMethods.cs:72-112`、`UserGlobalScript.cs:15,19` | `SevGlobalScriptHost.cs:21,42,48,60`；`SevExecutionEngine.cs:313-340` |
| S7 | `CModuleParamBase.cs:33-35`（句柄投影）；README 服务端引擎/原生算法跨进程 | `SevModule.cs` + `SevEngineWorld.cs:12-59,353-360`；`SevCorePlatformBackend.cs:1739-1786,2090-2103`；`SevIO.cs:981-1011` |
| S8 | `exports-ledger.tsv:2`（VM_M_GetParamValue 族）；`ButtonSelecter_Shell.cs:373` | `ShellModuleModule.cs:86-87,104-107,342-344,354,377-406` |
