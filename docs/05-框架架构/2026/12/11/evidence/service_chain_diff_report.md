# 服务链路三处未编号差异 · 取证与定性报告

> 范围：迁移矩阵 §7.2 五环节对照中三处标差异但未进红项台账的底层项。
> 判定口径：原厂唯一基线；绿*=C++→C#/跨代/用户裁定合理偏差（须有证据）；红=能照抄却换实现/简化/自研。
> 取证顺序：统一库 `E:\逆向证据库\analysis\` → `.testdata/rea\` → `docs/07-工具逆向/`。
> 边界：只读取证，未改任何代码（三处均可定性，无需改 native 映射/常量）。

## 一、三处逐项定性表

| # | 环节 | 原厂证据（file:line） | 本仓位置 | 结论 | 理由 |
|---|---|---|---|---|---|
| 1 | 句柄 | 托管层二值：`E:\逆向证据库\analysis\decompiled\VM.PlatformSDKCS.Audit\VM.PlatformSDKCS\CVmObjectBase.cs:434-446`（StartServerByExe=1→nHandleType=1，否则 0）；**native 基线四值**：`.testdata/rea/imvs6000-pseudocode/04951_1806225d0_FUN_1806225d0.c:47-173`（1=GetTcpFreePort+SM_Init 自起服务端，:114-137；2=FUN_1806165e0+FUN_180621a30 连远端，:114-136；3=WSAStartup+SM_Init，:138-147；else(0)=本地 SM_Init，:148-173）；GlobalScript 实际用值 2：`docs/07-工具逆向/decompiled/Managed/VM.GlobalScript.Project/Methods/VM.GlobalScript.Methods/PlatformSdkFunction.cs:109` | `framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/SevPlatformHost.cs:268-352`（:277-316 类型 2/3 连远端；:317-338 类型 1 自起监听；:339-351 类型 0 本地）；入口 `CSevObjectBase.cs:544-563` | **绿*** | "0/1 二值"是原厂**上层托管封装**（Form1/CVmObjectBase 按 StartServerByExe 开关）的取值，不是 SDK native 基线。native `CM_CreateHandle` 真实语义为 0/1/2/3 四分支，本仓逐分支对齐（含 2/3 复用远端连接、1 自起服务端、0 本地），句柄常量化+显式建句柄是托管 SDK 初始化时机适配（原厂在静态构造隐式完成）。语义无偏差，属 C++→C# 承载方式适配，需证据已满足。 |
| 2 | 执行 | `IMVS_ExecuteOnce_V30` 导出 `.testdata/rea/imvs6000-pseudocode/05346_180647860_IMVS_ExecuteOnce_V30.c:2-11`；客户端体 `04934_180621140_FUN_180621140.c:29-81`；服务端体 `05825_180670060_FUN_180670060.c:25-70`（SM_ExecuteOnce_V30）。**1003=0x3eb**：`.testdata/rea/platformmanager-pseudocode/02119_180602df0_FUN_180602df0.c:12357` case 0x3eb。**1013=0x3f5** 原厂语义=单模块自执行 SM_SelfExecuteOneModule：同文件 `:14273` case 0x3f5，链 `FUN_1805a7250`→`FUN_1805a8000`→`FUN_18061b510`（分发链 `NativeFunctions_02000.cs:14273-14354`，链尾体 `.testdata/rea/platformmanager-pseudocode/02138_18061b510_FUN_18061b510.c`；服务端执行体日志 "CServerManager::SM_SelfExecuteOneModule" 见 `.testdata/rea/bodies-reference/Functions/Chunk0057.cs:4558-4597`）。**1030=0x406**：同分发文件 `:16875` case 0x406。 | `SevPlatformHost.cs:5765-5787`（单流程异步→1030）、`:5800-5819`（单流程同步→1003）、`:6199`（全方案→1003 "1003" 无字段）、`:5883-5887`（单模块→1013）；单进程直调 `ExecuteProcedureCore`（`:5830+`）。命令常量 `Transport/SevPlatformClient.cs:43/117/211/214`。 | **绿*** | 用户已裁定回归单进程原厂形态（矩阵 §6 阶段2 "F10 回归单进程"；`artifacts/Release/SunEyeVision/SunEyeVision.dll.config:50` RemoteBusiness=0，原厂业务亦在主进程），单进程直调即原厂形态、非缺口。双进程为可选部署，命令号 1003/1013/1030 与 native 分发 case 0x3eb/0x3f5/0x406 逐一对齐；1013 原厂语义是"单模块自执行"，本仓也仅用于单模块执行（矩阵写"双进程 1013"属描述失真，流程执行仍走 1003/1030）。"命令体系不同"不成立——本仓保留原厂 1003 命令号。属用户裁定+跨形态适配，绿*。 |
| 3 | 参数/订阅 | 命令 1016=0x3f8：`.testdata/rea/platformmanager-pseudocode/02119_180602df0_FUN_180602df0.c:14594` case 0x3f8（SM_SetParamValue）。**两个 native 函数体已找到**（详见第二节）。订阅报文体 `FUN_180665490`（`.testdata/rea/imvs6000-pseudocode/05803_180665490_FUN_180665490.c:24-30` 填命令 0x3f3 与 8 字段格式串）：`%d-%u . %s . %u . %s . %u . %u . %s . %u` + 命令 0x3f3。服务端订阅表体 `platformmanager/05803_1807547f0` / `moduleframe/05803_1801dea30`。 | `Transport/SevPlatformClient.cs:117`（1016）、`:339`（1011 订阅）。`SevCorePlatformBackend.cs:1739-1786`（单进程：ResultSubscriptions 字典重建 RelateIO，常量订阅构造 SevConstantIO+ApplyPortRelation，F1 修复）；`SevPlatformHost.cs:5472-5512`（双进程：1011/1012 交服务端持有）、`:2022-2046`（PF 回调独立槽位）。关系表模型 `SevPlatformHostBackend.cs:38-60`。 | **绿*** | 1016 命令号一致。RelateIO 关系表是原厂**服务端**持有（native `IMVS_SubscribeResultEx`→FUN_180665490 下发服务端；"惰性取回还原 RelateIO"由 `IMVS_GetMultiModuleSubscribe` 承担）。本仓单进程把该表落到本地 backend 字典、双进程经 1011/1012 交服务端，是 C++→C# 单进程/跨进程承载适配，非自研、非简化：常量订阅也重建 RelateIO（`SevCorePlatformBackend.cs:1739-1750`，对齐原厂 LoadModuleRelateIO），消除了 in0/out0=0 根因。命令一致、能力承担者完整，绿*。 |

## 二、Y7 两个 native 函数体 · 反编译取证结果

**结论：均已找到**（此前 `.tmp/yellow_evidence_report.md:77,79` 标"未确认"系漏查工作区全量反编译分区，应纠正）。

1. `IMVS_PF_RegisterResultCallBack` @0x1806424b0，序号 591
   - 函数体：`.testdata/rea/imvs6000-pseudocode/05254_1806424b0_IMVS_PF_RegisterResultCallBack.c:1-38`
   - 语义：客户端 SDK 侧按 handle 遍历全局句柄表（`FUN_180645280`），命中项调 `FUN_18061bd80(handle, cb, user, 0)` 真正注册；句柄未命中返回 `0xe0000006`。同族 V30/V32：`05256/05258` 等同目录。
2. `IMVS_SubscribeResultEx` @0x1806462c0，序号 696
   - 函数体：`.testdata/rea/imvs6000-pseudocode/05323_1806462c0_IMVS_SubscribeResultEx.c:1-40`
   - 语义：客户端 SDK 侧按 handle 遍历全局句柄表（`FUN_180645280`），命中调 `FUN_180665490(&DAT_180ca02d0, pstSubscribeInfo)` 即 `CServerManager::SM_SubscribeResultEx`（填 `0x3f3` 订阅报文）；未命中返回 `-0x1ffffffa`(=0xe0000006)。撤销体 `05324_1806463c0_IMVS_UnSubscribeResultEx.c`。

**两体共性**：原厂 SDK 层只做"按句柄在全局链表中找到服务端对象→转调"，句柄是查表键。本仓托管单进程句柄为唯一常量（`0x53455631`），无需链表查找，直接委托 backend/远端；属合理承载适配。本仓已引用该证据：`SevPlatformHost.cs:2022-2024`（05254 回调槽位区分）、`NativeMethods.cs:115`（FUN_18061bd80）。

## 三、结论与回填建议

- 三处全部可由矩阵"不一致/命令体系不同/原生函数体 Y7 待补"改判为 **绿***，均可消除悬空差异，无需进红项台账，无需改码。
- 建议矩阵 §7.2 回填：①句柄条改为"native 四值语义对齐（绿*，托管二值为上层封装）"；②执行条改为"单进程为用户裁定原厂形态；双进程 1003/1013/1030 对齐 native case（绿*）"；③参数/订阅条去掉"Y7 待补"，标"1016 一致+两个 native 体已取证（绿*）"。
- 同步纠正 `.tmp/yellow_evidence_report.md:77,79` 中"两个 SDK 导出函数体未确认"的表述。
- 未触碰 `framework/SunEyeVision.Core/Sev.Core/**`（Y6 线）、tools/**、controls/**、host/**；未跑全量 build；未 commit。
