# 原生证据总表：图像源控件 → 执行 → 结果回显 链路

本目录存放「图像源控件、工作流执行、结果回灌与结果区显示」这条链路上，
**原厂实现侧**的本地反编译产物。规则：没有这里的证据，不改对标代码。

## 链路 DLL 清单与状态

| DLL | 角色 | SHA256 | 反编译位置 | 规模 |
|---|---|---|---|---|
| `Module(sp)/x64/Collection/ImageSourceModule/ImageSourceModule.dll` | 图像源算法与参数命令（原生） | `f88a4550…c6c8` | `ImageSourceModule/` | 1049 函数 / 860 有函数体 |
| `…/ImageSourceModule/ImageSourceModuleCs.dll` | 图像源托管参数类、模型序列化 | `1f7c52ab…a35c` | `ImageSourceModule/managed/` | 845 行 |
| `…/ImageSourceModule/ImageSourceModuleControl.dll` | 参数页控件（托管 WPF） | — | 既有：`decompiled/ModuleControls/ImageSourceModuleControl/` | 完整 |
| `Server/PlatformManager.dll` | 引擎：模块表、命令分发、结果调度（原生） | `bcfe0fa1…901b` | `PlatformManager/` | 6222 函数 |
| `ModuleProxy/x64/ModuleFrame.dll` | 模块基类、结果分发器、模块代理（原生） | `7e3d66eb…8ccb` | `ModuleFrame/` | 11033 函数 |
| `Module(sp)/x64/Global/GlobalVariableModule/GlobalVariableModule.dll` | 全局变量表真源（原生算法模块） | `e2997c67…6c5a` | `GlobalVariableModule/`（1876 个函数有函数体 / 全量 2095） | 2095 函数 / 831 字符串 |

| `PublicFile/x64/iMVS-6000PlatformSDK.dll` | C API 层：句柄、参数、执行、结果查询（原生） | `f5129789…2a4e` | `iMVS-6000PlatformSDK/`（索引 + 19 个链路关键接口） | 全量 30083 函数见下 |
| `PublicFile/x64/SMQComm.dll` | 消息队列通信（原生） | `7ab516a1…d361` | `SMQComm/` | 919 函数 |
| `PublicFile/x64/scommunication.dll` | 通信辅助（原生） | `d28a9901…e6cf` | `scommunication/` | 524 选中 / 448 有函数体 |

> 2026-12-05 更正：这两项此前登记为「单进程形态不需要」，与事实不符。原厂服务端形态由
> `IMVS_CREATE_HANDLE` 的 `nHandleType` 选择（1 自起监听 / 2 连远端 / 3 Winsock+SM_Init），
> 跨进程传输底层就是 `scommunication.dll` 里的 nanomsg / HKR MQ / PCIe 队列（地址形态 `tcp://ip:port`），
> 因此服务端模式必须迁移，见任务 C1–C7 与 `docs/05-框架架构/2026/12/05/平台运行形态与句柄模式-20261205-230946.html`。

托管层（平台 SDK、Core、WPF 控件、XmlParser）既有反编译在
`legacy/docs/07-工具逆向/decompiled/Managed/`，本链路用到的是
`VM.Core.Project`、`VM.PlatformSDKCS.Project`、`VMControls.WPF`、`Apps.XmlParser.Project`，均已存在。

## 未入库但已在本地

| 目标 | 全量位置 | 说明 |
|---|---|---|
| `iMVS-6000PlatformSDK.dll` | `.testdata/rea/imvs6000-pseudocode/`（30083 个 .c + `functions.tsv`） | 体积大、文件多，整目录不入库；仓库内保留索引与链路关键接口 19 个，缺哪个函数可按 `functions.tsv` 的地址回该目录取 |
| `ModuleProxy.dll` | `.testdata/rea/moduleproxy-pseudocode/`（8157 函数） | 远程模块代理；本地模式不在链路，服务端模式按 C3/C5 迁入 |

`.testdata/` 受 `.gitignore` 保护，若被清理可按本文的「复现」重建。

## 已定位的实现级证据（后续对照起点）

| 主题 | 证据 |
|---|---|
| 勾选集合增删 | `PlatformManager/…`、`ImageSourceModule/functions/0x1800145f0.c:787`（`SelectExecutePic`）、`:847`（`CancelExecutePic`）、`:849`（`DelAllExecutePic`） |
| 执行取图分模式 | `ImageSourceModule/functions/0x18000d820.c:1096/1187`（`ExecuteType==1` 直接取 `CurrentImagePath`）、`:1132/1307`（`ExecuteType==2` 走执行列表与索引 `this+0x24878`） |
| 参数命令接收 | `ImageSourceModule/functions/0x1800145f0.c`（`CMyAlgorithmManager::SetParam`） |
| 参数读取 | `ImageSourceModule/functions/0x180012770.c`（`CMyAlgorithmManager::GetParam`，`AutoPlay` 落 `this+0xa4`） |
| 界面调用约定 | `decompiled/WpfControls/VMControls.WPF/ImageListPanelBase.cs:1314-1336 / 1611-1625 / 1640-1655 / 1685-1730` |

## 复现与分批（大文件按批跑）

```powershell
# 每个函数的反编译时限（秒）；大批量时调大
$env:REA_GHIDRA_DECOMPILE_TIMEOUT_SECONDS = "1800"
```

```text
# 首次：单批限制数量
decompile_all(output_directory="<repo>\legacy\docs\07-工具逆向\native\<目标>", layout="address", limit=300)
# 续跑：目录与首次一致，resume:true 跳过已完成
decompile_all(output_directory="<repo>\legacy\docs\07-工具逆向\native\<目标>", layout="address", limit=300, resume=true)
```

客户端请求超时不等于反编译失败：先查 `decompile-index.json` 里 `written` 计数，
未完成的用 `resume` 继续。

## 默认参数与 ROI 链取证索引（T2）

本节用于把「模块创建 → 默认参数 → 默认 ROI → 保存重开」这条链的可复用证据固定下来；
专项分片索引见 `default-param-roi-chain.tsv`。

| 链 | 原生证据 | 本方落点 / 差距 |
|---|---|---|
| SDK 默认参数 | `iMVS-6000PlatformSDK/functions.tsv:5392` → `IMVS_SetDefaultParamList` @ `0x18064a420`；`sdk-ledger.tsv:162` | `NativeMethods.cs:886` 已是托管 seam；`SevCorePlatformBackend.cs:966` 的 `TryResetModuleParams` 清用户覆盖层；T5 需按原生伪代码核对覆盖范围与错误码 |
| 模块创建族 | `VM_M_AddModuleNode` @ `0x180139760` 等导出台账 | 创建后是否统一调用默认参数恢复需 T5 逐函数核对 |
| ROI XML 序列化 | `ModuleFrame/01639_180088290_FUN_180088290.c:734-735 / 880-887 / 908 / 923-942 / 1044-1076`，错误标记 `CGenSolutionDesc::WriteROIXml` | `ROISelecter.cs` 已逐行迁移；屏蔽区仍缺统一框架入口 |
| ROI 类型名映射 | `ModuleFrame/01644_18008bd00_FUN_18008bd00.c:15-53`：`5 → linecaliper` 等 | `RoiType` 枚举需按此逐值核对 |
| ROI 二进制解析 | `ModuleFrame/01649_18008c540_FUN_18008c540.c:141-378`：type 5 = 2 字节头 + 0x20 载荷；type 1 = 2 字节头无载荷 | `RoiLineCaliper` 为 34 字节 `Pack=1`，可复用；多 ROI 上限 `0x3f` 待迁移 |
| 屏蔽区解析 | `ModuleFrame/01650_18008cec0_FUN_18008cec0.c:31-112` | 框架统一读写入口缺失（LineFind 验收 §13 G3） |
| 循环默认参数 | `ModuleFrame/03080_1801175c0_FUN_1801175c0.c:108-229`，`CTopoDataMgr::InitLoopDefaultParam` | 按用户决定暂停；恢复循环语义前不得作为 T5 前置 |

## 通信形态与命令映射取证索引（T6）

专项分片索引见 `comm-commands.tsv`（命令号映射、PF_CreateHandle 端口语义、语料库盘点）。要点：

- `SM_SetDefaultParamList` 命令号 `0x419`：SDK 侧 `06014_1806b7a30.c:32-40` 构造 `"%d-%u"` 消息；服务端 `PlatformManager/02119_180602df0.c:7901 case 0x419` 三重守卫后委派。
- `CClientManager::PF_CreateHandle` @ `0x1806165e0`（`04899_1806165e0.c`）：回环 `127.0.0.1`、默认端口 `0x15B4`(5556)、`nHandleType=2` 从平台管理器 `+0xc96c` 取端口。
- 语料库：SMQComm 全量 919 已入库；scommunication 448/524（缺 76 待 REA 分页补）；ModuleProxy 8154 与 Ghidra→C# 机械转写语料在 `.testdata/rea/`（转写语料仅作检索，不作迁移落点）。
- **模式 2 两进程往返实测（2026-12-06）**：16 条命令全部 OK（`tests/SunEyeVision.PlatformRoundtripHarness`，failures=0）。服务端对象图已补齐：远端 1020/1019 走 `TryCreateServerModule`/`TryAddServerModule`，引擎侧建表后用 `SevSolution.CreateProcedure`/`CreateModule` 按同 ID 建服务端流程/模块，`1003` 在服务端真实执行 ImageSource→Binarization（`ExecuteProcedure` 正常=True）；本地 mode-0 路径仍走 `TryCreateModule`，不重复建对象。
- **参数命令（1016）已接**：报文首参 `0x3f8` = 1016，写 `"%d-%u-Set*%s*%s"`（`05809_180667770:58`）、读 `"%d-%u-Get*%s*%u"`（`05810_1806679c0:134`），服务端分派 `PlatformManager/02119_180602df0:3723 case 0x3f8`；客户端/服务端已按该口径互通（测试台 AddImage 远端写入后服务端取图成功）。
- **下一批（T6 剩余）**：界面参数命令（`WriteString-%d#%d` / `WriteInt-` / `WriteFloat-` / `WriteBytes-`，`04994_1806318f0`）、二进制参数命令、删除侧服务端对象镜像、C1/C3/C5–C7 其余形态。

## 大文件反编译硬约束（T2 起）

1. **先查本地，再开 REA**：先用 `functions.tsv`、`sdk-ledger.tsv`、`exports-ledger.tsv`、已有 `.c` 文件定位；找不到才反编译。
2. **原生大 DLL 分片**：`decompile_all` 必须带 `output_directory`、固定 `layout`，用 `name` / `namespace` / `address_start` + `address_end` / `limit` 选工作集；同一目录同一时刻只允许一个任务。
3. **超时不是失败**：查 `decompile-index.json` 的 `written` 计数后用 `resume=true` 续跑；不换目录重跑。
4. **超大函数先摘要**：`analyze_function(detail="summary")` 取 body ranges，再用 `inspect_analysis_view` 分页读正文；`procedure_assembly` 只用于调用约定/指针运算不清的场景。
5. **证据必须落盘**：DLL SHA256 + 函数地址 + 伪代码文件:行号；REA 会话关闭后证据不算存在。
6. **托管大程序集分页**：`inspect_managed_artifact(detail="summary")` 定身份，`inspect_managed_members` 用 `type_names` 收窄，避免整包读入。

## 工作顺序（本项目长期规则）

1. 先确认该行为在原厂由哪个 DLL / 函数承担；
2. 反编译到本地（本目录），记录 SHA256 与地址；
3. 逐行对照，产出「一致 / 未实现 / 不一致+原因」清单；
4. 需要时先改中性名，再迁移；
5. 没有第 2 步，不做第 4 步。

## 保存 / 加载 / 关闭方案：证据覆盖（2026-12-05 核对）

| 需要的东西 | 本地是否有 | 位置 |
|---|---|---|
| 引擎命令分发（含 case 0x43d 保存 / 0x43e 加载） | 有，全量函数体 | `PlatformManager/02119_180602df0_FUN_180602df0.c`（10667 / 10962 行） |
| PlatformManager 其余全部函数 | 有，6222 个函数体 | `PlatformManager/` |
| ModuleFrame 全部函数（模块基类、结果分发） | 有，11033 个函数体 | `ModuleFrame/` |
| SDK 侧保存/加载入口与内部构造 | 有 | `iMVS-6000PlatformSDK/05327_…SaveSolution.c`、`05329_…LoadSolution.c`、`05805_180665c60…`、`05808_180666cb0…`、`05807_1806668e0…` |
| 加载命令码 | 有 | `05808_180666cb0_FUN_180666cb0.c:418`（`local_968 = 0x43e`） |
| 客户端保存/加载回调 | 有 | `legacy/docs/07-工具逆向/decompiled/Managed/VM.Core.Project/VM.Core/VmSolution.cs:3464-3572` |
| 客户端模块懒加载 | 有 | 同目录 `VmModuleSet.cs`（`get_Modules` / `LoadModules`） |
| SDK 其余函数 | **全量在本地但未入库** | `.testdata/rea/imvs6000-pseudocode/`（30083 个 .c + `functions.tsv`） |

唯一还缺的**不是函数体**，而是“`case 0x43d/0x43e` 里虚表槽位（`vtable+0x40/+0x48`）指向哪个类方法”的地址映射；
目标函数体在 `PlatformManager/` 全量集合里已经存在，解析出地址后可直接按文件名找到，不需要再反编译新文件。

### 原厂保存/加载实现位置与步骤（已在本底，2026-12-05 确认）

实现体在 **ModuleFrame.dll**，不在 PlatformManager：
- 保存：`ModuleFrame/01112_180049430_FUN_180049430.c`（1022 行）
- 加载：`ModuleFrame/01108_180047a20_FUN_180047a20.c`（1009 行）

保存步骤（按该文件内的日志标记行号）：
200 [Save Solution][Async Begin] → 359 solution data directory →
531 get module list from procedure → 629 get procedure list →
692 Save running policy → 707 Save global var binding →
718 Save procedure data → 729 Save module param binding → 779 [Async End]

加载步骤：
176 [Load Solution][Async Begin] → 303 目录/文件读取 →
456 get module list from procedure → 581 Get procedure list →
713 Load module data → 862 wait load threads →
962 全局变量模块处理 → 995 Loading solution data used

迁移映射（本方 → 应改成）：
`SevSolutionPackageCodec`（包读写）对应此处的文件/目录读写；
`SevSolutionFileStore`（对象图构建）应拆成“引擎侧建表（对应 module list/procedure data/param binding）”
与“客户端懒加载投影”，不再在文件还原里直接建客户端节点。


## 全局变量表真源（2026-12-05 新增）

`GlobalVariableModule.dll`（442,880 B，SHA256 `e2997c67316e4428211494f8dfddc95cb3a3682e010b870d67dfb231bc0c6c5a`）
是变量表的**唯一生产者**。此前只迁了托管参数类 `GlobalVariableModuleCs.dll`，所以
`VarCount` / `VarGroupInfo` / `GlobalValueList` 没有任何写入方，对话框读表即报「参数错误」。

关键契约（文件:行号，均在 `GlobalVariableModule/functions/` 下）：

| 项 | 证据 | 结论 |
|---|---|---|
| 元素大小 | `0x18001c5a0.c:321-352` | `*param_5 = count * 0x498`；逐条 0x498 字节拷出；缓冲不足返回 `-0x1fffffee` |
| `VarCount` | `0x18001c5a0.c:358-375` | 十进制字符串（`"%d"`），`*param_5 = len + 1` |
| `GlobalValueList` | `0x18001c5a0.c:309-356` | 二进制数组，每条 `0x498`，与 `Marshal.SizeOf(IMVS_VARIABLE)` 一致 |
| `GlobalValueList-str` | `0x18001c5a0.c:377-410` | 经 `0x180030470` 生成文本（保存用，对应 `01187:634` / `01188:223`） |
| `VarGroupInfo` | `0x18001c5a0.c:993` → `0x18004d9c0` | 独立处理器，分组信息 |
| `AddVar` | `0x18001f8c0.c:1755-1837` | 入参即 `IMVS_VARIABLE`；名字在偏移 `0x29`（= nIndex 4 + guid 36 + bCommEnable 1）；新建条目 0x498 并追加 |
| `DeleteVar` | `0x18001f8c0.c:1842` | `param_3` 直接是变量名（字符串参数，不是结构） |
| `ModifyVar` | `0x18001f8c0.c:1912` → `0x18004db30` | 独立处理器，按 `IMVS_MODIFY_VAR.enumAction` 分流 |
| `InitGroupInfo` | `0x18001f8c0.c:1702` | 初始化分组，回写各条目 `+0x339` 的分组名 |
| 条目序列化 | `0x18002c730` | 把表内条目整理成 0x498 拷贝（含值指针填充） |

平台侧已有对应挂点：`SevModule.OnParamChanged(key,value)` / `OnBinaryParamChanged(key)`
（`SevModule.cs:3943-3968`，由 `SevCorePlatformBackend.SetParamValue/SetBinaryParam` 在落库后调用），
等价于原厂模块的 `SetParam(name,data,len)` 分发点，无需新增接口。
