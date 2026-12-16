# SunEyeVision.Communication —— 原厂 scommunication.dll 原厂形态迁移

> 证据源：`docs/05-框架架构/2026/12/15/取证-R4-通信三件套.md` §1.2 +
> `docs/07-工具逆向/native/scommunication/functions/`（448 个 .c written / 524 项，缺 76 项全是外部 DLL 导入，非 C++ 方法体缺失）+ `decompile-index.json`。
> 原厂 DLL SHA256 `d28a9901d7d91a905e47238c09b69fe0055de82160dcb7c2fc2be67b8083e6cf`（已核）。
> 配置实证：`ServerConfiguration.ini` `MQType=1`（hik mq，非 zeromq）；`ClientRepAddress=tcp://127.0.0.1:5556`。
>
> **纪律**：类名/方法名/类层次/模式码/类型码/vtable 槽位/调用链照原厂；C++→C# 仅语法与运行时适配，不压平、
> 不自己设计。每个迁移函数注释首行标原厂地址，如 `// 原厂 0x180008980 CHKR_CommunicationHkrmq::HKR_Write`。
> 无函数体/无结构定义处标「停手补证」，禁止推测。

---

## 一、迁移清单 —— 类层次（照原厂 vftable / 构造函数实证）

```
CHKR_FactoryCommunicationBase                 (抽象工厂基类, ctor 0x1800016f0)
 └─ CHKR_FactoryCommunicationHkrmq            ctor 0x180009090 / 0x1800020d0
      ├─ HKR_CreateCommunicaton()      无参  @0x180005180  → (*(this+0x10))(this, *(this+8))
      └─ HKR_CreateCommunicaton(int)  有参  @0x1800090c0  → switch 模式码造对象

CHKR_CommunicationBase                        (抽象基类, ctor 0x180001640)
 ├─ 虚方法(vtable 槽位, 由 HKR_COMM_* 顶层 wrapper 调用实证):
 │    +0x00 HKR_DestroyRes   @0x180001630 (基类空实现)
 │    +0x08 HKR_Init         @0x180008940 (Hkrmq 覆写)
 │    +0x10 HKR_Write        @0x180008980
 │    +0x18 HKR_Read         @0x1800089f0
 │    +0x20 HKR_SetOption    @0x180008b00
 │    +0x28 HKR_GetOption    @0x180007410 (Hkrmq 返回 nullptr → 停手补证)
 │    +0x30 HKR_SetOptionList@0x180007420
 │    +0x38 HKR_GetOptionList@0x1800074b0
 │    +0x40 HKR_GetAvailablePort @0x180005040 (Hkrmq 固定 -0x1ffffff9)
 │    +0x48 HKR_GetLastErrorMsg  @0x180007410 (返回 nullptr)
 │    +0x50 (工厂 CreateHandleEx 调的 Init) —— 见 §三
 │    +0x58 Fini/Destroy         —— 见 §三
 │    私有: DeInit @0x180009060, ResetMember @0x1800075a0, HKR_GetSocketStatus @0x180007580
 └─ CHKR_CommunicationHkrmq                ctor 0x180008650 / 0x180001f70
      ├─ CHKR_CommunicationHkrmqPairS  ctor 0x180009210 → HKR_MQ_Create(mode=1)
      ├─ CHKR_CommunicationHkrmqPairC  ctor 0x180009260 → HKR_MQ_Create(mode=0)
      ├─ CHKR_CommunicationHkrmqRep    ctor 0x1800092b0 → HKR_MQ_Create(mode=4)
      ├─ CHKR_CommunicationHkrmqReq    ctor 0x180009300 → HKR_MQ_Create(mode=5)
      ├─ CHKR_CommunicationHkrmqPub    ctor 0x180009350 → HKR_MQ_Create(mode=2)
      └─ CHKR_CommunicationHkrmqSub    ctor 0x1800093a0 → HKR_MQ_Create(mode=3)
```

> 模式子类的 ctor 体实证（6 个 .c 全部在册）：先调 `CHKR_CommunicationHkrmq` 基构造（安装 Hkrmq vftable +
> 注册错误码映射表），改写自身 vftable，再在 `this+0x18` MQ 句柄为 0 时调 `DAT_18001d780`（=HKR_MQ_Create）
> 并传入各自 worker mode。`CHKR_HkrmqLoadLibrary`/`CPCIEMqLoadLibrary` 单例构造见 `HKR_COMM_GlobalInit`。

---

## 二、迁移清单 —— `HKR_COMM_*` 顶层入口（351 导出中的 C 风格 API）

| 导出 | 原厂地址 | 原厂语义（函数体证据） | 迁移落点 |
|---|---|---|---|
| `HKR_COMM_GlobalInit` | `0x180003050` | 引用计数 `DAT_18001d85c`；构造 `CHKR_HkrmqLoadLibrary`(0x180009520)/`CPCIEMqLoadLibrary`(0x180007b50) 单例，任一 LoadLibrary 失败 `-0x1ffffffe` | `HkrCommApi.cs` |
| `HKR_COMM_CreateHandle` | `0x180002db0` | 清 0x100 结构 → `local_104=param_2` → `HKR_COMM_CreateHandleEx` | `HkrCommApi.cs` |
| `HKR_COMM_CreateHandleEx` | `0x180002b50` | `switch(param_2[1])` 传输类型码 → factory → `HKR_CreateCommunicaton` → vtable+0x50 Init → 登记入全局句柄表 | `HkrCommApi.cs` |
| `HKR_COMM_DestroyHandle` | `0x180002e20` | vtable 封装 | `HkrCommApi.cs` |
| `HKR_COMM_Init` | `0x180002f10` | 句柄空 `0xe0000001`；vtable `+8` | `HkrCommApi.cs` |
| `HKR_COMM_Write` | `0x180002f30` | 句柄空 `0xe0000001`；vtable `+0x10` | `HkrCommApi.cs` |
| `HKR_COMM_Read` | `0x180002f50` | 句柄空 `0xe0000001`；vtable `+0x18` | `HkrCommApi.cs` |
| `HKR_COMM_SetOption` | `0x180002f70` | vtable `+0x20` | `HkrCommApi.cs` |
| `HKR_COMM_GetOption` | `0x180002f90` | vtable `+0x28` | `HkrCommApi.cs` |
| `HKR_COMM_SetOptionList` | `0x180002fb0` | vtable `+0x30` | `HkrCommApi.cs` |
| `HKR_COMM_GetOptionList` | `0x180002fd0` | vtable `+0x38` | `HkrCommApi.cs` |
| `HKR_COMM_GetAvailablePort` | `0x180002ff0` | vtable `+0x40` | `HkrCommApi.cs` |
| `HKR_COMM_GetLastErrorMsg` | `0x180003010` | vtable `+0x48` | `HkrCommApi.cs` |
| `HKR_COMM_GetDevInfo/EnumDevs/SetDevAlias/SetLogInfo/UpdateLogLevel/DestroyZmqCtx` | `0x180002890/840/af0/790/7f0/3020` | 同类薄封装 | `HkrCommApi.cs` |
| `HKR_COMM_Fini` | `0x180003230` | 引用计数减到 0 → 遍历全局句柄表逐个 vtable `+0x58` 销毁 → 卸载 Hkrmq/PCIEMq 库 | `HkrCommApi.cs` |

---

## 三、模式码 / 类型码常量（原厂函数体钉死）

**传输类型码** `HKR_COMM_CreateHandleEx` 的 `param_2[1]`（`@0x180002b50`）：

| 类型码 | 传输 | 工厂类 |
|---|---|---|
| `0x01` | Udp | `CHKR_FactoryCommunicationUdp` |
| `0x08~0x0c` | Zeromq | `CHKR_FactoryCommunicationZeromq` |
| `0x14~0x1b` | Nanomsg | `CHKR_FactoryCommunicationNanomsg` |
| `0x1e~0x23` | **Hkrmq（本项目范围/默认 MQType=1）** | `CHKR_FactoryCommunicationHkrmq` |
| `0x24~0x29` | PCIEMq | `CHKR_FactoryCommunicationPCIEMq` |
| 其它 | 返回 `0xe000000a` | — |

**Hkrmq 模式码** `CHKR_FactoryCommunicationHkrmq::HKR_CreateCommunicaton(int)`（`@0x1800090c0`）：

| 模式码 | 对象 | MW worker mode（`HKR_MQ_Create` 第二参, `@0x18001a320` switch） |
|---|---|---|
| `0x1e` | `CHKR_CommunicationHkrmqPairS` | 1 = PairServer |
| `0x1f` | `CHKR_CommunicationHkrmqPairC` | 0 = PairClient |
| `0x20` | `CHKR_CommunicationHkrmqRep` | 4 = Response |
| `0x21` | `CHKR_CommunicationHkrmqReq` | 5 = Require |
| `0x22` | `CHKR_CommunicationHkrmqPub` | 2 = Publish |
| `0x23` | `CHKR_CommunicationHkrmqSub` | 3 = Subject |

> Nanomsg 工厂 `0x180005190`：`0x14`Pair/`15`Rep/`16`Req/`17`Pub/`18`Sub/`19`Bus/`1a`Surveyor/`1b`Respondent
> （只迁移常量，不在本项目实现 Nanomsg 后端——非 Hkrmq 链路，留缺口标注）。

---

## 四、HKR_MQ 动态加载（原厂 LoadLibraryExW + GetProcAddress 行为）

`CHKR_HkrmqLoadLibrary::LoadLibrary` = `FUN_180009520` @`0x180009520`（函数体完整在册）：
`LoadLibraryExW("SMQComm.dll", 0, 8)`（flag 8 = `LOAD_WITH_ALTERED_SEARCH_PATH`），随后 `GetProcAddress` 抓
**16 个** `HKR_MQ_*` 存入全局 `DAT_18001d7xx`。本项目用 `NativeLibrary.Load` + `NativeLibrary.GetExport`
+ `Marshal.GetDelegateForFunctionPointer` 复刻「运行时加载」语义（不静态 DllImport 写死），
加载失败码照原厂用 `0xe00000xx` 段（如 LoadLibrary 失败 `0xe0000010`）。

| # | 导出名 | 全局槽 | scommunication 调用点（原厂地址/函数） |
|---|---|---|---|
| 1 | `HKR_MQ_Init` | `DAT_18001d770` | `FUN_180009ba0`（Hkrmq LoadLibrary::Init） |
| 2 | `HKR_MQ_Fini` | `DAT_18001d790` | `HKR_DestroyRes 0x180009050` / `FUN_180009460` 卸载 |
| 3 | `HKR_MQ_Create` | `DAT_18001d780` | 6 个模式子类 ctor（传 worker mode 0~5） |
| 4 | `HKR_MQ_Close` | `DAT_18001d788` | `DeInit 0x180009060` / 析构 `0x1800088c0` / `0x1800020f0` |
| 5 | `HKR_MQ_Bind` | `DAT_18001d7c8` | `HKR_SetOption` case1 @`0x180008b00` |
| 6 | `HKR_MQ_Unbind` | `DAT_18001d7a0` | `HKR_SetOption` case2 @`0x180008b00` |
| 7 | `HKR_MQ_SetSocketOpt` | `DAT_18001d7a8` | `HKR_SetOption` default @`0x180008b00` |
| 8 | `HKR_MQ_GetSocketOpt` | `DAT_18001d768` | 仅加载未在 scommunication 调用（停手补证用途） |
| 9 | `HKR_MQ_Connect` | `DAT_18001d7c0` | `HKR_SetOption` case3 @`0x180008b00` |
| 10 | `HKR_MQ_ConnectEx` | `DAT_18001d7b8` | `HKR_SetOption` case0x11 @`0x180008b00` |
| 11 | `HKR_MQ_Disconnect` | `DAT_18001d7b0` | `HKR_SetOption` case4 @`0x180008b00` |
| 12 | `HKR_MQ_Send` | `DAT_18001d7e0` | `HKR_Write 0x180008980`：`(handle,data,len,0)` |
| 13 | `HKR_MQ_Recv` | `DAT_18001d7d8` | `HKR_Read 0x1800089f0`：`(handle,buf,&len,timeout)` |
| 14 | `HKR_MQ_RecvEx` | `DAT_18001d7d0` | `HKR_Read 0x1800089f0`：`(handle,&ptr)` 只取数据指针模式 |
| 15 | `HKR_MQ_UpdateLogLevel` | `DAT_18001d760` | `HKR_COMM_UpdateLogLevel 0x1800027f0` |
| 16 | `HKR_MQ_ReleaseMem` | `DAT_18001d798` | `HKR_SetOption` case0x10 @`0x180008b00` |

> 原厂只抓 16 个，**缺** `HKR_MQ_GetLastError`(`@0x180010850`)/`HKR_MQ_GetStrError`(`@0x18002aef0`)——照原厂不加载。

---

## 五、消息结构（用点定性，字段偏移停手补证）

- `HKR_COMM_WRITE_INFO` @`0x180008980`：`+0x00` 数据指针、`+0x08` 长度（非空校验）。
- `HKR_COMM_READ_INFO` @`0x1800089f0`：`+0x00==1` 只取数据指针；否则 `+0x08` 缓冲 / `+0x10` 长度 / `+0x20` 超时。
- `HKR_COMM_INIT_INFO` / `HKR_COMM_OPTION_INFO(_LIST)`：只有使用点，无字段偏移表 → 停手补证（PDB `841ccbd4`）。
- 底层 24B 网络序报文头属 SMQComm 层（`SunEyeVision.SMQComm`，魔数 `0x686b726d`），本项目不重复迁移。

---

## 六、停手补证（禁止推测，源码注释同步标注）

1. **缺 76 项**：实测 76 项全是 `KERNEL32.DLL`/`MSVCP120.DLL`/`MSVCR120.DLL`/`WS2_32.DLL` 外部导入
   （`EXTERNAL:0xN`），**不是** CHKR_Communication* 方法体缺失——C++ 方法体 448 个全在册。外部导入由 .NET runtime /
   NativeLibrary 承载，不逐函数迁移。
2. `HKR_COMM_INIT_INFO` / `HKR_COMM_WRITE_INFO` / `HKR_COMM_READ_INFO` / `HKR_COMM_OPTION_INFO(_LIST)` 的
   **原厂字段名/完整偏移表**（只有使用点）→ 按使用点偏移定性，符号名标待补证（PDB GUID `841ccbd4`）。
3. `HKR_GetOption` / `HKR_GetLastErrorMsg` Hkrmq 版统一返回 `nullptr`（`@0x180007410` 多类共用 thunk）→
   保留方法壳与返回语义，具体逻辑停手补证。
4. `HKR_MQ_GetSocketOpt`（`DAT_18001d768`）在 scommunication 只加载未见调用点 → 保留委托槽，用途停手补证。
5. Pub/Sub 订阅主题串、Pair 心跳/重连绑定时序（模式码已钉死，主题/时序无 scommunication 侧函数体）→
   只建模式壳与 worker mode 传递，不造主题串/时序。
6. `HKR_COMM_CreateHandleEx` vtable `+0x50` 的 Init、`HKR_COMM_Fini` 的 `+0x58` 销毁——全局句柄表
   (`DAT_18001d860/70/80`) 是 C++ `std::list`+mutex，托管用 ConcurrentDictionary 承载等价登记/遍历，非逐字节同构。
7. `CPCIEMqLoadLibrary`@`0x180007b50`（加载 `PCIEMQComm.dll`）、Nanomsg/Zeromq/Udp 工厂与后端——非 Hkrmq
   链路（MQType=1 不走），本项目只迁 Hkrmq 分支；其它传输留缺口标注，不自研。

---

## 七、构建

```bash
dotnet build framework/SunEyeVision.Communication/SunEyeVision.Communication.csproj
```

仅工程内自测；全量 slnx 集成由主对话负责。本工程不引用其他队员工程，不修改 slnx。
