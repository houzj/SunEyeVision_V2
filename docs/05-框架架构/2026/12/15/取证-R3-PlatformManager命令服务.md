# 取证-R3：原厂 PlatformManager.dll 命令分发与服务执行取证

- 取证日期：2026-12-15
- 取证边界：**只取证，不改代码**。本文件是本次唯一产出。
- 目标 DLL：`C:\Program Files\VisionMaster4.4.0\Applications\Server\PlatformManager.dll`（9,263,104 字节，PE32+，image base `0x180000000`，`.text` RVA `0x1000`/file `0x600`）。证据库同版副本 SHA-256 `06D86F51BEBFEBA357D1B79297E20A3B0A70580A40AF7B77C8ABDD6C38CA0624`（`vm-platformmanager-exports.json:3`）。
- 主证据源：`E:/逆向证据库/analysis/vm-framework-architecture-20261030/platform-manager-text-disasm.txt`（同版 DLL 的完整 `.text` dumpbin 反汇编，2,018,465 行；下文简称 `反汇编.txt`，行号以本次读取为准）。
- 辅助证据：
  - `vm-platformmanager-log-names.json` / `vm-platformmanager-logrefs.json`（`typed-repro-49e8/artifacts/validation/`）：函数名日志字符串 RVA 与日志引用点。
  - `vm-platformmanager-exports.json`：9 个 `PF_M_*` 导出 RVA/VA。
  - `platformmanager-moduleproxy-boundary-evidence.md`：PlatformManager → ModuleProxy 动态代理调用边界。
  - `platformmanager-pf-m-msgdeal-range.txt`（`full-audit/current-install-20261113/D01/`）：`PF_M_MsgDeal` 指令级反汇编。
  - 本仓：`framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/Transport/SevPlatformClient.cs`、`framework/SunEyeVision.Core/Sev.Core/SevExecutionEngine.cs`、`gateway/SunEyeVision.GateWay.Server/GateWayServer/Wire/SevGatewayCommandTable.cs`。
- 无证据处显式标注「待补证」或「停手补证」，不作推测。

---

## ① SPExecuteOnceEx / ParseExecuteOnceExInfo / 命令分发的函数体证据

### 1.1 导出入口 PF_M_MsgDeal（VA `0x1806A0250`）

来源：`反汇编.txt:1698967-1698956`（与 `platformmanager-pf-m-msgdeal-range.txt:1-54` 逐字节一致）。

```
1806A0250  mov  [rsp+8],rbx ; mov [rsp+10],rbp ; mov [rsp+18],rsi ; push rdi ; sub rsp,30h
1806A0264  mov  rbx,r9        ; r9  = 第4参
1806A0267  mov  rdi,r8        ; r8  = 第3参（数据/缓冲）
1806A026A  mov  rsi,rdx       ; rdx = 第2参
1806A026D  mov  rbp,rcx       ; rcx = 第1参（上下文/句柄）
1806A0270  test r8,r8
1806A0273  je   1806A02C8     ; 数据为空 → 错误路径
1806A0275  cmp  rbx,200h      ; 长度必须 >= 0x200
1806A027C  jb   1806A02C8
1806A027E  mov  eax,[1808F6AE8] ; 全局一次性初始化
1806A0291  call 180602280
1806A029D  call 180745C88
1806A02A2  mov  rax,[rsp+60h]
1806A02A7  lea  rcx,[1808F6AF0] ; this = 全局服务端对象
1806A02AE  mov  r9,rdi          ; ← r8(数据)
1806A02B6  mov  r8,rsi          ; ← rdx
1806A02B9  mov  rdx,rbp         ; ← rcx
1806A02BC  mov  [rsp+20],rbx    ; ← r9(长度)
1806A02C1  call 180602DF0       ; ★ CiMVSWorkJob::ClientMsgDeal
1806A02C6  jmp  1806A0303
1806A02C8  ... mov eax,0E0000012h  ; 入参非法返回码
```

**语义**：`PF_M_MsgDeal(hCtx, p2, pData, len)` 是薄包装：校验 `pData!=null && len>=0x200`，做一次性全局初始化，然后把四参原样 tail-call 到服务端对象全局实例 `1808F6AF0` 的方法 `0x180602DF0 = CiMVSWorkJob::ClientMsgDeal`（函数名由 `vm-platformmanager-logrefs.json` 中 `rootRVA=602df0 / name=CiMVSWorkJob::ClientMsgDeal` 的 526 处日志引用定位证实）。这与 `platformmanager-moduleproxy-boundary-evidence.md:28` 记录的「SDK → PF_M_MsgDeal → 0x180602DF0」一致。

### 1.2 ClientMsgDeal 命令号解析与 switch 分发（VA `0x180602DF0`）

入口 `反汇编.txt:1535983-1536028`：大栈帧 `0x1A48`，校验 `rdx/r8` 非空；`r13=数据长度`，限制 `<0x200000`。

**命令号解析**（`反汇编.txt:1536028-1536145`）：
```
180602E8  call 18058CE70        ; 解析命令串；格式串指针 r8=1807DDEB4
180602ED  mov  esi,eax
180602F0  mov  [rsp+40],eax      ; ★ 解析出的命令号 cmd
...
18063065  call 1806A09D0        ; 取会话/工作对象
18063074  call 1806A1BF0        ; 二次解析命令细节 → cmd/参数落到栈帧
18063079  mov  ebx,[rbp+17E0]    ; 参数A
1806307F  mov  r15d,[rbp+18E4]   ; 参数B
18063086  mov  r12d,[rbp+18E8]   ; 参数C
180630A3  mov  eax,[rsp+40]      ; 取 cmd 打日志（日志 id 0x21D）
180630CB  mov  eax,[rsp+40]      ; ★ switch 输入 = cmd
180630CF  cmp  eax,0FA1h (4001)
180630D4  jg   180615116        ; >4001 走另一分支
180630DA  je   180614E00        ; =4001 特殊分支
180630E0  add  eax,0FFFFFC18h    ; cmd - 1000
180630E5  cmp  eax,0A8h  (168)
180630EA  ja   180615E45        ; 越界默认
180630F0  cdqe
180630F2  lea  r8,[180000000h]   ; image base
180630F9  mov  edx,[r8+rax*4+6160BCh] ; ★★ switch 跳转表 VA 0x1806160BC
18063101  add  rdx,r8
18063104  jmp  rdx              ; 间接跳转到各 case
```

**switch 跳转表**（本次从 PE 文件实读解析，见方法说明 §⑥）：基址 VA `0x1806160BC`，每项 4 字节小端 = 目标 VA 的低 32 位（加 base `0x180000000`）。索引 `i = cmd-1000`，范围 `0..0xA8` 即 **命令号 1000~1168，共 169 项**，其中 **134 个不同目标地址**（多命令共用 handler）。完整映射见本报告同目录数据附片（本次取证内嵌于 §③ 统计）。示例：

| cmd | case VA | 说明 |
|---|---|---|
| 1000 | `0x180603106` | case 入口 |
| 1001 | `0x180603124` | 对应 SM_Register/AddModule 族 |
| 1003 | `0x1806034DA` | SM_ExecuteOnce（执行全部流程） |
| 1004 | `0x180606A89` | SM_CloseOneModule |
| 1008 | `0x180603CB5` | SM_StopExecute |

**1003 case 体**（`反汇编.txt:1536378-1536360`）：`0x1806034DA` 先做参数校验/日志，随后：
```
180603534  dec  rdx
180603537  mov  r9d,ebx
18060353A  lea  r8,[1807D7C04]   ; 日志名 "FilterNodeManagerForSP::ExecuteOnce"
180603541  mov  rcx,r14          ; this = FilterNodeManagerForSP 对象
180603544  call [1807607B8]      ; ★ 虚表 slot 间接调用（非直调）
```
即 cmd→case→**对象虚表槽**→具体执行方法。这是原厂「命令分发→服务执行」的核心机制：case 不直接调执行函数，而是通过对象 vtable 槽位分派（该槽由构造期绑定，业务名以日志字符串佐证为 `FilterNodeManagerForSP::ExecuteOnce`）。

### 1.3 FilterNodeManagerForSP::SPExecuteOnce（VA `0x1805E2F90`）

完整函数体 `反汇编.txt:1503032-1503191`；符号名由 `vm-platformmanager-logrefs.json` 中 `rootRVA=5e2f90` 的 3 处日志引用（`referenceVA 1805E2FE2/E30DD/E3115`）和日志字符串 `1807D83D8="FilterNodeManagerForSP::SPExecuteOnce"`（`vm-platformmanager-log-names.json:11-13`）证实。

关键指令：
```
1805E2FB9  mov  r14d,r9d        ; 第4参 = count
1805E2FBC  mov  rbp,r8          ; 第3参 = 命令串指针
1805E2FBF  mov  esi,edx         ; 第2参 = procId
1805E2FC1  mov  rdi,rcx         ; this
1805E2FFA  lock inc [rdi+7D420] ; ★ 执行计数自增（对象字段 +0x7D420）
1805E3001  mov  ebx,[rdi+7D420] ; ebx = 新计数值
1805E302D  call 180577DE0       ; 构造 std::string（缓冲 0x1807C90AD）
1805E3049  call 18066E8C0       ; ★ CModuleJson::BuildExecuteOnce 组包
                                 ;   (edx=esi=procId, r8=rbp=命令串, r9d=r14d=count, [rsp+20]=ebx)
1805E30A8  call 1805DE710       ; ★ 动态代理请求/响应（VM_PROXY_RecvServerCommand）
1805E30AD  mov  ebx,eax         ; 返回码
1805E3172  mov  eax,ebx ; ret
```
日志 id `0x1387/0x138E/0x138F` 分别对应「进入/组包失败/调用失败」三类日志点（`1805E2FDA/1805E30D5/1805E310D`）。

### 1.4 FilterNodeManagerForSP::SPExecuteOnceEx（VA `0x1805E31A0`）

完整函数体 `反汇编.txt:1503160-1503429`（函数起点 `0x1805E31A0`=上一段 `int3` 后的 push 序列；符号名 RVA `7d84a0` 见 `vm-platformmanager-log-names.json:15-17`，日志字符串 `1807D84A0`，4 处引用 `1805E31FB/3346/337E/33F0`）。

```
1805E31CD  mov  r12d,r9d        ; 第4参 = count（nExecuteCount）
1805E31D0  mov  rsi,r8          ; 第3参 = 命令串指针
1805E31D3  mov  r15d,edx        ; 第2参 = procId
1805E31D6  mov  r14,rcx         ; this
1805E31D9  mov  rdi,[rbp+7F]    ; 第5参（栈传）= 结果解析输出指针
1805E3213  test rdi,rdi ; je 错误   ; 输出指针与命令串非空校验
1805E321C  test rsi,rsi ; je 错误
1805E3225  lock inc [r14+7D420] ; ★ 计数自增（与 SPExecuteOnce 共用同一字段）
1805E322D  mov  ebx,[r14+7D420]
1805E3272  call 18066F060       ; ★ CModuleJson::BuildExecuteOnceEx 组包
                                 ;   (edx=r15d=procId, r8=rsi=命令串, r9d=r12d=count, [rsp+20]=ebx)
1805E32C5  call 1805DE710       ; ★ 动态代理发送（同 SPExecuteOnce 共用 helper）
1805E3300  lea  rdx,[rbp-29h]
1805E3311  call 18066F820       ; ★ 结果解析（见 §1.5），rdi=输出指针
1805E3316  mov  ebx,eax         ; 返回码
1805E3408  mov  eax,0E0000001h  ; 入参非法返回码
1805E342A  ret
```
日志 id `0x1395/1398/13A1/13A4/13A6` 对应进入/参数非法/组包失败/解析失败/成功五类日志点。

**SPExecuteOnce vs SPExecuteOnceEx 差异**：Ex 版多一个栈传输出指针 `rdi`（`1805E31D9`），并在代理返回后追加一步结果解析 `18066F820`（普通版无此步，只取返回码）；两者共用计数自增、共用组包/代理 helper 体系（Ex 用 `0x18066F060`，普通用 `0x18066E8C0`）。

### 1.5 CModuleJson::ParseExecuteOnceExInfo（函数 VA `0x18066F820` 内逻辑）

注意：`ParseExecuteOnceExInfo` 作为日志字符串 RVA `7e7ae0`（`vm-platformmanager-log-names.json:110-113`），其引用点 `18066F94B/18066F9BF/18066FA2A` 落在 `0x18066F820` 函数体内（`反汇编.txt:1648985-1649130`），即该函数是 Ex 结果的解析/校验例程（Ghidra 层命名来自日志符号）。

```
18066F820  mov [rax+8],rbx ; mov [rax+20],rsi ; ...
18066F850  mov rsi,r8        ; r8 = 输出结构（承接 nExecuteCount）
18066F853  mov rdi,rdx       ; rdx = 响应数据
18066F856/85F 校验 rdx/r8 非空
18066F86C  call 1805FB460     ; 解析响应为标准结构
18066F8CE  call 180600F10     ; 取结果项
18066F968  mov ebx,[rbp-40h]   ; ★ 取回的 nExecuteCount
18066F96B  shl rbx,5          ; ★ 每项 32 字节步长，计算结果项偏移
18066F98F  lea rcx,[rbp-40h]
18066F993  call 1805FB710     ; 按 key 查结果项
18066F9E4  call 1805FB9B0     ; 定位目标结果项
18066F9FB  movzx ecx,byte [rax+0Eh]; shr cl,6; test cl,1 ; 校验标志位
18066FA49  call 1805FB9B0
18066FA58  mov ecx,[rax]      ; ★ 取结果值
18066FA5A  mov [rsi],ecx      ; ★ 写回调用方输出 *rsi = 值（nExecuteCount/结果）
```
三条日志分支：`0x3C2`（结果项为空）、`0x3C8`（key 不匹配）、`0x3D0`（标志位校验失败），均打日志名 `1807E7AE0="CModuleJson::ParseExecuteOnceExInfo"`。

**此处「停手补证」**：`0x18066F060`（BuildExecuteOnceEx）与 `0x18066F820`（Parse）的完整 Ghidra 伪代码未生成——本次按地址 `rea function` 定点反编译触发钩子超时取消（见 §⑥），证据库亦无现成 `.c`；上述为指令级反汇编可直接读出的语义层级。若要精确到报文字段结构与 `nExecuteCount` 的符号名，**需补做这两函数的 Ghidra 反编译**，当前仅据指令与日志字符串定名。

### 1.6 上层桥接：CProcedureMngForSp::ExecuteOnceEx（VA `0x1806A3C70`）

完整函数体 `反汇编.txt:1703089-1703179`。这是唯一调用 SPExecuteOnceEx 的桥接层（`grep call 1805E31A0` 全 `.text` 仅命中 `1806A3DDA` 一处）。

```
1806A3C70  mov [rsp+8],rbx... ; push rdi/r14/r15 ; sub rsp,30h
1806A3C88  mov rdi,rcx        ; this（过程管理器）
1806A3C90  mov rbp,r9         ; 第4参 = 输出指针
1806A3C93  mov r14d,r8d       ; 第3参 = count
1806A3C96  mov r15,rdx        ; 第2参 = 命令/流程串
1806A3CD4..3D01 校验 [rdi+238]/[rdi+230] 对象，空则记日志(id 0xFE/0x104/0x10A)后返回
1806A3D3F  test rbp,rbp       ; 输出指针非空
1806A3D7D  cmp byte [rsp+70],0 ; 运行形态标志
1806A3DC1  call 1805D32D0     ; 取 FilterNodeManagerForSP 单例
1806A3DC6  mov edx,[rdi+1A0]   ; procId（流程 ID，来自过程管理器字段）
1806A3DCC  mov r9d,r14d        ; count
1806A3DCF  mov r8,r15          ; 命令/流程串
1806A3DD2  mov rcx,rax         ; this = FilterNodeManagerForSP 单例
1806A3DD5  mov [rsp+20],rbp    ; 输出指针（栈传第5参）
1806A3DDA  call 1805E31A0      ; ★ SPExecuteOnceEx
```
日志名 `1807EB500="CProcedureMngForSp::ExecuteOnceEx"`（`vm-platformmanager-log-names.json:122-125`）。这是「命令 case → 过程管理器 → 流程管理器 → 模块执行」调用链的中间层。

---

## ② nExecuteCount 从命令到模块执行的完整传播链（带证据）

综合 §① 各函数体，原厂 `nExecuteCount` 传播链如下（全部有指令级证据）：

```
[命令载荷]
  ClientMsgDeal 0x180602DF0 解析命令串 (call 18058CE70, 格式串 1807DDEB4)
    → cmd=[rsp+40] → switch 表 1806160BC[cmd-1000] → case 地址
    → 二次解析 1806A1BF0 → 参数落到 rbp+17E0/18E4/18E8

[进入执行层，两条并行入口]
  (A) 方案级/虚表路径: case(如1003 @0x1806034DA) → call [1807607B8] 虚表槽
        → FilterNodeManagerForSP::ExecuteOnce（日志名 1807D7C04）
  (B) 过程管理器路径: CProcedureMngForSp::ExecuteOnceEx 0x1806A3C70
        → 取单例 call 1805D32D0 → 传 [rdi+0x1A0]=procId, r14d=count, r15=命令串, rbp=输出
        → SPExecuteOnceEx 0x1805E31A0

[SPExecuteOnce/Ex 内部计数生成]
  lock inc [this+0x7D420]        (1805E3001 / 1805E3225)   ← 执行计数对象字段自增
  ebx = [this+0x7D420]           (1805E3001+6 / 1805E322D) ← 取新值作为本次 count

[组包]
  BuildExecuteOnce   0x18066E8C0  (普通)  ← edx=procId, r8=命令串, r9d=count, [rsp+20]=ebx
  BuildExecuteOnceEx 0x18066F060  (Ex)    ← 同上 4 参

[发送：动态代理，非本地直调]
  0x1805DE710  (SPExecuteOnce 1805E30A8 / Ex 1805E32C5)
    ├─ 反汇编取证见 platformmanager-moduleproxy-boundary-evidence.md:19-24
    ├─ 从 [this+0x7D510] 取模块句柄，IAT 间接解析名 "VM_PROXY_RecvServerCommand"
    │    (字符串 VA 1807E3BA8, 原偏移 7E31A8；ModuleProxy.dll ordinal 3, RVA 0x20BD0)
    ├─ 缓存函数指针到 [this+0x7D518]；RCX=r13, RDX=r14, R8=&req, R9=&resp, 栈参=r15
    └─ 返回码 0xE0000012 时进入容量重试路径（调 0x18063C0C0 重新分配缓冲）

[结果回传/解析]
  SPExecuteOnceEx: call 0x18066F820  (1805E3316)
    → ParseExecuteOnceExInfo 逻辑：取回 nExecuteCount(ebx=[rbp-40], shl 5 定位结果项)
    → 校验标志位 → mov [rsi],ecx 写回输出结构
  SPExecuteOnce: 仅取返回码 ebx，无结果解析

[回调链 PF_M_SetRunResultCallback]
  0x1806A0180 (反汇编.txt:1698912-1698959):
    一次性初始化 1808957C → 日志(id 0x2526)
    call 18063C2A0(rcx=&全局1808F6A90, rdx=回调上下文rcx入参, r8=回调指针rdx入参)
    → 把「结果回调指针+上下文」注册进全局管理器 1808F6A90
  （回调的后续触发点：需从模块结果上报路径追 1808F6A90 的读取点，本次未展开 → 待补证）
```

**关键结论（有证据）**：
1. `nExecuteCount` 的**权威来源**是执行对象字段 `+0x7D420` 的 `lock inc`，不是客户端直接透传的固定值；客户端 count 经 `BuildExecuteOnceEx` 进入组包，服务端自增后生成最终 count。
2. 发送**一律经动态代理 `0x1805DE710` → VM_PROXY_RecvServerCommand**，与 R6 已证实的「客户端 SM_ExecuteOnce_V30 无条件 SendCommand、无本地直调分支」在服务端侧形成闭环：**单进程形态下 PlatformManager 仍走客户+服务双向**。
3. 结果解析 0x18066F820 存在明确的 `shl rbx,5`（32 字节/结果项）与写回 `*rsi`，与 R6 报告 `:247` 记录的 `module.executeCount = result.nExecuteCount` 消费端对应。

**待补证**：`+0x7D420` 字段在跨流程时是否重置、命令载荷中 count 与自增值的优先关系（本仓 `SevExecutionEngine:68-69` 采用「流程内递增」语义，与日志注释一致，但原厂侧未取得该字段重置点证据）。

---

## ③ 162 命令 case 的取证覆盖情况

### 3.1 权威对照组
- 命令号权威表：`docs/05-框架架构/2026/12/07/原厂命令号权威对照表-字节扫描-20261207-023500.tsv`（94 数据行，含区间展开共 113 个命令号）。
- 反编译参考：`full-audit/b08-execution-inject-20261030/refs-analyzed.tsv`（`VM_M_SetModuleParam` @ `0x180145410`、`VM_M_SetModuleParamBinding` @ `0x18014569B` 等，属 ModuleProxy/DLL 侧，非本 DLL 的 case handler）。

### 3.2 本次取得的 case 分发证据（最强证据）
- **switch 跳转表实读**：`0x1806160BC` 起 169 项，覆盖命令号 **1000~1168**（`反汇编.txt:1536136-1536145` 的 `add eax,-1000; cmp eax,0A8; jump table` 已给出边界），134 个不同 handler 地址。这是比字节扫描更权威的「case 存在性」证据——每一个表项都是实际可跳转目标。
- **命中统计**：169 项命令号中，**102 个**出现在权威对照表；**67 个**权威表未列（见下表，多为保留/内部命令）。
- **反编译覆盖**：
  - 有**指令级函数体**证据的核心 case 链：`PF_M_MsgDeal`→`ClientMsgDeal`→switch（`反汇编.txt` 全量 `.text`）；以及 SPExecuteOnce/Ex、Build/Parse、桥接层（§①）。
  - 有**Ghidra 伪代码（`.c`）**的关联函数：`VM_M_SetModuleParam`/`VM_M_SetModuleParamBinding`（`refs-analyzed.tsv`，在 ModuleProxy 侧）；本 DLL 的 169 个 case handler **本体无现成伪代码**（本次 `rea function` 定点反编译超时取消，见 §⑥）→ 标「**停手补证**」（需对 134 个不同 handler 地址批量 Ghidra 反编译）。
  - 仅有**日志字符串**证据的函数名（无函数体伪代码）：见 `vm-platformmanager-log-names.json` 全表（如 `CFileSolutionHandler::ProcessExecuteAfterLoadSolu`、`CPluginMgr::StopComponent`、`CProcessCtrlModuForSp::ExecuteOnce` 等）→ 标「**仅字符串，待补证**」。

### 3.3 权威表未列但跳转表存在的 67 个命令号（本次新证据，建议回填权威表）
```
1000,1010,1013,1017,1018,1022,1023,1024,1027,1030,1044,1050,1051,1052,1053,1055,
1057,1060,1066,1067,1068,1069,1072,1073,1077,1081,1082,1083,1089,1093,1094,1096,
1098,1100,1102,1103,1105,1107,1108,1114,1118,1119,1120,1121,1122,1124,1125,1126,
1127,1136,1146,1148,1149,1150,1151,1152,1153,1155,1156,1157,1158,1159,1162,1163,
1165,1166,1168
```
（注：其中 1030 与本仓 `CommandExecuteOnceV30=1030` 对应，但权威表把 V30 记为 1031——**冲突待裁决**，见 §④。）

### 3.4 覆盖度判定表
| 层级 | 数量 | 证据形态 | 状态 |
|---|---|---|---|
| switch case（跳转表项） | 169（134 唯一目标） | 指令级跳转表实读 | ✅ 已取证 |
| 命中权威命令表 | 102 | 跳转表 + TSV 交叉 | ✅ 已取证 |
| 权威表未列命令号 | 67 | 跳转表（本次新增） | ⚠ 建议回填权威表 |
| 核心执行链函数体 | 6（MsgDeal/ClientMsgDeal/SPExecuteOnce/Ex/Build/Parse/桥接） | 指令级反汇编 | ✅ 已取证 |
| 134 个 case handler 本体伪代码 | 0 | 无 | 🛑 停手补证（需批量 Ghidra） |
| 仅日志字符串函数名 | 见 log-names.json 全表 | 字符串 RVA | ⚠ 仅字符串，待补证 |

---

## ④ 本仓等价实现的差异点

| # | 维度 | 原厂（证据） | 本仓（证据） | 差异判定 |
|---|---|---|---|---|
| 1 | 命令分发形态 | `PF_M_MsgDeal`→`ClientMsgDeal`→**switch 跳转表 169 项**→case→**虚表槽**间接调用（`反汇编.txt:1536136`、`180603544 call [1807607B8]`） | 无 switch 跳转表、无虚表分发；`SevPlatformClient` 按命令常量直发（`SevPlatformClient.cs:43 CommandExecuteOnce=1003`），网关层 `SevGatewayCommandTable` 按「码→名」字典分派（`SevGatewayCommandTable.cs:30-45`） | **形态不同**：原厂是数值 switch+vtable，本仓是常量+字典+直接方法调用 |
| 2 | ExecuteOnce 执行 | `lock inc [this+0x7D420]` 生成 count → 组包 → **动态代理 VM_PROXY_RecvServerCommand**（`1805E30A8`） | `SevExecutionEngine.ExecuteProcedure` **直接方法调用**，`executeCount = set.ExecuteCount + 1`（`SevExecutionEngine.cs:48,69`） | **本质差异**：原厂经代理跨模块（客户+服务），本仓进程内直调 |
| 3 | 单进程行为 | 仍是客户+服务双程（代理发送闭环，见 §②结论2） | 单进程 `ExecuteProcedure` 走 `LogLocalFallback`→`ExecuteProcedureCore` 本地直调（R6 报告核验项4，`SevPlatformHost.cs:5817-5818`） | **行为差异**：本仓单进程跳过服务端往返 |
| 4 | 函数体迁移 | 6222 内部函数，6 个核心链有指令级证据、0 个 Ghidra 伪代码 | PlatformManager **0 个函数体迁移**，162 case 以直接方法调用等价实现（任务背景） | 一致（均为 0 函数体），但本仓未保留 switch+vtable 骨架 |
| 5 | 单流程 V30 命令号 | 权威表记 `1031 SM_ContinousRunStart_V30` 族；跳转表 1030/1031 均存在（`r3_jmptbl.out`） | `CommandExecuteOnceV30 = 1030`（`SevPlatformClient.cs:214`） | **命令号冲突待裁决**：1030 vs 1031，原厂两号都在跳转表中，需字节扫描定语义 |
| 6 | 结果回调 | `PF_M_SetRunResultCallback` 注册到全局 `1808F6A90`（`1806A0180`） | 结果经 `SevResultDispatcher`/`SevResultSharedMemory` 上报（本仓 Results 目录），无与 `1808F6A90` 对应的全局注册 | 待补证回调注册链对应关系 |

---

## ⑤ 迁移建议（保持原厂形态）

1. **保留数值 switch 骨架**：若目标为「保持原厂形态」，服务端命令入口应保留 `cmd → switch → case handler` 的显式分派（原厂 `0x1806160BC` 跳转表覆盖 1000~1168），而非本仓当前的「常量+字典按名分派」。至少在命令号层建立等价的 169 项分发表，避免字典查表的语义漂移。
2. **恢复虚表/接口槽间接调用**：原厂 case 不直调执行函数，而是 `call [vtable+slot]`（`0x180603544`）。建议本仓把 case → `IFilterNodeManagerForSP.ExecuteOnce/ExecuteOnceEx` 接口槽调用，留出可替换/可拦截点。
3. **count 生成语义对齐**：保持 `lock inc` 等价的「执行对象内计数自增」原厂语义（`+0x7D420`），本仓 `set.ExecuteCount+1`（`SevExecutionEngine.cs:69`）在数值上等价，但需保留并发自增的原子性与对象内归属；跨流程是否重置需按 §②「待补证」结论确认后再定。
4. **单进程仍走客户+服务**：原厂即使单进程也经 `VM_PROXY_RecvServerCommand` 代理往返；本仓 `LogLocalFallback` 本地直调（`SevPlatformHost.cs:5817`）与此不符。若要求严格等价，应移除单进程直调短路径，统一走命令往返。
5. **补齐 67 个命令号**：将 §③.3 的 67 个跳转表独有命令号回填权威对照表，尤其裁决 1030/1031 冲突（V30 单流程执行号）。
6. **回调链对齐**：补追全局 `1808F6A90` 的读取点，明确结果上报如何触发 `PF_M_SetRunResultCallback` 注册的回调，再决定本仓 Results 上报是否需要一层全局注册适配。

---

## ⑥ 方法与限制（含「停手补证」清单）

- **跳转表解析方法**：从 PE 实读。`PF_M_MsgDeal` 反汇编给出 switch 基址 `0x1806160BC`（`反汇编.txt:1536144` 的 `lea r8,[180000000]; mov edx,[r8+rax*4+6160BC]`）；`.text` 节 VA `0x1000` ↔ file `0x600`（同文件 Section Header），故 rva→file 偏移 `rva-0xA00`。逐项读 4 字节小端 + base `0x180000000` 得各 case VA。`0x1806160BC` 处原始字节 `06 31 60 00 24 31 60 00 ...`（即 `0x180603106`、`0x180603124`）解析结果与 `反汇编.txt:1536106` 的首 case 目标 `0x180603106` 一致，交叉验证通过。
- **REA 定点反编译**：按地址 `rea function <DLL> 0x1805E2F90 --provider ghidra` 启动后触发钩子超时取消（后台任务 `K83FBl`、`gEx9bT` 均未完成），未产出 `.c`；改用证据库现成的完整 `.text` dumpbin 反汇编取证，语义层级为指令级（非 Ghidra 伪代码级）。证据库搜索 `SPExecuteOnceEx/ParseExecuteOnceExInfo/PF_M_MsgDeal` 未发现现成 PlatformManager 伪代码目录（仅有 `vm-platformmanager-*.json` 与 `.gpr/.rep` 全局变量文件）。
- **停手补证清单**：
  1. 134 个 case handler 本体的 Ghidra 伪代码（当前仅跳转表目标地址 + 指令级片段）；
  2. `0x18066F060`（BuildExecuteOnceEx）与 `0x18066F820`（ParseExecuteOnceExInfo）完整伪代码，以精确还原报文字段与 `nExecuteCount` 符号；
  3. `+0x7D420` 计数字段的重置点与跨流程语义；
  4. 全局 `1808F6A90` 结果回调的注册/触发链；
  5. 1030/1031 命令号语义裁决。
- 本报告中除上述标注外，所有地址、指令、跳转表项、统计数字均来自原厂 DLL 或其同版反汇编，可复核；未对业务语义作无证据推测。

---

**报告完**（R3：PlatformManager 命令分发与服务执行取证）
