# 取证-R6b：`+0x2398` 回调 vs TCP 回环——交叉裁决

- 取证日期：2026-12-15｜队员：R6（交叉裁决）｜**只取证，不改代码**
- 铁律：每条结论挂反编译函数体证据（file:line）；无证据标「待补证」，不作推测。
- 裁决对象：R6《取证-R6-执行号链与阶段0》§2.3 与 R4《取证-R4-通信三件套》§2 的冲突。
- 新增证据语料：`E:\逆向证据库\原生逆向\PlatformManager\`（导出表 `functions.tsv` + 全量 .c）。
  - ⚠ 语料边界：R4 报告的 SHA256 只核验 SMQComm/scommunication/ModuleProxy 三件套；本报告新增的 PlatformManager 语料是**独立反编译产物，不在 R4 的 SHA 核验范围内**，其符号地址以 `functions.tsv` 为准（`functions.tsv:2973` → `2971	1806a0250	PF_M_MsgDeal`）。SDK 侧语料仍为 `.testdata/rea/imvs6000-pseudocode/`。

---

## 0. 裁决摘要（结论先行）

| 问题 | 裁决 |
|---|---|
| Q1：`+0x2398` 目标函数是什么？纯内存直调算法/执行体，还是通信层发送？ | **两者都不是字面上的极端。** `+0x2398` = `GetProcAddress(PlatformManager.dll, "PF_M_MsgDeal")` 得到的函数指针（`05776:235-236`），即 **SDK 对 PlatformManager.dll 导出函数的进程内正向调用入口**。该函数体（`PF_M_MsgDeal` @ `0x1806a0250`）进入**命令分发器** `FUN_180602df0`；分发器内存在明确的 **`HKR_COMM_Write`/`HKR_COMM_Read` → TCP 回环投递通道**（`FUN_180600170:67/86`，经 `case 0x3ea → FUN_18061ca10 → FUN_1805ff490` 触达）。**故：不是"纯内存直调执行体"，也不能断言"不经 TCP 自连接"。R4 方向成立，R6 原 §2.3"不必经 TCP 自连接"结论撤回。** |
| Q2：阶段0 改法如何修正？ | 原"改法A（进程内回调投递、不新开 socket）"的**方向性依据失效**。修正为：**真起 `SevPlatformServer` + 自连 `127.0.0.1` 投递命令（R4 方式）**，使命令经本仓 C/S 回环到达服务端执行体；但须诚实标注：本仓三件套零承载，阶段0 只能是"本仓自建的等价回环"，原厂 `HKR_COMM` 协议级等价须待三件套迁移（阶段1+）。详见 §4。 |
| Q3：与 R4 §2、R6 §2.2/2.3 交叉核对？ | 回环底座部分**一致**；`+0x2398` 定性部分**须修正**；并顺带补上 R4 §5 补证项4 的一个缺口。详见 §5。 |

---

## 1. 决定性证据：`+0x2398` 的赋值点（R6 原报告缺失的关键一环）

R6 §2.3 直接把 `+0x2398` 当作"服务端注册的消息回调",从未追赋值点。补证如下：

`CServerManager::SM_SP_LoadLib` = `FUN_180661670`（SDK 侧，日志符号见 `.testdata/rea/imvs6000-pseudocode/05776_180661670_FUN_180661670.c:52`）：

1. `:98-102` 拼接路径：`L"\\..\\..\\Server\\"` + `L"PlatformManager.dll"`；
2. `:133-134` `hModule = LoadLibraryW(lpLibFileName); *(param_1 + 0x2368) = hModule;`
3. `:161-277` 依次 `GetProcAddress` 并写入服务端对象各槽：
   - `:161-162` `PF_M_Init` → `+0x2370`
   - `:178-179` `PF_M_Deinit` → `+0x2378`
   - `:192-193` `PF_M_SetMsgCallback` → `+0x2380`
   - `:206-207` `PF_M_SetRunResultCallback` → `+0x2388`
   - `:220-222` `PF_M_SetReportModuleDataCallback` → `+0x2390`
   - **`:235-236` `pFVar6 = GetProcAddress(hModule,"PF_M_MsgDeal"); *(FARPROC *)(param_1 + 0x2398) = pFVar6;`**
   - `:249-250` `PF_M_GetBinaryData` → `+0x23a0`；`:263-264` `PF_M_SetBinaryData` → `+0x23a8`；`:277-279` `PF_M_SetGlobalscriptCallback` → `+0x23c0`
4. 反初始化清零：`05777_180661dc0_FUN_180661dc0.c:22` `*(undefined8 *)(param_1 + 0x2398) = 0;`

**裁决**：`+0x2398` 的正式名字是 **`PF_M_MsgDeal`**（PlatformManager.dll 导出，地址 `0x1806a0250`），不是 SDK 自己的回调。R6 沿用的日志串 `"SDK: SM_SP_ServerMsgDeal m_fnServerMsgDeal is NULL."`（`06048:63-64`、`05787:19-20`）只是 SDK 侧对**这个 DLL 函数指针**的命名，不代表"回调进 SDK"。

**方向辨析（R6 §2.3 的混淆点）**：
- `+0x2380 = PF_M_SetMsgCallback`：SDK 把**自己的**函数 `FUN_1806bd6c0`（`ServerMsgCallbackFuncSub` → `ParsePubBuf`，见 R6 §2.3）注册给 PlatformManager —— 方向是 **PlatformManager → SDK**。
- `+0x2398 = PF_M_MsgDeal`：SDK **正向调用** PlatformManager 的导出函数投递命令 —— 方向是 **SDK → PlatformManager**。
- R6 §2.3 把两者都称作"消息回调/回调投递"，未区分方向，是本轮冲突的根源。

---

## 2. 目标函数体追踪：`PF_M_MsgDeal` → 命令分发器 → `HKR_COMM` TCP 回环

### 2.1 `PF_M_MsgDeal` @ `0x1806a0250`（PlatformManager 侧）

`E:\逆向证据库\原生逆向\PlatformManager\02971_1806a0250_PF_M_MsgDeal.c`：
- `:12` 注释 `0x6a0250 4 PF_M_MsgDeal`（与 `functions.tsv:2973` 互证）。
- `:14-21` 校验输出缓冲：`param_3==0 || param_4 < 0x200` → 返回 `0xe0000012`（对应 `SendCommand:74` 判定 `-0x1fffffee` 的分支）。
- `:23-27` 惰性初始化 `FUN_180602280`。
- **`:28` `FUN_180602df0(0x1808f6af0, param_1, param_2, param_3, param_4, param_5);`** —— 转入命令分发器；第一个实参 `0x1808f6af0` 是全局服务端通信上下文对象（见 2.3）。

### 2.2 命令分发器 `FUN_180602df0`（PlatformManager 侧，`02119_180602df0_FUN_180602df0.c`，15969 行）

- `:4-5` 签名 `FUN_180602df0(param_1=上下文对象, param_2=命令串, ...)`
- `:535` `uVar9 = atoi(plVar17)`（配合 `FUN_180602d20:19-31` 按 `'-'` 截取数字段）解析命令号；
- `:646` `switch(iVar10)`（case `0xfa2`~`0xfab` 组），`:1440` 第二个 `switch(iVar10)`（case `0x3e9`~`0x3eb` 组）——**按命令号分发到大量 `FUN_18061xxx`/`FUN_18062xxx` 处理函数**。

### 2.3 TCP 回环投递通道（决定性）

- `02967_18069fc10_PF_M_Init.c:81/88`：`FUN_1806027d0(0x1808f6af0)` / `FUN_180616650(0x1808f6af0, param_1, ...)` —— 初始化上下文对象 `0x1808f6af0`（与 2.1 `:28` 传入的同一对象）。
- 分发器 `case 0x3ea`（`02119:1479-1485`）→ `FUN_18061ca10` → `02142_18061ca10_FUN_18061ca10.c:275` `FUN_1805ff490(param_1 + 0x228, ...)` → `02084_1805ff490_FUN_1805ff490.c:347` `FUN_180600170(param_1, &uStack_98, uStack_228, 0xfab);`。
- **`02088_180600170_FUN_180600170.c`：`:67` `HKR_COMM_Write(*(longlong *)(param_1 + 0x50), &puStack_70);` + `:86` `HKR_COMM_Read(*(undefined8 *)(param_1 + 0x50), auStack_a0);`** —— 用上下文对象 `+0x50` 处的 HKR_COMM 句柄做"写命令 + 读应答"的同步往返。这是 PlatformManager 语料里**唯一**的 `HKR_COMM_Write` 调用点。
- 另一个触达点：`02083_1805fe870_FUN_1805fe870.c:345` `FUN_180600170(param_1, &uStack_168, uStack_2b8, 0xfa9);`（命令号 `0xfa9`，对应分发器 `case 0xfa9`，`02119:1063`）。
- 该 HKR_COMM 通道的底层：R4 §1.2/§2 已证 `HKR_COMM_Write` → `DAT_18001d7e0`（SMQComm 的 `HKR_MQ_Send` thunk）→ `CIocpTcpTransmitter::SendData` → IOCP TCP 连 `127.0.0.1:<动态端口>`。

**证据链闭合**：
```
SendCommand(FUN_1806c0160) :70
  → (param_1+0x2398) = PlatformManager.dll!PF_M_MsgDeal (05776:235-236)
  → PF_M_MsgDeal:28 → FUN_180602df0(0x1808f6af0, 命令串, ...)
  → case 0x3ea/0xfa9 等 → FUN_18061ca10 / FUN_1805fe870
  → FUN_1805ff490:347 / FUN_1805fe870:345 → FUN_180600170
  → :67 HKR_COMM_Write + :86 HKR_COMM_Read (param_1+0x50 句柄)
  → [R4] scommunication Hkrmq → SMQComm → IOCP TCP → 127.0.0.1:动态端口
```

---

## 3. 三问逐一裁决

### Q1：`+0x2398` 目标函数，是纯内存直调算法，还是通信层发送？

**裁决：都不是字面极端，是"进程内 DLL 调用入口 + 内部分发器含 TCP 回环投递通道"。**

- 反"纯内存直调执行体"：目标不是 SDK 内的算法函数，而是跨模块（`LoadLibrary` 的 PlatformManager.dll）导出函数 `PF_M_MsgDeal`（§1），进入 15969 行命令分发器（§2.2），其中 `case 0x3ea/0xfa9` 分支明确经 `HKR_COMM_Write/Read`（§2.3）。
- 反"简单等同于通信层发送"：`PF_M_MsgDeal` 本身是进程内函数调用；分发器另一些分支（`case 0x3eb → FUN_180617980`（`02125_180617980_FUN_180617980.c`，函数体内未见 `HKR_COMM`/`FUN_180600170` 直接调用））看起来是进程内处理路径。因此**不能断言"所有命令一律走 TCP 回环"**。
- 精确说法：**原厂 `SendCommand` 经 `+0x2398` 进入 PlatformManager 命令分发器；命令投递存在明确的 `HKR_COMM`→TCP 回环通道，单/双进程形态下该通道均连本机 `127.0.0.1:<动态端口>`。R4"不是进程内直调算法、走真实 TCP 回环"成立；R6 原 §2.3"进程内回调投递、不必经 TCP 自连接"不成立。**

**待补证**：原厂 `SM_ExecuteOnce_V30` 命令串是 `"%d-%u[-%s]"`（R6 §1 表第2条，`05825:42/46`），并非固定命令号；`FUN_180602df0` 中该串精确落到哪一 `case`、是否必走 `case 0x3ea/0xfa9` 的 HKR_COMM 分支，需补「命令串→case 分组映射」并全量消费 15969 行分发器后才能钉死。当前只钉死"分发器含 TCP 回环通道"这一层。

### Q2：阶段0 改法修正

**撤回** R6 §3.2 改法A 里"(等价原厂 +0x2398 进程内回调，不新开 socket)"的依据与结论。修正后的阶段0 语义：

> 原厂单进程 = SDK 进程内调 `PF_M_MsgDeal` → PlatformManager 命令分发器 → 经 `HKR_COMM` TCP 回环投递到服务端执行体并读应答。即"**进程内发起 + 真实 TCP 回环投递**"并存，而非二选一。

本仓对应改法（落点沿用 R6 §3.1 已取证的 `SevPlatformHost.cs` / `SevPlatformServer.cs` 行号）：

1. **起服务端**：单进程形态必须进入起 `_server` 的分支（`SevPlatformHost.cs:317-337`，`SevPlatformServer.Start` → `TcpListener(IPAddress.Loopback, port)`，`Transport/SevPlatformServer.cs:67-78`）——原厂模式1确有服务端监听（R6 §2.1/2.2 + R4 §2），不能是模式0 的"只设句柄无监听"（`SevPlatformHost.cs:339-351`）。
2. **自连投递**：把本地直调点（`ExecuteProcedure:5817-5818`、`ExecuteProcedureAsync:5789`、`ExecuteAllProcedures:6226`、`ContinuousLoop:6357`）改为经 `SevPlatformClient` 连 `127.0.0.1:_server.Port` 发 `CommandExecuteOnce`（1003）/ `CommandExecuteOnceV30`（1030），由 `ServeAsync:146 → HandleServerCommand:368 → ExecuteProcedureCore:5827` 落地——等价 R4 的"自连 127.0.0.1 投递"。
3. **保留服务端执行体**：`HandleServerCommand:383-400/837-846` 与 `ExecuteProcedureCore:5838 backend.TryExecuteProcedure` 是服务端侧落点，保留。
4. **诚实标注等价边界**：本仓 `framework/` 对 SMQComm/scommunication/ModuleProxy **零承载**（R4 §4），故上述是"用本仓 `TcpListener`/`SevPlatformClient` 搭的**等价 C/S 回环**"，**不是**原厂 `HKR_COMM`/SMQComm 协议（24B 网络序头、IOCP、HKR_MQ_*）的复刻。协议级等价须待 R4 §4 的三件套迁移完成后再升级——这是阶段0 与全量原厂的**已知差距**，不得在阶段0 文档中声称"已等价原厂通信层"。
5. **对象图风险沿用** R6 §4.1：须验证服务端执行体拿到的是同一份已加载方案（本仓 `SevPlatformHost.cs:96-102` 自注"服务端只有空方案"），否则自连回环会"执行空方案却回 OK"。

### Q3：与 R4 §2、R6 §2.2/2.3 交叉核对

| 项 | R6 §2.2/2.3 | R4 §2 | 裁决 |
|---|---|---|---|
| `GetTcpFreePort` 分配动态端口并写 `+0xc96c` | §2.1 第4-5条（05200） | §2① | **一致** |
| `SM_Init` 构造 `tcp://127.0.0.1:动态端口`、置回环标志 | §2.2（05789:48/72-75） | §2③ | **一致** |
| `InitServerLib` → `SM_SP_ServerInit` 起监听 | §2.3（05778:14/40） | §2③ | **一致** |
| `+0x2380 = PF_M_SetMsgCallback`（SDK→PlatformManager 注册 SDK 回调） | §2.3 记为 `SM_SP_ServerSetMsgCallback`，正确 | 未涉及 | **一致**（本报告 §1 补上方向辨析） |
| `+0x2398` 定性 | §2.3 称"进程内消息回调、把命令投给服务端消息回调、不必经 TCP 自连接" | §2 结论"不是进程内直调、走真实 TCP 回环" | **R6 须修正**：`+0x2398 = PF_M_MsgDeal`（DLL 导出正向调用），其分发器含 `HKR_COMM`→TCP 回环（§1/§2）；"不必经 TCP 自连接"撤回 |
| SDK `SM_Init`→`HKR_COMM_*` 调用点（R4 §5 补证项4） | R6 未覆盖 | 标"停手补证，疑在 PlatformManager.dll" | **部分补上**：`HKR_COMM_Write` 调用点 = PlatformManager.dll `FUN_180600170:67`，句柄在上下文 `0x1808f6af0+0x50`；由 `PF_M_Init`/`PF_M_MsgDeal` 所在上下文持有（§2.3） |

---

## 4. 结论

1. R6 原 §2.3 的**事实层**（`SendCommand` 调 `+0x2398`、`InitServerLib` 注册 `+0x2380` 回调）无误；**定性层**（"进程内回调投递命令到执行体、不必经 TCP 自连接"）错误，予以撤回。
2. R4 的核心结论（单/双进程走真实 TCP 回环、非 zeromq、非进程内直调算法）在本裁决下**成立**；需补充的是：SDK 第一跳 `+0x2398` 确为进程内 DLL 函数调用，只是该函数内部经 `HKR_COMM` 走 TCP 回环——两队的描述处在链路的不同层，并非完全互斥。
3. 阶段0 方向按 R4（真起服务端 + 自连 `127.0.0.1`）修正；原"不新开 socket"改法作废。

---

## 5. 待补证清单

| # | 缺口 | 补证路径 |
|---|---|---|
| 1 | `FUN_180602df0` 全量 15969 行未逐 case 消费；`"SM_ExecuteOnce_V30(%d-%u)"` 串精确落到哪个 case、是否必走 HKR_COMM 分支 | 全量反编译/通读分发器，建"命令串→case→是否 HKR_COMM"映射 |
| 2 | 上下文对象 `0x1808f6af0` 内 `+0x50` HKR_COMM 句柄的**创建点**（`HKR_COMM_CreateHandleEx`） | PlatformManager 语料全库检索 `HKR_COMM_CreateHandle*` 调用者；本轮 grep 未见直接调用，疑间接 vtable 调用，待补 |
| 3 | PlatformManager 语料无 R4 式 SHA256 核验 | 对 `PlatformManager.dll` 实测 SHA256 并与语料 `target_sha256` 比对 |
| 4 | 阶段0 服务端执行体对象图一致性（空方案问题，R6 §4.1） | 在本仓运行时验证 `HandleServerCommand → ExecuteProcedureCore → backend.TryExecuteProcedure` 取到同一份已加载方案 |
