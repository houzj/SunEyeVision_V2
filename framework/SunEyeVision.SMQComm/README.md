# SunEyeVision.SMQComm —— 原厂 SMQComm.dll 原厂形态迁移

> 证据源：`docs/05-框架架构/2026/12/15/取证-R4-通信三件套.md` §1.1 + `docs/07-工具逆向/native/SMQComm/functions/`（919 个 .c，`decompile-index.json`）。
> 原厂 DLL SHA256 `7ab516a144e90efdd84d86367101eb12daf307eeb9d96cdcb7393ae7888dd361`（已核）。
> 纪律：类名/方法名/常量/报文格式/调用链照原厂；C++→C# 仅语法差异；无函数体证据处标「停手补证」，不自研设计。
> 每个迁移函数注释首行标原厂地址，如 `// 原厂 0x180004230 CMQCommBaseClient::PackageMsgAndSendData`。

---

## 一、迁移清单 —— 18 个 `HKR_MQ_*` 导出（全部为薄封装）

| 导出 | 原厂地址 | 原厂 vtable/语义 | 迁移落点 |
|---|---|---|---|
| `HKR_MQ_Init` | `0x18002af00` | 单例→`InitLog`→`FUN_180028980`→`CTimerProxy::StartRun`(`0x18002a170`)→`CCommFactory::InitRes`(`0x18001a0a0`)→`FUN_18002c900` | `HKR_MQ_Exports.cs` |
| `HKR_MQ_Create` | `0x18002ad40` | 单例→`FUN_18001a320`(`CreateMQWorker`) | `HKR_MQ_Exports.cs` |
| `HKR_MQ_Close` | `0x18002ad70` | 非空校验；按 `+0x7c` 模式分两路：`Unbind`→`Disconnect(0)`→`vtable[0]` | `HKR_MQ_Exports.cs` |
| `HKR_MQ_Bind` | `0x18002ae00` | 句柄空/param2==0→`2`；否则 `vtable+8` | `HKR_MQ_Exports.cs` |
| `HKR_MQ_Unbind` | `0x18002ae20` | 同上；否则 `vtable+0x10` | `HKR_MQ_Exports.cs` |
| `HKR_MQ_SetSocketOpt` | `0x18002ae40` | 空→`2`；否则 `vtable+0x18` | `HKR_MQ_Exports.cs` |
| `HKR_MQ_GetSocketOpt` | `0x18002ae50` | 空→`2`；否则 `vtable+0x20` | `HKR_MQ_Exports.cs` |
| `HKR_MQ_Connect` | `0x18002ae60` | 空→`4`；否则 `vtable+0x40(handle,addr,1,port)` | `HKR_MQ_Exports.cs` |
| `HKR_MQ_ConnectEx` | `0x18002ae80` | 空→`4`；否则 `vtable+0x40(handle,info.addr,info.family,info.port@+0xc)` | `HKR_MQ_Exports.cs` |
| `HKR_MQ_Disconnect` | `0x18002aea0` | 空→`4`；否则 `vtable+0x48` | `HKR_MQ_Exports.cs` |
| `HKR_MQ_Send` | `0x18002aeb0` | 空→`4`；否则 `vtable+0x28` | `HKR_MQ_Exports.cs` |
| `HKR_MQ_Recv` | `0x18002aec0` | 空→`4`；否则 `vtable+0x30` | `HKR_MQ_Exports.cs` |
| `HKR_MQ_RecvEx` | `0x18002aed0` | 空→`4`；否则 `vtable+0x38` | `HKR_MQ_Exports.cs` |
| `HKR_MQ_ReleaseMem` | `0x18002aee0` | 空→`4`；否则 `vtable+0x68` | `HKR_MQ_Exports.cs` |
| `HKR_MQ_GetStrError` | `0x18002aef0` | 固定返回 `"error"` | `HKR_MQ_Exports.cs` |
| `HKR_MQ_Fini` | `0x18002af70` | `PrintCallFini`→`FUN_180028b50`/`18002a360`/`18002cab0` 逆序清理→`FUN_18001a220` | `HKR_MQ_Exports.cs` |
| `HKR_MQ_GetLastError` | `0x180010850` | 固定返回 `0` | `HKR_MQ_Exports.cs` |
| `HKR_MQ_UpdateLogLevel` | `0x18002aff0` | 单例→`CCommFactory::SetLogLevel`(`0x18001a9d0`) | `HKR_MQ_Exports.cs` |

## 二、核心链路函数（原厂函数体实证）

| 层 | 原厂函数 | 地址 | 迁移落点 |
|---|---|---|---|
| 单例 | `FUN_18002b010`（双重检查锁 + `operator_new(0x100)`，实例 `DAT_18005f290`） | `0x18002b010` | `CCommFactory.cs` |
| 工厂构造 | `FUN_180019b60`（写 `CCommFactory::vftable`，默认级别 2） | `0x180019b60` | `CCommFactory.cs` |
| 日志 | `CCommFactory::InitLog`：`param_1 + "\\hkrmq.log"`，级别存 `+0x30/+0x34` | `0x180019e80` | `CCommFactory.cs` |
| 资源 | `CCommFactory::InitRes`：注册定时器、HPR `0x101000c` | `0x18001a0a0` | `CCommFactory.cs` |
| 级别 | `CCommFactory::SetLogLevel` | `0x18001a9d0` | `CCommFactory.cs` |
| 造 worker | `CCommFactory::CreateMQWorker`：`switch(mode)` 六种 | `0x18001a320` | `CCommFactory.cs` |
| 定时器 | `CTimerProxy::StartRun`（2 semaphore + `_beginthreadex` 心跳） | `0x18002a170` | `CTimerProxy.cs` |
| 报文头 | `FUN_180030d40`：24B 网络序（`htonl`/`htons`） | `0x180030d40` | `HkrMsgHeader.cs` |
| 打包发送 | `CMQCommBaseClient::PackageMsgAndSendData`（整包 `len+0x18`，分片循环，超时 3000ms 累加） | `0x180004230` | `CMQCommBaseClient.cs` |
| 连接 | `CMQCommBaseClient::ConnectToServer`（`socket(2,1,6)`→`SO_REUSEADDR`→可选本地 bind→`connect`→`SO_LINGER`→`CIocpTcpTransmitter::Open`） | `0x1800052a0` | `CMQCommBaseClient.cs` |
| IOCP 打开 | `CIocpTcpTransmitter::Open`（`CreateIoCompletionPort` 绑定 socket，建 send/recv IOCP data） | `0x18002b540` | `CIocpTcpTransmitter.cs` |
| IOCP 发送 | `CIocpTcpTransmitter::SendData`（锁 `+0x80`，refcount `+0x28`，`HPR_AsyncIO_SendToEx`） | `0x18002bd90` | `CIocpTcpTransmitter.cs` |
| IOCP 接收 | `CIocpTcpTransmitter::RecvData`（锁 `+0x50`，`HPR_AsyncIO_RecvEx`） | `0x18002bf60` | `CIocpTcpTransmitter.cs` |
| IOCP 关闭 | `CIocpTcpTransmitter::Close`（解绑、两个 IOCP data refcount-- 删除） | `0x18002ba70` | `CIocpTcpTransmitter.cs` |
| 收包分发 | `CMQCommBase::ProcessRecvData` | `0x18002f210` | `CMQCommBase.cs` |
| 服务端监听 | `CMQCommBaseServer::StartListen` | `0x180032010` | `CMQCommBaseServer.cs` |

## 三、类层次（照原厂 vftable / 构造函数实证）

```
CCommFactory (单例, 0x100 字节, vftable @0x180019b60)
 ├─ CTimerProxy            (StartRun/StopRun/Regitser/Unregister)
 └─ CreateMQWorker(mode)   @0x18001a320
      mode 0 → CMQCommPairClient       ctor 0x18000d290  (size 0x210)
      mode 1 → CMQCommPairServer       ctor 0x1800346f0  (size 0x238)
      mode 2 → CMQCommPublish          ctor 0x180034df0  (size 0x280)
      mode 3 → CMQCommSubject          内联构造          (size 0x200)
      mode 4 → CMQCommResponse         ctor 0x180036bb0  (size 0x240)
      mode 5 → CMQCommRequire          内联构造          (size 0x230)
      mode 6 → 不支持，日志 "not support worker mode[%d]"

CMQCommBase                 ctor 0x18002e690  (vftable, 收包缓冲 0x2800)
 ├─ CMQCommBaseClient       ctor 0x180003070  (m_pIocp @+0xe0, m_hSocketHandle @+0x10, m_pSendBufTmp @+0x70)
 │    ├─ CMQCommPairClient    (mode 0)
 │    ├─ CMQCommSubject       (mode 3, Subject/ProcessReconnect)
 │    └─ CMQCommRequire       (mode 5, SendTempSaveData/ProcessRecvData)
 └─ CMQCommBaseServer        ctor 0x180031ad0  (StartListen/StopListen/conn 链表)
      ├─ CMQCommPairServer    (mode 1)
      ├─ CMQCommPublish       (mode 2, SendToSubAllClient)
      └─ CMQCommResponse      (mode 4, RecvData/RecvDataEx/SendData)
CIocpTcpTransmitter         ctor 0x18002b080  (m_pSendIocpData @+0x48, m_pRevcIocpData @+0x78)
```

vtable 槽位（由 18 导出间接调用实证）：`+0`析构、`+8`Bind、`+0x10`Unbind、`+0x18`SetSocketOpt、`+0x20`GetSocketOpt、`+0x28`Send、`+0x30`Recv、`+0x38`RecvEx、`+0x40`Connect、`+0x48`Disconnect、`+0x68`ReleaseMem。

## 四、24 字节报文头（`FUN_180030d40` @`0x180030d40` 逐字段）

| 偏移 | 长度 | 字节序 | 字段（原厂字段名待补证，此处按函数体定性） | 证据 |
|---|---|---|---|---|
| `+0x00` | 4 | `htonl` | 魔数 `0x686b726d`（内存字节 `hkrm`） | `local_58 = 0x686b726d` |
| `+0x04` | 4 | `htonl` | 微秒时间戳高 32 位 | `GetSystemTimeAsFileTime()/10 - 0x295e9648864000` |
| `+0x08` | 4 | `htonl` | 微秒时间戳低 32 位 | 同上 |
| `+0x0c` | 4 | `htonl` | 整包长度 = 载荷长度 + `0x18` | `uVar11 = param_3 + 0x18` → `param_1[3]` |
| `+0x10` | 2 | `htons` | short #1（消息类型，`param_4`） | `htons((u_short)param_1[4])` |
| `+0x12` | 2 | `htons` | short #2（全局序号 `DAT_180874024`，`0xfffe` 回绕到 1） | `htons(*(u_short*)(param_1+0x12))` |
| `+0x14` | 4 | 原样（模板 `local_50=0`） | 保留字段 `0` | `local_28._4_4_ = (u32)(uVar1>>0x20)` |

整包 = 24B 头 + 载荷；`PackageMsgAndSendData` 分片发送（缓冲 `+0x78` 长度），超时初值 3000ms 按实际耗时累加。

## 五、IOCP → .NET 对应方式（不改类名/方法名/层级/状态机）

| 原厂 | C# 对应 |
|---|---|
| `CIocpTcpTransmitter` + `CreateIoCompletionPort`（`DAT_18005f2b0` 全局完成端口） | 同名类；用 `Socket` + `SocketAsyncEventArgs` 异步完成事件承载（.NET 运行时内部即 IOCP） |
| `m_pSendIocpData` / `m_pRevcIocpData`（各含 OVERLAPPED + 缓冲 + refcount `+0x28`） | 两个 `SocketAsyncEventArgs` 字段，保留原字段名与 refcount 字段 |
| `HPR_AsyncIO_SendToEx` / `RecvEx` | `Socket.SendAsync` / `ReceiveAsync`（保留 `SendData` / `RecvData` 方法名与锁/refcount 顺序） |
| `m_bOpen`（`+0xac`）、`m_iConnSocketFd`（`+0x40`） | 同名字段保留，`m_iConnSocketFd` 指向托管 `Socket` |
| `CMQCommBase::ProcessSendDataCB` / `ProcessRecvData` 完成回调 | 同名回调，由 SocketAsyncEventArgs.Completed 转调 |

**不压平**：未用单个 `TcpClient` 代替；保留 transmitter 的 Open/Close/SendData/RecvData 分层与 send/recv 双缓冲、refcount、锁顺序状态机。

## 六、停手补证（禁止推测，已在源码注释标注）

1. 24B 头魔数 `0x686b726d` 的 ASCII 语义、`+0x0c` 起各字段的**原厂符号名**（PDB `SMQComm.pdb` GUID `18c07ab4` 未还原）→ 按函数体字节布局迁移，字段名标待补证。
2. 导出 `HKR_MQ_Send/Recv/RecvEx/SetSocketOpt/GetSocketOpt` 的 Ghidra 签名丢失（只留下 vtable 偏移）→ 参数按 `scommunication` 调用点（`HKR_MQ_Send(handle,data,len,0)`、`HKR_COMM_READ_INFO`）定性，标待补证。
3. `Pub/Sub` 订阅主题串、`Pair` 心跳/重连绑定时序（模式码已钉死，主题/时序无函数体）→ 仅迁移方法壳与状态字段，不造主题串。
4. `CTimerProxy::StartRun` 心跳线程的 `_beginthreadex` 入口 `FUN_18002a170` 细节未逐段消费 → 用 `Task`/`Timer` 承载节拍，方法名与注册/注销链保留。
5. 各 worker 只有日志字符串/片段函数体的私有方法（如 `CMQCommPairClient::ProcessReconnect`）→ 保留原方法名与状态字段，函数体标「停手补证」，不自行设计重连算法。

---

## 七、构建

```bash
dotnet build framework/SunEyeVision.SMQComm/SunEyeVision.SMQComm.csproj
```

仅工程内自测；全量 slnx 集成由主对话负责。本工程不引用其他队员工程，不修改 slnx。
