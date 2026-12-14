# §7.3 DLL 对照 + §7.4 SDK 遗留 · 只读取证报告

> 取证队员 general-purpose-4；本轮只读，未改任何产品码/文档正文，未跑构建，未 commit。
> 判定口径：原厂唯一基线；绿=逐行一致；绿*=C++→C#/跨代适配合理偏差（需证据）；本产品新增需列证据放行；红=能力缺失/自研。
> 取证顺序：统一库 `E:\逆向证据库\analysis\` → `.testdata\rea\` → `docs/07-工具逆向/`；DLL 实体直接取 `C:\Program Files\VisionMaster4.4.0\Applications\myLibs\` 与 `.testdata/proxy/`。
> 对照矩阵：`docs/05-框架架构/2026/12/11/框架全层迁移举证清单矩阵-20261211-154200.html:164-165,169,199`（标"部分"/"本仓多出→R4"的悬空项）。

---

## 一、§7.3 平台服务层 DLL 差异逐项结论表

取证方法：用 `ilspycmd 11.2.0.10050` 导出两程序集的 `-l c/i/s/d/e`（类型清单）、`--dump-table MethodDef`（方法数）、`--list-resources`（资源清单），归一化命名空间后做集合差；与原厂反编译件、逐件审计表、csproj 编译开关三方交叉。

| 原厂 DLL | 本仓 DLL | 矩阵状态 | 类型数(原/本) | 方法数(原/本) | 资源数(原/本) | 结论 |
|---|---|---|---:|---:|---:|---|
| `VM.Framework.Container.dll` 324KB（实体 331264 B） | `SunEyeVision.Framework.Container.dll` 218KB（Release 224256 B） | 部分 | 491 / 302 | 2474 / 1596 | — | **绿\***（跨代适配合理精简 + 第三方来源），非未迁完 |
| `GateWayFrameworkMain.dll` 536KB（`.testdata/proxy/` 548352 B） | `SunEyeVision.GateWay.FrameworkMain.dll` 298KB（Release 306688 B） | 部分 | 32 / 32 | 225 / 225 | 107 / 107 | **绿\***（逐行一致），体积差为资源/编译产物差异 |

### 1.1 `VM.Framework.Container.dll`（324KB→218KB）：绿\*，差异全部来自被主动排除的拦截子系统

**差集清单（227 项，原厂有、本仓无）**：全部落在 `SunEyeVision.Framework.Container.Interception*`，无一项为核心容器能力。按命名空间归类（明细存 `.tmp/vm_container_types_norm.txt`）：

| 子系统 | 缺失类型数 | 说明 |
|---|---:|---|
| `Interception.Interceptors.TypeInterceptors` | 41 | 类型拦截代码生成器/代理方法 |
| `Interception.PolicyInjection.MatchingRules` | 26 | 策略注入匹配规则 |
| `Interception.Interceptors.InstanceInterceptors` | 25 | `InterceptingRealProxy`/透明代理 |
| `Interception.ContainerIntegration`(+ObjectBuilder/Selection) | 29 | 拦截策略集成 |
| `Interception.PolicyInjection.Pipeline`/`Policies` | 27 | 策略注入管线 |
| `Interception.Utilities`/`InterceptionBehaviors`/其它 | 余下 | 工具类 + 编译器生成闭包 |

**根因证据（三重锁定）**：
1. 编译开关：`framework/SunEyeVision.Framework.Container/SunEyeVision.Framework.Container.csproj:17-20` 的 `<Compile Remove="Sev.Framework.Container.Interception*\**" />`，注释明确"拦截子系统依赖 .NET Remoting（RealProxy/IMessage/ContextBoundObject），.NET Core 起整体移除；本产品不使用透明代理拦截"。110 个 Interception 源文件**在仓库里**（`framework/SunEyeVision.Framework.Container/Sev.Framework.Container.Interception*/`，含 `InterceptingRealProxy.cs:4-6` 的 `System.Runtime.Remoting.*`），是主动不编入，不是没迁。
2. 消费者证据：`controls/SunEyeVision.Controls.Interface/SevControls.Interface/Ioc.cs:72-84` 对 behavior 参数直接 `throw new NotSupportedException("AOP 行为注入依赖 .NET Remoting 拦截，本版本不支持。")`——本产品零消费者、显式拒绝。
3. 第三方来源：`.tmp/yellow_evidence_report.md:50`（Y4 已证实）——`UnityContainer.cs:11-25` 明示 `SunEyeVision.Framework.Container.*` 为完整 Unity IoC 容器移植（第三方 Unity 开源实现），原厂 decompiled 与工具反编译均无同名类 → 非原厂闭源件、非"能照抄没抄"。

**逐行对照**：`docs/05-框架架构/2026/12/06/托管外围逐件审计表-T10c-20261206-223000.tsv:7` 记 258/17527 vs 259/17548 判"一致"，-1=AssemblyInfo，行差 21 为改名。

**判定**：差异是"第三方 Unity 容器来源（Y4 已证实）+ .NET Framework→.NET10 跨代适配（Remoting 移除、零消费者拦截子系统主动排除）"，属绿*合理精简。体积差 106KB 即 227 个拦截/闭包类型。**可从"部分"转绿\***。列清单如上，无需主对话裁决（若要 100% 类型对齐则需重新实现 Remoting 拦截，与本产品形态冲突，不建议）。

### 1.2 `GateWayFrameworkMain.dll`（536KB→298KB）：绿\*，逐行/类型/方法/资源全对齐

| 检查维度 | 结果 |
|---|---|
| 类型清单 | 原厂 32 = 本仓 32，一一对应；仅 2 个编译器闭包序号漂移（`MainArea+<>c__DisplayClass65_0→66_0`、`74_0→75_0`），为 Sev→VM 改名引起的 IL 序号变化 |
| 方法数 | 原厂 225 = 本仓 225，完全一致 |
| 资源清单 | 原厂 107 = 本仓 107，仅 1 项差：原厂 `logo_vm.png` → 本仓 `btn_normal.png`（品牌图标替换） |
| 逐行对照 | `...T10c...tsv:33` 记 22/1547 vs 23/1588 判"一致"，-1=AssemblyInfo |

体积差 238KB 来自 BAML/PNG 资源编码与 .NET10 编译产物差异（`docs/07-工具逆向/decompiled/Managed/GateWayFrameworkMain` 对应本仓 `framework/SunEyeVision.GateWay.FrameworkMain/`），**非能力缺失、非未迁完成员**。

**判定**：**从"部分"转绿\***，无需主对话裁决。

### 1.3 `PlatformClient/PlatformProtocol/Contracts.dll`（矩阵:169 标"本仓多出→R4"）：三分裁决

| DLL | 实体大小 | 定性 | 证据 | 建议 |
|---|---:|---|---|---|
| `SunEyeVision.Contracts.dll` | 5120 B | **本产品合理分层，放行** | `contracts/SunEyeVision.Contracts/SunEyeVision.Contracts.csproj` 注释"只有声明与接口，不依赖 WPF/宿主/工具"；`docs/SDK/README.md:13-15` 二次开发只引用 Contracts + PlatformSDKCS；R4 已裁决 SDK 独立发布（矩阵:167） | 转"本产品新增·放行" |
| `SunEyeVision.PlatformClient.dll` | 115712 B（≈119KB） | **僵尸构建残留，非能力/非分层** | `.workbuddy/memory/2026-12-10.md:181,186`：commit `1f0fbb249` 已删源码，无源码无引用，已隔离到 `.builds/quarantine/20261210-zombie-process-dirs/SunEyeVision.PlatformClient`；当前 `SunEyeVision.slnx` 与源码树零引用 | **标红建议清理**，不能作为能力放行；与 R4 SDK 独立发布无关 |
| `SunEyeVision.PlatformProtocol.dll` | 15360 B（≈16KB） | **僵尸构建残留，非能力/非分层** | 同上（随 PlatformClient 一并清理）；全仓仅 `artifacts/Debug/` 有残留产物，`Release/` 已清 | 同上 |

**结论**：矩阵该行把三者混记为一类"本仓多出→R4"不准确。Contracts.dll 可放行；PlatformClient/PlatformProtocol 是构建残留，需从对照表移除并清理，不应占用 R4 SDK 裁决口径。**需主对话裁决**：是否确认将僵尸 DLL 从矩阵删除（本轮不改文档）。

---

## 二、§7.4 SDK 遗留三项结论

上游记载：`docs/05-框架架构/2026/12/11/框架全层迁移举证清单矩阵-20261211-154200.html:99,199`、`.workbuddy/sdk_api_coverage.md:339-348`、`docs/SDK/README.md:13-18`。

### 2.1 Min/Max 元数据不在公开面 —— 不影响"与原厂能力一一对应"，可保留（标黄于运行时数据，非接口缺失）

- 原厂对应项：公开头文件 `C:\Program Files\VisionMaster4.4.0\Development\V4.x\Includes\iMVS-6000PlatformSDKC.h` 对 Min/Max/Upper/Lower grep **零命中**（`iMVS-6000PlatformSDKC.h:338/465` 的 `IMVS_PF_SetParamValue_L/SetParamList_L` 只声明签名，不含上下限元数据）；该元数据来自模块页签 XML，属运行时数据，不在 SDK 导出/声明公开面。`.tmp/yellow_evidence_report.md:54` 另记 `Includes/Algorithms/*.h` 全库缺失。
- 本仓：`ServerSDKAPI.cs:412` 已补批量写参判断上下限入口，数据类型与批次约束已落地；数值上下限校验未做等价（`.workbuddy/sdk_api_coverage.md:341`）。
- 判定：**接口面一一对应成立**（312 表按导出/声明计数，原厂公开面本就不含 Min/Max），保留理由充分。差异是"运行时数据未进入公开面"，不是能力缺失。**不阻塞绿**，但若要行为等价需补模块 XML Min/Max 读取（超出本轮边界）→ **需主对话裁决**是否把"数值校验等价"列入验收要求。

### 2.2 `BaseInterface.ISevException` 暂留 —— 不影响"与原厂一一对应"，但影响 SDK 发布依赖收敛，需修复/裁决

- 原厂对应项：原厂是 C++ SDK（错误码制），无 C# 契约接口，`ISevException` 是本仓 C# 侧抽象，**原厂无同名面**，不存在"与原厂一一对应"缺失。
- 本仓：`framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/SevCoreException.cs:13` 双实现 `SunEyeVision.Contracts.ISevException` + `SunEyeVision.Controls.BaseInterface.ISevException`；暂留原因见 `docs/SDK/Documentations/API-Reference.md:34`——`framework/SunEyeVision.Core/Sev.Core/SevSolution.cs:4039` 与 `controls/SunEyeVision.GlobalScriptUI/SunEyeVision.GlobalScriptUI/MainWindow.xaml.cs:707` 仍按旧接口接收，本轮禁改 Core/controls（强移除会全量构建 2×CS1503）。
- **关键遗留**：`framework/SunEyeVision.PlatformSDKCS/SunEyeVision.PlatformSDKCS.csproj:53` 仍 `ProjectReference` 到 `SunEyeVision.Controls.BaseInterface`，导致 `SunEyeVision.PlatformSDKCS.dll` 传递依赖 `SunEyeVision.Controls.BaseInterface.dll`；而 `docs/SDK/Libraries/README.md:5-14` 的发布清单**未列该 DLL**。→ 外部工程按清单取 DLL 会缺依赖。
- 判定：**不影响与原厂能力一一对应**；**但需修复**——① 允许改 Core/controls 时把两个调用点签名迁到 `Contracts.ISevException`，再删 dual-implement 与 csproj:53；② 在此之前，**SDK 发布清单必须补 `SunEyeVision.Controls.BaseInterface.dll`**，否则"仅凭发布 DLL"跑不通。**需主对话裁决**（改 Core/controls 边界，或仅补发布清单兜底）。

### 2.3 "外部工程仅凭发布 DLL 跑通 CreateHandle→Load→Execute→回调"实机验收 —— 接口面/样例代码具备条件，但发布产物目录为空，尚不具备实机条件（本轮不实际跑）

**样例与接口面核对（均已具备）**：

| 环节 | 样例调用（`docs/SDK/Samples/CSharp/MinimalWorkflow/Program.cs`） | 实际签名证据 | 结论 |
|---|---|---|---|
| CreateHandle | `IMVS_PF_CreateHandle(ref handle)` | `framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/ServerSDKAPI.cs:1797`（第2参有默认值） | ✅ |
| RegisterCallback | `IMVS_RegisterOutputPlatformInfoCallBack(handle, _callback, IntPtr.Zero)` | `ServerSDKAPI.cs:72`；委托 `delegateOutputCallBack.cs:10` | ✅ |
| LoadSolution | `IMVS_LoadSolution(handle, solutionPath, string.Empty)` | `ServerSDKAPI.cs:341`（后两 bool 有默认值） | ✅ |
| Execute | `IMVS_ExecuteOnce_V30(handle, processId, null, false)` | `ServerSDKAPI.cs:190` | ✅ |
| 回调 | `_callback` 静态字段保活到 DestroyHandle 之后 | 样例注释 + `CSevObjectBase.cs:609` | ✅ |
| DestroyHandle | `IMVS_PF_DestroyHandle(handle)` | `ServerSDKAPI.cs:60` | ✅ |

**还差什么（实机验收前置条件）**：
1. **发布产物缺失**：`MinimalWorkflow.csproj` 的 HintPath `../../../Libraries/win-x64/` 解析为 `docs/SDK/Libraries/win-x64/`，该目录**只有 README.md，无任何 DLL**（已核实）。样例当前无法编译。需按 `docs/SDK/README.md:24-28` 发布步骤 build 并把 8 个依赖 DLL 拷入。
2. **依赖清单漏项**：见 2.2，`SunEyeVision.Controls.BaseInterface.dll` 未列入 `Libraries/README.md`，需补。
3. **测试数据**：需一份有效方案文件 + 合法流程 ID 作为 argv（样例 `args[0]/args[1]`）。
4. **宿主/后端**：链路依赖 `SevPlatformHost`/Backend 运行时，需确认外部工程启动时同进程/伴随进程的宿主形态可用。
5. **回调结果验证**：样例只打印 `pInfo` 指针，未解析 `IMVS_PF_OUTPUT_PLATFORM_INFO` 内容；实机验收需一份有输出的方案确认回调真实触达。

**结论**：样例/接口面**已具备实机验收的代码条件**；但因发布 DLL 未落盘（且依赖清单漏项），**尚不具备"仅凭发布 DLL"的实机条件**。本轮按边界不跑构建、不实机，仅说明缺口；实机验收结论记"待主对话安排。

---

## 三、总结：可从"部分/悬空"转绿\*/放行 vs 需主对话裁决

| 项 | 可转绿\*/放行 | 需主对话裁决 |
|---|---|---|
| `VM.Framework.Container.dll` | ✅ 转绿\*（第三方 Unity + Remoting 跨代排除，227 类型全为 Interception） | 否（若要 100% 类型对齐需重实现 Remoting，与形态冲突，不建议） |
| `GateWayFrameworkMain.dll` | ✅ 转绿\*（32 类型/225 方法/107 资源全对齐） | 否 |
| `SunEyeVision.Contracts.dll` | ✅ 本产品新增放行（R4 SDK 独立发布，契约层无外部依赖） | 否 |
| `PlatformClient/PlatformProtocol.dll` | ❌ 不可能是能力 | 是：确认从矩阵移除并清理僵尸残留 |
| Min/Max 元数据 | ✅ 接口一一对应不受影响，可保留 | 是：是否把"数值上下限行为等价"列入验收 |
| `BaseInterface.ISevException` | ✅ 与原厂一一对应不受影响 | 是：改 Core/controls 迁移调用点，或至少补 `BaseInterface.dll` 到发布清单 |
| 实机 CreateHandle→…→回调 | ✅ 样例/接口面具备代码条件 | 是：安排发布 DLL 落盘 + 测试数据 + 实机跑通验收 |

### 产物文件
- 本报告：`.tmp/sdk_dll_diff_report.md`
- 取证中间数据：`.tmp/vm_container_types.txt` / `.tmp/ours_container_types.txt` / `.tmp/vm_container_types_norm.txt` / `.tmp/ours_container_types_norm.txt` / `.tmp/vm_gateway_types.txt` / `.tmp/ours_gateway_types.txt` / `.tmp/vm_gw_res.txt` / `.tmp/ours_gw_res.txt`（均只写 `.tmp/`）
