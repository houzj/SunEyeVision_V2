# SunEyeVision.ModuleProxy —— ModuleProxy.dll 原厂形态迁移

> 服务层 M3 实施产物。铁律：**照原厂设计实现，不压平、不同构重写、无证据不自己设计**。
> 原厂 DLL：`Applications\ModuleProxy\x64\ModuleProxy.dll`（2411520B），
> SHA256 `9a989e6e2a18588517079f001a3fdd449547ba2d412f20b62ee1e830a9d7804d`（已核）。

## 证据来源

- 报告：`docs/05-框架架构/2026/12/15/取证-R4-通信三件套.md` §1.3 / §3.3 / §5。
- 反编译：`.testdata/rea/moduleproxy-pseudocode/`（**8154 个 .c**）。
- 上下游：R3 `取证-R3-PlatformManager命令服务.md`（`0x1805DE710 → VM_PROXY_RecvServerCommand` 动态代理）。

## 迁移清单（原厂 → 本仓）

| 原厂 | 地址 | 本仓承载 | 形态 |
|---|---|---|---|
| `DAT_1802387c0` 单例 / `FUN_180082f30` | `0x180082f30` | `CModuProxySingleManager.Instance` | 单例 + `Lazy` 一次构造，不压平 |
| `FUN_180082d50` 构造 / `FUN_18017bf70` atexit | — | 私有构造 + `MP_DeInit` | 生命周期壳 |
| `FUN_180082f90` `MP_Init` | `0x180082f90` | `MP_Init(nint,int)` | 空参→`0xe0000001`、双 rwlock、起资源线程 |
| `FUN_180084a30` `MP_DeInit` | `0x180084a30` | `MP_DeInit()` | SetEvent+Join、清双槽、销毁双锁 |
| `+0x198/+0x1a0` Server 回调对 | — | `_serverCallBackSlot` | 函数 + 上下文双槽，不压平成闭包 |
| `+0x1a8/+0x1b0` SDK 回调对 | — | `_sdkCallBackSlot` | 同上 |
| `+0x1d8/+0x1e0` 双 rwlock | — | `_rwlockSdkCallBack` / `_rwlockServerCallBack` | 读触发 / 写注册 |
| `FUN_180084d00` | `0x180084d00` | `SetServerCallBack` | 写锁 + 双槽赋值 |
| `FUN_180084da0` | `0x180084da0` | `SetSDKCallBack` | 写锁 + 双槽赋值 |
| `FUN_180085550` `ReportResult2Server` | `0x180085550` | `MP_SINGLE_ReportResult2Server` | 读锁 + 空槽→`0xe000001b` + `f(data,size,ctx)` |
| `FUN_180085650` `ReportResult2SDK` | `0x180085650` | `MP_SINGLE_ReportResult2SDK` | 同上 |
| `FUN_180085370` `RecvServerCommand` | `0x180085370` | `MP_SINGLE_RecvServerCommand` | 空参校验→按命令号取串→容量校验+`memcpy_s`+`\0`→**命令号→回调分发** |
| `FUN_180085ea0` 命令串构建 | `0x180085ea0` | `CommandStringResolver` seam | 反编译失败，唯一可注入 seam，未注入即失败 |
| `FUN_180083700` `StartResourceThread` | `0x180083700` | `StartResourceThread` / `ResourceThreadLoop` | 起线程壳，循环体待补证 |
| `VM_PROXY_Init` | `0x18003c0e0` | `VM_PROXY.VM_PROXY_Init` | 薄封装→单例→`MP_Init` |
| `VM_PROXY_DeInit` | `0x18003c160` | `VM_PROXY.VM_PROXY_DeInit` | 同上 |
| `VM_PROXY_RecvServerCommand` | `0x18003c1b0` | `VM_PROXY.VM_PROXY_RecvServerCommand` | 同上，5 参顺序照搬 |
| `VM_PROXY_SetServerCallBack` | `0x18003c200` | `VM_PROXY.VM_PROXY_SetServerCallBack` | 同上 |
| `VM_PROXY_SetSDKCallBack` | `0x18003c270` | `VM_PROXY.VM_PROXY_SetSDKCallBack` | 同上 |

返回码（`VmProxyError.cs`）：`Ok=0`、`InvalidParam=0xe0000001`、`BufferTooSmall=0xe0000012`（回填 `strlen+3`）、
`CallBackNotSet=0xe000001b`、`Fail=0xe00000ff`。

## 双回调形态

原厂是**两个独立的「函数指针 + 上下文」对**，不是单个闭包：
- Server 对：单例 `+0x198`（函数）/ `+0x1a0`（上下文），由 `FUN_180084d00` 写、`FUN_180085550` 读触发。
- SDK 对：单例 `+0x1a8`（函数）/ `+0x1b0`（上下文），由 `FUN_180084da0` 写、`FUN_180085650` 读触发。
- 各由一把 rwlock 保护（`+0x1e0` / `+0x1d8`）：**注册走写锁、触发走读锁**。
- 本仓 `VmCallBackSlot` 显式分存 `Func` 与 `Context`，委托签名 `f(nint data, long size, nint context)`，
  对应反编译 `(*(code**)(...))(param_2, (longlong)param_3, *(context))`。

## RecvServerCommand 分发方式

保持 R3 的「命令号 → 动态代理 → 回调」请求-响应链，**不改成某个具体方法的直接调用**：
1. `VM_PROXY` 薄封装取单例转调（同原厂导出体）。
2. `MP_SINGLE_RecvServerCommand` 按 `0x180085370` 函数体做空参校验、`CommandStringResolver` 取串、
   容量校验不足回填 `strlen+3` 返回 `0xe0000012`、`memcpy_s` + `\0`。
3. 取串成功后按 `commandNo` 查 `_commandRoutes` 委托表命中 Server/SDK 回调槽，
   经 `MP_SINGLE_ReportResult2Server` / `MP_SINGLE_ReportResult2SDK` 分发触发（保留「命令号→回调」形态）。
4. 未登记路由：按原厂 `FUN_180085370` 仅取串回填并返回解析码，不静默触发回调。

## 停手补证项（无函数体，禁止猜测）

1. `FUN_180085ea0`（`0x180085ea0`）：反编译失败，命令号→命令串构建体。本仓以 `CommandStringResolver`
   作唯一 seam，未注入返回 `Fail`，不静默降级。
2. `FUN_180082f90` 全量初始化链：`MP_SINGLE_ParseInitParam`（`FUN_180084e40`）、配置串拼接、
   `SetDllDirectoryW`、`FUN_180063000` 等仅取到调用点 → 按调用闭包逐步补。
3. `FUN_180083700` 资源线程循环体 → 按调用闭包逐步补（当前仅保留起线程 + `SetEvent`/`Join` 生命周期壳）。
4. `FUN_180084a30` 中 `VM_M_UnInitialize` / `DestroyGlobalInitToolInstance` / `FUN_180082d30` → 按调用闭包逐步补。
5. 单例 `+0xf8`（VmPath）、`+0x118` 配置字段及 `+0x190` `_logModeSync` 的读取点 → 按调用闭包逐步补。
6. 命令号→Server/SDK 回调的具体路由登记清单（原厂按 IAT/模块句柄动态解析，权威命令号表不在 5 个导出函数体内）
   → 由 `RegisterCommandRoute` 按调用闭包逐步登记，不预置猜测值。
7. 其余 **8154 个 .c** 非核心函数：按调用闭包逐步补，不猜。

## 构建

仅构建本工程（不跑全量构建）：

```bash
dotnet build framework/SunEyeVision.ModuleProxy/SunEyeVision.ModuleProxy.csproj
```
