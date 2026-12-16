# CiMVSWorkJob 能力映射证据表（2026-12-16 03:40）

> 用途：重写 CiMVSWorkJob 实现类的唯一依据。每条映射必须有本仓文件:行号证据，无证据者标 NotImplementedException。
> 原厂形态（R6b + FUN_18061fc10:46/47 铁证）：handler 从全局单例取能力对象 + 虚表槽调用，无 this 注入。

## 一、原厂证据
- 全局服务端对象 `0x1808F6AF0`：`FUN_180616650` 初始化；`FUN_180624fb0`(921行) 只填配置项（超时15000/60000、重试99、消息队列+0x7fc10），**不持有业务能力**。
- handler（LoadSolution `FUN_18061fc10:46`）：`FUN_1805a8000(0x180879460, ...)` 从**全局单例 `0x180879460`** 取对象，`:47` 调虚表槽 `+0x20`。
- 结论：能力持有 = **全局单例 + 虚表槽**；禁止注入接口（ISolutionBackend/IExecutionBackend/IParamBackend 均为无证据自研，废弃）。

## 二、本仓全局能力入口（对应原厂 0x180879460）
- `SevPlatformHostBackend.Engine`（SevPlatformHostBackend.cs:657）：`public static ISevPlatformHostBackend Engine => _engine;`，注释"进程内唯一，无外部注入入口"。**这是本仓的主能力单例**，127个方法。
- `SevSolution.Instance`（SevSolution.cs:723）：方案单例。
- `SevEngineWorld.Instance`（SevEngineWorld.cs:177）：引擎单例（internal）。

## 三、命令 → 本仓能力映射（逐条要有证据）

### 3.1 有真实能力，可实现（方法在 ISevPlatformHostBackend，已 grep 确认）
方案类：TrySaveSolution/TryLoadSolution/TryCloseSolution/TryGetSolutionPath/TryGetSolutionVersion/TryLightSaveSolution
参数类：GetParamValue/SetParamValue/GetUIParam/SetUIParam/ClearUIParams/DeleteUIParam/GetObjectLimits
节点类：TryAddModule/TryAddServerModule/TryCreateServerModule/TryGetNode/DeleteNode/ConnectModules/DisconnectModules/GetModuleConnects/TryAddDynamicParam/TryDeleteDynamicParam/TryGetAllDynamicParam/TryGetDynamicParamRelations/TryAddDynamicParamRelation/TryDeleteDynamicParamRelation/TryModifyDynamicParam/TryCopyModuleParams/TryClearModuleResults/TryRenameModuleInput/TryGetProcStopOnNg/TrySetProcStopOnNg
执行类：TryExecuteProcedure/GetProcedureIds/IsProcedureRunning/GetContinuousInterval(见3.2)
全局变量类：GetBindGlobalVarParam 相关（需在 backend 接口逐条 grep 确认）

### 3.2 能力存在但无全局入口 —— 留缺口，禁止硬接
连续运行/停止/间隔 7 项：
- `ProcessManager.ContinousRunStart/StopExecute/SetContinousRunInterval/GetContinousRunInterval`（ProcessManager.cs:389/411/422/434）
- ProcessManager 实例在 `ServerSDKManager.mProcessManager`（ServerSDKManager.cs:28/74），而 ServerSDKManager **不是静态单例**，无全局访问入口。
- 裁决：**这7项标 NotImplementedException（待补证：本仓缺全局能力入口）**，禁止像 S2 那样臆造 `IExecutionBackend.ContinousRunStart` 等方法。

### 3.3 报文解析
- 队员写的报文解析逻辑（路径\t密码两段、命令号分段）保留，但需注明"按本仓 SevPlatformFrameCodec 约定，原厂 5 段报文差异待补证"。

## 四、重写规格
- 单一类 `CiMVSWorkJob : ICiMVSWorkJob`，放 `framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/`（与全局能力入口同工程，对应原厂同 DLL）。
- 构造函数**不接受后端注入**；方法体直接 `SevPlatformHostBackend.Engine.Xxx(...)`。
- 只实现 §3.1 确认有能力的命令；§3.2 及其余抛 `NotImplementedException("待补证：...")`。
- 编译验证：`dotnet build framework/SunEyeVision.PlatformSDKCS/SunEyeVision.PlatformSDKCS.csproj -c Release`（SDK 11.0.101 已恢复）。
