> 任务清单已于 2026-12-01 重整到 [`TASK_BOARD.md`](TASK_BOARD.md)：本文件只保留当前批次摘要，完整任务（含编号、依赖、验收口径）在任务板维护。

<<<<<<< HEAD:docs/collaboration/CURRENT_TASK.md
**2026-12-03 C 线（`feature/parallel-dev`）：平台能力缺口交由平台线承接 + 设备网关依赖实测**：

- 口径（用户 2026-12-03 决定）：**平台统一能力归另一条分支补**，C 线只做设备网关与通信模块，不碰平台层。缺口清单已写入 `docs/09-现行文档/原厂框架能力与差异台账.html` 第十三节（P-1～P-12，逐项带原厂承载物与我方现状）。
- 平台侧已实测事实（可直接引用）：本机 4.4.0 安装**无** `VisionMasterServer.exe`、**无** `VisionMasterServer` 服务、5556 无人监听；`VisionMaster.exe` 进程内已加载 `iMVS-6000PlatformSDK.dll` + `Server\PlatformManager.dll` + `ModuleProxy\x64\ModuleProxy.dll` + 全部模块 DLL，即本地进程内模式；`ServerApp\vServerApp.exe` 是 `VisionMaster.exe` 的子进程（崩溃转储看护），不是平台。
- 网关依赖**实测结论**（决定实施路线）：`GatewayProxy.dll` 导入 `GateWayFrame.dll`、`scommunication.dll`、`hkr.dll`、`HSlog.dll`；`GateWayFrame.dll` 再导入 `python37.dll`（24 个 CPython API）与 `PythonInst.dll`。用最小依赖集在仓外目录跑 `GP_Init(1,p,p+1)` 仍报 `0x8007007E`（缺模块），补入 python37 后进程直接 `Fatal Python error: initfsencoding`（缺 `Lib/encodings`）。**结论：原厂网关 = 5 个原厂原生库 + 内嵌 Python 3.7 + VC120，不能靠复制 DLL 接入**。
- 我方现状：`gateway/` 下 11 个工程（`SunEyeVision.GateWay.*`）已由原厂托管源码改名迁入并参与 slnx 构建，`Controls.Wpf` 已引用 `GateWay.Server`/`FrameworkData`/`FrameworkMain`；`GlobalCommunication` 构造要求 `SevSolution` 中 ID=11000 的模块存在且 `Params["GetProxyInitPort"]` 可解析为端口（`GlobalCommunication.xaml.cs:602-654`），当前由 `GlobalCommunicationMgr.IsRuntimeAvailable()` 在入口拦下并提示。
- 下一步（本线）：按“原生后端改为托管实现”的路线设计设备网关——保留 `GatewaySdkManager` 对外调用面（UI 不改），把 `NativeMethods` 的 `GW_PF_*` 语义换成我方设备传输（串口/TCP/UDP）；设备模型、参数键、事件/心跳语义以 `gateway/` 已迁托管源码 + 原厂 `GatewaySdkDefine` 为准。设计完成后再动码，不先造半成品。

**2026-12-03 C 线（`feature/parallel-dev`）：相机管理 / 通信管理模块身份接入（设备枚举仍 pending）**：

- 取证：原厂 `Global\GlobalCameraModule\GlobalCameraModuleCs.dll`（sha256 `ac55d46c…9a90`）与 `Global\CommManagerModule\CommManagerModuleCs.dll`（sha256 `ddfd8cc8…7d9f`），用 ilspycmd 11.2.0 反编译得 3 + 1 个源文件；两个模块目录里的 `ToolItemInfo.xml` 等声明文件本身不含原厂令牌，原样复制到 `modules/Global/…`。
- 迁移（改名）：新增 `framework/SunEyeVision.XmlParser/Apps.XmlParser.GlobalModules/`，含 `SevGlobalCameraModule`、`SevGlobalCameraParam`、`SevGlobalCameraParamItem`、`SevCommManagerModule`。注意：相机参数项必须显式指向 SDK 的 `ParamItem`（`SevGlobalCameraParamItem : SdkParamItem`），否则同命名空间会绑到参数页的 `ParamItem`（`Value` 受保护、构造签名不同），首次构建即在 `SevGlobalCameraParamItem.cs:14` 报错。
- 接入：`SevModuleSet.CreateModuleToolRe` 增加 `GlobalCameraModule` / `CommManagerModule` 分支；`ModulePathGenerate.txt` 两行由 `Module(sp)\x64\Global\…` 改为 `Modules\Global\…`；`GlobalCameraManager.ClickCommandExecute` 与 `ToolControl.CommSet` 去掉 `Assembly.LoadFile(<原厂路径>Cs.dll)`，改为直接创建本方模块；未接入的相机类型显式弹提示，不再静默返回；`OpenGlobalModule` 中仅为 11000 服务的分支已成死代码，删除。
- 构建：`SunEyeVision.XmlParser`、`SunEyeVision.Controls.Wpf`、`SunEyeVision.Host` 均 0 错误（Host 28 个既有警告）。
- 运行验证（已启动 Release 程序，pid 25712）：
  1. 「相机管理」→ `GlobalCameraDlg`（`automation_id=GlobalModuleWindow`）打开；点加号弹出「全局相机」，确认后左侧出现「1 全局相机」，右侧参数页渲染完整（GenTL相机 / 类型选择 / 加载用户集1 / 触发模式 Off / 触发源 LINE0 / 触发延迟 3.50 / 条件触发数 0），无异常弹窗。
  2. 「通信管理」→ 弹出占位提示「通信管理依赖网关运行时，当前版本尚未接入，功能暂不可用。」（`automation_id=messagebox`），确定后回主界面，不崩溃、不再报「参数错误」。
  3. 保存 → 关闭 → 重开：`global_module.sol` 内 `solution.json` 含 `GlobalModules[0]={Id:1,Name:全局相机,ModuleName:GlobalCameraModule}`、`Procedures[0]={Id:10000,Name:流程}`。
- 运行验证暴露并已修的四项（本轮同批提交）：
  1. 模块包路径：`GlobalCameraManager.AddDevCommandExecute`、`AddDeviceType` 构造里 `Module(sp)\x64\Global\` → `Modules\Global\`（本产品模块装在 `Modules`，`Host.csproj:194`）。
  2. 入口不再 `Assembly.LoadFile` 原厂 Cs.dll：`TitleMenueItemData.CommSet()` 直接 `new SevCommManagerModule(SevSolution.Instance)`。
  3. `SevPlatformHost.GetParamValue`：`copy==0`（空值）时也写字符串终止符，否则调用方读到堆垃圾（`ConnectIP` 空值 → `FormatException: The input string ''`，`log/UI/Ui.log:47325-47337`）。
  4. 布尔控件初值以界面声明为准：`SevModule.ApplyDefaultParams` 改用 `SevModuleDeclaration` 新增的 `BooleanParamCache/NormalizeBooleanText`（根因：`GlobalCameraModuleAlgorithm.xml:128-130` 的 `FlashEnable` 默认 `3.5`，而 `GlobalCameraModuleAlgorithmTab.xml:2372-2375` 是 `BooleanBx DefaultValue=True`）。
- 保留 ID：`SevPlatformHost` 增 `CommunicationModuleId=11000`、`GetReservedModuleId`（`CommManagerModule`→11000）、`NextModuleId` 跳过 11000（依据 `ImvsSdkDefine.cs:14038` `IMVS_COMMU_CONTROL_MODULE = 11000u`）。编译通过，**未运行验证**——入口已被下面的运行时判定拦下，ID 路径本轮走不到。
- 通信管理占位判据：`GlobalCommunicationMgr.IsRuntimeAvailable()` 检查 `GW-PlatformSDK.dll` 与 `GatewayProxy.dll` 是否在 `AppDomain.CurrentDomain.BaseDirectory`；缺则提示后返回。原厂这两个原生库部署在 `ModuleProxy\x64\`，本机 4.4.0 安装里 `Server\` 只有 DLL 与安装脚本、无 `VisionMasterServer.exe`，5556 实际无人监听，本地模式由 `VisionMaster.exe` 进程内加载 `Server\PlatformManager.dll` + `iMVS-6000PlatformSDK.dll` 承载。
- 未做（pending，逐条登记）：
  1. **设备枚举/连接没有生产者**：客户端链路为 `SetBinaryData(id,"EnumCamera","1")` → `GetBinaryData(id,"CameraName")`；`EnumerationLx.cs:246-267` 证明 `CameraName` 是 6 段 `$` 分隔（前 5 段索引/状态 + `\r` 分隔的 `名称(序列号)` 列表），**前 5 段语义无原厂服务端证据**，不按猜测实现；`SevCorePlatformBackend` 现有通路只读写 `ParamBinary`。MVS SDK 位置：托管 `D:\软件安装\MVS\Development\DotNet\win64\MvCameraControl.Net.dll`，原生库 `C:\Program Files (x86)\Common Files\MVS\Runtime\Win64_x64\MvCameraControl.dll`。
  2. 相机品牌模块（`ImageCollectHikModu` / `ImageCollectDalsaModu` / `ImageCollectIKModu` / `ImageCollectModu`）与 `SCGlobalCameraModule` 未迁；点击添加时显式提示「模块包尚未接入」。
  3. 通信设备枚举（`CommunicationMgrHelper` 读 `GetAllModules`、`GetModuleAllAddressInfo-*` 等二进制键）无生产者。
  4. `SevCommManagerModule.SetGlobalLightParam` 依赖光源域的光源参数结构，未迁。
  5. `SevControls.WPF.CameraAcq/**` 仍排除编译（未引用 MVS 托管封装）。
- 口径更正：`NativeMethods.cs` 未实现入口按方法体边界重数为 **94**（此前 108 是把相邻方法的 `throw` 计入扫描窗口导致的误计）。

**2026-12-03 C 线（`feature/parallel-dev`）：全局变量“绑定族”未闭环（只读核查，未改码）**：

- 结论：全局变量窗口的**本体功能**（增删改变量、分组、类型、上报、局部变量模块、模块枚举）已在前几批落地；**绑定关系这一族 6 个入口仍 `throw`**，窗口不是闭环状态。
- 代码证据（当前 HEAD `6c12c2cbc`）：
  1. `NativeMethods.cs:640/646/652`（`Bind/UnBind/GetBindGlobalVarParam`）、`:1150/1156/1162`（`Set/Del/GetModuleParamBindingList`）均只有一句 `throw new NotImplementedException`。
  2. **读路径会弹框**：`VariableManager.cs:373` → `GlobalModuleManager.cs:94-104`（只 `catch (SevCoreException)`，`NotImplementedException` 直接穿透）→ `GlobalVariableDialog.xaml.cs:1000-1008` `catch (Exception)` 弹「变量加载失败 + 异常文本」，每次刷新中断，绑定列表与分组关系刷不出来。
  3. **变量改名同步绑定会抛**：`VariableManager.cs:527` → `SevIO.cs:1399` `UnBindingVariableWithNoIo` → `SevIO.cs:1455`，`SevIO.cs:1459-1462` 原样 `throw ex`，改名失败。
  4. **参数订阅静默失败**：`SevParamSubManager.cs:55-68` 接 `Exception` 后 `return false` 只记日志，界面看似设置成功、实际不生效（与 rule-015 冲突，需按报错优先处理）。
  5. 解绑全部参数：`GlobalModuleManager.cs:131-163` 先读绑定列表，同样落到 `:652` 抛。
- 归属待定：实现该族需要「绑定表模型 + 存盘（再升 `schemaVersion`）+ 6 个入口」，属内核与方案格式范围，与 B2 同一边界。本线**未动**，等明确归属后再实施；若归本线，按一次设计、一次构建、单独提交执行。
- 本轮未改代码、未构建、未启动程序。

**2026-12-03 C 线（`feature/parallel-dev`）：B2 参数/输入写入接线（9 个入口 + 执行引擎输入次数对齐）**：

- 口径沿用台账第一节：原厂托管层已逐语句嵌入并改名，缺口只是末尾那一句原生调用；服务端无托管源码可抄，因此按「对象图即服务端状态本体」落接缝，不重写参数语义。
- 改动（一次设计、一次构建）：
  1. `ISevPlatformHostBackend` 新增 7 个契约：`SetInputInt/Float/String/Image`（返回错误码而不是 bool，需区分「模块不存在」与「端口不存在」）、`CopyModuleParams(includeUiParams)`、`ResetModuleParams`、`TryGetAllUIParams`。
  2. `SevPlatformHost` 新增结构体解析与转发；`GetUIParamValueByObject`/`FuzzyQueryUIParamValue` 返回**一整块**非托管内存（头部 + 项数组 + 数据指针指在同一块内），因为 `IMVS_ReleaseDynamicMemory` 只释放首指针，嵌套分配会漏。
  3. `NativeMethods` 9 个 throw 改转发：`SetInputInt/Float/String/Image`、`CopyModuleParam`、`CopyModuleAlgParam`、`SetDefaultParamList`、`GetUIParamValueByObject`、`FuzzyQueryUIParamValue`。
  4. `SevCorePlatformBackend` 按对象图实现：输入写 `SevModule.Inputs` 叶子端口（`int?[]`/`float?[]`/`IMVS_MODULE_STRING_VALUE_EX[]`/`ImageData`），名字先按原样再按去 `%` 壳名找端口；复制参数 = `ParamValues`+`ParamBinary`(+`UIParams`)，**始终跳过 `GUID`**（模块身份）；重置 = 清 `ParamValues`（本方案默认值由工具读取时回落，参数表只存用户改过的值）。
  5. `SevExecutionEngine` 在调用 `ExecuteModule` 前把模块输入端口集合的执行次数对齐本轮次数：`SevIO.GetValue` 会把“次数不等于当前执行”的值判过期返回 null，主机写在执行前的常量输入（继承 ROI、掩膜等）原本会被丢弃。
  6. 输入端口值随方案存盘：`SevSolutionFileStore` 增 `ModuleNode.InputValues`，`SchemaVersion` 4→5（1–4 版按「无常量输入」读入）；只存无连线来源的叶子输入，数值/字符串存文本、图像存「宽高 + 像素格式 + 像素 base64」，点集/内存块类端口不存（无回读格式）。
- 构建：`SunEyeVision.PlatformSDKCS` 0 警告 0 错误；`SunEyeVision.Core` 0 警告 0 错误；`SunEyeVision.Host` 0 错误（28 个既有警告，均在 `FeatureMatchUI`/`Halcon`）。按验证成本纪律未跑全量、未跑测试。
- 未验证：本轮**未启动程序**。人工验收项：①参数页画/改 ROI（矩形、环形、屏蔽多边形）不报错，执行时按新 ROI 生效 ②设置掩膜图像不报错、执行时掩膜生效 ③复制组/复制模块后参数与注释、索引、位置一并带过去 ④参数页「重置算法参数」后参数回落默认且已画 ROI 仍在 ⑤组加载时注释/索引/位置不丢（`FuzzyQueryUIParamValue`）⑥继承 ROI / 掩膜设置保存后重开方案仍在（`SchemaVersion` 5）。
- 未做（登记，见台账第五之二节与第六节）：`SetInputPointset`/`SetInputBytes`（仅死路径 `DynamicInput` 调用）、`SetParamList`（`GetParamList` 恒空 + `SetAllParams` 以 `nParamNum!=0` 为门，永不触发）、`SetParamValueForImageSource`、`ModifyModuleSubInputName`、`GetModuErrorInfoList`（无调用者，且需新增「上次执行失败记录」模型）保留 throw；点集/内存块类输入端口的载荷不随方案存盘（无定义过的回读格式）。

**2026-12-03 C 线（`feature/parallel-dev`）：B1 客户端协议取证 + 流程参数/等待时间/IO/删除五族接线**：

- 取证（客户端 `iMVS-6000PlatformSDK.dll`，13,422,592 B，SHA-256 `f5129789…72a4e`，715 导出；独立进程 Ghidra 12.1.4 项目 `PlatformSdkClient2`）：客户端不持语义，只按 handle 找会话对象后把参数拼成 `-` 分隔命令串，第 1 段即命令码。B1 全族命令码与载荷已入台账第五节之二：`ShieldProcess` 0x40a、`GetProcedureShieldGlobalCtrl` 0x40d、`EnableModule` 0x40e、`GetModuleState` 0x40f、`SetModuDisplayName` 0x3fa、`DeleteOneProcess` 0x402、`SetProcName` 0x403、`SetGroupIO` 0x416、`Set/GetProcRunParam` 0x41f/0x420、`GetAllProcedureShieldState` 0x450、`GetMultiModuEnableState` 0x451、`SetProcedureIO` 0x456、`SetGroupIOReportMode` 0x48f。
- **关键结论**：`IMVS_Set/GetProcedureWaitTime` 与 `IMVS_Set/GetProcRunParam` 共用 0x41f/0x420，靠第 3 段标志位区分——4 = NG 停止动作（服务端 `CProcedureMngForSp::SetStopWhenNgState`，写 `[proc+0x2a4]`），8 = 执行等待时间（`SetRunWaitTime`，写 `[proc+0x2a8]`）；标志位非法回 `0xe0000007`。
- 改动（一次设计、一次构建）：
  1. 模型与持久化：`SevProcedure` 增 `processWaitTime`，`_IsProcessRunStop` 改 internal 供 backend 读写；`SevSolutionFileStore` 增 `ModuleNode.StopWhenNg/WaitTime`，`SchemaVersion` 3→4（`MinSupportedSchemaVersion` 仍 1，v1–v3 按「不停止/0 ms」读入）。
  2. seam：`ISevPlatformHostBackend` 新增 7 个契约（NG 停止动作读写、等待时间读写、删流程、流程 IO 确认、组 IO 确认）；`SevPlatformHost` 七个转发（流程不存在统一回 `IMVS_EC_MODULE_PROCEDURE_NOT_FOUND`）；`NativeMethods` 七个 throw 改转发。
  3. 删除链顺序：`SevProcedure.DeleteSelf` 改为**先 `DeleteOneProcess` 再拆本体**（原顺序先 `Modules.Remove`，seam 只能按已不存在的对象删 → 误报 -536870122）；backend 按方案集合查（不能走 `FindModule`，`RemoveFromAllModules` 已先清扁平索引）。
  4. IO 两族不另存副本：表本体是对象图 `Inputs`/`Outputs`，seam 只读参数块首字段（`nProcedureId`/`nGroupId`）校验目标存在。
  5. `IMVS_SetProcName` 仍保留未实现并登记：原厂托管层无调用点，改名走 `VmModule.Name` setter → `SetModuDisplayName`（本方 `SevModule.cs:203-232`）。
- 构建：`PlatformSDKCS` / `Core` / `Host` 均 0 错误；改动文件 0 新增警告（Host 余 17–28 个既有警告全在 `FeatureMatchUI`）。
- 未验证：本轮**未启动程序**。人工验收项：①右键「禁用/启用」开关仍可读写（NG 停止动作不再抛）②流程右键「设置超时」可打开、改值保存、重开方案后值仍在 ③删除流程不报错、撤销可恢复 ④含组/流程的方案执行时 IO 变更不再抛 `NotImplementedException`。
- 未做（登记）：等待时间尚未被本产品执行引擎当超时消费；组子模块三入口（Add/Remove/DeleteGroupModule）命令码未逐字节确认，且 Group 迁移按 AGENTS.md 暂停；`IMVS_SetProcName` 按原厂调用结构保持未实现。

**2026-12-03 C 线（`feature/parallel-dev`）：原生边界入口台账（126 项）+ 迁移方式结论（先取证再批量嵌入）**：

- 起因：上一批 `5fcf2dddb` 的四个入口（`IMVS_EnableModule` 等）是按本方调用方推断实现的，未先反编译原厂；本批按“取证 → 迁移前处理 → 批量嵌入”重做。
- 证据文档：`docs/collaboration/acceptance/原生边界入口批量台账-20261203.html`（逐项 126 行，含原厂托管调用点与本方调用点 `file:line`）。
- 结论 1（已证实）：**原厂托管层已经逐语句嵌入并改名，缺口只剩末尾那一句原生调用**。实证：`SetInputFloat` 原厂 `MVDSDK.VM.PlatformSDKCS.Project/VM.PlatformSDKCS/CModuleParamBase.cs:144-170` ↔ 本方 `framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/CModuleParamBase.cs:157-206`，参数名 `%名%` 拼接、`IMVS_INPUT_FLOAT_LIST_INFO` 组装、两处 `FreeHGlobal`、非 0 抛异常全部逐语句一致；差异只有 `ServerSDKAPI.IMVS_SetInputFloat` 在本方抛未实现。
- 结论 2（口径）：`NativeMethods.cs` 228 个入口中 **126 个方法体只有一句 `throw new NotImplementedException`**；其中 91 个原厂托管确实有调用点、90 个本方仍有调用点。处置分布：可嵌入（对象图映射）63、需文件格式/服务端证据 19、不实现并登记 44（无消费方，或本产品无加密狗/FTP/口令/Linux 前端）。
- 结论 3（阻断，如实记录）：原生 `C:\Program Files\VisionMaster4.4.0\Applications\PublicFile\x64\iMVS-6000PlatformSDK.dll`（13,422,592 B，SHA-256 `f5129789…72a4e`，715 导出）在 REA/Ghidra 12.1.4 上导入分析超过 MCP 单次请求 60 s 上限，超时即终止临时库并丢弃（REA 限制原文：*Cancelling an active Ghidra request terminates its ephemeral database*），重开从头再来，**原生侧语义本轮未取得，不做推断**。同链路对 267 KB 的 `Applications\Server\PlugMonitorResource.dll` 60 s 内正常出结果（1238 函数 / 481 字符串），证明是文件体量而非链路故障。服务端 `Applications\Server\PlatformManager.dll`（9.2 MB）同样超限。
- 批次（按功能链，一次设计一次构建）：B1 流程/组控制（屏蔽链 + 流程参数读写）→ B2 参数/输入写入 → B3 执行回调 + 句柄/图像 → B4 导入导出/方案版本号（**前置：先取 `.prc/.grp/.sol` 容器格式证据**）。
- 本轮**未改代码、未启动程序**；`5fcf2dddb` 的实现保留为“待按原厂托管调用点复核的推断版本”。
- 同日追补（服务端判据 + B1 屏蔽链，见台账第五节）：
  - 复用既有逆向产物 `PlatformManager-exec-dump2.txt`（`Server\PlatformManager.dll`，9,263,104 B，SHA-256 `bcfe0fa1…b901b`，Ghidra 12.1.4；dump 内日志带 `[%s@%d]` 原始函数名与源码行号）取到屏蔽三入口判据：`SetProcedureShieldGlobalCtrl`@0x1806246b0（3 段参数、按 ID 查流程、调 vtable +0x218/+0x20 写位）、`GetProcedureShieldGlobalCtrl`@0x1806265b0（2 段、vtable +0x28 读位）、`GetAllProcedureShieldState`@0x180626800（遍历全部流程，全非 0 回 `OK-1`，否则 `OK-0`；**流程为空直接 0xe0000316 并记 procedure is empty**）。`0xe0000316` = -536870122 = `IMVS_EC_MODULE_PROCEDURE_NOT_FOUND`。
  - 改动：`ISevPlatformHostBackend` 新增 `TrySetProcedureShield/TryGetProcedureShield/TryGetAllProcedureShield`；`SevPlatformHost` 三个转发（原 `GetProcedureShieldGlobalCtrl` 丢 ID 恒回 0，已改为按 ID）；`NativeMethods` 两个 throw 改转发；`SevCorePlatformBackend` 按 `SevProcedure.isForbidden` 实现，空流程集合按判据报错。
  - 构建：`PlatformSDKCS` 0 错误、`Core` 0 错误、`Host` 0 错误（23 个既有警告）。
  - B1 其余 12 项（`Set/GetProcRunParam`、`Set/GetProcedureWaitTime`、`SetProcedureIO`、`SetProcName`、`DeleteOneProcess`、组子模块/组 IO 上报）在该 dump 中检索 `CiMVSWorkJob::<名>` 为 0，需扩大服务端 dump 覆盖后再批量实施。
  - 客户端 `iMVS-6000PlatformSDK.dll` 改由独立进程跑 Ghidra（PID 17280，绕过 REA 60 s 限制），结果未回。
  - 同日第三批（上一批复核，见台账第七节）：用同一 dump 复核 `5fcf2dddb` 四个入口——`SetModuleState`@0x180626e10（4 段参数含 callback 标志）、`GetModuleState`@0x180627150（模块不存在 0xe0000302 = -536870142，与本方常量同码）、`GetMultiModuleState`@0x180627410（批量序列化，缓冲不足 -536870894）、`SetModuleDisplayName`@0x180622890。结论：错误码与写读方向一致，可保留；两处未建模（callback 标志、批量缓冲不足判断）如实登记。另修正 B1 判据表中 `GetAllProcedureShieldState` 地址为 0x180626800（原记 0x180626e10 实为 `SetModuleState`）。

**2026-12-03 C 线（`feature/parallel-dev`）：全局变量窗口遗留项取证 + 批量迁移（局部变量模块 / 三个原生入口 / 命令错误码）**：

- 证据文档：`docs/collaboration/acceptance/全局变量窗口-遗留取证与批量迁移-20261203-165829.html`（E1–E8；原生 `GlobalVariableModule.dll` sha256 `e2997c67…c6c5a`，Ghidra 12.1.4；`FUN_18001c5a0`=GetParam、`FUN_18001f8c0`=SetParam）。
- 取证结论（已证实）：`VarCount`/`GlobalValueList`/`VarGroupInfo`/`GlobalScipt-<名>`/`VarValue-<模块ID|"null">-<名>`(1176B)/`VarIOValue-`/`VarSubValue-`(56B)/`VarSubIO-<名>`(304B×n) 全部是 GetParam **读取时现场合成**；`AddVar` 先查重（重名 `IMVS_EC_PARAM`）再分配（失败 `IMVS_EC_OUTOFMEMORY`）；`DeleteVar`/`ModifyVar` 名不存在返回 `IMVS_EC_DYNAMICIO_PARAM_NOT_FOUND`；`ReNameGroup` 段数不足或旧组不存在返回 `IMVS_EC_DATA_ERROR`；原生无「变量条数上限」判断。
- 改动（构建通过）：
  1. 局部变量模块打通：`ISevPlatformHostBackend` 新增 `GetContainerRelateModuleInfo`/`AddContainerRelateModule`，`SevCorePlatformBackend` 按容器类型在 24000–25999（流程）/31000–33999（组）取空闲 ID；`SevModuleSet.AddOrGetLocalVariableModule` 命中已存在模块时**直接复用同一实例**并显式加入容器 `Modules`（本产品对象即状态本体，重建会清空已装载变量表）。
  2. 三个原生入口：`IMVS_GetModuleListByType`（按 `IMVS_MODULE_TYPE` 筛选）、`IMVS_GetAllGlobalModule`（类型 3–7）、`IMVS_SetVarReportState`（→ 模块上报开关），seam 转发后端。
  3. 命令错误码对齐：`DeleteVar`/`ModifyVar` 名不存在 → `IMVS_EC_DYNAMICIO_PARAM_NOT_FOUND`；`ReNameGroup` → `IMVS_EC_DATA_ERROR`；分组命令去掉原厂没有的空值校验；`GlobalModuleManager` 的 `ByValArray` 先分配再 `StructureToPtr`。
  4. 方案级全局变量模块类型 25 → **5**（`IMVS_MODULE_TYPE_GLOBAL_VARIABLE`；`[UserVar]` 路径解析按 5 查找，绑定入口接受 5/25）。
- 未做（如实登记）：`VarValue-null-` 指针读通道（托管进程内无意义；全树 grep 该 15 个 `GetVar*Value` 零调用方，值读取走 `IVarModule`）；组合变量子项与数组变量（缺多值存储模型，变量窗口无创建入口）；流程通信关联模块 26（ID 分配规则在服务端，无区间证据，仍返回「无关联模块」）。
- 构建：Core / XmlParser / PlatformSDKCS / Host 单项目 0 错误；`dotnet build SunEyeVision.slnx -c Release`（含还原）0 错误（19 个既有警告，均在未改动的 `FeatureMatchUI` 与 NU1701）。
- 未验证：本轮**未启动程序**。人工验收项见证据文档第七节（局部变量窗口可开、保存重开后仍在、类型下拉不再抛异常、流程导入不再抛异常）。
- 同日追补（重开方案链路，构建通过，见证据文档第八节）：
  - 否证上轮遗留疑问：`AddOrGetLocalVariableModule` 复用已装实例时未调 `InitGlobalIo()` **不构成缺陷**——端口在订阅恢复（`SevModule.cs:4547-4563`）与打开变量窗口（`GlobalVariableDialog.xaml.cs:1027-1069`）两处按需补齐。
  - 修 1：`SevSolutionFileStore.RestoreModule` 重建子模块后补 `PreAddModuleTo(set)`（仅 Parent 为空），对齐原厂 `LoadModules`（`SevModuleSet.cs:431-436`）。此前 Parent 为空 → 关联模块按 Parent 归属找不到（`SevCorePlatformBackend.cs:708-728/743-754`）→ 重开方案后另分配 ID、变量表被晾在一边。
  - 修 2：`SevModuleSet.CreateModuleToolRe` 内置分支纳入 `LocalVariableModule` / `ProcessLocalVariableModule` / `GroupLocalVariableModule`。此前只认 `GlobalVariableModule`，而局部变量模块按容器改名（`:1586/:1591`）且这些名字不在 `ModulePathGenerate.txt`，重开后会 fallback 成普通 `SevModule`、丢掉 `IVarModule`。
  - 构建：`SunEyeVision.Core` 0 错误 0 警告；`SunEyeVision.Host` 0 错误（同 28 个既有警告）。仍未启动程序，重开方案相关验收并入第七节第 3、4 项。
- 同日第二批（原生入口：模块禁用/启用与显示名，构建通过，见证据文档第九节）：
  - 缺陷：`IsForbidden` setter → `IMVS_EnableModule` 抛未实现（异常被 catch 只记日志，连本地位都不写）；getter → `IMVS_GetModuleState` 丢 moduleId 恒返回 1（首次读把禁用位覆盖成 false）→ 右键「禁用」整条链无效。
  - 改动：`SevPlatformHostBackend` 新增 4 个契约（启用位读写、批量状态、显示名确认）；`SevPlatformHost.GetModuleState` 改为按 ID 读对象图；`NativeMethods` 四个入口转发；`SevCorePlatformBackend` 按 `isForbidden` 实现，批量列表任一 ID 不存在整体报错不虚构状态；`SevSolutionFileStore` 增 `ModuleNode.IsForbidden` 并把 `SchemaVersion` 2→3（`MinSupportedSchemaVersion` 仍 1，v1/v2 文件按未禁用读入）。
  - 显示名只做存在性确认：写入由 `SevModule.Name` setter 在确认后就地完成并迁移连线索引，backend 再写会让撤销登记用的旧 `FullName` 变成新名。
  - 构建：`PlatformSDKCS`/`Core`/`Host` 0 错误；全量 `SunEyeVision.slnx -c Release` 0 错误（4 个既有 NU1701）。
  - 未做（登记）：`IMVS_GetSolutionVersion`（需方案文件存产品版本并再升 schema）、`IMVS_GetSolutionPath`（原生双缓冲协议待核）、`IMVS_KeepModuleLastResult`（对象图无该字段）、`IMVS_SetAll/NoneReportModuleResult`（无调用方）。

**2026-12-03 C 线（`feature/parallel-dev`）：全局变量窗口生态链取证 + 内置全局变量模块批 1–4**：

- 证据与方案：`docs/collaboration/acceptance/全局变量窗口-原厂证据与批量迁移方案-20261203-154425.html`（E1–E22；原生 `GlobalVariableModule.dll` sha256 `e2997c67…c6c5a`，Ghidra 12.1.4；托管原件 `docs/07-工具逆向/decompiled/Managed/GlobalVariableModuleCs/GlobalVariableModuleCs.decompiled.cs`）。
- 根因（已证实）：本产品没有 `GlobalVariableModuleCs.dll` 插件包，也没有解释参数命令的服务端 → 「全局变量」菜单点开只得到 `Assembly.LoadFile` 异常日志；`ParameterManager` 的二进制写只落库不解释，导致 `AddVar`/`ModifyVar`/`GlobalValueImport` 无人处理。
- 改动（4 批，均构建通过）：
  1. 框架接缝：`SevModule` 新增 `OnParamChanged/OnBinaryParamChanged` 虚方法与 `NotifyParamChanged/NotifyBinaryParamChanged`；`SevCorePlatformBackend.SetBinaryParam` 落库后通知模块（与 :145 字符串通道对称）。
  2. 模块本体：新增 `framework/SunEyeVision.XmlParser/Apps.XmlParser.Variable/SevGlobalVariableModule.cs`（`SevModule, IVarModule`，ID 13000，`IsGlobalModu=>true`，九类写命令 + 派生参数回写 + 值发布/上报）与 `SevGlobalVariableFile.cs`（`.gvar` 读写，非法内容直接报错）。放在 XmlParser 而非 Core：它要用同程序集的 `VariableManager`/`GlobalVarHelper`，而 XmlParser 反向依赖 Core。
  3. 工厂与持久化：`SevModuleSet.CreateModuleToolRe` 增 `GlobalVariableModule` 内置分支（经 `ActivatorWrap` 按公开类型名创建，`XmlParser` 已在 `myLibs/Librarys.Config`）；`SevSolution` 增 `GetOrCreateGlobalVariableModule()`（ID 13000 / `nModuleType=25`，创建后 `InitGlobalIo`）；`SevSolutionFileStore` 增 `GlobalModules` 分区、`SchemaVersion` 1→2（`MinSupportedSchemaVersion=1`，旧方案按「无全局模块」读入）。
  4. 宿主接线：`TitleMenueItemData.GlobalVariable`、`ToolControl.GlobalVariable` 改走统一创建入口，不再 `Assembly.LoadFile`。
- 决策：`host/SunEyeVision.Host/ModulePathGenerate.txt:76` **保留**（删掉后 `LoadModuleDLL` 会去枚举 `Module(sp)\x64`，该目录在本树部署中不存在 → `DirectoryNotFoundException`；保留则直接走 `File.Exists` 判空后落内置分支）。
- 构建：`dotnet build framework/SunEyeVision.Core/... --no-restore` → 0 错误；`framework/SunEyeVision.XmlParser/...` → 0 错误；`host/SunEyeVision.Host/...` → 0 错误（28 个既有警告）；`dotnet build SunEyeVision.slnx -c Release`（含还原）→ 0 错误（4 个既有 NU1701）。
- 未做（如实登记，不记作已完成）：流程/组局部变量模块（`AddOrGetLocalVariableModule` 依赖 `IMVS_AddContainerRelateModule`，本树仍返回 `-536870142`，方法返回 null）；`IMVS_GetAllGlobalModule`/`IMVS_GetModuleListByType`/`IMVS_SetVarReportState` 仍为未实现；组合变量 SubIOInfo 建立路径、变量条数上限数值、`AddVar` 错误码顺序为未确认项（实现按严格校验+报错，不静默兜底）。
- 未验证：本轮**未启动程序**。人工验收项 A1 打开窗口 / A2 增改变量 / A3 改名改类型排序 / A4 删除变量与分组 / A5 保存重开 / A9 其它工具绑定变量——全部待用户人工验收；A10 构建已验。

**2026-12-03 C 线（`feature/parallel-dev`）：运行入口接线 + 图像源自动切换对齐（跨线改动已登记，用户裁定不算越界）**：

- 批 1 运行入口（framework + host，用户已实机确认可点可运行）：
  - `NativeMethods`：`IMVS_ExecuteOnce4GlobalScript`、`IMVS_ContinousRunStart4GlobalScript`、`IMVS_StopExecute4GlobalScript`、`IMVS_ContinousRunStart`、`IMVS_ContinousRunStart_V30`、`IMVS_StopExecute`、`IMVS_StopExecute_V30`、`IMVS_SetContinousRunInterval(_V30)`、`IMVS_GetProcContinousRunInterval` 由「抛未实现 / 返回 `-536870657`」改为转调托管 seam（原厂口径：`Applications/GlobalScript/GlobalScript.txt` 的默认实现＝每个流程执行一次 / 每个流程连续执行）。
  - 新增 `framework/SunEyeVision.Core/Sev.Core/SevContinuousRunner.cs`：UI 线程 `DispatcherTimer` 串行驱动流程连续执行，不改 `ProcessManager` 停止链；`SevExecutionEngine.ExecuteSolutionOnce` 逐流程走 `SevProcedure.Run(bIsRespondToUI: true)`，单流程 NG 只回传状态、不算接口失败。
  - `SevPlatformHost` / `ISevPlatformHostBackend` / `SevCorePlatformBackend` 增加 9 个 `Try*` 入口；`TitleMenueItemData.SigRun/MutiRun` 删除 `-536870657` 占位分支，`StopRun` 的临时诊断日志已删除。
  - 构建：`dotnet build host/SunEyeVision.Host/SunEyeVision.Host.csproj -c Release --no-restore` → 0 错误（仅 2 个既有 NU1701 `Mvvm` 包警告）。
- 批 2 图像源自动切换（tool + framework 一处；用户已实机验收通过 2026-12-03）：
  - 证据：`docs/collaboration/acceptance/图像源自动切换与选中索引-原厂证据-20261203.html`（E1–E11；原生 `ImageSourceModule.dll` sha256 `f88a455061f3ae2d5e2ef157e7b3caafd94a2b95c39b5bba096802e405ebc6c8`，Ghidra 12.1.4）。
  - 根因：本方以「执行次数取模」轮换算图，且 `CurImagePath` 以裸 string 发布，`ImageListPanelBase` 读 `["CurImagePath.Value"]`（约定载体 `IMVS_MODULE_STRING_VALUE_EX`）取不到值 → `GetModuleSel()` 无法同步缩略图选中索引。
  - 修复：`SevModule.PublishStringOutputValue` 按框架约定封装 string 输出；`ImageSourceModule` 改为原厂「列表 + 双游标」模型（`imageCursor`/`selectedCursor` 起 -1；AutoPlay 先前进一张再取图、越界归 0；`ExecuteType` 切换换算游标；`SelectExecutePic` 按主列表顺序插入；`DeleteImage`/`ClearImage` 同步回写 `GetAllExecutePic`；`RestoreFromParams` 由 `ImageNumber`+`ImagePath{i}` 与 `GetAllExecutePic` 重建两列表，游标不恢复）。
  - 构建：`dotnet build tools/SunEyeVision.Tool.ImageSource/SunEyeVision.Tool.ImageSource.csproj -c Release --no-restore` → 0 错误；Host 0 错误。
- 批 3 图像源全链路取证与二次修正（声明 → 原生 Process → 面板 → 结果视图 → 持久化；用户已实机验收通过 2026-12-03）：
  - 声明层逐字节相同：`modules/Collection/ImageSource/ImageSource{Algorithm,AlgorithmTab,Display}.xml` 与原厂 `Applications/Module(sp)/x64/Collection/ImageSourceModule/ImageSourceModule*.xml` 用 `diff` 对比无输出；差异只在 `ImageSource.xml`（去注释、`Base/ModuleName=ImageSource`）与 `ToolItemInfo.xml`（名字与 `customInstanceFullName`）。因此「列表里有非图片文件」「参数页项缺失」都不是声明层问题。
  - 面板层同构：原厂 `decompiled/WpfControls/VMControls.WPF/ImageListPanelBase.cs` 与我方 `controls/.../ImageListPanelBase.cs` 归一化命名后 `diff` 仅 163 行，全为命名/`HikMessageBox`→`SevMessageBox`/缩略图解码改 `GetImageDataFromFileByWpf`/异常日志含堆栈，无业务逻辑差异。
  - 原生 `Process` @0x18000d820 行号级证据（新增 E12–E18，见验收文档）：手动切图标志 `this[0x25a66]`（行 1140 清 0）、`Sleep(Interval)`（行 1141）、`AutoStop` 走 `VM_M_StopOwnerProcedure`（行 1214-1235，判据 `FUN_18000b8e0` = 游标已到末张）、`OutMono8`（`[0x25a65]`）为假时不发布 Mono8、`SNCode` 由 `+0x3b0` 自增、`CurImagePath` 三条写入分支（行 1184/1200/1307·1323）。
  - 修正：`ImageSourceModule` 增加 `manualSwitch`（NextImage/LastImage 置位，执行时消费）、`NextImage`/`LastImage`/`FirstImage`/`InitialSN` 参数分支、`snCode` 自增（上限 100000）、`OutMono8` 为假不再解析发布 Mono8 端口；列表改懒恢复 `EnsureListsRestored`，避免重开方案后首次「添加图片/勾选」用空列表覆盖已存列表。
  - 目录导入根因与修正：`ImageListPanelBase.AddImageByDir` 原件按 `ModuleTypeName == "ImageSourceModule"` 过滤扩展名，我方模块类型名是 `ImageSource`，两个分支都不命中 → `.iwcal` 等非图片文件进列表。改为 3D 分支保留原名判断、2D 分支按 `IImageSourceNode` 判据过滤图片扩展名。
  - 结果视图「上一张/下一张」根因与修正：原件 `ModuleResultView` 按 `GetAllModuleByType(list, "ImageSourceModule", isCurrentLevel: true)` 找模块写 `LastImage`/`NextImage`，我方按名取不到 → 按钮只触发一次运行、不切图。改为原件自身在 `VmModuleExtern.cs:2074` 使用的接口判据（`DepositModule is IImageSourceNode`）。
  - 构建：`dotnet build host/SunEyeVision.Host/SunEyeVision.Host.csproj -c Release --no-restore` → 0 错误（28 个既有警告）；`dotnet build tools/SunEyeVision.Tool.ImageSource/...` → 0 错误 0 警告。
  - 实机反馈修复（用户 15:16 截图「添加图像 / 参数错误」）：`RestoreFromParams` 读未声明键 `GetAllExecutePic` 时经 `Params[key]` 抛 `ParamNotExist`（0xE0000001＝「参数错误」，`ModuleManager.GetParamValue` 的 `bThrowException` 分支）；按 `ImageNumber` 同一口径在建节点时补空串初值（原件由服务端保证该键存在）。构建通过。
- 跨线改动登记（2026-12-03 用户裁定：与当前功能优化直接相关的跨线改动不算越界，记录清楚即可，主线合并时可见）：
  - `framework/SunEyeVision.Core/Sev.Core/SevModule.cs`（原框架层范围）：新增 `PublishStringOutputValue`。string 端口的约定载体 `IMVS_MODULE_STRING_VALUE_EX[]` 只在框架层，工具层无法自行封装。
  - `tools/SunEyeVision.Tool.ImageSource/ImageSourceModule.cs`（原工具线范围）：列表+双游标、按 `ExecuteType` 选活动列表、勾选集合恢复与回写。取图推进属工具本体语义，宿主侧规避无法对齐原厂。
  - `controls/SunEyeVision.Controls.Wpf/SevControls.WPF/ImageListPanelBase.cs`（原控件线范围）：仅改 `AddImageByDir` 的扩展名过滤判据（原按模块类型名，我方类型名不同导致过滤失效）。改的是「图像源面板把哪些文件放进列表」，属本链路直接缺陷。
  - `controls/SunEyeVision.Controls.Wpf/SevControls.WPF/ModuleResultView.xaml.cs`（原控件线范围）：仅改「上一张/下一张」的模块查找方式（类型名 → 原件同款接口判据），让 `LastImage`/`NextImage` 能真正下发到图像源模块。
  - 主线合并提示：`SevModule` 是共享基类，框架层后续若调整端口发布契约，需保留 `PublishStringOutputValue` 的结构封装；本线未改 `SevModule` 其他成员。
- 人工验收记录（2026-12-03，用户操作，结论：**通过**）：
  - 通过项：添加图片不再弹「参数错误」；多图自动切换逐张前进并在末张回卷；点某张后执行即该张且高亮停在该张；结果视图「上一张/下一张」切图生效；切「运行选中」只跑勾选；删除/清空后重开方案勾选恢复、重开后添加图片不覆盖已存列表；目录导入不再把 `.iwcal` 之类非图片文件加入列表。
  - 验收后仍未覆盖（不得视为已验收）：下方「未覆盖」清单全部项目；主仓主线合并后的集成回归另计。
  - 日志口径：`artifacts/Release/SunEyeVision.Host/log/UI/Ui.log` 的 `图像源执行` 行含 `模式=`、`手动切图=`、`游标=`、`列表数=`。
- 未覆盖（未取证，不得视为已对齐）：远端 Linux/FTP 图源、相机模式、SDK 模式、3D RP 模式、`AutoStop`（原厂走 `VM_M_StopOwnerProcedure`，本方无对应能力）、`Interval` 取图间隔（原厂在 Process 内 `Sleep`）、`SolSaveImageData`、`PathCache`、`StitchEnable/StitchStartHeight/StitchHeight`、`ClearTrigger`、`IsSubscribeFolderMode`/`SubscribeFolderPath`/`RefreshImage`/`TriggerProcessRun`、`ShowImageName`、`InitialSN` 的参数回读（写入与自增已实现，`GetParam` 回读未实现）。

**2026-12-03 C 线（`feature/parallel-dev`）：菜单/工具栏能力迁移首批（M1–M6 静态核对 + 统一失败出口）**：

- 范围：仅 `host/SunEyeVision.Host/AppMainWindow/**`、`host/SunEyeVision.Host/Startup/MainWindowData.cs`、`host/SunEyeVision.HostShell/Main.AppMainWindow/**`、`host/SunEyeVision.Host/resources/ToolBar/**`；未动 `tools/**`、`modules/**`、`FeatureMatchUI`、技能目录及冻结文件（`Directory.Build.*`、`slnx`、`Librarys.Config`）。
- 改动（3 处，均为宿主错误出口/防挂死，不改原厂业务路径）：
  1. `TitleMenueItemData.ExcuteMethodByName` 增加可见失败出口：原实现只写日志、用户看到「点了没反应」；现在 `SevCoreException` 走 `ShowMessage.ShowSevExceptionMessage`，其他异常走 `SevMessageBox`。加载期由 `ExternTitleMenueItemData.Init` 传 `showError: false`，避免启动阶段被外部菜单初始化失败阻塞。
  2. `SigRun` / `MutiRun` 识别全局脚本占位错误码 `-536870657`，提示「全局脚本模块（GlobalScriptModule）尚未接入 v2，单次/连续执行暂不可用」，不再显示「全局脚本:未知错误」。
  3. `StopRun` 增加「未在连续运行则直接返回」保护：原停止链会进入 `SevProcedure.ContinuousRunEnable=false` → `RefreshUIStopExecute`（`ProcessManager.cs:396-408`）→ `IMVS_StopExecute_V30`（`NativeMethods.cs:71` 未实现）在后台任务抛异常，`isStopEnd` 永不置位，`SyncWaitor.Wait`（`Sev.Util/SyncWaitor.cs:10-27`）死等，点击停止会挂死界面。
- 静态核对：本方 `host/SunEyeVision.Host/menuitems.xml` 50 项与原厂 `docs/07-工具逆向/decompiled/HostShell/ExeEntry/menuitems.xml` 逐项一致（仅「软件设置」方法名 `VMSet`→`SevSet`）；`TitleMenueItemData` 20 个 `FilterName` 已全部落到方法。
  - 已实现链：方案文件（新建/打开/最近/保存/另存/示例）、退出、窗口显隐、日志、相机、权限与软件设置、切换用户、`projectmanager`/`codemanager` 对象源、帮助 4 入口。
  - 能力不可达（已登记，不伪装可用）：工具栏单次/连续/停止（`IMVS_ExecuteOnce4GlobalScript`/`IMVS_ContinousRunStart4GlobalScript`/`IMVS_StopExecute4GlobalScript` 返回 `-536870657`，`IMVS_ContinousRunStart_V30` 抛未实现）；通信/光源/全局变量/全局触发（`module(sp)\x64\Global\CommManagerModule|GlobalVariableModule|GlobalTriggerModule` 不在本树 `modules/`）；流程导入/导出算子（`IMVS_ImportProcess`、`IMVS_SyncImportProcess`、`IMVS_GetDataForExportOperator` 未实现）。
  - 原厂原样保留、不视为缺陷：`ProjectManager.IsSingleRunEnable` / `GetRunnable`（本方 `ProjectManager.cs:77/974`，原厂 `ProjectManager.cs:79/989` 同样抛异常）；`MainWindowData.Instance_PropertyChanged`（原厂 `MainWindowData.cs:721-724` 同样抛异常且未订阅）。
- 构建：`dotnet build host/SunEyeVision.Host/... -c Release --no-restore` → 0 错误（本批文件无警告）；`dotnet build host/SunEyeVision.HostShell/... -c Release --no-restore` → 0 错误 0 警告。
- 实机验收记录（2026-12-03 13:44–13:50，用户操作+截图）：
  - 通过：主界面六块（logo/菜单/工具栏图标/管理员/画布/结果区/状态栏）正常；文件菜单 9 项齐全、顺序正确、文案与原厂语言包逐字一致；工具栏单次执行、连续执行均弹出明确的全局脚本未接入提示。
  - 发现并已修：停止执行会挂死（原因见改动 3），已加保护并重新构建，**待复验**。
  - 发现未修（登记，交画布线）：画布右下方存在橙色边框空方块（两次截图位置一致，约 385–530 × 455–563），流程容器/选框未渲染出内容。
  - 未验：停止执行复验、设置/系统/帮助菜单、相机/日志/权限窗口、导入流程/导出算子提示、切换用户。
- 未验证：M2/M3 的不可达项需框架线与模块线补齐后才可闭环；实机项按交接单 L3 由用户统一安排。
- 回填请求（C 线 → A 线，按交接单 §9 格式，待 A 线统一入账）：

```
### 回填请求 2026-12-03 C 线/菜单工具栏
- 证据锚点：host/SunEyeVision.Host/AppMainWindow/TitleMenueItemData.cs:333-355（统一失败出口）、:1487-1545（运行占位码分支）、StopRun 防挂死；原厂菜单 docs/07-工具逆向/decompiled/HostShell/ExeEntry/menuitems.xml（50 项）与本方 menuitems.xml 逐项一致
- 新坑 1：菜单命令抛异常时用户只看到「点了没反应」 / 根因：原厂 ExcuteMethodByName 反射调用 catch 只记日志 / 一次性查法：grep "ExcuteMethodByName" host/SunEyeVision.Host
- 新坑 2：点停止执行会挂死界面 / 根因：IMVS_StopExecute_V30 未实现，ProcessManager.RefreshUIStopExecute 的后台任务先抛异常，isStopEnd 永不置位，SyncWaitor.Wait 死等 / 一次性查法：grep "RefreshUIStopExecute" framework/SunEyeVision.PlatformSDKCS
- 框架能力变化：IMVS_ExecuteOnce4GlobalScript、IMVS_ContinousRunStart4GlobalScript、IMVS_StopExecute4GlobalScript 返回 -536870657；IMVS_ContinousRunStart_V30、IMVS_StopExecute_V30、IMVS_ImportProcess、IMVS_SyncImportProcess、IMVS_GetDataForExportOperator 抛未实现
- 成熟度指标：newPitfalls=2 l0Hits=0 reworkCount=0
- 受影响文档：08 新坑（失败静默、停止挂死）；07 执行入口状态（全局脚本/停止/方案导入）
```
=======
**2026-12-04 平台三服务形态批次（服务端+日志+看护+客户端+启动拉起，已闭环交付）**：

- 服务端 `SunEyeVision.PlatformService`：36 条命令（JSON 协议 + `nCmd` 校验 + 结果推送），承载真实引擎与真实工具模块；4 条明确不支持（`AddRelatedModule`/`ResetRelatedModule`/`AddLoop`/`GetBinaryDataLen`，原因见对照表）
- 客户端 `SunEyeVision.PlatformClient`：连接器 + 7 个后端方法转发 + 8 套自检（selftest/suite/protocol/regression/reconnect/negative/determinism/launch）
- 日志服务 `SunEyeVision.LogService`：UDP syslog、50MB 轮转、级别过滤、install/uninstall
- 看护 `SunEyeVision.Watchdog`：单实例、托盘、状态检测、dump 记录、接管/退出
- 启动拉起：`PlatformServiceLauncher`（Utility）按原厂 `StartServerByExe` 语义（0=系统服务 / 1=exe 拉起），宿主 `StartApp` 最早处调用
- 测试：**80 条自动化全绿**（命令 71 + 日志 6 + 看护 3）；未做项单列在方案 §6.3
- 关键修复（均由测试暴露）：旧明文方案读取、端口声明 `ParamRoot` 解析、`Modules` 目录部署、结果通知早退、删除释放崩溃、看护 `Win32Exception`、`ActivatorWrap` 异常吞没
- 文档：`acceptance/平台三服务取证-*.html`、`acceptance/入口到命令对照表-*.html`、`01-方案设计/2026/12/04/平台三服务单批落地方案与测试清单-*.html`（含 §6 执行结果、§7 最终验收记录）
- 未完成（下一步唯一大工程）：界面仍直连 Core（82 个文件），尚未改走 `ISevPlatformHostBackend` 远程实现；完成后宿主即可“服务可用走远程、否则进程内”，与原厂完全同构


**2026-12-04 平台 API 面收口批次（228 入口，零桩零假实现）**：

- 台账 `acceptance/平台API面盘点-客户端seam228入口-20261204-010224.html`：228 入口 = 已实现 185 / 不适用 43，**`throw` 0、假实现 0**
- 本批落地（`f1bab3047`）：导入导出 7 个（`ImportProcess`/`SyncImportProcess`/`ImportGroupModule`/`SyncImportGroupModule`/`ImportIndependentGroup`/`ImportModuleDataEx`/`AddOneModuleWithProcId`）、参数绑定 3 个、容器关联模块 2 个、`ImportModuleData` 与全局脚本 3 个 + `GetLastError` 标不适用
- 关键改动：`SevSolutionFileStore.ImportInto/ImportFromFile`（新 ID 重建子树、组用 `IMVSGroup` 承载）；`SevSolution.NextModuleId` 成为 ID 单一来源；修两处导入等待顺序（完成标志改在发起导入前置零，否则进程内同步回调会被冲掉导致 `SyncWaitor.Wait` 卡死）；独立组与 `SevModule.Import` 复用已建节点，避免同 ID 双实例丢参数
- 原厂依据：`SevSolution.cs:3225/1716/1905-1930`、`SevProcedure.cs:1568`、`VmModule.cs:4114`、`FastFeatureMatch/IMVSFastFeatureMatchModuTool.cs:204-241`、`SevParamSubManager.cs:35-57/76-90/165-178`
- 验证：容器解析 4 项 + 绑定表 12 项断言全通过；全量 Release 0 错误；台账与文档索引、主题台账已重生成
- 未验：导入建节点、容器关联模块需完整宿主初始化（`CSevObjectBase` 静态构造要 `IMVS_CreateHandle`），按并行约定未启动程序，留待用户统一实机验收

**2026-12-03 框架层对齐批次（进行中，先定义再实施）**：

- 能力清单已定义（`acceptance/框架能力清单与迁移状态-20261203.html`，57 项）：完整迁移 6 / 语义实现 24 / 未实现 10 / 证据不足 17；范围为画布节点、工具、执行、结果工作区，**不含**标题栏/菜单/工具栏/启动/权限/帮助/脚本
- 执行语义已取证（`acceptance/节点运行服务语义契约-20261203.html`）：原厂执行是**异步消息投递**；分支**并行**（实测 5 实例同毫秒 5 线程）；组内串行、组耗时聚合；连续执行**固定周期 ≈100ms**、停止为**排空当前轮**；禁用**递归跳过下游**；执行前 `CheckBeforeRun` 拦截未就绪模块；节点状态 6+1 态，NG 不阻断后续（`StopWhenNG` 默认关）；**全局变量绑定不参与调度**
- 已落地（本轮，均有提交）：F1 依赖图并行波次 + 禁用剪枝 + 组作用域（`e0a8dbbd4`）；F2 连续运行五入口 + 执行计数改流程级 + 模块结果回调（`bIsSelfExecute`）+ 执行前校验（`865ecdcf2`）；F3 流程耗时回填（`753ca4133`）；模块启用/禁用入口实现（`d8140f675`）；执行开始上报忙碌状态（`f1eb13200`）；S1 图像结果按原厂共享内存通道交付（`BufferNodeNum=2` 轮转，`5d551c06e`）；流程删除前等结果分发排空 + 按流程回收结果缓存与图像槽（`cd1cb63af`）
- 仍未接：模块/算法耗时分离、单次执行中断、分支命中判定（分支模块无 `Process` 导出）、方案级 `ContinousRunStart()`（无调用方）
- 渲染联动 12 项：R3（开窗 ROI）已接 `b2eb77a16`；R5（关窗叠加）与原厂同源、无需改码；R10（下拉序号）**阻塞**——缺原厂命名规则证据
- 下一步：实机复验 F1/F2/R3；补 R10 命名规则与全屏 ROI 截图证据
- 待补证：NG 传播（带下游的失败方案）、子程序（非组）、参数订阅条件、缓存交换、全屏 ROI 成对截图、下拉实例编号规则

**2026-12-03 三线分工：A 工具模板主线（本对话）/ B 工具模板二线 / C 菜单栏工具栏线（详见 `docs/collaboration/handoff/2026/12/交接-工具模板主线与菜单工具栏线分工-20261203-131550.md`）**：

- 基线 `7318b509c`；三线各自分支，**只做到构建通过，禁止 AI 自行启动程序**（单实例：启动会顶掉其它分支的验收窗口，已实测混淆；仅用户明确要求才启动），实机验收由用户统一安排
- A 线（本对话，`main`）：技能与规范资产 + 图像处理（二值化）、测量（线-线）、匹配（轮廓匹配已通）；范围 `tools/**`、`modules/**`、`controls/SunEyeVision.FeatureMatchUI/**`、`utilities/migrate/**`、`.codebuddy/skills/视觉工具构建/**`
- B 线（`refactor/layer-restructure`）：卡尺查找（直线查找）、区域/Blob（Blob 分析）、颜色（颜色抽取）、分割组合（图像分割）；技能目录只读，回填走交接单 §9
- C 线（`feature/parallel-dev`）：菜单栏/工具栏实际能力迁移，范围 `host/SunEyeVision.Host/AppMainWindow/**`、`host/SunEyeVision.HostShell/Main.AppMainWindow/**`、`host/SunEyeVision.Host/resources/ToolBar/**`
- 技能《视觉工具构建》已按当前实现全量重写（旧 `ToolDebugControlBase`/`ParamValue<T>`/`src/Plugin.Wpf` 契约 7 份参考删除）：新增事实源 `references/00-tool-anatomy.md`（五件套 + 真实契约带行号）、通用参考 01–06、**07 框架共享能力地图**（执行/端口/参数/ROI/持久化/重做/日志/错误码/多语言 + 实现状态）、**08 错误台账**（证据/构建/执行/算法/协作五段，症状→根因→一次性查法）、分类卡 `references/categories/`（7 类）、自我迭代协议 `09-evolution.md`（含成熟度指标）、代码模板 `templates/`
- 验收改为四级：**L0 开工前预检**（错误台账 + L0 清单 + 框架能力）→ L1 构建（分支闭口）→ L2 静态一致性 → L3 用户统一安排的实机；同一坑第二次出现固化为检查项，第三次改为脚本/硬门槛
- A 线进度：图像二值化 `ImageBinarization` 已落地（`tools/SunEyeVision.Tool.ImageBinarization` + `modules/ImageProcessing/ImageBinarization`；工具/宿主 Release 0 错误，L2 通过；实机未验）；差异清单见 `acceptance/二值化Binary工具迁移差异清单-20261203-133356.md`
- 工具线节奏（2026-12-03 用户要求）：一个工具完整闭口（构建 + 静态 + 差异清单 + 技能回填）后**通知用户人工验收，验收通过再开下一个工具**
- 未验证：技能为静态取证（原厂模块目录 + 当前代码），L3 实机未做；分类卡"待回填"项随代表工具迁移补齐

>>>>>>> main:legacy/docs/collaboration/CURRENT_TASK.md

**2026-12-03 分工交接：工具主线 + 并行开发线（详见 `docs/collaboration/handoff/2026/12/交接-工具主线与并行开发线分工-20261203-091606.md`）**：

- 基线 `fa7ad53f7`；工具主线 `refactor/layer-restructure`（工作树 `D:\MyWork\SunEyeVision_V2-refactor`），并行线 `feature/parallel-dev`（工作树 `D:\MyWork\SunEyeVision_V2-parallel-dev`，同基线）
- 工具主线进度：轮廓匹配参数页四页签正常、特征模板页签与「模板配置」窗实机可用、HALCON 建模/匹配代码已实现并编译通过（未实机执行验证）
- 文件边界：工具主线占用 `v2/tools/SunEyeVision.Tool.ContourMatch`、`v2/controls/SunEyeVision.FeatureMatchUI`、`v2/controls/SunEyeVision.BaseControls/SevBaseControls.Base.ImageView`、`v2/modules/Location/ContourMatch`、`utilities/migrate`
- 待办：执行链实机验证、引擎接口下沉到 Contracts 后训练落模型、模型持久化、尺度匹配、ROI 预览

**2026-12-03 并行线：主界面标题栏完整接入（菜单/工具栏/管理员，含 4 处资源与装载缺口）**：

- 现象：主窗标题栏只有 logo 与窗口按钮，菜单整段空白、工具栏只剩分隔线、右上角没有「管理员」。经取证确认 <code>TitleBar.xaml</code>（362 行）与原件逐行一致，问题全部在资源与装载层。
- 根因与修复（详见 [主界面标题栏接入对照-20261203.html](acceptance/主界面标题栏接入对照-20261203.html)）：
  1. `.gitignore` 的 `*.user` 把 `v2/framework/SunEyeVision.User/` 整个目录当 VS 用户文件忽略，迁移工程从未入库 → `Controls.Wpf` 12 个 CS0234、宿主编不出包。规则改为 `*.csproj.user`/`*.vbproj.user`，工程入库（`CodeManager`/`AccessUser`/`AccessUserInfo`，已按 `VM.User.dll` SHA256 `e448dc04…` + MVID `4c70409d-…` 逐成员核对）。
  2. 发布目录缺 `Module(sp)\x64`，`SevSolution` 静态构造抛 `DirectoryNotFoundException` → 启动失败。宿主工程加 `EnsureModuleSpDirectory` 构建期建目录。
  3. `.NET` 下 `SunEyeVision.Host.exe` 是原生 apphost，`ActivatorWrap` 按 `Librarys.Config` 里的 `.exe` 加载失败 → 宿主类型进不了 `TypeTable`，`BaseNode.LoadNodeListE` 把 6 个菜单节点当未登记类型丢弃。`ActivatorWrap.LoadAssembly` 增加 `.exe`→同名 `.dll` 解析，冻结文件 `Librarys.Config` 不改。
  4. 工具栏图标按 `pack://SiteOfOrigin` 读物理文件，输出缺 `Resources\ToolBar\` → 按钮空白。补原厂同名 42 个 png 并加部署规则。
  5. `AccessInfo` 默认值原为全零（未登录），按原厂出厂值（Admin/123456）修正，右上角「管理员」恢复显示。
- 验证：Host Release 0 错误；实机启动 → 引导窗口 →「通用方案」→ 主窗，标题栏 logo/菜单 5 项/工具栏 12 图标/管理员/仪表盘/窗口按钮与原厂截图逐项一致；日志不再出现「声明节点类型未登记」。
- 未验证/差异：菜单下拉（合成点击对原厂同样不弹，需人工点一次）；仪表盘红色告警角标（不实现加密狗，属产品差异）；保存后方案名显示。
- 主界面标题栏仍记为**待人工验收**；本轮为并行线独立提交，未合并主线。


**2026-12-02 v2 新框架树：内核层整体接入完成（26 工程，Release 0 错 0 警告）**：

- 位置 `v2/`（独立解决方案 `v2/SunEyeVision.slnx`，旧树未改动）；分支 `refactor/layer-restructure`，基线 `06a28000f`
- 路线：原厂 4.4 反编译源码**按原目录结构整层接入**，命名空间/标识符中立化（`VM.*→SunEyeVision.*`、`Hik*→Sev*`），零二进制引用、零原生库链接
- 本轮新增 8 个工程：`Xml`(18 文件)/`AppInterface`(42)/`UIHelper`(44)/`PlatformSDKCS`(168)/`Data`(123)/`VisionSdk`(71)/`VersionControl`(2)/`Core`(113)
- 两处取证修正（重要）：①`PlatformSDKCS` 以 `VM.PlatformSDKCS.Project`（158 文件，ImvsSdkDefine 14877 行）为准，`MVDSDK.VM.PlatformSDKCS.Project`（152）是残缺旧提取，缺 `CameraConnectStatusCallBack`/`ImageBaseData3D_V2`/`RangeImageBaseData_V2`/`IVarModule`/`ModuResultMemoryTypeEnum` 及两个 `IMVS_*` 结构；②`Apps.Data` 以 `Apps.Data.Full`（126）为准，`.Project`（57）缺 `ImageData` 完整实现（449→1029 行）与全部 ROI/形状模型。`ExternalCallHelper` 旧端口既缺 `IntPtrs2Structures` 等成员，又把 `double[]` 分支误写成 `float[]`，已按完整版重做
- 原生边界：`NativeMethods` 228 处、`CMvdImage` 20 处 `DllImport` 全部收敛为同名托管方法并显式抛 `NotImplementedException("原生入口 XXX 尚未托管实现")`，作为唯一 seam；`AssemblyResolveHelper` 去掉注册表 `AssemblyFoldersEx\VisionMaster`，只从本程序目录解析
- 授权：按既定决定不实现加密狗，删除 `DefaultVersionControlManager`（P/Invoke `VersionControl.dll`），`IsDongleLowerThanConfig` 恒 false
- 自测：`dotnet build v2/SunEyeVision.slnx -c Release` → 0 错 0 警告；`SunEyeVision.Host.exe` 冒烟存活，`ColorStyleSet.cfg` 与语言资源加载日志正常（无回归）
- 未做/未验证：启动链仍是仿写实现（`App.xaml.cs` + `Startup/StartupSequence.cs`），原厂 `App.cs`(565)/`Program.cs`(682)/`MainWindowData.cs`(1303) 未搬入；主界面 UI 栈未接入（AppsStyle 27 xaml、PcUi 223、BaseControls 218、VMControls.WPF 272、WPF.Release 99、XmlParser 365、XmlUI 197、HostShell 107）；`Mvvm`/`WriteableBitmapEx.Wpf` 两个 NuGet 未确认版本；XAML 层需批量改名 `assembly=VM.*` 与 `/XXX;component`（其中 `/Apps.Style;component` 1763 处）

**2026-12-02 重构交接：框架层结构重排 + 算法层替换（新对话在 `D:\MyWork\SunEyeVision_V2-refactor` 继续，详见 `docs/collaboration/handoff/2026/12/交接-框架分层重构-20261202-120000.md`）**：

- 分支 `refactor/layer-restructure`（基线 `1cb51c9c9`），与主树同一提交；新树尚未构建
- 目标：四层结构（框架/模块/工程算法/算子库）、废除双轨、参数模块化、框架整体迁移、算法换本方
- 已取证：节点=ModuleID+参数门面+结果门面；参数由执行侧按 `IMVS_Get/SetParamValue` 存取；`Run()` 只转发 `SyncSelfRun(ID)`；算法在执行侧按模块名映射
- 下一步：新树准备依赖+首次构建 → 确认 slnx/Directory.Build 修改授权 → 阶段 1 只搬不改


**2026-12-02 交接 Codex：模块目录作为工具程序集唯一住所（P0-2 收尾，详见 `docs/collaboration/handoff/2026/12/交接-模块目录作为程序集唯一住所-20261202-070000.md`）**：

- 已完成：8 个工具清单分类改原厂标识（Location/Measurement/ColorProcessing/SplitCombination/ImageProcessing）；声明导出器与生成器可用（实测 emitted=1，产出 5 份原厂形状声明）；生成时机改为打包期 `--emit-module-declarations`，已接入 `installer/Pack-Release.ps1` 封存前；组件身份重复已隔离解除，Release 构建 0 错误
- 待 Codex：`ToolDirectoryCatalog`/`PluginManager` 改为从 `Module(sp)/x64/<分类>/<模块>/<模块>Cs.dll` 发现工具程序集，发布根目录不再保留同名组件副本（禁区 rule-021）
- 验收未达成：工具箱出现本方工具并拖入生成节点，需上述加载改动合并后验证


**2026-12-02 交接 Codex：工具箱拖拽断点 + 参数页直连（详见 `docs/collaboration/handoff/2026/12/交接-工具箱拖拽断点与参数页直连-20261202-020000.md`）**：

- 基线 `282eda36f`；工作区未提交改动 7 项（正式 5 + 待清诊断 2），整链 Release 0 错误
- 未完成项移交：拖拽断点已收窄到「画布实例类型 / 热区 CanHotVisible」二选一（诊断数据见交接单），6 条临时诊断日志随改动在 `ToolItemGrid.cs`/`AdornerLayer.cs`，接手后先删
- 已完成的正式改动：`DeclaredParamsConfig`（通用 IParamsConfig）、`ToAlgorithmTabXml` 导出器（元素名=ParamTab 行类名）、`IToolDefinition.ManifestSource`、`MainWindowRuntimeEditing.TryOpenDeclaredParamsWindow` 直连接缝、`Release.Common.ps1` 封存增量哈希（实测 1.2 秒）
- 并行状态：参数页渲染修复（`282eda36f`）已验证；参数页直连窗口外观待实机验收

**2026-12-01 P0-3 前置·参数页渲染断点已修复（原厂 XML 参数行 → 真实控件）**：

- 根因：迁移件 `ParamUserControl` 被改写为只认自研 `NativeParameterRow` 的 `TryFindResource` 模板选择；原厂 XmlParser 行对象取不到键 → ContentTemplate=null → 参数行显示 ToString 文本。原厂版 `UserTempConverter`（惰性加载 3994 行基座模板）早已在仓但未接线，`globalresources.xaml.pending` 里的 `userTempConverter` 资源行也未落地。
- 修复（对齐原厂 `Apps.XmlUI.ParamUserControl.xaml.cs` 整类）：
  - `ParamUserControl.xaml.cs`：还原 `SetDefaultBinding`（DisplayType 绑定 + UserTempConverter）、`ExternDisplayType`、`OnPropertyChanged` 按行对象程序集动态合并 `/{程序集};component/DataTemplate/ParamUserControlDataTemplate.xaml`（排除 `SunEyeVision.SourceParameter`＝原厂排除 Apps.XmlParser、WindowsBase）；保留行选中命令的代码触发适配。
  - `GlobalResources.xaml`：补 `<local:UserTempConverter x:Key="userTempConverter"/>`（原厂 `globalresources.xaml:9`）。
  - 新增 `src/Plugin.Wpf/DataTemplate/ParamUserControlDataTemplate.xaml`：本程序集行模板契约（合并精简版 ParamRowDataTemplates + `DeclaredParameterRow` 行模板），保证自研声明参数链（`DeclaredFieldsView`/`NativeRoiScene`）不回退。
- 验证：`--params-probe`（ImageSourceModule + 原厂 AlgorithmTab.xml）参数行由「Enumeration ImageSourceType Lang_ImgSoc」文本变为真实控件（图像源/像素格式组合框、显示图像名称/拼接使能开关，agent-desktop 快照 `s17ikx4t10my5n` 取证）；UI Release 构建 0 错误；`Scope=Framework` 202/206 通过，4 失败经 stash 基线对照确认为存量（节点图标路径×2、参数窗口 ContextMenu、Blob ROI 命令，与本次改动无关）。
- 账本修正：P0-1（切默认路径到原厂壳）实际早已完成并经用户验收，任务板漏记已回填。

**2026-12-01 P1 方案持久化（.Sev 保存/加载/关闭）已完成**：

| 导出 | 实现 | 依据 |
|---|---|---|
| `IMVS_SaveSolution` | 内核模型 → `.Sev`（JSON，原子写：临时文件 + Move 覆盖），完成后投递 `nInfoType=17` | `SolutionManager.cs:295-325`；`CVmObjectBase.cs:699-705` |
| `IMVS_LoadSolution` | `.Sev` → 重建流程/模块/参数/前驱/图像源路径，重设 `nextNodeId`/`nextProcessId`，完成后投递 `nInfoType=20` | `SolutionManager.cs:261-293`；`CVmObjectBase.cs:726-732` |
| `IMVS_CloseSolution` | 停连续运行 → 清流程/模块/订阅/路径，投递 `nInfoType=832` | `SolutionManager.cs:488-497`；`CVmObjectBase.cs:1081-1087` |
| `IMVS_GetSolutionPath` | 返回当前方案路径，密码空（占位） | `SolutionManager.cs:733-777` |
| `IMVS_GetAllProcessList` | **原为空实现**，已按 `IMVS_PROCESS_INFO_LIST`（1000 项）填表；无流程返回 `-536870122` | `SolutionManager.cs:327-350` |

文件内容：`SchemaVersion/SavedAt/Processes[]`，模块含 `NodeId/ParentNodeId/DisplayName/ModuleDllName/ModuleGuid/Enabled/ExecuteCount/PredecessorIds/StringParams/BinaryParams(Base64)/ImageSourcePaths/SelectedImagePath`。UI 参数（`Position`/`SourceIndex*`/`TargetIndex*`）随 `BinaryParams` 入文件。运行期数据（输入端口值、执行结果、IO 声明）不入文件。

验证：探针「持久化 保存=0 关闭=0 加载=0 文件=True 回调=1/1 流程=4/4 模块=2 参数=True 位置=True 顺序=True exec=0」→ `RESULT=PASS`；UI Release 构建 0 错误；`Scope=Framework` 202 通过 / 4 失败（基线一致）。

**流程管理缺陷（用户本轮提出，已开始定位）**：

- 现象：流程内节点删除时，不同流程之间相互干涉。
- 已排除：节点 Id 为 Guid（`NodeCreation.cs:52`），不存在跨流程 ID 冲突；画布删除有归属校验（`DocumentCanvasProjection.cs:84`）；原厂 `CommonDispose` 只按 `Parent` 解绑本流程端口（`VmModule.cs:2702-2720`、`VmModuleSet.cs:789-798`）。
- 高度可疑：节点编号 `GlobalIndex` 用**跨流程全局池**分配（`DocumentSession.NodeCreation.cs:65-66` 把其它流程节点并入 `FirstFree`），原厂 `strDisplayName` 只传本地化名、不带序号（`VmModule.cs:2338-2339`），序号语义待取证。
- 原厂归属机制已证实：`nParentNodeType` + `nParentNodeID` 决定节点属于哪个流程（`VmModule.cs:2332-2333`）。

**2026-12-01 P0-1 方案扩展名改 .Sev（已完成）**：

用户决定：不使用原厂 `.solution`，统一改 `.Sev`。

替换范围（全仓 `.solution` 已清零，`docs/` 与 `.codebuddy/` 历史不动）：

| 位置 | 内容 |
|---|---|
| `src/Persistence/SolutionMetadataReader.cs:36` | `searchPattern="*.Sev"` |
| `src/UI/App.xaml.cs:822` | 启动参数扩展名判断 |
| `src/UI/Services/FileAssociationService.cs` | `Extension` 常量 + 注册表键（`Software\Classes\.Sev`、`OpenWithProgids`）共 5 处 |
| `src/UI/Services/Startup/StartupLaunchContext.cs:29` | 启动参数过滤 |
| `src/UI/Shell/Windows/MainWindowDocumentFiles.cs:36` | 保存对话框 Filter + DefaultExt |
| `src/UI/Shell/Windows/MainWindowStartupEntries.cs:18`、`StartPageWindow.xaml.cs:65` | 打开对话框 Filter |
| `installer/SunEyeVision.iss` | 关联/卸载清理/注释 7 处 |
| `tests/` | 32 个文件 + `manual-path-v3.golden.Sev`（git mv 并同步 csproj） |
| `scripts/` | 28 个验证脚本 |

验证：全仓 grep `\.solution`（排除 docs/.codebuddy）为 0；UI Release 构建 0 错误；`Scope=Framework` 202 通过 / 4 失败（与既有基线一致）。

未验证：`SunEyeVision.WorkflowGraph.Tests` 需 `S2_PRODUCT_ROOT` 载荷，运行时报「Approved dependency has no unique declared runtime winner: Microsoft.Win32.SystemEvents」，属载荷依赖校验环境问题，与扩展名改动无关。

**2026-12-01 方案生命周期取证 + 加密占位（用户决策两条）**：

用户要求：启动 → 新建/打开 → 保存 → 关闭方案 → 关闭软件 → 节点/方案持久化 整链逆向取证并替换自研；
**保留自研启动页/欢迎页 UI、logo、图，不用原厂图标与 logo**；**加密先占位**（不接原厂、不阻塞启动）；**扩展名用 `.Sev`**（不用原厂 `.solution`）。

一、已落地：加密与校验占位（`src/SourceCommon/PlatformSDKCS/Kernel/PlatformKernel.Protection.cs`）

| 导出 | 占位行为 |
|---|---|
| `IMVS_CheckSolution` | 无密码；`nValidFormat` 按文件是否存在给 0/1，**文件不存在也返回成功**，避免抛异常卡住启动 |
| `IMVS_CheckPassword` | 恒返回正确 |
| `IMVS_GetSolutionVersion` | 返回 `SunEyeVision-1` |
| `IMVS_CheckDataEncryptByDongle` / `IMVS_GetEncryptionFromDongle` | 未加密、无密钥 |
| `IMVS_DataEncryptByDongle` / `IMVS_DataDecryptByDongle` | 原样透传 |
| `IMVS_GetDongleSeries` / `IMVS_GetDongleInfo` / `IMVS_PF_GetDongleAuthority` / `IMVS_MakeServerReportDongleInfo` | 无加密狗、放行 |

验证：UI Release 构建 0 错误（`dotnet build src\UI\SunEyeVision.UI.csproj -c Release --no-restore`）。

二、取证产出（两份文档）

| 文档 | 覆盖 | 关键结论 |
|---|---|---|
| `docs/collaboration/acceptance/方案生命周期对照.md` | 启动、加载、保存、关闭方案、关闭软件、校验、节点持久化 | 原厂方案文件由**服务端整体序列化**（`IMVS_SaveSolution`/`LoadSolution`）；`GetModel/ImportModel` 只用于撤销与模型导入，**不是方案保存路径**；加载/保存/关闭靠回调 `nInfoType=20/17/832` 解除等待 |
| `docs/collaboration/acceptance/方案生命周期迁移方案.md` | 边界、批次 P0-P5、`.Sev` 改造清单 | **UI 与文件格式自持，流程与时序对齐**；`.Sev` 共 13 处替换点已列全 |

三、启动与关闭链（原厂证据）

- 启动：`App.cs:100-119`（WelcomeDialog）→ `:121-165`（后台初始化 + `BeforeStartMian`）→ `:167-185`（FrontendFirst 分支）→ `ShowMainWindow():354-363` → `:187-194`（打开最近方案，失败提示移除）。
- 关闭：`App.cs:385-397`（`IsCancelClose` → `ApplicationOperation.Dispose` → `Environment.Exit(0)`）→ `ApplicationOperation.cs:37-69`（`DoClose` → `ShieldModuleCbResult` → `VmSolution.Dispose` → `DestoryHandle` → 杀 CompatibleTool）。

四、未取证 / 待做

1. 我方关闭软件的清理序列行号（P4 依据）。
2. 原厂 `Program.IsCancelClose()` 的未保存判定细节。
3. `.Sev` 13 处尚未替换（清单见迁移方案第三节）。
4. P1 内核方案序列化（`IMVS_SaveSolution`/`LoadSolution`/`CloseSolution`/`GetSolutionPath`）仍为桩。

**2026-12-01 E0 内核缺口补齐（整批迁移前置）**：

用户决定“开工”，从 E0 起手。本轮补齐 4 个导出 + 1 个新发现（`IMVS_EnableModule` 与状态查询成对）。

| 导出 | 实现 | 证据 |
|---|---|---|
| `IMVS_GetModuleState` | 回填 1=启用 / 0=禁用；未登记返回 `MODULE_NOT_FOUND` | `ModuleManager.cs:312`（0 视为不可执行并抛 `IMVS_EC_NOT_SUPPORT`）、`:374-382` |
| `IMVS_EnableModule` | 设置模块启用状态（默认启用） | `ModuleManager.cs:364-372` |
| `IMVS_PF_ExecuteOnceEX_V30` | 复用流程执行路径（拓扑串行 + 结果记录 + `nInfoType=14` 回调），回填执行计数 | `ProcessManager.cs:299-308` |
| `IMVS_FuzzyQueryUIParamValue` | 按模块收集 UI 参数（模糊=包含、精确=相等），返回 `IMVS_UIPARAM_INFO_LIST_EX` 块；无匹配返回 `IMVS_EC_PARAM` | `ModuleManager.cs:1722-1750`；`VmModuleSet.cs:494/519/536` |
| 模块执行状态上报 | `IMVS_SelfExecuteOneModule` 后投递 `nInfoType=825`（`bIsSelfRun=1`） | `CVmObjectBase.cs:1062-1071`；`ModuleManager.cs:139/477-500` |

验证：UI Release 构建 0 错误；探针 `RESULT=PASS ... gaps=True`（退出码 0）；`Scope=Framework` 202 通过 / 4 失败，与既有基线一致。

实现要点（踩过的坑）：`IMVS_UIPARAM_INFO_EX.pastParamValPtr` 与 `IMVS_REPORT_MODULE_STATUS_INFO_LIST_EX.pstModuleStatuInfoPtr` 是私有指针字段，反射写入**必须改装箱副本再拆箱封送**，直接对局部值类型 `SetValue` 只改箱子，会封送出空指针（实测触发 `IntPtr2Structures` 空引用）。

下一步：E1（执行入口接线）——把 `ProcedureConfigControl`/`RunButtonControl` 接进主窗，运行按钮即可驱动 `VmProcedure.Run()` → 内核执行。

**2026-12-01 整批迁移取证（工具→节点→执行→显示）**：

用户决定：完整逆向对标取证后整批迁移，把自研执行链与自研界面壳替换掉。

一、本轮产出（四份对照文档，全部带 文件:行号）

| 文档 | 覆盖 | 关键结论 |
|---|---|---|
| `docs/collaboration/acceptance/执行入口对照.md` | 运行一次/连续/停止的按钮与命令 | 入口 UI 与命令两边**逐字一致**（`ProcedureConfigControl.xaml:295/350`、`VmProcedureDecorator.cs:469/494`），缺的只是父控件未接进主窗 |
| `docs/collaboration/acceptance/结果显示对照.md` | 结果 → 图像/图元/文本/结果树 | 原厂是**声明驱动**：界面内容来自 `VmSolution.Instance[FullPath+".[Display]"]` 参数根（`ModuleDisplayDecorator.cs:1126-1127`），不是强类型结果类；显示规则在 `<工具>Display.xml` 的 `Object.Type` + `Feature.Mapping` |
| `docs/collaboration/acceptance/执行调度对照.md` | 顺序来源、并发、跳过 | 顺序只来自连线（`SourceIndex/TargetIndex`），无执行序号字段；**批次内是否并行未取证**（服务端未反编译） |
| `docs/collaboration/acceptance/工具三件套迁移清单.md` | 18 个工具可行性 | 18/18 均具备四类 XML + `Cs.dll`；PixelCount/GrayMatch 必须用 **VA 变体**（`isVisible=false` 的隐藏模块不能取） |

二、本轮新增的前置缺口（E1 之前必须先补）

| 缺口 | 影响 | 证据 |
|---|---|---|
| `IMVS_GetModuleState` 仍是桩 | `ModuleManager.SyncSelfRun:312` 调用它 → 参数窗“执行一次”直接抛异常 | `PlatformKernel.Stubs.cs:38-39` |
| `IMVS_PF_ExecuteOnceEX_V30` 仍是桩 | 带执行计数的接口执行不可用 | `ProcessManager.cs:299-308` |
| `IMVS_FuzzyQueryUIParamValue` 仍是桩 | 原厂画布打开方案时读不回连线 | `VmModuleSet.LoadConnections:494,519` |
| 缺少模块级工作状态回调 | 单模块自执行的等待标志无法解除 | `ModuleManager.cs:317-337` |

三、整批迁移方案（`docs/collaboration/acceptance/整批迁移方案.md`）

批次：**E0 内核缺口** → E1 执行入口接线 / E2 工具三件套（16 个）/ E3 画布+参数窗 → E4 结果显示 → E5 逐层删自研。

五段结论：全部是“移植 + 接线 + 删自研”，**没有一段需要重写引擎**。

四、未取证（不进入实施）

1. 原厂批次内是否并行执行（需实机：两个互不相连模块看日志时间是否重叠）。
2. 无连线模块的执行次序。
3. 分支/禁用的跳过语义（需读 `IfModule`/`IfBranchModule` 的 Cs.dll）。
4. 多流程运行按钮 `RunButtonControl` 的宿主。
5. `[Display]` 参数根的注册时机。
6. `ModuleCurrentResultList`（当前结果表）的填充规则。

**2026-12-01 工具链路联调打通（图像源 → BLOB 分析）**：

一、本轮落地（全部带原厂证据）

| 层 | 内容 | 证据 |
|---|---|---|
| 流程 | `IMVS_AddOneProcess`/`DeleteOneProcess`/`SetProcName`/`GetModuleListInProcess`/`ConnectOneModule`/`DisConnectOneModule`/`CloseOneModule` | `IMVS_PROCESS_INFO`(:111)、`IMVS_MODULE_INFO`(:132)、`IMVS_MODULE_INFO_LIST`(:190)；`VmModule.CreateToModuleSet` 传 `nParentNodeType=1`+流程ID(:1679)、`20`+Group(:1684)；`NextModules_CollectionChanged` 上报连接(:2485/2504)；`ProcessManager.GetModuleListInProcess`(:445-470) |
| 执行 | `IMVS_ExecuteOnce_V30`（拓扑排序）、`ContinousRunStart_V30`/`StopExecute_V30`/`SetContinousRunInterval(_V30)`/`GetProcContinousRunInterval`/`QueryModuleRunningState`；结束投递 `nInfoType=14` 工作状态 | `ProcessManager.SyncExecuteOnce`(:277-297)、`GetWorkStatusCallBackInfo`(:630-651)、`CVmObjectBase.delegateOutputCallBackFunc` case 14(:763-771)、间隔表单初值 100ms(`SysParamSet.xaml.cs:52`) |
| 端口 | `IMVS_SubscribeResultEx`/`UnSubscribeResultEx`（端口级映射）；`IMVS_SetInputInt/Float/String/Image/Bytes`；`IMVS_SetParamValueForImageSource` | `VmModule.Subscribe`→`SubscribeResult`(:1831-1842)、`IMVS_SUBSCRIBE_INFO`(`nSubModuleID/strSubInput/nPubModuleID/strPubOutput`)、`CModuleParamBase.SetInput*`(:277-411，端口名加 `%`)、`IMVS_SetParamValueForImageSource @1806469a0` 仅句柄校验后转发(`build_temp/ghidra-out/SetParamValue.c`) |
| 结果 | `ModuleResultPublisher` 按 `IMVS_MODULE_RESULT_INFO_EX` 组包；`RelocateResultPointers` 同时重定位 chunk 内 `pData` | 类型码 1=int/2=float/3=string/4=image(`ModuleResultManager.cs:189/220/252`)、图像值名 `Image/Width/Height/PixelFormat`(:260-271)、chunk `nUseRealData=1`(`ModuleManager.LargeObject:594-599`) |
| 工具 | Blob 三件套照抄移植（4 类，只改命名空间）；`ImageSourceExecutor` / `BlobFindExecutor` 托管执行体 | `BlobFindParam.cs:1958` 输入端口 `InImage/InImageWidth/InImageHeight/InImagePixelFormat`；`IMVSBlobFindModuTool : VmModule` |

二、实测结果（`tests/PlatformModuleProbe`，真实标定图 `D:\MyWork\测试图片\标定\1.jpg`）

```
[probe] 流程 pid=10000 模块数=2 名称=ImageSourceModule,IMVSBlobFindModu connect=0 listCode=0 exec=0 order=上游→下游 callback=True
[probe] 联调 图像源=1280x960 blobNum=998 areas=718420,11,2,3,...
[probe] RESULT=PASS ... process=True chain=True
```

- UI Release 构建 0 错误（`dotnet build src\UI\SunEyeVision.UI.csproj -c Release --no-restore`）。
- 探针构建需加 `-p:SunEyeVisionSkipPayloadSeal=true`，产物在 `Release\_validation\bin\PlatformModuleProbe\Release`。

三、未做/未验（不当作已实现）

1. 执行体是联调口径：`ImageSourceExecutor` 只读本地图并统一输出 Mono8，相机采集/多图轮播/自动播放未接；`BlobFindExecutor` 只做阈值+连通域+面积/圆度，形状筛选、掩膜、ROI、二值图输出未接，算法完整语义仍待按原厂对齐。
2. `IMVS_ContinousRunStart_V30` 用后台线程实现，未做实机连续运行验收；`IntervalMs` 未设置时取参数页表单初值 100ms。
3. 图像格式只支持 Mono8 链路；`PixelFormat` 非 17301505 时 Blob 执行体直接返回 `IMVS_EC_PARAM`。
4. 结果值未覆盖图形类（`RectI`/`RectBox`/`PointF` 等）与 `pChunkValue`；`QueryModuleRunningState` 字段取中性值（推断）。
5. 真实工具窗口（`ParamsTabControlBase`）仍未接线，双击节点打开的仍是自研 `RuntimeToolEditorWindow`。

**2026-12-01 沟通基线（提交前状态）**：

一、K1 已落地并构建通过
- 内核：`src/SourceCommon/PlatformSDKCS/Kernel/`（`PlatformKernel` + `PlatformKernel.Binding` + `PlatformKernel.ErrorMessages` 219 条 + `PlatformKernel.Stubs` 206 条 + `KernelNotSupportedException`）。
- 路由：`ServerSDKAPI` 226 个函数、`GlobalModuleManager`/`SolutionManager` 直调处全部改走内核；删除 `NativeMethods.cs`、`ManagedModuleStore.cs`。
- 句柄：`CVmObjectBase` 静态构造经 `IMVS_PF_CreateHandle` 取真实句柄。
- 验证：`dotnet build src\UI\SunEyeVision.UI.csproj -c Release --no-restore` 0 错误；`Scope=Framework` 202 通过 / 4 失败，与既有基线一致（`CanvasNodeVisualAdapterTests`×2、`CanvasSessionTests.Tool_parameter_windows…`、`EditorDebugSessionTests.Blob_roi…`）。

二、K2 已完成（全局变量优化随后由用户挂起）
- 变量模块命令：`AddVar`/`ModifyVar`/`DeleteVar`/`AddGroup`/`DeleteGroup`/`ReNameGroup`/`VarGroupInfo`/`GlobalScipt-<var>`，协议依据原厂 `VariableManager` 写端（931-979、1013-1022、1137-1293、1420-1543、1636-1670、1762-1771）。
- 内核 `RegisterModule` 增字符串参数处理器；变量窗口关闭时注销 13000（修复二次打开报“模块已登记”）。
- 控件主题：`SourceControls/themes/generic.xaml` 并入 `PcUI/generic.xaml`（对应原厂 `Apps.PcUI/themes/generic.xaml:9,58`），修正 `/Apps.PcUI;component/Styles/HorizontalScrollViewer.xaml` 悬空引用。
- 实机：分组页签显示“分组0 / 分组1”，点击“添加变量”生成 `var0` 行、无“添加变量异常”。

三、挂起与未决（用户 2026-12-01 决定全局变量优化暂挂）
- 页签后的“+”按钮未确认（UIA 树里无该按钮节点）。
- 打开窗口约 7–13 秒出现堆损坏 `0xc0000374`（pid 11780/14008/28592）；转储在 `%LOCALAPPDATA%\CrashDumps\SunEyeVision.UI.exe.*.dmp`，`dotnet-dump 9.0.661903` 已装。
- 变量行“详情”打开 `RunParamsSelectWindow` 抛 `XamlParseException`，内层 `FileNotFoundException 'Presentation.Controls'`；仍有 `/Presentation.Controls;component/...` 旧 pack URI（SharedStyles 目录已排除，具体环未定位）。

四、工具调试窗口迁移：取证已补，待用户选路线
- 原厂桌面链由 `VmSolution.Instance` 驱动：`VMControls.WPF.Release` 已反编译（`VmMainViewConfigControl.xaml:3` 内嵌 `MainViewControl`；`.xaml.cs:171/217` 注入 `Solution`、`SelectionChanged→SelectedModule`）。
- 原厂无独立“调试窗口”，即 `ParamsTabControlBase : TabWinBase`；`Vm*Config*` 系列是 SDK/COM 嵌面。
- 工具自带窗口真实存在（72 个工具 dll 中 13 个带窗口，6 个是 `ParamsTabControl4*`），但编译期绑定 `VMControls.WPF` 程序集身份，本方改名后无法直接加载。
- 底部命令组：162 份 `AlgorithmTab.xml` 中 128 份引用 `BottomCommandGroup`，`BottomCommandGroup2` 零引用。
- 待决策：路线 A（托管 `VmModule` + 原厂链，治本）/ 路线 B（只迁壳）；下一步先跑 `VmModule` + `AlgorithmTabRoot` 探针。

**2026-12-01 内核重写 K1 设计（先定边界，再写代码）**：

路线已由用户裁决：重写内核（“把这个 dll 反编译，把它的功能做到我们的软件上”）。

一、原厂证据（`iMVS-6000PlatformSDK.dll` 反编译，产物 `build_temp/ghidra-out/*.c`）

| 事实 | 证据 |
|---|---|
| 句柄模型：全局句柄槽表；`CreateHandle` 取槽初始化，成功返回 0 并写回句柄 | `IMVS_CreateHandle @180645480`（`CreateHandle.c`） |
| `DestroyHandle` 释放并从表移除 | `IMVS_DestroyHandle @180645600`（`DestroyHandle.c`） |
| 所有业务导出先查句柄表，查不到/上下文空 → `0xE0000006`=`IMVS_EC_INVALID_HANDLE`(-536870906) | `IMVS_SetParamValue @1806468d0`、`IMVS_GetParamValue @180646a40`、`IMVS_SetBinaryData @180647300`、`IMVS_GetBinaryData @180647520` |
| 名空/值空 → `0xE0000001`=`IMVS_EC_PARAM` | `CServerManager::SM_SetParamValue @180667770`（`SetParamCore.c`） |
| 命令串 `"%d-%u-Set*%s*%s"` / `"%d-%u-Get*%s*%u"`，缓冲 1024 字节 | 同上 + `GetParamCore.c` |
| 缓冲长度为 0 或值长 ≥ 缓冲 → `0xE0000012`=`IMVS_EC_PARAM_BUF_LEN`(-536870894) | `SM_GetParamValue @1806679c0`（`GetParamCore.c`） |
| 二进制：结构空或模块 ID ≥ `0x80000000` → `IMVS_EC_PARAM` | `SM_SetBinaryData @18066f150`（`SetBinaryCore.c`） |
| 错误消息：纯客户端查表 `NAME:English message`，未知码 `"%d:No such error!"` | `IMVS_PF_GetErrorMsg @180641080`（`GetErrorMsg.c`） |
| 原厂模型层对“无进程”的内核返回码 `-536870122`(`IMVS_EC_MODULE_PROCEDURE_NOT_FOUND`) 容错为空表 | `ModuleManager`/`SolutionManager.GetAllProcessList`（提交 `c34a7d5ab` 原貌） |
| 真正存储/执行在服务端 `PlatformManager.dll`（字符串混淆），客户端只是薄壳 | `SetParamCore.c` 的 `SendAndRecvCommand` |

二、设计决策

1. **对外签名不变**：`ServerSDKAPI` 226 个函数全部改路由到托管 `PlatformKernel`
   （`src/SourceCommon/PlatformSDKCS/Kernel/`，命名空间 `SunEyeVision.SourceCommon.PlatformSDKCS.Kernel`）；
   删除 `NativeMethods.cs` 对原厂 DLL 的 P/Invoke，产品不再引用该原生库。
2. **进程内内核**：句柄为内核注册表中的真实句柄；`CVmObjectBase` 静态构造调用 `IMVS_PF_CreateHandle` 取得句柄，
   恢复原厂模型层“句柄处处校验”的结构，不再用零句柄特判。
3. **恢复模型层原貌**：撤回此前在 `ModuleManager`/`SolutionManager`/`GlobalModuleManager`/`CVmObjectBase` 里的 5 处就地托管分叉，
   一律回到提交 `c34a7d5ab` 的原厂结构；语义全部收进内核。删除 `ManagedModuleStore`。
4. **失败策略**：未实现的函数抛 `KernelNotSupportedException`（带函数名），不返回 0、不返回假数据；
   参数校验/句柄错误按上表返回原厂错误码。
5. **K1 实现域**：句柄生命周期、输出平台回调登记、错误消息整表、参数字符串读写、二进制长度/读写、
   模块显示名、模块输入/输出 IO 信息、进程列表（无进程 → `IMVS_EC_MODULE_PROCEDURE_NOT_FOUND`）。
6. **模块登记**：模块必须先登记才能读写参数；登记时可挂二进制参数处理器（变量模块的导入/导出命令）。

三、推断项（服务端行为不可见，按原厂错误码表语义选定，待原厂实机校准）

- 未登记模块的参数读写 → `IMVS_EC_MODULE_NOT_FOUND`；
- 已登记模块的未知参数读取 → `IMVS_EC_MODULE_PARAM_NOT_SUPPORT`。

四、K1 明确不做（后续批次）

- `IMVS_AddOneModule` 起的模块创建/连线/订阅/执行/结果链（需与宿主执行引擎的桥接设计）；
- 方案保存/加载、Group 导入导出、全局脚本宿主（`IMVS_StartGlobalScript`）、FTP、相机、通信。

**2026-12-01 `#148` 诊断纠偏：是参数页重复挂载，不是窗口未释放**：
- 在 `EnsureAttachable` 的异常里带上身份后实测得到：
  `控件=DeclaredFieldRow#64777607 父级=null`。
  父级为空说明不是“挂在旧窗口上”，而是命中 `_positions`/`_rows`/`_pendingContent` 字典——
  **同一个 `DeclaredFieldsView` 内部把同一行挂载了两次**。
- 释放链已核实完整、无需修：`RuntimeToolEditorWindow.cs:86 Release(editor.Dispose)` →
  `ReleaseView()` → `view.Dispose()` → `DeclaredSettingsView.Detach()` 里 `cleanup.Add(fields.Dispose)`。
  上一轮“窗口未释放”的假设被推翻。
- 现有幂等保护只在排队重放路径上（`DeclaredFieldsView.cs:260` 注释处：同页重复安装跳过），
  而 `AddAfterField`(`:293`) 与直接安装(`:267`) 没有同页幂等，重复调用即抛。
- 修复方向（未实施）：给行/内容的重复安装加统一幂等判定（同页同位置重复 → 跳过；跨页冲突仍拒绝），
  并把 `_rows`/`_positions` 的登记与安装做成原子，避免半安装后残留登记。
- 验证：`UI` Release 0 错误；测试临时断言已还原；基线 30 失败 / 176 通过。

**2026-12-01 `#148` 根因确认：第二次打开参数页时控件仍有父级**：
- 在被吞异常的位置加断言（临时，已还原）后拿到了真实原因：
  `参数页组装失败：控件已经属于一个参数行或其他活动视图。`
- 抛出点：`src/Plugin.Wpf/Fields/DeclaredFieldsView.cs:356` 的 `EnsureAttachable`——
  判定条件包含 `view.Parent is not null || VisualTreeHelper.GetParent(view) is not null`。
- 即：第二次打开调试窗复用控件时，控件仍挂在已关闭的编辑器上（父级未解除），组装被拒绝；
  `ExecuteOpenDebugWindow` 是 `async void`，该异常被写进 `StatusText` 后吞掉，测试只看到“窗口集合为空”。
- 修复方向（未实施）：关闭旧编辑器时确保字段控件从视图树解绑，或组装前先解除旧父级；
  不能简单放宽 `EnsureAttachable` 判定，那会让同一控件被两个视图持有。
- 基线不变：`Scope=Framework` 仍是 30 失败 / 176 通过。

**2026-12-01 `.gvar` VarItem 分支实测通过（带真实数据）**：
- 探针（已还原）向模块写入两个变量后导出，生成文件结构完整：
```xml
<Root>
  <Version>1</Version>
  <MetaInfo><ModuleID>13000</ModuleID></MetaInfo>
  <GroupInfo>默认分组</GroupInfo>
  <VarItem>
    <Index>0</Index><Name>var0</Name><Type>int</Type><Value>0</Value>
    <Remark>备注A</Remark><GroupInfo>默认分组</GroupInfo><Guid>5ccd…</Guid>
    <CommEnable>0</CommEnable><Combination>0</Combination>
    <LinkInfo><LinkCount>0</LinkCount></LinkInfo><SubIOInfo><SubCount>0</SubCount></SubIOInfo>
  </VarItem>
  <VarItem>…var1/string/hello…</VarItem>
</Root>
```
- 回读结果：`read=2 first=var0/int/0`，中文备注与分组完整保留 → 写→读闭环成立。
- 仍未做：窗口「导出」按钮 → 命令通道的端到端（按钮对自动化不可见）；原厂真实 `.gvar` 对照校准 `Version`/`MetaInfo`/Base64 三处。

**2026-12-01 `.gvar` 读写实现完成，写出结构已实测**：
- 新增 `GlobalVariableFile`（`src/SourceParameter/Apps.XmlParser.Variable/GlobalVariableFile.cs`），按反编译取证结构读写文本 XML。
- `ManagedModuleStore` 的 `GlobalValueImport/Export` 改为转交变量模块；`ManagedVariableModule` 注册命令接收者，导出写文件、导入读文件并刷新变量表。
- 实测（临时探针，已还原）：调 `Write` 落盘后生成结构正确的文件，`Read` 回读成功（空表场景 count=0）：
```xml
<?xml version="1.0" encoding="utf-8"?>
<Root>
  <Version>1</Version>
  <MetaInfo><ModuleID>13000</ModuleID></MetaInfo>
  <GroupInfo></GroupInfo>
</Root>
```
- 未验证：`VarItem` 非空分支（窗口「添加变量」走的是 `dialog.Items`，不写进模块变量表，因此探针取到的仍是空表）；
  导出按钮本身对自动化不可见，端到端仍需人工点一次。
- 待校准：`Version` 取值、`MetaInfo` 其它字段、`Value` 的 Base64 分支（需原厂真实文件对照）。

**2026-12-01 `.gvar` 格式反编译取证（已完成，无需样例文件）**：

取证路径（全部可复现，产物在 `build_temp/ghidra-out`）：
1. 客户端 `iMVS-6000PlatformSDK.dll` 的 `IMVS_SetParamValue @ 0x1806468d0` 只是薄壳，转 `FUN_180667770`
   （`CServerManager::SM_SetParamValue`），后者拼命令串 `"%d-%u-Set*%s*%s"` 并 `SendAndRecvCommand` → 说明是客户端/服务端架构；
2. `PlatformManager.dll`（9.2 MB）与客户端里 `GlobalValueExport`/`.gvar` 明文全无；
3. 真正实现在 `Applications\Module(sp)\x64\Global\GlobalVariableModule\GlobalVariableModule.dll`（443 KB，字符串明文）；
4. 该库 1876 个函数中仅 1 个引用 `GlobalValueExport`（全量扫描脚本 `DumpAllContaining.java` 命中）；
5. 其导出分支：按名匹配 `"GlobalValueExport"` → 打开文件 → `FUN_180030470` 生成内容 → `ostream::write` 写盘；
6. `FUN_180030470` 的键名清单即完整结构；`FUN_180011650(parent,name)` = 建子节点+设名，
   `FUN_18000d9a0(node,key,value)` = 建子节点+写文本 → **元素文本式 XML，不是属性式**；
7. 根元素名 = `Root`（读 `DAT_180059310` 得字符串 "Root"，脚本 `PrintAt.java`）。

`.gvar` 结构（文本 XML）：
```xml
<Root>
  <Version>?</Version>
  <MetaInfo><ModuleID>13000</ModuleID></MetaInfo>
  <GroupInfo>默认分组\v其它分组</GroupInfo>
  <VarItem>
    <Index>0</Index><Name>var0</Name><Type>int</Type><Value>0</Value>
    <Remark/><GroupInfo/><Guid/><CommEnable>0</CommEnable><Combination>0</Combination>
    <LinkInfo><LinkCount>0</LinkCount></LinkInfo>
    <SubIOInfo><SubCount>0</SubCount></SubIOInfo>
  </VarItem>
</Root>
```
二进制值走 `Base64`；分组分隔符为 `\v`（与 `VarGroupInfo` 一致）。

未确认项：`Version` 的具体取值、`MetaInfo` 内是否还有其它字段、`Value` 的类型编码（数值/文本/Base64 的分支条件）。
下一步：按此结构实现 `ManagedVariableModule` 的导入/导出，并用原厂读我们的文件、我们读原厂的文件双向验证。

**2026-12-01 托管内核层设计边界（先定边界，再写代码）**：

背景：原厂「模型层调内核」的实现全部落在闭源 native 库 `iMVS-6000PlatformSDK.dll`（源码里只有 `DllImport`），
本产品不随包分发该库。前几轮为解决“窗口打不开”，逐点写了托管替代，属于**边做边设计**，现按规则补设计边界。

一、已改动的分层归属（必须区分“迁移”与“自研”）

| 改动 | 归属 | 说明 |
|---|---|---|
| 补 `ThemeInfo`、启用 `controls/themes/*` | 迁移补全 | 原厂程序集本有该特性与字典，搬运丢失 |
| 修 XAML 类型前缀/命名空间/缺图 | 迁移纠错 | 反编译产物语法损坏，非设计 |
| `ManagedModuleStore` | **自研** | 原厂无此物，存储在内核 |
| `ManagedVariableModule` | **自研** | 原厂由插件 `GlobalVariableModuleCs.dll` 提供 IVarModule 实现 |
| `CVmObjectBase` 静态构造去掉句柄创建/全局脚本/回调注册 | **自研取舍** | 原厂此处确实调内核，是我们选择不调 |
| `ModuleManager` 参数/显示名/端口 IO 信息改托管 | **自研** | 同上 |
| `SolutionManager.GetAllProcessList` 返回零进程 | **自研取舍** | 托管态无内核进程 |
| 写回走 `dialog.Items` + 草稿管线 | 宿主接线 | 宿主侧适配，不属于内核 |

二、托管内核层的语义约定（若继续，按此执行）
- 参数存储：按「模块 ID + 参数名」保存字符串/二进制，进程内有效，不持久化到方案文件；
- 变量表：`VarCount` / `GlobalValueList` / `VarGroupInfo` 三个键为唯一真源，值以 UTF-8 定长字节写入，类型名一律小写；
- 端口 IO 信息：按模块 ID 保存“最近一次提交值”，未提交返回 null（不伪造空结构）；
- 进程列表：恒为零（跨进程链接栈为空），不伪造进程；
- 导入/导出：未取证 `.gvar` 之前一律显式抛 `NotSupportedException`，不得静默。

三、明确不实现（能力边界，不得当作缺陷反复补）
- 跨流程链接同步、变量上报时序、远程模式（FTP 临时文件）、`.gvar` 导入导出（待样例）；
- 内核级句柄、全局脚本宿主、平台回调。

四、待你裁决的路线（我不再自行选择）
- A 继续托管内核：按上面约定继续，作为独立组件维护，差异清单随代码提交；
- B 回退自研替代：`CVmObjectBase`/`ModuleManager`/`SolutionManager` 恢复原厂调用，窗口在内核缺失时不工作；
- C 折中：保留迁移补全（ThemeInfo/资源/XAML 纠错），自研内核部分单独抽离不并入主线。

**2026-12-01 `#148` 首个失败用例归因（诊断，未改码）**：
- 用例：`CanvasSessionTests.Node_open_keeps_the_old_selection_through_close_and_rejects_disabled_nodes`（`CanvasSessionTests.cs:48`），
  失败为 `Assert.Single() Failure: The collection was empty`——第二次打开调试窗后窗口集合为空。
- 代码事实：`MainWindowViewModel.ExecuteOpenDebugWindow`（`:1200`）是 **async void** 且整体 try/catch 把异常写进 `StatusText` + `PluginLogger`；
  真正的窗口在 `MainWindowRuntimeEditing.OpenFormalNodeEditor`（`:152`）构造，随即 `InitializeRuntimeEditor`（`:194-195`）失败会
  关窗并重抛。
- 推论（未证实，需实测确认）：第二次打开时 `InitializeRuntimeEditor` 抛异常 → 被 async void 吞进 `StatusText`，
  窗口被关闭 → 测试看到“集合为空”。也就是说失败表现是“静默”，根因在初始化阶段。
- 下一步建议：在用例里读取 `StatusText` / `PluginLogger` 输出，把被吞掉的异常显出来，再针对初始化失败点修；不要先按“窗口没创建”去改创建逻辑。

**2026-12-01 多行变量写回实测通过（索引与排序）**：
- 实测：空白方案 → 打开迁移版窗口 → 连点两次「添加变量」→ 关闭 → 重开，
  表格为 `var0`（序号 0）/ `var1`（序号 1），类型均为 `int`，当前值均 `0`，底部计数“共 2 条”。
  截图 `Release/_validation/gv-multi-1.png`。
- 说明写回不仅能处理单条，索引与顺序也正确（`ApplyVariableEdits` 里按 `dialog.Items` 顺序写 `Index`）。

**2026-12-01 `GetAllProcessList` 托管化，删除变量路径打通**：
- 处置：`SolutionManager.GetAllProcessList` 不再调 `IMVS_GetAllProcessList`，托管态如实返回“零个进程”
  （进程由内核创建，我们只有一个进程内的方案）；`VmSolution.GetLinkStack` 因此返回空链接栈，
  不伪造跨进程链接。
- 实测（探针，已还原）：`AddVar("probeA")` → `DeleteVar("probeA")` 全链通过（`[GV-Probe] delete ok`），
  不再出现 `0xC0000409` 之外的原生错误。
- 说明：删除后跨流程的链接同步仍不生效——托管态没有内核进程与链接栈，这是能力边界，不是隐藏失败。
- 验证：全量 Release 0 错误。

**2026-12-01 删除变量路径的原生卡点定位**：
- 临时探针（已还原）直接调用 `VariableManager.DeleteVar`，拿到完整异常链：
  `DeleteVar`(`VariableManager.cs:1021`) → `DeleteIO`(3897) → `ChangeToSendReceiveData`(862) →
  `VmModuleSet.GetAllModuleByType`(891) → `VmSolution.GetLinkStack`(2145) →
  `SolutionManager.GetAllProcessList`(`SolutionManager.cs:340`) → 原生 `IMVS_GetAllProcessList`，零句柄报错。
- 另发现：`AddVar` 不会更新 `ManagedVariableModule` 自己的变量表（命令只写进存储），
  所以 `VariableCount` 在探针里仍为 0；这不影响窗口写回——写回以 `dialog.Items` 为准。
- 下一步修复点明确：托管化 `SolutionManager.GetAllProcessList`（连同 `GetLinkStack` 所需的进程列表），
  否则删除变量在窗口里会走到同样的原生失败。

**2026-12-01 导入/导出改为显式失败，不再是静默无反应**：
- `ManagedModuleStore.SetBytes` 对 `GlobalValueImport` / `GlobalValueExport` 两个键直接抛 `NotSupportedException`
  （文案说明 `.gvar` 格式未取证、托管实现尚未提供）。
- 效果：点窗口上的「导入 / 导出」会走原厂原有的失败提示（`Lang_ExportFailed` / `Lang_ImportFailed`），
  用户能知道“没做成”，而不是以为导出成功却找不到文件。
- 验证：全量 Release 0 错误。真正的导入/导出仍待 `.gvar` 样例。

**2026-12-01 独立驱动内核实证失败（`.gvar` 只能由原厂环境产生）**：
- 写了临时控制台探针（`%TEMP%\gvarprobe`，不入库），直接 `DllImport` 全路径的
  `iMVS-6000PlatformSDK.dll`，调用 `IMVS_PF_CreateHandle` / `IMVS_SetParamValue(13000, "GlobalValueExport", path)`。
- 结果：进程以 `0xC0000409`（-1073740791）直接崩溃，无任何输出；与之前宿主崩溃同型，
  说明内核必须运行在原厂运行时环境（PlatformManager 等）里，**无法被我们的进程独立驱动**。
- 三条自动取证路径已全部排除：① 静态（REA 超时、字节扫描无字符串，DLL 已压缩）；② 独立驱动内核（崩溃）；
  ③ VM UI 自动化（全局变量入口是无名图标，顶栏菜单不在自动化树）。
- 结论：`.gvar` 样例只能由**人工在原厂窗口导出一次**获得。

**2026-12-01 导入/导出文件类型取证：`.gvar`**：
- 原厂证据：`docs/07-工具逆向/decompiled/WpfControls/VMControls.WPF.GlobalUI/GlobalVariableDialog.xaml.cs:1682-1703`，
  导出用 `SaveFileDialog`，`Filter = "*.gvar|*.gvar"`；导入同理（`GlobalVariableDialog.xaml.cs:1594`）；
  远程导出临时路径常量 `/root/vmtempfiles/ftp/ModelFiles/temp.gvar`（同文件 2050 行）。
- 本方迁移窗口一致：`GlobalVariableDialog.xaml.cs:1594/1696/1998` 同样使用 `*.gvar`，`REMOTE_TEMP_FILE_NAME = "temp.gvar"`。
- 内容结构仍未取证：`.gvar` 的字段布局由内核写盘，源码侧只传路径。全盘搜索（VM 安装目录、用户目录、工作区）**没有任何 `.gvar` 样例文件**，
  因此无法从现有材料反推结构。
- 结论：需要一份真实 `.gvar`（原厂窗口导出一次即可），才能确定容器内部是文本还是二进制、字段顺序与编码。

**2026-12-01 原厂实机取证进展与卡点（`--headed` 物理点击有效）**：
- 关键发现：`agent-desktop click ... --headed` 能驱动 VM 起始页的「通用方案」卡片——之前语义点击无效，加 `--headed` 后
  工作区成功打开（窗口标题由「引导窗口」变为「VisionMaster」，截图 `Release/_validation/vm-3.png`，版本 V4.4.0 Build20250516）。
- 新卡点：顶栏的「全局变量」是**无名称的图标按钮**（截图里 `Var` 图标，x≈130），快照拿不到它的 ref；
  退而点「配置」，打开的是「10000 流程」的输入/输出/运行参数窗口，不是全局变量窗口。
- 结论：距取证只差“能点到那个 Var 图标”。可行办法：让 agent-desktop 支持按坐标点击，或人工点一次进入全局变量窗口后，
  再由脚本接管后续（加变量、导出）。
- 已关闭 VM 进程，未留后台。

**2026-12-01 原厂实机取证受阻：起始页卡片点击不生效**：
- 两次启动 `VisionMaster.exe`（4.4.0），起始页正常显示，但点击「通用方案」卡片（含连点两次、焦点激活后重试）
  均无反应，截图与点击前字节一致（`Release/_validation/vm-1.png`、`vm-2.png` 同一张）——
  headless 语义点击无法驱动该卡片的交互（卡片不是可点击的可访问节点）。
- 仓内既有证据（`docs/collaboration/evidence/全局变量控件整体迁移方案-20261102.html`）只写到
  “导入导出须逐项归档”，没有文件格式。
- 结论：导入/导出格式取证需要**人工在 VM 里导出一次**（约 30 秒操作），或改用带方案参数的启动方式绕过起始页。
  已关闭 VM 进程，未留后台。

**2026-12-01 导入导出格式取证尝试（静态路径已排除）**：
- 用 REA 打开 `C:\Program Files\VisionMaster4.4.0\Applications\PublicFile\x64\iMVS-6000PlatformSDK.dll`（12.8 MB，sha256 f5129789…），
  两次 `search_strings`（`GlobalValue`、`GlobalValueExport`）均超时——该库体量对 Ghidra 全量字符串盘点过重。
- 改用直接字节扫描（ASCII + UTF-16LE）：`GlobalValueImport` / `GlobalValueExport` / `csv` / `xlsx` 命中数全为 **0**，
  仅 `GlobalVariable` 有 7 处 ASCII 命中 → 该 DLL 的字符串基本被压缩/加壳，**静态路径拿不到文件格式**。
- 结论：导入/导出格式只能靠**原厂实机导出**取证（VM 4.4 打开含全局变量的方案 → 全局变量窗口导出 → 分析文件结构）。
- 已关闭 REA 分析会话，未占用资源。

**2026-12-01 变量导入/导出：格式由原厂内核定义，源码里没有证据**：
- 取证结论（`VariableManager.cs:1566-1600`）：`ExportVar` 只把**路径**写进 `Params["GlobalValueExport"]`，
  `ImportVar` 只把路径写进 `Params["GlobalValueImport"]`，随后按 `DataSource.Outputs` 做解绑/重绑；
  解析与写盘全部在内核 `iMVS-6000PlatformSDK.dll` 里，**源码侧看不到文件格式**。
- 因此不能自行发明格式实现导入/导出（违反原厂证据先行）。可行取证路径只有两条：
  1. 原厂实机：用 VM 4.4 打开含全局变量的方案 → 全局变量窗口「导出」，拿到真实文件后分析结构；
  2. 原厂帮助文档/示例文件（`C:\Program Files\VisionMaster4.4.0` 下查说明或样例）。
- 现状：迁移窗口的导入/导出按钮仍只会写托管存储里的两个命令键（无效果），既不成功也不报错——
  接线前必须先有格式证据；否则会出现“点导出没反应”的静默失败，需要在实现时显式报“未实现”。
- 下一步：安排一次原厂实机导出取证，按文件真实结构实现托管导入/导出。

**2026-12-01 分组写回现状**：
- 变量所属分组随变量一起写回：窗口条目的 `VarGroupInfo` → 宿主 `GlobalVariable.Group`（在 `ApplyVariableEdits` 里逐条应用），
  重命名分组等于批量改这些字段，已包含在现有写回里。
- **空分组无法保存**：宿主方案模型只有 `GlobalVariable.Group` 字符串，没有独立的分组表，
  所以“新建了但没有变量的分组”没有落点。处理方式是提交后显式提示
  `空分组（…）不会保存：方案只记录变量所属的分组`，不静默丢弃。
- 结论：分组功能要真正完整，需要在方案模型里增加分组表（涉及序列化格式与 schemaVersion），属独立一批，不在本轮范围。
- 验证：`UI` Release 0 错误。

**2026-12-01 变量窗口补充可访问名；行内按钮仍未进入自动化树**：
- 给两处删除按钮补 `AutomationProperties.Name`（`删除变量 {0}` / `删除分组 {0}`，绑定条目名称），
  位置：`GlobalVariableDialog.xaml:344`（行内删除）、`:735`（分组删除）。
- 实测：补名之后 `snapshot` 仍拿不到行内按钮的 ref——窗口的表格行整体未进入 UI Automation 树
  （只有标题栏、「添加变量」「帮助」可选），因此删除/分组/导入导出仍**无法自动驱动验证**。
- 结论：可访问名本身是正确改动（辅助技术可读），但要自动化验证还得让行内控件成为自动化节点，
  或改为人工验收。删除路径代码已实现、未实测。
- 验证：全量 Release 0 错误。

**2026-12-01 变量类型列空白修复**：
- 真因：类型可选列表是**小写**的（`VariableManager.GetDisplaySupportIO` 用 `p.ToString().ToLower()` 生成 `int/float/string/...`），
  而 `ManagedVariableModule` 写回读时把类型存成了大写 `INT`，窗口的类型下拉框匹配不到 → 显示空白。
- 处置：`ManagedVariableModule.SyncToStore` 写 `chszValueType` 时统一转小写。
- 实测：添加 `var0` → 关闭 → 重开，名称 `var0`、类型 `int`、当前值 `0`、共 1 条，全部正常（截图 `Release/_validation/gv-type-1.png`）。
- 验证：全量 Release 0 错误。

**2026-12-01 变量增删写回端到端打通（实测通过）**：
- 实测链路：空白方案 → 打开「全局变量管理」（迁移版）→ 点「添加变量」→ 表格出现 `var0 / int / 0`（共 1 条）→ 关闭窗口 →
  重新打开，「全局变量管理」列表里 `var0` 仍在（截图 `Release/_validation/gv-add-4.png`、`gv-persist-1.png`）。
  即“窗口编辑 → `dialog.Items` → 草稿管线 → `CommitEdit` → 宿主方案模型”整条链通了，且无异常日志。
- 说明：上一节记录的 `加载失败 IMVS_EC_INVALID_HANDLE` 是修复端口 IO 信息托管化之前截的旧图，修复后不再出现。
- 遗留小问题：写回后重新打开，新增变量的**类型列显示为空**（值 `0` 正常、名称正常），
  说明类型字段在写回或回读时丢了一次（`GlobalVariable.Type` ↔ 窗口 `Type`/`DisplayType` 的对应还需核对）。
- 验证：全量 Release 0 错误；临时调试日志已还原。

**2026-12-01 端口 IO 信息托管化，AddVar 越过第一道原生关口**：
- 用临时探针抓到 `AddVar` 的失败链（探针已还原）：
  `VariableManager.AddVar`（`VariableManager.cs:977`）→ `AddIoByType`(3944) → `AddLeafIO`(3963) →
  `VmIOCollection.Add` → `DynamicVmIO.OnAddCollection`(277) → `UpdateDynamciIOInfo`(333) →
  `ModuleManager.SetModuOutputIOInfo`(`ModuleManager.cs:1871`) → 原生 `IMVS_SetModuOutputIOInfo`，
  句柄为零返回错误码 → `VmException: Error in the application.`
- 处置：`SetModuInputIOInfo` / `SetModuOutputIOInfo` 改为写入按模块 ID 的托管字典；
  `GetModuInputIOInfo` / `GetModuOutputIOInfo` 读同一字典，未提交过如实返回 null。
- 实测：直接调用 `AddVar` 已通过（`[GV-Probe] AddVar ok`）。
- 仍未通：在窗口里点「添加变量」仍弹 `加载失败 IMVS_EC_INVALID_HANDLE`，
  说明刷新路径还有别的原生读取（`GetModuDisplayIOInfo` 等）未托管化。
- 验证：全量 Release 0 错误。

**2026-12-01 写回改为以窗口条目为准，并暴露「添加变量」失败**：
- 写回不再依赖 `ManagedVariableModule` 的变量表（窗口的 `AddVar`/`ModifyVar` 命令通道里带指针，事后解析不可靠），
  改为直接读窗口的 `dialog.Items`（`GlobalVariableDialog.xaml.cs:496`，元素类型 `GlobalVariableItem` 带
  `Name / Type / Value / RemarkInfo / VarGroupInfo / Index / strOldName`），据此做增、删、改：
  按 `strOldName ?? Name` 定位宿主条目，命中则更新并重排索引，未命中则新增 `GlobalVariable`，宿主多余条目则移除，
  最后统一走 `DocumentEditProposal.Prepare` + `CommitEdit`，保持可撤销。
- 实测受阻：迁移窗口点「添加变量」弹出 `添加变量:Failed`（`GlobalVariableDialog.xaml.cs:670` 的 catch 分支），
  即 `varManager.AddVar` 抛了异常，被窗口自己吞掉并提示。未拿到内层异常（`LogHelper` 输出不在主日志里）。
  这直接卡住“新增变量”这条路径，也就继续卡住写回的端到端验证。
- 下一步：先查 `VariableManager.AddVar` 的失败点（`CheckVarName` / `GetIoType` / `AddIoByType` 三者之一），
  打通后再验证增删写回。
- 验证：全量 Release 0 错误。

**2026-12-01 写回端到端验证受阻（需要先支持新增变量）**：
- 想用“含全局变量的存量方案”验证有改动的写回分支，实测被方案加载拒绝：
  打开 `%LOCALAPPDATA%\SunEyeVision\Solutions\test.solution` 报
  `方案打开未接纳：Unknown Runtime field: ... (tool=BlobAnalysis; currentValues=False; ...)`，
  即旧格式方案与当前字段合同不兼容，无法作为验证载体。
- 空白方案没有变量，关闭对话框时只走“无改动直接返回”分支；而要在当前格式方案里造出变量，
  又必须先用迁移窗口的「添加变量」——那正是写回里明确拒绝的新增路径。
- 结论：**新增/删除变量是写回验证的前置**，两者要一起做（需要变量 Id 生成规则、索引维护、
  与 `GlobalVariableConfigurationEditDraft` 的增量语义对齐）。
- 未验证项保持记录：写回的“有改动”分支仍未端到端跑过。

**2026-12-01 「全局变量管理」正式接到迁移版窗口（含写回）**：
- 宿主顶栏「全局变量管理」现在直接打开迁移版 `GlobalVariableDialog`（`MainWindowViewModel.ExecuteShowGlobalVariableManager`）：
  用 `ManagedVariableModule` 承接数据，按类型名双向映射（`Integer→INT`、`Double/Float→FLOAT`、`String→STRING`、`Byte→BYTE`），
  未覆盖类型直接抛 `NotSupportedException`。
- 写回走上游编辑链而不是直改模型：`session.Editing.Host.BeginVariableEdit()` → 改草稿副本 →
  `DocumentEditProposal.Prepare(host, variables: draft, token: null)` → `session.CommitEdit(proposal)`，编辑可撤销。
- 明确的边界：变量**新增/删除**暂不支持，数量不一致时弹提示“本次编辑未保存”并放弃提交，不做半保存。
- 实测：点按钮打开的就是迁移版窗口（截图 `Release/_validation/gv-final-1.png`：标题栏、工具栏、九列表头、空状态“内容为空”全部正常），
  进程存活、无异常。
- **未验证**：写回的“有改动”分支没有端到端跑过——空白方案没有变量，关闭时只走了“无改动直接返回”的分支；
  需要一份含全局变量的方案做一次改值→关闭→重开确认持久化。
- 验证：全量 Release 0 错误。

**2026-12-01 变量写回的接口现状（接线前置）**：
- 宿主变量编辑走 Application 层草稿管线：`GlobalVariableConfigurationEditDraft`（构造函数 `internal`，`GlobalVariableConfigurationEditDraft.cs:23`）、
  `NodeConfigurationEditHost.BeginVariableEdit()`（`NodeConfigurationEditHost.cs:101`）、提交需 `Freeze`（`internal`，同文件 119 行）生成
  `DocumentEditProposal`。
- 也就是说：**UI 层目前没有公开的“提交变量编辑”入口**。UI 的自研窗口之所以能编辑，是因为它自己持有草稿并在同一管线内提交。
- 因此接线前需要一个公开接口（例：`DocumentSession` 上新增 `CommitVariableConfiguration(...)`），否则迁移窗口的编辑只能绕过撤销链直接改模型——
  那等于静默数据丢失，不做。
- 任务卡 `#161` 已登记该工作。在此之前，宿主顶栏仍指向自研窗口，不做半接。

**2026-12-01 迁移窗口内容区渲染修复（ThemeInfo）**：
- 真因：`SourceControls` 程序集缺 `[assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]`，
  WPF 从不加载它的 `themes/generic.xaml`，导致 `BaseWindow` 的隐式样式**从未生效**：
  实测 `Style=null`、`Template=null`、`WindowStyle=SingleBorderWindow`，窗口退化成系统标题栏、内容区空白。
  同一原因也解释了 `HikMessageBox` 只显示空壳、里面没文字没按钮。
- 处置：新增 `src/SourceControls/Properties/AssemblyInfo.cs` 声明主题字典位于自身；启用 `controls/themes/common.xaml`
  （`ColorCanvas` / `ColorPicker` 的 `Themes/Generic.xaml` 合并它，缺它会报 `找不到资源 controls/themes/common.xaml`）。
- 实测（探针，已还原）：迁移版全局变量窗口**完整渲染**——自定义标题栏、工具栏（添加变量 / 导入 / 导出 / 搜索 / 上移下移 / 保存变量）、
  表格列头（序号 / 名称 / 注释 / 类型 / 当前值 / 输入来源 / 目标输出 / 初始化 / 操作）、空状态“内容为空”，中文文案正常。
  截图 `Release/_validation/gv-open-3.png`。
- 验证：`SourceControls` Debug 0 错误；全量 Release 0 错误；回退探针后程序启动正常。
- 未接：宿主按钮仍打开自研窗口（探针已还原）。接线前必须先做“对话框保存 → 宿主方案模型”的写回，
  否则用户在迁移窗口里的编辑会丢失，属静默数据丢失。

**2026-12-01 摘掉模型层静态构造的原生初始化，迁移窗口构造成功**：
- `CVmObjectBase` 静态构造：删除平台句柄创建（`IMVS_CreateHandle` / `IMVS_PF_CreateHandle`）、
  全局脚本启动（`IMVS_StartGlobalScript`）、平台信息回调注册（`IMVS_RegisterOutputPlatformInfoCallBack`），
  `mhandle` 恒为 `IntPtr.Zero`；模块名索引与模块列表初始化保留。理由：本产品不随包分发原厂内核，
  这些调用会让任何 `new VmModule()` 触达原厂运行时（开发机经 PATH 加载并崩溃，干净机器抛 `DllNotFoundException`）。
- `ModuleManager.SetModuDisplayName` 改为写入 `ManagedModuleStore`（键 `ModuleDisplayName`），不再调原生。
- `ManagedVariableModule` 构造不再设置 `Name`：`VmModule.set_Name` 会刷新前后模块关系（`LoadNextAndPreModules`），
  无方案时 NRE；显示名等接入工作台时按正式路径设置。
- 实测（探针，已还原）：`new ManagedVariableModule()` → `SetVariables` → `new GlobalVariableDialog` 三步全部通过，
  进程不再崩溃，窗口弹出并渲染自定义标题栏（截图 `Release/_validation/gv-open-1.png`）。
- 仍未通：对话框**内容区全白**，工具栏/表格/空状态都看不到，原因待查（资源键缺失或可见性绑定未满足）。
- 验证：`UI` Release 0 错误；回退探针后启动正常。

**2026-12-01 原生初始化唯一入口定位：`CVmObjectBase` 静态构造**：
- 方法：临时在 `ManagedVariableModule` 构造前后打点（探针已还原），再剔除 PATH 中 4 条 VisionMaster 目录复跑，拿到完整异常链。
- 异常链（逐层可追到源码行）：
  `ManagedVariableModule..ctor` → `VmModule.set_Name`（`VmModule.cs:203`）→ `ServerSDKManager.get_serverSDKManager` →
  `ServerSDKManager..cctor`（`ServerSDKManager.cs:65`）→ `ModuleManager..ctor`（`ModuleManager.cs:128`，订阅 `CVmObjectBase` 回调）→
  `CVmObjectBase..cctor`（`CVmObjectBase.cs:467`）→ `ServerSDKAPI.IMVS_PF_CreateHandle`（`ServerSDKAPI.cs:1697`）→
  `NativeMethods.IMVS_PF_CreateHandle` → `DllImport(".\\iMVS-6000PlatformSDK.dll")` → `DllNotFoundException`。
- 同一调用在 PATH 含原厂目录时（本机 PATH 有 `Applications\PublicFile\x64` 等）会真的加载原厂内核，
  随后在原厂 `PlatformManager.dll` 里 `0xc0000409` 崩溃——即上一节的崩溃来源。
- 结论：**模型层的原生初始化只有一个总入口：`CVmObjectBase` 静态构造**（创建平台句柄 + 启动全局脚本）。
  只要它还在 `cctor` 里调用原生，任何 `new VmModule()` 都会拉入原厂内核，迁移窗口就不可能安全打开。
- 下一步（实施顺序）：把 `CVmObjectBase..cctor` 的原生句柄创建与全局脚本启动移出静态构造，托管模式下不初始化
  （`mhandle = IntPtr.Zero`），依赖句柄的调用显式失败；之后再复跑变量窗口接线与显示验证。
- 现状：探针已还原，`UI` Release 0 错误、程序启动正常。

**2026-12-01 接线实测崩溃：VM 模型构造会拉入原厂原生运行时**：
- 现象：把「全局变量管理」接到迁移版窗口（托管变量模块 + `GlobalVariableDialog`）后，点按钮进程直接退出，托管异常日志无记录。
- 证据（Windows 事件日志）：`Application Error` 错误模块 `PlatformManager.dll`，
  路径 `C:\Program Files\VisionMaster4.4.0\Applications\Server\PlatformManager.dll`，异常码 `0xc0000409`；
  WER 故障存储段 `1173335120408757034`，事件名 `BEX64`。
- 原因：本机 `PATH` 含原厂 `Applications\PublicFile\x64`、`MVDAlgorithmSDK\Runtime\Win32` 等目录；
  我方无路径 `DllImport`（`GW-PlatformSDK.dll` 51 处、`MVDMediaProcess.dll` 20 处、`ExportMVDCode.dll` 5 处等）
  会按 PATH 解析到原厂二进制。构造 `VmModule` / `VmSolution` 时触达这些依赖，加载原厂内核后因无合法句柄崩溃。
- **更正此前结论**：`iMVS-6000PlatformSDK.dll` 在本机是存在的（`Applications\PublicFile\x64\`，12.8 MB），
  只是仓库与 `Release/` 不带它。“调到就 `DllNotFoundException`”只对未安装原厂的机器成立；
  在开发机上它会真的被加载并崩溃，比抛异常更难排查。
- 处置：已回退 `MainWindowViewModel` 的接线，Release 启动恢复正常（起始页正常，进程存活）。
- 结论：在模型构造路径完全去原生之前，**任何迁移窗口都不应从宿主打开**；下一步是审计并托管化模型构造链上的原生入口，
  而不是继续接线。
- 本批保留并编译通过的产物：`SourceParameter/Apps.XmlParser.Variable/ManagedVariableModule.cs`（`IVarModule` 实现，
  变量表 → `VarCount`/`GlobalValueList`/`VarGroupInfo` 同步）、`GlobalModuleManager.GetBindGlobalVarParam` 托管化（无绑定返回空）。

**2026-12-01 变量窗口数据链缺口取证（下一片实施依据）**：
- `GlobalVariableDialog.GetDataAsync`（`GlobalVariableDialog.xaml.cs:956-1014`）按序依赖：
  `IsLoading`（`VmSolution.Instance` 托管字段）→ `varManager.SetReportState` → `(DataSource as IVarModule).VarValueReportEnable` →
  `GetAllVar`（读 `Params["VarCount"]` / `["GlobalValueList"]`，已走托管存储）→
  `GetGlobalBindingRelation` → `mGlobalModuleManager.GetBindGlobalVarParam(id)`（仍为原生）→
  `GetVarGroupMsg`（`Params["VarGroupInfo"]`）→ `GetData` → `(DecorateSource as IVarModule).VarValueReportEvent`。
- **关键缺口**：本仓没有任何类型实现 `IVarModule`——`VmModule`（`VmModule.cs:35`）的接口列表是
  `IVmModule, IVmFrameBase, IParent, IDisposable, IVmExternPath, IUserData, IVMRun, IParamsConfig,
  IUserStringData, IUserBytesData, ICatchCoreInfo, IParamsOperator`，不含 `IVarModule`；全仓 `grep "class .*IVarModule"` 为空。
  原件由原厂插件 `GlobalVariableModuleCs.dll`（`ToolControl.xaml.cs:629` 以 `Assembly.LoadFile` 加载、ID 13000）提供该实现。
- 后果：`DecorateSource as IVarModule` 恒为 null，`SetReportState` 直接 NullReferenceException，变量表读不出来。
- 变量写入路径已确认是命令通道：`AddVar` / `ModifyVar`（`enumAction=VAR_VALUE`）/ `DeleteVar` / `AddGroup` / `DeleteGroup` /
  `ReNameGroup` 以 `IMVS_*` 结构体字节写入 `Params[...]`，由内核解析后更新 `VarCount` / `GlobalValueList`；
  托管侧需在存储层复现这套命令解析（13 个通道键见 `VariableManager.cs` 的 `Params)["..."]` 统计）。
- 下一步：① 新增变量模块类型（`VmModule` + `IVarModule`，ID 13000）；② `GetBindGlobalVarParam` 走托管（无绑定返回空）；
  ③ 存储层实现变量命令解析；④ 宿主 `GlobalVariable` 列表 → `IMVS_VARIABLE[]` 种子写入 13000 模块。

**2026-12-01 托管内核第一片：模块参数存储**：
- 新增 `src/SourceCommon/PlatformSDKCS/Managed/ManagedModuleStore.cs`：按「模块 ID + 参数名」保存字符串与二进制参数，
  作为 `IMVS_GetParamValue`/`IMVS_SetParamValue`/`IMVS_GetBinaryData`/`IMVS_SetBinaryData` 的托管替代。
- `ModuleManager` 的 `SetParamValue`、`GetParamValue(uint,string,int,ref string,bool)`、`GetBinaryData(ref byte[])`、
  `GetBinaryData(out IntPtr)`、`SetBinaryData(IntPtr)` 改为读写该存储，不再 `DllImport` 原厂内核；
  参数缺失时按原错误码返回（`-536870911` / `-536870894`），`bThrowException` 语义保持。
- 验证：`SourceCommon` Debug 0 错误；全量 Release 0 错误；Release 程序启动正常。
- 未验证：尚未在运行期让迁移窗口真正取数（探针用例未写）；`ModuleParam` 未被 `%` 动态参数分支覆盖的部分仍走原生方法。

**2026-12-01 控件主题层启用，迁移窗口外壳跑通**：
- 启用 `src/SourceControls/controls/**/themes/generic.xaml` 共 14 个控件主题字典，以及 `controls/themes/generic/{brushes,buttons,glyphs}.xaml`；
  `themes/generic.xaml` 恢复合并 `Controls/Themes/Generic.xaml`。Aero/Luna/Classic/Royale 等 30 个主题变体仍保持 `.pending`（原厂主题克隆，不需要）。
- 反编译产物问题与处理（对应编译错误号）：
  - MC3037/MC3050/MC4003/MC4106：`Setter.Property`/`Trigger.Property`/`TemplateBinding` 里带类型前缀
    （`Property="primitives:UpDownBase.Value"`、`{TemplateBinding chrome:ButtonChrome.CornerRadius}`）→ 去前缀用裸属性名；
    `Property="InputBase.WatermarkTemplate"` 需要类型限定 → 根元素声明 `xmlns:primitives=...;assembly=SunEyeVision.SourceControls` 后用 `primitives:` 前缀。
  - MC3074：`NewItemTypesComboBoxConverter` 的 xmlns 指向不存在的 `SourceCommon.VMUtility.Converters` → 实为 `SourceCommon.Controls.Converters`。
  - `HikMessageBox.xaml` 的 `xmlns:Lang` 缺 `assembly=SunEyeVision.SourceCommon`，导致 `LocalizationResourceDictionary` 类型解析失败（XamlParseException）。
- 图片：补 11 张 SourceControls 缺失图（`msg_close_*`、`ic_log_fold_*`、`edit_*`、`combo_ic_关联_*`、`ic_loading`、`arrow_down`），
  并把 `/Apps.Style;`、`/Apps.PcUI;`、`/HikVisionControl;` 的程序集引用改指本方 `SunEyeVision.SourceControls`。
- 实测：迁移版 `GlobalVariableDialog` 已能构造（栈到 `GlobalVariableDialog.xaml.cs:570` 的“加载失败”分支），
  `BaseWindow` 自定义标题栏（图标/最小化/最大化/关闭）正常渲染，截图 `Release/_validation/gv-probe-2.png`。
- 未通之处：① `DecorateSource == null` 时只弹 `HikMessageBox`，对话框内容为空（需托管数据源）；
  ② 语言包缺失（`Lang/zh-cn.xaml` 未迁移），提示框文字为空；③ `PcUI` 的 `Styles/PcUIStyle.xaml`、`HorizontalScrollViewer.xaml` 引用仍指原厂程序集（未在窗口路径上，待后续）。
- 验证：`SourceControls` Debug 0 错误；全量 Release 0 错误。

**2026-12-01 迁移窗口资源层打通（SharedStyles / VM.Controls / 图片）**：
- 做法：把「全局变量管理」临时指向迁移版 `GlobalVariableDialog` 实机打开（探针已还原），逐层暴露并修掉资源层断裂。
- ① 程序集引用残留：36 个 XAML 共 168 处 `/SharedStyles;component/...` 指向原厂 `SharedStyles.dll`（我方无此程序集）→
  统一改为 `/SunEyeVision.Plugin.Wpf;component/Themes/Native/Composition/SharedStyles/...`。
- ② 目录未启用：`Themes/Native/Composition/SharedStyles` 下 14 个 `.xaml.pending` 实为可直接编译，仅
  `treeviewstyle.xaml` 的 `LeftMarginMultiplierConverter` 命名空间指错（`Native.Display.ViewUtility.Convert` →
  实际在 `Plugin.Wpf.Converters.Tree`）。启用后 `Plugin.Wpf` 0 错误，重复的 `.pending` 副本已删。
- ③ 图片资源：XAML 引用 `SharedStyles/Resources/`，图片实际在 `Themes/Assets/Native/Composition/SharedStyles/resources/`
  （136 处路径少 `Assets`）；另 40 张因文件名含空格/全角冒号在证据抽取时被改成 `-`
  （如 `btn_新建模板 _disable.png` ← `btn_新建模板-_disable.png`），已按被引用名从
  `docs/07-工具逆向/decompiled/AppsStyle/resources` 补回；`ParameterPresentation` 的 6 张箭头图从
  `decompiled/WpfControls/resources` 补回。全仓 XAML 图片引用 588 条，现 0 缺失。
- ④ 窗口外壳：`src/SourceControls/**` 28 处 `/VM.Controls;component/...` 指向原厂 `VM.Controls.dll` →
  改为 `/SunEyeVision.SourceControls;component/...`（12 个样式字典均已在位）；补 5 张窗口按钮图到
  `src/SourceControls/resources/`，并在 csproj 增 `<Resource Include="resources/**/*.*" />`。
- 实测错误序列（逐步清除）：`SharedStyles` 程序集缺失 → `btn_新建模板 _disable.png` 缺失 →
  `ParameterPresentation/.../ic_arrow_back_click.png` 缺失 → `VM.Controls` 程序集缺失。
- 当前卡点：`src/SourceControls/themes/generic.xaml` 合并的 `Controls/Themes/Generic.xaml` 及其 9 个依赖字典
  （`Generic/Brushes`、`Generic/Buttons`、`Chromes`、`PropertyGrid`、`ColorPicker`、`ColorCanvas`、`CollectionControl`、
  `ButtonSpinner`、`WatermarkTextBox` 的 `Themes/Generic.xaml`）**全部是 `.pending`**，未启用前 `BaseWindow` 系窗口仍打不开。
- 验证：`Plugin.Wpf` Debug 0 错误；全量 Release 0 错误。
- 未验证：迁移版窗口尚未实际显示；`GlobalVariableDialog` 的数据链（`VmModule.Params` → 原生 `GetParamValue`）仍未接。

**2026-12-01 宿主接线阻塞取证（迁移控件为何进不了外壳）**：
- 事实：宿主侧对平台内核零调用——`src/UI`、`src/Application` 中 `ServerSDKAPI.` / `ServerSDKManager.serverSDKManager.` / `CVmObjectBase.` 命中 **0 处 / 0 文件**；
  迁入的 VM 侧命中 `src/SourceModel` 362 处 / 14 文件、`src/SourceParameter` 66 处 / 29 文件、`src/Plugin.Wpf` 111 处 / 25 文件、`src/SourceCommon` 568 处 / 12 文件。
- 根因证据链：`SourceModel/Model/VmSolution.cs:2196` `Load` → `Import`（同文件 2931 行）→
  `ServerSDKManager.mSolutionManager.SyncLoadSolution`（`SourceCommon/PlatformSDKCS/SolutionManager.cs:272`）→
  `ServerSDKAPI.IMVS_LoadSolution`（同文件 307 行）→ `SourceCommon/PlatformSDKCS/NativeMethods.cs:9`
  `[DllImport(".\\iMVS-6000PlatformSDK.dll")]`。该 DLL 在仓库与 `Release/` 产物中均不存在（全仓 find 为空），属原厂闭源内核，不可随产品发布。
- 结论：迁入的 `MainViewControl`（`Solution` 依赖属性类型为 `IVmSolution`）与 `GlobalVariableDialog`
  （`DecorateSource` 必须是 `VmModule`，`Loaded` 里 `DecorateSource == null` 直接弹“加载失败”）在无内核时拿不到方案数据，
  一旦触达方案/模块操作即 `DllNotFoundException`。因此“把宿主顶栏按钮改成打开迁移窗口”不是接线，而是要补上原由内核提供的那层能力。
- 依赖面量化（`WorkspaceControls` 内，按文件计 `ServerSDKAPI.` / `ServerSDKManager.` / `CVmObjectBase.` / `VmSolution.Instance`）：
  `ToolControl`25、`GlobalCommunication`17、`VmModuleBaseDecorator`13、`ModuleDisplayDecorator`12、`ComprehensiveConfigControlBase`9、
  `ParamsConfigControlBase`8、`ImageListPanelBase`8、`GlobalVariableDialog`8、`ParamsConfigWithRenderControlBase`6、`LightSourceDevice`6、
  `GlobalCameraManager`6、`ComTriggerItem`6、`ParamsConfigWithResultViewControl`5、`CommunicationEncryService`5、`GlobalTriggerConfigContent`5，其余 1–4。
- 可行路线（待用户决策）：
  - **A 宿主模型 + 托管接缝**：宿主模型仍是唯一真源，为迁移控件补一层满足 `VmModule` / `IVmSolution` 形状的托管门面；
    原先由内核维护的数据（如 `VariableManager.GetAllVar` 读的 `Params["VarCount"]` / `Params["GlobalValueList"]`）由本方模型生成。
    首个可视切片建议全局变量窗口：对话框自身原生调用仅 8 处，且变量读取路径 `GetAllVar`（`SourceParameter/Apps.XmlParser.Variable/VariableManager.cs:1024`）是纯托管读 `Params`。
  - **B 保留宿主自研窗口**：迁移控件只作外观/逻辑参考，宿主继续自研——与本轮“顶替自研、不留双轨”的目标相斥。
- 未验证项：`new VmModule()`（`SourceModel/Model/VmModule.cs:1664`）静态看是纯托管构造，但无内核时是否可安全存活（`InitBase` / `BindingSynchronization` 是否有隐式原生依赖）尚未做运行期探针确认。

**2026-12-01 Release 程序实机核验（agent-desktop）**：
- 启动 `Release/SunEyeVision_v1.0.0/SunEyeVision/SunEyeVision.UI.exe`（版本 2.0.0.8），主窗口正常渲染，无 XamlParseException。
  截图确认：左侧工具箱图标栏、中间流程画布网格 + 流程标签、右侧「图像 / 模块结果」页签、底部「历史结果 / 帮助」、
  状态栏（画布缩放 100%、流程未运行、模块/算法耗时占位）均正常显示。
- **重要结论（范围界定）**：应用外壳顶栏的「通信配置 / 触发 / 脚本 / 综合配置 / 运行界面」仍是宿主占位按钮
  （置灰并标注"功能尚未接入"），点开「全局变量管理」弹出的是宿主自实现的窗口（按钮同样标"尚未接入"），
  不是本轮迁移的 `GlobalVariableDialog`。即：**WorkspaceControls 这批控件已编译通过，但尚未接入宿主外壳**；
  画布 / 配置窗口 / 脚本窗口的可视核验要等宿主接线后才能做，这属于集成工作，不属于控件迁移。
- 观察项：启动日志 `[StartupTrace] +139364ms MainWindow.Activated`，启动耗时约 139 秒，需与改动前基线对比确认是否为本批引入。

**2026-11-30 参数页样式字典转正（#156 收口）**：
- 提交 `44aecfb1f`：Apps.XmlUI 的 `paramusercontroldatatemplate`（286 KB）编译通过，
  落在 `src/Plugin.Wpf/Themes/Native/Composition/ParameterPresentation/styles/`；
  `GlobalScript/MainWindow.xaml` 恢复对它的合并（改指本方 pack 路径），
  脚本窗口 ExternContent 内参数面板重新获得原件样式继承。
- 反编译产物三类问题与处理：
  ① 触发器/动作元素缺前缀却带前缀附加属性（MC3015）→ 按元素上的 `P:PropertyChangedTrigger.Binding`
     / `P:TargetedTriggerAction.TargetObject` 判定，栈式把开始+结束标签一起改前缀；Core 类型统一 `core1`；
  ② 元素级内联 `xmlns`（Behaviors）遮蔽同元素 `{Binding}`（MC3074）→ 移除内联、改具名前缀；
  ③ 前缀指向错误命名空间 → `FgConverter`→`Controls.Parameters`，`SuperImageButton`/`ParamsEventCommand`
     →`SourceCommon.PcUI.Common`（原件 `PCommon=Apps.PcUI.Common`），`DeleteTextBox`/`SubTreeView`
     →`Controls.References.Primitives`，`InteractionTextBox`→`Interaction.Controls`；
     另把 `xmlns:ei` 从 Expression 架构改到 `Microsoft.Xaml.Behaviors.Core`，`mscorlib`→`System.Runtime`。
- 验证：`Plugin.Wpf` Debug 0 错误；全量 Release `-t:Rebuild` 0 错误。
  未验证：脚本窗口实际外观需人工确认（自动化用例不覆盖）。

**2026-11-30 脚本补全四项补齐 + 资源字典名修正**：
- 提交 `0e6317538`：把原件补全的四个子功能补到 Roslyn 版上——
  ① 图标（`CompletionIcons` + 原件 25 张 png，作为 WPF Resource 嵌入，按符号类型取底图并叠加静态/可见性小图标）；
  ② 实体文档描述（优先 XML 摘要，无则退回签名）；
  ③ import 补全（`UsingCompletionData`，把 `using X;` 插到文件头再替换标识符）；
  ④ override 生成（`OverrideCompletionData`，列出可重写成员并插入带 base 调用的存根）。
- 提交 `47e077624`：`MainWindow.xaml` 合并的 `ResourceDictionary.xaml` 在迁入时被改名成 `resources.xaml`，
  Windows 文件名不同即找不到，脚本窗口一打开就会 XamlParseException → 改回原文件名。
- 已知待办 `#156`：原件还合并 `/Apps.XmlUI;component/Styles/ParamUserControlDataTemplate.xaml`，
  该字典（286 KB）尚未通过编译（触发器元素缺前缀、内联 xmlns 遮蔽 Binding），暂不合并并在原位置留注释；
  影响面是脚本窗口 ExternContent 内参数面板的样式继承，窗口自身样式不受影响。
- 验证：`Plugin.Wpf` Debug 0 错误；全量 Release `-t:Rebuild` 0 错误；
  补全/图标/参数提示的界面效果未做自动化验证，需人工确认。

**2026-11-30 画布整块落地：WorkspaceControls 112 个 pending 全部转正**：
- 提交 `472c36eaa`：WorkspaceControls 下 112 个文件转正，只剩 `RealTimeAcqControl`（依赖海康 MvCamCtrl SDK）。
  随本批落地的不只是画布，还包括装饰器族 11 类型、结果视图组、工具箱、参数配置窗口、GlobalUI 全局变量/相机/光源/通信/触发、TimeDialog、ExternAdorner 6 个。
- 两道前置门禁本批前已解除：`GlobalCommunication` 的 `<gw:MainArea/>`（GateWay 族 `b79757e08`）、
  `ToolControl` 的脚本窗口（GlobalScriptUI `7f084a7ee`）。
- 关键修复（都是实测踩出来的，已逐条写进提交正文）：
  - 跨程序集自定义控件一律 `x:Name`；同程序集控件用 `Name=` 会 MC6023，也统一改 `x:Name`
  - `MicroPoint` 恢复原件 `IMicroPoint` 实现（`Apps.Data.ShapeDefine.MicroPoint : Shape, IMicroPoint`，
    本方迁移时漏了接口，导致 `MicroPoints.Add` 编不过）
  - `PathFinder` 补原件三参 `GetConnectionLine(DiagramItem, Point, int)`
  - `EndEventArgs` 统一用 `SourceContracts`（`VmSolution` 事件用的就是它，Extern 那份不匹配）
  - `DialogResult` 比较全限定（窗口自身的 `bool? DialogResult` 属性会遮蔽类型名）
  - XAML 前缀按类型真实命名空间逐个校准，未使用的 Aero 主题 xmlns 移除
  - 补两个漏迁类型：`VMDataVisibleConverter`、`ZoomInButton`/`ZoomOutButton`
- 验证：`Plugin.Wpf` Debug `-t:Rebuild` 0 错误；全量 Release `-t:Rebuild` 0 错误；
  `Scope=Framework` 定向用例 206 项 **176 通过 / 30 失败**，与 #147 记录的基线完全一致（零新增失败）；
  30 项既有失败属 #148。
- 剩余：`RealTimeAcqControl`（相机 SDK）；脚本补全的 override/import/图标/文档四项待补齐（#155，用户要求功能不减）。

**2026-11-30 脚本窗口：GlobalScriptUI 迁入，补全语义改 Roslyn（用户批准的平台接缝）**：
- 提交 `7f084a7ee`。原件与目标环境的差异只有两处：语义库（NRefactory→Roslyn）与编辑器版本（AvalonEdit 5.0.3→6.3.1）。
- 证据：原厂 `VM.CodeCompletion.dll` 与 `ICSharpCode.NRefactory.dll` 的 TargetFramework 都是 `.NETFramework,Version=v4.6.1`；
  原厂整套（VisionMaster.exe/Apps.UIHelper/Apps.XmlUI/AvalonEdit）同为 .NET Framework，所以原厂不存在版本错配，
  是我们迁到 .NET 9 后无法引用 net461 程序集。
- 体积：NRefactory 四件套约 3.2 MB；Roslyn 最小对（CodeAnalysis + CodeAnalysis.CSharp）约 9.1 MB，
  但产品已随 `CommonControl` 携带 Roslyn（Features/Workspaces 也在），因此对该功能而言增量接近 0；
  Plugin.Wpf 只加了 `Microsoft.CodeAnalysis.CSharp`，未引入 Workspaces/Features。
- 高亮不需要重写：原件用 AvalonEdit 的 xshd + `HighlightingManager`，与 NRefactory 无关，原样保留。
- 结构照搬：窗口、工具栏、上下文菜单、脚本运行链、引用管理、文件打开保存都是原件；
  `CSharpCompletion`/`CodeTextEditor`/`CodeCompletionResult`/`CSharpOverloadProvider`/`CSharpInsightItem` 同名同接口，
  内部改用 Roslyn 语义模型。
- 平台接缝：AvalonEdit 6 的 `HighlightingLoader` 签名与 XAML `TextEditor.*` 附加属性（3 处）；
  GB2312 需注册 `CodePagesEncodingProvider`（1 处）；`Apps.Json` 的 `JsonConvert` 用同名薄封装转 `System.Text.Json`。
- 未完成：补全的 override 生成、import 补全、补全项图标、实体文档描述（#155）。

**2026-11-30 画布整块最后一环：ToolControl → GlobalScriptUI → NRefactory 平台阻塞**：
- GateWay 族已全部落地（`b79757e08` 起）：CommonLib / Server / BaseXml / Interface / Data / Util 子集 /
  Localization / GateWay.Xml / FrameworkData / FrameworkMain，`Plugin.Wpf` Debug 与全量 Release `-t:Rebuild` 均 0 错误。
- 本轮把画布整块（含 GlobalUI、ToolControl、ProcedureConfigControl、装饰器、结果视图）转正后逐层收敛，
  `MC3074 MainArea` 已消失，剩余错误全部由 `ToolControl` 的脚本窗口依赖引起：
  `ToolControl` → `using GlobalScriptUI` + `MainWindow` → `GlobalScriptUI/ShellCodeEditor : CodeTextEditor`
  → `VM.CodeCompletion`（17 文件 2070 行）→ **`ICSharpCode.NRefactory.CSharp.*`**。
- 结论（已核实，不是推断）：`VM.CodeCompletion` 的补全/解析全部建立在 NRefactory 之上，该库是 .NET Framework
  时代的产物，.NET 9 无可用版本；`VM.CodeCompletion.dll` 里 `CodeTextEditor` 的成员（CompletionWindow/
  ICompletionData/解析上下文）都与 NRefactory 强耦合。本仓 `src/CommonControl` 已有一套 Roslyn 补全实现，
  但那是我们自己的东西，不是原件。
- 因此画布整块目前**只差这一个语义决策**：脚本编辑窗口的补全要么改用 Roslyn（行为改写，需破例），
  要么暂时不迁（ToolControl 无法落地，画布块继续 pending）。已回退本轮全部转正，树仍 112 pending、全绿。
- 另记：GlobalScriptUI 还用到 `Apps.Json`（Newtonsoft 包装的 `JsonConvert`）。rule-010 明确要求
  System.Text.Json，若后续迁该窗口，需按宿主接缝改写为 `JsonSerializer`（`JsonInfo` 是字段型 DTO，
  需 `IncludeFields = true`），这一处已实测可行。
- 验证：`SunEyeVision.slnx` Release `-t:Rebuild` 0 错误；`VM.CodeCompletion` 反编译件已入库备查。

**2026-11-30 GateWay 通信族迁移（用户决定整块迁、带原生库）**：
- 决策：用户选择「整块迁 + 随产品分发原厂原生库」。证据：`GatewaySdkDefine.cs:656-680` 的模块清单是 TcpClient/TcpServer/Udp/Serial/Modbus/三菱/基恩士/欧姆龙/汇川/松下/EIP，
  即「全局通信」按设备类型决定客户端或服务端角色；`GateWayServer/NativeMethods.cs:12-27` 用 `DllImport` 调
  `GW-PlatformSDK.dll`(506KB) 与 `GatewayProxy.dll`，二者是协议栈本体，行为与原厂一致就必须带上。
- 已落地（提交 `428143415`、`3b0e1f4f6`）：
  1) `GateWayCommonLib`（7 文件 1409 行）→ `src/SourceCommon/GateWay/CommonLib`
  2) `GateWayServer`（9 文件 2918 行）→ `src/SourceCommon/GateWay/Server`；**关键**：`MarshalAs(MarshalType="GateWayServer.UTF8Marshaler")` 是字符串引用，命名空间中性化后必须同步改写 12 处，否则运行时封送失败
  3) `GateWay.Base.Xml`(17) / `GatwWay.Interface`(32) / `GateWay.Data`(54) / `GateWay.Util` 用到的子集（Security/Reflection/Compress/StringUtil/ActivatorWrap/ByteUtil/StringParser/MemoryHelper/ExternalCallHelper/NativeMethods）→ `src/SourceCommon/GateWay/*`
  4) `GateWay.Localization` 的 `LangResource`/`RenderingEventManager`/`LangCvt`/`LanguageDefine`/`ResourceBinding` → `SunEyeVision.SourceCommon.GateWay.Localization`（与本方 Plugin.Wpf 的 LangResource 实现不同，单列命名空间不覆盖）
  5) `GateWay.Xml` 整块（113 类 + 44 XAML）→ `src/Plugin.Wpf/Controls/Native/Input/GateWay/Xml`（原件把数据类与 WPF 控件放同一程序集，`AddressDataSet` 直接引用 `AddressGridControl`，故整体放 UI 层，不额外分层）
- 归一要点（实测）：XAML 的 `System.Windows.Interactivity`→`Microsoft.Xaml.Behaviors`、`Microsoft.Expression.Interactivity.Core`→`Microsoft.Xaml.Behaviors.Core`、`HikVision.Utility.Convert`→本方转换器命名空间；反编译 `.xaml.cs` 的 `_CreateDelegate` 剥除 6 处；`SubTreeView.xaml` 的 `EventSetter` 移到 `Style.Triggers` 之前（WPF 属性元素顺序规则）；`Plugin.Wpf` 加 `System.IO.Ports 9.0.0`。
- 未完成（下一步）：`GateWayFrameworkMain` 依赖 **`GateWayFrameworkData`（57 文件，同 `GateWayFramework` 命名空间）**、`HikVision.Controls.TreeViewScrollToBottomBehavior`（GateWay.Control）、`Microsoft.Windows.Themes.Aero` 主题引用、89 个 png 资源与 3 个 DataTemplate 字典；资源 URI 形如 `/GateWayFrameworkMain;component/Resources/x.png` 需改指本方程序集。
- 验证：`Plugin.Wpf` Debug、`SunEyeVision.slnx` Release `-t:Rebuild` 均 0 错误；WorkspaceControls 仍 112 pending（画布块待 #141 完成后按 #61 清单转正）。
- 原生库部署（x64）尚未加入输出目录，待 FrameworkMain 落地后一并接。

**2026-11-30 画布整块阻塞查明：唯一门禁是 GateWay 通信族（含原厂原生 SDK）**：
- 本轮按 #61 四项清单把结果视图 + 装饰器族 + 画布 N1 + 参数配置窗口共 51 文件整块转正，逐层收敛后**只剩一组 C# 与一个 XAML 错误**，其余全部可编译：`x:Name` 归一（`imageView`/`imageViewIn`/`m_HikHistogram`）、`Apps.Data.`→`SourceCommon.Data.`、`OpenFileDialog` 二义（`DirectoryBrowser` 版与参数层同名类，需全限定）、`ParamSubscribeWindow`/`MessageIcons` 别名等，均已在临时树中验证修好。
- 硬门禁：`GlobalCommunication.xaml:155` 的 `<gw:MainArea/>`（`MC3074`，`GateWayFrameworkMain` 未迁）。依赖链为
  `ModuleResultView ← DecoratorBase ← VmModuleDecorator ← ParamsTabControlBase ← TabWinBase ← ProcedureConfigControl ← ToolControl ← GlobalCommunication ← MainArea`，
  即画布、装饰器、结果视图、参数配置窗口在原厂里是**同一个强连通块**，无法只落其中一部分（试过单独保留结果视图，立刻回落到 `ModuleDisplayDecorator`/`ROISelecterHolder`）。
- 实测依赖面（不是推断）：`GateWayFrameworkMain`（23 cs + 89 png，1588 行）只用到
  `GateWayServer.GatewaySdkManager`（1871 行/9 文件共 2918 行）、`GateWayCommonLib.ApplicationWidth`、`GateWay.Localization.AppLocalizationService`（本方已有）、`HikVision.Controls.BaseWindow/MessageIcons/MessageButtons`（本方已有）、`GateWay.XmlParser.ParamTab`（`GateWay.Xml` 114 文件，仅该命名空间）。
  因此**不需要** `GateWay.Control`（273 文件）与 `GateWay.Localization`（9 文件），已删掉这两份反编译件。
- 阻塞性质变化：`GateWayServer/NativeMethods.cs:12-27` 用 `DllImport` 调 `GW-PlatformSDK.dll`、`GatewayProxy.dll`（原厂原生通信 SDK）。迁 `GatewaySdkManager` 等于把海康原生通信库随产品分发，属发布/许可范围决策，需用户定夺后才实施。
- 本轮已提交的独立成果：`ParamSubscribeWindow` 构造对齐原件 `(Window, IntPtr)`（原厂 `Apps.XmlUI/ParamSubscribeWindow.xaml.cs:61-115`：owner 与 HWND 二选一挂接），`ReferenceWindowOwner` 同步调用；GateWay 族反编译证据入库（`GateWayServer`/`GateWayCommonLib`/`GateWay.Xml`/`GateWayFrameworkData`）。
- 验证：`Plugin.Wpf` Debug、`SunEyeVision.slnx` Release `-t:Rebuild` 均 0 错误；树中 WorkspaceControls 仍 112 个 pending，与提交前一致。

**2026-11-30 结果视图件补齐：HikHistogram 迁入 + Path 语义补全**：
- 提交 `cc500b1c0`：迁入原厂 `HikHistogram` / `HikHistogramSingle`（`HikPcUI.Controls`，393 行）到 `Plugin.Wpf/.../Interaction.Controls`，并剥离反编译 `.xaml.cs` 里的 `IComponentConnector` 生成管道（`_CreateDelegate`），否则与 xaml 重新生成的成员冲突（CS0111）。这两个控件是 `ModuleResultView` 的 `m_HikHistogram` 依赖，此前全仓不存在。
- 提交 `b1e52950d`：本方 `ShapeDefine.Path` 只是 5 行空壳，原件（`Apps.Data.Full/Apps.Data.ShapeDefine/Path.cs`）实现 `IPoint` 并有 `GetArrowPath(List<object>)`，结果视图画箭头要用 → 按原件补齐，逻辑未改。
- 整块复验（本轮再推一次后回退）剩余阻塞收敛为三处：
  ① `ModuleResultView.xaml.cs` 内 `Apps.Data.` 全限定（PropertyManager 5 处、ShapeDefine 2 处）→ 换 `SunEyeVision.SourceCommon.Data.`；
  ② `PathFinder` 补原件三参 `GetConnectionLine(DiagramItem, Point, int)`（方案：抽 `BuildConnectionLine` 内核，4 参给 UI、3 参给原件，须与 DiagramItem 同批）；
  ③ `ParamSubscribeWindow` 不是"缺 using"而是自研与原件分叉：本方是 `(Window)` 单参构造（155 行），原件是 `(Window, IntPtr)` 且派生 `VM.Controls.BaseWindow`、用 `CVmObjectBase.GetIsSDKMode()` 作挂接判据（163 行）；替换时须同步 `ReferenceWindowOwner`（现用单参构造）。
  另有 `ParamsConfigControlBase` 需补 `ActivatorWrap`(SourceCommon.UtilSpace) 与 `CurrentPathHelper`(SourceCommon.VMUtility.SingleInstance) 两个 using。
  已逐条写进 #61，下次照做即可。
- 验证：`SourceCommon`/`Plugin.Wpf` Debug、`SunEyeVision.slnx` Release `-t:Rebuild` 均 0 错误；树干净。

**2026-11-30 参数层反向依赖解除：ROI 参数类归位 SourceControls**：
- #149 第一步完成（提交 `ba7eb2ea5`）：`HikPcUI.ImageView` 下 20 个 ROI 参数类 + `PolygonPoint` + `CustomROITypeUIEnum` 从 `Plugin.Wpf` 归位 `src/SourceControls/HikPcUI.ImageView`（命名空间 `SourceCommon.Controls.HikPcUI.ImageView`）。这 20 类只依赖 System/SourceContracts/SourceCommon.Xml，本就属数据层；Plugin.Wpf 内消费文件补 using，7 个 XAML 的 `local:CustomROITypeUIEnum` 改指 SourceControls 程序集。
- 连带解锁 #145 最后一个可迁文件 `ROISelecter_Mul`（参数层构建 0 错误）。
- 新发现（记为统一归一动作）：反编译 `.xaml.cs` 自带 `IComponentConnector` 生成管道（`InitializeComponent`/`Connect`/`_CreateDelegate`/`_contentLoaded` 与字段声明），与 xaml 重新生成的部分冲突（CS0111）。以后所有 `.xaml + .xaml.cs` 成对转正前必须先剥离生成管道——`HikHistogram`/`HikHistogramSingle` 就卡在这一步。
- 验证：`SourceControls`/`SourceParameter`/`Plugin.Wpf` Debug、`SunEyeVision.slnx` Release `-t:Rebuild` 均 0 错误。

**2026-11-30 结果视图命名域问题定位：`Name=` 不生成字段，改 `x:Name` 解决**：
- 现象：`ModuleResultView.xaml.cs` 引用 `imageView`、`m_HikHistogram`，但同文件的 `.g.cs` 里没有这两个字段（同一文件里 `viewbox`、`imageRec` 等标准控件字段都正常）。
- 根因（实测确认）：反编译 XAML 用 `Name="..."` 给**跨程序集自定义控件**（`np3:ImageViewBox`、`controls:HikHistogram`）命名时，XAML 编译器不生成代码隐藏字段；改成 `x:Name="..."` 后 `ModuleResultView.g.cs` 立刻生成这两个字段，CS0103 全部消失。
- 适用面：这条归一适用于所有从反编译 XAML 转正的文件；后续转正时遇到「代码隐藏找不到同名成员」先查这一段。
- 剩余阻塞已换成 #149：`ModuleResultView` 用的 `HikHistogram` 依赖 `RectangleRoi`/`SquareArea`/`IArea`/`MultiLangItem`，都在 `HikPcUI.ImageView` 族（101 文件，仍在 `Plugin.Wpf`）；`ROIConfigControl` 缺 `ZoomIn/OutButton`（同一族），`ROISelecter_Mul` 缺 ROI 参数实现（同一族）。三者同一根因，族归位后一并解开。
- 本轮整块转正仍回退，树保持 112 pending、全绿。

**2026-11-30 参数页块：Apps.XmlUI 16 个控件转正，画布/装饰器仍卡结果视图**：
- #144 完成（提交 `c8f42b04a`）：`ParameterPresentation` 下 16 个 pending 控件连同配对 XAML 转正，补齐 `Apps.XmlParser.UIData` 的 `ModuleParam`/`Procedure`/`VmModuleTreeNode`、`Apps.XmlUI.ExportMVDCode`、`NotifyPropertyChangedBase.SetProperty<T>`（本方此前只迁了 `OnPropertyChanged`，与 `Apps.Data.Full/Apps.Data/NotifyPropertyChangedBase.cs:16-23` 不一致）。
- 契约归一（实测二义/错位）：`BaseWindow` 改指原件 `SourceCommon.Controls`（不再用自写 `Plugin.Wpf.Controls.Foundation`）；XAML 陈旧 xmlns（`Apps.PcUI.Common`/`Apps.Localization`/`DataAdapters`/`ImageViewport`/`PresentationControls.Interface`）按映射改写；`SubTreeView` 前缀改指 `Controls.References.Primitives`；`ExportAlgorithmWindow` 里 `NativeMessageBox→HikMessageBox`、`MessageIcons/MessageButtons/ShowMessage` 用别名、`DialogResult` 全限定（窗口自身有 `bool? DialogResult` 属性，别名会被成员查找遮蔽）。
- 未转正：`ROIConfigControl` 需要 `ZoomInButton/ZoomOutButton`（原件 `HikPcUI.Controls`），二者依赖 `HikImageView`，该图片控件族仍在 `Plugin.Wpf` → 参数层不能反依 UI 层。
- 整块（结果视图+装饰器+画布 N1，45 文件）再试转正后，剩余阻塞收敛到 `ModuleResultView`：代码隐藏引用 `imageView`/`m_HikHistogram`/`ActivatorWrap`，但 342 行的原件 XAML 编译后 `g.cs` 未生成这些字段（namescope 问题）；另有 `PathFinder` 三参重载与几处 using。已回退，树保持 112 pending 全绿。已把清单写入 #61。
- 验证：`SourceControls`/`SourceParameter`/`Plugin.Wpf` Debug、`SunEyeVision.slnx` Release `-t:Rebuild` 均 0 错误；未跑自动化测试。

**2026-11-30 框架层：ParamTab 根块整迁 203 类；下一阻塞点为 Apps.XmlUI**：
- #145 主体完成（提交 `1ca4bfb42`）：以反编译 `Apps.XmlParser.Project/Apps.XmlParser.ParamTab` 为源，整块迁入 203 个类，`SourceParameter` 现 309 文件；命名空间 `Apps.XmlParser.ParamTab → SunEyeVision.SourceParameter.ParamTab`，using 按既有映射表机械改写，正文逻辑一字未改；少量类型按原件归属落位（`CurrentUIHelper`→`SourceCommon.Controls.HikPcUI.Commom`、`IOwner/IFixSize/IDelete/IContainerRun`→`SourceCommon.Interface`、`RoiUIType` 从 Plugin.Wpf 归位 `SourceCommon.Controls.HikPcUI.ImageView`）。
- 未迁 4 个并已记入 #145：`ROISelecter_Mul`（依赖仍在 Plugin.Wpf 的 ROI 参数实现）、`Integer_CircleFind`/`IntegerBettween_CircleFind`（`CloneAsBase` 无源）、`EnumeraionComDevice`（GateWayServer，#141）。
- 再次整块试转正结果视图/参数页窗口/装饰器/画布 N1（45 个文件）后，唯一剩余阻塞变成 **#144**：`VmModuleSetDecorator.cs:205` → `ExportAlgorithmWindow` → `ParamTabUI` + `EaVmModuleTreeNode`（全仓不存在）。已回退，树保持 112 pending、全绿。
- 顺序更新：#144 → #114 装饰器族 → #105 画布 N1 → #140 其余 → #148。
- 验证：`SourceParameter`/`Plugin.Wpf` Debug、`SunEyeVision.slnx` Release `-t:Rebuild` 均 0 错误；未跑自动化测试（本批为新增类型与命名空间归位）。

**2026-11-30 框架层：结果视图/参数页块实测，确认整条链的根在参数页解析块（#145）**：
- 实测过程（每步都构建，最后全部回退，树仍 112 pending、全绿）：
  `RenderControlBase`+`ModuleResultView`+`LocalImageListView`+两个 ResultSelector+`ImageListPanel / ImageListPanelBase`+`TabWinBase`+`ParamsConfigControlBase`+`ParamsTabControlBase`+`ProcedureConfigControl`+`DiagramArea`+`ToolBox`+装饰器族 11 类型，**全部可以转正**，编译期只剩 `Apps.XmlParser.ParamTab` 内的类型。
- 实测依赖链（不是推断）：`ModuleResultView`/`RenderControlBase` → `DisplayImageListDecorator`/`ModuleDisplayDecorator` → `DecoratorBase` → `VmModuleDecorator` → `ParamsTabControlBase`（+`TabWinBase`+`ParamsConfigControlBase`+`ProcedureConfigControl` → `ToolBox`/`DiagramArea`）；`ModuleDisplayDecorator` → `AddList_EdgeInspGroup` → `AddList_MultiSubModel`/`SubData_EdgeInspGroup`/`SubModuleInfo`/`SubParamRoot` → `SubModuleInfoItem`/`SubModuleInfoItemEx` → `AddList_ImageStitch` …
- 结论：`Apps.XmlParser.ParamTab`（#145）是整条 UI 迁移链的根节点，必须先整块迁移；零散按调用方补只会反复回退（本轮已两次验证）。
- 已把映射模板与入口链写进 #145，把顺序写进 #105。
- 验证：`SourceParameter`、`Plugin.Wpf`、`SunEyeVision.slnx` Release `-t:Rebuild` 均 0 错误。

**2026-11-30 框架层：补 CodeManager，摸清画布块真实依赖链（N1 暂缓）**：
- 反编译 `VM.User.dll`（ilspycmd，源在 `Applications/myLibs/VM.User.dll`）→ `docs/07-工具逆向/decompiled/Managed/VM.User.Project/`，共 3 类型 341 行；按映射 `VM.User → SourceModel.Model` 迁入 `AccessUser`/`AccessUserInfo`/`CodeManager`（提交 `35ff192da`），`SourceModel.csproj` 补 `System.Management 11.0.0`。
- 探针结论：`ToolBox`/`ToolItemGrid`/`DiagramItem`/`ItemsPage`/`Connector`/`Connection`/`DiagramPage` 整簇试转正，C# 侧缺口只剩三类且全在簇外：
  ① `CanvasCommentInfo` 是自造名，原件为 `VMCommentInfo`（`CommentBox.cs:103`），4 处引用应改回；
  ② pending 未跟上归位的 using：`ToolBoxData`→`SourceCommon.Controls.Data`、`DiagramEventArgs`→`WindowUtilities.Extern`、`ColorThemesResourceDictionary`→`SourceCommon.ColorFun`（`Plugin.Wpf.Themes.Palettes` 是自写 55 行副本）、`AppLocalizationService`→`SourceCommon.Localization`（只有它有 `LanguageChangeEvent`）；
  ③ `PathFinder` 需恢复原件三参 `GetConnectionLine(DiagramItem, Point, int)`（已设计为 `BuildConnectionLine` 内核 + 4 参/3 参两个薄适配）。
- 阻断：装饰器族 11 类型（#114）引用 `RenderControlBase`、`ModuleResultView`、`ParamsTabControlBase`，三者都是结果视图/参数页块的大控件 → 画布块不能先合拢。已回退整簇转正（112 个 pending 未变），把顺序写进 #105/#114。
- 正确顺序：结果视图块（#59/#61）与参数页块（#139）→ #114 装饰器族 → #105 画布核心 → #140 其余。
- 验证：`Plugin.Wpf` Debug `-t:Rebuild`、`SunEyeVision.slnx` Release `-t:Rebuild` 均 0 错误。

**2026-11-30 框架层整块迁移：扩展装饰框架真源收口（#146 完成）**：
- 问题：`Apps.UIHelper.Service` 闭包 26 个类型中 21 个此前被 #113 迁到 `WorkspaceControls.Base`、5 个缺失由自写替身顶替；`Apps.UIHelper.Extern` 的 `UIHelper`/`UIExtern` 在 `Interop.Windows`、`WorkspaceControls.Base` 各有一份副本。14 个 pending 画布文件却按 `WindowUtilities.Service/Extern` 写 using，一转正就撞"命名空间不存在/类型二义"（#140 第二批 101 文件 408 错误的直接原因）。
- 处置：①补齐 5 个原件（`DefaultExtension`/`DefaultExtensionServer`/`AdornerProvider`/`MouseOverExtensionServer`/`ExtensionGrid`）；②21+5 个 Service 类型整体归位 `src/Plugin.Wpf/Controls/Native/Dependencies/WindowUtilities/Service/`，命名空间 `SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service`，与映射表一致；③删除自写 `AdornerFramework.cs`、`ExtensionItemFramework.cs`、`CanvasEditingContracts.cs`（已由原厂 `VMControls.Data.ToolBoxData` 顶替，零引用）；④`DragDropAdorner` 换原厂实现（原件用 `GetDesiredTransform` + `AdornerLayer.Update`，自写版用 Arrange 偏移，拖拽跟随语义不同），新增 `ShowMessage`/`EndEventArgs`/`EndEventHandler`，`DiagramEventArgs` 归位 Extern；⑤`UIHelper`/`UIExtern` 收敛为 Extern 单份。
- 顺带转正：`Base.ExternServer` 的 `DragDropExtensionServer`、`MouseDragExtensionServer`（逻辑未改）。
- 未转正：`Base.ExternAdorner` 6 个 `AdornerProvider` 依赖尚未迁入的 `DiagramItem`。
- 验证：`Plugin.Wpf` Debug `-t:Rebuild` 0 错误；`SunEyeVision.slnx` Release `-t:Rebuild` 0 错误。
- 提交：`2a6e1c818`、`2b0dfebc7`、`1f6d1d4f4`。

**2026-11-30 形状按钮两态修正 + 扇区卡尺待定位**：
- 取证：原厂 `*A` 只表示"按钮被点选"（`DoRadioButton`，`ROISelecter.cs:1902-1961`；`SelectNone`，`:1439-1460`），`*Enable_ModuleEnableA` 才表示"当前 ROI 类型"（`SelectRoiIcon`，`:1731-1800`）。按钮样式只有三触发器：生效图标换 `_click`、`*A` 显示底图、`IsMouseOver` 显示同一张底图（`AppsStyle/buttonstyle/togglebuttonstyle.xaml:1574-1585`、`:1839-1850`）。
- 偏差：`NativeRoiSession.BoxA` 的 setter 是空的（`NativeRoiSession.cs:69`），点击态被丢弃；上一批 `Context.*A` 又按"当前 ROI 类型"过滤，于是点按钮不亮、选中 ROI 按钮反而自己亮。
- 修法：点选态改由 `NativeRoiEditor.SelectedShape` 持有（等价原厂每个 `ROISelecter` 一份），`Context.*A` 读写它并单选互斥；`NativeRoiEditHost.OnShapeChanged` 清另一组（原厂 `:1808-1817`）；`*Enable_ModuleEnableA` 仍按本组 ROI 类型。
- **扇区卡尺不显示：未修，待实机**。静态已排除四项（模板元素齐全、`NormalizedSectorCaliperROI` 与原厂逐字一致、投影实现 `INormalizedSectorCaliperROI`、`ROISelection` 含 SectorCaliper）。剩余候选：落库被拒、`RoiShapeProjection.FromNative` 转换失败、`OnApplyTemplate` 的 `FindName` 失败、`OnChanged` 未刷新该控件类型。程序已退出，未取到实机证据，不做猜测性修改。
- 构建：`Plugin.Wpf`、`UI` 均 0 错误。

**2026-11-30 逆向对标技能改造 + ROI/屏蔽区四项迁移（按七段链路取证后实施）**：
- **技能**：`SKILL.md` 把工具表拆成「原生 / 托管结构层 / 托管语义层 / 手工 headless / 实机」五行，写明 REA 托管视图（`inspect_managed_artifact`、`inspect_managed_members`）能给结构与调用边但**不反编译 C#**、`path` 必须以 `/` 开头且落在当前盘、托管 DLL 交给 Ghidra 会报 `managed_target_unsupported`；新增 §5.6「交互链路七段清单」（入口/数据源/状态/列表变更/写回/显示/清除上限）与反例；§7 增加「公式对但链路错」「把原厂可变列表塞进单对象提案」两条；§9 增加 9.0 门禁（七段未落文档不得改码）。
- **取证补充**：`ValueChangedCmdExecute`（`ROISelecter.cs:1806-1838`）先清其它组选中→判上限→设 `DrawROIType`+`IsStateForDrawROI`；`GetRoiModelType`（`:1845-1875`）；`SetValue`（`:1353-1376`）序列化整表写端口。台账 12.12 增补 E/F/G。
- **迁移四项**：①`NativeRoiEditor` 增 `Group` 与 `CurrentItem`，`Context` 的 `CurROIData`/`IsHaveData`/各形状生效态改为按组过滤，`NativeRoiEditHost` 建 editor 时传组名 → 屏蔽区不再显示 ROI 的参数；②`RoiDocumentStore.TryApply` 的 `Create` 对非屏蔽组先清同组旧项、并把最后一条同 kind 的 `caliper-num` 继承给新项（原厂 `ClearOldROI`），屏蔽组不清；③`NativeRoiSession.ValidateAcceptanceCore` 的 `Create` 放宽为「新对象 + 同组被移除项」，`Replace` 仍严格单对象，消除上一轮 `单对象提案必须回传一个受影响对象`；④`SliderArrangeFloat.xaml` 给 `T1/T2` 补 `Text=StartValue/EndValue` 双向绑定，消除原厂 `Text==""` 触发器的恒红边框。
- **形状集合核对**：圆查找声明 `Box/CircleCaliper/SectorCaliper` 三个（`tools/SunEyeVision.CircleFind/CircleFindRoi.cs`），加 `FullScreenEnable=True` 的整图按钮共 4 个，与实机一致，无需改动。
- **实机自检（Release）**：再画一次（矩形/卡尺）会替换同组旧项而非并存；新项位置尺寸与拖拽一致；展开 ROI 参数后输入框边框为正常灰黑（无红框），矩形读数 中心X=180.37/Y=310.90/宽=94.70/高=135.83/角度=0.00；选中主组时屏蔽区行下方不再出现参数。
- **待人工验收**：屏蔽区画多边形（可多个、与 ROI 参数互不串）、三种卡尺的宽高红框、切换形状后清空同组的表现、数量达 8 的提示文案。
- 构建：`Plugin.Wpf`、`UI` 均 0 错误。

**2026-11-30 ROI 回显位置/尺寸错 + caliper-num 类型异常（两个独立根因，均已修）**：
- 现象一：绘制落库值正确（实测圆心 `0.4342,0.4008` = 鼠标落点、半径 `0.1268` = 拖拽距离，`session=800x600`、`page=800x600`、`radio=0.625` 全部相符），但图像上的图形位置与尺寸全错、圆卡尺几乎不可见。
- 根因一（显示值域不一致）：`NativeRoiProjection` 把像素几何按 `/ImageWidth`、`/ImageHeight` 输出成 0–1，而 `ROITempConverter` 按接口选中的 `CircleCaliperROI` 等控件，其样式（`circlecaliperroistyle.xaml:10-16`）直接按**像素**绑定 → `ContainerWidth = Radius × radio × 2` 只有 0.x，位置也缩到左上。原厂是两份数据：参数栈吃归一化（`ROICircleCaliper.CenterX × ImageWidth`，`Apps.XmlUI.ParamTabControl/CircleCaliperROIStack.xaml:22-27`），图像控件吃 `GetIROI(w,h)` 乘出来的像素值（`Apps.XmlParser.ParamTab/ROICircleCaliper.cs:25-36`）。
- 修法：8 个投影类全部改实现 `INormalizedXxxROI`（`NativeRoiProjection.cs`），`ROITempConverter` 因此选到 `Normalized*ROI`，其样式乘 `ImageSourceWidth/Height`（`normalizedroi/normalized*roistyle.xaml`）；`Themes/Generic.xaml` 补注册 12 个 normalized 样式（此前 0 处，归一化控件无默认样式）；删除 `NativeRoiAttachment.OnChanged` 里 4 处强制基类 `Style` 的补救代码（它会把归一化控件降级成像素样式）。
- 现象二：展开「ROI参数」后抛 `Port caliper-num is not Double`（`Values.cs:207`，日志 12:48:27）。
- 根因二（类型契约）：`NativeRoiProjection.MatchesGeometry` 用 `Get<double>` 遍历 `GeometryKeys`，其中 `caliper-num` 声明为 Integer、`major-arc`/`clockwise` 为 Boolean，装箱值不是 double 即抛。改为按装箱值逐类型比较（`SameValue`）。
- 附带补齐：参数区 `ROIListStyle` 原厂有 15 个形状 DataTrigger（`paramtabcontrol/listview/roiselectdatatemplate.xaml:76-140`），本仓只有 4 个，圆卡尺等展开后显示类型名。已按原厂补齐（`UroBoxROI`→`BoxROIStack IsRotatable="False"`、`OverSectorROI`→`SectorROIStack MaxAngleRange="720.0"`）。
- 实机（Release + agent-desktop）：圆卡尺绘制后圆心/半径与落点、拖拽一致，卡尺带正确环绕；展开 ROI 参数显示 圆心X=438.32 / Y=291.59 / 半径=197.96 / 数量=30 / 宽=5.00（像素），无异常弹窗，日志无 ERROR。
- 构建：`Plugin.Wpf`、`UI` 均 0 错误。**未验**：其余 13 种形状在 Release 的手势与回显、缩放/平移下的一致性，需人工逐形状过一遍。

**2026-11-30 节点右键菜单改为原厂实现（自绘菜单删除）**：
用户指出"右键样式还是我们自研的"。按原厂完整链路取证后整体替换：
- 原厂菜单 `NormalOperateMenu`（`diagramitemtemplate.xaml:801-925`，`np2:InteractionContextMenu`）由节点模板隐式 Style 的 `Setter.Property=ContextMenu` 挂到 `DiagramNodeHost`（`:1772`）；画布侧删除自绘 `ContextMenu`，宿主也不再置空。
- 8 个菜单项与原厂逐条对齐；命令由新增 `ICanvasNodeCommands` 在画布层实现（`WorkflowCanvasControl.NodeCommands.cs`），`WorkflowNodeView` 加载时注入 adapter；`DisLinkTo` 在菜单打开前按当前连线重建（`MenuItemDisLinkTo` 容器模板要求 `DataContext.DeleteConnectionCommand` + 自身作参数）。
- `IsSupportCopyParam` 原厂命名反义（返回"不支持"），模板 `False` 才启用复制参数，本仓恒 false。
- `MenuItemStyle.xaml` 改为只合并到 `WorkflowCanvasControl.Resources` 局部作用域，既拿到原厂菜单模板，又不全局替换参数页菜单。
实机：方案打开正常，节点图标/序号/名称/连线均正常（截图 `menu-native-01.png`）。
**待人工确认**：右键菜单是否已是原厂样式与文案（自动化右键注入不触发 WPF 菜单）。
**已知遗留**：原自绘菜单的 8 个 `NodeContextMenu_*` 处理器已无 XAML 引用，待下批统一清理（本轮先保功能，避免误删仍在 Clipboard 路径使用的辅助方法）。

**2026-11-30 节点图标/菜单/执行三项收口（按原厂完整链路取证后一次实施）**：
用户指出"图标和图标样式不对""右键菜单全灰""执行无变化"。改为先取全原厂链路再一次性实施：
- **图标**：原厂 `VmModuleDecorator.NormalImagePath`/`StateImagePath`（`decompiled/.../VmModuleDecorator.cs:89-103`、`:108-122`）= `模块目录\<模块名>_NormalLogo.png`/`_StateLogo.png`，`File.Exists` 假则 null，20×20，模板 `Stretch="None"` 原尺寸。本仓 31 个工具的 ToolId 与 `ToolboxDisplayCatalog.json` 模块 Id **100% 对上**，已复制 62 张 20×20 图标到 `src/UI/Resources/Toolbox/Nodes/<ToolId>_*.png`（来源原厂安装目录，与既有原厂资源同口径）；adapter 改走同一规则，模板恢复 `Stretch="None"`。旧 `tool-{IconKey}.png` 命名与文件不一致（`circle-find` 无文件）是图标长期空白的根因。
- **菜单全灰**：`diagramitemtemplate.xaml` 合并的原厂 `MenuItemStyle.xaml` 重定义了 WPF MenuItem 组件模板键（`:92-297`），全局把画布菜单套成原厂模板→文字发灰。已去掉该合并。
- **执行**：复测点「单次运行」后状态栏出现 `流程 失败 / 模块 18.63ms`，图像源节点变绿并切白色 `_StateLogo`，说明 `RunState→StateFlag` 与图标双态均正常；此前"无变化"是执行未真正触发（结果表空、状态栏仍是"尚未运行"）。
实机截图：`.testdata/shots/node-icon-01.png`（图标）、`node-run-02.png`（执行后绿条+白图标）。
待人工确认：右键菜单是否恢复为正常黑字可用（自动化右键注入不触发 WPF 菜单，只能人工看）。

**2026-11-30 ROI 绘制链整条换成原厂实现（不再逐形状修）**：定位到“同一手势跑两条链”——原厂控件自己算坐标（`CircleCaliperROI.cs:248-261`：`/ControlToImageRadio/图宽高` + 默认值 `CaliperNum=30`、`Height=Radius/3`、`Width=5/图高`）、自己交模型（`ROIControlBase.cs:135-139`→`ROIItemsPage.cs:219-226`，REA 读交付件 CIL 证实宿主只转发不换算），我方 `NativeRoiDrawing` 又算一遍（自用 `_ratio`、自编默认值、圆心取按下点），所以位置偏左上、尺寸不符且修不完。改法：删除 `NativeRoiDrawing.cs`；`NativeRoiAttachment` 不设 `NativeDrawStart`（走 `ImageViewBox.xaml.cs:2141-2166` 的原厂分支）；新增 `NativeRoiGeometryFromIroi` 把 IROI 按 `GetIROI` 表乘回像素，覆盖 15 种形状（与 `RoiShapeCatalog` 15 项 1:1，脚本核对无缺项）；`CompleteDrawing` 只做校验→换算→提交。构建：`Plugin.Wpf`、`UI` 均 0 错误。**未验**：各形状手势需人工在 Release 上走一遍（含缩放/平移）；REA 取证证据（SHA256 `0ced17c7…`、MVID `d14bd915…`、token `0x060001c9`）已入台账 12.10。

**2026-11-30 卡尺绘制全链修复（新增台账 12.9）**：按原厂链路取证——点击 `ValueChangedCmdExecute`→`DoRadioButton`→`GetRoiModelType`（`ROISelecter.cs:1806-1872`）、按接口查绘制控件（`ROITempConverter.cs:35-85`、`CircleCaliperROI.cs:210`）、画完 `DoRoiSelect` 回选（`ROISelecter.cs:2665-2686`、`:1772-1775`）、几何六字段（`ROICircleCaliper.cs:5-33`）、卡尺数量 `ROIBindingPath=CaliperNum`（`Integer_CircleFind.cs:8-20`）。本仓差异是四处各写白名单：`NativeRoiAttachment.PrepareDrawing`（4 种接口）、`NativeRoiSession.ValidateNativeGeometry`（4 种 kind，本次报错点）、`RoiViewportEditScope.OnDraw/BeginDraw/Supported`（3 种）。新增 `RoiShapeCatalog` 作为形状单一真源后四处统一改掉；绘制端几何构造与契约字段原本已具备。构建：`Plugin.Wpf`、`UI` 均 0 错误。**未验**：卡尺落笔→提交→回显的手势链需人工在 Release 上验证（自动化点击不能可靠驱动附属对话框）。未覆盖：`matrix-circle`/`coordinate`/`double-box`/`quadra-box`（无几何与投影）和 `arc`（有几何无投影）。

**2026-11-30 参数页链路取证 + 首批修复（形状两态 / Assist 行序 / 图像输入共享组）**：按用户要求先做「声明 → 组装」完整链路取证（台账 12.8）。原厂四条硬证据：`GroupLinkItem.cs:20-35`（组引用原位展开，声明序即显示序）、`RoiSelectControl.xaml:101-121`（21 个形状槽位）、`ROISelecter.cs:1697-1799/1902-1961`（橙图标 = 当前生效形状；外框 = 用户点击后的选中态，FullScreen 字段除点击外无赋值）、`Group.xml` 的 `AssistGroup` 段（`Assist0`→`SelectWay`→`CorrectInfo`，后两者仅在位置修正为真时可见）。据此修三处：① `NativeRoiEditor.UnboundContext` 的形状有效态改为「当前生效形状」，`FullScreenA` 改独立标志 `UnboundFullScreen`；② `DeclaredSettingsView` 把 Assist 控件挂到「位置修正」行之后；③ 新增 `EnsureImageSourceGroup`，把原厂 `ImageSourceGroup` 作为框架共享服务补到基本页页首（22 个有图像输入的原厂模块均如此）。实机：形状行只剩整图橙色、无选中框，Assist 三行顺序与原厂一致。构建：`Plugin.Wpf` 与 `UI` 均 0 错误。**未做**：`ROISelecter_Extern`（屏蔽区）、`AssistGroup` 后 12 个 ButtonSelecter、`InheritWayGroup2` 的 13 个 ButtonSelecter、`EnumerationG ImageSource` 下拉语义、313 个节点类型到模板的映射表；图像输入共享组已实机点验（基本页页首「图像输入 / 输入源 = 1 图像源1.图像」）。**根因补记**：图像输入端口在执行契约上，设置契约里没有，首版取错契约导致整组不出现；已改为从 `DeclaredInputFieldsView.WorkflowImageInputId` 取。

**2026-11-30 画布节点视觉切到原厂模板（用户选择「和原厂保持一致」）**：
画布 `NodeBorder` 内部的自绘视觉（底板/状态条/图标/序号/名称/编辑框）整体换成 `native:DiagramNodeHost` + `CanvasNodeVisualAdapter`；外层 `HitAreaBorder`、`NodeBorder`（尺寸与按名命中测试）、`PortLayer`、`GroupLoopOverlay`、子程序设置按钮、右键菜单全部保留。
切换时修掉四个真实缺陷：① `DiagramNodeHost.DisplayType` 原是 `string`，而模板 Trigger 用 `ModuleDisplayType` 枚举比较 → 布局期抛 `XamlParseException`（"'FUNCTION' 不是属性 'DisplayType' 的有效值"），已改枚举；adapter 的 `TargetDisplayType` 同步改 `DiagramItemSubDisplayEnum`，否则形状触发器不命中。② `diagramitemtemplate.xaml` 未合并进 `App.xaml` → 宿主退回 `ContentControl` 默认模板（节点空框），已合并。③ `HeadReNameTextBox` 只迁了 `IsReName`，缺"平时只是显示"的行为 → 点节点抢焦点、文本被全选、节点选不中，已补 `IsReadOnly`/`Focusable`/`IsTabStop`/`IsHitTestVisible` 随 `IsReName` 切换。④ 4 个模板 16 条端口 Setter 指 `{StaticResource left/right/top/bottom}`（全仓 0 定义，触发即抛"找不到资源"），改 `{x:Null}`。
改名改由 `HitAreaBorder` 冒泡收 Enter/Esc/失焦，提交前 `UpdateSource()` 写进 `RenameBuffer`，仍走 `Rename.cs` 的校验与撤销。
实机（Release + agent-desktop）：底板圆角与底边橙线、`IMAGE` 胶囊形状、序号+名称、未配置虚线、点击选中并切右侧结果页均正常；切换后外观与改动前截图 `main-01.png` 一致。
**未验证（交人工）**：右键菜单、改名 Enter/Esc/失焦、拖拽与端口连线、运行态状态条、禁用态、GROUP/子程序节点。
已知差异：未配置+选中时为橙虚线（原厂 NORMAL 选中触发器不清 `StrokeDashArray`）；既有问题：`CircleFind` 的 `IconKey="circle-find"` 无对应图标文件（只有 `tool-circle.png`），改动前同样无图标。
按用户要求：本轮起不再自动跑测试用例，改为人工测试配合。

**2026-11-30 B3 路线③接入前实测：直换节点宿主会打断三条已验收行为（当时判定暂不切，后经用户决定切换）**：
把 `DiagramNodeHost` 放进 `CanvasNodeItems.ItemTemplate` 之前，逐项核"模板要什么 / 本仓有什么"（详见台账 12.7 新增小节）：
- **图标通道确认可通**：`ToolNodeIconConverter.cs:17,26` 输出的是 pack URI（`Resources/Toolbox/tool-{key}.png` / `-state.png`），不是矢量资源，adapter 按同一规则给出 `NormalImagePath`/`StateImagePath` 即可，不是阻塞。
- **真实阻塞三项**：① Style `:1762` 把 `IsModuleConfigCorrect` 绑 `DecorateSource.IsReady`，adapter 无该子对象 → 绑定失败 → DP 保持 `false` → 模板 `:1168` 给**每个节点**点亮"参数未配置完整"虚线；② Style `:1816` 与 NORMAL `:1208` 的选中态用 `ListBoxItem.IsSelected`，画布是 `ItemsControl`（`WorkflowCanvasControl.xaml:276`）→ 选中描边与置顶失效；③ 改名走模板内 `HeadReNameTextBox` + `Name` TwoWay（`:1120`），本仓是 `WorkflowCanvasControl.Rename.cs:9-35` 的事件链，adapter 的 `Name` 只读，`UpdateSource()` 写回会失败。
- **端口残留已清**：4 个模板共 16 条 Setter 原指 `{StaticResource left/right/top/bottom}`，这 4 个资源全仓 0 定义，`IsHited=true` 时会抛"找不到资源"；已改 `{x:Null}` 并注释说明端口由画布层 `ConnectionPort` 绘制。
- **代码按名依赖（接入时必须保住）**：`NodeBorder`/`HitAreaBorder`（`WorkflowCanvasControl.xaml.cs:903`）、`PortLayer`（`WorkflowNodeView.cs:30,69`）、`NodeBorder` 尺寸 160×40 居中于 180×60（`xaml.cs:1421-1433`）。
- **判定**：自绘模板 `WorkflowCanvasControl.xaml:291-649` 已与原厂 NORMAL 逐项等价（底板渐变/26px 状态条/虚线 3,2/禁用失败底/形状切换，对照行号见台账），按 AGENTS.md"行为一致直接复用，不为统一协调重写已有节点业务"，本批**不切模板**。
- 验证：`Plugin.Wpf` 构建 0 错误；`NativeStyleDictionaryLoadTests` 12/12。
- 待决策：是否投入"前置四件事"（端口清残留 → adapter 补 `DecorateSource`/`Position:Point` → 选中态改绑 `IsSelected` → 改名通道路由）整体切到原厂模板并实机比对。

**2026-11-30 原厂节点模板转正并可加载（路线③第一批）**：
新增 `DiagramNodeHost : ContentControl`（`WorkspaceControls.Base`），承接 12 个依赖属性；`MaxNameLenth` 按原件做成**静态常量 64**（模板里 `MaxLength="{x:Static …MaxNameLenth}"`，不是 DP）。
迁 `HeadReNameTextBox`（原件 `Apps.PcUI`，ilspycmd 反编译）：`IsReName` 置 true → `Focus()+SelectAll()`，落回 false → `UpdateSource()`；未 `OverrideStyleKey`（本仓无其默认样式字典）。
转正 `diagramitemtemplate.xaml`（1863 行）+ `commonstyle.xaml`（26 行）。模板改造 8 项：删 4 个无引用 Connector 资源块、`local:DiagramItem`→`DiagramNodeHost`（69 处）、删 2 处 `AncestorType=ItemsPage` Setter、删 3 条依赖 `IVmModule` 附加属性的 `NextItemsSource`、删 6 条 `Attached:*` Setter + 2 处附加事件属性、`OpenProcedureCommand` 改挂宿主、外链 `MenuItemStyle` 换本仓、24 处 `/SharedStyles;component/Resources/*.png` 换本仓资产。
**两处运行时才炸的引用**：① `commonstyle.xaml` 仍是 `.pending`；② 15 张图走原厂 `SharedStyles` 程序集，编译期不校验、加载即 `FileNotFoundException`。
**一处如实未接**：原件 `CodeManager.IsAdmin=False` 时隐藏右键菜单，本仓权限模型未建（台账「权限只读态」待决），该 `DataTrigger` 删除并留注释。
用例 `Native_node_template_loads_and_exposes_shape_templates`：整体加载 + 取到 NORMAL/Square/GROUP/PROCESS/NONE 五个形状模板。
验证：全量 Release 0 错误；`Scope=Framework` 199/199。
下一批：画布把节点内容换成 `DiagramNodeHost` + `CanvasNodeVisualAdapter`，实机截图与原厂对比。

**2026-11-30 路线③落地第一步：节点视觉适配层 + 模板可移植性实测**：
逐项验证"只要模板、不要容器"是否成立：
- 模板本体是纯 ResourceDictionary，含 **6 个 `TargetType=DiagramItem` 的 ControlTemplate**（节点外观）+ 30 个 MenuItem 样式 + 按钮/图标，共 1863 行。
- 模板内部依赖很小：`TemplateBinding` 仅 4 处且都是标准控件属性；`AncestorType=DiagramItem` 4 处只取 `IsModuleForbidden`/`IsModuleFailed`；`AncestorType=DiagramArea` 4 处只取 `ConfigParamsCommand`/`SubGroupCommand`。
- **唯一硬约束是端口**：模板内有 7 个 `<local:Connector>` 实例，而 `Connector` 依赖 `DiagramItem` → `ServiceProvideControl` → 原厂 `AdornerLayer`（已回退的那个缺口）。故取模板时必须删掉这 7 个实例，端口改由画布层绘制（本仓 `ConnectionPort` 已有等价视觉，连线拖拽本来也在画布层）。
**已落地**：`CanvasNodeVisualAdapter`（UI 层），把 `CanvasNodeProjection` 投影成模板认的成员名。能如实映射的映射（`DisplayType`/`TargetDisplayType`/`Name`/`Position`/`Width`/`Height`/`IsSelected`/`IsReName`），`IsForbidden`/`IsModuleForbidden` 取 `!IsEnabled`，未建模的（`IsLoadFailed`/`IsModuleFailed`/图标路径/密码/远程）**如实返回 false 或空**，不靠猜值让界面"看起来正常"；底层变化整对象通知。用例 `CanvasNodeVisualAdapterTests` 4 条（含 Detach 停止转发）。
**下一批动作**：① 在 `Plugin.Wpf` 建节点宿主（承接 6 个 TargetType，注入 `ConfigParamsCommand`/`OpenGroupCommand`）；② 转正模板并做六处机械改造（删 7 个 Connector、改 6 个 TargetType、改 8 处 AncestorType、`Attached:*` 换标准 behaviors、外链 MenuItemStyle 换本仓、删未用 xmlns）；③ 画布换成该模板 + 适配对象，实机截图对比。

**2026-11-30 B3 关键发现：VmModuleBaseDecorator 全仓无定义（硬缺口）**：
试转 `ModifyName`（XAML+cs 成对）时暴露两点：① `BaseWindow` 实际在本仓 `Controls.Foundation`，模板里写成 `Native.Display.PresentationControls.BaseWindow`，改 xmlns 即可；② cs 依赖 `VmModuleBaseDecorator`——全仓 class 定义 **0 个**，引用点 **10 个**（`ModifyName`/`DiagramArea`/`ProcedureConfigControl`/`Connector` 等，另 1 处在 `GraphEditDraft.cs` 的取证注释里）。`ModifyName` 已回退 `.pending`。
**B3 与 B2 性质不同**：B2 绑的是展示对象（`FieldRowModel` 已对齐），换外壳即可；B3 的原厂画布件普遍**继承或组合** `VmModuleBaseDecorator`，它不是模板绑定源而是基类/成员载体，定义文件没进仓。继续 B3 只有两条路：补迁节点装饰器（连带 `VmModule`/`VmIO`/`CodeManager` 整套节点模型），或画布保持自绘并判为 R3。需用户定方向，本批不自决。
验证：`Plugin.Wpf` 构建 0 错误。

**2026-11-30 B3 一期：零依赖层转正 5 个，AdornerLayer 缺口回退 1 个**：
依赖拓扑实测（36 个 pending）：最底层 10 个零依赖件，逐层向上到 `ItemsPage`（6 依赖）、`ToolItemGrid`（5 依赖）。转正必须按层推进。
本轮转正：`RoiUIType`（枚举，供 `PrepareRawRoi`）、`HoverPotData`、`IndentConverter`、`PopupEx`、`ROISelecterHolder`。`IndentConverter` 原用 `WindowUtilities` 的 `GetParent<T>()` 扩展，本机无该程序集 → 按"可视树优先、逻辑树兜底"就地实现并在到根时终止。
本轮回退：`ServiceProvideControl` 依赖原厂 `WindowUtilities.Service.AdornerLayer`（装饰层容器，含 `Adorners` 集合与子面板排布），本仓只有单面板 `AdornerPanel`、没有"层"，且该程序集本机不存在、无反编译源，自造等于新写实现 → 回退 `.pending`，待取证。连带：`Connector.xaml.cs` 同样用该命名空间，转正前需先定"层"的归属。
验证：`Plugin.Wpf` 构建 0 错误。
下一步（按拓扑逐层）：`DiagramGroupListUI`/`ModifyName`/`StatusBar`/`WindowLockModeTipsView` 这四对 XAML+cs 零依赖成对转正，然后 `HoverPot`、`ZoomArea`，再到 `DiagramItem`/`Connector`/`Connection` 三层。

**2026-11-30 B3 开工：画布组依赖闭包实测（台账新增 12.7）**：
扫 `WorkspaceControls**` 与 `WorkspaceRelease**` 全部 `.xaml/.pending` 的 `clr-namespace:…;assembly=…`，得 54 个原厂类型，分六类：本仓已有 4、接缝 6（IChildren/IVMRun/IVmIO/IVmModule/IVmModuleSet/IZoomIndex → 改接 DocumentSession/Execution/CanvasNodeProjection）、原厂数据模型（VM.User.CodeManager、VM.Core.VmModule/VmIO，只出现在未转正件里）、参数页同源 3、大屏组态库 38（`FrontendUI.Design.*`，属 WorkspaceRelease.Front 看板，不是画布本体）、网关 1。
**结论一**：`diagramitemtemplate.xaml` 声明的 `VM.User`/`Apps.PcUI`/`PresentationControls.Interface` 三个 xmlns **正文一处未用**（`grep -c` 命中全是声明行），实际只需 3 个 `WindowUtilities.Attach` 类型（本机无该程序集、无源码 → 改用标准 `i:EventTrigger + InvokeCommandAction`）+ 1 个布尔反转转换器。
**结论二（真正的坎）**：模板引用的 `Connector`/`DiagramArea`/`DiagramItem`/`ItemsPage`/`ProcedureConfigControl` 仍是 `.pending`（编译 0 / pending 1），互相引用，必须整组转正——这就是当前画布还在自绘的原因。
**结论三**：节点模板对节点对象要求 61 个绑定路径，高频 `IsLoadFailed`(22)/`IsForbidden`(16)/`TargetDisplayType`(7)/`StateImagePath`(6)/`DeleteItemCommand`(5)/`DecorateSource.*`（IsRunOK/ExecuteCount/ProcessTime/IsReady/IsEnableLoop/ContinuousRunEnable/IsProcessRunStop）；`CanvasNodeProjection` 现有 Name/RunState/IsSelected/IsEditingName/NodeDisplayType/IsEnabled/Position/Width/Height，缺失败禁用态、图标路径、命令聚合、运行装饰。
本轮代码改动：新增 `Plugin.Wpf.Converters.UI.InverseBooleanConverter`（UI 层那份不能反向依赖），供节点模板用。
**B3 一期范围**：整组转正四件 + 节点模板 → 最小节点适配对象只给视觉必需成员 → 实机对比 → 再按 C3 逐个接命令。任务 #71/#72 已建。

**2026-11-30 参数页收尾：页签去重用例 + B2 判定校准**：
新增用例 `Selecting_the_same_page_twice_raises_page_changed_only_once`（`Scope=Framework`）：初始页物化不发通知 → 切到第 2 页发 1 次 → 重复选同一页仍 1 次 → 切回第 1 页变 2 次，锁住"原厂 TabControl 在 ItemsSource 刷新时重发 SelectionChanged"导致的重复通知（修复前实测多触发 3 次）。
台账 B2 行按实机结果校准：页签外壳已是原厂 `ParamsTabUserControl`、页内容容器本来就是原厂 `ParamListView`、行模板走 `ParamRowDataTemplates`；未接的只剩原厂 ROI Stack 族（改走 `NativeRoiEditor` 等价编辑器）与无对应参数类型的 `PasswordTextBox`/`IPTextBox`/`ClockSourceControl`/`DataGridControl`；`ParamTab` 页签组已被外壳取代，判为冗余。B2 仍为「迁移中」，但"原厂参数页组未接入生产链"这条不成立，已从台账删掉。
验证：`Scope=Framework` 194/194（193+1）。

**2026-11-30 参数页页签外壳换成原厂 ParamsTabUserControl（实机截图验证）**：
`DeclaredFieldsView` 里的程序化 `TabControl` 换成原厂 `ParamsTabUserControl` + 桥接模型 `ParamTabHostModel`。页内容不改：每页仍是我方已装配好的 `ParamListView`（`NativeHost`）面板，走原厂 `Panal` 形态，`Collection[0]` 即面板本体，所以 `ChildLeftWidth`/行边距/分组门控/`AttachInputContent`/`PageBuilt` 全部原样保留（原来担心的第②③项因此不用单独处理）。
键映射：`SelectedPageKey`/`SelectedPageIndex` 改读写 `TabsA`/`TabIndex`；切页由 `ChangeSelectedSubParamCommand` 回调驱动，并对同一页去重（原厂 TabControl 在 ItemsSource 刷新时会重发 SelectionChanged，之前实测 `PageChanged` 多触发 3 次）。页签标题文本还原作用域改为在外壳 Loaded 后从可视树取内层 TabControl 再挂接。
实机（Release + agent-desktop 驱动）发现并修掉两个真问题：
① 页签标题显示 `SunEyeVision.Plugin.Wpf.Fields.ParamTabHostItem` —— 原厂 `TopTabItemStyle` 的模板直接把 `Header` 塞进无模板的 `ContentControl`，展示的是 `ToString()`；给桥接项补 `ToString()=>NameA` 后恢复成中文页名。
② 修好后三个页名挤在一起 —— 原厂模板把页签宽度绑到项的 `ParamWidth`、选中态绑到 `IsSelected`；桥接项补这两个成员（宽度按"每字 14px + 左右 14px，最小 60px"）后间距与选中下划线正常。
用例适配（3 处，均为载体变化）：`Declared_page_count_controls_the_native_tab_header` 改为从外壳可视树取内层 TabControl；`Compiled_declaration_renders_declared_tabs_rows_and_ranges` 与 `ParameterPageProbe.TabHeaders` 兼容 `ParamTabHostItem`（ItemsSource 下 `Items` 是宿主项而非 TabItem 容器）；Blob 三页签用例的切页改用 `SelectedPageIndex`。
验证：全量 Release 0 错误；`Scope=Framework|六个工具` 共 **229/229** 通过；实机截图 `.testdata/shots/param-04.png`（基本参数页）、`param-05.png`（运行参数页，含范围输入、下拉、开关、高级参数折叠）。

**2026-11-30 原厂宿主承接本方行的试点跑通（替换路线第三步）**：
新增桥接模型 `ParamTabHostModel`/`ParamTabHostItem`（`TabsA`/`TabIndex`/`ChangeSelectedSubParamCommand`/页脚槽位；绑定名沿用原件 `NameA`/`TabTypeA`/`IsVisible`/`Collection`）。
用例 `ParamTabHostRenderTests`（`Scope=Framework`）证明整条链路：`ParamsTabUserControl` 渲染 2 个页签 → 首页 `ParamListView` 按 `GroupName` 分组 → 2 个 `ParamUserControl` → 按 `DisplayType="DeclaredParameterRow"` 取我方模板 → 行文本正确；切到第二页后 1 行。
**关键发现 1**：`DeclaredFieldsView.cs:10` 里 `NativeHost` 就是原厂 `ParamListView` 的别名——页面主体早就是原厂控件，缺的只是**页签外壳**。这让"完整替换"的工作量比原先估计小很多。
**关键发现 2**：`Panal`（面板页）路径在本仓移植里没接——`ParamUserControl` 是裸 `ContentControl`，`gridPanal` 只设 `DataContext` 不设 `Content`，所以面板页渲染不出内容；当前只能走 `List` 路径。
**剩余三件（下一轮）**：① 把程序化 `TabControl` 换成 `ParamsTabUserControl` + 桥接模型；② 每页 `ChildLeftWidth`（`pageLabelWidths`）在原厂壳里没有对应 DP，需由页内 `ParamListView` 承载；③ 工具自定义页内容（`AttachInputContent`、`pageContents`、ROI 挂接、`PageBuilt` 回调）重新挂到新壳的页容器。
验证：全量 Release 0 错误；`UI.Framework` 193/193（192+1）。

**2026-11-30 原厂参数页宿主转正并跑通实例化（替换路线第二步）**：
实测后修正路线：**替换只需换「宿主」，不必先迁模板分发器**。原厂参数页组是两层——宿主（`ParamsTabUserControl` 页签内容 + `ParamsTabControlPanal` 页面板 + `ParamListView`/`ParamUserControl`）与模板分发器（`paramusercontroldatatemplate.xaml`）。宿主只依赖 `TabTypeEnum`（已迁）、`ParamsEventCommand`（本仓已有）、`ItemsControlStyle`（已转正）、`GlobalResources`（已编译），数据走 `DataContext.Collection`/`TabTypeA`。所以可以「原厂宿主 + 我方 `FieldRowModel` 与 `ParamRowDataTemplates`」组合，`paramusercontroldatatemplate.xaml` 及其 `IROISelecter`/`EnumEntry`/`PerSuperImageButton`/`ConfirmBaseWindow` 四个依赖**不再是前置**（推迟到 B4 或确有需要时）。
本轮转正 4 个文件：`ParamsTabUserControl`（Themes+Controls 各一）、`ParamsTabControlPanal`（Themes+Controls 各一）；把 `appData` 别名从 `Apps.Data` 改指本仓 `TabTypeEnum`、`PCommon` 从 `Apps.PcUI.Common` 改指本仓 `Controls.Interaction.ParamsEventCommand`。
新增用例 `Native_parameter_page_containers_can_be_instantiated`：断言两个容器可构造、模板与内容非空（宿主的数据契约是 `ROIPartUI`/`IsEditState`/`ChildMargin`/`ChildHeaderMargin` 四个 DP + `DataContext.Collection`/`TabTypeA`）。
验证：全量 Release 0 错误；`UI.Framework` 192/192；加载用例 11 条全过。
**下一步（宿主接线）**：在 `DeclaredSettingsView` 里用 `ParamsTabUserControl` 替换程序化 `TabControl`，加一层桥接视图模型把现有「页→分组→行」投影成宿主认的 `Collection`（每项带 `GroupName`/`TabTypeA`），行内容仍走 `ParamRowDataTemplates`；回归用现有四条判据用例。

**2026-11-30 参数页改走「替换」路线：依赖闭包实测 + 首批 3 个原厂类型落地**：
用户决定：用原厂参数页组替换自研 `DeclaredFieldsView`（选 ① 替换，不选保留/删除）。
先做闭包（台账新增 12.6）：扫 `ParameterPresentation` 两棵子树里全部 `clr-namespace:…;assembly=…` 与 `x:Static` 引用，整组只依赖 **16 个**原厂类型——5 个本仓已有、3 个本轮补齐、4 个仍缺。
本轮落地的 3 个（都先反编译取证再实现）：
- `TabTypeEnum`（`List`/`Panal`，成员拼写沿用原件 Panal）— 证据 `decompiled/Managed/Apps.Data/TabTypeEnum.cs`
- `GroupIndexConverter`（取 CollectionView 分组序号，无分组返回 -1）— 证据 `decompiled/Managed/Apps.Data/GroupIndexConverter.cs`
- `PathResourceBinding`（点分路径逐段本地化）— 证据 `decompiled/Managed/Apps.Localization/PathResourceBinding.cs`
三个证据文件均记录源程序集 SHA256（Apps.Data `DBA74D10…`、Apps.Localization `C6DEED30…`）。
连带：`ItemsControlStyle` 解除阻塞并转正（`GroupIndexConverter` 别名改指本仓 `Native.Dependencies.DataAdapters`），重新接回 `roiselectdatatemplate`；另修一处 ILSpy 残留 `<Ctor>Name</Ctor>` → `Path="Name"`。加载用例扩到 10 条。
**仍缺 4 个**：`ConfirmBaseWindow`、`PerSuperImageButton`（需继续反编译 `Apps.PcUI.dll`，基类与按钮字典已取到片段）；`IROISelecter`、`EnumEntry`（仓内 `docs/07-工具逆向/decompiled/XmlParser/…` 已有反编译源，待落仓）。`IVMRun`/`IVmSolution` 属接缝，不迁原接口，改接 `DocumentSession`/`Execution`。
验证：全量 Release 0 错误；`UI.Framework` 191/191；`ItemsControlStyle` 已出现在资源键中。
下一步：补 4 个缺口 → 转正 `paramusercontroldatatemplate` 与 `ParamsTabUserControl`/`ParamsTabControlPanal` → `DeclaredSettingsView` 改用原厂页签容器。

**2026-11-30 B2 复核：功能判据全过，但原厂参数页组未接线，B2 保持「迁移中」**：
四条判据逐条落到用例（均为自研实现）：页签 `Declared_page_count_controls_the_native_tab_header`；值变更 C2 `Native_radio_selection_writes_once_and_retired_controls_cannot_write`／`Text_and_reference_modes_keep_their_own_native_session_and_restore_the_constant`／`Bulk_numeric_read_compares_both_range_ends_from_the_same_receipt`；显隐使能 `Editing_an_unrelated_field_does_not_suspend_a_hidden_range_again`／`Boolean_templates_follow_acceptance_rejection_and_retirement_with_original_state_tips`／`A_disabled_reference_row_cannot_open_or_revive_an_expanded_request`；ROI 接 C1 `Resident_roi_is_hidden_until_the_debug_window_opens_and_hidden_again_after_it_closes`／`Optional_roi_mode_with_default_uses_original_radio_without_changing_formal_input`。
实际承载方是自研 `DeclaredFieldsView`（约 5.1k 行，程序化建 TabControl）+ `NativeRoiEditor`/`NativeRoiProjection`（支持 16 种原绘制类型）。
**并行载体清单（已转正但 0 消费者）**：ROI Stack 族 13 个（Box/Box3D/CircleCaliper/CircleMes/Coordinate/Line/LineCaliper/MatrixCircle/Point/Polygon/Sector/SectorRing/SectorCaliper）、`PasswordTextBox`/`IPTextBox`/`ClockSourceControl`/`DataGridControl`/`ParamGroup`、`ParamTab` 页签组（仍 `.pending`）。与原件"每形状一个 Stack + 独立页签容器"是载体差异（R2），不是功能缺口。
**收口判定**：按台账 12.3「联动未接不算完成」，本批不得标「已迁移可用」，维持「迁移中」。
**需用户决策**（任务 #67）：① 替换——把原厂参数页组接进生产链、替换 `DeclaredFieldsView`（符合"能搬就搬"，但要整页重写+全套回归）；② 保留不接——自研当生产链、原厂组记未接线（成本最低但双轨）；③ 删除无消费者并行载体（最干净但放弃这部分迁移）。按用户目标倾向 ①，未定之前不动。
顺带静态校验：全仓 `x:Static` 引用已 0 处指向不存在的类型（改前 71 个文件指向错命名空间，唯一残留是 `System.String` 的框架类型误报）。

**2026-11-30 样式族转正 + x:Static 命名空间纠错（B2 接线前置）**：
起因：上一批登记的潜伏缺陷——`PasswordTextBox`/`SectorCaliperStack`/`roiselectdatatemplate` 的 `MergedDictionaries` 指向 `.pending` 样式族，编译产物里没有对应 `.baml`，接线时会抛 `IOException`。
转正 8 个样式字典：`ButtonStyle` 的 Bottom/Normal/Toggle、`RadioButtonStyle`、`ScrollBarStyle/RecScrollBarStyle`、`ComboBoxStyle/ListViewComboBoxStyle`、`TextBlockStyle`、`TextBoxStyle`。
`togglebuttonstyle` 修三处：① `xmlns:UIHelper` 从原厂 `WindowUtilities` 程序集改到本仓 `Controls.Interaction`（`ParamsEventCommand` 本仓已有）；② 3 处内联 `xmlns` 的 `<ChangePropertyAction>` 改用根前缀 `core:`——内联 xmlns 会把子元素 `{Binding}` 一起解析到该命名空间，报 `MC3074`；③ 反编译残留 `<Ctor xmlns="https://github.com/icsharpcode/ILSpy">Content</Ctor>` 还原为 `ResourceBinding Path="Content"`。
`roiselectdatatemplate` 删两条合并项：`ItemsControlStyle`（依赖原厂 `Apps.Data` 的 `GroupIndexConverter`）、`ParamUserControlDataTemplate`（依赖 `Apps.Localization`/`Apps.PcUI`/`DataAdapters`/`ParameterSchema`/`PresentationControls.Interface`）——该模板当前无消费者，等对应类型迁完再接。
**系统性错误**：`ColorThemesResourceDictionary` 实际在 `SunEyeVision.Plugin.Wpf.Themes.Palettes`，但 71 个 XAML 的别名声明成 `Native.Display.ThemeColors`。BAML 编译期不校验 `x:Static` 成员，只在运行时解析，所以这批文件"编译通过、加载即炸"。已逐文件处理：别名只用于该类的直接改指向；别名兼作他用的 4 个文件另起 `pal*` 别名只改一处。
顺带补清 90 个文件里遗留的 `vm_port_*`（906 处，上一批只覆盖了 `.xaml` 没覆盖 `.xaml.pending`），按文件重新分配 `np0/np1…`，避开已有别名冲突。
**新增用例** `tests/SunEyeVision.UI.Tests/NativeStyleDictionaryLoadTests.cs` 9 条（`Scope=Framework`）：8 个字典逐个实加载 + ROI 选择模板连同其合并项一起膨胀，锁死"编译通过但加载失败"这类缺陷。
验证：全量 Release 0 错误；`UI.Framework` 190/190（181+9）；资源键 2079 个、8 个转正族全部可查；332 条 `component/` 合并路径缺失 0。
B2 仍未收口：转正+可加载 ≠ 接线，C2 值变更 / C4 状态通道与参数页整页验证未做。

**2026-11-30 命名合规第二批：VM / VisionMaster / Hik 三类痕迹清完**：
口径按用户澄清收窄——只避明显的产品名（`VM`、`VisionMaster`、`Hik`），`ParamTab`/`ListView`/`ParamTabControl` 这类通用名即使与原厂同名也不改。据此不再做"为避同名而改名"。
本批改动：7 个 `VisionUi` 目录 → `SourceControls`（命名空间 + 资源路径 87 处）；`AppsXmlUi` ×2 → `ParamTabControl`；`PcUi`/`PcUiControls` → `ListView`/`Controls`（这两个目录内部命名空间本来已是 `Interaction.ListView`/`Interaction.Controls`）；`AppsColorFun/ThemeColors` 扁平为 `ThemeColors`；`VisionMaster.ParamTab` ×2 → `ParamTabPanel`；XAML 前缀 `vmBaseControls`/`vmInputBase` → `nativeControls`/`nativeInputBase`（10 个 XAML）；契约属性 `VmCategory` → `SourceCategory`（XML 属性 `vmCategory` → `sourceCategory`，同步 `ImageSourceParameters.xml` 3 处、`PixelCountManifest.cs` 3 处、`ToolDeclarationExtensionsTests` 1 处）；`VMCommentInfo` → `CanvasCommentInfo`；`ic_vm_*.png` ×6 → `ic_se_*.png`（当前 0 引用）。
保留不改（各有理由）：① 注释/文档里的原件出处（`Ported from VMControls.WPF.dll SHA256 99FFA4…`、`VmModule.PasteParam`、`VmProcedure.cs:846-856`）——AGENTS 要求保留的来源与 SHA 证据链；② 相机厂商检测字符串 `"Hikvision"`/`"Hikrobot"`——比对设备上报的真实厂商名，改了相机就发现不了；③ 多语言显示值已中性化——标定板 `HikRobot I/II/I V2/II V2 Calibration Board` → `I/II/I V2/II V2 Calibration Board`，`StandardLocalization` 的 `Hik Standard` → `Standard`，帮助文本 `HikRobot Type I/Type II` → `Type I/Type II`（只改值不改键，`en-us.xaml` 6 处）；`HIK_Mode`（`HIK Mode`/`HIK模式`）无消费者但语义未证，改名等于凭空造语义，暂留并归入 B9 待证。
`.pending` 迁移源里仍有 `HikImageView`/`HikCoverCircle2`/`VmModule` 等（68 个文件，不参与编译），已在台账 12.4 增加第 ⑤ 步：转正时必须同批改成中性名。
验证：全量 Release 0 错误；`UI.Framework` 181/181；`Plugin.SDK.Tests` 345/345（需注入 `SUNEYE_ROOT_TEST_PAYLOAD` + `S2_CASE_ROOT`，裸跑报"缺少正式载荷/测试数据目录"属环境不属缺陷）。另核对 XAML 331 条 `component/` 合并路径与磁盘一一对应，缺失的 11 条全部指向未转正的 `.pending` 样式族（`togglebuttonstyle`/`normalbuttonstyle`/`listviewcomboboxstyle`/`paramusercontroldatatemplate` 四族，实测 2071 个资源键里没有对应 `.baml`），与改名无关；`roiselectdatatemplate` 当前无消费者，属潜伏缺陷，已登记为 B2 接线前的前置条件。
同一轮查出并删掉 1 处真正的原厂程序集依赖：`…SubUI.ExportAlgorithm/ExportMVDCode.cs` 的 `[MarshalAs(..., MarshalType = "VM.PlatformSDKCS.UTF8Marshaler, VM.PlatformSDKCS, Version=1.0.0.0, …")]` 是运行时按字符串解析的类型引用（编译期不报错），且全仓 0 消费者，已删除；同目录 3 个 `.pending` 保留。另把 `App.xaml.cs:208` 的启动日志 "VM-aligned startup…" 改为中文中性描述。

**2026-11-30 命名与依赖合规核查（B2 前置，台账新增 12.5）**：
三项核查结论：① **无任何原厂 DLL 依赖或复制**——`src` 下 `using Apps.*`/`using VM.*`/`using VMControls.*`/`using HikPcUI` 命中 0；`*.csproj` 无指向 `Program Files` 或原厂程序集的 `Reference`（命中项只是 NuGet 缓存路径与相机厂商 MVS SDK 路径）；`libs/` 只有 `halcon`。所有原厂源码都是"复制进仓再改名"。
② **修 1 处运行时隐患**：`roiselectdatatemplate.xaml` 残留 `<ResourceDictionary Source="/Apps.PcUI;component/Styles/PcUIStyle.xaml" />`——编译期不报错（运行时才解析），已删除；其余 8 个合并项本来就指向我方 `SunEyeVision.Plugin.Wpf`。
③ **反编译占位前缀中性化**：XAML 里 630 处 `vm_port_0/1/2`（含 `_`/`__`/`___` 变体，分散 68 个文件）改为 `nativeNs/nativeNsA/B/C/nativeNs1/nativeNs2`，声明与使用同步替换。
边界口径：注释与文档里的原件出处（`Ported from VMControls.WPF.dll SHA256 99FFA4…`、`VM.Core.dll VmModule.PasteParam`）**必须保留**，属 AGENTS 要求的证据链；相机厂商识别字符串 `"Hikvision"`/`"Hikrobot"` 属硬件事实**不改**；标定板文案归 B9 多语言批统一中性化。
待整改（映射需确认后一次改完再构建）：`AppsColorFun`(4 引用)/`AppsXmlUi`(15)/`VisionMaster.ParamTab`(6)/`PcUi`/`PcUiControls`/`VisionUi` 目录与命名空间、图标 `ic_vm_normal/click/disable.png`。
验证：全量 `dotnet build SunEyeVision.slnx -c Release --no-restore` 0 错误；`UI.Framework` 181/181。

**2026-11-30 参数控件 pending 40→12（B2 第二批）**：
本批转正 12 个文件 / 6 组：颜色选择器三件套（`ColorPickerControlView`/`FirstItem`/`SecondItem`）、两台卡尺 ROI（`CircleCaliperROIStack`/`SectorCaliperStack`）、`ParamGroup`、`DataGridControl`。
顺带修四处：① 同程序集 xmlns 不能带 `assembly=`（`PCCommon` 的 `ColorPickerControlView`）；② 同程序集控件必须 `x:Name`（`PopupButton` 的 `Name`）；③ `frequentlystyle.xaml` 的 `BooleanControl` 前缀指向不存在的 `Interaction.ListView`（既有悬空引用，改到 `ParamTabControl`）；④ 查明 `HikCoverCircle2.MaxRadius` 只是常量 `10000.0`（`PcUI/HikPcUI.ImageView/HikCoverCircle2.xaml.cs:21`），用字面量替代即解锁两台卡尺 ROI——不必先实现整个覆盖图元控件。
剩余 12 个（6 组）改为"依赖未迁"并写明缺口：`ROIConfigControl`/`PreLoadPage` 缺 `ImageViewport`/`PresentationControls.BaseWindow`；`RoiSelecterCombine`/`ExportAlgorithm` 三件缺 `ParameterSchema`/`VmModuleTreeNode`/`IVmModule`/`VmModule`（原厂 VM.Core 类型）；`DynamicRunParamButton`/`DynamicRunParamDisplayWin` 缺 `ConfirmBaseWindow`/`DialogHandler`。
验证：全量 Release 0 错误；`UI.Framework` 181/181（本批一次）。
B2 仍未收口：转正≠接线，参数页整页与 C2 值变更联调未做；剩余 6 组需先迁对应基类/模型。

**2026-11-30 参数控件组 pending 转正（B2 首批）**：
关键事实：全仓 `.pending` 共 **417** 个——迁移件早已复制进仓但未参与编译，后续批次主要是"按依赖顺序转正 + 接线"，不是重搬。
本批：参数控件组 40 个 pending → **净转正 18**（`Box3DROIStack`/`CircleMesROIStack`/`CoordinateROIStack`/`LineCaliperROIStack`/`LineROIStack`/`MatrixCircleROIStack`/`PointROIStack`/`PasswordTextBox` 等），并修 `ColorPickerControlView` 的 `PCCommon` xmlns（同程序集不能带 `assembly=`，否则 MC3074）。
保留 24 个 pending，原因四类：① 缺覆盖图元 `HikCoverCircle2`（CircleCaliper/SectorCaliper）；② 颜色选择器静态命令链未迁（ColorPickerControlView/First/Second）；③ 依赖 `BaseWindow`/`ParamGroup`/`ExportAlgorithm`（DataGridControl/ParamGroup/PreLoadPage/EaVmTreeNode/ExportAlgorithmUtil/DynamicRunParamButton）；④ `ROIConfigControl`/`RoiSelecterCombine` 依赖未迁。
转正方法入台账 12.4：去后缀 → 同程序集 xmlns 不带 assembly → 资源路径换我方 → 构建后按"缺类型/缺静态命令"整组回退，不留半套（xaml 在、cs 缺 会报 IComponentConnector 未实现）。
验证：全量 Release 0 错误；`UI.Framework` 181/181（本批一次）。
B2 仍"迁移中"：转正只是让控件参与编译，接线（C2 值变更/C4 状态）与参数页整页验证未做。

**2026-11-30 B0 选中联动收口（已迁移可用）**：
盘点结论：C1 选中上下文已有事实载体——`MainWindowViewModel.SelectedNode`（带 `OwnsSelectedDocumentNode` 身份校验），`RefreshFormalNodeSelection` 分发到结果视图（`RefreshFormalPublishedResult`/`NotifyResultDisplayChanged`）、图像源（`RefreshFormalImageSourceSelection`）、历史结果。
修一处真缺陷：选中节点分支漏发 `NotifyResultHistoryChanged()`（只有取消选中才发），历史面板绑定 `ImageResultControl.xaml.cs:200` →PropertyChanged，导致"从 A 切到 B 时历史保留 A 的内容"。
新增 `tests/SunEyeVision.UI.Tests/Session/SelectionLinkageTests.cs` 2 条（`Scope=Framework`）：选 A→历史为 A 且事件已发、切 B→历史变化、取消→空、删除当前节点→选中失效且历史空。
验证：`UI.Framework` 181/181（+2）；本批仅一次全量界面用例。
C2/C3/C4/C5 现状：C2 有 `FieldPresentation` 值通道、C3 有画布菜单命令（CanExecute 仍分散）、C4 有 `CanEditCanvas`/`IsRunning`、C5 有 `DocumentCanvasProjection.OnChanged`/`RuntimeResultAvailable`——B0 判定"通道已具备、选中链补齐"，不重写。
帮助随选中联动：原件无证据，未接（台账已记）。
同时确立构建/测试纪律：文档零构建；单点改动只构建改动项目 + 定向用例；一批收尾才一次全量；提交后只在真报载荷假红时重建 Foundation。

**2026-11-30 节点参数复制/粘贴接入（P2 尾巴收口，已构建验证）**：
节点右键新增「复制参数/粘贴参数」，位置按原件 `NormalOperateMenu`（删除→复制→复制参数→粘贴参数→重命名→禁用→启用）。
实现：`DocumentSession.NodeParameters.cs` 新增 `CaptureNodeParameters`/`PasteNodeParameters`——快照用 `FieldSettings.Freeze` 深拷贝（避免两节点共享可变几何）；快照只取"执行参数"（`IsExecutionFieldActive`），不含显示配置；粘贴强制"同工具类型、非来源自身"，引用/变量字段保持目标原值并回报跳过数；走既有参数编辑事务（`Editing.Host.BeginEdit` → `CommitEdit`），空变更不留历史。UI：`MainWindowViewModel.CanvasClipboard.cs` 参数剪贴板（随会话切换清空）、`WorkflowCanvasControl.xaml` 两个菜单项 + `NodeContextMenu_Opened` 统一算使能。
用例：`NodeParameterPasteTests` 4 条（跨类型拒绝/自身拒绝/空变更无历史/引用保持目标原值）。
验证：全量 Release 0 错误；`WorkflowGraph` 56/56、`UI.Framework` 179/179。
保留差异（已入台账）：原件服务端 `IMVS_CopyModuleAlgParam` 的复制范围未取，我方暂不复制引用/变量。
注意：此前一次 `dotnet test` 报 2 条失败是未注入 `S2_CASE_ROOT`/`S2_PRODUCT_ROOT` 的环境问题，用验收脚本（自带注入）复跑 56/56。

**2026-11-30 落地方式定稿：整组迁移 + 五条联动通道（台账第十二节）**：
用户明确：目标是"能搬就搬的迁移"（原厂 WPF、我方 WPF），不是逐行同构验证；且联动不止单功能，还包含"选中节点 → 图像/当前结果/历史结果/帮助"这类跨控件联动，无法口述穷举，必须从代码导出通道。
定稿方案：台账新增第十二节——B 表列五条通道（C1 选中上下文、C2 值变更回调、C3 命令层、C4 状态标志、C5 集合与生命周期，均带原件行号）；A 表按 B0–B10 十一批各一行覆盖整片（B0 通道+选中闭环、B1 基础控件样式、B2 参数页组、B3 画布组、B4 结果视图组、B5 全局变量、B6 相机、B7 通讯触发、B8 进程隔离、B9 标定多语言、B10 外观与发版）。
规则：状态只有"未开始/迁移中/已迁移可用/已验收"四值；一批一格不拆细行；联动未接不算完成；不做占位；证据只用于接缝与新造部分。
量化参照（当日统计）：原厂 XAML 里 `ValueChangedCommand` 82、`ROIValueChangedCommand` 70、`DragingChangedCommand` 68、`SelectedItem` 60、`Command` 139、`IsChecked` 115——联动主轴是 C2（值变更）+ C1（选中）。
工作区当前有未提交改动：节点「复制参数/粘贴参数」（`DocumentSession.NodeParameters.cs`、`WorkflowCanvasControl` 菜单三项、`MainWindowViewModel.CanvasClipboard.cs`）——属 P2 尾巴，本批一并构建验证后提交，不留半成品。

**2026-11-30 台账新增第十节「取证地图：客户端 vs 服务端」**：
用户指出"服务端应该也在本地"，实测确认——原厂是本机 C/S：Windows 服务 `VisionMasterServer`，客户端指令通道 `tcp://127.0.0.1:5556`（`Applications\Server\ServerConfiguration.ini`），最多 64 流程；`Applications` 下递归 1162 个 dll/exe，**托管 553 / 原生 609**。服务端外壳 `ServerApp\vServerApp.exe` 是托管且只有 10 个类（ServerManager/Program/Form/Dump），真正实现在原生 `Server\PlatformManager.dll`（9 MB）与 `ModuleProxy\x64`（`ModuleFrame.dll`/`ModuleProxy.dll`/`GateWayFrame.dll`）。
客户端 → 服务端 API 面：`PublicFile\x64\VM.PlatformSDKCS.dll` 的 `ServerSDKAPI` 封装 **275** 个 `IMVS_*`，底层原生 `iMVS-6000PlatformSDK.dll` **715** 个导出；按域计数 MODULE 66 / PARAM 48 / INPUT 16 / BIND 15 / RESULT 15 / GROUP 13 / SOLUTION 13 / PROCEDURE 12 / IMAGE 9 / CAMERA 2 / MEMORY 2。
台账第十节内容：① 架构事实与二进制清单；② 服务域 → 代表 API → 客户端调用点；③ 取证路由表（画布/菜单/外观 → 客户端 WPF 已反编译；参数声明 → XML；对象模型 → `VM.Core.dll` + ilspycmd；执行/参数/结果语义 → 客户端 API 名 → 原生导出 → PlatformManager；通讯触发 → GateWay 托管；实机仅用于观感与时序）；④ 两个判例（节点菜单属客户端、PasteParam 属客户端+服务端各半）；⑤ 尚未取到的三条服务端语义（`CopyModuleAlgParam` 复制范围、执行状态传播判据、导入流程宿主）。第一节"怎么用"补一条：取证先查第十节路由图，不把"客户端查不到"当"取不到"。
本轮未改产品代码；台账编号顺延（原十、十一改为十一、十二）。

**2026-11-30 P2 ② 节点右键菜单对齐（更正一条旧结论：不需要实机）**：
旧结论"节点菜单 `Items` 构造点未取证、只能实机截图"是错的：节点菜单是 `diagramitemtemplate.xaml:821-925` 的静态 `NormalOperateMenu`（断开连接/删除/复制/复制参数/粘贴参数/重命名/禁用/启用），`DiagramPage.xaml:183` 的 `Items` 实际是空白右键的**工具箱分组**菜单。我方 `WorkflowCanvasControl.xaml:314-332` 本来就有 6 项，本批改两处：① 「断开连接」由“一次断开全部”改为原件形态的子菜单（`SubmenuOpened` 逐条列上游来源、点击删该条、无来源整项 Collapsed，证据 `diagramitemtemplate.xaml:816-832`）；② 「复制」「重命名」在节点禁用时置灰（原件 `!IsForbidden && !IsLoadFailed`）。
复制参数/粘贴参数：已用 ilspycmd 取 `VM.Core.dll`（sha256 `6dcbef2e…a4281`）的 `VmModule.PasteParam`——源/目标必须同模块类型、不能贴给自身、一次粘贴注册一个参数撤销、只复制算法参数（`mModuleManager.CopyModuleAlgParam`）、有绑定时 `UpdateSingleParamBind`；证据片段入库 `docs/07-工具逆向/decompiled/Managed/VM.Core/VmModule.PasteParam.cs`。仍缺“是否连引用/绑定一起复制”（服务端原生实现），未取证故不实现，菜单暂不出这两项。
验证：全量 Release 0 错误；UI.Framework 179/179、CanvasProjection 5/5。节点菜单为 UI 行为，未加自动化用例（子菜单依赖 ContextMenu 弹出，未测）。
附：本机服务端程序集盘点——`Applications` 下 1162 个 dll/exe，托管 553、原生 609；`Server\PlatformManager.dll` 为原生（9 MB），`ServerApp\vServerApp.exe`、`GateWay\*` 为托管，可继续用 ilspycmd/REA 静态取证，不必以实机为主。

**2026-11-30 P3 前置取证完成：5 类编辑器判定“无消费者、暂不接线”**：
取到原件派发规则 `PropertyGrid/PropertyGridUtilities.cs:60-190`（按 CLR 类型而非参数名选派发：DateTime→DateTimeUpDown、Color→ColorPicker、enum→EnumComboBox、TimeSpan→TimeSpanUpDown、Font*→FontComboBox、Guid/char→MaskedTextBox、List/ICollection→Collection、其余→TextBox/TextBlock）与 `PropertyGrid.Editors/ColorEditor.cs:6-26`，写入台账第 6.1 节。
判定：我方全部工具当前可编辑参数只有标量/取值枚举/几何/区域/图像/引用六类，**没有任何 Color/DateTime/Font/Collection 型可编辑参数**（颜色仅作结果绘制固定 `ResultDisplayColor`），5 类模板键无消费者，按 YAGNI 不提前实现；出现第一例时按 6.1 表接入（键名与控件都已就位）。P3 剩 22 类控件样式与 `colorstyle*.xaml` 色值对照未做（属外观核验，需单独排期）。

**2026-11-30 P2 ③ 剪贴板与改名撤销粒度对照完成（两处补齐、两处保留差异）**：
原件证据：`DataForUI/Clipboard.cs:16-61`（单例、先清后加、`Position` 复制锚点、`ClearByModuleName`）、`VmModuleBaseDecorator.cs:642-712`（复制）/`:733-820`（粘贴落点）、`ReNameUnRedoOperation.cs` + `UnRedo_NameData.cs` + `VmModuleBaseDecorator.cs:363-400`（改名一次一历史、禁用字符）。
对照结论：我方 `MainWindowViewModel.CanvasClipboard.cs` 与原件一致——单份剪贴板（先清后设）、复制锚点=首节点左上、Ctrl+V 落点=锚点+(100,100) 且 5px 对齐、右缘 4850（`DiagramPageWidth 5000 - 150`）夹紧、多节点保相对偏移、整次粘贴一个撤销步（原件为一次 `RootOperation{CopyModule}`）、删除来源即作废（`NodesDeleted`，原件 `ClearByModuleName`）、切换方案清空（原件 `ProjectManager.cs:460/760`）、粘贴失败不留历史（原件 `DeleteLastOperation`）。
补齐两处：① `GraphEditDraft.RenameNode` 增加原件禁用字符 `? ; . [ ] < > ( ) \`` 校验（原先只校验 1–64 字符），命中抛 `ArgumentException`，画布侧落到状态栏并取消改名；② `CopyCanvasSelection` 空选中改为静默返回 false（原件无提示；原实现会因 `selected[0]` 抛越界并写“复制节点失败：索引超出范围”）。
用例：新增 `tests/SunEyeVision.WorkflowGraph.Tests/NodeRenameTests.cs` 3 条（禁用字符全枚举+无历史、合法改名一个撤销步且可撤销重做、空名/未变更不产生历史）。
保留差异（已入台账）：单节点复制原件不写 `Position`（Ctrl+V 会落到旧锚点，判定为原件疏漏，我方按本次复制节点偏移）；运行中复制原件弹“方案执行中，无法操作，请先停止执行方案。”，我方沿用画布整体禁用（静默）。
验证：全量 Release 0 错误；WorkflowGraph 52/52、UI.Framework 179/179。
P2 剩余与阻塞：② 节点菜单统一（原件 `DiagramPage.xaml:183` 的 `Items` 构造点仍未取证）→ 需原厂实机快照；④ 防呆原因定位（原件只有模块级 `VmModule.IsReady` → “Param not Complete”，**没有“运行前拦截并定位节点”的证据**，我方 `WorkflowRunAvailability` 属更严格自有判据，暂不动）；⑤ 删 `RebindingReason`（`CandidateInputValidation.cs:72` 已注明仍由全局变量生产端写入，随 P4 变量线一起动）；⑥ 权限只读态（需用户定 R3/R4）；导入流程/Group 待实机取证。

**2026-11-30 注释框按原件对齐（P2 ①收口，创建手势与开关形态差异已消除）**：
补四处此前漏读的证据并逐项落地：`commentboxstyle.xaml:58-95`（八向缩放手柄、右键置顶/置底/删除、`Delete` 键、文本 `MaxLength=200`/`AcceptsReturn`）、`commentsetting.xaml:92-116`（面板为绘制+置顶+置底+清空）、`DiagramPage.xaml.cs:250-310`（注释层显隐默认 false；批量置顶/置底/清空先确认）、`CommentBox.cs:148-160/368-380`（进入编辑清默认文案；层级 1→不透明、0→0.3）。
改动：① 入口改为工具栏「注释」开关（`WorkflowSearchControl`，与搜索开关互斥），展开面板含绘制/置顶/置底/清空，图标用原件 `ic_note_edit`/`ic_note_drawnotebox`/`ic_note_top`/`ic_note_bottom`/`ic_清空图片`；② 创建改为画布框选（≥20×20，建成自动退出绘制），删除空白右键“添加批注”入口；③ 层级由逐层上移/下移改为原件两层语义（`SetCommentLayer`/`SetAllCommentsLayer`）并按层级给 1.0/0.3 透明度；④ 新增八向缩放（松手提交、最小 20×20）；⑤ 注释层默认隐藏；⑥ 单条右键改为置顶/置底/删除，补 `Delete` 键删除。
顺带修两个真缺陷：批注变更不进变更集（撤销后画布不刷新）→ 新增 `WorkflowChangedAspect.Comments` 并在 `DocumentCanvasProjection.OnChanged` 重建批注集合，纯批注变更不失效执行计划；拖动预览对 `Border` 设 `Canvas.Left` 无效 → 改 `RenderTransform` 预览 + 松手提交。
另修测试工程编译：`SunEyeVision.CanvasProjection.Tests` 只链接 `DocumentCanvasProjection.cs`，补链 `CanvasCommentProjection.cs`（否则该工程自注释功能落地起就编不过，此前 `--no-build` 读到的是旧程序集）。
验证：`WorkflowGraph` 49/49、`UI.Framework` 179/179、`CanvasProjection` 5/5、`ShellLayout` 5/5、`Persistence` 66/66；全量 Release 构建 0 错误。台账第 8 节重写为“已按原件对齐”并列出仍保留的四项差异（框外观、文本框自适应高度、层级持久化、原件撤销粒度未取证）。
未验：真机界面观感与鼠标手势（框选阈值、缩放、右键、Delete）未做人工操作验收；`Application.Transactions` 控制台场景（非 17 组矩阵内）在基线上即失败于“失败创建不得消耗序号”，与本批无关。

**2026-11-29 注释框交互完成（创建手势与原件不同，已列为待对齐）**：
批注接入 `GraphState` 快照与 `GraphEditDraft`（AddComment/MoveComment/SetCommentText/DeleteComment/RaiseComment/LowerComment），与节点共用 `CommitGraphEdit` 与历史，可撤销重做。修两处：`GraphState.Apply` 按 Name 复用实例（否则历史比对失配、撤销被拒）；`MatchesCurrent` 批注按 Name 而非引用比对（新增时快照无实例）。
画布：新增 `CanvasCommentProjection` + `WorkflowCanvasControl.Comments.cs` + XAML 批注层（绑定 `DocumentCanvas.Comments`）；拖动松手提交、双击编辑（Esc 取消/Enter 与失焦提交）、右键上移/下移/删除；右键菜单「添加批注」按点击位置创建 180×60，默认文案“请填写注释内容”。
验证：WorkflowGraph 47/47（新增 2 条：增删改移动撤销重做、同名拒绝）；Persistence 66/66；UI 构建 0 错误。
待对齐（不计为已同构）：原件是“批注开关 + 画布框选（≥20×20）创建”，我方为右键点击创建默认尺寸，且未做右上角批注开关。

**2026-11-29 注释框数据层完成（画布交互未做）**：
领域 `WorkflowComment`（Name/Text/X/Y/Width/Height/ZIndex，Name 为画布内身份，对齐原件 `VMCommentInfo`）与 `WorkflowDefinition.Comments`；`SolutionDocumentWriter` 写 `Comments` 数组、`SolutionDocumentReader.ReadComment` 读并校验宽高为正；`SolutionDocumentValidator` 允许 `Comments` 成员；`SolutionFormatPolicy.Current` 7→8（5–8 可读，缺数组按空集合）；`SolutionDefinition.SchemaVersion` 默认 8；`DocumentSessionManager.Persistence` 映射进领域。
用例：新增 `Canvas_comments_round_trip_and_files_without_comments_read_as_empty`；`Versions_outside_the_readable_range_are_rejected` 越界值改 9、可读范围补 7/8。Persistence 66/66，UI 构建 0 错误。
未做：画布「批注」开关、框选创建、拖动、双击编辑、删除/上下移，以及编辑事务与撤销集成。

**2026-11-29 注释框设计入档（实施未开始，避免半成品）**：
原件行为已取齐：入口是画布右上角「批注」开关 `CommentSetting`（`ZoomArea.xaml:104`，`ToolTip=Lang_ReMark`，与搜索开关互斥），双向绑 `IsEditComment`/`IsCommentSetShow`；打开后框选创建，宽高需达 `CommentBox.MinWidth/MinHeight`，创建后自动退出模式（`ItemsPage.cs:630-641`）；字段 `Name/Text/Width/Height/ZIndex/OriginPoint`（`CommentBox.cs:291-303`）；拖动结束回写（`:317-322`）；`VmCommentDecorator` 提供上移/下移/删除，`Delete` 键绑删除（`commentboxstyle.xaml:91`）；注释归属流程并随方案保存。
实施范围（一条完整链）：领域 `WorkflowDefinition.Comments` + 读写与 `schemaVersion` 7→8 迁移 + 画布交互（开关/框选创建/拖动/双击编辑/删除/上下移）+ 用例（迁移、往返、编辑事务）。
本轮只写设计不改代码：该功能必须同时动领域、持久化格式、迁移与画布交互，拆开做会留下不可用半成品。
另注：`ImportProcess_Click` 证据不足（`ItemsPage.cs:540-560` 只抛 `OnImportProcess`，宿主实现未反编译），只能实机取证。

**2026-11-29 P2 更正：模块搜索早已实现，上一轮判定有误**：
核实现链路：`WorkflowCanvasControl.Clipboard.cs:16-17` 右键“模块搜索”项 → `MainWindowViewModel.RequestWorkflowSearch()`（`MainWindowViewModel.WorkflowSearch.cs:11`）→ `ShellWorkspaceControl.xaml.cs:90` 订阅 → `WorkflowSearchControl.BeginSearch`（搜索框+结果列表+ID 搜索）→ `NavigateSearchResult` 定位并滚动到节点；Ctrl+F 在 `GroupSelection.cs:150-152`，且“有选中节点时 Ctrl+F 切到节点禁用”与原厂 `ItemsPage.cs:444-446` 一致。台账 P2 表与变更记录已更正。
导入流程/Group 证据不足：`ItemsPage.cs:540-560` 只抛 `OnImportProcess` 事件，宿主实现不在已反编译程序集内（`HostShell` 无处理器），只能实机取证，不按源码实施。
P2 剩余排序：① 注释框（证据齐，需加方案字段 + `schemaVersion` 迁移）→ ② 节点菜单统一（`Items` 构造点未取证）→ ③ 剪贴板/改名撤销粒度 → ④ 防呆原因定位 → ⑤ 删 `RebindingReason` → ⑥ 权限只读态（需定性）。

**2026-11-29 P2 取证完成：画布菜单 / 快捷键 / 注释框 / 模块搜索**：
原件画布右键菜单 6 项：粘贴、导入 Group（远程/本地）、模块搜索（`DiagramPage.xaml:113` `SearchModule_Click`）、导入流程（远程/本地）；节点子菜单是动态绑定 `Items`（`:183`，构造点未找到，待取证）。我方只有粘贴（`Clipboard.cs:12`）、删除/复制（`GroupSelection.cs:69-70`）、连线删除（`WireEditing.cs:60`）。缺口：模块搜索、导入流程、导入 Group；远程导入属 C/S，已定单机（R4 不做）。
快捷键：原件 XAML 仅 `Delete`（注释框 `commentboxstyle.xaml:91`、连线 `Connection.xaml:4`）与代码内 `Ctrl+C`（`HikROIBase.cs:125`）；我方 `MainWindow.xaml.cs:237-249` 已含 Ctrl+N/O/S、F5/Shift+F5、F1、Pause、Ctrl+Z/Y、Delete，更完整。
注释框：`CommentBox : Control`（拖拽/编辑/最小尺寸）、`CommentSetting`、`VmCommentDecorator`（上移/下移/删除），我方零命中；涉及方案字段与迁移。
模块搜索：`SearchDryPopup : Control`（搜索框+清空+结果列表+流程下拉）+`SearchPopupModel`，我方只有模型且零引用，可直接接线。
P2 实施顺序：① 模块搜索接线 → ② 导入流程/Group → ③ 注释框（含持久化与 schema 迁移）→ ④ 节点菜单统一（等 Items 构造点取证）。

**2026-11-29 P1 收尾：结果行高亮按原厂只染 rect + highLightEnable**：
改动：`ResultGraphicAppearance` 新增 `HighLightEnabled`（默认 true，对应原件 Display.xml 的 `highLightEnable`）；`ResultRowProjection` 行携带该开关；UI 只在 rect 上使用选中色（圆/线/质心/内接矩形/贯穿线保持 OK/NG，取消此前的 +1/max(3) 加粗与全形状染色）。索引仍用 element-id（我方行身份唯一，判 R2 等价），`HighLightIndex` 未建模。
验证：`ResultRowProjectionTests` 8/8（新增 1 条）、`Scope=Framework` 179/179、UI 构建 0 错误。
P1 四项已全部落地（显隐、判据、SelectedROI 判 R2、高亮）；整批尚未跑完整矩阵，等后续与 P2 一起或在阶段节点统一跑。

**2026-11-29 P1 第一步落地：ROI 显隐随调试窗 + 可绘制判据**：
改动：`NodeRoiEditingService.Sync(node, editingVisible)` 增加窗口可见性入参；新增 `NativeResultViewport.SetResidentRoiVisible(bool)`（无交互会话时按 `IsOpenParams && IsCanDrawROI` 切 `ROIVisible/ROIHitTestVisible`，ROIList 常驻不拆）；`NotifyParameterWindowStateChanged` 在窗口开合点重算；`SyncNodeRoiEditing()` 传 `IsDebugWindowOpen`。
可绘制判据：图像非空 + 该节点在 `DocumentSession.GetWorkflowRunAvailability` 中无自身阻塞项（结构类阻塞不带节点身份，不阻止绘制）。
F2-04 改判 R2 载体差异：我方“一组一个 `NativeRoiEditor` 实例”（`NativeRoiEditor.cs:50` 按 `pending.Group` 隔离），与原厂“多 ROISelecter 互斥当前项”效果等价，不改造。
验证：`UI` 构建 0 错误；新增用例 `Resident_roi_is_hidden_until_the_debug_window_opens_and_hidden_again_after_it_closes` 通过；`Scope=Framework` 178/178（原 177）。P1 剩余：F2-07 行高亮规则（只 rect + 行序号 + `HighLightIndex` + `highLightEnable`）。

**2026-11-29 P0 闭合：F10 待确认定性 + F6 313 参数模型对照完成**：
F10 的 20 条待确认全部定性：14 条属原厂内部/交互实现类（`AngleBorder : Decorator`、`CircleArea/RectangleArea/SpinArea : UserControl, IArea`、`ROIContainer : Canvas, IRoiOwner`、`ShapeParameter` 及子类、`BarItemInfo/BarItemenum`、`CrossLine`、`IGetImageView`、`ImageLockData`、`RoiUIType`、`EnumPlacement`）不需迁移；6 条已承接（`Rubber2`→`Rubber`、`SelectionService` 同名、`HikColors`→`InteractionColors/OriginalThemeResources`、`HikCross/HikShowCross`→`CrosshairSettings` 系列、`ImageViewController`→`ImageSourceStrip`）；新增真缺 0。
F6 的 313 个参数模型对照完成：通用控件约 100 个已族级覆盖；54 个 Operation 属撤销实现类（对 `DocumentHistoryCoordinator`）、93 个属模块专用（归 F8）；唯一确定的接线缺口是 **Color 模板键**（控件 `AdvancedColorPickerDialog` 已在），其余差异集中在 ROI 形状与 9 个 Selecter 的逐类形态。
P0 三块（F10 86 条、F3 78 类型、F6 313 模型）全部完成，可进入 P1。

**2026-11-29 P0 进展：F10 86 条判定 + F3 78 类型映射完成**：
三项附加功能按用户决定记为未实现（方案版本历史、方案模板、全局脚本/脚本工具），不排期。
F10：86 条分四类——改名/等价承接约 30（`ImageViewBox` 52 处、`ThemeMessageDialog` 18、`HistogramSingle` 3、`RoiCaliperBoxes`、`RoiDocumentValue` 等）、载体不同 20（ROI 参数对象统一由 `RoiDocumentValue` 承载）、真缺 18、待确认约 20（多为原厂内部实现类）。
真缺 18 项：椭圆/折线/多线 ROI（`RoiDocumentValue.cs:9` 只允许矩形/扇环/多边形）、覆盖图元族 6 个（`HikCover`/`CoverCircle`/`CoverCircle2`/`CoverHollow`/`DoubleCover`/`QuadraCover`，全仓“遮挡”零命中）、圆测量/索引点/十字/十字形/XY/贴图/路径 7、注释框与搜索弹窗接线 2。
F3：矩形/扇环/多边形（≤32 顶点）/三种卡尺已支持；圆、椭圆、线、点、折线、圆角矩形与整族 `Normalized*` 不支持。
P0 剩余：F6 的 313 参数模型逐类对照 + 20 条待确认定性。

**2026-11-29 决策落地 + 一处事实纠正（脚本/版本/模板均未实现）**：
R4 决策：部署形态 **只做单机**（用户确认）；模块进程隔离 **要做**，按原厂行为但不照抄实现——原厂 `ModuleProxy` 承载 MVD/MIL＋Python 3.7＋图像临时目录（`ModuleProxyConfiguration.ini`：`PreLoadOption`、`InitMilOption`、`ImageTempPath`、`HistoryResultCount*`），属 R1 底座，我方等价做法为“工具宿主子进程＋共享内存传图”。
事实纠正：全局脚本不能记为“有 `tools/SunEyeVision.Tool.Script`”——该工程已在 `a5402f4a9` 退场删除；`ScriptEditorCore` 无任何消费者；`ShellMenuCatalog.cs:50` 菜单项写着“脚本：功能尚未接入”。方案版本历史（全仓只有编辑撤销重做 `DocumentHistoryCoordinator`）与方案模板（`Plugin.TemplateStudio` 是模板匹配工具的模板配置）同样零实现，三项均待用户重新确认。
P5 卡（#49）改为“实施模块进程隔离”，其余四项按未实现登记。

**2026-11-29 实施计划定稿：按大区块分 8 批，任务列表已重排**：
台账新增第十节（`docs/09-现行文档/原厂框架能力与差异台账.html`）。分块原则：一块 = 一个能独立验收的能力区域，从取证到代码到用例一次做完，不按单个控件切。
P0 差异底账闭合（F10 86 条判定 + F3 78 映射 + F6 313 参数模型，只读不改码）→ P1 结果视图与 ROI 交互（ROI 显隐随调试窗、IsCanDrawROI、SelectedROI 互斥、行高亮只 rect、选中重取重绘；证据已齐）→ P2 节点操作与运行入口（CommentBox、搜索弹窗接线、右键/快捷键/双击时序、剪贴板与改名撤销、防呆原因、删 RebindingReason、权限只读态）→ P3 参数页编辑器接线与样式（5 类模板键 + 真缺控件 + 22 类样式色值）→ P4 触发与设备（需授权）→ P5 宿主外围定性（需 R4 决策）→ P6 标定与语言 → P7 整体验收与发版。
卡务整理：旧卡 #40（C 批）、#42（E 批）、#37（B1 并发）、#23（防呆）、#11（RebindingReason）均并入新批次后关闭，未静默丢弃；#39（B3）确认完成。新卡 #44–#51，其中 P2/P3/P6 依赖 P0，P7 硬依赖 P1–P3（P4–P6 未授权项按未实现计入交付清单）。

**2026-11-29 完成度自评：差异分析未做完，台账已更新到位**：
台账第九节如实标注十四族完成度——逐方法完成 1 族（F2 结果视图）、族级或结构级 7 族（F1/F3/F4/F5/F6/F7/F8）、仅清单 3 族（F12/F13/F14）、确认缺失 1 族（F9 权限）、部分完成 2 族（F10/F11）。
本轮补做 F10 控件库机械化对照：原厂控件库（Controls 289 + PcUi 162 + BaseControls 133 文件）574 个类型，我方 `src/Plugin.Wpf` 1103 个类型，同名 488、原厂有我方无同名 86、我方有原厂无同名 615。86 条按四类归并：ROI 编辑参数对象 20、Hik 图元/交互件 40、按钮族 10、其他内部件 16；抽查直/圆卡尺、直方图、橡皮筋我方有承接，`ImageViewViewController`/`ROIContainer`/`ShapeParameter`/`RoiUIType` 零命中待判定。已写明“同名缺失 ≠ 缺口”（改名承接会落进差集）。
剩余待办已排序：P0 F10 的 86 条逐项判定 + F3 的 78 类型映射表；P1 F11 剩余三块（全局触发/通讯/全局变量）+ F6 的 313 参数模型；P2 F12/F13/F14 与交互时序族。

**2026-11-29 差异合理性判定（R1–R4）+ 相机管理器多厂商结论**：
台账新增第八节。判定口径：先答三问（是否改用户可观察行为 / 是否由底座替换引起 / 是否产品目标不同），再归四类——R1 底座（C++·自研 ↔ .NET·HALCON/OpenCV，合理）、R2 载体（模块 DLL+名白名单 ↔ 工具工程+适配器注册，合理但需接缝等价证明）、R3 行为（必须对齐）、R4 产品决策（需用户确认）。
逐项定性要点：模块代理进程与“上游失败/禁用如何标下游”判 **R3**（可观察差异，不能归因技术栈）；C/S ↔ 单机部署判 **R4**；应用模板、全局脚本、搜索弹窗（类存在零引用）、注释框判 **R3**；Group 暂停为已决策 R4；我方自造宿主基建（健康快照/租约/结果行投影）判 R1/R2。
相机管理器取证（①级）：原厂靠 XML 清单发现相机模块（`CameraDeviceTypeHelper.cs:16/29`，`ModuleType==6`，调用点 `AddDeviceType.xaml.cs:60`、`GlobalCameraManager.cs:339`），厂商是独立模块（`ImageCollectHikModu`/`ImageCollectDalsaModu`/`ImageCollectIKModu`/`ImageCollectModu`），但 `FilterCameraModule` 是写死白名单（`GlobalCameraManager.cs:481-500`）且有按名特判（IK 读注册表 `:35`、3D 不显示 `:43`）。我方为 `ICameraAdapterFactory` 注册（`IndustrialCameraAdapterFactory.cs:22-27`，当前仅海康+仿真）。结论：多厂商属合理差异，但原厂白名单写法不可照搬；落地需三件套——厂商能力矩阵、每厂商 factory+参数映射、设备身份与方案持久化。

**2026-11-29 原厂框架对照：F2 逐类取证 + 未核项核完 + 全量盘点“尚未对比”**：
台账已迁到现行层唯一真源 `docs/09-现行文档/原厂框架能力与差异台账.html`（旧 `05-框架架构/.../框架层通用能力清单与证据台账` 已被取代，状态列不得当现状）。
F2 结果视图逐方法读过（`ModuleResultView.xaml/.cs`、`ModuleDisplayDecorator.cs`、`ROISelecterHolder.cs`），判定三条不一致：ROI 显隐应随调试窗（`ModuleResultView.xaml.cs:2250-2271` 关窗即 `ROIVisible=false`）、缺可画判据 `IsCanDrawROI`（`ModuleDisplayDecorator.cs:445-470`）、行高亮只作用 rect 且按行序号 + `HighLightIndex` + `highLightEnable`（`ModuleResultView.xaml.cs:1786-1822`）。
未核项已核完：`SelectedROI` 产生规则（`AlgorithmTabRoot.cs:162-175` + `ROISelecter.cs:930-957`，同根互斥）、F1 五类型（只缺 `CommentBox`）、F4 编辑器（控件在、模板键缺）、F6 族级对应、F7 ROI Stack 已迁、displayType 全表（161 模块：默认矩形 139 + 9 类特殊 22）、78 个 ROI 类型归类、F8 Control 为模块专用参数模型。
本轮新增“尚未对比”盘点（台账第七节）：A 类 8 个完全未对比子系统（ModuleProxy 模块代理进程、Server/PlatformManager 执行服务端、GateWay 网关、应用模板、VersionControl、GlobalScript、标定引导、多语言/帮助）；B 类 9 个族内漏项（`SearchPopupModel` 有类零引用、`CommentBox` 零命中、剪贴板语义、改名撤销粒度、历史图像列表、Group、透明度、外部拖拽 ExternServer、TimeDialog 定时对话框）；C 类 4 项方法空白（2,540 个原生 dll 未纳入对比、161 模块无覆盖表、交互时序、方案二进制字段）。能力地图补 F10 控件库与主题、F11 全局触发/相机/通讯/变量、F12 标定引导、F13 宿主外围子系统、F14 多语言与帮助。
结论口径：这些只登记“未对比”，不下“缺/不缺”判定；A 类须先按“是否属框架层职责”逐项定性。

**2026-11-29 方法纠正：历史台账的状态列不能当现状，登记表已降级**：
问题：上一版差异登记表把历史台账（`docs/05-框架架构/2026/11/29/框架层通用能力清单与证据台账-20261129-140932.html`）"我方现状"列里的 24 项直接写成"已同构"，本轮并没有逐项对当前代码复核。`docs/01-06` 是历史层，状态可能早于之后的实现改动（该台账自身就与当前代码冲突：CAP-28/24/33/16 都已被后续提交关闭）。
纠正：该 24 项全部降级为「台账登记 · 待复核」；登记表只保留本轮真正打开文件核过的 5 组（`ItemsPage.cs:582-592`、`ModuleResultView.xaml:142`+`.cs:2147-2159`、`VmConnectionDecorator.cs:195-203`、`ModuleResultView.xaml:123-128/150-154`、`ModuleDisplayDecorator.cs:512`+`ParamsConfigWithRenderControlBase.xaml.cs:260`）；并把一句本轮未核的表述（"我方两侧各自读方案文档"）改成"结果视图侧已核、参数页侧待核"。
定规（写入文档）：现状只能从**当前代码、当前测试、当前提交**得出；历史文档只作线索索引，引用前当轮复核并记提交号；原厂证据只能来自反编译源码或原厂配置原文。判"已同构"必须三要素齐全：原厂证据行 + 当前实现行 + 用例名。

**2026-11-29 自造项审计第一版 + 证据随码门禁脚本**：
《框架架构总览》新增「框架层与原厂差异登记表」，按四类登记，只写能指出证据行或明确标未审的条目：
B 类（本该迁移却自造，需改）：① 可编辑 ROI 的驱动源——原厂绘制类型/状态/加 ROI 命令全部来自 `AlgorithmItems.SelectedROI`（`ModuleResultView.xaml:123-128/150-154`，`DrawROIType` 为 TwoWay），我方是"选中节点即常驻可编辑"（`NodeRoiEditingService.cs:31-70`）；② 断线后的 `RebindingReason`——原厂 `DeleteConnection` 只 `source.NextModules.Remove(target)`（`VmConnectionDecorator.cs:195-203`），不碰参数；③ 并发上限 `Math.Min(4,CPU-1)`（`WorkflowExecutionEngine.cs:110`）无原厂证据；④ 参数页与结果视图的 ROI 数据原厂是同一批集合引用（`ModuleDisplayDecorator.cs:512` + `ParamsConfigWithRenderControlBase.xaml.cs:260`），我方各自读文档。
A 类（宿主基建，可接受须登记）：健康快照、`ResultRowProjection` 分层、资源租约模型、验收脚本与夹具。
C 类（语义对齐、类型自造）：`WorkflowRunAvailability`、`DocumentContinuousRun`、`ResultGeometryRole` 枚举。
D 类（未完成/未取证，不得计入已同构）：CAP-33 剩余几何、CAP-37/41/42/43/45/46 待取证、CAP-47 窗内连续执行缺失、CAP-48 双通道未收敛、CAP-16/17 操作级回归未做、CAP-03/04 displayType 未全量对照。
新增门禁脚本 `scripts/verification/Assert-EvidenceCitations.ps1`：扫 `src/tools/tests` 下 `.cs/.xaml`，出现「按原厂/与原件一致/原厂就是这样/和 VM 一样/原厂同构/原厂同义」却没有 `文件:行号` 出处即退出码 1。全仓试跑：**20 个文件命中存量违规**（列表见脚本输出），**尚未挂进 `Run-FrameworkAcceptance.ps1`**——先清理存量再挂，否则矩阵会假红。
审计边界如实：48 项中本轮逐项核过证据侧约三分之一，其余沿用台账登记并标"未审"，不冒充已核对。
验证：仅文档与脚本，未动产品代码；脚本全仓试跑退出码 1（预期，存量 20 处）。

**2026-11-29 E 推进：12 条端到端场景矩阵 + 交付清单入档；补一条运行态归零回归**：
新增 `tests/SunEyeVision.Execution.Tests/RuntimeLifecycleReleaseTests.cs`（场景 7 的自动化部分）：同一节点连跑 3 轮，每轮结束断言批次/引擎/执行服务器/执行请求四个存活计数回到运行前基线——有泄漏就会单调增长，这是"跑久了变慢、关不掉"的第一现场。同时把 `SunEyeVision.Execution.Tests` 置为串行（`TestAssembly.cs`，附原因）：存活计数是进程级静态量，并行跑会让"回到基线"随机失败。
`RuntimeLifecycleProbe` 补齐 `ActiveEngines`/`ActiveSessions`/`ActiveResultOwners`/`ActiveExecutionServers` 四个类型化读数（原来只有批次与执行请求）。
《框架架构总览》新增「整体验收矩阵与交付清单（E）」：12 条场景逐条标注自动化覆盖与判定（1/2/3/4/5/6/7/8/10/11/12 自动通过，唯 2/3/5/7/8/11 的界面观感与手感待人工；9 复制流程不继承运行值只有探针级证据，**未进矩阵**，如实标"部分"）。交付清单三分：已交付（有自动化证据）/ 未实现（已登记：全局变量、相机、通讯、位置修正与基准运行点、轮廓点、D-3 实机计时、双宿主实测）/ 未验（界面观感、长稳、真机）。
**版本收口未执行**：发版会改 `version.json` 真源并产生 tag，需用户明确确认后按 rule-022 与《版本发布》SOP 执行（Pack-Release -AutoVersion → 全量 Release → 打包 → 清单 → tag → CHANGELOG）。
验证：`Run-FrameworkAcceptance.ps1` 完整跑 **17 组 0 失败，合计 1278 项**（Execution 33→34）。


**2026-11-29 D 完成：统一运行健康快照 + 日志字段规范**：
目标：现场不接调试器也能回答"现在健康吗 / 为什么慢"，因此只固定一条结构化健康行，并规定字段口径。
新增 `src/Plugin.Runtime/Diagnostics/RuntimeHealthRecorder.cs`：`RecordRun(success,ms)` / `RecordCancelledRun(ms)` / `RecordResultDisplay(ms)` + `Snapshot()`（不可变记录）+ `Format()`（单行、字段顺序固定、数值不变文化保留 3 位）；非法耗时（NaN/负数）直接抛，不静默吞。
三个写入点各自只写自己测到的量，互不推断：
① `ExecutionServer.RunAsync`（唯一执行请求入口）记批次成败与耗时——成功清零连续失败、失败累计失败率（有界窗口 50）、取消单独计数不算失败；一次请求只记一次，引擎内部不重复统计；
② `ResultWorkspacePresenter.RefreshResultDisplay` 在 `finally` 里记结果显示准备耗时（含异常与空结果路径）；
③ 存活批次/执行请求数直接读既有 `RuntimeLifecycleProbe`（新增两个类型化属性，没有新造计数器）。
日志行形如 `event=runtime-health at=… runs=… failed=… cancelled=… consecutive-failures=… failure-rate=… last-run-ms=… max-run-ms=… last-display-ms=… active-batches=… active-execution-requests=…`；节流：成功时 10 秒最多一行，**失败强制写**，避免连续运行每轮刷屏又盖住故障。
**不做（如实）**：渲染各阶段耗时**不并入**健康快照——那段计时在 `Plugin.Wpf` 内部，而 `Plugin.Wpf` 不依赖 `Plugin.Runtime`；为凑指标改分层等于让控件库反向依赖运行态。渲染耗时仍由 `result-render-timing.log` 的 `stage=…elapsedMs=…` 记录，文档里把两处口径写清。
用例：`tests/SunEyeVision.Execution.Tests/RuntimeHealthRecorderTests.cs`（6 条：连续失败与恢复、有界窗口失败率、取消不算失败、显示耗时、日志字段顺序、非法耗时拒绝）。
验证：`Run-FrameworkAcceptance.ps1` 完整跑（Foundation 重建 + 全量 Release 构建）**17 组 0 失败，合计 1277 项**（Execution 27→33）。
未验：健康行在真实连续运行中的落盘频率与可读性（需跑一次实机连续运行看日志）。


**2026-11-29 C2-2 第一步完成：贯穿线接入（C2-1 投影 + 绘制层接线）**：
取证（①源码行号）：`IMVSLineFindModuDisplay.xml:34` 声明 `Through Line` 为与「Line Result」平级的独立显示项（`Type="line"`、ok `#66ff00`、ng `#ff0000`、linewidth 2、**IsDisplay="false"** 默认闭眼）；`:36-43` 表明端点**复用** `LineStartPointX/Y`、`LineEndPointX/Y`（与 `:18` 的 Line Result 同一组映射）；`:48` 的 `IsThroughLine=true` 是"延长到图像边界"的开关。
绘制语义：`HikImageView.xaml.cs:3439-3455` 在 `IsThroughLine` 时调 `CalBoderPoint`（`:3664-3746`：端点重合退化为原端点；垂直线取 (x,0)-(x,H)；水平线取 (0,y)-(W,y)；斜线求四边交点后按「左→右→上→下」取前两个有效点）。
我方断点（已修）：绘制层 `LineShape.CalBoderPoint` 早已按原厂端口进来，但适配层把 `IsThroughLine` **硬编码为 false**——契约字段在、渲染能力在、链路没接线（正是"契约有类型≠链路生效"那类缺陷）。
改动：① `ResultDisplayAppearance` 增 `ThroughLine` 槽位（样式独立、默认闭眼）；② `ResultRowProjectionReader` 在「线结果闭眼但贯穿线睁眼」时仍解出直线端点；③ `NativeGeometryOverlay` 增 `ThroughLine` 标记，`NativeShapeProjection` 透传到 `ILine`，非直线几何带该标记直接抛「贯穿线只支持直线几何。」；④ 直线查找 `Capture` 把 `Style(ThroughLine)` 填进槽位；⑤ UI 用该样式单独画一条贯穿覆盖层。
用例：`ResultRowProjectionTests`（+1：只勾贯穿线仍投影出直线）、`ThroughLineRenderingTests`（3 条：标记到 ILine、普通线不延长、非直线拒绝）。
验证：`Run-FrameworkAcceptance.ps1` 完整跑（Foundation 重建 + 全量 Release 构建）**17 组 0 失败，合计 1271 项**（WorkflowGraph 45、UI.Framework 177）。
未做（如实）：基准点/运行点仍不绘制——原厂映射 `OutputFixtureInitPointX/Y`、`OutputFixtureRunPointX/Y`（`IMVSLineFindModu.xml:170-180`，`Visible=false` 的隐藏输出），我方工具尚未产出位置修正输出（`LineFindSchema` 已注明为未实现项，不用假数值补齐）。
未验：真实图像上「贯穿线」眼睛打开后的延展观感与含标签/箭头形态，需界面人工确认（本次不涉及标签与箭头：`NeedLabel="false"`、Tips 在原厂被注释）。


**2026-11-29 「删除流程导致其它流程节点消失」复现结论：模型层不成立**：
按用户描述写了回归用例 `tests/SunEyeVision.WorkflowGraph.Tests/RootWorkflowDeletionTests.cs`（2 条）：两条互不引用的根流程各自建节点与连线 → 删除流程2 → 断言流程1 的节点身份/数量与连线原样保留；再撤销删除 → 断言只恢复流程2 自身的图，流程1 不变。
**结果：两条均一次通过**（`WorkflowGraph` 45/45）。即文档/图模型层（`DocumentSession` + `RootWorkflowCollectionEditDraft.Remove` + 引用作用域）不串扰；节点删除按各自流程的 `Nodes` 集合进行，流程身份由 `Guid.NewGuid()` 生成、`OwnsRoot` 用 `ReferenceEquals`。
**未证实**：该现象若在真实界面仍可复现，落点在 UI 页签/画布绑定层（`WorkflowTabControlViewModel.ReconcileDocumentTabs` 按 root 实例复用页签、`WorkflowTabViewModel.BindDocumentCanvas` 绑定各自流程）——需要实机复现，自动化拖放建节点成本高，交人工按原路径重试一次即可定位。

**2026-11-29 C2-1 完成：结果行投影下沉到框架层（GAP-03 部分关闭）**：
改了什么：新增 `src/Plugin.Runtime/Results/ResultRowProjection.cs`——`ResultRowProjectionReader.Project(rows, descriptor, appearance, stillCurrent)` 一次产出每行「身份 + 判定 + 矩形四件套标量 / 圆 / 直线 / 质心 / 内接矩形」，并把原来只有 UI 在做的三件判定搬进来：身份重复抛「结果显示对象身份重复。」、声明了圆/直线但该行没有抛「主图形缺少已声明的圆几何。/…直线几何。」、内接矩形形状不符抛「内接矩形不是有效的有向矩形。」；显示项不可见时**不解析**对应成员（与原实现同义：关掉显示就不因缺值报错）。
UI 侧（`src/UI/Services/Images/ResultWorkspacePresenter.Display.cs`）只保留「取投影 → 画」：OK/NG 色、选中 `#FFFF00`、线宽、`receipt.Frame`/`receipt.Coordinates` 坐标域重声明仍在 UI——这些是宿主绘制策略，声明里没有，故不下沉。风险项已守住：选中按发布 element-id（`row.Identity`），不因覆盖层帧不同而丢；"声明与实际不符"照旧抛，未被吞成空图元。
新增用例 `tests/SunEyeVision.UI.Tests/ResultRowProjectionTests.cs`（`Scope=Framework`，6 条）。
验证：`Run-FrameworkAcceptance.ps1` 完整跑（Foundation 重建 + 全量 Release 构建）**17 组 0 失败**，合计 **1265 项**（UI.Framework 167→173）。
未做：贯穿线/基准点/运行点尚未接入投影（C2-2，依赖位置修正计算与直线查找 `display.through-line` 显示行）。（后记：贯穿线已于同日接入，见顶部 C2-2 条目；基准点/运行点仍为未做。）
未验：真实图像上的覆盖层观感（颜色/线宽/选中）需界面人工确认——本次只搬语义，绘制参数一行未改。


**2026-11-29 B3 收口：原厂参数页无"确定/取消"，关窗语义按即时生效对齐**：
取证范围与结果：① `grep "确定"/"取消"` 全反编译树**无字面量命中**（文案走 `zh-cn.xaml` 键，非硬编码）；② `XmlParser/Apps.XmlParser.ParamTab/` 宿主目录（`AlgorithmTabRoot.cs` 等）与 `ModuleControls` **无 `CancelCommand`/`RevertCommand`/取消编辑**；③ 唯一的 `确定|取消` 命中在 `FormatModuleControl/Format.cs`，属格式化对话框，不是模块参数页。
结论（证据等级：②配置/源码缺失 + ③行为推断，**不是①级正向引用**）：原厂模块参数是**改即生效**，参数页没有"未确定即丢弃"。我方 `TryCommitBeforeClose`（关窗提交、失败不阻断）在可观察行为上与之一致，因此**不改**关窗策略；如后续取到参数页截图证实存在取消语义，再按证据调整。
B3 状态：单实例、关窗提交、单击拦截按节点判定（`8139b0105`）均已完成；`IsOpenParams` 用"选中节点 + 窗口打开"等价派生。**B3 收口**。

**2026-11-29 B3 推进：参数窗单击拦截改为按节点判定（对齐原厂 IsOpenParams）**：
原厂 `DiagramItem.OnPreviewMouseLeftButtonDown`（`DiagramItem.xaml.cs:471-484`）判据是**该节点自己的** `IsOpenParams`：窗开着时只吞这个节点的单击（`e.Handled=true`），双击仍切换选中，`Tag is Button` 的子元素仍可点。
我方原用全局 `IsDebugWindowOpen`，导致参数窗开着时**连其它节点的单击也被吞掉**（用户点别的节点没反应，必须先双击）。改为 `IsDebugWindowOpen && ReferenceEquals(SelectedNode, node.Definition)`——不新增冗余状态，且与"打开即选中、双击换节点会换选中"的现有链路一致。
验证：`SunEyeVision.UI` 构建 0 错误；`Scope=Framework` **167/167**。**未验**：真实鼠标单击/双击手感（需界面人工验证）。
`IsOpenParams` 本身未物化成节点属性——当前用"选中节点 + 窗口打开"等价派生，避免同一状态两处存真。

**2026-11-29 矩阵全绿：最后 1 条用例修复（探针补模板键 + 测试串行化）**：
根因（已证实）：① `PresentationProbeDefinition` 的 `setting` 字段没有声明 `DisplayType`，`DeclaredFieldTemplateRegistry` 按"声明错误即失败"抛"未声明参数行模板键"——产品行为正确，错的是测试夹具的声明不完整；② 本测试项目各用例各起 STA 线程并行执行，而 WPF 主题字典缓存按程序集进程级共享，第二个 UI 线程实例化主题控件必抛跨线程异常。
修法（只改测试，不动产品断言）：① 探针声明 `displayType: DeclaredFieldTemplateKey.Integer`（原厂 `DisplayType="Integer"`）；② `tests/SunEyeVision.CanvasProjection.Tests/TestAssembly.cs` 加 `[assembly: CollectionBehavior(DisableTestParallelization = true)]`，并注明原因。
**验收（完整脚本，含 Foundation 重建 + 全量 Release 构建）**：17 组全部 0 失败——Domain 30、Identity 6、Persistence 63、CanonicalCodec 3、WorkflowGraph 43、Execution 27、PluginSDK 345、Tools.Find 52、ImageProcessing 70、Inspection 162、Measure 14、LogicData 98、BlobAnalysis 156、UI.Framework 167、UI.FindTools 13、CanvasProjection **5/5**、ShellLayout **5/5**，合计 **1193 项**。脚本输出"验收通过：全部能力域 0 失败"。

**2026-11-29 CanvasProjection：确认为"顺序/并行相关的不稳定"，非稳定复现缺陷**：
定向单跑证据：`--filter "DisplayName~empty: True"` → **通过**；`--filter "DisplayName~empty: False"` → **失败**（`字段 setting 未声明参数行模板键（原厂 DisplayType）`，抛自 `DeclaredFieldTemplateRegistry.cs:81`）。而全量跑该类时通过/失败的角色会互换。说明失败跟随"同进程里第二个实例化主题控件/参数行的用例"，与 WPF 主题字典的进程级缓存 + 测试类并行执行叠加有关，且 `PresentationProbeDefinition` 的 `setting` 字段依赖别处先登记模板键（跨测试隐式依赖）。
产品侧判断：`DeclaredFieldTemplateRegistry` 的这一抛错是**声明错误即失败**（原厂语义，不允许猜默认模板），行为正确，不应为让该用例变绿而放宽。
**处置**：不再改产品；下一步把该用例改成不依赖跨测试登记（自行登记所需模板键）并串行执行，再确认断言意图不变。

**2026-11-29 CanvasProjection 最后 1 条：二分探针结论（两个独立原因，未修完）**：
用临时探针（已在验证后删除）在两条 STA 线程上连跑"目录→会话→画布→建节点→准入"：
① **不含 `CreateSettingsView` 时，第二个线程通过**；② **含 `CreateSettingsView` 时第二个线程失败**。即跨线程对象是在"构造设置视图、实例化主题控件"这一步引入的。
进一步把两个 Theory 强制到**同一个共享 UI 线程**后，失败位置改变：`empty:False` 报 `字段 setting 未声明参数行模板键（原厂 DisplayType）`（`CreateSettingsView` 抛 `ArgumentException`）。这说明该用例还依赖**另一个测试类**先登记过参数行模板字典，属测试间隐式依赖，不是单纯线程问题。
**处置**：两处测试改动（共享线程 + 程序集串行化）都**已回退**——它们把 `empty:False` 改成了另一种失败，属未验证的恶化，不留。
**结论（如实）**：这条用例至少叠加两个原因：a) WPF 主题字典按程序集进程级缓存，多 UI 线程实例化主题控件不受支持；b) 该用例依赖跨测试类的模板登记。产品侧已修同类共享字典三处（`OriginalThemeResources`、`EditorResources`、`InteractionColors`），但不足以让这条用例转绿。
**下一步**：给探针用例补"自行登记模板字典"的前置（消除跨测试依赖），再决定是改用共享单线程 + 串行化（需先确认不会改变现有断言意图），或把该用例拆成"线程隔离"与"模板登记"两条独立用例。

**2026-11-29 CanvasProjection 最后 1 条：已排除 4 处、待定位（不做无证据改动）**：
现象稳定可复现：`PresentationAdmissionTests` 两个 Theory 各起一个 STA 线程，**后跑的那个必红**，报 `InvalidOperationException 调用线程无法访问此对象`，内层栈为 `Freezable.IsSealed → StyleHelper.SealIfSealable → ApplyStyleOrTemplateValue`，即某个 `Style`/`Freezable` 归第一个线程所有。
**已排除（都改完仍复现）**：① `OriginalThemeResources.Shared`（改 `[ThreadStatic]`）；② `EditorResources.Shared`（改 `[ThreadStatic]`）；③ `InteractionColors` 7 个静态画刷（改为 `Freeze()`）；④ `ParameterTemplateResources` 登记表（试改按线程，未命中且会改变跨线程查找语义，**已撤回**）。
**下一批候选（仍是同类进程级 `ResourceDictionary` 懒加载，尚未证实是否在设置视图路径上）**：`ROIControlBase.resource`、`UserTempConverter._ResourceDictionary`、`OverlayStyleConverter._ResourceDictionary`、`CircularOverlayStyleConverter._ResourceDictionary`。
**定位方法（下一步执行，不再猜）**：用"两个 Theory 后跑必红"的最小复现做二分——先只调 `CreateSettingsView`（带 admission，不建画布），再依次加回 `DocumentCanvasProjection.CreateNode` / `AdmitPresentation`，逐步定位引入跨线程对象的那一步；命中后按线程隔离，并补一条"同进程两条 STA 线程各建一次设置视图"的回归用例。
**当前矩阵**：仅此 1 条红；`ShellLayout` 5/5、`UI.Framework` 167/167、其余 14 个工程/组合全绿。

**2026-11-29 第三处共享字典改为按线程缓存**：`EditorResources.Shared`（`Themes/Generic.xaml`）与 `OriginalThemeResources` 同类，原为进程级 `Lazy<ResourceDictionary>`，改为 `[ThreadStatic]`。已排除两个主题字典仍无法消除 `CanvasProjection(empty:True)` 的跨线程失败——说明还有第三处静态 WPF 对象，下一步用最小复现（只跑两个 Theory 用例，后跑必红）逐个排除 `Plugin.Infrastructure` 侧的呈现缓存与输入控件静态字段。验证：全量 Release 无错误；`UI.Framework` 167/167。

**2026-11-29 跨线程亲和修复（主题资源按线程隔离 + 静态画刷冻结）**：
`OriginalThemeResources.Shared` 原是**进程级单份** `ResourceDictionary`（`Lazy` + 名称缓存），而 WPF 的 `ResourceDictionary`/`Style`/`Brush` 都是 `DispatcherObject`、带创建线程亲和。主窗、设计器、各测试 STA 线程共用同一份后，第二个线程应用样式会在 `Freezable.IsSealed`（`StyleHelper.SealIfSealable`）抛"调用线程无法访问此对象，因为另一个线程拥有该对象"。改为 `[ThreadStatic]` 按线程缓存（同线程内仍只解析一份），并把 `InteractionColors` 的 7 个静态 `SolidColorBrush` 在静态构造里冻结。
验证：全量 Release 0 错误；`UI.Framework` **167/167**。`CanvasProjection` 仍 4/5（`empty:True`），说明另有一处静态 WPF 对象跨线程复用，继续定位中。

**2026-11-29 红用例修复：工具箱未就绪条目、零页设置视图、ShellLayout 关闭顺序**：
① **工具箱不再丢弃未实现工具**（`ToolboxViewModel.BuildCategory`）：原实现 `if (error != null) continue;` 把未实现/未部署的目录条目整条跳过，用户看不到"原件有这个工具、我方还没实现"。改为按目录发布 `IsAvailable=false` + `LoadError`，由 `ToolItem.CanActivate()` 置灰、`ToolTip` 显示原因。修复后 `ShellLayout` 由 3/5 → **5/5**（`Assert.Equal(15, Categories.Count)`、`AllTools>=143`、存在不可用项三条断言全过）。
② **零字段工具不再崩设置视图**（`DeclaredFieldsView`）：`selectedPageIndex` 默认 0 而页数 0 时 `0>=0` 抛 `ArgumentOutOfRangeException`，`SelectedPageIndex` setter 同样抛。改为"零页是合法状态"——构造时不设索引、setter 直接忽略。任何没有声明字段的工具此前都无法打开设置视图。
③ **ShellLayout 关闭顺序修正**（`FormalCanvasCompositionTests`）：测试先 `ReleaseDocumentHost()` 再排空通讯，与生产关闭链（`MainWindow.xaml.cs` 先 `DisposeCommunicationRuntimeAsync`/`DisposeCameraRuntimeAsync` 再 `ReleaseDocumentHost`）相反，`DocumentSession.Dispose` 因"通讯服务及驱动"租约拒绝关闭。按生产顺序调整后该用例转绿。
**仍剩 1 项**：`CanvasProjection.Removing_node_retires_actual_wpf_view_and_undo_does_not_revive_capability(empty:True)` 报"调用线程无法访问此对象"（`Freezable.IsSealed` → `StyleHelper`）。定位：两个 Theory 用例各起一个 STA 线程，**后跑的那个必红**，说明有静态 WPF 对象（Style/Freezable）在第一个线程创建后被第二个线程复用，属产品级线程亲和缺陷，需定位并冻结/隔离该静态资源。
验证：全量 Release 0 错误；`UI.Framework` **167/167**；`ShellLayout` **5/5**；`CanvasProjection` 4/5。

**2026-11-29 本轮收尾：B2 完成 + 部署就绪评估入档；全量验收矩阵复跑确认无回归**：
矩阵（含构建，脚本内置 Foundation 重建）：Domain 30、Identity 6、Persistence 63、CanonicalCodec 3、WorkflowGraph 43、Execution 27、PluginSDK 345、Tools.Find 52、ImageProcessing 70、Inspection 162、Measure 14、LogicData 98、BlobAnalysis 156、UI.Framework 167、UI.FindTools 13，**全部 0 失败**；`CanvasProjection` 3/5、`ShellLayout` 3/5 仍红（性质已分类，见前条）。
《框架架构总览》新增「部署就绪评估（2026-11-29）」：可投入真实环境验证的 6 项能力 + 部署前必须处理的 6 条 + 实机冒烟 4 步。
**结论**：主链路可部署验证，但**整体验收未通过**，不宣称"全部能力已落地"。

**2026-11-29 B2 完成：连续运行状态下沉到方案对象（单实例）**：
原厂证据：`TitleMenueItemData.cs:1484-1512` 的 `MutiOrStopRun` 直接写 `((IVMRun)VmSolution.Instance).ContinuousRunEnable`；`VmProcedure.cs:747-760` 的 `UpdateGlobalRunStatus` 在全局接管时把流程级 `continousRunEnable` 置 false。即"是否在连续运行"由**方案**回答，不由某个窗口私有。
实现：`DocumentSession` 增 `_continuousRun` / `CurrentContinuousRun`；`CaptureContinuousRun` 在已有未完成连续运行时抛 `同一方案已在连续运行，不能再次启动。`；`DocumentContinuousRun.Dispose()` 调 `DocumentSession.ReleaseContinuousRun(this)` 归零（只清自己，避免迟到通知清掉后继实例）。
用例：`ContinuousMainWindowTests.A_second_continuous_run_on_the_same_solution_is_rejected_until_the_first_is_released`（断言 `CurrentContinuousRun` 即主窗口那份、第二次捕获被拒、停止并释放后可再次捕获）。验证：该类 **7/7**；`Scope=Framework` 待全量复跑。
未做：`RequestStopFormalExecution()` 单出口未改动（已满足）；SDK 宿主与 UI 共用同一方案对象的效果需双宿主场景实测。

**2026-11-29 统一验收全量跑通（A 批脚本修复后的首次完整矩阵）**：
`Run-FrameworkAcceptance.ps1 -SkipBuild` 覆盖 17 个工程/过滤组合，结果：

| 域 | 结果 | 域 | 结果 |
|---|---|---|---|
| Domain | 30/30 | Tools.Find | 52/52 |
| Identity | 6/6 | Tools.ImageProcessing | 70/70 |
| Persistence | 63/63 | Tools.Inspection | 162/162 |
| CanonicalCodec | 3/3 | Tools.Measure | 14/14 |
| WorkflowGraph | 43/43 | Tools.LogicData | 98/98 |
| Execution | 27/27 | BlobAnalysis | 156/156 |
| **PluginSDK** | **345/345**（修后） | UI.Framework | 167/167 |
| UI.FindTools | 13/13 | CanvasProjection | **3/5** |
| ShellLayout | **3/5** | | |

本轮两处脚本修复（已验证）：① `PluginSDK` 同时需要 `S2_CASE_ROOT`，脚本只标了 `NeedsPayload`，补 `NeedsCase` 后 **343→345**；② ShellLayout 的工具箱用例读的是 `SUNEYE_INFRA_PRODUCT_ROOT`（`MainWorkspaceLayoutTests.cs:242`），脚本原来只注入 `S2_PRODUCT_ROOT`/`SUNEYE_ROOT_TEST_PAYLOAD`，补齐后该用例从"必须提供本工作区正式载荷根"变为**真实断言失败**（`Assert.True Expected True Actual False`），失败性质前进了一步。
**仍未通过的 4 项（如实记录，未修）**：
① `CanvasProjection.Removing_node_retires_actual_wpf_view_and_undo_does_not_revive_capability` ×2：内层异常分别是 `ArgumentOutOfRangeException` 与"调用线程无法访问此对象"，属 WPF 线程/显示前提，需加 STA 环境或修测试线程模型。
② `ShellLayout.Actual_top_bar_loads_original_images_and_disables_unavailable_entries`：真实断言失败，需取 trx 堆栈定位具体断言行（候选：图标 `PixelWidth>0`、菜单项数量/禁用状态）。
③ `ShellLayout.Actual_session_canvas_composition_...`：`方案后台活动尚未排空，请先停止并释放：通讯服务及驱动`，属生命周期排空问题。

**2026-11-29 B1 夹具尝试：手工构造两模块方案被 VM 拒绝，原因已定位（不再走二进制改方案这条路）**：
① **`节点1.sol` 真实构成**（`SolutionFile/VmServer.xml` 实读）：模块 0 = `ImageSourceModule`（图像源1）、模块 1 = `IMVSBlobFindModu`（Blob分析1），`ModuleCommonConnect` 里 0→1、`ModuleSubscribe` 里 1 的 `InImage/InImageWidth/InImageHeight/InImagePixelFormat` 订阅 0 的输出，流程 `流程1`（Index 10000）包含 0 与 1。即它本身是**串行两模块**，不是单模块。
② **构造尝试**：复制 `节点1.sol` 为 `B1并发.sol`，把模块 1 改为 `ImageSourceModule`（新 Guid）、断开 0→1、清空订阅、参数块复制并替换内嵌 GUID（GUID 位于 `GUID` 键后 4 字节长度 `00 00 00 10` 再 16 字节）。
③ **被拒**：VM 载入后点「单次执行」弹 `流程1:等待添加模块`。原因定位到 `SolutionFile/MoudleFrame`（174,975 字节）是**二进制容器**，条目名形如 `0-ImageSourceModule.mdata`、`1-IMVSBlobFindModu.mdata`（偏移 8 与 31829），模块身份由「序号-模块类型」共同决定；只改 `VmServer.xml` 与参数块，框架条目对不上，VM 便判定模块未添加。该容器的头部与长度字段语义未解析，**不做无依据的二进制改写**。
④ **结论**：两模块夹具**不能靠改文件生成**，只能由 VM 自己产出（手工搭并保存）或用 SDK 建。已删除我生成的 `B1并发.sol`，VM 已正常退出（保存提示选「否」，进程已结束）。
⑤ **下一步**：仍需一个「已配置好、含两个互不依赖模块」的方案；拿到后按已验口径（`流程/模块/算法` 三段 + `模块结果` 逐模块值）一次即可判定并行或串行。

**2026-11-29 B1 实机续跑：`test.sol` 载入成功但被"未配置模块"拦住；工具箱不可自动化（并发判定仍缺一个可跑的 2 模块方案）**：
① **载入方式（已验证）**：VM 单实例，已运行时 `launch --arg <sol>` 会被忽略；必须先点标题栏「关闭」退出进程，再冷启动 `launch <exe> --cwd <dir> --arg 'C://Users//Administrator//Desktop//test.sol' --activate`，此时不弹启动页，标题栏路径直接是 `test.sol`（pid 39504）。
② **执行被拦**：点「单次执行」后弹出校验框 `流程1:1 轮廓匹配1 模块参数未配置完整`。即 `test.sol` 里的 `IMVSContourMatchModu`（模板 1.2MB）缺配置，整条流程拒跑；点「确定」后可关窗退出（已退出，无残留进程）。
③ **工具箱不可自动化**：左侧 13 个模块分组（Collection / Locating / … / ImageProcessing / Communication）是 `group`，**没有 ref**，`click` 无法作用于它们；`launch` 无坐标点击能力。因此"新建两个独立模块"这条路在本工具链下走不通。
④ **并发判定仍缺前提**：需要一个**已配置好、含两个互不依赖模块**的可跑方案。可选三条：a) 由你在 VM 里手工存一个两模块方案（例如两个 `图像滤波` 都接同一图像源），我再用现成口径测；b) 找一个已配置的现成方案（本机只有 `test.sol` 与 `节点1.sol`，后者仅 1 个模块）；c) 写引用 `VM.PlatformSDKCS` 的控制台程序建两个模块并计时。
⑤ **可复用的测量口径**（已验证一次真实执行）：状态条三段 = `流程 18.81 / 模块 5.57 / 算法 5.52 ms`（`节点1.sol`，1280×960，`1.jpg`，12 张图）；`模块结果` 页签给逐模块值。

**2026-11-29 B1 实机跑通：流程/模块/算法三段耗时读数可用（距并发判定只差"再加一个独立模块"）**：
在 `C://Users//Administrator//Desktop//节点1.sol`（图像源1，图像 1280×960，`1.jpg`，共 12 张）上执行「单次执行」成功，界面状态条读出三段耗时：**流程 18.81 ms / 模块 5.57 ms / 算法 5.52 ms**。
口径确认：VM 把一次执行拆成<b>流程（含调度与等待）/ 模块（含数据准备）/ 算法（模块内部计算）</b>三段，`模块结果` 页签可逐模块取值，`localImageListView` 的 `(1/12)` 是图像序号。
**并发判定方法（下一步，一次即可定论）**：在当前方案里再加一个与「图像源1」并列的独立模块（两个模块互为无数据依赖），`流程` 总耗时若 ≈ 单模块模块耗时 → 并行；≈ 两者之和 → 串行。当前方案只有 1 个模块，故本轮只验证了读数口径，没有并发结论。
**自动化可用手法（本轮验证）**：`find --name <唯一文本>` 取 ref 后 `click` 成功（`单次执行` 即如此）；`snapshot --max-depth 6` 能读到状态条数字；启动页 `press DOWN`+`RETURN` 可选列表项；`press` 对后台进程必须加 `--headed`。

**2026-11-29 B1 实机路径摸查结果（桌面自动化能力边界，供后续实机验收复用）**：
① **可用的操作**：`launch <exe> --cwd <dir> --activate --timeout N` 能激活已在运行的 VM（返回原 pid，不新开实例）；主界面可用 `find --name` 精确定位唯一按钮（`单次执行` / `连续执行` / `流程1` 等）。
② **不可用的操作**：`click` 只接受快照引用（`Usage: click [OPTIONS] <REF>`），**没有坐标点击**；VM 启动页「最近打开方案」的三行同名 `SolutionItemInfo` 导致引用无法唯一重识别，`click` 恒返回 `AMBIGUOUS_TARGET`（`Saved ref was not proven unique`），加大 `--timeout-ms` 到 30000 仍重复；`find --name test.sol` 无匹配（该行 `name` 是 `test`，路径在 `description`）。
③ **有效的替代路径（已验证）**：启动页用键盘导航 —— `press DOWN` + `press RETURN` 能打开列表项（实测打开了 `节点1.sol`）；`press` 对非前台进程要求 `--headed`，否则报"not foreground, SendInput cannot deliver"；`ALT+F4 --headed --force` 可发送但不一定关闭（当前仍未退出）。
④ **实机读数位置（已确认存在）**：主界面左侧流程面板有 `流程1` + `单次执行` + `连续执行`；流程状态条显示 `<流程名> <耗时> ms <百分比>`（实测空方案为 `0.00 ms`）；模块级耗时在「模块结果」页签的表格里。
⑤ **下一步（按可行性排序）**：a) 启动页先 `press DOWN` 逐项导航并在打开后读标题栏路径确认是 `test.sol`（`test.sol` 有 50 个模块，包含 ContourMatch 1.2MB 模板，足以观察并行）；b) 打开后点 `单次执行`，读流程总耗时与「模块结果」各模块耗时，比较总耗时 ≈ max 还是 ≈ sum；c) 若界面路径仍不可靠，写引用 `VM.PlatformSDKCS` 的控制台程序，`Stopwatch` 计时 `Run()` 并读 `ModuRunTime`。
⑥ **当前残留**：VM 进程 30528 仍开着（`节点1.sol`，空方案）。

**2026-11-29 B1 静态取证：原厂执行入口是服务端命令，客户端库内无调度（D-3 升为部分证实）**：
反编译 `C://Program Files\VisionMaster4.4.0\Applications\PublicFile\x64\iMVS-6000PlatformSDK.dll`（sha256 `f5129789…f072a4e`，13.4MB）：
① `IMVS_ExecuteOnce_V30` @`0x180647860` 是查表转发，命中句柄后调 `FUN_180670060`；
② `FUN_180670060` 即 `CServerManager::SM_ExecuteOnce_V30`，打印 `[Run once] [Begin] … ProcessID`，拼 `<pid>-<count>[-cmd]` 执行键，再调发送函数；失败打印 `SDK: SendCommand fail. nRet = [%x]`；
③ 同库 `IMVS_ExecuteOnceOneModule` → `FUN_180664c70`、`IMVS_PF_ExecuteOnceEX_V30` → `FUN_1806316b0` 同样是转发；
④ 该库导入 `QueueUserWorkItem`、`_beginthreadex`、`RegisterWaitForSingleObject`、`GetQueuedCompletionStatus`（PE 导入表实读）——具备工作队列并行条件，但**不能据此断定模块级并行**。
结论：模块调度在**服务端**（`VmProcedure.Run()` `VmProcedure.cs:1122-1126` → `ProcessManager.SyncExecuteOnce` `ProcessManager.cs:277-297` 同步等待，客户端只发命令收结果），**静态分析到此为止**；D-3 由"未取证"改为"部分证实"，`min(4,CPU-1)` 仍属我方实现选择。
**实机计时未完成（如实记录）**：`agent-desktop` 已确认 VM 进程在跑（pid 30528，停在"引导窗口"），但最近方案行的三个 `SolutionItemInfo` 行元素重复，`click` 一律返回 `AMBIGUOUS_TARGET`（"Saved ref was not proven unique"），`--timeout-ms 30000` 重取快照仍重复；`find --name test.sol` 无匹配（`name` 是 `test`、路径在 `description`）；`ESC` 不能关闭引导页。下一步改用 `click --native-id`（若支持）或先用键盘 `TAB`+`ENTER` 选中行，再取 `模块耗时` 与流程总耗时比较；备选是写一个只引用 `VM.PlatformSDKCS` 的控制台程序，用 `Stopwatch` 计时 `Run()` 并读 `ModuRunTime`。

**2026-11-29 C1 续：屏蔽区多边形按原厂 ExternROI 发布（圆查找 + 直线查找）**：
原厂两个查找工具的「屏蔽区」是独立显示对象 `ExternROI`，`Type="polygon"`，取 `PointNum`+`PointXArray`+`PointYArray`（圆查找 `IMVSCircleFindModuDisplay.xml:166-172`、直线查找 `IMVSLineFindModuDisplay.xml:172`），即一条按点序闭合的多边形。我方端口 `output.blind-points` 与之一一对应，但从未发布几何，勾了「屏蔽区点」不画。
实施：两个输出各发布一组 `ResultGeometryRole.Mask` 的 `polygon` 形状（`vertices` 用端口点序、`closed=true`）；相异顶点不足 3 个时不发布（无屏蔽区，不伪造形状）。
用例：圆查找扩既有 `Mask_polygon_removes_edges_but_circle_still_fits`（断言 4 顶点闭合多边形），直线查找新增 `Mask_polygon_is_published_as_result_geometry`。验证：`Tools.Find.Tests` **52/52**（51→52）。未验：实机画面。

**2026-11-29 B1 启动：桌面自动化可用性已确认，取证流程未完成**：
① **工具确认**：`agent-desktop` 在 `E:\SunEyeVision_V2\.tools\agent-desktop\agent-desktop.cmd`（当前工作区 `.tools` 内没有）。`launch` 原厂 `C:\Program Files\VisionMaster4.4.0\Applications\VisionMaster.exe` **成功**（pid 30528，V4.4.0），`snapshot` 可读到"引导窗口"与最近方案列表。
② **卡点**：引导窗口需先关闭才能进主界面打开方案；`press ALT+F4` 被工具安全策略拒绝（`POLICY_DENIED`，需 `--force`，不擅自强制）；点关闭按钮后引导窗口仍在。VM 目前仍开着（pid 30528）。
③ **下一会话的 B1 步骤（按序）**：设 `[Console]::OutputEncoding=[Text.Encoding]::UTF8`（否则中文乱码）→ `snapshot` 取最新 ref → 点引导窗口关闭 / 或直接用最近方案列表打开 `test.sol` → 单次运行 → 读两个独立模块的"模块耗时"与流程总耗时 → 总耗时≈max 为并行、≈sum 为串行 → 结论写入 09 执行文档 D-3。
④ 备选取证：若 UI 路径反复受阻，改用原厂 SDK 程序集直接 `Run()` 并计时（`VmProcedure.Run` 同步返回，模块级耗时取结果对象的 `ModuRunTime`），避免界面依赖。


**2026-11-29 A 批收口（A1 失效用例退役 + A4 基线入档）**：
① **A1 退役**：`Plugin.SDK.Tests/DesignTimeInitializationContractTests.cs` 唯一用例断言的 `tools/SunEyeVision.BlobAnalysis/Runtime/BlobPresentation.cs`、`Wpf/BlobEditorFactory.cs` 与 `presentation.graphics./texts./judgments.` 字符串在 Blob 工具内**全部不存在**（现结构为 `tools/SunEyeVision.Tool.BlobAnalysis/**`，`FieldLayout Layout` 在 `Parameters/BlobParameters.cs`，`CreateSettingsView/CreateResultView` 在 `BlobTool.cs`）。它守护的"工具不自拼呈现"已由 `IToolPresentationFactory` 接口（运行时准入强制）与 `All_registered_tools_expose_explicit_native_input_page_mappings` 等价覆盖，故退役而非改写（避免凭空造新期望）。复跑：Plugin.SDK **345/345**。
② **A4 入档**：`docs/09-现行文档/框架架构总览.html` 新增「验收基线（2026-11-29，单独运行）」表（16 个工程/过滤组合）与"未计入基线"三项说明；后续每批跑统一脚本，任一项低于基表即视为回退。
③ **A4 脚本**：`Run-FrameworkAcceptance.ps1` 在全量构建前插入 `[0/2] 重建 Foundation`（`-t:Rebuild`），消除提交后 `Payload SHA mismatch` 假红；`-SkipBuild` 时跳过。冒烟：`-Only 执行 -SkipBuild` → Execution 27/27、脚本退出码 0。
④ **A 批完成**。下一批 B1：原厂并发实机取证（两互不依赖慢模块计时）。


**2026-11-29 新会话接续说明（历史记录，A 批已在此后收口）**：
**当前批次：A（基线修复）→ 剩 2 项**：
1. `Plugin.SDK.Tests` 的 `Blob_uses_declared_runtime_layout_and_presentation_factory` 是失效用例：断言的 `tools/SunEyeVision.BlobAnalysis/Runtime/BlobPresentation.cs`、`Wpf/BlobEditorFactory.cs` 全仓库已不存在（现为 `tools/SunEyeVision.Tool.BlobAnalysis/…`，`FieldLayout Layout` 在 `Parameters/BlobParameters.cs`）。处置二选一：重定向到现存文件，或退役该用例。
2. A4：把绿灯基线写进 `docs/09-现行文档/框架架构总览.html`；并在 `scripts/verification/Run-FrameworkAcceptance.ps1` 里于构建前插入“提交后先 `dotnet build src/Foundation -c Release -t:Rebuild`”，否则每次提交后都会误报 `Payload SHA mismatch`。

**A 之后按批次推进（不要拆碎）**：B1 并发取证（原厂实机两慢模块计时）→ B2 连续运行下沉 → B3 调试窗生命周期 → C 呈现与交互收口 → D 可观测 → E 整体验收。

**已确认绿灯基线（单独运行）**：Domain 30、Identity 6、Persistence 63、CanonicalCodec 3、WorkflowGraph 43、Execution 27、Tools.Find 51、LogicData 98、BlobAnalysis 156、ImageProcessing 70、Inspection 162、Measure 14、UI.Framework 167、UI.FindTools 13、卡尺契约 8、PluginSDK 345/346（1 条失效用例）。

**环境陷阱（都踩过，别再试错）**：
- 提交后必须重建 Foundation，否则载荷 SHA 不匹配；`SUNEYE_ROOT_TEST_PAYLOAD` 指向 `Release/SunEyeVision_v1.0.0/SunEyeVision`，`S2_CASE_ROOT` 指向临时目录，两者只在需要的工程注入。
- 验收脚本**不要**设 `DOTNET_CLI_UI_LANGUAGE`（会让 UI 域 124 项失败）；统计读 trx。
- `.ps1` 必须 UTF-8 **带 BOM**；提交信息必须走 UTF-8 文件 `git commit -F`（`-m` 传中文会乱码）。
- 壳命令里不要出现调用另一个 shell 的字符串（会被安全策略拒绝）。

**2026-11-29 A2 收尾：PluginSDK 由 5 项失败降到 1 项，最后 1 项是失效路径**：
① **Payload SHA mismatch（3 项）**：提交后未重建 `Foundation` 导致载荷戳与源码不一致（本会话已知陷阱）。`dotnet build src/Foundation -c Release -t:Rebuild` 后三项转绿。
② **仓库根标记（1 项已修）**：`DesignTimeInitializationContractTests` 用 `src/Plugin.SDK` 当标记，该目录不存在；改为 `src/Plugin.Contracts`，并把首次改动写坏的语法（`*"...".Split('/')`）改回标准 `Path.Combine(dir,"src","Plugin.Contracts")`。
③ **最后 1 项未修**：`Blob_uses_declared_runtime_layout_and_presentation_factory` 断言 `tools/SunEyeVision.BlobAnalysis/Runtime/BlobPresentation.cs` 与同目录 `Wpf/BlobEditorFactory.cs`，**这两个文件在全仓库已不存在**（现结构是 `tools/SunEyeVision.Tool.BlobAnalysis/...`，`FieldLayout Layout` 在 `Parameters/BlobParameters.cs`）。属失效用例，需要决定"重定向到现存文件"还是"退役"，不在无证据时改写或删除。
④ **复核后 PluginSDK**：346 项中 **345 通过、1 失败**（带 `S2_CASE_ROOT` + `SUNEYE_ROOT_TEST_PAYLOAD`）。
⑤ **CanvasProjection 2 项定性**：报 `调用线程无法访问` / `Specified argument was out of the range`，属测试宿主线程/显示前提（非产品回归），需加 STA 环境复跑确认。

**2026-11-29 A2/A3 复核：环境前提与真缺陷分离**：
① `Plugin.SDK.Tests` 的 `DesignTimeInitializationContractTests` 用 `src/Plugin.SDK` 作为仓库根标记，该目录**已不存在**（现为 `src/Plugin.Contracts` 等），标记改为现存路径。复跑仍 4 项失败，说明还有别的原因，未结案。
② `WorkflowRunSessionTests` 需要 `S2_CASE_ROOT`（"缺少测试数据目录"），`WorkflowRunRequestTests` 需要 `SUNEYE_ROOT_TEST_PAYLOAD`（"缺少正式载荷"）——两个都要，脚本下一步补 `NeedsCase`。
③ `Application.Editing.Tests` 36 项全部因"必须提供本工作区正式封包目录"失败，属**既有环境前提**（需封包目录），不是回归；与历史记录一致。
④ `CanvasProjection` 2 项（`empty:True/False`）报"WPF 呈现生命周期验证失败"，未定性，仍为真失败候选。
⑤ 结论：A 批剩余待办＝PluginSDK 4 项按名定位、CanvasProjection 2 项定性、A4 基线入档。

**2026-11-29 A2 真缺陷修复：卡尺旋转角未按原厂区间归一（315° 处返回 405°）**：
`Circle_calipers_start_at_half_a_step_and_lie_on_the_arc` 的唯一失败项是"角度不得超 360"：`RoiCaliperBoxes.Circle` 在 315° 位置返回 `angle+90°=405°`。原厂旋转角来自 `Vector.AngleBetween`（`CircleCaliperROI.cs:574-579`），取值落在 (-180,180]，所以 315° 处应为 45°。修法：卡尺框角度归一到 (-180,180]（`NormalizeDegrees`）。验证：`RoiCaliperBoxesTests` 8/8、`Tools.Find.Tests` 51/51。PluginSDK 其余 4 项仍为载荷前提（需 `SUNEYE_ROOT_TEST_PAYLOAD`），待下轮按名复核。
**2026-11-29 A2 进展：21 项工具域失败是语言变量假象，真失败收敛到 5 项**：
① **假失败（已澄清）**：Tools.ImageProcessing / Inspection / Measure 之前合计 21 项失败，都是脚本设 `DOTNET_CLI_UI_LANGUAGE=en` 引起；不带该变量单独运行，三个工程**全部通过**（无失败用例）。这几项从此不计入基线。
② **载荷变量名找错**：PluginSDK 的用例读的是 `SUNEYE_ROOT_TEST_PAYLOAD`（`WorkflowRunRequestTests.cs:16`、`WorkflowRunSessionTests.cs:41`），不是 `S2_PRODUCT_ROOT`。脚本已改为两者同时注入；注入后 PluginSDK 由 5 项失败降到 **4 项**。
③ **真失败候选（按名，待逐条定性）**：
 - `PluginSdk.Circle_calipers_start_at_half_a_step_and_lie_on_the_arc`：`Assert.All` 4 项中 1 项不满足——**真实的几何断言失败**，嫌疑在圆卡尺半步起点/落在弧上的判定，需对照 `RoiCaliperBoxes.Circle` 与用例期望。
 - `CanvasProjection.Removing_node_retires_actual_wpf_view_and_undo_does_not_revive_capability`（empty:True/False 两条）：`WPF 呈现生命周期验证失败`，需确认是环境（无显示/STA）还是真回归。
 - `ShellLayout.Actual_session_canvas_composition_...`：`方案后台活动尚未排空，请先停止并释放：通讯服务及驱动`，疑似环境/时序前提。
④ **脚本已补**：`SUNEYE_ROOT_TEST_PAYLOAD` 随 `NeedsPayload` 一并注入；PluginSDK 与 ShellLayout 标记为需要载荷。

**2026-11-29 A1 完成：验收脚本内 = 单独运行（根因是 CLI 语言变量）**：
真因是脚本里设了 `DOTNET_CLI_UI_LANGUAGE=en`——带上它 UI 域 124/167 失败，去掉后 167/167。此前的"环境变量注入"判断只对了一半（`S2_CASE_ROOT` 也能单独复现，但两者叠加才稳定失败）。修法：**不再改输出语言**，统计改读 `--logger trx` 的 `Counters`（与语言无关）；`S2_PRODUCT_ROOT`/`S2_CASE_ROOT` 仍只对 Persistence/WorkflowGraph 注入。
验证（`-Only 交互 -SkipBuild`）：UI.Framework **167/167**、UI.FindTools **13/13** 在脚本内通过；CanvasProjection 3/5、ShellLayout 3/5 仍失败，转入 A2 按名核对。

**2026-11-29 统一验收复跑：环境变量不是界面域失败主因，脚本调用方式待定位**：
按上一轮结论把 `S2_PRODUCT_ROOT`/`S2_CASE_ROOT` 改为按工程注入（`Persistence`/`WorkflowGraph` 才注入）后重跑，矩阵**与之前完全一致**：UI.Framework 仍 124/167 失败、UI.FindTools 0/13、CanvasProjection 3/5、ShellLayout 2/5。
① **同一工程单独运行全绿**：`dotnet test ... --filter Scope=Framework` → 167/167；`Tool=CircleFind|LineFind` → 13/13。已用"只加 `S2_CASE_ROOT`"复跑复现过 124 失败，但那不是全部原因——去掉两个变量后脚本内仍失败，说明**差异在脚本的调用方式**（PowerShell 5.1 子进程 `& dotnet ... 2>&1 | Out-String`），不是环境变量本身。
② **未定位**：下一步把脚本改成"外部输出重定向到临时文件、由脚本读文件"，或直接调用与单独运行完全一致的命令行，逐项排除 `Out-String` 重定向、`DOTNET_CLI_UI_LANGUAGE=en`、父进程差异三个因素。
③ **不得据此判定产品回归**：界面域在单独运行时全绿，脚本内失败无产品侧证据。
④ **仍待按名核对**：PluginSDK 5 项、Tools.ImageProcessing 4、Tools.Inspection 14、Tools.Measure 3（这些在脚本内外数字一致，属真失败候选）。

**2026-11-29 框架统一验收（首次整体验收，含发现的问题）**：
执行 `scripts/verification/Run-FrameworkAcceptance.ps1 -SkipBuild`（构建另跑一次，0 错误 / 6293 警告），17 个工程/过滤组合结果：
① **通过（12）**：Domain 30/30、Identity 6/6、Persistence 63/63、CanonicalCodec 3/3、WorkflowGraph 43/43、Execution 27/27、Tools.Find 51/51、Tools.LogicData 98/98、BlobAnalysis 156/156；另 UI.Framework **167/167**（见③，需不带载荷变量复跑）。
② **失败（6）**：PluginSDK 341/346（**真失败 5 项**，带/不带载荷变量均为 5）、Tools.ImageProcessing 66/70、Tools.Inspection 148/162、Tools.Measure 11/14、UI.FindTools 0/13、CanvasProjection 3/5、ShellLayout 2/5。
③ **定位到的验收工具缺陷（真因）**：脚本把 `S2_PRODUCT_ROOT` 设为 Release 产物目录并全局生效，触发了各测试工程的"载荷准入/哈希"校验，导致 UI 相关域在 1 秒内批量失败。**同一命令不带该变量复跑 UI.Framework 得 167/167**，可确认是环境注入问题而非产品回归。修法：`S2_PRODUCT_ROOT` 只对确实需要的工程（WorkflowGraph）生效，其余不注入；`S2_CASE_ROOT` 保持全局。
④ **另发现**：构建期间 stderr 出现过 `SunEyeVision.Plugin.Editing.Wpf.Tests.WorkflowRunRequestTests.Actual_batch_freezes_input_mapping_and_releases_only_its_lease [FAIL]`，该工程不在本次验收清单内，需单独复跑确认是否既有失败。
⑤ **结论**：框架核心域（契约/持久化/图/执行/查找工具/逻辑数据/Blob）全部通过；失败集中在 PluginSDK 5 项、三个工具域（21 项）与界面域（脚本环境导致，已复跑证伪）。**下一轮先修脚本注入口径，再按名核对 PluginSDK 5 项与工具域 21 项，区分"真回归"与"环境前提"。**

**2026-11-29 框架能力合同 + 统一验收入口（一次性交付）**：
① **新增 `scripts/verification/Run-FrameworkAcceptance.ps1`**：单一入口按能力域跑全部用例（契约/身份、方案与持久化、图与编辑、执行域、工具契约与算法、交互与界面），默认先做全量 Release 构建作为准入门槛，输出"域/工程/结果/耗时"矩阵与各域统计行，任一域失败退出码 1。已试跑：`-Only 执行 -SkipBuild` → `Execution PASS (27/27)`。
② **脚本两个工程性坑已修**：.ps1 必须是 **UTF-8 带 BOM**（否则 PowerShell 5.1 按 ANSI 解码，中文字面量把引号撑破直接语法错误）；dotnet 输出切英文（`DOTNET_CLI_UI_LANGUAGE=en`），否则 5.1 解码 UTF-8 中文统计行变乱码、匹配不到 `Passed!/Failed!`。
③ **能力合同入档**：`docs/09-现行文档/框架架构总览.html` 新增「框架能力合同与统一验收」——八个模块（核心运行时/接口层/配置机制/扩展点/错误处理/日志与监控/测试与验收工具/生命周期）逐项给职责、关键实现、状态、验收出口；并明确四条验收标准与六项仍未落地能力。
④ **口径**：本批交付的是"整体能力地图 + 可执行验收入口"，不是把六项缺口一次性写完——缺口逐项列出且不隐藏；按原厂证据能直接实施的仍按前几批方式推进。
⑤ **未做**：统一健康快照（监控部分）、D-3 实机并发取证、连续运行下沉、调试窗生命周期、剩余几何与结果表下沉。

**2026-11-29 扇环检测区域几何组（P4 续）**：圆查找 `output.annulus` 此前只发布记录、不发布几何。诊断确认整图模式记录为 inner=10 / outer=100 / start=0 / end=2π，但记录值是 **float32**，2π 被舍入成 6.28318548，略大于 double 的 2π，被几何校验判为非法扫掠——这是上一轮"组没进快照"的真因，不是断言写错。修法：发布前把超过 2π 的 `end` 夹回 `start+2π`；扫掠为零（卡尺形状未写起止角）时仍不发布扇环，不伪造形状。验证：`Tools.Find.Tests` **51/51**。未验：实机画面；直线查找、屏蔽区、基准点/运行点仍未发布几何。

**2026-11-29 检测区域几何组接线（P4 续）**：
圆查找与直线查找已计算 `output.roi`（原厂 `ROI` 对象，rect：圆 `IMVSCircleFindModuDisplay.xml:92`、线 `IMVSLineFindModuDisplay.xml:98`），但从未发布成几何组，所以「检测区域」一行勾了不画。本批两个输出各增一组 `ResultGeometryRole.Inspection`（复用既有检测区域外观槽位，不新增角色），并把矩形构造抽成共用的 `Shape(RecordValue)`。用例在既有几何组断言里补 Inspection 的矩形与尺寸（圆＝整图 200×200、线＝160×60 容差）。验证：`Tools.Find.Tests` **51/51**（断言增强，用例数不变）。未验：实机画面。

**2026-11-29 分层缺口复核更正：I-01/I-02/I-04 为误报，I-03 定位为"随控件迁移"**：
上一批把"全仓 0 消费"当成缺口，但搜索时排除了控件自身目录 `Controls/Native/Display/ImageViewport`，而这三项恰恰由控件内部实现/自主触发：
① **I-01 扩展画布**：`public object ExtenAbove`（`ImageViewBox.xaml.cs:406`）本就是给宿主的公开注入入口，无外部调用属正常，不是缺失。
② **I-02 网格**：`GriddingVisibility` 默认 `Visibility.Visible`（`:100`），`needFlash` 时在 `Viewbox_LayoutUpdated` 调 `SetAboveCanvas()` 重算（`:2138-2143` → `:1538`），缩放后自动重画；我方迁移件同样保留（`.../ImageViewport/ImageViewBox.xaml.cs:224,1500,2243`）。
③ **I-04 ROI 命令**：`PasteRoiCommand`/`RoiEnableCommand` 在控件内实现并自绑定（Ctrl+V 与右键菜单指向自身），我方再经 `NativeRoiMenus` 接缝交删除/粘贴给 ROI 会话（`NativeRoiAttachment.Commands.cs:36`）。
④ **I-03 也已定位为"随控件迁移"，非框架缺口**：注入实例由具体 ROI 控件消费——`AlgorithmTabRoot.AdditionDataCommandExecute` 把 `IImageViewAddition` 交给 `IROISelecterAddition.CloundAddition`（点云）或 `IROISelecterAdditionW.WplotAddition`（波形）（`AlgorithmTabRoot.cs:545-556`）。我方尚未迁移这两类 ROI 控件，因此没有消费方；迁移这两个控件时随控件接，不在框架层预置抽象。
⑤ **验证**：本批仅文档更正，无源码变更；上一批 I-05 的修复仍为 `Scope=Framework` 167/167。`结果渲染与性能.html` 的 I-01/I-02/I-04 行改为"已核实非缺口"并附原因，历史演进段加更正记录。

**2026-11-29 I-05 修复：绘制态命中口径与原厂一致**：
原厂 `ImageViewBox.xaml:141-144` 的模板触发器在 `IsStateForDrawROI` 为真时只把 `ROIItemsPage.IsHitTestVisibleOfHost` 置 `False`，已绘 ROI 的子元素仍可命中。我方 `NativeRoiAttachment.Initialize` 原先写 `ROIHitTestVisible = ROIVisible && !IsStateForDrawROI`，等于在绘制态把整层命中关掉（若安装发生在绘制中，手柄会被冻住且不会自行恢复）。现改为 `ROIHitTestVisible = ROIVisible`，绘制态完全交给控件模板触发器，与原件一致（`src/Plugin.Wpf/Presenters/Regions/NativeRoiAttachment.cs:85-91`）。
验证：UI 测试项目构建 0 错误；`Scope=Framework` **167/167**。文档同步：`结果渲染与性能.html` 的 I-05 由"待核"改为"已完成"，正文改写为修正说明。

**2026-11-29 图像显示控件分层取证（交互层渲染能力说明）**：
① **取证（①级，非推测）**：原厂 `BaseControls/VMBaseControls/ImageViewBox.xaml` 一个 `Grid` 内按 z 序叠 **9 层**：L1 `mapcanvas`（视口/棋盘底，滚轮缩放入口，`SplotVis` 时整层隐藏）→ L2 `viewbox→VGrid→ImageLayers→sImage`（图像层，受缩放/平移变换）→ L3 `ShapeItemsPage`（结果/形状层，`ShapeHitTestVisible`）→ L4 `ROIItemsPage`（ROI 交互层，`ROIHitTestVisible`+`ROIVisible`，绘制完成/丢失捕获事件、复制/删除命令）→ L5 `mExtenView`（扩展画布，公开入口 `ExtenAbove`，`ImageViewBox.xaml.cs:406`）→ L6 `ExtenAbove→pointsImage`（点集位图，`SetPointsImage`/`ClearExternShapes`，`MultiPointShape.cs:300`）→ L7 `above`（**控件空间**网格，不随缩放，`.cs:1516-1540`）→ L8 `MousePanel`（尺寸/像素值/RGB/像素坐标或物理坐标/范围值）→ L9 `SplotVis` 替换视图（`ContentControlW`+`AdditionWSelector`，鼠标路由改指 `ImageBoxAddition.ROIViewOut`，`.cs:2293`）与顶层 `ContentControl`（`AdditionSelector`）注入层。
② **机制结论**：两套坐标空间（L2–L5 图像空间受 `ScaleTransform+TranslateTransform`；L6–L8 控件空间不受）；线宽由 `ThicknessScale = ViewBoxScale * ImageScale` 补偿（`.cs:1006`）；命中测试按层开关，绘制态只关 `IsHitTestVisibleOfHost`（`:141-144`）；右键菜单 + `Ctrl+V` 绑 `PasteRoiCommand`/`RoiEnableCommand`（`:19`、`:52-56`）。
③ **框架定位（三条硬约束）**：工具只声明几何与显示槽位、不碰 WPF；命中测试归层不归工具；缩放/平移/线宽/坐标换算只有层里一份实现。
④ **我方对照**：九层结构整体迁移（同一 XAML、行号一致，`src/Plugin.Wpf/Controls/Native/Display/ImageViewport/.../ImageViewBox.xaml:39,69,72`）；已消费三层（结果层 `DisplayScene/Geometry/Text`、ROI 层 `NativeRoiAttachment`/`RoiEditing`、点集层 `MultiPointShape`）；**未接线四类**：扩展画布 `ExtenAbove`、网格 `Gridding*`、SPLOT/Addition、ROI 右键四命令（各 0 消费）；十字线由我方 `CrosshairLayer` 补足。**待核差异**：绘制态原厂只关 host 级，我方 `NativeRoiAttachment.cs:89` 关整层，可能冻结手柄（I-05）。
⑤ **文档**：并入 `docs/09-现行文档/结果渲染与性能.html`，新增「图像显示控件的分层结构与交互实现」整节 + 「已做」一行 + 缺口 I-01～I-05 + 历史演进一条；未新建同主题文档。
⑥ **未做**：四类未接线能力的实现（I-01～I-04）与 I-05 实机核验；状态栏像素信息是否展示未逐项核对。

**2026-11-29 卡尺框渲染链补全（P4 首项）+ 实施口径改为"原厂即唯一依据"**：
① **用户口径（本批生效，长期）**：不再就原厂成熟商业功能征询或给选项；相关实现细节一律以原厂为唯一依据。后续同类事项直接取证→实施→自测→提交，只在证据本身缺失时登记缺口。
② **缺陷（本批修复）**：原厂圆查找/直线查找结果显示各有「卡尺框」「卡尺框检测区」两行（rect，#0000ff/#ff0000），我方已有外观槽位 `ResultDisplayAppearance.CaliperBox`/`DetectCaliperBox` 与结果端口，但 `ResultGeometryRole` 没有对应角色、`ResultWorkspacePresenter.RoiStyle` 只映射 5 个角色、工具也没发布几何组——**两行开关勾了不画**。
③ **实施（框架 + 工具，一条链）**：`ResultGeometryRole` 增 `CaliperBox`/`DetectCaliperBox` → 渲染端 `RoiStyle` 映射到槽位（未知角色仍为空，不猜样式）→ 圆查找/直线查找输出实现 `IToolResultGeometryOutput`，把本次实际卡尺框按 `RoiDeclarations.Shape` 的 rectangle 发布（检测区＝实际参与拟合的框，`Coverage` 空则 `Unavailable`）。
③b **同批修主图形形状**：原厂「圆结果」是 `Type="circle"`（`IMVSCircleFindModuDisplay.xml:18`）、「直线结果」是 `Type="line"`（`IMVSLineFindModuDisplay.xml:18`），我方渲染端只会按 `rectangle` 四件套画主图形，等于把圆画成外接矩形。`ResultDisplayDescriptor` 增可选 `Circle`/`Line` 路径 + 声明期几何种类校验（错种类抛异常，两形状互斥），渲染端按声明选形状；两工具各补 1 条声明用例（含"把主图形声明成直线必须报错"）。
④ **验证**：`Tools.Find.Tests` **51/51**（新增 4 条：2 条几何组 + 2 条主图形形状）；全量 Release 0 错误；UI `Tool=CircleFind|LineFind` **13/13**、`Scope=Framework` **167/167**。**未验**：实机画面是否与截图逐项一致（需 agent-desktop 跑 Release 出图）。
⑤ **文档**：`docs/09-现行文档/结果渲染与性能.html` 在「已做」增一行、"历史演进"增「2026-11-29 卡尺框角色接线」；未新建同主题文档。
⑥ **下一步（按原厂直接做，不再征询）**：P4 其余项（结果表下沉、椭圆/扇环/线/点等剩余几何角色的工具发布）、P3 调试窗全链（`DiagramItem.IsOpenParams` 单实例与关窗三件事）、连续运行下沉到方案模型（`VmProcedure.cs:176-199`、`TitleMenueItemData.cs:1484-1512`）。

**2026-11-29 执行驱动语义收口（P1）+ 禁用节点整轮中断缺陷修复**：
① **缺陷（本批修复）**：`WorkflowExecutionEngine` 的就绪扫描只把"失败/取消/超时"和"跳过"传给后继，**没有处理"上游未执行"**。节点被禁用后自身记 `NotExecuted`，其后继既不算失败也不算跳过，永远不满足派发条件，最后在 `running.Count==0 && pending.Count>0` 处抛 `就绪队列无法派发节点` —— 只要图里禁用一个带后继的节点，整轮就崩。新增 `upstreamNotExecuted` 传播（后继记 `NotExecuted`、整轮不判失败），异常文案补上待派发节点清单便于定位。
② **用例（`DisabledNodeFlowTests` 3 条，修复前 2 红）**：禁用上游、禁用中间节点、禁用分支叶。`Execution.Tests` 22 → **27/27**。
②b **工具会话契约（D-3 固化）**：`ToolSessionContractTests` 2 条锁定 `RuntimeDirectorySnapshot.AcquireSession` 的真实规则——实现 `IReusableToolSession` 的工具只在**空闲**时复用（占用中再次获取必新建）、租约释放不销毁实例；未实现的每次新建并在释放时销毁。此前该规则只有代码、没有用例，工具作者无法判断"能否在会话里存状态"。
③ **规格入档**：`docs/09-现行文档/工作流与执行引擎逆向闭包方案-20261111.html` 新增第六节「执行驱动语义」D-1～D-7（触发入口唯一 / 顺序与就绪 / 并发 / 跳过与未执行 / 失败与流程 NG / 取消与停止 / 连续运行），逐条标证据等级并挂锁定用例；开头标注第一至五节为 2026-11-11 基线、未随实现同步。
④ **证据口径（重要）**：D-2「顺序与就绪」只到**部分证实**（真正调度在原生 `IMVS_ExecuteOnce_V30` 内，托管层无调度码）；D-3「并发」是**未取证**——`min(4,CPU-1)` 为我方实现选择，**不得对外声称与原厂一致**，已登记待补：实机用两个独立慢模块计时对比总耗时。已证实项：D-1（`VmProcedure.cs:1122-1133`、`ProcessManager.cs:277-297`）、D-5（`VmProcedure.cs:305-319`）、D-6（`ProcessManager.cs:400-418`）、D-7（`TitleMenueItemData.cs:1484-1512`、`VmProcedure.cs:747-760`）。
⑤ **已知差异（记录不改）**：原厂连续运行开关在方案对象上（`VmSolution.Instance`），本方在主窗口 VM / SDK 宿主的运行对象上；影响面仅"多宿主/多窗口共享同一方案"。是否下沉到方案模型属产品决定，本批不动。
⑥ **验证**：全量 Release 0 错误；`Execution.Tests` **27/27**；`WorkflowGraph.Tests` **43/43**（需 `S2_PRODUCT_ROOT=Release/SunEyeVision_v1.0.0/SunEyeVision`、`S2_CASE_ROOT` 临时目录）；UI `Scope=Framework` **167/167**。
⑦ **未做**：D-3 实机计时取证；连续运行状态下沉（P2 ②）；调试窗全链（P3）；渲染收敛（P4，其中"卡尺框/卡尺框检测区"外观槽位已声明但**无消费者**，见 `ResultWorkspacePresenter.Display.cs:328-336` 只映射 5 个角色）。

**2026-11-29 绑定域两批落地 + 图测试清零**：
① 绑定语义（`16617ef50`）：新建连线不再写 `OriginId`，断线按"来源节点"退订（对齐 `VmProcedure.cs:846-856` 的 IO 退订），删除校验/剪贴板/片段里的连线归属逻辑；`ReferenceSetting.RebindingReason` 暂留（变量线延后）。
② 格式收口（`b23d69d6c`）：`ReferenceSetting` 删 `OriginId` → `schemaVersion 6→7`（可读 5–7，升级只剥 OriginId、保留 RebindingReason）；执行/编辑/Blob 工具/9 个测试文件同步收口。
③ 图测试清零（本批）：4 条用例硬编码旧 Blob 参数 id `field:43bda…`，改为从 `draft.SettingsSchema` 动态取"可引用 Int64"端口；`FragmentBuilder` 的签发校验 `GlobalIndex<=0` 与"节点编号 0 基"冲突，改 `<0`。`WorkflowGraph.Tests` 由 38/43 转为 **43/43**。
④ **验证**：全量 Release 0 错误；`Persistence.Tests` 63/63；`CanonicalCodec` 3/3；`RuntimeQuery` 7/7；`BlobAnalysis` 156/156；`Tools.Find` 47/47；`Execution` 22/22；UI 会话 12/12。
⑤ **未做**：驱动语义（P1）、调试窗全链（P3）、渲染收敛（P5）、`RebindingReason` 字段删除（等变量线）；`Application.Editing.Tests` 仍受载荷哈希环境限制。

**2026-11-29 分层取证计划启动：P0 首批 + 运行域唯一判定 + 持久化未知字段收口**：
① **文档基线**：渲染归属/共享空间/命令触发三层判定并入 `docs/09-现行文档/结果渲染与性能.html`（8 节、GAP-01～06），未新建同主题文档。
② **P0 首批**：能力台账 36 → **48 项**（新增 CAP-37～48：方案生命周期 4 / 节点操作 4 / 调试窗动作 4；已证实 3、部分 3、待取证 6），新增 `docs/collaboration/evidence/入口清单-20261129.csv`（A 程序集 11 / B 原厂入口类 12 / C 我方入口 17 / D 差集 3）。方法发现：原厂菜单项由 `TitleMenueItemData` **动态构造**，入口清单必须按数据构造点提取，不能按 XAML `Command=` 抓。
③ **运行域（#22）**：新增 `Application/WorkflowRunAvailability` + `DocumentSession.GetWorkflowRunAvailability`，四处入口（页签 / 工具栏 / 概览 / 连续运行）统一消费同一份结果；文案按原厂结构"流程:序号 节点名 原因"（节点类）/ "流程 原因"（结构类）；`RunFormalWorkflowsAsync` 开跑前拦截，`ExecuteRunWorkflow` 额外选中首个阻塞节点。证据：`VmModuleSetDecorator.cs:124`、`VmModuleExtern.cs:2098`、`zh-cn.xaml:3784`、`Category.cs:23,135-139`、`Command_FixtureModule.cs:96`。
④ **持久化（#13）**：`SolutionDocumentReader` 对非动态工具不再 `ignoreUnknown`，动态工具展开后再严格解析一次；原遗留失败用例 `Unknown_declared_field_or_old_node_configuration_is_rejected` 转真通过。
⑤ **验证**：全量 Release 0 错误；`Persistence.Tests` **63/63**；UI `RunAvailabilitySessionTests`+`DocumentFilesSessionTests` 12/12；`Scope=Framework` **167/167**。**未验**：节点"被选中"的端到端路径（夹具无法稳定制造节点级未就绪，需"引用失效"场景）；`Application.Editing.Tests` 仍受载荷哈希环境限制。
⑥ **未完成**：绑定域 #11/#12（删 `RebindingReason`/`OriginId`，需再升格式版本 + 迁移）、连续运行下沉 #15、工具调用入口契约 #24、P0-2 六项待取证入口 #32。

**2026-11-29 M0 护栏完成 + 字段身份空间统一（框架缺陷治本）**：开工 M0 时按"护栏先行"写了一条覆盖**全部已准入工具**的声明守卫，第一次跑就暴露出**8 个声明型工具无法保存方案**（`BlobLabels` / `ColorExtract` / `DivideImage` / `FrameMean` / `GrayMatch` / `IntensityMeasure` / `MarkFind` / `PixelCount`），抛 `Combined input, settings and display field identities must be unique.`；与上一轮圆查找/直线查找同属一类，但根因不在工具而在框架。
① **根因**：执行契约与设置契约是同一批字段的两份声明（原厂 `IMVSBlobFindModu.xml` 的 Input 段只声明图像/ROI 端口，参数在 `IMVSBlobFindModuAlgorithm.xml`），`ManifestCompiler.ExecutionSchema` 把参数端口作为"可选输入"并入执行契约；运行期准入（`AdmittedToolConfiguration.cs:242-246`）、节点创建（`DocumentSession.NodeCreation.cs:32-38`）、引用选择（`ReferenceSelections`）都按 id 归并，唯独持久化（`FrozenToolDeclarations.cs:26-28`）与执行快照（`ExecutionNodeSnapshot.cs:87`）要求并集唯一，于是"能建、能跑、存不了"。
② **治本**：新增 `src/Plugin.Contracts/ToolFieldSpace.cs` 作为字段身份空间唯一实现（执行∩设置=同一字段，类型/存储必须一致；显示字段独占身份，默认值按 id 合并），并把 11 处并集构造统一到它：`FrozenToolDeclarations`、`DeclaredFieldJson`、`SolutionDocumentReader`、`NodeCreation`、`NodeClipboard`、`RootConfigurationValidation`、`AdmittedToolConfiguration`（含动态子项重建）、`ExecutionNodeSnapshot.BindingTargets`。**未改任何工具实现**，8 个工具同时恢复可保存。
③ **护栏**：`NodeCreationDeclarationTests` 增加"按保存路径的同一构造逐工具冻结声明"（全量工具）与自检用例（同字段两份声明允许；显示重名、类型冲突拒绝）；`FrozenToolDeclarationsTests` 按新规则改写 4 条。M0 第 3 项（圆查找改造前 12 条现象快照）**部分完成**：已有验收图 001–004 与 ui-01..ui-20，逐条矩阵待 M3 渲染落地后补齐。
④ **验证**：全量 Release 0 错误；守卫 4/4（修复前 8 工具失败）；`Domain.Tests` 冻结 5/5；`Tools.ImageProcessing.Tests` 70/70；`Tools.Find.Tests` 47/47；`BlobAnalysis` 156/156；`Execution.Tests` 22/22；`Persistence.Tests` 55/56；UI 实链 PixelCount 保存→重开保真 1/1。**未验**：UI 全量套件、`Application.Editing.Tests`（需 `SUNEYE_EDITING_TEST_PAYLOAD`，且当前工作区测试侧与载荷侧 `SunEyeVision.Foundation.dll` 哈希不一致，属环境前提）。
⑤ **遗留**：`SolutionDocumentReader` 对未知字段传 `ignoreUnknown:true`，真未知字段被静默丢弃，与 `SolutionDocumentReaderTests.Unknown_declared_field_or_old_node_configuration_is_rejected` 断言冲突；正确做法是"动态展开前容忍、展开后仍未知则拒绝"，已列为 M1 持久化收口附加项，本轮未改（避免在验证窗口内扩大改动面）。

**2026-11-29 证据封口（E3–E8）+ 框架层实施方案与计划（未开工）**：
① **补证结果**（全部①级，回填台账第九节）：调试窗状态＝节点级 `DiagramItem.IsOpenParams`（`DiagramItem.xaml.cs:46,196-204,464,471-473`），与 `MainWindowData.IsOpenParams`（运行界面替换）同名不同义；执行唯一链 `VmProcedure.Run()→SyncExecuteOnce(ID)`（`VmProcedure.cs:1120-1150`）；**原厂不存在"悬空绑定"语义**——删连线只 `source.NextModules.Remove(target)`、不碰目标参数（`VmConnectionDecorator.cs:195-203`）；结果对象由 DynamicIO 自动生成并过滤 `ModuStatus/ResultShow/ModuRunTime`（`ShellHelper.cs:330-372`）；连续运行＝方案级 `IVMRun.ContinuousRunEnable`（`TitleMenueItemData.cs:1502-1512`、`VmProcedure.cs:176-190`）；161 个模块 `displayType`：未声明 139 / IMAGE 5 / NONE 5 / IFBRANCH 3 / COMMUNCATION 3 / SHELL 2 / FUNCTION·PROCESS·GROUP·TIMER 各 1，圆查找/直线查找均未声明（矩形）、priority 8/12。台账状态更新为 **23 已证实 / 12 部分 / 0 待取证**。
② **方案**：`docs/05-框架架构/2026/11/29/框架层能力补齐实施方案与实施计划-20261129-141628.html` —— 36 项能力收敛为 6 个能力域（D1 绑定 / D2 运行 / D3 调试窗 / D4 渲染 / D5 声明 / D6 节点），按 P0 护栏 → P1 绑定+D2 运行（同片）→ P3 调试窗 → P4 渲染 → P5 声明与节点收口 → P6 圆查找标杆验证，共 5 个里程碑 M0–M5；每片给出目标/边界/交付/验证标准/出口；附 12 条端到端验收矩阵与"工具薄度"grep 硬指标。
③ **未开工**：按用户要求先证据、后实施。开工前需拍板两件事：**(a)** P1 删 `OriginId` 会改 `.solution` 结构，需同批 `schemaVersion+1` 与迁移器；**(b)** 原厂无悬空绑定语义，我方 `RebindingReason` 是删是留需确认。

**2026-11-29 框架层能力清单（36 项）+ 证据台账（实施前置门禁）**：按用户要求，框架层开发前先建统一清单、逐项挂证据，证据不齐不实施。产出 `docs/05-框架架构/2026/11/29/框架层通用能力清单与证据台账-20261129-140932.html`：
① 能力总表 36 项，覆盖 A 工具箱建节点 / B 选中与拖动 / C 调试窗 / D 参数页 / E ROI 子体系 / F 绑定 / G 运行控制 / H 结果显示八组，每项含消费者、原厂证据、证据状态、我方实现位置、缺口编号（GAP-x）。
② 证据状态：21 项已证实（①级行号/②级配置原文）、13 项部分、**仅 2 项待取证**（CAP-13 调试窗结果归属、CAP-25 悬空绑定交互）。本轮新补的①级证据：`Category.cs:23,138-145`（原厂可运行判定 `CanTriggerRun→CanTriggerExecute`）、`Command_FixtureModule.cs:96`（`VmModule.IsReady`）、`Connection.xaml.cs:90-110,227-243`（原厂绑定真值＝Connection 两端引用）、`DiagramItem.xaml.cs:46,196-204,464,471-473`（窗口打开是节点状态 `IsOpenParams`）、`ShellHelper.cs:354`（结果输出按 `ModuShow/ResultShow` 名称分派）。
③ 补证批次 E1–E8 标明工具与目标（decompiled grep / REA Ghidra / 原厂实机），E1/E2 已完成，E3 部分，E4/E5 待补。
④ 实施顺序 S1 绑定与运行判定 → S2 调试窗生命周期 → S3 结果绘制 → S4 声明契约硬化 → S5 工具侧删减；S1 前必须先确认 `schemaVersion` 与迁移器（改绑定模型会动方案格式）。
**本批不做实施**，按纪律等 E1–E8 结论齐备或确认"原厂无此语义"后再开工。

**2026-11-29 查找工具界面验收（agent-desktop 实跑）+ 框架层对齐任务说明**：本轮不再只跑单测，用 agent-desktop 驱动 Release 真机走了一遍「建节点 → 保存方案 → 打开方案 → 执行 → 看结果」，产生两个结论：
① **发现并修复阻塞缺陷**：圆查找/直线查找把 ROI 端口（`input.roi.local`、`input.roi.*`、`input.pose.*`）同时写进**执行契约与设置契约**，保存方案时 `Domain.Persistence.FrozenToolDeclarations:26-28` 校验三份 Schema 并集唯一性直接抛 `Combined input, settings and display field identities must be unique.`，即**这两个工具此前无法保存方案**。修法：设置契约不再重复声明 ROI/Assist 端口（端口只留在 `Describe()`，与 DivideImage/BlobLabels 的 manifest 通道一致），并新增守卫用例 `Combined_input_settings_display_identities_are_unique`（两工具，31 个重复 id 归零）。改动后实机保存成功（`circle-find-acceptance.solution`）。
② **暴露框架层五处联动缺口**（详见任务说明文档）L1 图像源绑定三处真值（`CandidateInputValidation.cs:73-91` 要求 `OriginId=connection:<edgeId>`，外部生成/迁移方案必失败）、L2 运行入口三套判定（工具栏禁用而页签可用）、L3 调试窗执行与主界面结果两条通道、L4 参数行↔ROI 几何绑定未声明化、L5 结果显示几何零绘制消费者（`grep CaliperBox src/Plugin.Wpf src/UI` = 0）。
产出：`docs/01-方案设计/2026/11/29/查找工具原厂差异取证与框架层对齐任务说明-20261129-140514.html`（原厂逐项取证清单、5 处联动、F1–F8 能力归属、落地 SOP、G1–G7 缺口、T1–T8 任务拆解、证据边界）。
验证：全量 Release 曾 0 错误（本轮改动后 `Tools.Find.Tests` 47/47、UI `Tool=CircleFind|Tool=LineFind` 13/13）；实机截图与方案在 `.testdata/agent-desktop/find-acceptance/`。**未做**：F5 结果绘制、F4 运行判定、F2/F3 调试窗生命周期、原厂同图对照（任务说明 T3–T8）。

**2026-11-29 圆查找/直线查找执行算法（S7）已落地**：原厂算法本体是 IPP 自研原生库（`mvd_algorithm.dll` 52MB，非 HALCON、无托管代码，见取证文档 14.2），内部数学不可取；按用户授权改用 HALCON 等价实现，只保证参数语义与输出口径一致，**不声称逐值同构**：
① 新增 `CaliperMeasure`（`GenMeasureRectangle2` + `MeasurePos` 剖面求边，按边缘极性/边缘类型/反向挑选，支持屏蔽区过滤）；
② 新增 `CaliperFitting`（`FitCircleContourXld`/`FitLineContourXld`，初始拟合×拟合方式映射到 HALCON 算法白名单）与 `RoiCaliperGeometry`（ROI 形状/继承/整图 → 卡尺框 + 检测区域）；
③ `CircleFindSession`：卡尺求边 → 按剔除距离/剔除点数迭代剔除 → 圆拟合 → 5 组判据 → 输出圆/圆心/拟合误差/卡尺框/卡尺框检测区/检测区域/扇环/屏蔽区点数·点·字符串/结果行；
④ `LineFindSession`：卡尺求边（含反向）→ 剔除 → 直线拟合 → 角度归一化/期望角度±容忍 → 拟合点数/角度/拟合误差判据 → 输出角度/拟合误差/卡尺框/检测区域/屏蔽区/结果行；继承矩形按长轴合成射线；
⑤ 顺带修复共享契约 `RoiInheritanceMaterializer` 取行数的缺陷（「按区域」单记录来源与「按参数」标量成员原先抛 `A sequence declaration is required.`），两个工具的继承来源记录类型改用平台同一份 `SourceRecordType`。
验证：全量 Release 0 错误；`Tools.Find.Tests` 46/46（含 12 条新执行链用例）；`Plugin.SDK.Tests` 卡尺/ROI 16/16；UI `Tool=CircleFind|Tool=LineFind` 13/13；BlobAnalysis 参数/ROI 60/60。
未实现（如实记录）：初定位组（`CoarseDetectFlag`/下采样系数/圆定位敏感度）、投影宽度（`ProLength`/`RegionWidth`）、位置修正参与执行（Assist 目前只做 UI 声明）、结果显示中「圆结果/直线结果/通过线/轮廓点」的实际绘制；这些参数不影响当前计算，缺口见取证文档 15.4。

﻿**2026-11-29 圆查找/直线查找「卡尺整链」B1–B4 已落地（B5 收口）**：按取证文档 `docs/07-工具逆向/圆查找与直线查找-卡尺迁移原厂取证-20261129-043057.html` 第 13 节实施，四个提交：
① **B1 执行端卡尺（`5d607dc19`）**：`RoiDocumentValue.ShapeType` 增卡尺字段（line-start/line-end、direction-x/y、radius、caliper-width/height/num/angle、major-arc、clockwise），`ValidateShape` 接受 line-caliper / circle-caliper / sector-caliper 并按执行端口径校验（宽≥1、高≥3、数量≥1、半径>0、角度 0–2π）；此前卡尺形状无法写进 ROI 文档，执行端分支不可达。`RoiDocumentRasterizer` 卡尺并集改 `HOperatorSet.Union2` 静态算子。新增 `RoiDocumentRasterizerCaliperTests` 11 条（框数、并集面积、count=1、最小宽高、整圆 vs 扇形边界、输入域裁剪、禁用条目）。
② **B2 圆查找 S1/S4（`0a1031efd`）**：新增 `CircleFindRoi`（形状白名单 Box/CircleCaliper/SectorCaliper，整图来自 FullScreenEnable=True；InheritWayGroup2 四档；ExternROI 屏蔽区+掩膜继承；AssistGroup 位置修正三件套）；设置契约增 `RoiType`、`roi.position-correction`、扇环半径成对行（10/100，1..10000）；运行参数页改平铺无标题一行，下采样系数/圆定位敏感度改由「初定位」条件显隐，剔除距离/投影宽度/初始拟合/拟合方式收进底部「高级参数」折叠；文案按 13.12 改（最后一条、从黑到白、全局/局部、最小二乘/huber/tukey）。
③ **B3 直线查找 S1/S4（`3d7afa778`）**：新增 `LineFindRoi`（只有 LineCaliper、`FullScreenEnable=False`；InheritWayGroup 两档；无圆形来源）；`RoiEditDeclaration` 增 `FullScreenEnable` 声明，框架 `NativeRoiEditHost` 据此决定形状行「整图」按钮；运行参数平铺一行 + 高级折叠 5 行（角度拟合约束在折叠区内，开启后才出期望直线角度/直线角度容忍范围）；文案按语言包改。
④ **B4 输出与显示（`eae3f89cf`）**：圆增 CaliperBox/DetectCaliperBox/ROI/OutputAnnulus/BlindPolygon*，线增 CaliperBox/DetectCaliperBox/ROI/BlindPolygon*；`ResultDisplayAppearance` 增 CaliperBox/DetectCaliperBox 槽位；结果显示页圆 11 行、线 7 行（位置修正开启 9 行、无文本行），色值按 Display.xml（#0000ff/线宽 2、ExternROI 透明度 0.5、贯穿线默认闭眼），基准点/运行点以 ParentConditions 挂位置修正开关。**验证**：每批全量 `-t:Rebuild` 0 错误；`Tools.Find.Tests` 31/31、UI `Tool=CircleFind|LineFind` 11/11、ROI 工具回归（含 IntensityMeasure/PixelCount/ColorExtract/BlobAnalysis/DivideImage）38/23 条、`BlobAnalysis` 156/156、`ImageProcessing` 68/68、`Plugin.SDK.Tests` 337/341（4 项为既有环境前提缺失）。**未做/待验**：① 执行端圆/线检测算法仍返 `CIRCLEFIND_ALGORITHM_PENDING`/对应诊断，卡尺框与 ROI 输出端口的实际数值需 S7（**2026-11-29 已由 S7 落地，见本文件顶部本批摘要**）；② 卡尺框在结果区的绘制随 S7（**仍未做**）；③ 显示行样式弹窗「粗细」已按用户裁决取原厂界面读数 1.00（卡尺框/卡尺框检测区两行，XML 的 linewidth=2 作为原厂声明值留档）；④ 结果显示页行数未在 UI 层断言（图形行控件不暴露字段身份），由声明层与组合配置断言覆盖；⑤ 「卡尺数量改值后卡尺框即时重排」仍只有源码级证据。索引已重建（`docs/00-索引/文档索引.html`、`主题台账.html`）。**后续两项已先取证、待统一实施**（见同一取证文档第十四节）：S3 卡尺数量单源已源码级闭合（真值=ROI 几何 `caliper-num`，参数行是双向编辑口；圆默认 30、线默认 6，算法侧 `RadNum` 只是声明默认值按 `AlgorithmIndex=0x0006` 下发）；S3 已按该证据**统一实施**（`RoiEditDeclaration.CaliperCountFieldId` + 绘制种子 + 行↔几何双向；圆 3..1000、线 2..1000 夹取），直线不再出现“设置 20、画面 6”。S7 执行算法两模块均为原生 PE（无 CLR 头），导入 MVD 家族库，算法本体依赖 52MB 的 `mvd_algorithm.dll`（Intel IPP 系，非 HALCON），接口与结果字段已可取、内部数学需原生定点分析，暂不实现。（2026-11-29 处置：经用户授权改为 HALCON 等价实现，见本文件顶部摘要与取证文档第十五节。）

**当前持续追踪目标（goal，2026-11-28 重新启用）**：与任务板同步推进「框架层严格迁移 B 批实施」。#64 B2、#65 B3 已闭环；#80 EE 收尾、#74 EF 取证已闭环；#75 已核对 14 个已实现工具的列与图像对象，并补上 ArrayMatch 数组列能力（台账 §6.130–§6.143）；#81 标记查找尺度两列已闭环。余下 147 个工具随 B5 补。顺序 #66 B4 → #67 B5 → #68 B6，B4 仍被 #75 阻塞。**纪律**：证据不足必须继续逆向补齐，不得把"没查到"记成"不可达"。**本轮纠错记录（含方向纠错）**：① 图像对象"受阻于契约"是误判——`Rows` 形态不校验结果字段；② 标记查找先被判"无缩放数据"（误），再被判"要补 aniso 缩放搜索"（也误）——实际原厂 `RangScale/RangScaleX/RangScaleY` 全部 `IsAbandon="True"` 且范围默认 [1,1]，不搜索缩放，两列恒等于模型尺度 1（台账 §6.143 已更正 §6.138）。证据基准＝台账 `§6.86–§6.143`。每任务闭环：取证→台账对照→最小成片→定向构建与 `--filter` 用例→回填→中文提交→`TaskUpdate completed`。

**2026-11-29 Blob 节点树首例已落地**：按原厂证据（`IMVSBlobFindModuAlgorithmTab.xml:99-110`、`ROISelecter.cs:1845-1849`、`ParamUserControl.xaml.cs:45-52`、`UserTempConverter.cs:30-37`）给 Blob 增加 `RoiType` 整数节点（旧方案缺省 0），编译器把 `ROISelecter` 编成普通节点行（`DisplayType=ROISelecter`、按 XML 位置），平台按类名取模板并把 ROI 编辑控件挂进该节点行，形状选择写回 `RoiType`；ROI 控件与编辑宿主的创建/释放已归框架，工具不再持有 ROI 组装生命周期；4 条会话用例改为断言节点身份/模板/字段状态。验收全绿：全量 `-t:Rebuild` 0 错误、`BlobAnalysis.Tests` 156/156、`Tool=BlobAnalysis` 4/4、抽 `Tool=PixelCount` 9/9、`Tool=ColorExtract` 6/6。**未做**：其它工具的 `StandardBasicPage` / Assist 容器尚未删除，按工具迁移时逐个收口。下一步按用户决定依次迁移 BlobLabels → ColorExtract → PixelCount，每个工具实施前先取该工具原厂 AlgorithmTab/Display/Group 证据，完成一个提交一个。

**2026-11-29 后续工具准入门（用户确认）**：每个工具迁移前必须先确认该工具自己的原厂取证，至少覆盖 AlgorithmTab、Display/Cs、Group 三类，并能落到文件路径+行号；缺哪类先补哪类，不用相似工具推断。BlobLabels 已确认：`C:/Program Files/VisionMaster4.4.0/Applications/Module(sp)/x64/Location/IMVSBlobFindLabelsModu/IMVSBlobFindLabelsModuAlgorithmTab.xml:20-29`（`RoiType`，`ROISelection=Box SectorRing Polygon`）、同目录 `IMVSBlobFindLabelsModuDisplay.xml` / `IMVSBlobFindLabelsModuCs.xml` 已随模块核对，`docs/07-工具逆向/decompiled/ModuleControls/IMVSBlobFindLabelsModuControl/.../ThresholdAreaPanel.xaml` 为 Display 证据，`docs/07-工具逆向/decompiled/Groups/Group.xml:42/243` 为共享组证据；另见 `docs/evidence/bloblabels-review-20261118.json:5-21` 与 `docs/collaboration/acceptance/D2v2-对照-BlobLabels.md:1-5`。**2026-11-29 BlobLabels 节点树迁移完成**：按已确认原厂证据（`IMVSBlobFindLabelsModuAlgorithmTab.xml:20-29` 的 `RoiType` / `ROISelection=Box SectorRing Polygon`，Display 面板与 `Group.xml:42/243`）新增 `RoiType` 整数节点，`RoiEdit` 补齐节点身份、Assist 开关、形状白名单与区域类型选项；编辑器删除 `NativeStandardBasicPage`，ROI/Assist 组装由框架按声明创建释放。验收：全量 Rebuild 0 错误，Inspection 工具用例 35/35；`Tool=BlobLabels` 当前无专用会话用例（未新增占位），BlobAnalysis 156/156、Tool=BlobAnalysis 4/4、PixelCount 9/9、ColorExtract 6/6 均回归通过。下一步 ColorExtract → PixelCount，仍按“边取证边实施”。

**2026-11-29 ColorExtract 节点树迁移完成**：按原厂 `IMVSColorExtractModuAlgorithmTab.xml:14-22` 的 `RoiType`/`ROISelection=Box SectorRing Sector` 增加普通节点，RoiEdit 补齐节点身份、Assist 声明与“无区域类型/掩膜行”语义；编辑器删除 `NativeStandardBasicPage`，ROI/Assist 生命周期归框架，运行参数页通过 `RoiHostReady` 复用同一形状状态。验收：全量 Rebuild 0 错误，`Tool=ColorExtract` 6/6；BlobAnalysis 156/156、Inspection BlobLabels 35/35、Tool=BlobAnalysis 4/4、Tool=PixelCount 9/9 回归通过。下一步 PixelCount。

**2026-11-29 PixelCount 节点树迁移完成，Blob/BlobLabels/ColorExtract/PixelCount 四个范本已收口**：PixelCount 按原厂 VA `IMVSPixelCountModuVAAlgorithmTab.xml:20-31` 的 `RoiType`/`ROISelection=Box SectorRing Sector` 增加普通节点，RoiEdit 补齐区域类型、掩膜、Assist 身份；编辑器删除 `NativeStandardBasicPage`，ROI/Assist 生命周期归框架，ROIAreaType=图像类型时由节点可见性源隐藏位置修正行。验收：全量 Rebuild 0 错误，`Tool=PixelCount` 9/9；BlobAnalysis 156/156、Inspection BlobLabels 35/35、Tool=BlobAnalysis 4/4、Tool=ColorExtract 6/6 回归通过。后续工具继续沿用同一范式，逐个取证、实施、提交。

**2026-11-29 DivideImage 节点树迁移完成（第五个范本，顺带补上原厂两档继承组）**：原厂 `IMVSDivideImageModuAlgorithmTab.xml:4-32` 的基本参数页 = `ImageSourceGroup` + `Tab_ROI Area`（`RoiSelectGroup` → `ROISelecter RoiType`（`ROISelection=Box`、`SelectType=Single`、`FullScreenEnable=True`、`CustomVisible=False`）→ **`InheritWayGroup`** → `AssistGroup`），`:85-103` 整段注释掉 `ResultShow`；`IMVSDivideImageModuCs.xml:65-84` 与 `Display.xml:14-35` 已核（`OutputBox` 为 `rect` 数组、`Data Record="Module Status:{0} "`）。**新发现的框架缺口**：原厂 `InheritWayGroup`（`Group.xml:981-1030`，2 档：按区域/按参数）与 `InheritWayGroup2`（`Group.xml:1308-1333`，4 档）是同一个四档模型的不同子集，而框架 `SpecFrom` 固定出四档，硬套会多出原厂没有的两档。**处置**（按证据、不加自造机制）：`RoiEditDeclaration` 增 `InheritOptions`（档位序号 0..3 + 语言资源键），`NativeRoiGroupComposer.SpecFrom` 按声明生成 `InheritedModes`/`InheritedModeLabels`/`InheritedModeSlots`，`NativeRoiUiDraftControls` 用页面档位 → 原厂档位的映射决定显示哪组来源行（缺省仍是四档，既有工具行为不变）；DivideImage 声明 `[0 按区域, 1 按参数]`。工具侧按范式加 `RoiType` 普通节点、`RoiEdit`（Box、无区域类型/掩膜行、Assist 12 行），编辑器删 `NativeStandardBasicPage`。验收：全量 `-t:Rebuild` 0 错误；`ImageProcessing.Tests` 68/68（含补上 ColorExtract 遗留的 `RoiType` 断言——该用例自 ColorExtract 迁移起就未同步，属本批一并修）；`Tool=DivideImage` 4/4；回归 `Tool=PixelCount|ColorExtract|BlobAnalysis` 19/19、`BlobAnalysis.Tests` 156/156、Inspection `~BlobLabels` 35/35。剩余 `StandardBasicPage` 使用者只有 IntensityMeasure，迁移后统一清理旧路径。

**2026-11-29 IntensityMeasure 节点树迁移完成（第六个范本，旧 `StandardBasicPage` 使用者清零）**：原厂 `IMVSIntensityMeasureModuAlgorithmTab.xml:9-40` 的基本参数页 = `ImageSourceGroup` + `Tab_ROI Area`（`OutputMaskImageGroup` → `InputMaskImageGroup` → `RoiSelectGroup` → `ROISelecter RoiType`（`ROISelection=Box SectorRing Polygon Sector`、`FullScreenEnable=True`、`CustomVisible=False`）→ `InheritWayGroup2`（四档）→ `AssistGroup`）；`Display.xml:24-84` 与 `Group.xml:2605-2690` 已核。工具侧按范式加 `RoiType` 普通节点、`RoiEdit`（区域类型 `ROI Area Type`、掩膜图像、输出掩膜、四档继承、Assist 12 行、无 ExternROI 屏蔽区组），编辑器删 `NativeStandardBasicPage`。**同批修掉两处框架层口径**：① 掩膜图像行不再挂在 `ShowMaskGroup`（ExternROI）开关下——原厂 `InputMaskImageGroup` 的 MaskImage 只由“区域类型=图像类型”触发（`Group.xml:2640-2673`），本工具没有屏蔽区组也要能显示；② 掩膜图像/输出掩膜/区域类型三行标题缺省改为按原厂语言键解析（`Mask Image`→掩膜图像 `zh-cn.xaml:2812`、`OutputMask`→输出掩膜 `:2470`、`ROI Area Type`→ROI区域类型 `:2811`），不再写自拟中文。新增 `IntensityMeasureParameterInteractionTests` 4 条真实会话断言（页签、四档继承到圆形参数行、图像类型隐藏位置修正并显示掩膜图像、位置修正联动 Assist）。验收：全量 `-t:Rebuild` 0 错误；`LogicData.Tests` 98/98、`Measure.Tests` 14/14、`ImageProcessing.Tests` 68/68、`BlobAnalysis.Tests` 156/156、Inspection `~BlobLabels` 35/35；UI `Tool=IntensityMeasure|PixelCount|ColorExtract|BlobAnalysis|DivideImage` 27/27。**发现（非本批引入，已用“把两个框架文件退回 `5c78047be~1` 版本再跑”证实）**：`EditorDebugSessionTests` 两条 Blob 掩膜用例（`Blob_mask_drawing_display_and_inheritance_survive_save_and_reopen`、`Actual_blob_roi_keeps_its_source_frame_during_drawing_and_rejects_a_retired_viewport`）在节点树迁移后即为红（`Scope=Framework` 167 项里 2 项失败），表现为「掩膜来源选择被立即写进 consumer 配置（应留在草稿）」与「双图关闭后掩膜会话未被退役、`CompleteDraw` 仍返回 true」；需单独定位（嫌疑集中在 ROI 控件从“锚点插行”改为“节点模板槽”后的挂接/退役时序）。**2026-11-29 旧标准基本页路径已删除**：`NativeStandardBasicPage`/`NativeStandardBasicPageSpec`、`ToolSettingsViewOptions.StandardBasicPage` 选项与 `DeclaredSettingsView` 里的对应分支/释放一并不再存在（六个工具全部走 `ComposeRoiFromDeclaration`）；工具侧 `*Roi.Add`/`*Assist.Add` 与配套 `Sources` 已删除（PixelCount/BlobLabels/ColorExtract/DivideImage/IntensityMeasure 共净减 421 行，并清掉随之失效的 using）；`NativeRoiGroupComposer.Compose`（spec 重载）保留给轮廓匹配训练区（`ContourMatchRoiComposer`/`ContourMatchTrainingRoiEditor`）。验收：全量 Rebuild 0 错误；UI 五工具 27/27、`ImageProcessing` 68/68、`LogicData` 98/98、`Measure` 14/14。**2026-11-29 两条 Blob 掩膜用例已修绿（`Scope=Framework` 167/167，全量 UI 448/448）**：定位到两个框架口径缺口，都不在工具侧——① **屏蔽区来源未随「绘制」清空**：原厂 `ExternROI` 触发器在继承状态隐藏时执行 `SetValueNullOperaion`（`Group.xml:2489-2530`）；节点树路径下 ROI 控件由“锚点插行”改为“节点模板槽”后，原先由工具 `NativeRoiUiDraftControls.Changed → BlobSupportedWindowState.RefreshAcceptedInputs` 触发的清空不再发生。处置：清空动作收回框架，`NativeRoiUiDraftControls` 切到「绘制」时清屏蔽区来源（`ClearMaskSource`，未接纳直接报错），工具不再各自实现同一触发器。② **待提交 ROI 未纳入捕获判定**：`DeclaredSettingsView.HasPendingEdits`/`TryCapture` 只看设置行与输入组合，ROI 控件挂进节点模板槽后其待提交状态不再属于设置行，导致绘制中仍能捕获。处置：把 `_roiHost.HasPending` 纳入 `HasPendingEdits` 并在 `TryCapture` 前拦截（“ROI 区域编辑尚未完成”）。验收：全量 `-t:Rebuild` 0 错误；`Scope=Framework` 167/167；全量 UI 448/448；Inspection 162/162、BlobAnalysis 156/156、ImageProcessing 68/68、LogicData 98/98、Measure 14/14。定位方法记录：用临时诊断改写真实用例的断言文案打印 `heldCurrent/activeDraw/hostPending/parents`，确认 pending 真实存在但未被视图统计，再撤掉诊断还原断言。

**2026-11-29 圆查找/直线查找「卡尺」原厂取证完成（只取证，未改码）**：用户指出这两个工具本来就是卡尺工具，卡尺不搞定工具就没法搞定。产出 `docs/07-工具逆向/圆查找与直线查找-卡尺迁移原厂取证-20261129-043057.html`，关键结论：① 卡尺不是 ROI 组，而是 `ROISelecter` 的几何取值——圆查找 `ROISelection=Box CircleCaliper SectorCaliper`（`IMVSCircleFindModuAlgorithmTab.xml:21`，FullScreenEnable=True），直线查找只有 `LineCaliper`（`IMVSLineFindModuAlgorithmTab.xml:21`，FullScreenEnable=False）；② 两个工具都有 `ExternROITypeGroup`（屏蔽区，切绘制清值 `Group.xml:2489-2545`）与 `AssistGroup`，继承档位圆为 `InheritWayGroup2` 四档（`Group.xml:1308-1333`）、线为 `InheritWayGroup` 两档（`Group.xml:981-1030`）；③ 卡尺数量是运行参数 `RadNum`（默认 30，3..1000，`…Cs.xml:111`）/`RayNum`（默认 20，2..1000，`:105`），结果另有 `CaliperBox`/`DetectCaliperBox`（`…Cs.xml:357-365/331-339`，显示色 #0000ff、线宽 2）；④ 我方卡尺几何与渲染件已迁入但零工具消费（`RoiGeometryEditing.cs:8/55-70/104-109`、`NativeRoiProjection.cs:454-478`、`LineCaliperROI.cs`），两工具当前只有 `input.roi` 引用端口、无 RoiType 节点、无卡尺输出。未确认项已列：`RadNum` 与几何 `caliper-num` 的权威关系（在原生 `VM.PlatformSDKCS.RoiManager`）、Expand 圆用 `VisibleOperation`/线用 `HiddenOperation` 的实际显隐、`RangRadius` 归属（Algorithm.xml 无该默认值）。下一步按文档第八节 S1→S7 批量迁移。

**2026-11-29 卡尺取证三项未确认项已闭合（同文档第十二节）**：① 卡尺数量不是独立参数——`RadNum`/`RayNum` 在 AlgorithmTab 里带 `<ROIBindingPath>CaliperNum</ROIBindingPath>`（圆 `:155-167`、线 `:124-136`），`Integer_CircleFind.BindingPathA` 实现为 `"ROISourceData.CurROIData." + ROIBindingPath`（`XmlParser/…/Integer_CircleFind.cs:18-27`），即参数行双向绑定 ROI 几何的 `caliper-num`，迁移时不新增设置字段；② `Expand` 的真实语义是“折叠同时移除订阅入口”——`Expand.cs:13-33` 沿触发器写 `IsDeleteSubscribeA`，圆的 Visible/线的 Hidden 只是写法差异；③ `RangRadius` 是普通成对运行参数（`AlgorithmIndex=0x0001`、默认 10、1..10000、`SubscribeVisible=False`），`Algorithm.xml` 不含它属正常（范围类参数不在该文件）。另发现待实机核对项：`PlatformSDKCS/RoiManager.cs:45-79` 的形状白名单字符串解析**没有 SectorCaliper 分支**，而圆查找声明了它——迁移先按 Box+CircleCaliper 实现，SectorCaliper 待原厂实机确认形状下拉是否真出现。

**2026-11-29 卡尺排布落到契约层（共享前置）**：新增 `src/Plugin.Contracts/RoiCaliperBoxes.cs`（`Line`/`Circle`/`Sector` 三入口），把原厂 `LineCaliperROI.cs:483-519`（按 i/(N+1) 均分、框角取基线角）与 `CircleCaliperROI.cs:530-556`（360°/N 等分、第一格半步起算、框角取径向角）的排布规则提取为中立实现，沿用 `RoiGeometryEditing.cs:104-109` 的宽≥1/高≥3/数量≥1 校验；用例 `tests/SunEyeVision.Plugin.SDK.Tests/RoiCaliperBoxesTests.cs` 8/8。目的：显示层与 S7 执行端/结果输出（`CaliperBox`/`DetectCaliperBox`）共用一份排布，避免画面上看到的框与算法采样位置不一致。

**2026-11-29 圆查找/直线查找卡尺实机取证完成（agent-desktop 驱动原厂 V4.4.0 Build20250516）**：用原厂 `test.sol`（含 13 圆查找1、14 直线查找1）逐项观察，截图归档 `docs/07-工具逆向/assets/圆查找直线查找实机-20261129/`，结论写入取证文档第十三节。关键推翻：① **圆查找形状行实际是 4 个按钮**——整图（来自 `FullScreenEnable=True`）+ 矩形 + 圆卡尺 + **扇形卡尺**，第 4 个按钮可点击获得焦点，故 **SectorCaliper 界面确实提供，迁移必须实现**，不再按 SDK 白名单缺失跳过；② 直线查找形状行**只有 1 个**（直线卡尺），与 `FullScreenEnable=False` 一致、无整图按钮；③ 运行参数页实测「卡尺数量=20」为普通数值行且无订阅图标（与 `SubscribeVisible=False` 一致），底部是「高级参数 ⌄」，展开后变「收起 ^」并显示剔除距离=5 等行——Expand 定位为底部折叠区而非平铺分组。S1 白名单与 S4 折叠形态据此定稿；未确认项收敛为一条：折叠时这些行的订阅图标是否同时消失（源码 `Expand.cs` 的 `IsDeleteSubscribeA` 支持该语义，待再截图确认）。

**2026-11-29 卡尺实机取证第 3 轮：折叠形态与结果显示页补齐（仍只取证，未改码）**：同一原厂 `test.sol` 内逐段滚动并翻转「位置修正」开关，把文档 13.6–13.8 补成可实施口径（新增 7 张截图，资产目录共 15 张）。① **高级参数折叠的完整行清单**：圆查找 4 行（剔除距离=5、投影宽度=5、初始拟合=局部、拟合方式=huber），直线查找 5 行（多一项「角度拟合约束」开关）；实机行数与 XML Setter 清单完全对应（线 `IMVSLineFindModuAlgorithmTab.xml:164-194`、圆 `IMVSCircleFindModuAlgorithmTab.xml:228-…`）。② **原未确认项闭合**：折叠时高级行整行消失、其右侧订阅图标随行消失，折叠行之外「剔除点数」的图标仍在——图标归属行本身，框架只需按行显隐，不需要单独的“折叠时移除订阅入口”逻辑。③ **DisplayName 差异**（易错）：`InitType` 界面叫「初始拟合」、`LineAngleEnable` 叫「角度拟合约束」、`RejectNum` 叫「剔除点数」，迁移不得照抄节点名。④ **结果显示页实机清单**：圆「结果判断」5 项（半径/中心X/中心Y/拟合误差/匹配点数）、「图像显示」11 行（含文本、屏蔽区多边形、扇环检测区域）；线「结果判断」3 项（匹配点数/角度/拟合误差）、「图像显示」7 行且**无文本行**、**贯穿线默认闭眼**。⑤ **条件行**：圆查找开启「位置修正」后图像显示新增「基准点」「运行点」两行，关闭即消失——S6 的显隐门必须读位置修正开关；基本参数页该开关打开后还会展开「选择方式（按信息/按点/按坐标）」「修正信息」两行，说明位置修正是三件套而非单布尔。⑥ **S6 口径更正**：原按 `Display.xml` Object 数写的“圆 11 / 线 10”改为“圆 11 / 线 7（位置修正关）/ 线 9（开）”，文档第七、八节已同步。本轮验证后已把位置修正改回关闭，截图与改动前逐字节一致，未改原厂方案取值。下一步等用户授权再按 S1→S7 实施（S7 执行端需先支持卡尺几何，否则会出现“能画跑不了”）。

**2026-11-29 卡尺实机取证第 4 轮：继承档位与判断范围行（仍只取证，未改码）**：补齐文档 13.9–13.10（资产目录 21 张）。① **继承档位文案带形状前缀**：圆查找四档实机为「按矩形区域（默认）/按矩形参数/按圆形区域/按圆形参数」，对应 `Group.xml:1319-1334` 的 By rectangle area…；直线查找两档为「按区域（默认）/按参数」（`Group.xml:983-1000`）。② **档位→参数行集合**：按矩形区域只出「区域」一行；按矩形参数出 ROI中心点X/Y、ROI宽度、ROI高度、ROI角度 5 行；按圆形参数出 圆中心X、圆中心Y、内径、外径、起始角度、角度范围 6 行（「按圆形区域」应同「按矩形区域」，未单独截图，标未验证）。③ **形状行与继承互斥**：「形状」行只在「ROI创建=绘制」时出现，切到继承后消失并换成继承方式+参数行。④ **判断项是开关+上下限三件**：打开「半径判断」「中心X判断」后各插入一行同名范围行，默认 0.00–99999.00，关闭即消失；S6 只做 bool 会丢判据取值。验证后已把 ROI创建改回绘制、判断开关全部关闭，页面与原始状态一致。下一步仍等授权，实施顺序建议 S7（执行端支持卡尺几何）→ S1 → S4 → S5/S6。

**2026-11-29 卡尺实机取证收尾：两项遗留确认完成（取证阶段结束，未改码）**：文档 13.11 补测两项，资产目录 24 张。① 圆查找「按圆形区域」选中后只出「区域」一行，与「按矩形区域」同构 → 13.9 四档全部实测；② 直线查找开启位置修正后，基本参数页同样展开「选择方式/修正信息」，结果显示页由 7 行变 9 行（新增基准点、运行点，仍无文本行）。至此两工具的「基本参数（形状/继承/屏蔽区/位置修正）＋运行参数（基础项与高级折叠）＋结果显示（结果判断与图像显示）」四大面全部有实机证据与源码行号，**无剩余未验证项**；两项试验均已还原（ROI创建=绘制、位置修正=关、判断开关全关），截图与操作前逐字节一致。后续开工即按 S7（执行端支持卡尺几何）→ S1（形状白名单与继承档位）→ S4（RangRadius 与高级折叠）→ S5/S6（卡尺输出与图像显示）推进，等用户授权。

**2026-11-29 卡尺取证补全参数文案与覆盖矩阵（未改码，按用户要求先取全证据）**：文档新增 13.12–13.13。① **文案必须走「XML DisplayName 键 → `Applications/Lang/zh-cn.xaml`」**，逐键解析出：边缘类型=最强/最后一条/第一条；边缘极性=从黑到白/从白到黑/任意极性；初始拟合=**全局/局部**（仅两项）；拟合方式=最小二乘/**huber**/**tukey**；扇环半径成对（最小半径 10 / 最大半径 100）；卡尺数量圆 30、线 20；剔除点数/剔除距离/投影宽度、初定位、下采样系数、圆定位敏感度等全部落实。② **本方声明与原厂文案有 4 处不一致**（最后→最后一条、黑到白→从黑到白、全局ALS/局部LLS→全局/局部、Huber/Tukey→huber/tukey），迁移时按原厂改；另有两处结构差异：**下采样系数/圆定位敏感度只在「初定位」开启时出现**（`CoarseDetectFlag` 的 Triggers），**扇环半径是首行成对参数**（`RangRadius`，本方无）。③ **图像显示 11 项与 XML `ImageViewConfig` 一一对应**（`CircleFiled/CenterPoint/OutlinePoint/CheckZone/CaliperBox/DetectCaliperBox/FixtureInitPoint/FixtureRunPoint/ResutlText/BlindZone/CheckZoneAnnular`），基准点/运行点 `CustomVisible=False` 与实机条件行一致。④ **结果表列实机**：圆=序号/中心X/中心Y/半径/拟合误差；线=序号/起点X/起点Y/终点X/终点Y/直线角度/拟合误差，与本方结果列一致。⑤ **覆盖矩阵**（13.13）列明：UI 与参数面已无未取证项；仅剩“显示样式铅笔弹窗”“卡尺数量即时重排”两项属源码已闭合、实机形态待补；**执行端算法仍是独立待补项**（当前返回 `ALGORITHM_PENDING`，不伪造数值）。用户已明确「先收集全部证据，再批量统一实施」，因此本轮到此为止，未开始任何工具代码改动。

**2026-11-29 取证最后一项：显示行样式弹窗已取（未改码）**：文档 13.14。点「结果显示→图像显示→卡尺框」行铅笔，实测弹窗字段为 OK颜色（色块+RGB）/ NG颜色 / 透明度 / 粗细 + 确定；卡尺框取值 OK=0,0,255、NG=255,0,0、透明度=1.00、粗细=1.00，与 `Display.xml:60` 的 okcolor/ngcolor/opacity 一致，但**粗细 1.00 与 XML `linewidth=2` 不一致**，实施时须确认两者关系，不擅自取一（截图因弹窗越界且全屏含无关界面未归档，留现场读数）。**卡尺数量即时重排仍未取**：自动化通道改「卡尺数量」30→10 未写入（数值仍 30），该行为仍只有源码级证据（`ROIBindingPath=CaliperNum`），不据此声称已验证；方案取值未改动、参数窗口已关闭。**证据收集到此结束**：UI/参数面 10 个面已全部取证（含 13.12 文案与 13.13 覆盖矩阵），仅“卡尺重排实机”与“执行端算法”两项为未取/待补，下一步等用户发起批量统一实施。

**历史目标（#32，已被上条取代，仅存演进记录）**：任务板 #32「S3 框架层严格迁移：按原厂证据有序落地」，同时持久化在项目记忆里；每轮自动取最低编号且无阻塞的任务，按「取证 → 对照表 → 实施 → 定向验证 → 台账回填 → 提交 → 标记完成」闭环推进，不需要重新分派。固定顺序：#34 ROISelecter 全量迁移（20 形状按钮 / `byte[] CurValue` / 18 模块开关 / 隐藏时停止绘制）→ #35 区间容器端口与订阅契约 → #36 参数页组装接入 `InitiallyHidden`/`VisibilityGates`/父条件 → #37 剩余 9 个共享组。在 #37 完成前本条持续有效；未取证项不得计为已对齐。

**2026-11-28 最后定位到的结构性缺口：`RoiType` 参数缺失**。原厂 `IMVSBlobFindModuAlgorithmTab.xml:99-110` 的 `<ROISelecter Name="RoiType" AccessMode="RW" CustomVisible="False">` 是一个**有值的参数节点**（形状类型），页面行读它、图像视图也读它。本方没有这个参数：`BlobRoiInheritance.Ports` 只有 `ModeId`（绘制/继承）、`ImageId`、`OutputEnabledId`，`BlobParameters.cs:382` 注释自述「RoiType/MulRoiType 属 ROI 选择器参数，由 ROI 声明承载」——形状类型被折进 ROI 文档。因此编译器把 `ROISelecter` 丢进 `deferred`（`ParameterDeclarationCompiler.cs:147-155`），页面没有该节点，只能靠工具侧锚点硬插控件。**下一批实施（一次提交）**：① 给 ROI 工具加 `RoiType` 整数参数（默认值取 XML，旧方案缺省 0=绘制，行为不变）；② 编译器把 `ROISelecter` 编译成普通节点行（身份 `RoiType`、`DisplayType="ROISelecter"`、按 XML 位置、初始隐藏沿用 `CustomVisible`）；③ 平台加该行模板：内部用 `options.RoiEdit` + `RoiDocumentStore.From` 建 ROI 控件与编辑宿主，并把选择写回 `RoiType`；④ 删 `ComposeRoi`／锚点／`StandardBasicPage`／`NativeAssistUiDraftControls`；⑤ Blob 编辑器只剩 `Editor.Bind` + 显隐门、抑制行；⑥ 4 条会话用例按「节点 + 模板 + 触发器」重写。验收：全量 Rebuild、Blob 156、会话 4、抽 `Tool=PixelCount`/`Tool=ColorExtract`。**当前基线全绿**（Rebuild 0 错误、Blob 156/156、会话 4/4），本轮未改代码。

**2026-11-28 下一步（平台渲染层，按原厂节点树）**：原厂参数页装配链已完整取证并写入台账 §6.152/§6.153——① `GroupLinkItem.cs:5-31` 组节点原地摊开；② `ParamUserControl.xaml.cs:45-52` 每节点一个 ContentControl，`ContentTemplate` 绑节点 `DisplayType`（类名）；③ `UserTempConverter.cs:30-37` 按类型名从 `ParamUserControlDataTemplate.xaml` 取模板，缺失退回 `Default`。结论：原厂没有字段列表/锚点/`ComposeRoi`/`ComposeAssist`/Assist 容器；本方已有全部控件（`DeclaredFieldRow`/`DeclaredRangeRow`/`NativeRoiUiDraftControls`/下拉与图形呈现），缺的是「按节点树渲染 + 类型名选模板」这一层。**下一批一次做完**：新增 `NodeTemplateSelector` + `DeclaredNodeHost` + 类型模板表；删除 `DeclaredFieldsView` 的 `PairWith` 锚点、`ComposeRoi/ComposeAssist`、`StandardBasicPage`、`NativeAssistUiDraftControls`；Blob 删 `BlobUiComposition` 装配段；Blob 4 条会话用例按「节点 + 模板 + 触发器」重写。验收：全量 `-t:Rebuild`、`BlobAnalysis.Tests` 156、`Tool=BlobAnalysis` 4、抽 `Tool=PixelCount`/`Tool=ColorExtract`。**纪律**：这一层是所有工具共用路径，必须整块落地，不做「改一半」；每次尝试失败必须回滚到绿灯基线（当前基线：156/156、4/4、Rebuild 0 错误）。

**2026-11-28 工作口径调整（用户决定）+ Blob 基线固定**：① **取证按工具做**，不再一次把全部工具取完——做哪个工具就先取哪个工具的原厂证据，后续每个工具实施前先取证即可；#75 从「全量取证门禁」改为「按工具随取随用」。② **工具与原厂同薄**：原件在框架层的（参数页 UI、交互、输出渲染、结果列表、当前结果、帮助、历史结果）全部归框架层，工具层只留算法 + 声明。**Blob 基线**：3,956 行（Parameters 1,422／Algorithm 1,210／Result 773／Tool 262／Roi 257／Declarations 32），`BlobAnalysis.Tests` **156/156**、`UI.Tests --filter Tool=BlobAnalysis` **4/4**、全量 `-t:Rebuild` 0 错误。**差距**：声明式工具编辑器只有 75–105 行（MarkFind/GrayMatch/BlobLabels 范本），Blob 仍手写 `BlobUiComposition`(316)+`BlobSupportedWindowState`(145)+`BlobRunUi`(30)+`BlobDisplayUi`(33)=~524 行胶水；已给出 4 步改造蓝图（台账 §6.146）：①编辑器改 `NativeStandardBasicPage.Compose`（BlobLabels 范式，删 ~490）②`BlobResultDisplay` 改用 `ResultDisplayFields`+`ToolDisplayDeclaration`（删 ~110）③结果列声明化（删 ~150，GUID 端口 id 不动保旧方案）④算法保持不动。本轮先固定基线与蓝图、不改 Blob 代码。**载荷注意**：单独构建某个测试项目会改写 Release 载荷导致 `Payload SHA mismatch`，验证前一律先全量 `-t:Rebuild`。

**2026-11-28 子流程 B5 执行链闭口 + 像素统计行数闭口（两处取证，未改源码）**：① **子流程**（#78）：反编译 `ProcedureModuleCs.dll` 得到 `ProcedureModuleTool : VmProcedure`（全文件 61 行，**没有 DoWork/Run**，只加 `ModuRunTime` 输出）；`VmProcedure.CreateToModuleSet` 用 `SyncAddOneProcess` 建子流程 process 并 `VmSolution.Instance.Modules.Add`（`VmProcedure.cs:1111-1116`），`Init` 把 `Parent` 设为全局 `VmSolution`（`:670-674`）。原生用 Ghidra 12.1.4 分析 `ModuleFrame.dll`：父流程 `CWorkFlow::ScheduleHelper`→`FUN_1800ffe30` 用 `FUN_1800e2250(moduleId)` 判归属，不属本流程→`FUN_18015af80`→（`global+0x120==2` 时）`FUN_1800fcd70`（内含 `"CProcedureThreadPoolImpl::Async"`，唯一调用者就是 `FUN_18015af80`）异步投递绑定 `CProcedure::DoWork` 的 `std::function`（RTTI `P8CProcedure@@EAAHXZ`，故 `CProcedure::DoWork` 的 CALLERS 为空）。结果：`CProcedure::DoWork` 调 `CProcedure::DispatchOutput`(`FUN_1800e24f0`)/`ReportProcedureStatus`(`FUN_1800de510`)，托管侧 `VmProcedure.DoReportModuleStatus`(`:628-651`) 按 `nModuleID` 写 `VmSolution.AllModules`——**不是父节点聚合**，父节点只发布 `ModuRunTime`（`ProcedureModule.xml:34`），`Display.xml:6-7` 的空 datarecord 只为打开结果回调。静默运行 `##RunProcedureSilently##` → 不发布结果/不计耗时。停止：`VM_M_StopOwnerProcedure`→`CUserModuleDelegate::StopOwnerProcedure`(`FUN_180129af0`)，`CProcedure::StopRun`(`FUN_1800dd3c0`) 后仍上报状态，`WaitDoWorkFinish` 等收尾；**父→子按层级停止的循环体未定位，记为未证**。本方子流程为「暂停」（四处显式拒绝 `IsSubroutine`），不计本次交付。② **像素统计行数**（#75 剩余项）：反编译 `IMVSPixelCountModuVACs.dll`，结果模型是 `List<int> Count` / `List<float> Ratio`（`PixelCountVAResult.cs:22/27`），每阈值区间一项；区间身份来自原生 `DynamicParams`（`PixelCountVAParam.cs:130-158`）。本方 `PixelCountOutput.Ranges` 已一致，无需改码。**落盘**：台账 §6.144/§6.145 与 B5 表行、§6.90；证据源码 `docs/07-工具逆向/decompiled/Managed/{ProcedureModule,VM.Core,VM.PlatformSDKCS,PixelCount}/`。

**2026-11-28 标记查找尺度两列落地 + 删除自造标量「缩放」（#81 闭环）**：原方案要「补 aniso 缩放搜索」，按证据判定**不需要**。**原厂证据**：① `IMVSMarkFindModu.xml:130-131` 的标量 `MatchScale` 被 XML 注释掉（当前版本没有单值缩放输出），`:132-133` 的 `MatchScaleX`/`MatchScaleY` 是 `float` + `IsArray="true"`；② `IMVSMarkFindModuDisplay.xml:104` 的 `Colume` 是 8 列（Box 中心 X/Y、匹配点 X/Y、框角度、ScaleX、ScaleY、Score）；③ `IMVSMarkFindModuAlgorithmTab.xml:145/236/271` 的 `RangScale`/`RangScaleX`/`RangScaleY` 全部 `IsAbandon="True"` + `CustomVisible=False`，三组内层 `ScaleStart/End(:156/167)`、`ScaleXStart/End(:247/258)`、`ScaleYStart/End(:282/293)` 的 `CurValue`/`DefaultValue` 全为 `1`（范围 [1,1]）；④ `IsAbandon` 属「真正不生效」口子（`docs/01-方案设计/2026/11/26/原厂参数声明六项取证-20261126.md` §1），即使 `MarkFindConfigPanal.xaml.cs:496-513` 在 `FeatureMatchType==1` 时把 X/Y 缩放行的 `CustomVisibleA` 置真，参数也不生效。**处置**：`MarkFindSession.Candidate`/`MarkFindMeasurement` 增 `Scale`（`FindShapeModel` 无缩放输出，写模型尺度 1）→ 投影 `ScaleX`/`ScaleY` 两数组 → `MarkFindSchema` 增 `output.scale-x`/`output.scale-y` 端口与显示节点（`extraOutputs` 同步）→ manifest 结果表 8 列，两列用 `arrayPortId` 逐行取第 i 项；**同时删除自造物**：`output.scales` 端口、显示节点「缩放」、行成员 `scale` 与 `ToolResultField("scale", …)`、投影 `Scales => null` 与 `Unavailable` 条目。**验证**：`SunEyeVision.Tools.Inspection.Tests` 全量 **162/162**（MarkFind 27 条）；全量 `-t:Rebuild` 0 错误；UI 定向 `MarkFind|Scope=Framework` **167/167**。台账 §6.143，§6.138 已标注被更正。

**2026-11-27 圆查找取证对照（下一个工具，仅取证，未改码）**：原件 `Applications/Module(sp)/x64/Location/IMVSCircleFindModu/`（`ToolItemInfo.xml` 无 `isVisible=false`、`priority=8`，即工具箱可见）。**证据一**：`IMVSCircleFindModuAlgorithmTab.xml` 三页签 `Tab_Basic Params` / `Tab_Run Params` / `ResultShow`；基本参数页 = `ImageSourceGroup` + `Tab_ROI Area`（`RoiSelectGroup` → `ROISelecter RoiType`，`ROISelection="Box CircleCaliper SectorCaliper"`、`SelectType=Single`、`FullScreenEnable=True`、`CustomVisible=False` → `InheritWayGroup`→`InheritWayGroup2` → `ExternROITypeGroup` → `AssistGroup`）。运行参数页只有一个 `Category`、**平铺无分组标题**，顺序：`RangRadius`（`IntegerBettween_CircleFind` 环形半径，Min/Max 默认 10/100，1..10000）→ `FindMode`（Edge Type，默认 2，1 最强 / 2 最后 / 3 第一条）→ `EdgePolarity`（默认 3，1 黑到白 / 2 白到黑 / 3 任意）→ `EdgeThresh`（0..255，默认 15）→ `EdgeWidth`（KernelSize，1..50，默认 2）→ `RadNum`（Caliper Number，3..1000，默认 30）→ `RejectNum`（0..997，默认 0）→ `CoarseDetectFlag`（Init Locating，默认 False，为 True 才 `VisibleOperation` 显示 `CCDSampleScale`/`CCDCircleThresh`，两者 `CustomVisible=False`）→ `Expand`（折叠，默认 False；为 True 才显示 `RejectDist`/`ProLength`/`InitType`/`FitFun`，四者 `CustomVisible=False`）；`StartAngle`/`AngleExtend` 整段被注释，**不得出现**。结果判断页 `Tab_Check Result`（`SubscribeVisible=False`）五组 Enable + 范围（半径/圆心X/圆心Y/拟合误差/拟合点数），Enable=False 时 `HiddenOperation` 范围行。图像显示页 11 项：`CircleFiled`/`CenterPoint`/`OutlinePoint`/`CheckZone`/`CaliperBox`/`DetectCaliperBox`/`FixtureInitPoint`(CustomVisible=False)/`FixtureRunPoint`(CustomVisible=False)/`ResutlText`(PanVisible=False)/`BlindZone`(ExternROI，PanVisible=True)/`CheckZoneAnnular`。页脚 `Button_ResetAlgoParams` + `BottomCommandGroup`。**证据二**：`IMVSCircleFindModuDisplay.xml` —— `Result List` 的 `Colume="CenterX,CenterY,Radius,FitError"`；`Data Record` 的 `Content="Module State:{0}Circle Point X:{1}Circle Point Y:{2}Radius:{3}FittingErr:{4}"`（Mapping `ModuStatus,CenterX,CenterY,Radius,FitError`）；`Show Text` 的 `Content="{ModuleDisplayName}[Radius:{0}]"`（Mapping `Radius`）。**与本方差异（六项）**：①页签：本方只有「运行参数/结果显示」两页，**基本参数页（含 ROI 组）整体缺失**（`CircleFindParameterEditor` 未走 `NativeStandardBasicPage`，`CircleFindFields` 也无 ROI/Assist 声明）；②运行参数结构：本方拆成「边缘与卡尺 / 定位与拟合」两个分组标题，原厂平铺；③运行参数行：缺 `RangRadius` 环形半径成对行（原厂第一行），`CcdSampleScale`/`CcdCircleThresh`/`RejectDist`/`ProLength`/`InitType`/`FitFun` 本方常显，原厂默认隐藏且由初定位开关与「更多」折叠控制；④结果显示页：本方 6 组（输出圆/圆心点/轮廓点/检测区域/盲区/文本），缺 `CaliperBox`、`DetectCaliperBox`、`Annular` 三组，基准点/运行点按原厂 `CustomVisible=False` 不出行；⑤历史记录：本方 `ResultSchema` 无 `Records` 声明（原厂 `Data Record` 五通道）；文本默认内容原厂为 `{ModuleDisplayName}[Radius:{0}]`，本方为「圆心:({圆心X},{圆心Y}) 半径:{半径}」；⑥图像对象：本方无 `ImageObjects` 声明（原厂 `InImage` 与各显示对象）。**依赖提示**：`CircleFindSession` 目前返回「待补证」诊断，算法未实现；ROI 环形半径、卡尺框、轮廓点数组、盲区多边形、扇环都需要算法给数据，UI 可先按声明对齐，显示项在算法落地前无法出图。**下一步**：待用户确认后按「基本参数页 → 运行参数结构与行 → 结果显示页 → 记录/文本」顺序实施，每步只动该工具与必要共享层。

**2026-11-27 位置修正关闭时清空取值（按原厂 Assist0 的 or 分支）**：此前只折叠界面、保留取值，与原厂不符。**原厂证据**：`docs/07-工具逆向/decompiled/Groups/Group.xml:245-357`，`GroupInfoItem Name="AssistGroup"` 下 `Boolean Name="Assist0"` 有两条 `MultiTrigger`：第一条（`CurValue=True` 且 `CustomVisible=True`）显示选择方式与基准点/运行点；第二条 `LogicCondition="or"`（`CurValue=False` **或** `CustomVisible=False`）对 13 个目标执行 `SetValueNullOperaion` —— `BaseX/BaseY/Angle/ScaleX/ScaleY/RunPointBaseX/RunPointBaseY/RunAngle/RunScaleX/RunScaleY/CorrectInfo/FixtureInitPoint/RunPoint`（行号 296–356）。即「位置修正关掉 / 被隐藏」时这些来源必须**清空取值**，不是只收起控件。**处置**：① 共享层 `NativeAssistUiDraftControls.ClearValues()` 新增，对 `_information`（CorrectInfo）与全部已建行逐行 `TryClear()`（走 `DeclaredFieldRow.TryClear → ParameterFieldHost.TryClear → TrySet(new UnsetSetting())`，是真实写空而非仅可见性）；② `NativeStandardBasicPage.ApplyPositionCorrection` 改为集中判定 `effective = enabled && !_imageArea`，`!effective` 时调 `ClearValues()`，并把 `ApplyPositionCorrectionVisibility` 的重复计算收口到同一入口（构造期不再单独先调一次）；③ 两个不走标准基本页的工具补同一语义：`BlobParameters.ProjectRoiAreaGroup`（`state.Enabled` 为假时清空）、`ContourMatchParameterEditor.ApplyFixtureEnabled`（开关为假时清空）。放在共享层而非各工具内部，使引用同一 `AssistGroup` 的其它 manifest 工具同法生效。**验证（定向，未跑全量）**：`Plugin.Wpf` + `BlobAnalysis` + `ContourMatch` 三个项目 0 错误；`SunEyeVision.UI.Tests --filter "Tool=PixelCount|Tool=BlobAnalysis"` **13/13**（37 秒）；其中新增 `Position_correction_clear_nulls_information_and_assist_sources` 单跑 **2/2**（13 秒）；`SunEyeVision.Tool.BlobAnalysis.Tests` **154/154**（12 秒）；被中途终止的旧全量里点到的 `DocumentFilesSessionTests` 单跑 **7/7**（28 秒，确认那条调用栈是中断残留而非真实失败）。**未验（交人工复核）**：真实程序里把「位置修正」由开切到关，修正信息与基准点/运行点的坐标、角度、尺度行应变为空（并保持可再开回来重新填）。**纪律调整**：用户明确反对「共享层随便改一下就全量」，`rule-024` §3 重写为「全量的准入门槛（默认不跑）」——共享层改动只做定向构建 + `Scope=Framework|Tool=<受影响工具>` 定向用例；全量仅限「用户明确要求 / 发布前 / 契约或序列化边界改动 / 主人线合并集成」四种情形。

**2026-11-27 验证成本治理（定向筛选 + 载荷诊断 + 纪律固化）**：用户指出「验证明细的成本超过主程序开发」，实测确认：本轮有效改动 9 个文件约 350 行，而每轮验证要付「Rebuild 1.5～4 分钟 + 全量 UI.Tests 4 分 12 秒」的固定成本，且我重复跑了整套、还踩了「构建与测试并发」的既有教训。三项治理已落地。**① 定向筛选（`Trait`）**：给工具专属测试类打 `[Trait("Tool","<工具名>")]`（`PixelCountParameterInteractionTests`、`ColorExtractParameterInteractionTests`、`DivideImageParameterInteractionTests`、`BlobThreePageSessionRegressionTests`），给以 Blob 为载体但测宿主/框架的类打 `[Trait("Scope","Framework")]`（`EditorDebugSessionTests`、`ParameterTemplateInteractionTests`、`CanvasSessionTests`）。判定口径：**用例失败时需改哪个文件才能修好**——只需改该工具声明/编辑器 →`Tool=`；需改共享层 →`Scope=Framework`。实测 `--filter "Tool=PixelCount"` **15 秒**（8 项）、三工具组合 **22 秒**（17 项），对比全量 4 分 12 秒。**② 载荷过期诊断**：改动源码但未重建 `Release/` 载荷时，准入抛 `Payload SHA mismatch` 会让大批用例同时失败，易被误读为代码故障（本轮已发生一次 49 项全红）。现 `UiRuntime.Admission` 识别该错误并翻译为「正式载荷已过期……请先执行 `dotnet build SunEyeVision.slnx -c Release -t:Rebuild`」，并附载荷清单记录的源码提交号；第二处「本树正式桌面目录未准入」同样补充了 Rebuild 指引。SHA 校验本身（发布安全机制）未改动。**③ 纪律固化**：新增 `rule-024 验证成本纪律`（`.codebuddy/rules/02-development-process/verification-cost-discipline.mdc`）+ 规则 README 索引，规定：改动中只跑 `--filter "Tool=X"`；批次收口才一次 Rebuild + 一次全量；构建与测试禁止并发；大批失败先排除载荷过期再重跑；失败后只重跑受影响项。**验证**：`-t:Rebuild` 0 错误；全量 `SunEyeVision.UI.Tests` **382/382**（1 次，未重复）。**另附测试审计结论（回答「是否都必要/有无重复/过度测试」）**：349 个测试方法全部含断言（无空测试）；发现 3 处共享层行为被多工具各验一遍（三页签 ×2、位置修正联动 ×2、四档继承 ×2）；序列「只占一行不展开成员」这条规则在 Model 与 Presenter 两层各测一遍（约 8 项）；成本集中于 `EditorDebugSessionTests` 47 项 = 1 分 36 秒，占全量 **38%**（均为 Blob 调试窗口生命周期/重入/取消竞态，各有独立前置，未发现可删项）。**待用户决定**：是否把「多工具重复的框架断言」合并为以工具名为参数的 `[Theory]`（覆盖不变、维护面减少）；是否把 `EditorDebugSessionTests` 拆独立集合以在收口时并行，缩短全量时长。

**2026-11-27 像素统计五项差异逐项取证与修正（用户截图对照，本轮）**：用户按截图逐项对照像素统计与原厂，提出 5 处差异。逐项取证结论与处置如下。**① 颜色抽取结果显示页多一行「文本」**：原厂 `IMVSColorExtractModuAlgorithmTab.xml` 的 `Tab_Image Display` 只有 CheckZone / FixtureInitPoint(CustomVisible=False) / FixtureRunPoint(CustomVisible=False) / CheckZoneAnnular，**没有 ResutlText**（ResutlText 是像素统计 VA 才有），故颜色抽取显示声明把文本项 `showVisible:false`，并在 `ColorExtractDisplayUi.Configure` 抑制基准点/运行点行；编辑器侧改为**合并**抑制集合（此前用 `options.SuppressedFieldRows` 覆盖显示层加的项会丢行，已改用 `displayOptions.SuppressedFieldRows` 合并）。**② 像素统计基本参数页行名与行集合**：原厂 `Applications/Module(sp)/x64/Measurement/IMVSPixelCountModuVA/IMVSPixelCountModuVAAlgorithmTab.xml` 的 `Tab_ROI Area` 依次链接 `OutputMaskImageGroup` / `InputMaskImageGroup` / `RoiSelectGroup` / `InheritWayGroup2` / `AssistGroup`；`Group.xml:2623-2690` 的 `InputMaskImageGroup` 里 `EnumerationG Name="MaskImage"`（`DisplayName="Mask Image"`、zh-cn `Lang/zh-cn.xaml:2812`「掩膜图像」、`AccessMode=RO`、**`CustomVisible=False`**）与 `RadioSelecterEx2 Name="ROIAreaType"`（0=ShapeType 图形类型 / 1=ImageType 图像类型）。本方行名此前写成「输入掩膜」，按原厂改为「掩膜图像」（`PixelCountRoi.MaskImageLabel` 与 `PixelCountManifest` 的 `RoiGroupDeclaration` 两处同改）。**③ 继承方式四档 radio 点不动**：原厂 `Group.xml:1308-1333` 的 `InheritWayGroup2` 是固定四档（0x0..0x3，按矩形区域/按矩形参数/按圆形区域/按圆形参数），本方只声明两档而控件按默认四档渲染，选第 3、4 档时按索引取模式值越界。已在 `PixelCountRoi` 增 `RectangleParameters`/`AnnulusParameters` 常量、`InheritedModes` 改四档并给中文标签，`PixelCountManifest` 的 `RoiGroupDeclaration.InheritedModes` 同步四档。**④ 运行参数命令条位置与「＋」点了没反应**：原厂 `IMVSPixelCountModuVAControl.UI/RangeConfigListPanel.xaml:17-39` 的结构是「标题 → 区间行列表 → 底部命令条（＋ / ⊗，DelEnable 才显示删除）」，本方此前把「＋」放在顶部且样式不符，且命令挂在工具自定义模板行上，写值落到 `HandleTemplateValueProposal` 的 `default` 分支被吞（表现为点了没反应）。改法：`PixelCountRangeCommands` 重写为独立控件（构造入 `Func<long> readCount, Action<long> applyCount`，Automation 名「增加阈值区间」「删除阈值区间」），`PixelCountParameterEditor` 抑制 `range.count` 行、命令条以 `AnchoredSettingsContent` 锚在最后一条槽位行之后、写值走 `_draft.ApplyFields` + `AcceptCandidate`；manifest 的 `range.count` 模板键由 `PixelCountRangeList` 改回 `Integer`；删除 `tools/SunEyeVision.PixelCount/DataTemplate/ParamUserControlDataTemplate.xaml` 及其 `RegisterFromAssembly` 调用，同步改 `tests/ControlNamingProbe/Program.cs`。**⑤ 像素统计结果显示页多「基准点/运行点」**：原厂 `IMVSPixelCountModuVADisplay.xml` 的 `FixtureInitPoint`/`FixtureRunPoint` 标 `CustomVisible="False"`（参数页不出这两行，显示对象仍在 Display.xml 里照常绘制）、`ResutlText` 标 `PanVisible="False"`（行在、只出眼睛）。`PixelCountDisplayUi` 的 `VisibilityGroups` 含 text 组并抑制基准点/运行点行，编辑器同样合并抑制集合。**⑥ 本轮补齐的最后一块（原厂 Trigger 联动，此前只做了一半）**：原厂 `Group.xml:2657-2670` 的 `ROIAreaType` 触发器在 `CurValue=1`（图像类型）时对 `MaskImage` 执行 `VisibleOperation`、对 `RoiSelect`/`ExternRoiSelect`/**`Assist0`（位置修正）** 执行 `HiddenOperation`；本方 ROI 组此前已按同一触发器收起 ROI 选择与屏蔽区（`NativeRoiUiDraftControls.ProjectVisibility`），但**位置修正行仍常驻**——这正是用户看到「自研多一行位置修正」的原因。现已在共享层补齐：`NativeStandardBasicPage` 订阅 ROI 组 `Changed`，按 `IsImageArea` 用 `DeclaredFieldsView.SetFieldRowsVisibility` 可恢复隐藏位置修正行并同步收起 Assist 组（对应原厂隐藏 Assist0 后其选择方式/基准点子行不再呈现），Dispose 时退订；该联动放在共享层而非像素统计内部，使同样引用 `InputMaskImageGroup` 的其它工具（Blob 标签、亮度测量、轮廓匹配等 24 个原厂模块）同法生效。**验证**：全量 Release **0 错误**；`SunEyeVision.UI.Tests` **382/382**（新增 `PixelCountParameterInteractionTests.Image_area_type_hides_the_position_correction_row`：真实节点会话里断言位置修正行在图像类型下隐藏、切回图形类型恢复）；`Inspection` 153/153、`BlobAnalysis` 154/154、`ImageProcessing` 67/67、`LogicData` 96/96、`Measure` 14/14。**另记**：`SunEyeVision.Plugin.SDK.Tests` 4 项失败为**既有环境问题**（1 项找仓库根目录要求 `src/Plugin.SDK` 目录，该目录已改名为 `src/Plugin.Editing.Wpf`；3 项要求环境变量 `SUNEYE_ROOT_TEST_PAYLOAD` 指向正式载荷，当前未设置）——已用 `git stash` 回退本轮改动复跑，同样失败，确认与本轮无关。**未验（需人工复核）**：①颜色抽取结果显示页不应有「文本」行；②像素统计基本参数页「掩膜图像」行名与图像类型下的显隐联动；③继承方式四档可切换；④运行参数命令条在区间列表下方且能增减条数；⑤像素统计结果显示页只有「检测区域 + 文本」；⑥切到图像类型时「位置修正」行消失、切回恢复。**未提交**：本批改动仍在工作区，与其它历史批次未提交改动混在一起，待用户决定提交范围。

**2026-11-27 颜色提取运行参数补「颜色区域选择」行 + 结果显示页行顺序修正**：用户按 A/B/C 清单复核颜色提取时指出「运行参数 → 参数设置」少一行。取证确认**不是复选框，是 ROI 形状选择行**：原厂 `IMVSColorExtractModuControl/datatemplate/paramusercontroldatatemplate.xaml:93` 在「颜色空间」（`:79-92`）与「通道一」（`:94-141`）之间重挂了一份 `<localcontrol:RoiSelectControl DataContext="{Binding}" />`；`IMVSColorExtractModuAlgorithmTab.xml:38-45` 的 `ColorExtractList Name="InputColorRange"` 声明 `DisplayName=ColorAreaSelection`（zh-cn `Lang/zh-cn.xaml:7265`「颜色区域选择」）、`ROISelection=Box`、`FullScreenEnable=False`；`RoiSelectControl.xaml:95-124` 的行标签取节点 `DisplayNameA`、右侧是按 `ROISelection` 过滤的形状按钮（本模块只剩矩形一枚，小方框图标形似未勾复选框）。**实施**：① `NativeRoiEditor` 新增 `ActiveShape`/`ToggleShape(kind)`/`ShapeChanged`（有会话时走 `NativeRoiSession.ValueChangedCommand` 的 RoiType 绘制切换，无会话时按既有两段式只改 `UnboundShape`）；② `NativeRoiEditHost` 暴露 `Shape`/`Shapes`/`ShapeChanged`/`ToggleShape`（先 `Activate` 主绘制组，激活不了只切选中态）；③ `NativeStandardBasicPage` 暴露 `RoiHost`；④ 新增公共行控件 `NativeRoiShapeRow`（复用原厂 `RoiResources.xaml` 的 `BoxRoiBtnStyle` 等按钮样式，按钮集合按声明过滤，选中态读宿主）；⑤ `NativeColorRangeList.SetRoiRow` 把该行插到颜色空间之后、通道一之前；⑥ 颜色提取在 `PageBuilt` 里用基本参数页的宿主组装这一行（白名单 `Box`）。**顺带修正一处显示顺序**：`ResultDisplayFields.EditorSchema` 原先把显示行（`DisplaySchema` 的 `Order` 从 0 起）直接拼在参数行后，导致结果页「图像显示」抢到「结果判断」前面；改为把显示行整体平移到参数最大序号之后（原厂 ResultShow 顺序＝结果判断 → 图像显示 → 文本显示）。**验证**：全量 Release 0 错误；`SunEyeVision.UI.Tests` **378/378**（新增 2 条：结果页首行必须是 `proc.area-limit-enabled`、其余为 `display.*` 且文本组在最后；运行参数页存在 `NativeRoiShapeRow`、`DeclaredShapes=["Box"]`、样式已解析、位于 DetailStack 第 1 行）；`Inspection` 153/153、`BlobAnalysis` 154/154、`ImageProcessing` 67/67、`LogicData` 96/96、`Measure` 14/14。**未验**：真实程序里该行的外观与点击起画效果需人工复核（本机未装桌面自动化截图工具，按证据实现不冒充已验）；点按钮需要当前在基本参数页的本地 ROI 绘制态，否则按原厂两段式只切选中样式不报错。

**2026-11-27 第三批：点点测量结果列对齐 + 模块身份纠错**：先纠正上一批的一处身份错误——点点测量对应的是 `IMVSP2PMeasureModu`（点-点，priority=5），**不是** `IMVSP2CMeasureModu`（点-圆）。按 P2P 的 `Display.xml`（`Colume="P2P1Angle,P2P1Dist,PointMidX,PointMidY"`，`Num=1`）把结果表由「模块状态/耗时/测量点1/测量点2/中点/角度/距离」改为**角度、距离、中点X、中点Y**四列（中点按 `x/y` 成员展开）。**未做（已登记）**：原厂 `Algorithm.xml` 的 `DistLimit*` / `AngleLimit*` / `MidXLimit*` / `MidYLimit*` 四组判定开关与范围，本方目前没有任何判定参数（需补设置 + 判定 + 结果判定列），属算法侧补能力，不在本批。**另：条件分支与图像源的取证结论（未实施）**：① `IfModule` 的 `AlgorithmTab` 只有「基本参数（Tab_Judge Method）」与「ResultShow」，`ResultShow` 里只有一个 `TextDisplayGroup`，`Display.xml` 只有 `Show Text` 与 `Data Record` —— 本方 If 目前只有基本参数页、没有结果显示页与文本显示项；② `ImageSourceModule` 的 `Tab_Basic Params` 下有 `Tab_Basic Params` / `Tab_Trigger` / `Tab_Subscribe_File` 三个分类，本方图像源内容面板没有「触发」与「订阅文件」两组，属功能缺口（需单独设计，不属排版差异）。机器学习分类与数据分类尚未取证。验证：全量 Release 0 错误；`Measure` 14/14、`Inspection` 153/153、`LogicData` 96/96。

**2026-11-27 第二批工具结果表列按原厂对齐（轮廓匹配/Blob 分析/圆查找/直线查找/圆圆测量）**：继续按各 `Display.xml` 的 `Result List > Colume` 核对：① 轮廓匹配（`IMVSContourMatchModu`）→ 原厂十列（Box中心X/Y、匹配点X/Y、框角度、Scale、ScaleX、ScaleY、Score、ModelName），本方行内只有各向同性 `scale`、没有 scaleX/Y 与模型名，先出七列；② Blob 分析（`IMVSBlobFindModu`）→ 原厂九列（Area…Rectangularity），删除本方的「序号」列；③ 圆查找（`IMVSCircleFindModu`）→ 原厂四列（CenterX/Y、Radius、FitError），删除序号与判定；④ 直线查找（`IMVSLineFindModu`）→ 原厂六列（起点/终点/角度/拟合误差），删除序号与判定；⑤ 圆圆测量（`IMVSC2CMeasureModu`）→ 原厂七列（Angle、Dist、交点1X/1Y、交点2X/2Y、C2CType），删除模块状态/耗时与「测量圆1/2」，交点改为按 `x/y` 成员展开。**未做（已登记）**：标记查找的 `MatchScaleX/Y`、Blob 标签的 `ClassLabel` vs `LabelValue`、轮廓匹配的 `MatchScaleX/Y` 与 `MatchModelName`、点点测量的 `P2C1DistCenter/Closest/Farthest` 三个距离（原厂按中心/最近/最远分别给值，本方只有一个 `dist`，需算法补数据）。验证：全量 Release 0 错误；`Inspection` **153/153**、`BlobAnalysis` **154/154**、`ImageProcessing` **67/67**、`LogicData` **96/96**、`Measure` **14/14**。**仍待取证/复核**：条件分支、图像源、机器学习分类、数据分类。

**2026-11-27 全工具结果表列按原厂对齐（统一验收前收口）**：按 `Display.xml` 的 `Result List`（`Type="datalist"` 的 `Colume`）逐个核对并修正三张表：① 灰度匹配（`IMVSGrayMatchModuVA`）→ `MatchBoxCenterX,CenterY,MatchPointX,MatchPointY,MatchBoxAngle,MatchScore` 六列；② 标记查找（`IMVSMarkFindModu`）→ 八列中的七列（原厂分 `MatchScaleX/MatchScaleY`，本方只有各向同性 `scale`，缺一列已登记）；③ Blob 标签（`IMVSBlobFindLabelsModu`）→ 十一列顺序（原厂 `ClassLabel` 与 `LabelValue` 两列，本方只有单一 `label`，先出「标签值」）。三处都删掉原厂没有的「序号」「判定」列，并保留原有 `geometryMember/geometrySourceMember`（行选中高亮）。**契约配套**：`ToolResultColumn` 的 `memberPath` 已能取记录内字段，但唯一性判据仍按 `FieldId`，同一记录字段出两列会被判“结果列身份重复”；改为按 `Key`（默认等于字段名）判唯一（`ToolResultDeclaration:300-305`），语义仍是“不许出现重复列”。验证：全量 Release 0 错误；`Inspection` **153/153**、`LogicData` **96/96**、`ImageProcessing` **67/67**、`Measure` **14/14**、`BlobAnalysis` **154/154**、`SunEyeVision.UI.Tests` **376/376**。

**当前工具对齐状态台账（统一验收用）**：已人工复核通过＝帧平均、划片拆分；已实现待复核＝颜色提取、像素统计；本轮修正结果表列待复核＝灰度匹配、标记查找、Blob 标签；前序已对齐（结果页 5 列 + datachart）待复核＝亮度测量；**尚未逐项取证/复核**＝轮廓匹配、圆查找、直线查找、圆圆测量、点点测量、Blob 分析、条件分支、图像源、机器学习分类、数据分类——这 10 个保留既有实现，本轮未重新对照原厂 `AlgorithmTab/Display`，不得计入“已对齐”。

**2026-11-27 划片拆分人工复核通过（第二个过关工具）+ 验证方式升级**：用户复核结论“复合是 ok 的”，划片拆分记为过关。三项缺陷的根因与修复见提交 `ce92c5ce4`（多出的第三页签＝`pageOnlyPages` 只排序不过滤 + 显示行固定落「结果显示」页；绘制/继承点不动与位置修正红框＝`CandidateInputValidation` 跨三份 Schema 用 `Single` 解析端口，实测 `Sequence contains more than one matching element`，被宿主转成行级 `EditError`）。**教训固化（不是只写总结）**：① 技能《逆向对标》§7 新增三条陷阱（`PageOnlyPages` 不是过滤器 / 只验结构不验操作 / 同一 id 多份 Schema 禁用 `Single`），§9.3 增加“可操作项必须真实操作”“页签集合按 AlgorithmTab 逐条核对，注释掉的 Tab 不得出现”；② 技能《方案测试》新增「交互行为断言（结构全绿≠能用）」小节，规定单选/开关/数值/下拉/页签各自必须断言什么；③ 新增共享探针 `tests/SunEyeVision.UI.Tests/Session/ParameterPageProbe.cs`（真实节点会话 → 打开调试窗口 → 枚举页签/行 → `TrySet` 一次真实编辑），划片拆分三条用例改为复用它，后续每个工具直接调用，不再各写一套夹具。验证：UI **368/368**、`LogicData` 96/96、全量 Release 0 错误。

**2026-11-27 像素统计（VA）与原厂对齐 + 一处取证纠错**：先纠正身份——原厂 `Measurement` 下有两个模块：`IMVSPixelCountModu`（`ToolItemInfo.xml` 标 `isVisible=false`，工具箱隐藏）与 `IMVSPixelCountModuVA`（可见，`priority=9`）。本方 `PixelCount`（名称「像素统计」、序号 9、32 组区间 + `PixelModuRangeConfigList`）对应的是 **VA**，此前按隐藏模块得出的“原厂只有 LowThresh/HighThresh、结果表 2 列 1 行”是拿错模块的结论，已作废并把该陷阱写进《逆向对标》技能（取证前先读 `ToolItemInfo.xml` 确认 `isVisible`/`priority`/名称后缀）。按 VA 声明（`IMVSPixelCountModuVAAlgorithmTab.xml:54-267`、`...VADisplay.xml`）实测差异并修正：① **当前结果表列**由 6 列（序号/灰度下限/灰度上限/像素数/比率/判定）改为原厂 `Colume="Count,Ratio"` 的两列（像素数 / 比率），每区间一行；② **图像显示**删除 VA 不存在的「扇环区域」行（VA 的 ResultShow 只有 CheckZone / Fixtured Point / Unfixtured Point / ResutlText，Display.xml 也无 Annular 对象；ROI 形状仍保留 Box/SectorRing/Sector 三选）；③ **文本行**按 `ResutlText` 的 `PanVisible="False"` 不再出「眼睛」行（显示字段 28 → 22）；④ **判定开关**去掉自拟的「已启用/未启用」小字（原厂 Boolean 无 Tips），并**恢复判定区绑定入口**——VA 的 `Tab_Check Result` 未标 `SubscribeVisible="False"`（非 VA 才标），数量/比率四个范围行补 `Constant|Reference`。验证：全量 Release 0 错误；`LogicData` **96/96**、`ImageProcessing.Tests` **67/67**、`SunEyeVision.UI.Tests` **376/376**（新增 `PixelCountParameterInteractionTests` 4 条真实节点会话断言：三页签、运行参数区间数量行、两个判定开关可切换无错、ROI 绘制→继承四模式）。**待人工复核**：①运行参数页是区间列表面板（添加/删除 + 每区间一行上下限）；②结果显示页只有「数量判断/比率判断 + 两个范围」与 ROI/基准点/运行点（无扇环、无文本行）；③当前结果表是两列（像素数/比率），每区间一行；④判定范围行带绑定按钮。

**2026-11-27 划片拆分运行参数补回原厂绑定入口（人工复核第 5 项）**：用户指出运行参数行与原厂不符——原厂该行是**带绑定（订阅）功能的参数行**，本方只是普通数值框。证据：`IMVSDivideImageModuAlgorithmTab.xml` 的 `Category Name="Tab_Run Params"` **未标** `SubscribeVisible="False"`，而颜色提取的 `Tab_Check Result` 显式标了 `SubscribeVisible="False"`（`:52`）——说明该属性默认允许订阅，缺省即带绑定入口。改动：四个运行参数（`NumX/NumY/OverlaprateX/OverlaprateY`）声明补 `modes: Constant | Reference`，`ManifestCompiler.BuildSettings` 才会设 `AllowReference=true`，行才渲染绑定按钮。**同时暴露并修复同一个框架缺陷的第二处**：`DocumentSession.ReferenceSelections:38-42` 也用 `Single` 跨三份 Schema 找端口，参数 id 在执行契约有可选副本 → 点绑定直接报“目标字段缺失或正式声明身份不唯一”，与 `CandidateInputValidation` 同源；改为按「设置 → 显示 → 执行」取最具体声明（技能陷阱条目已补记两处站位）。验证：全量 Release 0 错误；`SunEyeVision.UI.Tests` **372/372**（新增 `Run_parameters_expose_the_original_binding_entry`：真实节点会话切到运行参数页，四行 `ReferenceDataA` 均非空）；`ImageProcessing.Tests` **67/67**（新增声明断言：四端口带 Reference 且行 `AllowReference=true`）；`LogicData` 96/96。**待人工复核**：运行参数四行右侧应出现绑定按钮，点开能选上游数值来源。

**2026-11-27 颜色提取全量对齐（第三个工具，已实施待人工复核）**：按原厂 `IMVSColorExtractModuAlgorithmTab.xml` / `Algorithm.xml` / `Display.xml` 实施四项。① **基本参数页补 ROI 整组**（此前完全没有）：新增 `ColorExtractRoi.cs`（ROI 文档/继承方式/矩形来源/圆形来源/Assist），编辑器改走共享 `NativeStandardBasicPage`（与划片拆分同一路径），形状白名单按原厂 `ROISelection="Box SectorRing Sector"`，继承方式按 `InheritWayGroup2` 四模式（按矩形区域/按矩形参数/按圆形区域/按圆形参数），Assist 组按 `AssistGroup`（Assist0=位置修正）；manifest 增加 `roi.position-correction` 参数、`基本参数/ROI区域` 分组（CanTriggerRun=true）与 `extraInputs`。② **面积范围改回原厂 Float**：`AreaLimitLow/High` 由 `Integer/Int32` 改为 `Number/Float64`（下限行 `FloatBettween`、上限行 `Float`、小数位 0），成对行名由误写的「面积上限」改为原厂 `RunParam_Area Range` =「面积范围」；设置属性由 `long` 改 `double`，`ValidateKnownSettings` 同步；会话按 `ceil(low)/floor(high)` 转整数面积，避免 5.5 这类边界截断判错。③ **图像对象**：结果声明补 `OutImage` 图像对象（原厂 `Object Name="OutImage"`，zh-cn「输出图像数据」），结果区输出下拉条目名随之对齐；`InImage` 属输入侧下拉，不新增回声端口。④ 顺带把扇环行名由「扇环区域」改为 zh-cn 的「Annular」=「扇环检测区域」（与亮度测量/Blob 标签一致）。**验证**：全量 Release 0 错误；`ImageProcessing.Tests` **66/66**（原 62/66；4 项既存失败已修——3 项是颜色提取的面积类型/行名/端口集合断言随本次对齐更新，1 项是 `FindOutputDisplay` 应查结果契约而非执行契约，`ManifestCompiler.ExecutionSchema:215-217` 执行契约只声明端口）；`SunEyeVision.UI.Tests` **371/371**（新增 `ColorExtractParameterInteractionTests` 3 条真实节点会话断言：三页签、绘制→继承后四模式与圆形来源切换、位置修正联动 Assist 行）。**待人工复核**：① 基本参数页应只有「输入源 + ROI区域（ROI创建/形状/继承方式/位置修正）」；② 形状可选矩形/扇环/圆形；③ 运行参数页是整页颜色区域选择（无分组标题）；④ 结果显示页「颜色面积判断」关闭时不显示面积范围，开启后出现「面积范围」两个 Float 框；⑤ 历史结果 `Module Status:1 area:…`。

**2026-11-27 颜色提取取证（第三个工具，先取证后实现）**：原厂 `IMVSColorExtractModuAlgorithmTab.xml` 三个 Tab：`Tab_Basic Params`（`ImageSourceGroup` + `Tab_ROI Area`：`RoiSelectGroup` → `ROISelecter RoiType`（`ROISelection="Box SectorRing Sector"`、`FullScreenEnable=True`、`SelectType=Single`）→ `InheritWayGroup`（**链接 `InheritWayGroup2`**，四模式：按矩形区域/按矩形参数/按圆形区域/按圆形参数）→ `AssistGroup`）、`Tab_Run Params`（`TabType=1`，`CategoryNoHead` 内仅 `ColorExtractList InputColorRange`，zh-cn 名“颜色区域选择”）、`ResultShow`（`Tab_Check Result`：`AreaLimitEnable` 默认 False 且为 False 时 Hidden 掉 `RangeAreaLimit`；`RangeAreaLimit` 是 **FloatBettween**，0~9999999，步长 1，默认 1 / 9999999，行名“面积范围”，两端“面积下限/面积上限”；`Tab_Image Display` 四个 ImageViewConfig：ROI / Fixtured Point / Unfixtured Point / Annular；`TextDisplayGroup`）。Display.xml 七个对象：Show Text、InImage、OutImage、ROI(rect)、Fixtured Point、Unfixtured Point、Data Record、Annular(annularsector)。本方现状：基本参数页**完全没有 ROI 组**（编辑器未调 `NativeStandardPage`/`Roi.Add`，manifest 也无 `roiGroups`）；面积范围用的是 `Integer` + `IntegerBettween` 且 pair 标签误写“面积上限”（原厂“面积范围”）；显示声明缺 InImage/OutImage 两个图像对象。**待用户确认后实施。**

**2026-11-27 划片拆分人工复核三项缺陷（多出第三页签 / 绘制·继承不能切换 / 位置修正点出红框）**：三项均已定位到根因并修复，其中第 2、3 项是**同一个框架缺陷**，影响全部 manifest 工具的参数编辑。

**原厂证据**：① `IMVSDivideImageModuAlgorithmTab.xml:85-103` 把整个 `Tab Name="ResultShow"` 注释掉——原厂参数页只有「基本参数 / 运行参数」两页；② `Applications/Module(sp)/Group.xml` 的 `RoiSelectGroup` = `RadioSelecter Name="RoiSelect"`（`CurValue=0`，`EnumEntry` 0=`RunParam_Draw` 绘制、1=`RunParam_Inherit` 继承），`InheritWayGroup` = `RadioSelecter Name="InheritWay"`（0=By Region 按区域、1=By Parameter 按参数，`CustomVisible=False`，仅在选“继承”时由 MultiTrigger 显示），`AssistGroup` = `Boolean Name="Assist0"`（`DisplayName=Fixture`，默认 False，为 True 才显示 SelectWay / FixtureInitPoint / FixtureRunPoint）。

**根因与处置**：① **第三页签是声明通道缺口，不是排版问题**：`ParameterPresentationTree.Create:37-46` 里 `pageOnlyPages` 只做“排序 + 补空页”，**并不过滤**；而 `ManifestCompiler.DisplaySchema:350` 把每个显示行固定落在 `FieldLayout("结果显示", …)`，工具层因此没有“原厂整段注释掉这个 Tab”的表达手段。处置：`ToolSettingsViewOptions` 新增 `HiddenPages`，`DeclaredFieldsView` 对命中的页**不建 TabItem、不注册页构建器**（分组仍登记、字段与取值保留，语义等同原厂参数仍在配置文件里），划片拆分编辑器声明隐藏「结果显示」（其显示字段只供 OutputBox 叠加取色）。② **绘制/继承切换不了、位置修正红框是同一个宿主校验缺陷**：`CandidateInputValidation.cs:41-42` 用 `Schema.Inputs.Concat(SettingsSchema.Inputs).Concat(DisplaySchema.Inputs).Single(port => port.Id == fieldId)` 解析目标端口，而 `ManifestCompiler.ExecutionSchema:207-214` 把参数以“可选副本”同时写进执行契约——同一个参数 id 在两份 Schema 里各有一份，`Single` 必然抛 `Sequence contains more than one matching element`，被 `RuntimeNodeConfigurationControl.ValidateChanges` 转成行级 `EditError`（表现为单选点不动、开关一点就红框）。处置：改为按“设置契约（参数行实际编辑的那份）→ 显示契约 → 执行契约（输入端口）”取最具体声明，重复 id 不再是错误。**旁证**：Blob（手写定义、参数不进执行契约）的 ROI 切换一直正常，manifest 工具全部不正常，与上述判断吻合。

**验证**：全量 Release **0 错误**；`SunEyeVision.UI.Tests` **368/368**（新增 `DivideImageParameterInteractionTests` 3 条，在真实节点会话里断言：页签恰为「基本参数/运行参数」、绘制→继承后 `input.roi.inheritance-mode=Rectangle` 且继承方式行与区域来源行出现、位置修正置 True 后无错误且 Assist 行可见）；`LogicData` **96/96**；`ImageProcessing.Tests` 62/66——4 项失败（`DivideImageDeclarationTests.Output_ports_keep_declared_types_and_result_panel_visibility` 与 `ColorExtractDeclarationTests` 3 项）已用 stash 回到 HEAD 复核，**HEAD 上同样失败**，属既存的显示节点/输入端口断言漂移，不在本批范围。**未验**：真实程序人工复核（需重启后看三项）；分片框 2×3 是否画出 6 个蓝框。

**2026-11-27 显示层支持“数组几何”（划片拆分 OutputBox 接通）**：原厂 `DivideRect*` 是数组通道（`ArrayMatch="true"`，每片一个矩形），但本方显示链要求“行式描述符”才能成像：`ManifestCompiler.Descriptor` 在没有行端口/槽位时直接抛错，`ResultDisplayState` 强制 `Descriptor` 非空，导致划片拆分连几何都没有入口。改造：① `IToolResultDisplayProvider.ResultDisplay` 与 `ToolDefinition` 改为**可空**，`ManifestCompiler.Descriptor` 在无行合同时返回 `null` 而不是抛错；② `ResultDisplayState.Descriptor` 可空，呈现层把行/文字读取用 `descriptor is not null` 收口，几何组仍按 `RoiStyle(appearance, role)` 独立绘制；③ 划片拆分 `DivideImageOutput` 实现 `IToolResultGeometryOutput`，把 `output.divide-rects` 展开成 `Inspection` 组的 N 个矩形（帧取输入图像帧），并按原厂 `OutputBox` 声明固定外观（蓝/红、线宽 2、无样式对话框）；④ 编辑器已把页限定为“基本参数/运行参数”，这条显示声明不会产生原厂没有的结果显示页。验证：全量 Release 0 错误；`DivideImage` 24/25（剩一项仍是另一批的 `Output_ports_keep_declared_types_...` 输入端口断言漂移）；`SunEyeVision.UI.Tests` 365/365；新增断言：无行合同时 `ResultDisplay` 为 null、外观为蓝/红线宽 2、几何组 6 个矩形且帧等于输入帧。**待人工复核分片框是否按 2×3 画出 6 个蓝框。**

**2026-11-27 划片拆分复核准备（第二工具）**：① **纠正上表判断**——划片拆分的 ROI 区域与 Assist 组**已实现**：`DivideImageParameterEditor:16-19` 已调用 `DivideImageRoi.Add` / `DivideImageAssist.Add`，manifest 的 `roiGroups` 只负责登记分区（`DeclaredSettingsView:270` 唯二消费点是登记页分组），所以“缺 ROI 组”不成立。② 补上 Data Record：按 `IMVSDivideImageModuDisplay.xml` 的 `Module Status:{0} ` ← `ModuStatus` 声明（原历史为空），加一条声明断言；`DivideImage` 定向测试 2/2（`Output_ports_keep_declared_types_and_result_panel_visibility` 仍为另一批的输入端口断言漂移，非本批）。③ **唯一真实缺口是 `OutputBox`**：原厂 `DivideRect*` 是**数组通道**（`ArrayMatch="true"`，每个分片一个矩形），本方显示层只支持“每行一个几何”（Rows 投影），属性列 + 数组几何没有承载路径；要补需在显示合同/呈现层增加“一个端口展开为 N 个形状”的能力（估 3–5h，同时可惠及轮廓匹配等数组型工具），或把投影改成 Rows（会改变结果树语义，与原厂数组输出不符）。**待用户决定是否先做该框架能力。**

**2026-11-27 帧平均人工复核结论（首个过关工具）**：除「运行参数」两枚命令按钮尺寸外全部通过。证据：原厂 `CommandSelecter.LangCurrentImageWidth` 中文 116 / English 150（`decompiled/ModuleControls/IMVSFrameMeanModuControl/Apps.XmlParser.ParamTab/CommandSelecter.cs:61-70`），模板列宽绑定该值（`datatemplate/paramusercontroldatatemplate.xaml:50-52`），按钮按固定宽排列、不随面板拉伸。本方 `NativeCommandSelector` 原先用 `*` 拉伸列宽（截图里按钮被拉宽）。处置：控件新增 `CommandButtonWidth`（中文 116 / English 150），两列宽度改为绑定它；`FrameMeanPresentationTests` 增加两条断言（列宽属性值、两枚命令按钮 `ActualWidth` 等于该值）。**待用户重启后复核这一项。**

**2026-11-27 人工复核发现的两个“假缺陷”（均为运行版本问题，非源码缺陷）**：① 拖「帧平均」报 `An item with the same key has already been added. Key: proc.step`——当前源码与产品载荷里全部 12 个工具都能通过“创建节点 + 提交编辑”，三份声明（参数/执行/显示）id 唯一且显示字段不与参数同名；新增回归测试 `NodeCreationDeclarationTests`（2 项）固化该门禁（提交 `374f00245`）。报错来自 16:12 重建前启动的旧进程。② 节点建出但底部报 `参数页组装失败：Method not found: 'Void SunEyeVision.Plugin.Wpf.Presenter…'`——部署根里 `SunEyeVision.UI.dll` 停在 15:59，而 `Plugin.Wpf` 已到 16:14，**增量构建未重编宿主**，宿主仍调用旧构造签名。处置：`dotnet build SunEyeVision.slnx -c Release -t:Rebuild` 后根目录四个程序集统一为 16:17。**工艺要求（新增）**：凡改动 `Plugin.Contracts`/`Plugin.Wpf` 等共享程序集，交给人工验收前必须做一次 `-t:Rebuild`，或核对 `Release/SunEyeVision_v1.0.0/SunEyeVision/` 下 `SunEyeVision.UI.dll` 不早于 `SunEyeVision.Plugin.Wpf.dll`，否则会出现 `Method not found` 这类“假崩溃”。

**2026-11-27 工作方式：逐工具对齐 + 每个工具人工复核后过关**：用户决定不再按“批”推进工具 UI，改为**一次只做一个工具**：取证对照 → 实现 → 构建/自测 → 出人工复核清单 → 用户在真实程序里复核 → 记录结论 → 才进入下一个工具。复核清单固定六项：①页签与顺序 ②分组与行清单 ③行文案/默认值/范围/步进 ④结果显示页可配置行 ⑤图像下拉条目与默认选中 ⑥历史结果文本；另核底部按钮与结果树。顺序（图像处理批）：**帧平均 → 划片拆分 → 颜色提取**，之后测量批、匹配批同法。未通过复核的工具不往下推进；复核中发现的新差异只追加到该工具清单，不跨工具混改。

**2026-11-27 用户决定：阶段优先级调整（工具UI → 算法 → 结果工作区对接）**：现行顺序固定为 ① 先把**所有工具自身的 UI** 与原厂对齐（参数页/结果显示页/控件组合/文案/显隐/默认值/模板键）；② 再对齐**基于 Halcon 的算法逻辑**与原厂自研算法的语义；③ 最后再回来完成结果工作区与节点/控件的对接（图像对象、HikHistogram、DataRecord 的剩余部分）。理由（用户原话归纳）：结果工作区这块属于“工具节点和其他控件的对接”，而我们工具本身还有较多问题，应先保证工具 UI 与算法正确，再做对接。该线现状：主干已提交并验证（`eb9b9ee7f`…`c085b9c06`：图像对象声明化、datachart 图表承载、datarecord 标量与逐实例历史行、`WorkspaceImageLabel` 硬编码已删除），剩余项按 A–J 登记在本文件对应条目中，恢复时按 A→J 继续；其中 G（模块排序）需用户提供 VM 多上游截图。**恢复条件：①与②完成后继续。**

**2026-11-27 逐实例历史记录（原厂 ArrayMatch）落地**：原件第二条 datarecord 是 `ArrayMatch="true"`——按实例数组每个一行、模板里的 `{ID}` 是实例序号（`Object.cs:1051-1087`、`ModuleDisplayDecorator.cs:784-805`）。本批：① 契约新增 `ToolResultRowRecord`（模板 + 行端口 + 成员通道，成员支持 `记录内路径`）；`ToolSchema.RowRecords` 校验行端口是记录序列、成员可逐级解析；② `ResultHistoryBuffer.Freeze` 在标量记录之后按行展开，`{ID}` 换成 1 起序号，成员取不到值的行跳过（与原厂一致）；③ 灰度匹配按 `MatchResult{ID}:CenterPoint(...) MatchPoint(...) Angle = {4} Score = {5}` 声明（通道 `box/center/x`、`box/center/y`、`center-x`、`center-y`、`box/angle-degrees`、`score`），Blob 标签按 `BlobInfo{ID}:Label{0},Area{1},Circumference{2},CentroidX{3},CentroidY{4},Angle{5}` 声明。验证：全量 Release 0 错误；`LogicData` **96/96**（新增 `ResultHistoryTests` 两条：逐实例展开与 `{ID}` 替换、标量与逐行记录按声明顺序共存）；`Inspection` **153/153**（含两条新增逐实例声明断言）；`BlobAnalysis` **154/154**；`SunEyeVision.UI.Tests` **365/365**（首次与全量构建并发跑出现 6 项文件锁失败，串行复跑全绿——教训：构建与测试宿主会争用同一 payload，不能并发）。**排查记录**：改契约后 `Inspection` 一度报 `MissingMethodException`（旧 `ToolSchema..ctor`）——测试从运行时载荷解析 `SunEyeVision.*`，契约变更后必须先做一次全量 Release 构建刷新载荷，再跑测试。**未做**：标记查找的逐实例记录（原厂要 `MatchScaleX/MatchScaleY`，本方只有各向同性 `scale`，需先补能力）、轮廓匹配的逐实例记录（仍是数组输出，需先迁移）；Blob 的逐实例记录已按 `BlobInfo{ID}:Area{0},Circumference{1},CentroidX{2},CentroidY{3},Angle{4}` 补上（`BlobSchema.BlobsPort` + `oriented-bounds/angle-degrees`，验证 154/154）。

**2026-11-27 历史记录补齐 Blob/像素统计/轮廓匹配**：三个手写定义的工具有了原厂 datarecord 声明（Blob `Module Status:{0}Blob Numer{1}Total Area{2}` ← ModuStatus/BlobNum/TotalArea；像素统计 `ModuleStatus:{0}PixelNum:{1} ,Rate{2}` ← Status/Count/Ratio；轮廓匹配 `ModuleStatus:{0}MatchNum:{1} ` ← Status/Count），各加一条声明断言。提交时只叠加本批改动到 HEAD 版本，工作区里其它批次未完成的改动（Blob ROI 改名、ROI 输入行、扇环显示组）保持未提交；另补一笔 `fix(构建)` 把误带入的 Blob ROI 改名行退回已提交版本，恢复提交点可编译。验证：全量 Release 0 错误；`BlobAnalysis` 154/154；`LogicData` 94/94；`Inspection` 153/153。

**2026-11-27 图像处理测试线程模型收口**：`ImageProcessing.Tests` 的 `FrameMeanPresentationTests` 与 `DivideImagePresentationTests` 各自新建 STA 线程，同进程多 UI 线程会让 WPF 静态资源缓存跨线程失效（全量跑时 4 项失败、单跑通过）。改法与 `Measure.Tests` 一致：共用 `tests/_shared/WpfTestDispatcher` 的同一测试自有 STA owner，并加入同一 xUnit 集合串行。结果：该项目 **58 通过**（原 54），剩 4 项失败属另一批 `ColorExtract`/`DivideImage` 的输入端口与设置往返断言漂移，不在本批范围。

**2026-11-27 结果区图像下拉改由原厂图像对象声明取名**：证据 `DisplayImageListDecorator.cs:240-283`（下拉候选=各模块 Display.xml 的 `image`/`pixelinfoimage` 对象，条目名=`模块名 + . + 本地化(对象名)`）、`:268`（`OutputMask` 排末尾）、`:257-283`（输入侧下拉只放真正接入本模块图像输入的来源）。改动：① 契约新增 `ToolResultImageObject`（结果端口 + 对象名 + 是否掩膜）→ `ToolSchema.ImageObjects`（端口必须已声明且唯一，不参与 Schema 指纹，`ManifestCompiler` 与结果快照都透传）；② 图像源声明 `输出图像`/`灰度图像数据`（原厂对象 `OutputImage`/`OutputImageMono8`），Blob 声明 `显示Blob图像`/`显示二值化图像`/`输出掩膜`(isMask)；③ 宿主 `MainWindowViewModel` 的图像下拉条目改用声明的对象名（未声明的工具回退通道显示名），删除按工具类型硬编码的 `WorkspaceImageLabel`。验证：全量 Release 0 错误；`BlobAnalysis` 153/153；`SunEyeVision.UI.Tests` 365/365（含新增的取名规则断言）；图像源新增声明断言 1/1。**未做**：模块内/跨模块排序——原件按模块名排序（`:238`），本方是"当前模块优先"，与既有实机记录冲突，需实机复核后再定；其余未声明对象名的工具仍显示通道名（需逐个补对象名取证）。

**2026-11-27 历史记录扩展到三个匹配类工具（行表形态通道）**：延续上一条声明化机制，放开“仅属性列”限制——行表形态的历史通道取自**附加输出端口**（行内成员不是输出端口，`ToolSchema` 按最终输出端口复核，误引即报错），`ManifestCompiler.ResultSchema` 两个分支都透传 `Records`。按原厂 Display.xml 逐字声明标量汇总记录：灰度匹配与标记查找 `ModuleStatus:{0}MatchNum:{1} `（Status/Count，`IMVSGrayMatchModuDisplay.xml`、`IMVSMarkFindModuDisplay.xml`）、Blob 标签 `Module Status:{0}Blob Numer{1}Total Area{2}`（Status/Count/TotalArea，`IMVSBlobFindLabelsModuDisplay.xml`）。颜色提取的 `Module Status:{0} area:{1}` 已写好但**留在工作区未提交**——该文件同时依赖未提交的 `ColorExtractResultDisplay.TextContent`，需与其显示契约批次一起落。验证：全量 Release 0 错误；`Inspection.Tests` **152/152**（含 3 条新增记录断言）。**未做**：逐目标 `ArrayMatch` 第二记录（需按实例数组展开，另批）、PixelCount 行内成员通道。**另记**：`ImageProcessing.Tests` 8 项失败与本批无关——4 项是 `ColorExtract`/`DivideImage` 输入端口与设置往返断言在该工作区未提交改动下已漂移，3 项是两个 WPF 视图测试类各自开 STA 线程触发的资源缓存跨线程问题（与 Measure.Tests 同源，可用同一共享调度器修，属那批的收口范围）。

**2026-11-27 历史结果“模块数据”改由原厂 datarecord 声明生成**：原厂历史页签绑定 `m_CurrentInfo.ModuleDisplayInfoList`（`ModuleResultView.xaml:303-322`），每行 `Content` 由 `datarecord` 对象的 `Content` 模板 + `Mapping` 通道在每次执行后格式化（`ModuleDisplayDecorator.cs:781-820` → `Object.cs:1051-1087`：按通道名取本次结果值、任一通道有值才出行、取不到时不出行），失败执行则输出 `Status:0 ErrorCode:0x… ErrorInfo:…`。本方此前由工具自实现 `IToolResultRecordOutput.DescribeResultRecords()` 提供文本，帧平均/亮度测量根本没有历史行。本批落声明化：① 契约新增 `ToolResultRecord`（Content 模板 + Mapping 通道，声明期校验占位序号与通道对应、拒绝具名占位与行表形态），`ToolResultDeclaration.Records` → `ToolSchema.ResultRecords`（通道必须是已声明输出端口，`ManifestCompiler.ResultSchema` 透传，不参与 Schema 指纹以免影响已存方案）；② `ResultHistoryBuffer.Freeze` 优先按声明格式化（`CultureInfo.InvariantCulture`），无声明时才回落到既有自述文本，同一工具只走一条路径；③ 帧平均按 `IMVSFrameMeanModuDisplay.xml:33-38`、亮度测量按 `IMVSIntensityMeasureModuDisplay.xml:51-56` 逐字声明原厂 Content/Mapping。验证：全量 Release 0 错误；`LogicData` 93/93（新增亮度测量真实执行 → 快照 `ResultRecords` 断言，模板占位全部替换）；`FrameMeanDeclarationTests` 7/7（新增记录声明断言）；`RuntimeQuery.Tests` 7/7；`SunEyeVision.UI.Tests` 364/364。**未做**：PixelCount 的行表形态通道（需按行展开）、Blob 的 `ArrayMatch` 多行记录、其余 5 个仍走自述文本的工具迁移、失败执行的 `ErrorCode` 段（仍只写 `Status:0 <消息>`）。**另记**：`ImageInput.Runtime.Tests` 5 项与 `OutcomeOwnership.Tests` 1 项失败与本批无关——前者 2 项是测试期望仍是旧英文文本、实现已提交为中文，另 3 项失败落在工作中未提交的 `ImageSourceProjectionBinding.cs` 改动上；后者报“缺少正式封包测试目录”属环境前提缺失。

**2026-11-27 If 分支测试转绿：中性运行时测试项目不再编译 WPF**：`LogicData` 的 3 条 `IfBranchFlowTests` 报 “Neutral runtime component cannot depend on UI/SDK/WPF”。初判“If 工具 csproj 缺组件注册”经核对**不成立**（`SunEyeVision.Tool.If.csproj:10-13` 与 `:20-30` 的 `ToolComponent*` 与 `AssemblyAttribute` 均已具备）。真因：该测试项目为承载亮度测量结果页的真实窗口断言开启了 `UseWPF`，测试程序集自身因此带上 `PresentationFramework` 引用；而 `IfBranchFlowTests` 用测试内桩工具（`ConstantNumberTool`/`UndeclaredBranchTool`）走 `RuntimeDirectorySnapshot.Prepare` → `RuntimeComponentAdmission.cs:16-19` 对桩所在程序集判成“中性运行时依赖 UI/SDK/WPF”。处置：① 唯一使用 WPF 的 `IntensityMeasurePresentationTests` 迁到测量类 WPF 测试项目 `SunEyeVision.Tools.Measure.Tests`（新增对亮度测量工具的引用）；② `LogicData` 去掉 `UseWPF`，回到中性运行时测试项目；③ 两个 WPF 视图测试类统一改用 `tests/_shared/WpfTestDispatcher`（同一测试自有 STA owner）并加 `[Collection("Measure WPF")]` 串行——同进程多个 UI 线程会让 WPF 静态资源缓存跨线程失效（表现为 BAML 解析异常），这一条是排查中实测确认的。验证：全量 Release 0 错误；`LogicData` **92/92**（原 90/93，3 条既存失败全部转绿）；`Measure.Tests` **14/14**（含迁入的亮度测量结果页断言）。

**2026-11-27 IntensityMeasure 当前结果页按原厂补齐（datalist 表 + datachart 直方图）**：原厂 `IMVSIntensityMeasureModuDisplay.xml:57-62` 声明 `Result List`（`Type="datalist"`，列为 `LumMin,LumMax,LumMean,LumStd,HistContrast`），`:63-67` 声明 `LumHistogram`（`Type="datachart"`，`VerticalAxis Mapping="LumHistogram"`，无 `Width`）；`ModuleResultView.xaml:292-301` 在同一格并排承载结果表（中列）与图表（左列、`ZIndex=1`），`ModuleResultView.xaml.cs:1660-1684` 仅当 datachart 声明 `Width` 才隐藏结果表，`:1829-1857` 组装折线，`:1458-1469` 以“索引 -1 → 0”刷新选中系列。本方此前 `DesktopToolPresentation.cs:70` 对 `ResultProjectionKind.PropertyList` 直接返回 `null`，导致该工具根本没有“当前结果”页签。本批改动：① 契约新增 `ToolResultChart`（fieldId = 原件 `VerticalAxis` 映射、label = 系列名、width = 原件 `Width`），`ToolResultDeclaration.Chart` → `ResultChartDescriptor` → `ResultProjectionDescriptor.Chart`，`ToolDefinition.BuildProjection` 在两个分支透传，`Validate` 要求图表源是已声明的数值序列（参数追加在末尾，既有调用零改动）；② 原厂 `HikHistogram` 中性迁移为 `Histogram`（`SunEyeVision.Plugin.Wpf.Native.Input.Interaction.Controls`，模板元素用完整单词 `PointCircle`/`PointLabel`，自带无边框显示层与透明下拉按钮样式，底纹用已迁移 `gridbrushimg.png`），恢复 `MultiLangItem.cs`，删除两个 `.pending` 占位；③ `DeclaredResultTable` 承载图表：有 datachart 时同格并排（图左 `ZIndex=1`、表右），`Width>0` 才隐藏表，无图表时保持 `Content=DataGrid` 不变（其余工具零影响）；④ IntensityMeasure 声明改为 `StandardTable`（原厂 datalist 才产生当前结果页签）、列收敛为原厂 5 列、加 `chart: LumHistogram`，`output.rows` 树行改为 `displayInResultPanel:false`（内部槽位路径不是用户可见结果）。验证：`Plugin.Wpf`/工具/全量 Release 构建 0 错误；`IntensityMeasure` 29/29；`SunEyeVision.UI.Tests` 363/363（新增 `Declared_chart_sits_beside_the_current_result_table_and_hides_it_only_when_width_is_declared`）；`LogicData` 90/93，3 条 `IfBranchFlowTests` 仍为既存失败（根因与修复见下一条，初判"工具 csproj 缺注册"经核对不成立）。**未做**：PixelCount 的同类 datalist 当前结果页、Data Record 历史结果映射、图像对象声明化、图表选中线初值（原件取 `MinScore`，本工具无对应参数）、真实窗口人工验收。未提交。

**2026-11-27 结果工作区原厂结构复核（纠正判断）**：原厂 `ModuleResultView.xaml:40-202` 明确是「图像 / 模块结果」顶部页签 + 「当前结果 / 历史结果 / 帮助」底部页签；Display.xml 的 image 对象进入输入/输出图像下拉，`Data Record` 进入历史结果表，`Result List`/`LumHistogram` 进入当前结果表与直方图，不是把多个对象叠到图像上。本方 `ResultWorkspaceShell.xaml` 已有这些页签、输入/输出下拉和双图开关，顶部文案已由“图像结果”改回原厂“图像”。真正缺口收敛为：①图像对象列表仍按 schema 枚举，未按 Display.xml 的顺序/默认/IsDisplay；②原厂 `HikHistogram` 尚未接入当前结果；③Data Record 历史内容尚未逐项映射。下一步按 `ModuleResultView` 接这三项，不再扩展“多对象 ResultDisplayDescriptor”。

**2026-11-27 IntensityMeasure 原厂结果页对齐**：按原厂 `ToolItemInfo.xml priority=8` 将目录顺序 `9`→`8`；按 `vm-intensity-result.png` 与 `AlgorithmTab.xml`/`Display.xml`，结果页收敛为「结果判断 → 图像显示（检测区域、文本、扇环检测区域）」。处理：① Result List 不再作为可编辑“亮度区域”行，仅保留默认外观；② Show Text 七行样式全部抑制，只保留“文本”眼睛行，文本仍按 Display.xml 默认值渲染；③ 基准点/运行点随位置修正开关显隐，默认不显示；④ 新增 `IntensityMeasurePresentationTests` 用真实 Window 断言可见行和视觉文本，排除“亮度区域/文本显示/结果列表/基准点/运行点”。验证：`IntensityMeasure` 29/29；完整 LogicData 90/93，3 条 `IfBranchFlowTests` 报中性运行时依赖 UI/SDK/WPF，本次未改 If，未归因本次，保留为独立架构债。未提交。

**2026-11-27 FrameMean 原厂身份对齐（第一批）**：按原厂 `ToolItemInfo.xml priority=19`、`IMVSFrameMeanModuCs.xml` 与实机标题“帧平均”，将 FrameMean Catalog 显示名由“帧均值”改为“帧平均”、顺序由 `10` 改为 `19`，同步工具/测试文案。`IMVSFrameMeanModuAlgorithmTab.xml` 的 `CommandSelecter_Frame` 已由 `FrameMeanCommandPanel` 的两图像按钮 + 已统计数量 + 清空按钮实现，`FrameMeanParameterEditor` 隐藏通用 `ProcStep` 行；`Algorithm.xml` 的默认值 `1` 与三项命令文案一致。`Display.xml` 另有 InImage/OutImage/ROI/Data Record；当前只声明 ResultShow 可配置的 CheckZone 行，ROI/InImage/DataRecord 显示链仍属未取证/未实施，不伪做。旧 `framemean-ui-confirmation-20261118.json` 记录的页签顺序差异需用当前实机/探针复核，未直接改。验证：FrameMean 17/17；SDK manifest 5/5；新增 `FrameMeanPresentationTests` 在真实 Window 中断言页签顺序为“基本参数/运行参数/结果显示”，并确认运行参数页物化共享 `NativeCommandSelector`。`result-new.png` 进一步确认结果显示页只有“图像显示/检测区域”可配置行，与原厂 `ResultShow` 的 `CheckZone` 一致；`Display.xml` 的 InImage/OutImage/Data Record 不再被误当成参数页字段；平台 `ResultDisplayDescriptor` 当前只有单行 graphic/text 合同，不含 InImage/OutImage 多图对象，需框架级扩展，保留为单独取证/设计任务。未提交。

**2026-11-27 参数模板交互三项收口（模板键声明化期间）**：① **单选组**：按原厂 `RadioSelecter.cs:13,37-56,122-127`、`EnumEntry.cs:121-126`、`EqualConverter.cs:14-18`、`paramusercontroldatatemplate.xaml:1343-1353` 确认值链为 `int`；产品链路本身正确，测试改为从 `EnumEntrysA[1].ValueA` 取真实命令参数，定向 1/1。② **批量数值**：`DeclaredRangeRow.OnNumericModelChanged` 在范围行未物化时无条件访问 `NativeView`，使隐藏页/构造期 `ReadNumericModels(All)` 返回 `Failed`；改为 `_nativeView?.RetireBorrowedInteractions()`，整组模板交互 32/32。③ **枚举弹窗**：测试缺 `FieldPresentation`，模板键落到 `String`，`Items.Count=0`；补 `displayType=Enumeration`、`choiceKeys/choiceLabels`，并显式展开弹层等待容器生成，1/1。④ **顺带修**：`ImageSourceProjectionBinding.MaterializeProjectionFields` 不再把引用字段以 `null` 物化，改为从投影输入集排除，修 `stitch.clear-value disallows null`；ROI 测试补 `SuppressNativeDialogAutoRespond`，消除全量顺序下的弹窗自动应答隔离失败。验证：最终 `SunEyeVision.UI.Tests` **362/362**；`ParameterTemplateInteractionTests` 32/32；`SourceAndVariablesSessionTests + ResultViewportFullscreenScopeTests` 36/36。未提交。

**2026-11-26 模板键声明化铺开（第 3 步，进度 4/18）**：按“形态 → 原厂键”规则批量标注：选项集合→`Enumeration`、布尔+提示→`BooleanTips`、普通布尔→`Boolean`、整数→`Integer`、浮点→`Float`、成对下限→`IntegerBettween`/`FloatBettween`、成对上限→`Integer`/`Float`、文本→`String`、路径→`OpenFileDialog`、记录→`Slot`。已完成：PixelCount（74 参数 + 15 显示行，含零推导断言）、CircleFind（28 处）、LineFind（24 处）、MachineLearningClassifier（25 处）。验证：全量 Release 0 错误；CircleFind 8/8、LineFind 16/16、PixelCount 36/36。`SunEyeVision.Tools.ClassifyCalib.Tests` 14 项失败为**既存部署依赖**（csproj 对工具程序集设 `Private=false`，测试输出目录无同名 DLL，报 `FileNotFoundException`），与本批改动无关。**剩余 14 个小工具（合计约 40 处）**，完成后删除 `ResolveTemplateKey` 推导分支并废除 `ToolPanelOverride`。

**2026-11-26 PixelCount 全字段模板键声明化（原厂 DisplayType 同构，第 2 步）**：像素统计 74 个参数 + 15 个显示行**全部**标注原厂模板键，不再依赖推导：① 非成对参数 `Integer`/`Boolean`/`BooleanTips`；② 成对下限 `IntegerBettween`（数量范围）、`FloatBettween`（比率范围）、`IntegerBettween`（32 组区间槽位）；③ 成对上限与槽位上限 `Integer`/`Float`（与推导结果一致，不留尾巴）；④ 显示行由 `ManifestCompiler.DisplaySchema` 生成 `Boolean`/`String`/`Float`/`Integer`/`Slot`。新增验收断言 `Every_field_declares_its_original_template_key`：遍历参数与显示两套 Schema，任一字段 `DisplayType` 为空即失败——这是“删除推导分支”的前置门禁。验证：全量 Release 0 错误；PixelCount 36/36；Manifest+FrameMean 36/36；新增断言 1/1。**下一步（步骤 3）**：其余 17 个工具逐字段标注（247 处 `FieldEditorKind` 引用），全部标注完成后删除 `ResolveTemplateKey` 的推导分支并废除 `ToolPanelOverride`。

**2026-11-26 参数行模板键改为声明直给（原厂 DisplayType 同构，第 1 步）**：按原厂“精确字符串 → 模板 key”重做参数行分派。取证结论：原厂 `UserTempConverter.cs:29-36` 只做 `dict.Contains(str) ? dict[str] : dict["Default"]`，无别名无推导；工具字典按约定路径自动合并、平台键恒压过工具键；原厂已有声明直给先例 `ExternDisplayType`（`ParamUserControl.xaml.cs:12-43`）。落地：① 新增契约层 `DeclaredFieldTemplateKey`（键名与原厂 DataTemplate 同名，UI-free）；② `FieldPresentation` 增可选 `DisplayType`，`ToolParameterDeclaration` 增 `displayType` 并由 `ManifestCompiler` 透传；③ `DeclaredFieldTemplateRegistry.ResolveTemplateKey` 改为**声明键优先**，推导分支标注为“迁移期，步骤3 删除”；④ 注册表常量改为引用契约常量，消除两处各写一份的漂移；⑤ `ManifestCompiler.DisplaySchema` 为显示行生成显式键（Boolean/String/Float/Integer/Slot）；⑥ PixelCount 的 6 个非成对参数标注真实键（Integer/Boolean/BooleanTips），成对行留给 `PairWith` 机制在步骤 3 统一。验证：全量 Release 0 错误；PixelCount 36/36；Manifest+FrameMean 36/36；UI 全量 42 失败＝既存基线（未新增，含 `ParameterTemplateInteractionTests` 17 项环境失败）。**未做**：步骤 2 剩余（成对行标注）与步骤 3（删推导、18 工具逐字段标注、`ToolPanelOverride` 废除）。

**2026-11-26 PixelCount 迁移第二步：参数与 ROI 组迁入 manifest，删除 XML 真源**：① `PixelCountManifest` 补齐参数声明：10 个原厂参数（ROI区域类型/输出掩膜/位置修正/区间数量/数量判断+上下限/比率判断+上下限），带 `ParamKey`（原厂 Name）、`Storage=Int32`、`TipsOn/TipsOff`（布尔提示）；② 32 组区间端点槽位（`range.{i}.min/max`，64 个字段）由循环生成，`Modes=Constant|Reference`，保留原厂 IDynamicChild 的静态等价语义；③ `Sections` 三组（基本参数/ROI区域、运行参数/阈值范围、结果显示/结果判定，含 `vmCategory`）；④ `Visibility` 两条（数量判断/比率判断 → 对应上下限）；⑤ `Pairs` 34 组（数量范围、比率范围 + 32 组区间），带原厂 `pairLabel`；⑥ `RoiGroups` 从 XML 搬到代码构造（绘制/继承、矩形/扇环行、区域类型图形/图像、掩膜与屏蔽区）；⑦ `InputPresentations` 改为**按端口**声明（输入源/ROI区域/输入掩膜，修正了“一份全局输入行”的错误建模）。`PixelCountParameterDefinition` 由 XML 加载改为 manifest 驱动（181 → 158 行，保留设置读写与字段映射）；删除 `Resources/PixelCountParameters.xml` 与 csproj 嵌入项。**顺带修正契约三处**：`ImageRoiMask` 模板误展开 fixture（掩膜与定位基准互斥）、非成对参数误设 `PairDisplayName`、`ToolParameterDeclaration` 缺 `Storage`。验证：全量 Release 0 错误；`PixelCount*` **36/36**；`Manifest*`+`FrameMean*` **36/36**；LogicData 全量 **90/90**。**行数未达 22% 目标**：迁移后 PixelCount .cs 合计 1,603 行（迁移前 1,562），声明类 384 → 425 行——减少的是 XML 与重复声明，新增的是 manifest 本体；真正的大头是 Editor 装配（359 行）与 Session/ROI，属于 C 阶段装配层收敛范围。

**2026-11-26 PixelCount 迁移第一步：显示与结果槽位改由 manifest 生成**：新增 `tools/SunEyeVision.PixelCount/PixelCountManifest.cs`（结果行 8 字段 + 槽位、4 个显示项：检测区域/基准点/运行点/文本，含各自 OK/NG 色、线宽、固定判定、点标签、样式对话框开关）；`PixelCountResultDisplay` 改为薄壳：`Schema`/`Descriptor`/`Defaults()`/`Capture()` 全部委托 `ManifestCompiler`，只保留 `display.roi`/`reference-point`/`run-point`/`text` 字段身份与 `Field()`、`DefaultTextContent`，**字段身份、顺序、默认值、布局与对话框属性与手写版逐项等价**。配套两处编译器等价修正：线宽/字号默认小数位对齐（2 位）、无独立主图形项时回退固定行样式（原件 PixelCount 区间行即固定绿/红、线宽 2），并更新相应断言。验证：全量 Release 0 错误；`PixelCount*` 测试 **36/36**。**未做（第二步）**：参数（12 项 + 32 组区间槽位 + 成对上下限 + 条件显隐）与 ROI 组仍走 `PixelCountParameters.xml`，`PixelCountParameterDefinition`/`PixelCountFields` 暂留；迁完后再删 XML 与两个参数声明文件。

**2026-11-26 工具层架构统一 · FrameMean 小步验证（清单够不够用）**：以 `FrameMean`（654 行、1 参数 + 1 显示项 + 属性列结果）为基准做等价验证，又发现 5 处清单表达力缺口并补齐：① **枚举参数**（原厂 `EnumEntrys`）→ `ToolChoice` + `Port.Choices` + `Choice` 编辑器 + 取值/显示名映射，枚举不参与引用绑定；② **输入行呈现**（缺它输入区组装成空页）→ `ToolInputPresentation(Label/Page/Section/Editor)`，`ExecutionSchema` 在设置行之前插入输入行并接续编号；③ **属性列结果**（FrameMean 是标量/图像端口，不是行表）→ `ToolResultShape.PropertyList`，字段直接成为输出端口，`ResultProjection` 为 `One` 且列引用端口本身；④ **结果字段补充维度** → `Nullable`/`Storage`/`ShowInResultPanel`/`Children`，`ResultSchema` 据此生成端口与结果树节点（行表形态不再生成结果树，因为行内字段不是输出端口）；⑤ **样式对话框** → `ToolDisplayItem.StyleDialog`，编译器生成 `DialogGroup/DialogTitle/DialogPrimary`（文本项无样式框）。同时把 `ToolResultDeclaration` 的 `rowsPortId`/`slots` 改为可空以支持属性列。验证：全量 Release 0 错误；`Manifest*`+`FrameMean*` 测试 **36/36**（新增 5 项 FrameMean 等价：枚举、输入行、属性列结果树、投影列、显示组）。**结论：清单目前能等价表达 FrameMean 的全部声明**；下一步迁移 PixelCount（XML + 成对 + 显隐 + ROI 组）。

**2026-11-26 工具层架构统一 · 六项原厂参数写法补齐（PixelCount 迁移前置）**：按 `原厂参数声明六项取证-20261126.md` 补齐 manifest 表达面，并让编译器真正消费（不是只声明不用）：① `ToolParameterDeclaration` 增 `ParamKey`（存储/算法键，与原厂 `Name` 对齐，默认=Id）、`DisplayNameKey`（原厂 `DisplayName`）、`AlgorithmIndex`（容器为 0）、`TipsOn`/`TipsOff`（原厂 `SelecetedTips`/`UnSelecetedTips`）；② 新增 `FieldVisibilityRule`（源字段+触发值+目标字段+`ClearsSubscription`），编译器把"单源单值"规则编译成 `FieldLayout.VisibleWhen`（多值/多规则留给页面装配器，不在声明期猜组合）；③ 新增 `ToolPairGroupDeclaration`（容器+上下限+约束），编译成 `FieldLayout.PairWith`；容器不要求是参数（原厂 `IntegerBettween` 是 UI 聚合、AlgorithmIndex=0、不参与下发）；④ 布尔 `TipsOn/TipsOff` → `BooleanStateTips`（原厂常驻小字 + 悬停）；⑤ 新增 `ToolSectionDeclaration`（Page/Section/NoHeader/CanTriggerRun/VmCategory），编译器用它的 Page 作 `FieldLayout.Page`（渲染只认 Page+Section，VmCategory 仅对齐校验）；⑥ 新增 `ToolRoiSelectDeclaration`（SelectType/Shapes/RoiMaxNum/FullScreenEnable/屏蔽区），按原厂 `InitMap` 规则校验：**单模式适用全部形状，多模式才逐个配对**，屏蔽区声明模式就必须给形状。验证：Contracts 0 错误；全量 Release 0 错误；`Manifest*` 测试 **31/31**（新增 7 项：三名独立、显隐编译与非法目标、成对编译与非法身份、布尔提示、分组页名、ROI 单/多模式与屏蔽区）。**说明**：多值显隐与"隐藏清订阅"的运行时行为、以及 VmCategory 的 UI 消费，留给 PixelCount 迁移时接入，当前为声明期契约。

**2026-11-26 工具层架构统一 · 任务4：ToolDefinition 基类**：新增 `src/Plugin.Contracts/Manifest/ToolDefinition.cs`：`ToolDefinition<TSettings,TOutput>` 实现 `IToolDefinition<T,T>`/`IToolSettingsFields`/`IToolCatalogProvider`/`IToolResultPresentationProvider`/`IToolResultDisplayProvider`，子类只给 `Manifest` 与 `Session`。Schema/Descriptor/Projection/Catalog/显示默认值全部 `Lazy` 转发 `ManifestCompiler`（**修掉基类构造期访问抽象 Manifest 的虚调用陷阱**）；`ReadSettings`/`MaterializeSettings` 按 manifest `PropertyName` 反射往返，缺字段由 `InputValues` 构造期直接拒绝（不静默补默认）；`Describe()` = 输入端口 + 设置参数。同时拆分 `ManifestCompiler.ExecutionSchema`（输入+参数）与 `SettingsSchema`（**仅参数**）——混入输入端口会让设置读写要求 `input.image`（编译期发现并修正）。验证：全量 Release 0 错误；`Manifest*` 测试 **24/24**（新增基类 5 项：目录/Schema 推导、设置往返、缺字段拒绝、投影列、显示外观捕获）。
**2026-11-26 工具层架构统一 · 任务3：ManifestCompiler 完成**：补 `DisplaySchema`/`DisplayDefaults`/`Appearance`：每个显示项生成 `display.&lt;group&gt;.*`（图形 visible/ok/ng/opacity/width；文本 visible/content/ok/ng/size/opacity/x/y；轮廓点仅 visible/ok/ng），`Appearance` 按 `ToolDisplayRole` 映射到 `ResultDisplayAppearance` 九个槽位，越界即抛、缺主图形即抛。`ToolDisplayItem` 增加 `GroupKey`（默认由角色派生，可沿用既有字段身份）与 `TextContent`。验证：Contracts 0 错误；显示测试 3 项（字段序、默认值往返、缺主图形拒绝）。`ManifestCompilerTests`+`ToolManifestContractTests` 共 19/19。

**2026-11-26 工具层架构统一 · 任务3 核心（过程记录）：ManifestCompiler 核心**：新增 `src/Plugin.Contracts/Manifest/ManifestCompiler.cs`（纯函数、无副作用）：① `InputPorts(ToolInputTemplate)` 按组合模板展开标准端口集（`input.image`/`input.roi`/`input.fixture`/`input.mask`，身份固定不手写）；② `SettingsSchema` 参数声明 → Port（携带 `FieldEditModes`/`FieldDefaultPresence`）+ `FieldPresentation`（editor 按类型 Shape 选 Record/Sequence/Scalar）+ `FieldLayout`（Min/Max/Decimals/Increment/AllowReference），顺序按声明序；③ `ResultSchema` 结果字段 → 单一行端口（`TypeRef.SequenceOf(RecordOf(rowsPortId+".row", fields))`）；④ `Descriptor` 槽位 → `ResultFieldPath`，含 `SelectedRectangleColor`/`Centroid`/`InnerRectangle`，不再声明轮廓点通道；⑤ `RoiEdit` 直通 manifest（无 ROI 返回 null，不伪造）。另在 `ToolResultDeclaration` 增 `SelectedRectangleColor`。验证：Contracts 0 错误；全量 Release 0 错误；`ManifestCompilerTests` + `ToolManifestContractTests` 共 **16/16**（端口展开 5 组、Schema 顺序与边界、行端口类型、Descriptor 路径、确定性、ROI 直通）。**待完成**：`DisplaySchema`（`display.<group>.*` 15 字段）+ `Appearance`（按角色映射 `ResultDisplayAppearance`），需与 PixelCount 现有 15 个显示字段逐项等价后再收口。

**2026-11-26 工具层架构统一 · 任务2：ToolManifest 声明契约落地**：新增 `src/Plugin.Contracts/Manifest/`（4 文件）：① `ToolManifest`（身份/分类/图标/参数/结果/显示/输入模板/ROI/面板 override 唯一真源）；② `ToolParameterDeclaration` + `ParameterBindingKinds`（五档可绑定：Constant/NodeOutput/Variable/ExternalGlobal/DisplayExpression，对应原件 SUBSCRIBE_VAR_* 与四类绑定）+ `FieldDefaultPresence`（旧方案补默认值语义）；③ `ToolResultDeclaration`/`ToolResultField`/`ToolResultColumn`/`ToolResultSlots`（槽位引用字段身份，供编译器生成 ResultFieldPath）；④ `ToolDisplayDeclaration`/`ToolDisplayItem`/`ToolDisplayRole`（10 角色对应 ResultDisplayAppearance 槽位，只给默认值）+ `ToolPanelOverride`（行级 key+原因，必须登记）；⑤ `IToolDynamicOutputs`（补输出侧动态端口，与 `IToolDynamicSettings` 分工）。全部构造期校验（身份唯一、槽位可解析、范围/步长/枚举合法、override 原因非空），无静默回退。验证：全量 Release 0 错误；新增 `ToolManifestContractTests` 6/6（合法构造、重复身份、未声明槽位、重复角色、override 原因、范围/步长）。

**2026-11-26 六项补齐收口：按原厂对照剔除冗余声明**：补齐后复查消费点，发现两项“只声明不消费”，按原厂职责对照处置：① **参数三名字**——原厂 `Name`/`DisplayName`/`AlgorithmIndex` 分别服务“存储与算法下发 / 界面文案 / 原生下标”，本方 `Port.Id` 已是存储键、`Label` 已是文案，且 **18 个工具全是托管算法、没有原生参数下发通道**，第三个名字没有落点，故删除 `ParamKey`/`DisplayNameKey`/`AlgorithmIndex`（含 PixelCount 清单里 12 处 `paramKey:` 与相关校验、测试；改为断言 `Id`/`Label`/`PropertyName` 三者的职责边界）。② **ROI 形状选择**——原厂 `ROISelecter` 是 **ROI 组内的一行**（`SelectType`/`ROISelection`/`RoiMaxNum`/`FullScreenEnable`），不是独立节点；本方的 `ToolRoiSelectDeclaration` 挂在 manifest 顶层没有任何消费点，故移到 `Plugin.Contracts` 根命名空间的 `RoiSelectDeclaration`，并作为 `RoiGroupDeclaration.Selection` 的成员，PixelCount 的 `BuildRoiGroup()` 直接给出 `Mul` + `Box/SectorRing/Polygon/Sector` + 16 + 全屏 + 屏蔽区 `Avoid/Polygon`（与原厂 XML 一致）。③ 分组级 `NoHeader`/`CanTriggerRun`/`VmCategory` 补进 `FieldLayout` 并由编译器按 `ToolSectionDeclaration` 下发，不再悬空。验证：全量 Release 0 错误；`Manifest*`+`FrameMean*` 36/36；PixelCount 37/37。**结论**：六项里 4 项（显隐、成对、布尔提示、ROI 形状选择）真正落地并被消费，分组级 3 个开关接通，唯一剔除的是本方架构里没有落点的“第三名字”。

**2026-11-26 模板键同构收口：删除平台推导 + 载荷修复**：① **载荷全红根因**：`product/ToolComponents.props` 只登记 12 个工具 ×2=24 条，而 6 个双项目合并后实际产出 36 个组件，封存脚本 `Release.Common.ps1:315` 判 `components.Count != ProductComponents.Count` 拒绝封存 → 载荷清单停在旧 SHA → 运行期 `Payload SHA mismatch`。补登记 6 个工具 ×2 条（Runtime + Editor 同指一个 csproj，Editor 带 `SharedAssembly`）后封存成功（`Build payload sealed: 9BA7F86F…`），UI 测试从全红回到既存基线。② **模板键标注补全**：新增契约层 `DeclaredFieldTemplateKey.FromPort(TypeRef, FieldEditorKind)`（只在读声明时调用一次）；补齐编译器输入行 `InputRowKey`、XML 加载器 3 处、`RootParameterCatalog` 回退行、5 个平台示例页 10 处、**12 个 `*ResultDisplay` 构建器**（target-typed `new(` 之前被扫描漏检）。③ **删除推导**：`ResolveTemplateKey` 只剩「声明键 → 查模板」，缺键直接抛错，不落 `Default`、不按端口类型猜。唯一保留的是 `inlineConstantReference` 前置覆盖——对应原厂 `ExternDisplayType` 运行时直给键（原件同名依赖属性）。验证：全量 Release（含封存）0 错误；Inspection 139/139、Blob 152/152、LogicData 91/91、Find 16/16、Measure 13/13、SDK 315/319（4 项既存环境失败：3 项 WorkflowRun 会话 + 1 项仓库根定位）。

**2026-11-26 工具层架构统一 · 任务1：Skipped 状态映射修复（P0）**：`ExecutionStatus.Skipped`（分支未选中，正常结果）在 `ToolResultViews.FromSnapshot` 的 switch 中落到 `_ => throw new ArgumentOutOfRangeException`，而画布 `DocumentCanvasProjection` 已把 Skipped 处理为常态外观——结果面板一旦遇到跳过节点即抛异常。修复：① `ResultViewState` 补 `Skipped`（`ResultPublication.cs`）；② 映射补 `ExecutionStatus.Skipped => ResultViewState.Skipped`（`ToolResultViews.cs`）；③ 显示层按“无结果”处理，与 NotExecuted 一致——`ResultPresentationPresenter` 的 root=null 条件、`available` 判定、StatusLabel（“已跳过”）、ValueText 图片占位，以及 `DeclaredPropertyList` 的同一份 StatusText/占位逻辑。新增回归测试 `Skipped_snapshot_maps_to_skipped_and_presents_like_not_executed`。验证：全量 Release 0 错误；该测试 1/1 通过；UI 相关 70/73（3 个既存失败已用“暂存改动后同基线复跑”确认为改动前即失败：`Publication_replacement_during_refresh...`、`Shared_owner_is_not_disposed...`、`Failed_reader_acquisition...`）；Inspection 139/139；Blob 152/152。

**2026-11-26 轮廓点收敛为系统类型（原厂 outlinepoint 同构）**：用户指出“轮廓点应为系统类型、系统统一定义与管理、工具只消费”。原厂生态链取证：工具只输出 chunk（`ContourInfo/ContourNum`、`MatchOutline/MatchOutlineNum`）→ IO 名映射 `CONTOURPOINTS→outlinepoint`（`VmIODecorate.cs:55-57/340-342`）→ 系统显示对象 `ObjectBase.cs:599 new Outlinepoint()` + `Object.cs:714-719/944-948` → 统一适配 `DrawShapeHelper.cs:33-109` 按接口类型分派 → 统一渲染 `ShapeItemsPage.cs:174-196` + `MultiPointShape.cs:374-376` 三色 + `:86-88` 缓冲扩容；`OutLineEnable/BolbOutLineEnable` 仅透传 C++，C# 无读取点，是否出形状由显示项 `IsDisplay` 决定。本方同构：① 新增系统类型 `ResultOutlineSet`（SourceFrame/Points/ResultIndices/Scores，统一校验与 100 万预算）；② `IToolResultOutlineDeclaration`（工具定义只声明 `OutlinePortId`）+ `IToolResultOutlineOutput`（输出只给点集）；③ `ExecutionNodeSnapshot` 按声明统一请求输出；④ `ResultDisplayDescriptor` 删除 `Outline`/`GlobalOutline`/`ResultOutlinePayload`/`RequiredOutputs`，显示合同不再携带通道信息；⑤ `ResultDisplayState.Outline` → `GroupOutline` → `NativeOutlineOverlay.Scores` → `NativeShapeProjection.Outlines` 逐点 0/1/2。四个工具（Blob/ContourMatch/MarkFind/BlobLabels）全部接入，行内 `outline`/`contour` 通道取消。验证：全量 Release 0 错误；Inspection 139/139；Blob 152/152；UI 关键回归 34/34。**未做**：逐点中间态（score=1 黄色）需算法给逐点分数，通道就绪但四工具当前只产出 0/2，不伪造。\n\n**2026-11-25 轮廓点统一通道（B1/B2，Blob + ContourMatch）**：用户指出“Blob 分析也可以输出轮廓点”，核查确认 Blob 早已走全局 `CONTOURPOINTS`（`BlobResult.cs:189-191/263/294`，`CaptureContourInfo` 写 x/y/score/blob-index），而 ContourMatch 的 `output.outline-points` 是扁平 `x/y/match-index/count`、无 `score`、且未声明 `GlobalOutline`——零消费。按原厂 `MultiPointShape` 语义统一：① 契约 `GlobalOutline` 改为 `ResultOutlinePayload(Payload, IndexField="blob-index", ScoreField="score")`（`ResultDisplayDescriptor.cs`）；② ContourMatch 打包改为原厂 `{count, info{x,y,score,match-index}}`（`ContourMatchSchema.cs`、`ContourMatchResult.cs`），声明 `globalOutline`、取消行内 `outline` 避免重复绘制（`ContourMatchResultDisplay.cs`）；③ 显示侧 `ReadGlobalOutline` 读回逐点 score 并按结果序号分组，`NativeOutlineOverlay.Scores` → `NativeShapeProjection.Outlines` 逐点写 0/1/2 标记（替代原 `Passed?0:2`）。Blob 声明同步改为新类型。验证：全量 Release 0 错误；Inspection 测试 139/139（新增 outline 打包断言）；Blob 152/152；UI 关键回归 34/34。**未做**：黄色中间态需要算法给逐点分数，两工具当前都只有整条/整 blob 判定，未伪造 0/1；UI 全量有 42 项既存环境性失败（缺主题资源等），与本批无关。\n\n**2026-11-25 端到端链路对照分析（ROI→执行→结果→viewbox）**：输出 `docs/01-方案设计/2026/11/25/端到端链路对照-ROI与结果显示-20261125.md`。以 10 段链路（S1 数据基座 → S10 渲染）为主线，逐段给出原厂静态证据与本方文件:行号，归纳 24 项差异并映射到用户可见现象。三个结构性根因：① 轮廓点三条不兼容通道（Blob 全局 CONTOURPOINTS `x/y/score/blob-index`；BlobLabels 行内 `contour`；ContourMatch 行内 `outline` `match-index`，其全局 `output.outline-points` 因字段名不符 `GlobalOutline` 契约且未声明 → 零消费）；② 失败策略为"整帧放弃"（顶点>400k → ContourMatch Inspection 整组 `Unavailable`；轮廓/顶点超预算 → 抛错清整场景；另有 3 处静默放弃无日志），是"检测区域看不到"的最高概率根因；③ 结果触发为"发布快照驱动"（调试快照优先/同身份短路/陈旧保持），原厂是数据变化即 `UpdateModuleViewResultShow`。另确认 `NodeRoiEditingService` 建常驻投影但从不置 `ROIVisible`（`SetResidentRoiRows` 只绑 `ROIList`），属无用户可见效果的死绑定，需接线或删除。给出 B1–B6 收敛批次与 4 项未取证项（实机链路缺失、`OutLinePointEnable` 语义、score 取值域、同身份短路是否回归）。本次仅分析，未改代码。

**2026-11-25 运行时图像与轮廓点跳变修复（Blob/ContourMatch 共用）**：用户实机反馈"运行时图像先更新、轮廓点才更新会跳变"。根因：`ResultWorkspacePresenter.Present()` 中图像 `TryPresent` 同步换帧，但轮廓点走 `QueueResultDisplay()`（Dispatcher.Render 异步重建），且 `preserveShapeLayers=true` 把旧点留在图上——渲染出"新图+旧点"一帧，下一帧才换新点。修复：`Present()` 内改同步 `RefreshResultDisplay()`（Abort 旧排队、++_displayRequest），同一 UI 调用栈提交图像与图形；`preserveShapeLayers=false` 让换帧不保留旧图形层；保留 `preserveResultScene`（数据表不清，避免表格闪烁），与原厂 `UpdateModuleViewResultShow` 一次性重建一致。验证：全量 Release 0 错误；UI 显示相关 34/34。**待用户实机确认 Blob/ContourMatch 运行后轮廓点跳变是否消除**。注意：本修复只解决时序跳变，不解决此前调研发现的六项轮廓点语义差异（全局点集未消费、三态颜色、点数预算、调试快照优先等），那些是另一批范围。

**2026-11-25 ROI 常驻会话方案实施完成（4 批全部落地，待方案测试全链路验证）**：按确认方案完成 4 批。批次 1：`IRoiInputAccess` 接缝 + `NodeRoiDocumentAccess`（读节点配置、写经 `BeginEdit→ApplyFields→CommitEdit` 即时生效进撤销）；批次 2：投影 `AttachScope/Retire`、`Detach` 只解绑、`NativeRoiSession.Dispose` 不再清订阅；批次 3：`NativeRoiProjection.CreateResident` 无会话常驻构造 + 四子类构造、`NodeRoiEditingService`（选中节点建常驻 projection 并绑 ROIList，`RetireRoi` 只切可见性、`Retire()` 显式清、`RestoreResidentRoi` 会话退役后恢复），接线 `MainWindowViewModel.AttachNodeRoiEditing/SyncNodeRoiEditing` 与 `ImageResultControl` 挂载/释放、`NotifyResultDisplayChanged` 触发尺寸同步；批次 4：契约测试 `NodeRoiResidencyTests` 3/3。验证：全量 Release 0 错误；UI 关窗恢复 31/31；工具 88/88；常驻契约 3/3。方案接缝已回填（`NativeRoiSession` 需帧→常驻投影无会话+临时挂载会话，绕开该限制）。**方案测试发现并已修复的实施偏差**：`RefreshFormalNodeSelection` 在 CommitEdit 替换 node 实例后提前 return 未同步常驻服务；`NodeRoiEditingService` 原按 node 引用去重会重建投影。已修复：rebase 分支补 `SyncNodeRoiEditing()`，去重改为 `(workflowId,nodeId)+尺寸`（NodeBinding 改为可变 Node 字段）。修复后全量 0 错误、UI 34/34、工具 88/88。重新移交方案测试。

**2026-11-25 ROI 常驻会话方案实施进度（批次 1-3 接缝已落地，批次 3 宿主接线未完成）**：用户确认完整改造后按方案实施。已完成：① `IRoiInputAccess` 接缝（`src/Plugin.Wpf/Adapters/Regions/IRoiInputAccess.cs` 新增，`DeclaredInputFieldsView` 显式实现，`RoiDocumentStore` 改接该接口）——ROI 文档可脱离 WPF 控件由节点配置读写；② `NodeRoiDocumentAccess`（`src/UI/Services/Editing/NodeRoiDocument.cs`）——读 `node.Configuration.Fields`、写经 `BeginEdit→ApplyFields→DocumentEditProposal.Prepare→CommitEdit` 即时生效并进撤销（修正方案中"不经 draft"与本方架构冲突之处，方案已同步）；③ 投影跨会话重绑（`NativeRoiProjection.AttachScope/Retire`、`Detach` 只解绑；`NativeRoiSession.Dispose` 不再清订阅）；④ `RetireRoi` 只切 `ROIVisible=false` 不清 ROIList，`Retire()` 显式清 ROIList。验证：全量 Release 0 错误；UI 关窗恢复 31/31；工具 88/88。**未完成**：`NodeRoiEditingService` 宿主常驻服务（选中节点即建常驻 `NativeRoiSession`+投影并绑 ROIList，需真实图像帧；当前投影构造依赖 `NativeRoiSession(IReadOnlyImage,...)`，服务需接入帧源）、以及对应的生命周期/Fail-Forward 契约测试。当前代码可编译可运行、既有行为无回归，但对象级"常驻"尚未端到端生效，不能宣称方案完成；下一步继续批次 3/4。

**2026-11-25 ROI 节点级常驻会话与原厂写回模型方案（待确认后实施）**：用户选择"完整改造：节点级常驻 ROI 会话 + 即时写参数对象（无草稿）"，要求与原厂对象级一致。按方案设计技能完成调研与原厂静态取证（ROISelecter 常驻 `ModuleDisplayDecorator.cs:512`、关窗只切可见性 `ModuleResultView.xaml.cs:2250-2273`/`ProcedureConfigControl.xaml.cs:830-843`、即时写 `ROISelecter.cs:2481/2483`）；实机链路 agent-desktop CLI 不可用，标注为用户实施后人工验收。方案报告 `docs/01-方案设计/2026/11/25/ROI节点级常驻会话与原厂写回模型-方案-20261125.md`，分 4 批：① 节点级 ROI 文档（脱离参数页控件）② 投影跨会话重绑 ③ 宿主常驻服务（ROIList 常驻、关窗只切可见性）④ 即时写参数+撤销。风险与回退已列。**当前未实施代码改动，等待用户确认方案**。

**2026-11-25 ROI 显示收敛为系统层单一路径（删除工具级 ROI 输出契约）**：用户质疑不同工具节点在 viewbox 中的 ROI 显示逻辑不一致、应由系统层统一。核查结论：真正控制显隐的是系统层编辑会话（`NativeResultViewport` 构造 `ROIVisible=false`、`BeginRoiEditing` 置 true、`RetireRoi` 复位，无工具分支），与原厂 `ModuleDisplayDecorator.ROIList` 常驻 + `SetRoiVisible` 按 `IsOpenParams` 统一切换一致；不一致只来自我此前加的死代码——三工具各自执行的 `IToolResultRoiOutput`/`ResultRoiSnapshot`（ContourMatch 只在 Local、Blob 无条件、BlobLabels 按模式），UI 早已不消费。已删除 `ResultRoiSnapshot.cs` 契约、三工具 ResultRoi 成员/产出方法/字段、测试中的工具级 ROI 断言（改为断言结果几何与 `Materialize` 执行效果）；保留系统层 `RoiEditDeclaration`/`RoiDocumentStore.From`（编辑器在用）。验证：全量 Release 0 错误；ContourMatch+BlobLabels 88/88；Blob 152/152；UI 关窗恢复+图像面板 31/31。

**2026-11-25 交互层 ROI 显隐按原厂收口**：按 `ModuleResultView.xaml.cs:2250-2273`（关窗 `ROIVisible=false`）与 `ProcedureConfigControl.xaml.cs:830-843`（Closed→清引用→IsOpenParams=false→SetRoiVisible）移除我此前加的结果层只读 ROI 呈现通道：删除 `ResultDisplayState.Roi/RoiDocument`、`PresentResultRoi`/`EffectiveRoi`、视口 `PresentResultRoi`/`RetireResultRoi`/`ApplyResultRoi` 及 `ResultRoiLayerTests`。结果视口构造即 `ROIVisible=false`，`BeginRoiEditing` 成功后置 true，`RetireRoi` 清 ROIList 并恢复 `ROIVisible=false`+`ROIHitTestVisible=false`；参数 ROI 数据不销毁，结果图形 `ShapeList` 不受影响。验证：全量 Release 0 错误，UI 关窗恢复+图像面板 31/31，ContourMatch+BlobLabels 89/89，Blob 152/152。数据层 `ResultRoiSnapshot`/`RoiEditDeclaration` 暂时保留（无 UI 消费者）。剩余：结果图形检测区域不显示仍待用户复现诊断日志。

**2026-11-25 启动失败修复（HideStartPage 无窗口）**：根因是 `StartPreferences.HideStartPage=true` 时 `HandleStartupDecisionAsync` 跳过引导页，而主窗口只在引导页选择后 `Show()`，导致进程正常启动、持有单实例锁但没有任何可见窗口，二次启动被单实例转发拒绝（exit=2）。`src/UI/App.xaml.cs` 在跳导引路径增加 `else if (!mainWindow.IsVisible) ShowMainWindow(...)` 显式显示工作区。验证：结束无窗口旧实例后重建 Release 0 错误；新进程 `MainWindowHandle!=0`，枚举到可见窗口「SunEyeVision · 起始页」「太阳眼视觉 - 机器视觉平台」；二次启动 `exit=0`（转发激活成功）。交接单 `docs/collaboration/HANDOFF_结果层ROI与启动失败-20261125.md` 已同步标记该问题为已修复。

**2026-11-25 交接 Codex：结果层检测区域不显示 + 启动 exit=2**：本轮全部改动未提交，交接单见 `docs/collaboration/HANDOFF_结果层ROI与启动失败-20261125.md`。两个未解决项：① 启动失败——进程 exit=2、`startup-trace.txt` 被 `ResetStartupTrace()` 删除后未再写入，失败点锁定在 `App.OnStartup` 的 `ResetStartupTrace()` 与首条 `LogStartupStage` 之间（`ApplicationLifetimeGate.TryRegister()` 返回 null 或抛异常），已确认无残留进程、无应用事件错误；② 结果层检测区域不显示——用户澄清 `ROIVisible` 属交互层参数 ROI，结果图形走 `ShapeList`，原厂关窗只隐藏参数 ROI（`ModuleResultView.xaml.cs:2250-2273`），检测区域显示条件为 `Coverage==Explicit && Shapes!=0 && Inspection.Visible`，已在 `ResultWorkspacePresenter.Display.cs` 加一次性诊断日志待用户复现。结果层 ROI 可编辑方向已被用户否定并停做，仅保留 `RoiEditDeclaration` 声明与 `RoiDocumentStore.From` 基础。

**2026-11-25 结果层 ROI 可编辑第一批：编辑声明契约与公共文档工厂**：按原厂「参数树 ROISelecter 常驻、结果视图与参数页共用同一 ROI 数据」补齐公共声明层：① `Plugin.Contracts` 新增 `RoiEditDeclaration`/`RoiEditGroupDeclaration`/`RoiMaskInheritanceDeclaration`，`IToolDefinition.RoiEdit` 默认返回 null；② Blob、ContourMatch、BlobLabels 分别返回各自声明（文档字段/图像字段/组/容量/掩膜继承/项名，ContourMatch 自有形状继承不挂平台 spec）；③ `RoiDocumentStore.From(declaration, DeclaredInputFieldsView)` 统一构造公共 ROI 文档读写。全量 Release 0 错误。剩余（下一批）：宿主按选中节点建立常驻 `ProductionEditorContext` + `RoiDocumentStore` + `NativeRoiSession` 并绑定结果视口 `BeginRoiEditing`（参数页打开时让位、关窗后恢复），`ROIHitTestVisible` 由会话存在决定，锁定/右键菜单随现有 `RoiEnableCommand` 生效；需要先补「宿主获取工具定义」的解析入口（当前 UI 只通过编辑器工厂拿工具，不暴露 `IToolDefinition`）。在会话接线完成前结果层保持锁定，不开放假编辑。

**2026-11-25 结果层 ROI 增量：草稿即时刷新、BlobLabels 本地 ROI 执行、栅格化上移**：按原厂证据（`ROISelecter.cs:264` ROIList 直连参数对象、`:2481/:2483` 编辑即 `SetValue`）补齐三块：① 结果层本地 ROI 改读当前配置文档——`IToolResultRoiOutput.LocalRoiDocumentFieldId` 声明字段，`CaptureCurrentResultDisplay` 取 `ConstantSetting` 文档，`ResultWorkspacePresenter.EffectiveRoi` 用本地项覆盖、执行快照仅补继承项（`Enabled=false`），本地清空不回退旧快照；② BlobLabels 执行链接通本地 ROI 文档：`BlobLabelsSession.ReadLocalRoi`（Local 模式，含 16/8 容量校验）→ `RoiDocumentRasterizer` 栅格化 inspection/mask 参与搜索域，`BlobLabelsOutput` 实现 `IToolResultRoiOutput`；③ 工具内私有 `BlobLocalRoiRasterizer` 上移为平台 `SunEyeVision.HalAdapter.RoiDocumentRasterizer`（Blob/BlobLabels 共用，删除工具副本）。验证：全量 Release 0 错误；ContourMatch+BlobLabels 87/87（新增本地 ROI 限定搜索域用例）；Blob 152/152；结果层 ROI 4/4。未做（已取证并单列）：结果层 ROI 直接编辑与右键锁定/解锁——原厂 `ImageViewBox.ROIHitTestVisible` 默认 true（`ImageViewBox.xaml.cs:62`）、`RoiEnableExecute` 仅切命中测试（`:2442-2445`）、右键菜单见 `ImageViewBox.xaml:51-56`，需节点级常驻会话（ROI 编辑声明契约 → 宿主常驻 `RoiDocumentStore` → 结果视口绑定 → accept 走配置提交），本轮不开放假编辑；真实窗口开合人工验收仍待执行。

**2026-11-25 结果层 ROI 与交互层 ROI 分层修复（关闭调试窗口后 ROI 消失）**：按原厂链路区分两层——结果层 `ModuleDisplayDecorator.ROIList => AlgorithmItems.ROISelecters.Select(p=>p.ROIList)`（`ModuleDisplayDecorator.cs:512`）经 `ModuleResultView.xaml:142/153` 绑定 `imageView.ROIList`，显隐由 `ROIVisible`（默认 true）控制，与参数窗口生命周期无关；交互层只作用于参数页结果视图（`ParamsConfigWithResultViewControl.xaml.cs:155/238-247`、`ProcedureConfigControl.xaml.cs:257/849-859`）。本方此前只有交互层（`NativeRoiEditHost`/`NativeRoiSession`），结果视口在 `NativeResultViewport.cs:61-65` 关闭 ROI 命中且从未绑定 ROIList，关窗即整层消失。本批新增：① `ResultRoiSnapshot`/`IToolResultRoiOutput` 公共契约（按 ROI 文档形状、ID 唯一、512 项预算）；② `ResultDisplayState.Roi` 取输出快照；③ `NativeResultViewport.PresentResultRoi/RetireResultRoi` 独立结果层通道，交互会话占用时暂存让位、退役后恢复，帧替换退休；④ `NativeRoiProjection.CreateResultRoi` 只读投影（复用原 ROI 模板，`ROIHitTestVisible=false`）；⑤ 结果工作区按当前显示帧尺寸归一化投影；⑥ ContourMatch 与 BlobAnalysis 输出运行时有效 ROI（含继承）。证据：`docs/collaboration/evidence/VM结果层ROI与交互层ROI分层-20261125.json`。验证：全量 Release 0 错误；ContourMatch 26/26；结果层 ROI 4/4（含原 `ROIItemsPage` 装配与帧替换退休）；Blob 152/152；ResultImagePane 30/30。另 `ResultPresentationPresenterTests` 有 3 项既存失败（租约断言，未触碰该模块）。未做：关窗后用“未执行的最新本地 ROI 草稿”刷新结果层（当前用本次执行快照，等价原厂 UpdateROI 后的值）、BlobLabels 本地 ROI 执行链接通、结果层 ROI 锁定/右键菜单交互、真实窗口开合人工验收。GrayMatch/MarkFind 无本地 ROI 参数，不适用。

**2026-11-25 轮廓匹配运行时 ROI/屏蔽域与完整轮廓外接框修复**：创建期和运行期统一对全部 XLD 子轮廓聚合后计算旋转外接框，避免只取首段；运行期搜索结果在判定/发布前再次校验匹配中心必须落在有效搜索域内，防止 ReduceDomain 对轮廓候选的域外返回穿透 ROI/屏蔽区。ROI 执行链覆盖本地绘制、继承按区域、继承按参数；屏蔽区本地多边形直接参与搜索域扣除，继承屏蔽多边形的字段随执行快照物化后参与扣除。新增多段 XLD、绘制 ROI、绘制屏蔽区、继承按区域/按参数回归；ContourMatch 专项 **54/54**，工具 Release 构建 0 错误。正式 Release 视觉复核已观察完整轮廓框；用户人工确认仍待统一执行。屏蔽区图像掩膜/输出掩膜字段仍不计入本批算法闭口，需按原厂输入掩膜证据另行接入。

**2026-11-25 轮廓匹配节点与框架联动目标驱动批次（代码闭口增量）**：工具层 8 项人工验收已通过；ContourMatch 相关测试 **51/51**，ImageSource→ContourMatch 正式执行/结果 publication/rows 回归 **1/1**，P0 调试窗口关闭恢复回归 **2/2**；最终全量 Release 构建 **0 错误/6012 个既有警告**。现行目标驱动计划见 `docs/09-现行文档/轮廓匹配节点与框架联动目标驱动计划-20261125.html`。本增量按原厂单组 ROI 与单一 FIXTURE 端口合同补齐：canonical ROI 优先、旧 `search-source` 回退、矩形/圆环参数物化、按信息/按点/按坐标 Fixture 聚合、当前模式执行快照裁剪，以及 ContourMatch 输出父端口和嵌套成员的 `IToolManualReferenceSources` 声明；正式工作流已实际读取 ImageSource 图像、执行匹配并发布结果。用户 Release/跨节点下游人工验收仍待进行。多模板真实运行、橡皮擦形状取证、D12 盲区端口和 Group/循环语义不纳入本批。

**2026-11-25 轮廓匹配 ROI 语义纠偏**：用户执行截图确认原厂允许全屏匹配。复核 `docs/07-工具逆向/tools/imvscontourmatchmodu/parameters.json:1130`，`InputROI` 下属字段 `IsForce=false`；模板训练 ROI 与运行搜索 ROI 不是同一条数据。已修正 `ContourMatchSession.ResolveSearchRegion`：Inherited 模式无上游 Region 时使用输入图像有效域，显式 Local 空 ROI 仍报错；同步补回归并更新计划/交接说明。当前正式 Release 进程占用 DLL，隔离封包编译 0 错误，需关闭程序后重跑正式 Release 工具回归。

**2026-11-25 正式 Release 全屏匹配恢复**：Agent Desktop 关闭旧 Release 后，正式 Release 重建通过；聚焦 ContourMatch 回归 51/51。针对同一正式方案的实机运行，日志确认 `tool=ContourMatch count=1`、`流程1：Success`，截图确认图像源、轮廓匹配、Blob 分析三节点均为绿色。根因是当前大轮廓模型在 `FindScaledShapeModel NumLevels=0` 路径下返回零匹配；按原厂已取证的 `PyramidScaleRLevel=1` 默认字段让运行期使用持久化特征尺度，并按模型层数收敛。该后端层级映射属于本方 HALCON 实测修正，原厂 backend 算子仍未宣称已完全取证。验证截图：`artifacts/release-fullscreen-agent-desktop-green.png`；用户后续统一人工验收仍保留。

**2026-11-25 轮廓匹配模板窗口 ROI/掩膜/橡皮擦/历史 交接给 Codex**：本轮按「逆向对标」技能重建证据基线（`docs/collaboration/acceptance/轮廓匹配模板窗口-ROI掩膜历史对照.md`，28 条证据 + 24 项对照），并修九块——① 公共形状类 `ShapePrimitive/MultiPoint/MicroPoint/OutlinePoint` 迁入 `src/Plugin.Wpf/Presenters/Display/ShapePrimitives/`，删除三处私有实现；② 模板存训练原图 + 缩略图先缩 98 再画绿点；③ 新建/编辑索引隔离（四处 `TemplateIndex >= entries.Count`）；④ 列表 8 列操作区、序号 0 基、勾选样式、名称焦点切选中；⑤ 匹配中心改 `CrossRoiItem:ICrossROI`（草绿准星）+ 像素坐标 + 生成后写回 Find 姿态，`PreviewPose` 门槛由“点数”改“外接框短边”（`GetShapeModelParams.NumPoints` 实为金字塔层数）；⑥ 锁定禁用底栏输入框 + 禁止点选改中心；⑦ 橡皮擦：`PxSlider` 回 `Slider` 基类、尺寸实时派生、`ToolRoiItem:IToolROI` 屏蔽 ROI 命中与图像平移、笔刷光标、覆盖层延迟初始化 `EnsureOverlays`；⑧ 建模端擦除层 `Difference` 与屏蔽层 `Union2` 分离（原 `MergeMasks` 用 OR 把屏蔽也扣掉），`MaskToRegion` 改 `GenImage1Extern` 修 HALCON `#1404`；⑨ 历史快照按 `RecordHistory:789` 移除模型载荷。验证：全量 Release 0 错误，ContourMatch 41/41。遗留决策三项（删样本后是否重匹配、网格点选中心是否保留、坏模型行是否保留）、待取证一项（`wipe` 菱形填充与 `RemovePoints` 收集 `==0` 矛盾）已如实登记。完整交接见 `docs/collaboration/HANDOFF_轮廓匹配模板窗口-ROI掩膜橡皮擦-20261125.md`。人工验收：部分（见交接单第 6 节）。

**2026-11-22 轮廓匹配模板窗口与多模板交接给 Codex**：本轮在 ContourMatch 上完成三块并已实测——① 修 `Missing required port field:...`（字段声明缺 `DefaultPresence`，新建节点点「生成模板」无反应）；② 多模板载荷 `ContourMatchTemplateSet`（`ModelSet/1`，含名称/勾选/独立训练样本与旧单模板兼容）、模板列表多行（命名/上下移/删除/勾选/真实像素预览）、执行链按「全部搜索模式」筛模板并做跨模型 NMS、补 6 个输出端口；③ 共享层补 ROI/形状样式字典，修「ROI 能创建但画布不显示/绘制即空引用」。验证：全量 Release 0 错误（5995 警告），ContourMatch 专项 38/38，产物 `2.0.0.8_alpha`。未完成并已如实登记：擦除掩膜只有数据生效、画布无视觉反馈（`TemplateConfigData.WipeAt` 不通知不重绘）；多模板未实机验证；`ContourMatchTemplatePanel` 勾选框列号越界疑点；`ROITempConverter` 临时诊断分支待删；两处注释与多模板实现不一致。完整交接见 `docs/collaboration/HANDOFF_轮廓匹配模板窗口与多模板-20261122.md`。人工验收：无。

**2026-11-20 Blob 标签分析算法与单项目复核**：BlobLabels 已从 Runtime+Wpf 双项目迁移为 `tools/SunEyeVision.BlobLabels/SunEyeVision.Tool.BlobLabels.csproj`，Runtime/Editor 组件注册、解决方案、产品清单和生产探针已统一到单项目。HALCON 算法链执行静态复核，现有 30 项 BlobLabels 测试通过，覆盖阈值区域、连通域、筛选排序、FindCount、判定、结果几何、参数往返和资源释放。原厂 `IMVSBlobFindLabelsModu` 的 Process/ProcessAlg/LimitJudge/ProcessOutput 宿主边界已由 REA 静态确认，外部算法 DLL 已定位并取证，但没有动态黄金样例，因此算法数值等价、阈值合并/反选顺序、连通性、特征定义、排序稳定性、ClassInfo/OverlapRatio/MaxOutPixelNum 和结果资源释放时序继续标记为未确认。完整 Release 构建封存通过，载荷哈希 `423C0BACCBEE835254D9A37AFE1A41D2F990EB9FD2267A66FBD4A5576958D535`；Agent Desktop 启动 Release 进入“太阳眼视觉 - 机器视觉平台”并强制关闭确认进程退出。证据：`docs/evidence/bloblabels-single-project-review-20261120.md`、`docs/evidence/tool-batch-manifest-20261120.json`。**2026-11-20 启动失败与启动卡死修复**：两个独立问题。① 构建后启动失败：`release-payload.json` 只在 UI 工程构建时封存，单独构建工具/插件或探针重建依赖后载荷哈希与磁盘程序不一致，启动被载荷校验拒绝。现在 `installer/Release.Payload.targets` 在任一产品工程（写 Release 根且本次确实编译过）构建后自动封存；解决方案构建仍只由 UI 工程封存一次；并发构建用 `Global\SunEyeVision.ReleaseSeal` 互斥锁串行，并在 `installer/Seal-ReleasePayloadDebounced.ps1` 内按清单新鲜度合并重复请求，UI 最终强制封存。验证：单工具构建封存 1 次、UI 工程构建 5 次+27 次跳过、解决方案构建 1 次，均 0 错误；构建后直接启动 Release 正常。② 启动窗口卡死：UI 线程被同步阶段堵住时，原看门狗只 `Dispatcher.InvokeAsync`，同样排队无法执行，表现为无提示、不超时、关闭按钮无效。现在看门狗在 30 秒后用 `DispatcherPriority.Send` 探测 UI 线程，3 秒无响应即由独立 STA 线程显示最后阶段并强制退出；启动轨迹无条件写入 `%LOCALAPPDATA%\SunEyeVision\Logs\startup-trace.txt`。插件加载异常改为明确提示重新封存/使用启动器。验证：Release 启动 1.3s 进入起始页，轨迹文件正常；FrameMean+ColorExtract 测试 36/36；ControlNamingProbe 退出码 0。

**2026-11-20 FrameMean/ColorExtract 专属控件上移共享层**：原厂 `CommandSelecter_Frame` 与 `ColorExtractList`+`UserScrollView` 不再由工具手写。新增共享 `NativeCommandSelector`（两命令 + 已统计数量 + 清空，使用 CmdTypeRadioButtonStyle/CmdTypeRadbtnDeleteStyle 与 73/16/32 网格）和 `NativeColorRangeList`（卡片列表、颜色空间、三通道直方图/滑条、颜色反转，使用 FourColorBorder/SliderArrange/BooleanControl/LeftRightControl），工具只保留命令值、九字段区间序列化和提交接缝。共享直方图 `HikHistogramSingle` 更名 `HistogramSingle`，新控件不含原厂产品名或品牌名。Agent Desktop 复核：`framemean/run-shared-final.png`、`framemean/basic-shared-final.png`、`framemean/result-shared-final.png`、`colorextract/run-shared-final.png`、`colorextract/basic-shared-final.png`、`colorextract/result-shared-final2.png` 与 VM 原厂运行页对照；ColorExtract 结果页标题与「颜色面积判断」已按原厂修正。ColorExtract 的「颜色区域选择」（RoiSelectControl）仍缺，已登记。验证：全量 Release 构建 0 错误；FrameMean+ColorExtract 测试 36/36；ControlNamingProbe 退出码 0；封存 `F705EAAF52671A3AA4BB8567FB69B9C82CB35F810ADC945785CD7FDFACC37F61`。未做：ColorExtract RoiSelectControl、基本页 ROI 组、TextDisplayGroup、滑条保存重开人工复核。

**2026-11-20 标准基本参数页与亮度测量收口**：新增 `NativeStandardBasicPage`（`src/Plugin.Wpf/Presenters/Parameters/`），把「输入行 → ROI 区域 → 位置修正开关 → Assist 组」的抑制行、ROI 编辑宿主、位置修正联动和释放固化为一个共享入口；工具只提供 `NativeStandardBasicPageSpec`。亮度测量已接入：输入行标签改为「输入源」，ROI 区域显示输出掩膜/ROI区域类型/ROI创建/形状/位置修正，屏蔽区按原厂基本页隐藏，位置修正恢复为开关且不再出现清除 ×；结果显示页顺序改为「结果判断 → 图像显示 → 文本显示」，图像显示为「检测区域、文本」，文本默认内容改为原厂模板。测试同步更新：`IntensityMeasure` 27/27 通过；全量构建 0 错误；封存 `CCDB5878EE08CFF16C493EDFB9F733A6DB566D6D64EBBAB62093732E65BBC24B`。标准页说明见 `docs/evidence/tool-standard-basic-page-20261120.html`，技能新增 `references/standard-basic-page.md`。PixelCount 已改用同一入口，36/36 测试通过。亮度测量结果显示已对齐原厂五行图像显示（检测区域、基准点、运行点、文本、扇环检测区域）。未确认：基准点/运行点/扇环的运行时叠加几何尚未由会话输出、文本占位符运行期解析、算法等价。

**2026-11-20 代码层算法逻辑对齐**：新增 `docs/evidence/algorithm-logic-alignment-20261120.html`，逐工具记录算法链与原厂参数/结果语义的对应。IntensityMeasure、PixelCount、FrameMean、ColorExtract 的输入、区域/掩膜、阈值/统计、颜色空间、面积筛选和输出顺序按声明实现；代码层不判数值精度。仍未闭合：IntensityMeasure 的位置修正变换未消费、直方图对比度公式未取到原厂源码、扇环/基准点/运行点叠加几何未输出。构建 0 错误；PixelCount+IntensityMeasure 63/63，FrameMean+ColorExtract 36/36，探针退出码 0。工程验证阶段再比对结果与精度。

## 工具同构复核规则（2026-11-19）

1. 原厂证据只确认工具职责、参数、页签、分组、端口、结果、资源和生命周期。
2. 原厂与本方唯一允许的实现差异是底层算法库。原厂使用海康自研算法，本方可使用 HALCON 或 OpenCvSharp 完成同等算法应用。
3. HALCON 和 OpenCvSharp 的类型转换、所有权、初始化和资源释放由独立适配层负责；工具的 `Algorithms/` 实现可以在适配层交付的对象上直接调用已选算法库的其他算子，不把第三方生命周期管理塞进工具。
4. 工具层只负责工具入口、参数、输入输出、算法调用接缝、结果声明和工具资源。
5. 公共参数页、页签、字段控件、ROI、结果树、底栏命令和窗口生命周期由统一框架负责。
6. 底层算法库可以替换，工具 UI、参数语义、端口、结果结构和生命周期必须保持原厂对应。
7. 先完成 Blob 分析的工具结构、UI 组装和功能实现复核，再处理其他工具。
8. 没有原厂证据的行为标记为未确认，不自行设计替代。

当前命名口径：`Algorithms/` 是工具算法实现层，`BlobAlgorithm` 是 Blob 算法入口。宿主接口保留 `ExecuteAsync` 作为统一调用合同，不能据此把算法目录描述成独立的“执行层”。`HalconBlobAlgorithmContext` 仅保存一次算法调用期间的 HALCON 临时上下文和恢复责任。

**2026-11-19 Blob 工具瘦身：平台接管 ROI 宿主与显示装配**：按「工具只留算法和结果」的目标推进四批。① 参数解析切到 `DeclaredParameterSchema`，工具只保留三处专有校验（工作流图像输入、输入编辑器集合、设置字段全覆盖），净减约 110 行；② 结果页显示装配上移，新增 `IDisplayDeclaration` 与 `DisplayOptionsFactory`，工具只留文本表达式解析；③ ROI 文档四层结构迁到 `Plugin.Contracts.RoiDocumentValue` 并中性命名 `roi.point/shape/item/group/document`，`BlobLocalRoi` 退化为 48 行薄壳，新增 8 条契约测试；④ **ROI 编辑宿主整体上移**：`BlobLocalRoiOwner` 519 行（编辑器、会话、帧租约、选中同步、待提交原文、延迟激活、预览层）迁到 `src/Plugin.Wpf/Presenters/Regions/NativeRoiEditHost.cs`，工具侧只实现 5 个接口成员（`ModeFieldId`、`LocalModeValue`、`IsPreviewSource`、`PreviewInputIds`、`MaterializePreview`）。工具侧从 4923 行降到 4423 行，`BlobRoi.cs` 从 1084 降到 567。验证：Blob 测试 152 项全通过；全量 Release 构建 0 错误；Release 程序启动正常（标题「SunEyeVision · 起始页」）。未做：`BlobRunUi`（30 行，阈值活性规则→平台条件的薄适配）、`BlobSupportedWindowState`（143 行，图像模式约束）、`BlobUiComposition`（247 行，含总装骨架与 Blob 业务）经评估属工具业务规则，不上移。

**2026-11-19 Blob 十三层差异表闭合**：Blob 同构按十三层逐项复核，`inferred` 与 `unconfirmed` 清零。本轮完成三批：① 证据缓存归档到 `docs/evidence/original-release-units/BlobAnalysis/`（含原厂图标三件套），发布单元、基本页、组装映射三道门禁改读归档路径，旧 `tools/SunEyeVision.BlobAnalysis` 工程删除；② 参数声明按原厂文件边界拆为 `BlobAlgorithm.xml`（104 项 Name+DefaultValue）与 `BlobAlgorithmTab.xml`（3 页签/5 分组/104 参数），解析器加载时按参数名合并回原结构，104 项属性逐项等价；③ 节点画布与持久化由 `inferred` 升 `derived`，节点形状经原厂模块目录实采取证确认两侧均无工具级形状声明。取证纠正：《完整同构复核清单与计划》所述 `IMVSBlobFindModuCs.xml` 实为 C# XML 文档注释，不是参数映射配置，本方无需新增 Cs 映射文件。验证：Blob 测试 131 项全通过；四道静态门禁全通过；全量 Release 构建 0 错误；Release 程序启动正常。未做：人工视觉验收 B1-B10。

**2026-11-19 P0 基线冻结与 P1 差异矩阵补齐**：`main` 上 368 项在途改动按用途归并为 8 条中文提交（锁文件、框架合同、工具迁移、工程清单、测试、验证脚本、忽略规则、文档证据），工作区已干净。`docs/collaboration/acceptance/baseline.json` 记录基线 `da7ac8b78`、版本 2.0.0 alpha、Release 路径，全量 Release 构建 `dotnet build SunEyeVision.slnx -c Release --no-restore` 退出码 0。`docs/evidence/architecture-conformance-matrix-20261119.json` 升级到 revision 2：修正 Blob 发布单元指向已删除 Wpf 工程的过期路径，补充十个工具行（模块名、原厂参数数、我方字段数、自研入口、覆盖项、证据状态与缺口）。关键结论：十个工具**全部仍是 Runtime+Wpf 双工程**，且**全部没有原厂式独立参数/页签/显示声明文件**；If 因原厂模块名仅来自生成脚本、原厂 0 项参数与我方 16 项字段差异无证据解释，标为 `unconfirmed`；ColorExtract 因直方图依赖链未闭合标为 `inferred`。未做：Blob 人工验收 B1-B10 仍全部待确认，ImageSource 单项目迁移未完成。

**2026-11-19 算法命名修正后的复核**：`HalconBlobExecutionScope` 已更名为 `HalconBlobAlgorithmContext`，只表示一次 Blob 算法调用期间的 HALCON 临时上下文。Blob Release 全量构建通过，0 错误、3328 个既有警告。Agent Desktop 重新采集有效连线方案后，Blob 调试窗业务名称闭合，证据见 `docs/evidence/blob-structure-ui-function-review-20261119.md`。算法成功/失败结果和原厂动态回写仍未确认。

**2026-11-19 Blob/ImageSource 静态门禁重跑**：发布单元、Blob 基本页、Blob 组装映射和 ImageSource 字段映射四道门均通过。Blob 映射 `unmappedVmGroupLinks=[]`；ImageSource 25 项页签/字段顺序完全匹配。ImageSource 原厂 XML 保留件存在 `SelecetedTips` 拼写错误，门禁只在内存解析视图修复并记录，不改原始证据。

**2026-11-19 双项目改单项目启动**：盘点确认当前发布合同按“一程序集一个 Runtime/Editor 角色”校验，直接删除 Wpf 项目会使组件封存、载荷清单和编辑器注册失败。已建立 `docs/evidence/single-project-tool-migration-20261119.md`，迁移顺序固定为先改发布合同、再合并 Blob Wpf 源码、再验证单程序集双角色加载，最后删除 Wpf 项目文件。当前尚未删除项目，避免制造无证据的兼容回退。

**2026-11-19 Blob 单项目迁移完成首个门**：发布合同已允许共享程序集的 Runtime/Editor 双声明。Blob WPF 源码已复制到 `tools/SunEyeVision.Tool.BlobAnalysis/Editor/`，Blob 单项目 Release 编译通过。正式载荷显示 `SunEyeVision.Tool.BlobAnalysis.Runtime.dll` 同时包含 Blob Runtime 与 Blob Editor 声明，旧 Blob WPF DLL 未进入载荷，旧 `tools/SunEyeVision.Tool.BlobAnalysis.Wpf/` 项目目录已删除。ImageSource WPF 项目仍待迁移，当前不能宣称全部工具改单项目完成。

**2026-11-19 Blob 单项目启动验证**：共享程序集加载器改为先校验同路径的完整 Runtime/Editor PE 声明，再按角色过滤返回；Runtime 准入允许已声明 Editor 的桌面共享组件，保持纯 Runtime 依赖检查。修复后 Release 经 Agent Desktop 进入 `SunEyeVision · 起始页`。一次优雅关闭超过工具截止时间，强制关闭确认进程退出；`Invoke-SingleToolAudit.ps1` 已加入超时强制退出兜底，避免自动审核卡死。

**2026-11-19 启动卡页根因闭合**：首个启动失败为 Runtime-only 过滤仍按单角色计数，已修复。第二个启动失败为共享程序集被旧“中性 Runtime 不得依赖 WPF”门禁拒绝，已按程序集 Editor 声明放行桌面共享组件。当前 Release Agent Desktop 快照已确认 `SunEyeVision · 起始页` 正常显示，进程可响应；关闭超时由脚本强制退出兜底。最终 Blob 调试窗本轮指针双击回执为 `delivered_unverified`，因此仍沿用此前有效连线方案的双侧 UI 快照作为窗口证据，不把本轮未确认点击冒称新窗口通过。

**2026-11-19 单工具闭口门禁确认**：用户明确要求每个工具必须完成原厂/自研双侧静态对照、方案目标结构核对、Release 构建、Agent Desktop 运行验证和人工确认后，才能进入下一个工具。当前只允许继续收口 Blob，ImageSource 单项目迁移已撤回并暂停。Blob 现处于人工确认门，未获得人工确认前不得宣称 Blob 闭口或开始 ImageSource。

**2026-11-19 Blob 批次一清理**：现行工程和验证项目中的旧 Blob WPF 工程路径已清理，Blob 单项目 Release 编译 0 错误。Blob 发布单元、第三方边界、基本页和组装映射静态门禁重新通过。基本页门禁曾因 Windows PowerShell UTF-8 中文正则误报，已改为结构属性匹配并恢复通过。ImageSource 未改动，仍处于暂停状态。

**2026-11-19 启动页卡住复核**：最后一次 Blob 定向编译改写了 Release 程序集字节，未重新封存时会触发载荷校验错误。随后发现 ImageSource 发布清单的 Runtime/Editor 两行在撤回试探改动时被对调，已恢复原始配对。当前载荷重新封存成功，Agent Desktop 已确认 Release 进入 `SunEyeVision · 起始页`，无启动失败窗口，进程已强制退出并确认结束。该问题已记录为发布封存流程问题，不计入 Blob 算法差异。

**2026-11-19 Blob 人工确认清单**：新增 `docs/evidence/blob-manual-acceptance-20261119.md`，固定 B1-B10 的窗口、页签、输入来源、ROI、运行参数、结果显示、底栏、执行、关闭和外观确认项。自动证据已填入，人工状态全部保持“待确认”。确认前不进入 ImageSource。
**2026-11-18 框架先行暂停轮廓匹配局部优化**：复核原厂 `IMVSContourMatchModuControl` 与当前自研工具链后确认，当前差异不只在字段和样式，而在窗口根、输入行装配、参数页层级、FeatureMatch 公共面板和模板配置窗口职责边界。轮廓匹配局部 UI 优化暂停，现有工作区改动保留但不计作完成。先完成项目结构、公共窗口根、平面参数页、输入/ROI 组装、FeatureMatch 模板面板和生命周期合同的框架审计与重构设计。详细审计见 `docs/collaboration/acceptance/轮廓匹配前置-项目结构与UI装配架构审计-20261118.md`。

**2026-11-18 ImageLoad + BlobAnalysis 试点执行**：已完成 VisionMaster 4.4.0 Build20250516 原厂窗口取证和 ImageLoad/BlobAnalysis 自研入口差异清单，见 `docs/evidence/image-source-blob-complete-ui-difference-20261118.md`。原厂 Agent Desktop 快照确认 ImageLoad 为 420×500 单页并含基本/触发/订阅图片文件夹三组，Blob 为 420×500 三页并含基本参数、运行参数、结果显示页，Blob 基本页含图像输入与 ROI 区域组。当前自研保持声明驱动页根、共享模板和统一生命周期接缝，未新增无证据的自研占位控件。

- Release 单进程顺序构建已重新部署 ImageSource 与 Blob 程序集。构建期间保留既有 `NU1902 log4net 2.0.17`、nullable、XML 文档警告。此前并行构建的资产缓存 I/O 冲突已通过停止残留 MSBuild 进程规避。
- ImageLoad/Blob 专项 UI 会话筛选仍暴露 ROI 页面字段读取为空、ROI 组装失败后的 Ready/输入页状态不稳定、引用行和结果树生产链缺口。宽会话筛选同时包含结果工作区、持久化和运行会话既有回归，均未记作本轮 UI 通过。
- Agent Desktop 已启动 Release `blob-min` 并进入主界面，画布可见 Blob 节点。当前两个节点均暴露为无名重复 UIA row，无法安全命中指定节点，ImageLoad/Blob 自研窗口快照尚未完成。该问题记录为自动化定位缺口，后续使用稳定节点标识或固定脚本复测。
- 本轮状态为“差异清单完成，代码已按现有声明链构建，专项测试未通过，Agent Desktop 窗口级对照待补”。不得标记为 ImageLoad + Blob 完成。
- 已修复 `BlobUiComposition.BuildPage` 首次 `Bind` 阶段异常未隔离的问题。专项回归由此前 2/5 通过提升为 2/5 通过且异常页隔离用例恢复，仍有 ROI 字段读取为空和 Ready 状态超时等 3 项失败。Release 程序已重新启动到 `blob-min` 主界面，已保存 `docs/evidence/self-blob-min-main-20261118.png`。构建/测试再次运行时因程序保持打开锁定 Release 程序集，需关闭程序后再运行。
- 最新 Agent Desktop 已重新采集原厂 ImageLoad 与 Blob。原厂 ImageLoad 当前快照仍为 `0 图像源` 三组结构，原厂 Blob 当前快照为 `2 Blob分析` 三页结构和运行页四个底栏命令，截图见 `docs/evidence/vm-blob-dialog-current-20261118.png`。自研侧当前只保存了 `blob-min` 主界面截图，节点重复 UIA row 阻塞调试窗口自动定位。

**2026-11-18 全量工具迁移矩阵与框架审计**：从 `product/ToolComponents.props` 核对出当前产品登记 **18 个工具**，其中 10 个已有真实 UI 对照证据，8 个仍为 `EvidenceBlocked`。矩阵见 `docs/evidence/tool-migration-matrix-20261118.json`。公共 UI 装配差异已结构化记录，下一闸门为平面输入组装、公共 FeatureMatch 面板和生命周期适配器设计，见 `docs/evidence/framework-ui-assembly-audit-20261118.json`。

**2026-11-18 原厂公共边界与平面输入设计审计完成**：原厂 `FeatureMatchCommonControl` 负责共享模型列表和模型操作，`IMVSHPFeatureMatchModuControl` 负责特征匹配参数根/对话框壳，ContourMatch 与 GrayMatch 各自专门化，MarkFind 保持独立面板，不强行泛化。当前自研输入链为 `ParamListView → NativeParameterRow → DeclaredInputFieldsView → ParamListView`，平面输入设计建议以 `NativeInputComposition` 接口输出正式输入行，统一页拓扑、状态、捕获、代次和释放。证据与设计见 `docs/evidence/original-ui-architecture-audit-20261118.json`、`docs/evidence/framework-flat-input-design-20261118.md`。

**2026-11-18 ColorExtract 原件依赖闭包**：根据 VM 4.4.0 反编译证据启用 HikHistogramSingle 与 SquareArea 的 ColorExtract 最小消费者链。三通道参数行现在按原厂 108 宽直方图 + 两条 SliderArrange 组装，无图像引用时保持原厂空 PointCollection，不生成假数据；SquareArea 使用原厂资源键和网格资源，HikPolygon/HikPath 点同步分支继续标记未确认。定向构建、完整 Release 构建均 0 错误，ColorExtract 测试 20/20 通过。证据见 docs/evidence/color-extract-histogram-dependency-review-20261118.json。已用 Agent Desktop 对改动后的 Release ColorExtract 参数窗口复核：三通道 HikHistogramSingle 框均渲染，关闭窗口后主窗口仍响应并完成释放记录；截图与快照见 Release/_validation/AgentDesktopToolReview/post-color-histogram/。待补运行参数/结果显示页和原厂 GetHistogram1/2/3 动态图像回调。

**2026-11-18 十工具真实 UI 对照批次**：已按 Agent Desktop 采集原厂 VisionMaster test 与当前 Release 两侧窗口证据，覆盖 BlobLabels、ContourMatch、GrayMatch、MarkFind、ColorExtract、DivideImage、FrameMean、If、IntensityMeasure、PixelCount。每项记录窗口尺寸、Tab 顺序、分组、底栏命令和入口阻塞，汇总见 `docs/evidence/ten-tools-real-ui-comparison-20261118.json`。ContourMatch 四个 Tab 已在最新 Release 快照中按原厂顺序呈现，特征模板创建窗口仍待接入；MarkFind 资源改动专用构建通过并已补采 post-release 窗口快照。BlobLabels 的同批次复采被保存方案对话框造成的 AMBIGUOUS_TARGET 阻塞，历史双侧窗口证据仍保留。

**2026-11-18 十工具单工具功能审核补充（多节点联调延期）**：按用户最新边界，本阶段只验单工具功能链；输出树、图像叠加、运行界面和帮助内容涉及多节点协作的部分暂不作为本阶段收口条件。十个工具独立过滤测试全部退出码 0，累计 256 项通过；最终 Release 全量构建 0 错误、3269 个既有警告，封存哈希 `B6411C46AF402665D9C4ABAE0395F077177683D302C0CE5ECEEDFD49270096FB`。固定 Agent Desktop 脚本已重新打开最终 Release 的 `11111 / 颜色抽取1` 并验证关闭释放。 `Invoke-SingleToolAudit.ps1` 新增可选 `-ProbeExecute`，已对 FrameMean、DivideImage、IntensityMeasure、BlobLabels、PixelCount、ColorExtract、ContourMatch、GrayMatch、MarkFind 和 If 验证，自动保存执行结果树并关闭释放。 十工具覆盖矩阵已生成：`docs/evidence/ten-tools-functional-coverage-20261118.json`。 `HikHistogramSingle` 依赖闭包清单：`docs/evidence/color-extract-histogram-dependency-review-20261118.json`。 要求级审计报告：`docs/evidence/ten-tools-requirement-audit-20261118.json`。ColorExtract 已按原厂 RangeInfo 修正 HSV/HSI 色相环回预览；新增颜色区间、启用复选框状态切换和悬停删除已观察；删除第二项后首项保留，点击确定并正常退出。待补：ColorExtract HikHistogramSingle（含 SquareArea、HikPolygon/HikPath 和 ROI 资源）依赖闭包与滑条、FrameMean 原厂相机回调、If 动态分支、DivideImage 内部输入保存重开、IntensityMeasure 单工具结果入口；多节点输出消费、图像传递、ROI/模型继承、分支联调和完整工作流回归统一后置。
**2026-11-17 三线第二批集成（12 工具共存，未人工验收）**：A3 划片拆分（`DivideImage`）、B3 亮度测量（`IntensityMeasure`）、C3 轮廓匹配（`ContourMatch`）与灰度匹配（`GrayMatch`）四条分支全部并入 main，合并冲突仅 `SunEyeVision.slnx` 与 `product/ToolComponents.props`，按并集解决（组件登记 24 条 = 12 工具 × Runtime/Editor）。

- **参数页契约缺陷（本轮教训）**：依次修掉四处——Blob 标签分析（图形分组缺 `DialogGroup`/`DialogTitle`、x/y 未注册文本坐标）、图形定位（`InputSection` 回落到不存在的「基本参数」组）、像素统计（无参数页、输入区未落位、两处 `DecimalPlaces: null`）。根因统一为**呈现层五项隐性契约未对齐**（ReadyTask / InputSection / DialogGroup+Title+Primary / GraphicDisplays 完整消费 / TextDisplays 注册坐标）。
- **欢迎页**：logo 由占位方框改为复用正式品牌图形 `SunEyeVision.BrandDrawing`；分类卡片图标改动已回退；`MinWidth/MinHeight` 提到 1000×616，避免边缘拖动缩放裁掉内容。
- **工具箱映射**：`IMVSContourMatchModu→ContourMatch`、`IMVSGrayMatchModuVA→GrayMatch`、`IMVSDivideImageModu→DivideImage`、`IMVSIntensityMeasureModu→IntensityMeasure`、`IMVSPixelCountModu→PixelCount`、`IMVSMarkFindModu→MarkFind` 等全部 `MappingVerified: true`。
- **已验**：全量 Release 构建 0 错误；测试 60（图像处理）+86（逻辑数据）+109（查找检测）=**255 项全通过**；启动后工具箱七类正常展开；10:42 之后的启动日志中**无**「参数页组装失败 / 不限固定小数位 / input content section」记录（三类异常最后出现时间为修复前的 10:20–10:24）。
- **未验（不得记作通过）**：10 项验收检查表逐项人工执行（工具拖入、参数页分组联动、结果页叠加、连续执行、保存重开、异常路径、生命周期计数、分支 Skipped）、UI 与 VM 原件外观对照。
- **遗留**：引擎未校验「分支源出边数 > 声明控制输出数」；画布不为分支源渲染多出口；二值化内核 602 原生算法取证已产出（`证据补充-核心内核602-20261117.md`）但尚未据此开工工具。
**2026-11-17 三线并行首轮集成（帧均值 / 条件分支If / Blob标签分析，未人工验收）**：三条开发线按"开发一致性分类"并行，各自独立 worktree（`D:\MyWork\line-tools-image|logic|inspect`）与分支（`feature/tools-image-processing|logic-data|inspection`），基线 `945de540f`→`4dcb3cd72`。

- **产出**：A 线帧均值工具 `2119916d7`（+合并 `b5cbe7720`）、B 线条件分支 If `a8c23fb50`（合并 `64e858bc7`）、C 线 Blob 标签分析 `a9f189720`（合并 `289620bed`）；合并到 main 时仅 `SunEyeVision.slnx` 与 `product/ToolComponents.props` 冲突，按并集解决。
- **gitignore 根因二次修复 `4dcb3cd72`**：`runtime/` 规则再次吞掉新工具 `Runtime/` 源码（A 线首次提交就丢了 8 个文件）。已改为通配白名单 `!/tools/*/Runtime/`、`!/tools/*/Runtime/*.cs|*.csproj|packages.lock.json`，覆盖后续所有新工具，不再逐个工具手加。
- **工具箱映射补正**：`IMVSFrameMeanModu`→`FrameMean`、`IMVSBlobFindLabelsModu`→`BlobLabels`（原 `ToolId: null`）、`IfBranchModule`→`If`（原误映射 `Condition`），三处均置 `MappingVerified: true`。
- **已验**：三条线各自与 main 全量 Release 构建 0 错误；新测试项目 16+23+30=69 项全通过；六个工具体 DLL 已部署到 `Release\SunEyeVision_v1.0.0\SunEyeVision\`；`release-payload.json` 含三工具条目；程序启动正常、窗口响应。
- **未验（不得记作通过）**：10 项验收检查表逐项（工具箱可见性与名称图标、拖入画布、参数页分组显隐联动、结果页表格与叠加、单次执行、连续执行、保存重开、异常路径、生命周期计数、分支 Skipped 行为）、UI 与 VM 原件外观对照、人工验收。
- **上报未处理**：①执行引擎不校验"分支源出边数 > 已声明控制输出数"，多出的出边永不选中（应补明确诊断）；②画布不为分支源渲染多个出口，用户只能靠连线顺序区分第 0/1 支；③`IMVSFrameMeanModu` 原件名"帧平均"与工具自查显示名"帧均值"不一致，需定口径。
- **队伍管理教训**：首轮队员结束前未提交、未汇报，代码停在未提交状态；本轮由主线代提交。后续任务书必须写死"未提交即未完成"，主线按工作树 `git log/status` 验收而不是看会话标记。

**2026-11-17 用户强制门槛：工具开发必须先取证再对照开发**：所有工具（含批量并行各线）开发前必须先完成原厂逆向取证，再对照开发，顺序固定为"原厂取证 → 完整链路分析 → 差异确认 → 实施设计 → 改代码 → 按原厂链路验收"；取证未完成不得编码，证据不足时停在设计阶段等补证，禁止先实现后对照。已写入 A 线任务卡并下发 A 线队员（`line-a-image`）；B/C 线任务卡起草时同规则。

**2026-11-17 codebuddy 分支合并主线（集成批完成，未推送）**：`feature/param-window-datatree-codebuddy`（`cd54056e0`，相对 main 领先 169 提交，1168 文件）以 `--no-ff` 合入 main，合并提交 `5fd78bfc2`（双父 `33bae25a5` + `cd54056e0`）；合并前先把本工作区未入库的 11-09 基线同步记录提交为 `33bae25a5`。唯一冲突文件为任务账本，按分支版为主体、回插 11-09 记录解决。

- **合并暴露的漏提交文件**：分支尖端全量构建报 `ImageSourceRunState` 未定义——该类型在仓库全历史中从未存在，根因是保存点提交 `a785163d9`（固定交接单未提交工作）漏加了定义文件。已从分支工作现场 `E:\SunEyeVision_V2`（检出 `cd54056e0` 的 worktree）的未跟踪文件中找回三个文件：`ImageSourceRunState.cs`、`ImageSourceProcessingException.cs`、`ImageSourceStitchState.cs`，提交为 `16faadfee`。
- **gitignore 根因修复**：`.gitignore` 的 `runtime/` 规则（第 189 行）过宽，任何 `Runtime/` 目录新文件被静默忽略；DeviceDriver/HalAdapter/BlobAnalysis 已有白名单，唯 `tools/SunEyeVision.ImageSource/Runtime/` 缺失（保存点漏加的直接原因）。已按既有格式补白名单，`git check-ignore` 验证三文件不再被忽略。
- **集成验证**：全量 Release 构建（`SunEyeVision.slnx`，61 工程，`--no-incremental -m:1`）0 错误 6059 警告；启动 `Release\SunEyeVision_v1.0.0\SunEyeVision\SunEyeVision.UI.exe` 验证通过（PID 2732，"SunEyeVision · 起始页"，进程响应正常）。本机签封配置 `installer\Release.Local.props`（gitignore，指便携 pwsh7）从 E 盘补齐。
- **未合入与未推送**：E 盘 worktree 的进行中改动（`SunEyeVision.slnx` 目录整理、两份执行链设计 HTML、`tasks/plan.md`/`todo.md`）属分支线在途工作，不在本次合并范围；main 领先 `origin/main` 172 提交，未 push。主目录 `src/Plugin.SDK/` 未跟踪目录来历未查清，保持未入库。
- **待人工验收**：合并后程序的工具加载、参数窗数据树、图像源拼接链（`ImageSourceStitchState` 拼接语义按分支实现，未做 VM 对照验收）。

**2026-11-17 框架地基与工具基线（架构最优批次）**：按“原厂设计为首要标准、除非不可达”的口径，先补地基再谈批量做工具。本批完成并提交 6 项：

1. **契约控制输出与兼容窗口**（`726c86efb`）：`ToolSchema.ControlOutputs` 声明分支能力（仅声明非空时进入 schema 指纹，故既有方案指纹不变）；`FoundationContract.IsCompatible` 统一兼容窗口（major 精确、minor 落在 `[OldestCompatibleMinor, Minor]`），程序集绑定与组件目录共用同一判据。
2. **控制流按原厂机制落地**（`cb88b6617` 为最终形态）：连线保持“节点对”语义（不以端口区分，与原厂执行边合同一致），分支选择在工具内部——工具在 `Describe()` 按顺序声明 `controlOutputs`，执行后用 `ToolOutcome.SelectedBranches` 返回选中序号（**不接触节点身份**），宿主把序号映射到该节点出边；未命中目标标 `Skipped`（非失败、不参与合格判定），越界序号判失败而非静默跳过。此前的 `control.<id>` 端口方案经取证判定为自研发明，已完整移除（含 `ControlPortPrefix`/`FindControlOutput`/`IsControlEdge`）。
3. **引擎 Skipped 语义**（`15bb6f937`、`d19082594`）：跳过链传递、上游失败仍为 `NotExecuted`、分支源未终结不判定、聚合排除 Skipped。
4. **新工具开发基线清单**（`docs/09-现行文档/新工具开发基线清单-20261117-033000.html`）：契约三级矩阵（必需 6 项 / 呈现 2 项 / 执行期按需）+ 缺省行为 + 分支写法 + 接入步骤（含“先建测试项目再建 UI”的载荷顺序）+ 10 项验收检查表 + 4 项已知限制。

**本批纠正的三处复核结论（有代码证据）**：
- **连续执行循环不在 UI 层**：`DocumentContinuousRun.RunCoreAsync` 的轮次循环本就在 Application 层，UI 的 `MainWindowContinuousExecution` 只订阅事件刷新界面，分层正确，无需下沉；
- **工具目录热插拔在本架构下不可达**：准入代次被三处持有（`App.xaml.cs:311` 进程级 pin、`ServiceInitializer.InitializeSolutionManager` 只初始化一次、`MainWindowViewModel.Toolbox` 只读属性），且发布时序先退役后发布无回退，等价实现需整体改造准入模型；
- **工具箱懒加载非必需**：当前工具规模下分类一次性构建无可感开销，登记为“工具数量显著增长后再评估”。

**验证**：UI Release 全量构建 0 错误；Execution.Tests 20/20（含 4 个分支用例）；Domain.Tests 27/27（含 5 个连线策略用例）；Blob 测试 128/129（1 个既有 discovery 问题）；`11111.solution` 端到端执行成功。**待办**：两工具契约的代码级收口（当前以矩阵文档固化判断，未改契约代码）；基线分批实现新工具。
**2026-11-17 原厂设计复核（完整使用链与生态基线，本批完成）**：按用户要求复核“以原厂为参照是否存在框架层严重偏离与设计错误”，采用双轴判定——轴一与原厂对照（一致/结构偏离/语义偏离/原厂不合理/静态无法确认），轴二架构正确性十判据（分层依赖、职责单一、所有权唯一、生命周期完整、数据流单向、扩展点充分、边界清晰、并发取消安全、可测试、失败可诊断），**原厂只作参照不作标准**。材料为 28 个托管程序集约 39 万行（VM 4.4.0）+ 原生模块；旧结论抽样回验 7 条证实、1 条新增发现（`Program.AppBeforStart()` 第二启动路径）、0 条推翻；样本外推一律标注。

**复核结论（分级）**：①**必须修（阻断新工具）**——执行引擎为纯 DAG“前驱全成功”模型（`WorkflowExecutionEngine` 第 86-87 行），无法按工具结果选择后继，`src/Domain/Workflows` 亦无条件/分支类型，分支类工具（If/IfBranch/BranchModule/BranchStringCpm）不能实现；组/嵌套类同样缺嵌套执行路径且 Group 迁移当前暂停。②**建议修**——连续执行的轮次循环在 UI 层（原厂在原生 Server 内，故自研每轮含托管开销）；工具箱无热插拔；工具箱分类一次性构建（工具变多会放大展开耗时）；图像区状态栏缺“模块/算法耗时 + 缩放档位”。③**保持（自研更正确，禁止改回原厂做法）**——两阶段打开、托管序列化+原子写+目标身份校验+按目标锁、画布作为文档投影、声明式结果投影与 RequiredOutputs 回传、图编辑与配置编辑分历史、工具窗口用调试会话对象、像素信息与状态栏按职责拆分。④**原厂不合理不照抄**——StatusBar 单控件承担 8 项职责、全局单例方案+TempVmSolution 中间态、保存仅布尔 `_isSaving` 无目标身份校验。

**生态基线就绪度**：图像处理/测量类工具七项基线能力（契约、参数、结果声明、UI、执行、保存、准入）齐备，可直接批量实现，但建议先用一个非 Blob 类工具端到端试点验证契约；分支类与组类为阻断项；脚本类缺执行宿主与隔离策略；通信类按用户要求本批不查（底座存在未核验）。

**待补证（本批未执行动态取证，已在报告登记顺序）**：原厂 `CloseSolution` 退役顺序、撤销粒度、流程页生命周期、连续执行回调时序、图像源控件逐项对照（优先级高，作为工具范式）、结果选中到图像高亮的逐事件链（优先级高）、第二启动路径适用模式、工具栏完整按钮集与禁用规则。

**产出**：主报告 `docs/01-方案设计/2026/11/17/原厂设计复核报告-完整使用链与生态基线-20261117-020000.html`；证据 6 份 `docs/collaboration/evidence/原厂设计复核-*.json`（材料可信度、启动与方案、工具箱与流程节点、显示结果与状态栏、执行与工具栏、生态基线就绪度）；文档索引与主题台账已重新生成。本批未修改产品代码。

**2026-11-17 启动预热与执行链常驻化收口（本批完成）**：按用户要求解决“图像源首次执行与后续差异大”，已完成并提交三个批次：`70e6f4891`（HALCON 平台预热 + 执行链 JIT 预热）、`9a361d656`（启动画面点亮样式）、`2c17f0cca`（执行链常驻化与运行态探针，34 文件）。实测（agent-desktop 自动驱动 `11111.solution`，同一进程连续执行 5 次）：整轮首次 570ms → 142ms，稳定态 46~50ms；ImageSource 首次 13ms、稳定态 4~5ms，`image-read-decode` 由 141~3134ms 降为 0ms；Blob 首次 77~83ms、稳定态 28~40ms。启动期后台完成 HALCON 平台装载（冷态 1~3s）与 4632 个方法预编译（294ms），不阻塞启动。

**2026-11-17 L3 Blob 优化取证结论（未实施，证据阻断）**：按“算法逻辑与设计对应、不为对齐而对齐”的用户决定，Blob 算法不再追平 VM。三条路线均被实测或证据否定：①按需跳过未请求输出不可行——`BlobResultDisplay.Descriptor` 的显示必需项包含 `region`、`outline-points`、`area`（缺失时结果图形不渲染），输出树节点含最小/最大灰度值与对比度（`BlobOutputDisplay.cs`），跳过会改变现有显示语义；②批量灰度统计不可行——`HOperatorSet.GrayHisto` 对区域数组返回合并直方图（256 桶），不是逐区域数组，实测 74 个用例失败后回退；③泛型收敛收益仅 2ms（`filter-sort` 首次 2ms、稳定态 0ms）。稳定态 Blob 36ms 构成为逐 Blob 灰度统计 9~15ms、逐 Blob 区域捕获 4~8ms、整体区域捕获 4~8ms、特征提取 2~6ms，均属每轮真实工作量，是 HALCON 逐区域算子调用的库级成本，与 VM 原生一次遍历的架构差距一致。

**2026-11-17 剩余性能项评估（本轮不做）**：执行链框架稳定态已降至 1~3ms（`accepted` → 首个 `module-session-created` 实测 1ms，快照复用与常驻化生效），参数物化与快照按需无优化空间；结果发布 8ms 属渲染实现选择，收益小且触及防闪烁护栏，按“不为对齐而对齐”原则暂不做。整轮 46ms = Blob 30~36 + 发布 8 + ImageSource 5~7 + 框架 1~3；对齐 VM 的 7ms 需 Blob 算法体原生重写（单独立项，本轮未评估工期）。

**2026-11-17 探针定位调整**：`BlobTimingProbe` 与 `RuntimeLifecycleProbe` 由“临时采证”转为常驻能力（前者受 `SUNEYEVISION_TIMING_PROBE=1` 控制、默认零开销空实现；后者记录运行态存活计数），后续性能核对直接复用，不再重复加装临时探针。

**2026-11-16 固定同图双轮快速定位**：Agent Desktop 批量关闭自动切换后，以同一 `1.jpg` 连续执行两轮。第一轮已有冷路径记录 `module-session-created`，PerfProbe `total=513ms (batch-capture48/batch-run443/result-publish9)`；随后两轮均为 `resident-plan-hit`、ImageLoad/BlobAnalysis `module-session-hit`，运行请求时间分别约 60ms 和 75ms，结果版本按轮退役/发布。当前日志未带 `ExecTimingProbe`，因为固定脚本从 PowerShell 启动 Agent Desktop 会被交互租约拒绝访问；不能把这次运行宣称为分段探针闭环。现阶段根因已定位到自研冷路径的会话创建/输入解码与正式执行链耦合，具体 ImageSource 分段仍需在带探针进程启动后补齐。`

**2026-11-16 有效本地图像证据审计（校正）**：按解码、帧复制、格式转换、输出资源发布、Blob 接收和分段耗时逐项审计。`test.sol` JPEG 路径的解码入口、ImageSource 发布、ModuleFrame 共享内存句柄登记、Blob 输入句柄/元数据和四阶段顺序已有证据；格式转换分支有明确未命中证据。帧复制只排除了已挂钩 CRT/Rtl/Win32 入口中的大块复制，专用复制、Blob 像素读取、内部资源分配和跨轮复用仍未闭合。最终审计为 `artifacts/evidence_completion_final_audit_20261116.md`，本阶段未修改项目源码。`

**2026-11-16 MVD JPEG 解码静态闭包补证**：Ghidra 闭合 `MV_MP_DecodeFromFileEx → FUN_180383ef0 → MV_MP_DecodeJpegEx/FUN_1803842d0`。原厂 JPEG 路径读取约 274–277 KB 文件内容，查询输出宽高/像素格式/字节数，将解码结果写入调用方输出缓冲区。当前 `test.sol` 动态未命中 `MV_MP_ConvertPixelTypeEx`、`ConvertPixelType`、`ConvertRgbToMono8` 或 `SetImageOutputMono8`，`SetImageOutput` 格式分类为 0，确认本次没有 RGB→MONO8 转换阶段。报告为 `artifacts/mvd_decode_static_closure_20261116.md`，已同步有效图像取证 HTML，未修改项目代码。`

**2026-11-16 ModuleFrame 间接调用复核**：进一步反编译确认 `VM_M_SetImageEx` 的直接路径是 `CUserModuleDelegate::SetImage → FUN_1800c9d80 → CSingleModuleRst::SetValue`，负责共享内存名称和资源句柄登记。`CSafePointerResultCache::SetImage` 的内部钩子在当前有效路径未命中，不能将其当作本次图像复制入口。该结论已同步静态闭包报告和有效图像取证 HTML，未修改项目代码。`

**2026-11-16 ModuleFrame SetImage 静态闭包补证**：Ghidra 闭合 `VM_M_SetImageEx → CSafePointerResultCache::SetImage`。该函数按共享内存名、数据指针、长度和模块索引管理缓存项、引用计数和容量，不执行 1228800 字节整帧 `memcpy`；反编译中出现的 `memcpy` 只复制字符串。结合动态 Trace/Frida，ModuleFrame 职责可固定为共享内存资源登记和缓存引用管理，图像字节生产/写入位于 ImageSource/MVD 图像对象或未解析共享内存边界。报告为 `artifacts/moduleframe_setimage_static_closure_20261116.md`，已同步有效图像取证 HTML，未修改项目代码。`

**2026-11-16 管理员 Frida 直接附加补证**：管理员 Frida 附加原厂 VisionMaster 两轮执行，确认目标模块调用者没有 `CreateFileMappingW`/`MapViewOfFile`，仅出现 6 次 `ModuleFrame` 的 4096 字节 `VirtualAlloc`。CRT 复制最大长度仍为 256 字节，ModuleFrame/ImageSource/Blob 分别出现 1383/12/2 次 `memcpy`（`memmove` 为同地址双重观察），实际 JPEG 读取为 `3.jpg`、`4.jpg`，单次约 274–277 KB。该证据强化整帧复制位于专用共享内存、跨进程或自定义路径的判断，不能证明其不存在。报告为 `artifacts/frida_direct_trace_evidence_20261116.md`，未修改项目代码。`

**2026-11-16 原厂 Trace 标记动态闭环补证**：按原厂日志等级工具真实实现临时创建 Trace 标记，在 `test.sol` 两轮执行中确认 ImageSource `VM_M_SetImage(Image,1228800,copyMode=0)`、Blob 输入 `VM_M_GetImage(InImage)`、Blob 输出顺序 `BinaryImage→BlobImage` 且均为 `copyMode=0`。第一轮 ImageSource/Blob module-process-algorithm=`4.469/4.458/4.064`、`6.164/6.157/4.516` ms，共享内存聚合 `0.036800` ms；第二轮为 `3.783/3.765/3.708`、`5.363/5.353/3.685` ms，共享内存聚合 `0.056700` ms，Procedure `9.330` ms。临时标记已删除，原始片段和集中报告已写入 artifacts 与有效图像取证 HTML，未修改项目代码。`

**2026-11-16 复制入口统计补证**：统计既有 `frida_original_copy_trace.jsonl` 的 1611 个 `copy_enter`，最大长度 256 字节，调用者为 ModuleFrame 1597、ImageSource 12、Blob 2，未观察到 1228800 字节 CRT/memmove/Rtl 整帧复制。该结果不能排除共享内存专用或自定义复制实现，已同步函数级动态集中报告和有效图像取证 HTML，未修改项目代码。`

**2026-11-16 函数级动态证据集中整理**：重新核对既有 Frida 记录，确认同一线程两次有效本地图像执行已取得 `MV_MP_DecodeFromFileEx`、`MV_MP_DecodeJpegEx`、`ImageSource.Process`、`SetImageOutput`、`ModuleFrame.VM_M_SetImageEx → ImageCachePublish → ImageHandleLock → ModuleImageSet`、`Blob.Process → ProcessAlg → LimitJudge → ProcessOutput` 的进入/退出和耗时。首次解码 1.38/2.74 ms、ImageSource 6.25 ms、Blob 4.86 ms；后续解码 1.28/4.52 ms、ImageSource 7.48 ms、Blob 4.24 ms。仍缺共享内存/自定义整帧复制进入退出、Blob 输入像素读取、解码内部格式转换和资源分配独立耗时。集中报告为 `artifacts/function_level_dynamic_closure_20261116.md`，已同步有效图像取证 HTML，未修改项目代码。`

**2026-11-16 WPR 原始采样地址复核**：对 `wpr_test_sol_dumper_50_70.txt` 的 SampledProfile 原始事件筛选，唯一直接归属 ImageSourceModule 的用户态采样地址为模块 RVA `0x226a9`，Ghidra 解析为 `CMyAlgorithmManager::MonitoringSubFolderChanges`，不是 `Process`。因此 WPR 只能作为模块级辅助证据，不能证明采样命中解码或输出函数，已在 `artifacts/wpr_test_sol_cpu_evidence_20261116.md` 更正，未修改项目代码。`

**2026-11-16 test.sol WPR CPU 采样补证**：管理员 WPR 在原厂 VisionMaster PID 17164 上覆盖两轮 `test.sol` 单次执行，ETL `artifacts/wpr_test_sol_cpu_20261116.etl`，xperf 栈报告 `artifacts/wpr_test_sol_stack_pid17164.txt`。模块汇总命中 ImageSourceModule=5、MVDMediaProcess=6、MVDImageCpp=13、ModuleFrame=3、IMVSBlobFindModu=34、BlobFindCpp=34。由于无可靠私有符号且采样为统计抽样，不能将样本数换算为函数耗时，仍不能拆出解码、帧复制、格式转换、输出资源创建或 Blob 像素读取。未修改项目代码。`

**2026-11-16 test.sol 重开并执行基线补证**：按用户要求关闭原厂 VisionMaster 后重新启动，通过最近方案打开 `C:\Users\Administrator\Desktop\test.sol`。主界面确认节点为“图像源1”和“Blob分析1”，两轮单次执行状态为“模块配置完成”，流程级耗时分别为 14.75 ms 和 8.11 ms。该证据只闭合有效方案和流程总耗时，不拆分解码、深拷贝、格式转换、输出资源或 Blob 像素读取，未修改项目代码。详见 `artifacts/test_solution_ui_timing_20261116.md`。`

**2026-11-16 CDB 函数级动态入口证据补齐**：已用 x64 CDB 先于原厂内部监控启动 VisionMaster，针对 ImageSourceModule、ModuleFrame、IMVSBlobFindModu 的 Ghidra RVA 设置断点，并对同一有效本地图像执行两次。两次均在同一线程 2554 命中 ImageSource.Process → SetImageOutput → ModuleFrame.VM_M_SetImageEx → Blob.Process → ProcessAlg → LimitJudge → ProcessOutput → 两次 VM_M_SetImageEx。命中次数为 Process=2、SetImageOutput=2、VM_M_SetImageEx=6、Blob 四阶段各=2。ConvertFileImage、ConvertPixelType、ConvertRgbToMono8、SetImageOutputMono8、VM_M_GetImageEx 未命中，说明本批实际走普通 SetImageOutput 分支。CDB 日志保存在 artifacts/original_cdb_trace_64f8_2026-11-16_08-20-13-260.txt。当前取得函数进入顺序和参数快照，函数返回时间仍需 TTD/返回断点补齐，未修改业务代码。
**2026-11-16 WinDbg 函数级取证工具安装完成**：winget 在本机不可用，已改用微软官方 WinDbg AppInstaller/MSIXBundle 安装。已验证 Microsoft.WinDbg 版本 1.2611.4001.0，安装目录包含 x64 CDB、TTD 组件和调试引擎；已复制 CDB 及依赖到 artifacts/windbg-tools/amd64，CDB 运行验证为 10.0.29680.1004。安装包已清理，未修改业务代码。
**2026-11-16 VM_M_GetImageEx 输入句柄解析静态闭合**：Ghidra 证据 ev_e460316b84e194f8a3606e058e4331ecfdac980b819eb9af5b2c972affa9012a、ev_4b7a933a19100128913d4ae2c925ed069a598ea170ec419d26648a297e086195、ev_5770eb04d94c82d827a636fe952fa803fdfe255b30eec14d78a6c0b4e208ce50、ev_11fe2e77469ab3a5ea5133c806506c4848c5ecb955561e04b2e83f37985dfa2d 闭合了 VM_M_GetImageEx→订阅查找→句柄 %d_%p_%s 解析→地址/长度返回链。静态链没有看到像素 memcpy，Blob 接收边界可具体化为句柄解析、地址/长度返回和算法调用；更低层映射实现及动态耗时仍未知。已写入有效本地图像取证 HTML，未修改业务代码。
**2026-11-16 原厂 SDK Blob 输入合同补证**：VmModule_IO.cpp 的 VmModule_GetInputImageAddressAndDataSizeSharedMemoryName 直接调用 VM_M_GetImageEx，读取 IMAGE_DATA_V2 的 pImgData、nImgDataLen 和共享内存名，再复制共享内存名字符串；该辅助函数没有图像像素复制。结合 ImageSource SetImage[Image] 后进入 Blob ProcessAlg 的动态顺序，Blob 接收合同可表述为接收已发布图像指针和共享内存身份后进入算法。像素复制位于更低层资源发布或共享内存实现，函数级动态耗时仍未知。已写入有效本地图像取证 HTML，未修改业务代码。
**2026-11-16 有效本地图像动态取证完整性审计**：已按解码/文件加载、帧复制/共享内存、格式转换、输出资源创建、Blob 接收、首次/后续分段耗时逐项核对证据。当前已确认入口、调用顺序、深拷贝合同、SetImageOutput 五元组、模块级冷/热和共享内存聚合耗时；四类子阶段的独立函数级动态耗时仍未确认。审计表已写入有效本地图像取证 HTML，当前阶段不能宣称原厂所有子阶段耗时全部闭合，未修改业务代码。
**2026-11-16 系统 CPU 采样入口复核**：已用提升权限启动 Windows Performance Recorder CPU profile，并在原厂 VisionMaster 打开 test.sol 的期间尝试采样；VisionMaster 进程在触发执行前提前退出。停止采样后 xperf 报告 There is no sampled profile data in the trace，未形成可用调用栈证据。采样文件已清理，原厂日志和 SDK 源码证据仍是当前有效基线，未修改业务代码。
**2026-11-16 07:14 Trace 共享内存聚合耗时补证**：对本次有效图像窗口检索映射/共享内存/复制关键词，首次只见三个 VM_M_SetImageEx（imgSize=1228800、copyMode=0），随后三个共享内存 execute count 0→1、SHM_CloseMapping 和 WriteSharedMemCount image size=3/use time=0.043500；后续对应 0→2、关闭映射和 use time=0.030900。没有独立映射创建、像素 memcpy、输入打开或复制完成事件。该 use time 只能作为三个共享内存结果的聚合边界，不能拆成解码、帧复制、Blob 接收或单个资源创建耗时。已写入有效本地图像取证 HTML，未修改业务代码。
**2026-11-16 原厂 SDK 共享内存复制合同补证**：随附 SDK 的 SharedMemory.cpp Data2ShareMemory（约 444–484 行）明确执行文件映射创建、写入共享内存头和 memcpy 数据复制；VmModuleSharedMemoryBase::AllocateSharedMemory 负责映射节点分配/复用并返回数据区指针和共享内存名。该源码证明 SDK 具备共享内存复制合同和节点复用机制，但没有证明 ImageSourceModule.dll 本次单图路径直接调用 Data2ShareMemory；仅作为候选底层实现证据，不能替代函数级动态进入/退出和耗时。已写入有效本地图像取证 HTML，未修改业务代码。
**2026-11-16 ModuleFrame 复制实现边界补证**：REA 搜索 ModuleFrame.dll 的 memcpy_s 仅解析到 MSVCR120.DLL 外部导入 ev_f521bc559e48cba21d39f4ef500840994ac87241ac2043f17879512b6c2ca8df，没有形成 DLL 内直接复制函数的完整调用者闭包。实际字节复制位置登记为 ModuleFrame 内部、共享内存 API 或更低层运行库的未解析边界；不能据此断言无复制，也不能把句柄发布时间当复制耗时。已写入有效本地图像取证 HTML，未修改业务代码。
**2026-11-16 ModuleFrame VM_M_SetImageEx 复制模式静态闭合**：Ghidra 证据 ev_cf5da8707478cc38bbfbc2a6666ff78fb53d0500be6273c39ffa880eba99fdf2 显示原厂 VM_M_SetImageEx 读取 IMAGE_DATA 的 byCopyMode/长度，结合全局强制深拷贝状态计算有效 copyMode 后进入 FUN_180122e50；ev_420cb4bd2c9e10fff2128be4a5ba46f4520b4fa74f688b6bd531127228be9edd、ev_4777a2870333a06a728de00323d4c770d133ca0724fa5a1cc00fc68a9da3fee2、ev_efc98dabca47f6f63029f074f855d635b18ca0cf709a6ff6e20efafa8c4b563 进一步闭合结果缓存获取、锁保护句柄生成和 Module[N] SetImage 发布。结合 SDK 源码 0=深拷贝、1=浅拷贝及运行日志 copyMode=0，原厂有效链不能按零复制假设建模；实际字节复制函数和独立耗时仍未知。证据已写入有效本地图像取证 HTML，未修改业务代码。
**2026-11-16 原厂深拷贝合同补证**：补查原厂随附 SDK 生成器源码确认 IMAGE_DATA/IMAGE_DATA_V2 的 byCopyMode 语义为 0=深拷贝、1=浅拷贝；VmModule_IO 输出辅助函数将 bDeepCopy 写入 byCopyMode 后调用 VM_M_SetImageEx。07:13:07.467 ModuleFrame 记录 VM_M_ForceDeepCopyImage(force=true)，本次首次/后续有效本地图像的 Image、BinaryImage、BlobImage 发布均记录 imgSize=1228800、copyMode=0。可确认原厂链路启用强制深拷贝和深拷贝发布请求，不能按零复制假设设计；VM_M_SetImageEx 内部实际字节复制进入/退出及独立耗时仍未观测。证据已写入有效本地图像取证 HTML，未修改业务代码。
**2026-11-16 ConvertFileImage 冷路径静态闭合补证**：REA/Ghidra 证据 ev_ded871cb4fac8da2fbd0ffdc9fc8cc52af6feb19f2e2d98baad04e56826586a7 已确认原厂 CMyAlgorithmManager::ConvertFileImage 首次实例为空时调用 CreateImageInstance，经虚函数按路径加载文件，读取像素类型/宽高/数据指针并进行像素类型转换、类型设置和元数据记录；函数本身未见显式像素 memcpy，复制路径仍在后续共享内存/输出分支。该证据只闭合冷路径结构，不提供独立动态耗时，不能据此断言后续加载被缓存，也不转化为解码预热或缓存修改。已写入有效本地图像取证 HTML，未修改业务代码。
**2026-11-16 句柄大小/别名边界补证**：`ModuleFrame.log` 中 ImageSource `Image`、Blob `BinaryImage`/`BlobImage` 句柄值均以 `1228800` 开头，与 1280×960 MONO8 字节数一致；但每次 GUID/地址段不同，只能证明尺寸一致，不能断言句柄别名或零复制。已写入有效图像取证 HTML，未修改业务代码。
**2026-11-16 ModuleFrame 动态句柄链补证**：Trace 日志已记录有效本地图像首次/后续执行的 `Module[0] SetImage[Image]` 输出句柄，以及 `Module[1] SetImage[BinaryImage]`、`SetImage[BlobImage]` 结果句柄；对应共享内存 execute count 从 `0→1`/`0→2`。这闭合了 ImageSource 输出句柄→Blob 输入/结果句柄的动态顺序，但仍没有 Blob 内部像素指针读取的函数级耗时。证据已写入有效图像取证 HTML，未修改业务代码。
**2026-11-16 SetImageOutput 五元组顺序校正**：重新读取原厂 `SetImageOutput` 汇编确认 Trace 五元组顺序为 `[总耗时, 像素格式映射, Width/Height/PixelFormat 写入, 输出描述准备, VM_M_SetImageEx 发布]`，不是“前四阶段、最后总耗时”。首次值 `0.036500,0.000000,0.026700,0.000200,0.009600` 中后四项之和约等于首项；已修正有效图像取证 HTML。未修改业务代码。
**2026-11-16 ProcessLocal Trace 有效性复核**：直接解析原厂 `Modules.log` 的首次/后续有效本地图像两条 `ProcessLocal` 记录，均为 67 个值，但每条包含 12 个绝对值超过 3,000,000 毫秒的正负异常值；仅前三项等少数值具备合理量级。说明原厂探针在本地图像分支存在未初始化、未执行分支或计时基准不一致槽位，不能把 67 个值整体当作可用分段耗时，也不能用异常值反推解码/复制阶段。证据已写入有效图像取证 HTML，未修改业务代码。
**2026-11-16 ProcessLocal 槽位计数纠正与分支边界补证**：重新按 Ghidra 反编译得到的原厂格式串计数，`ProcessLocal` 实际为 **67 个 `%f` 槽**，此前记录的 57 槽为误计数，已同步修正证据 HTML 和工程审查。`CMyAlgorithmManager::Process` 的 QPC 序列已对应到普通/Mono8 输出、`ConvertRgbToMono8`、共享内存清零/分配/两次 `memcpy_s` 等调用前后边界；仍不能把单个动态日志数值直接命名为某业务阶段耗时。未修改业务代码。
**2026-11-16 ProcessLocal 汇编顺序补证**：REA/Ghidra 完整汇编证据 `ev_2dbb09b0294dcc432a322ae5f83b85ecc1483ac69ff06a896a9df39def6a310c` 确认 `CMyAlgorithmManager::Process` 在 `0x180011ff2` 将多组 QPC 差值按固定栈/寄存器顺序传给 `ProcessLocal` 格式串 `0x18002f230`。这证明 57 个值是编译器展开的固定变参序列，但未保留原始局部变量名，仍不能逐槽赋予解码/复制/格式转换业务语义。已写入有效本地图像取证 HTML，未修改业务代码。
**2026-11-16 原厂 Trace 函数级动态证据补齐**：按原厂 LogLevelAdjustmentTool 实现创建临时 `sdk_log_t/server_log_t/proxy_log_t/frame_log_t/module_log_t`，通过 Agent Desktop 启动 VisionMaster 并打开 `C:\Users\Administrator\Desktop\test.sol`，对同一有效本地图像执行两次单次执行。新证据：`Modules.log` 出现 ImageSource `SetImageOutput` 五元组和 `ProcessLocal` QPC 序列；Blob 明确记录 `Process → ProcessAlg → LimitJudge → ProcessOutput` 起止；`ModuleFrame.log` 同时给出 ImageSource/Blob 的 SetImage 句柄、module/process/algorithm 时间、共享内存 execute count 和结果回调。首次 07:14:31：ImageSource 11.013/10.983/10.365ms，Blob 9.092/9.080/6.630ms；后续 07:14:50：ImageSource 4.667/4.659/4.633ms，Blob 4.441/4.435/2.906ms。ProcessLocal 的 QPC 序列尚未逐槽映射，不能擅自当作解码、帧复制、格式转换或输出资源创建的独立耗时；SetImageOutput 五元组已由 Ghidra 闭合其内部五阶段语义；该边界已写入 `docs/collaboration/evidence/VM4.4有效本地图像输入取证-20261116.html`。Trace 标记已删除，VisionMaster 已关闭；未修改项目代码。
**2026-11-16 原厂日志等级工具实现补证**：使用 ILSpy 对原厂 `LogLevelAdjustmentTool.exe` 只读反编译，确认 `LogLevelConfigUtil.Adjustment` 通过创建 `sdk_log_t`、`server_log_t`、`proxy_log_t`、`frame_log_t`、`module_log_t` 标记文件切换等级，`GetLangType` 读取 `Applications\LangCFG\LanguageSet.cfg`，`Load` 从当前工作目录读取 JSON。此前工具崩溃的直接原因是启动工作目录不正确导致 JSON `FileNotFoundException`；按真实实现创建 Trace 标记后启动原厂进程，但其窗口仍无法被 Agent Desktop/UIA 读取，未执行方案操作；Trace 标记已删除，原厂进程已结束。该证据补入有效图像取证 HTML，函数级动态耗时仍未取得。
**2026-11-16 自研软件与工具工程结构审查启动**：用户指出当前自研软件、工具工程和执行重构同样是在 Ghidra 之前依据表面语义形成，不能只重写 ExecutionServer。已盘点 `src` 约 1916 个 C# 文件/19.9 万行、`tools` 约 63 个 C# 文件/6100 行及项目引用图。初步确认工具 Runtime/WPF 二分可保留，但 `Core → Plugin.Editing.Wpf`、`Plugin.Infrastructure → Application/Plugin.Wpf/Plugin.Editing.Wpf`、`Infrastructure.ImageSources → Application` 属于 P0 反向依赖；ExecutionServer 仍是旧 WorkflowExecutionEngine 包装；ImageSource/Blob Runtime 仍包含未由原厂证据确认的复制、快照和探针路径。新增 `docs/09-现行文档/自研软件与工具工程结构审查-20261116.html`，主设计文档已加入附录入口。本轮只分析和维护文档，未修改业务代码。
**2026-11-16 原厂动态细分入口复核**：尝试启动原厂 `LogLevelAdjustmentTool.exe` 以切换 Trace/Debug 并取得 ModuleProxy frame/module 细分日志。配置确认可指向 `frame_log_`、`module_log_`、SDK 和 Server；但工具没有可访问窗口，Windows Application Error 反复记录 `.NET` 异常码 `0xe0434352`/`0xc000041d`（模块 `KERNELBASE.dll`），因此当前环境无法通过该工具获得函数级动态时间戳。该失败已记录为动态取证入口阻断，不等同于原厂不存在解码/复制/输出阶段；现有 ModuleFrame/PlatformSDK 的模块级顺序和首次/后续耗时仍有效，函数级分段继续保持未知。未修改项目代码。
**2026-11-16 主设计文档重审版更新**：按用户要求保留 docs/09-现行文档/执行引擎产品级架构重构设计.html 的原章节、流程图和验收矩阵风格，已将标题/状态改为“原厂反编译重审版（设计待证据闭合）”，新增 ImageSource/Blob 真实入口与当前源码差异基线，并明确 E0–E5 当前实现状态不等于原厂执行模型对齐或首次/后续耗时一致。旧文档不再作为历史孤立草案，而作为后续定稿的主设计载体；本轮仍未修改业务代码。
**2026-11-16 REA/Ghidra 证据边界补强**：从保留证据重新读取 ImageSource CMyAlgorithmManager::Process（x18000d820，证据 v_d6c18afad1d8f71ff46c383e59318424165019e1b2a32c5bc101e0db59e1fdc5），确认已解析调用包含 SetImageOutput、SetImageOutputMono8、ConvertRgbToMono8、OutputExtra、StitchImageOutput、UpdateImageFilesListFromDir。Ghidra 同时报告计算/间接调用未完全解析、值流达到默认上限，因此静态证据足以固定入口关系，但不能冒充完整动态调用图、运行时分段耗时或全部缓冲区所有权。该限制已写入 原厂反编译后执行链重新设计前置方案-20261116.html；项目代码未修改。

**2026-11-16 原厂反编译后重新设计前置基线**：Ghidra 已确认 ImageSource 的 Process → ConvertFileImage/ConvertPixelType → SetImageOutput* 和 Blob 的 Process → ProcessAlg → LimitJudge → ProcessOutput 真实入口。当前源码仍在 ExecutionServer → callback → WorkflowExecutionEngine 旧链上，ImageSource 正式路径含额外文件扫描/HImage复制/快照，Blob 每轮含整帧复制及多类结果资源物化；这些差异足以使旧执行引擎重构设计失效为实施依据。新增 docs/09-现行文档/原厂反编译后执行链重新设计前置方案-20261116.html，明确重新设计范围、三方差异矩阵、运行时所有权草图和实施硬门槛；本轮仍未修改项目代码，下一步继续补函数级动态证据并完成整体设计。

**2026-11-16 原厂独立 trace 目标搜索复核**：已对 `C:\Program Files\VisionMaster4.4.0\Applications` 及原厂安装目录的日志、文本、配置和二进制字符串检索 `ProcessLocal`、`ProcessCamera`、`SetImageOutputMono8`、`StitchImageOutput`、`hftest`。只有 DLL/模板中的静态字符串，没有发现独立运行时 trace 文件或函数时间戳；现有 ModuleFrame/PlatformSDK 仍只提供模块、流程和 SDK 回调级耗时。该结果进一步确认动态缺口不是漏读日志文件，项目代码未修改。

**2026-11-16 原厂证据完成性审计**：有效本地图像解码、MONO8 格式转换、当前帧选择、ImageSource→Blob 成功顺序及首次/第二次流程级耗时已由原厂日志证明；ImageSource/Blob 静态入口、QPC/hftest 位置、帧指针发布、Blob 点集/运行信息输出已由 Ghidra 证明。帧复制、输出资源创建和 Blob 输入句柄的独立运行时事件/耗时仍缺失，不能从 module/process/algorithm 总耗时反推。已修正文档中“Ghidra 未配置”的过时表述；当前目标仍未完成，项目代码未修改。

**2026-11-16 原厂反编译后设计前提纠正**：用户指出此前《执行引擎产品级架构重构设计》形成于 Ghidra 原厂 DLL 反编译之前，部分 VM 内部架构、缓存、资源发布和优化结论只是表面语义推断，不能继续直接指导实施。已在 `docs/09-现行文档/执行引擎产品级架构重构设计.html` 顶部标注为历史设计草案，并新增 `docs/09-现行文档/原厂反编译后执行链差异重分析-20261116.html`。源码对照已确认：ExecutionServer 仍包装旧 WorkflowExecutionEngine；SolutionRuntime 仍只有身份；当前 ImageSource 有额外整文件读取、HImage/快照复制；Blob 每轮显式整帧复制并创建多类结果资源；正式链仍开启会改变路径的 DecodeSplit/TimingProbe。下一步必须基于 Ghidra 真实调用链重新完成完整差异矩阵和整体实施设计，设计定稿前不修改执行代码。

**2026-11-16 原厂同一有效本地图像会话第二次执行补证**：使用 agent-desktop 在同一 VisionMaster 进程（ProcessID-18972）、同一方案 `C:\Users\Administrator\Desktop\test.sol`、同一 ImageSource 本地图像/MONO8 配置下再次点击“单次执行”。原厂 `ModuleFrame.log` 记录 executeCount=2：06:42:11.151 开始，ImageSource module/process/algorithm=4.513/4.511/4.482ms，Blob=3.498/3.497/3.394ms，流程 `free time=8.112ms`，06:42:11.160 结束；`PlatformSDK.log` 同批 `ProcessTime=8.111900ms`，状态回调在 06:42:11.151/06:42:11.160 完成。与同进程首次 executeCount=1（06:40:04.843–04.870：ImageSource 9.633/9.628/8.435ms，Blob 9.770/9.769/7.559ms，流程 20.384ms）对照，首次到第二次流程约降低 60.2%，ImageSource 和 Blob 均显著下降。该批仍未出现 `hftest`、`ProcessLocal`、`SetImageOutput`、`StitchImageOutput` 或独立帧复制/输出资源创建行；当前只能把动态顺序确认到 RunProcedureOnce→Module0→Module1→result dispatch→procedure free/SDK callback，不能把模块总耗时拆分为解码、帧复制、格式转换、输出资源创建或 Blob 输入句柄接收。未修改项目代码。

**2026-11-16 同一有效图像会话首次/后续完整执行补证**：原厂 ProcessID-5456 的 UI 日志与 ModuleFrame 已配对。首次 `executeCount=1` 前设置 `CurrentImagePath=12.jpg`（23:26:06.191），ImageSource/Blob module-process-algorithm=7.948/7.942/6.965ms、10.725/10.724/9.097ms，流程=19.420ms、结果回调=14.004ms。后续同一会话 `executeCount=2` 为 3.969/3.967/3.954ms 与 2.833/2.832/2.719ms，流程=6.897ms；随后 `executeCount=3` 仍处理 12.jpg，为 3.573/3.571/3.557ms 与 2.780/2.779/2.682ms，流程=6.453ms。UI 在每次完成回调后才切到下一张：2.jpg→executeCount=4 流程 5.670ms，3.jpg→executeCount=5 流程 8.524ms，4.jpg→executeCount=6 流程 5.955ms。该证据已写入有效图像取证 HTML，直接证明有效本地图像条件下首次与后续完整执行存在稳定冷/热差异；仍未把帧复制和输出资源创建拆成独立函数级耗时。
**2026-11-16 有效图像后的 Blob 后续自执行证据**：同一原厂进程在完整流程首次执行后于 22:18:46.221 调用 `VM_M_RunModuleSelf(moduleId=1)`，Blob 模块再次 `status=0(Ok)`，module/process/algorithm=17.846/17.842/9.296ms，结果回调=14.060ms。该证据支持 Blob 在同一进程可继续接收/处理已有输入并发布结果，但它不是完整流程第二次执行，不能替代 ImageSource→Blob 的冷/热对照。
**2026-11-16 有效本地图像动态链补证**：从原厂保留的 `UI\Ui.log` 与 `ModuleProxy\ModuleFrame.log` 找到 ProcessID-44256 的有效本地图像链：15:27:19.143–19.396 通过 `ModuleManager::SetParamValue(AddImage)` 加入 1–12.jpg；随后 `ImageData::GetImageDataFromFile` 对 1.jpg 等记录 `InitImage`、`PixelFormat=MVD_PIXEL_MONO_08`、`ConvertImagePixelFormat`、`GetImageData`、`ResizeImageData` 成功；15:27:29.402 设置 `CurrentImagePath=12.jpg`。同一次执行 15:27:29.438 的 ImageSource 模块返回 `status=0(Ok)`，module/process/algorithm 为 6.867/6.863/5.683ms；15:27:29.447 的 Blob 模块返回 `status=0(Ok)`，为 9.623/9.622/8.014ms；结果回调 12.240ms，流程 free time=16.889ms。该证据已补入 `docs/collaboration/evidence/VM4.4有效本地图像输入取证-20261116.html`。已证文件加入、解码、MONO8 格式转换、数据取得、缩放、当前帧选择、ImageSource 成功、Blob 成功和结果回调；帧复制与输出资源创建没有函数级独立计时，仍不得从模块总耗时反推。当前未修改代码。
**2026-11-16 有效本地图像输入取证仍未闭合**：原厂 ImageSource 配置窗口已直接确认“本地图像 / MONO8”，并观察到图像缓存、自动切换、最后一张停止、拼接使能和订阅图片文件夹等原厂状态。但同一方案运行日志仍出现 `CameraId=-1`、`SubscribeFolderPath: Image file not exist, path=`，主界面流程图像区保持空棋盘，历史执行记录为空；因此尚未取得有效本地图像解码、帧复制、格式转换、输出资源创建和 Blob 有效接收的运行时证据。新增证据文档 `docs/collaboration/evidence/VM4.4有效本地图像输入取证-20261116.html`。当前仍只取证，不修改代码；下一步必须先找出原厂本地图像文件的实际绑定入口并取得非零图像尺寸/非空路径，再分段记录内部链路。
**项目实施硬门槛（2026-11-16）**：所有功能、优化和重构统一遵守“原厂取证 → 完整链路分析 → 差异确认 → 形成实施设计 → 修改代码 → 按原厂链路验收”。原厂已有证据不足时，必须先使用逆向工具补充取证，再进入设计和实现；证据不足只能登记假设，不能直接改代码或把假设包装成优化结论。**2026-11-16 重构目标对齐审查纠正**：依据本轮代码审查交接，撤回此前“首次执行/后续执行已对齐”及“公共执行链首次耗时问题已解决”的表述。当前仅确认请求边界、生命周期骨架、工具会话复用、输入快照和结果版本机制具备；ExecutionCoordinator 仍只是 ExecutionServer 的调用包装，DocumentRunBatch 仍经 callback 进入 WorkflowExecutionEngine，SolutionRuntime 尚未实际持有执行服务、计划、模块宿主、输入工作区和结果存储，旧 CaptureRunBatch → WorkflowExecutionEngine → ResultPublication 生产链仍在。首次/后续耗时一致也未实现：ImageSourceRunSequence 的本地图像预热只覆盖选中图像，且可能把成本前移；图像帧复制、格式转换、灰度/拼接、输出资源创建及 Blob/HALCON 首次准备仍在正式执行链。后续必须先按代码链补齐运行时所有权和冷路径，再做耗时验收；不得再用 resident-plan-hit、module-session-hit 或局部日志推导目标已完成。方案切换暂缓。**2026-11-16 E3/E4/E5 headed Agent Desktop 实机收口**：当前 Release 路径为 E:\SunEyeVision_V2\Release\SunEyeVision_v1.0.0\SunEyeVision\SunEyeVision.UI.exe，使用官方 agent-desktop 1.3.1 headed MCP 在同一用户桌面运行。隔离验收根为 E:\SunEyeVision_V2\.agent-desktop-startup-test，方案为 Solutions\11111.solution。先选中 Blob分析1 节点后，模块结果页显示 Blob 数值表，当前结果页显示 5 行结构化结果，历史结果页显示 5 条带执行序号、时间和 Blob 数据的记录，帮助页显示“未提供工具帮助”；四类 UI 切换均未新增 RunRequest，当前结果行入口可正常驱动结果投影。E4 通过同一 headed 实例启动连续运行，50ms 内通过物理点击停止，最新日志观察到活动 run-request-cancelled，停止后按钮恢复“连续运行”；随后单次 Run 日志为 mode=formal、流程1：Success、run-request-completed、run-request-retired。随后从打开方案对话框选择隔离根内的 test1112.solution，日志记录 solution-open-transition-request、旧服务退役、resident-plan-invalidated、新服务创建和 solution-open-installed，迟到回调未写入新会话；该文件内部名称为空，因此 UI 显示“未命名方案”。最后关闭切换后的主窗口，日志 E:\SunEyeVision_V2\.agent-desktop-startup-test\Data\Logs\suneye.log2026-11-16.log 记录 module-sessions-retired、MainWindow.Closed、application-exit，最终计数 batches=0/engines=0/sessions=0/resultOwners=0/executionServers=0/executionRequests=0。本批未启动隐藏回退进程，也未创建第二个并行 SunEyeVision 实例。E3、E4 和 E5 五路径当前 Release 实机路径已收口。

**2026-11-16 agent-desktop 安装与启动退出链收口**：按用户授权安装 `agent-desktop` 1.3.1 Windows x64 到 `E:\SunEyeVision_V2\.tools\agent-desktop`，配置 `agent-desktop.cmd`、用户 PATH 和可信状态目录 `E:\SunEyeVision_V2\.agent-desktop-state-elevated`。agent-desktop 状态检查显示 Windows UI Automation 权限已授予，已读取 SunEyeVision 起始页控件树并确认真实按钮引用。首次启动发现 Release 载荷清单中的 `SunEyeVision.Foundation.dll` 封签与实际文件不一致，重新执行 UI Release 构建后载荷封签为 `E7B83BF58A95AB509DBBD774FEA54DEC8096211D3EC2A96155CEBBAEE01454CC`，Foundation 实际 SHA 与清单一致，程序进入起始页。源码补齐启动加载窗口右上角取消按钮与 Esc 取消，`LoadingWindow` 发出取消事件，App 通过启动取消令牌停止后续阶段并先排空插件目录，再正常退出；插件准入接口增加可选 CancellationToken 并在准入阶段检查。UI Release 构建 0 错误、359 个存量警告。当前已具备构建和 agent-desktop 控件树证据，真实慢启动点击取消的人工视觉与退出耗时仍待验证。\r\n\r\n**2026-11-15 执行节点快照缓存构建**：用户复测日志显示方案加载期间的预热批捕获约42ms，但首次正式执行仍重新构建 workflow-snapshots=52ms，证明前移预热只热 JIT 没有复用快照。已在 DocumentSession 按流程、节点和 ExecutionConfigurationIdentity 缓存不可变 ExecutionNodeSnapshot；节点配置身份变化时自然换键，方案关闭或运行目录退役清空缓存，正式执行的变量、宿主输入、图像和资源快照仍每轮重新冻结。全量 Release 构建成功，0 个错误、449 个存量警告。载荷封签 920502D8794F1085F0FC6EDC5277E3121842DC633C286F71161937222A99E038；SunEyeVision.UI.dll 13036B4DAFC16C7058EECFBC476EFCA49896C2C3987A3F53BDEC28346E518101；SunEyeVision.Application.dll 64D395B4AC7E318A3071EE47AA5BA81E809A8ACD4176282B160670EFD2B10309；SunEyeVision.UI.exe DA129E29617D55F8F59ACB4D56148DB0511BAE14564481EF5F74E1269439CBCB。待用户用该 Release 复测首次正式执行，重点确认 workflow-snapshots 是否降到接近 0，以及配置修改/节点切换后是否按新身份重新构建。

**2026-11-15 首次执行快照构建前移修复**：最新细分日志确认首次 atch-capture=99ms 中 workflow-snapshots=89ms，而结果发布仅9ms；Blob 首轮细分为灰度统计约11ms、逐 Blob 区域捕获约5ms、区域结果捕获约6ms。已在方案打开/新建完成后、加载遮罩仍有效的阶段执行一次无宿主输入的 WarmExecutionCapture，提前建立根流程执行快照结构；不执行工具、不推进图像游标、不发布结果，正式运行仍重新冻结输入和资源。全量 Release 构建成功，0 个错误、366 个存量警告。载荷封签 66FEC5E73E9E146C120B750C60E7CF92EA174B610E90AC7760FC4C91FB61A104；SunEyeVision.UI.dll BE4E487B11CA78AACC9068C30AD6AC6CDF4D0EA68A3696303DD3B4223FE8CAA6；SunEyeVision.Application.dll 8553A956FA0250A489C1B70359811130B64ECDD7E043AC69DFC37ACC5B6B0657；SunEyeVision.UI.exe DA129E29617D55F8F59ACB4D56148DB0511BAE14564481EF5F74E1269439CBCB。待用户用该 Release 复测，重点确认首次 atch-capture/workflow-snapshots 是否从约89ms降到接近后续水平；Blob 灰度统计和区域捕获暂未做猜测性改动。

**2026-11-15 首轮批捕获/Blob/结果发布细分探针 Release**：沿真实入口增加分段探针：DocumentSession.CaptureRunBatchCore 记录 workflow-ids、input-validation、document-state、workflow-snapshots、variable-capture、host-requests、batch-ready；Blob 记录逐 Blob region capture、boundary、gray statistics，以及 final/accepted region select、blob image、region capture；正式发布记录 batch-run-return、runtime-changes-drained、workflow-status-and-settled、formal-result-refresh。探针不改变执行、资源和发布语义。全量 Release 构建成功，0 个错误、374 个存量警告。载荷封签 C33B11C5AA8634BFDFD835FB27FA87C148B4A69A15FC8596A215CC8E1D9523CF；SunEyeVision.UI.dll AE7048791C4142E594338BA80FF28EC6933584B82462CFA61DD1B2E9F7A7F414；SunEyeVision.Application.dll 8553A956FA0250A489C1B70359811130B64ECDD7E043AC69DFC37ACC5B6B0657；SunEyeVision.Tool.BlobAnalysis.Runtime.dll 8DBC6B785E2A079C9A322EEC63B89337CA4B7D6B73DFC470026971ADEE4A1F36；SunEyeVision.UI.exe DA129E29617D55F8F59ACB4D56148DB0511BAE14564481EF5F74E1269439CBCB。本批已完成具体入口的细分定位准备，尚未基于新细分日志实施性能改动；需用该 Release 完成一次首次/后续执行后，再按具体段实施修复。

**2026-11-15 首帧/Blob 算子预热实测复核**：用户使用载荷 FD76574... 完成首次及后续执行。最新日志 C:\Users\Administrator\AppData\Local\SunEyeVision\Logs\2026\11\15\SunEyeVision_190301.txt 显示启动 Runtime.Warmup=23.5ms；首次 ImageSource 18ms（解码11ms、帧捕获7ms），首次 Blob 86ms/执行器93ms（阈值5ms、逐Blob测量20ms、区域快照11ms），首次引擎172ms，Perf 总计319ms（batch-capture100/batch-run183/result-publish11）。后续 ImageSource 5-10ms、Blob 25-39ms、引擎47-59ms。与上一版首次总计319ms、Blob 79ms相比，算子预热没有带来首轮业务耗时下降；它只证明 HALCON 基础算子已在启动阶段触发，真实首轮瓶颈仍在真实图像复制/结果资源创建、首轮 Blob 数据规模和调度/发布链，不能继续把静态算子预热当作已解决。下一步需沿首轮 atch-capture=100ms、per-blob-measure/region-snapshots 和首轮结果发布做更细分段。

**2026-11-15 首帧与 Blob 首次算子预热构建**：依据最新日志，新增 HALCON 图像管线预热（图像创建、复制、通道/尺寸/Domain 获取）和 Blob 算子预热（阈值、连通域、面积中心、外接矩形、旋转矩形、圆度、矩形度、周长），均在启动页运行目录预热阶段执行，不接触真实输入图像和结果。Release 全量构建成功，0 个错误、11 个输出警告；首轮构建中的二义性调用已修正。载荷封签 FD76574CCAB5A2199FBD8F6CF478EC9731230FC0FDCB7F002E491553A8F3D8B1；SunEyeVision.UI.dll 33C5336896DC782DD1513EE88233B3BA35E35BEFAA50E6F8560AF2A2CC783DFA；SunEyeVision.HalAdapter.Runtime.dll B73CF9B2D6A51687E1DCAEDED7BEDD2E638B24EDDCC813B9F7A3307E4B94E7F6；SunEyeVision.Tool.ImageSource.Runtime.dll 5BC3B202B6C5BB000CC6C4998D7BB5E97FF9025055DFE85F4BB3F289D829725E；SunEyeVision.Tool.BlobAnalysis.Runtime.dll 3BD4A26E93553676BEEC6274587656116D8B56C4F5C618BAF27CCA7A5748F118；SunEyeVision.UI.exe DA129E29617D55F8F59ACB4D56148DB0511BAE14564481EF5F74E1269439CBCB。待用户用该 Release 复测首次/后续执行，重点比较 Runtime.Warmup 时长、首轮 image-frame-capture 与 Blob threshold/per-blob-measure/region-snapshots。

**2026-11-15 公共执行链预热实测**：用户使用最新 Release 完成首次及后续执行并关闭程序。最新日志 C:\Users\Administrator\AppData\Local\SunEyeVision\Logs\2026\11\15\SunEyeVision_185639.txt 证实 Runtime.Warmup completed elapsedMs=30.5 tools=2；ImageLoad/Blob 两个工具首次与后续的 session-create 均为 ms，插件首次使用标记也未再形成执行期耗时。首次流程：图像源 22ms（读取解码 12ms、帧捕获 6ms），Blob 86ms（HALCON scope 0ms、图像复制 6ms、阈值 6ms），引擎 162ms，Perf 总计 319ms，其中 batch-capture=110ms、batch-run=174ms、结果发布=10ms。第二次：图像源 7-8ms、Blob 30-32ms、引擎 44ms；第三次：图像源 8-9ms、Blob 26-28ms、引擎 39ms。结论：公共执行链首次慢的问题已解决；剩余首轮差异来自首帧图像准备/解码与 Blob 算法首轮数据处理，不再是插件加载、HALCON 上下文或会话创建。当前未继续改算法，避免把数据处理耗时误判为公共框架初始化。

**2026-11-15 公共执行链首次耗时优化**：依据首次/后续探针分段，确认差异来自公共运行目录首次初始化、HALCON 进程上下文和每次执行都重新创建工具会话。已增加 IToolRuntimeWarmup 与 IReusableToolSession 合同；运行目录缓存准入定义和可复用会话，ToolRuntimeExecutor 正式执行与调试执行均通过运行目录会话租约，方案/插件目录退役时统一释放；Blob/ImageSource 在启动页阶段预热 HALCON 上下文和会话，方案加载与首次执行不再承担这轮初始化。全量 Release 构建成功，0 个错误、479 个存量警告。载荷封签 2C7569CC778791365E4CD31E7376004FD392FE469CCE4B2FBE88588BA05186EB；SunEyeVision.UI.dll SHA-256 33C5336896DC782DD1513EE88233B3BA35E35BEFAA50E6F8560AF2A2CC783DFA；SunEyeVision.Plugin.Runtime.dll A28C77C3A45AF05BDBF2C1FEA64B7B6F69BDDE8A50EDD7B14C5367505AE170E3；SunEyeVision.HalAdapter.Runtime.dll 5F4F38AF3B3E10B491E7CAE989167817E590A8D054A7334F17B22C93618C3E4A；SunEyeVision.Tool.ImageSource.Runtime.dll 9FE42C241FF5CD6143B3BFCEB911983C06F52D7D9F2A995430C76AF4A6589632；SunEyeVision.Tool.BlobAnalysis.Runtime.dll 64EA906625973E09596C37C029A76EB3A636D02B1616AF7E723A794CC323F6F8；SunEyeVision.UI.exe DA129E29617D55F8F59ACB4D56148DB0511BAE14564481EF5F74E1269439CBCB。本批完成构建验证，未做人工首次/后续耗时复测；需用该 Release 对比启动日志中的 Runtime.Warmup、首次执行与第二次执行的 session-create 和总耗时。

**2026-11-15 启动页品牌修正**：用户指出启动页误用原厂 HIKROBOT/Vision master 品牌。已沿用 SunEyeVision 自有 SunEyeVision.BrandLogo 资源，替换启动页左上角与中央品牌区，保留启动阶段结构、深色主题和进度提示。全量 Release 构建成功，0 个错误、366 个存量警告。载荷封签 72D2ECE6D51E171AD8BFF0CC595E623117DE2EA7DD60958695E188AFC70E9438；SunEyeVision.UI.dll SHA-256 43AD2A98BA691CC85EF0830118D5580687073B94D866BCC6F1B60DE985C58A7C；SunEyeVision.UI.exe SHA-256 DA129E29617D55F8F59ACB4D56148DB0511BAE14564481EF5F74E1269439CBCB。本次为启动页单文件视觉改动，按规则只做构建验证，待用户实机确认品牌显示。

**长期做法·验证分级（2026-11-15 用户明确要求，跨对话持续有效）**：用户批评"随便一个小的更改都要跑一遍测试或回归测试，太浪费时间"。自本日起按改动风险面分级验证，**不再无差别跑定向/回归套件**：①单文件局部改动（短路、文案、样式、单点逻辑）→ 只做构建 0 错误 → 部署 → 用户实机复现，不跑测试；②触碰共享高频链（publication 生命周期、执行链、保存/重开、插件加载）→ 构建 + 对应 1-2 条定向，不跑全套；③改架构/接口/跨模块合同 → 构建 + 相关套件，且仅在确有回归风险时。禁止：每批机械跑 EditorDebugSession 52 条、每次 stash 做基线对照（该类套件对"看不见的清空/时序"类缺陷无拦截能力，实测多批真 bug 均由用户实机复现发现）。定位优先用临时探针采证（采证后删除），不以流水测试数量代替定位。用户实机确认即验收，不等待自动化全程通过再交付。

**2026-11-15 PresentSnapshot 同身份短路收口（c335bfc52，用户实机验证通过）**：前一批重绑定静默化后仍清空，改用**临时探针采证**（[ROITRACE] 日志埋 10 个决策点：编辑接纳/重绑定分支/Retire 调用方/PresentSnapshot 分支/Refresh epoch/Present/pane.Clear/scene 分支），用户实机点一次开关即钉死真凶：`RetireResultPublication from=MainWindowViewModel.PresentSnapshot`——策略编辑触发 RefreshFormalPublishedResult 走 retained 分支，`PresentSnapshot` 内部无条件 `RetireResultPublication()`，同一快照重复呈现也全量退役重建，epoch 循环推进→pane.Clear→Present 失败→场景 frame=False→ClearOriginal，图文层反复被清。修复：`PresentSnapshot` 同身份短路（当前呈现即该快照时直接返回，不退役不重建；新执行新 Identity 才退役重建，对齐原件 UpdateModuleViewResultShow 按数据变化更新）。**用户实机确认修复**；探针全部删除（净改动仅 +5 行）；正式载荷 `SunEyeVision.UI.dll` `57D88E6A49723C60B6B73F0AC0B79F58C51BEBE3A2C405BC9AFC7F4D3624A603`。方法论教训（已列入长期做法）：此类"看不见的清空"直接用临时探针采证，不靠推演撞墙；定向回归套件对该类缺陷无拦截能力，验证以构建+风险面判断+用户实机为主，不再每批机械跑全套。

**2026-11-15 同稳定节点重绑定静默化（765b8ed0c，待用户复验）**：用户复验单所有权批次 ❌——切自动切换开关后**整个视口空白**（背景图+图文全没，表/缩略图在）。根因：策略提交重建节点实例，`SelectedNode` 换新实例引用被选择管道误判为节点切换→`RetireResultPublication` 清空→重呈现时执行域已退役且无保留快照→落空声明发布。修复：①`SetSelectedNodeIdentity` 同稳定 Id 重绑定短路——静默替换实例引用，不退役发布、不推进 `_outputContractSelectionGeneration`、不重建结果视图（原件语义：提交重建实例对结果视图不可见，返回 false 不触发 `RefreshFormalNodeSelection` 递归）；②`CaptureResultViewOwner` 闭包按稳定 Id 判定归属并用当前实例复核，防后续 `EnsureCurrent` 因旧实例引用误退役。验证：EditorDebugSession+pane+presenter+三页 20F/105P 与基线名单一致零回归；全量 Release 0 错误。载荷：`SunEyeVision.UI.dll` `02760D3E28980378A0756C5D3EE90EECEF9C7A9CB57BD74408FA0EAEB359CB94`、`SunEyeVision.UI.exe` `AC86BC2C48394B1C0B0892D40E935153352AAE7B07DD4C12A7E16D45CBC54F5F`。复验清单同前批六条（自动切换开关为主项）。

**2026-11-15 结果显示层单一所有权重构落地（b61451167，待用户人工验收）**：用户实锤"点自动切换开关后 Blob 图形/文本被清空"，经 Codex 五层补丁（IsAcceptingEdit 豁免/冻结合同/保留凭证/EditVersion 豁免/在途识别）仍复现，判定为结构缺陷后成片重构（方案归档 `docs/01-方案设计/2026/11/15/结果显示层单一所有权重构方案-20261115-120000.html`）。核心：①场景重建/存活守卫剔除 publication 执行域当前性——配置编辑使发布变陈旧后背景帧与结果图文层全保留，新执行产生新发布对象才原子替换（原厂锚点：自动切换=参数节点 AutoPlay 普通绑定 LocalImageListView.xaml:11-45；参数变化仅 P_ValueChanged→UpdateModuleViewResultShow 用旧数据保持显示 ModuleResultView.xaml.cs.pending:473/:1344）；②`RefreshFormalPublishedResult` 陈旧保持（同一快照身份不重建、发布仍在显示时不清空）；③正式完成快照呈现即 Retain（最近完成执行第一类公民）；④`IResultPublication` 新增 `IsRetired` 两分合同：陈旧保留显示、退役（Dispose）释放借用归还资源（资源合同不变）；⑤拆除全部补偿层不留双轨：SourceDisplayPreservationScope（整文件删除）、PrepareDisplayRetention/DisplayOnly/ClearUnlessRetained/ClearRetained、ImageSourcePrepareDisplay、RetainCurrentResultForEdit、三个冻结显示字段、图像源编辑在途豁免窗口；图像源策略编辑统一轻路径不再触发工作区全量重建。验证：pane 契约 30/30（新增"陈旧发布场景保留+新发布原子替换"）、ResultPresentationPresenter 38/38、EditorDebugSession 19F/33P 经 stash 对照与基线名单一致零回归（注意：基线已随 Codex 批次从账本旧记 16F 漂移为 19F）、Blob 三页 4/5（失败条 `Real_three_pages_read_numeric_models_and_retire` 经 stash 基线甄别为 **Codex 批次已引入的存量回归**，非本批，待另行处置）；全量 Release 0 错误。载荷（2026-11-15 03:17）：`SunEyeVision.UI.dll` `9E1B15A58BA17719271426560A124F9E3AFAB2AF432AA14DB3E6C54F502D6CAA`、`SunEyeVision.UI.exe` `183C3E866B1DE91DE99EA94B12C9339A84FF5B563C50791AA194054AD9678AA5`、`SunEyeVision.Plugin.Wpf.dll` `06E81045AE13380F12EFA27C0AA16C7230AA99468EE18F37CCBBA7E29961FE7E`。待人工验收：①执行 ImageSource→Blob 形成图形/文本/表→切自动切换开关（开/关）→图形文本保留；②运行模式/运行勾选/缩略图切换同样保留；③改参数/ROI 不执行→保持；④重新执行→整体替换不叠加；⑤切节点/方案/关闭→按身份清理；⑥高亮/缩略图选中/帮助页/历史格式/ROI 链零回归。

**2026-11-15 正式 Release 重建封签**：用户关闭程序后重新执行全量 `dotnet build SunEyeVision.slnx -c Release --no-restore -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GenerateDocumentationFile=false`，构建成功，0 错误、1 个本次输出警告（log4net NU1902）。最终载荷 SHA-256 `DFCE3CED92BE513DF30A8CEBD31091B97E5D6032ADB7C979443B9D13E2846037`；`SunEyeVision.UI.dll` `061E7EF89F950C9E4314A45556CCF3F0C6149D421F96EEC792C53A3D90427BCC`；`SunEyeVision.Tool.ImageSource.Runtime.dll` `B65D767274BB0397CCF3A66BB30F28851F24F3EAE90D80F2D5CF96F6D2CA6DDD`；`SunEyeVision.Tool.BlobAnalysis.Runtime.dll` `73F0C7980E24BD57F3549D947251935FADF46C1646C6FC32829676FF0F1C55E3`；`SunEyeVision.UI.exe` `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`。验收使用 `Release/SunEyeVision_v1.0.0/SunEyeVision`：执行 ImageSource→Blob 形成图形、文本和结果表；切换自动切换、运行模式、运行全部及图像源缩略图，确认图像更新但上一轮图形、文本和结果表保持；切换“图像源1·输出图像”与 Blob 输出来回确认结果层不丢；重新执行确认结果整体替换；切换节点/方案确认按身份清理。**2026-11-15 图像源输出切换结果图文场景保留修复**：用户复现“图像和当前结果表仍在，但切到图像源1·输出图像后 Blob 图形/文本消失”。全链路追踪确认直接清理点是 `ResultWorkspacePresenter.Present` 在来源切换前无条件销毁 `DisplayScene`；同时来源重绑期间显示描述可能短暂不可用，重绘异常路径又把旧场景清空。已改为输出视图仅替换背景帧，保留结果场景生命周期；新帧回执有效后原子替换图文层，短暂描述重绑失败时保留上一轮场景，正式执行、发布退役、节点/方案切换仍正常清理。UI Release 构建通过，0 错误、5720 个存量警告；无探针。Build payload SHA-256 `E5349F796917489A3D4EF32EE6A04BFBAC76C6275EE010EA250C54B926BA6994`；`SunEyeVision.UI.dll` `061E7EF89F950C9E4314A45556CCF3F0C6149D421F96EEC792C53A3D90427BCC`；`SunEyeVision.Tool.ImageSource.Runtime.dll` `B65D767274BB0397CCF3A66BB30F28851F24F3EAE90D80F2D5CF96F6D2CA6DDD`；`SunEyeVision.Tool.BlobAnalysis.Runtime.dll` `73F0C7980E24BD57F3549D947251935FADF46C1646C6FC32829676FF0F1C55E3`；`SunEyeVision.UI.exe` `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`。验收：执行 ImageSource→Blob，确认图形/文本/表格；切到“图像源1·输出图像”或其他缩略图，确认图像更新但 Blob 图形/文本/表格仍在；再切回 Blob 输出确认仍在；重新执行确认整体替换；切换节点/方案确认按身份清理。**2026-11-15 自动切换后结果图文层保留修复**：依据用户截图沿“图像源策略提交→DocumentSession.Changed→结果发布→ResultWorkspacePresenter.QueueResultDisplay”核对，确认结果快照和结果表仍在，但节点配置实例/显示版本更新使图形与文本显示层的旧快照被判失效并清除。修复在图像源编辑前同时冻结当前已发布结果的 `ResultDisplayDescriptor`、`ResultDisplayAppearance` 与几何快照；策略提交后的重绘继续使用该冻结显示合同，只更新图像游标，不重算或清空上一轮结果图形/文本。节点、方案或正式执行结果变化时仍通过既有 `ClearRetainedEditorDebugSnapshot` 释放冻结合同并整体替换。UI 定向测试 `ResultPresentationPresenterTests` 38/38 通过；无探针。全量 Release 构建成功，0 错误（本次输出警告 380，均为既有存量警告）。Build payload SHA-256 `0FC9E419F07333489A7A7DA559961C037E448156E785B6A555131F1DAF6DA1A`；`SunEyeVision.UI.dll` `483129CDF47E9F7A2D51A6C1AE2DA3C8ACA233F4DEF083146001BE0377E8C747`；`SunEyeVision.Tool.ImageSource.Runtime.dll` `B65D767274BB0397CCF3A66BB30F28851F24F3EAE90D80F2D5CF96F6D2CA6DDD`；`SunEyeVision.Tool.BlobAnalysis.Runtime.dll` `73F0C7980E24BD57F3549D947251935FADF46C1646C6FC32829676FF0F1C55E3`；`SunEyeVision.UI.exe` `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`。验收：执行 ImageSource→Blob 形成图形/文本/结果表；点击自动切换开关、运行模式、运行全部和缩略图切换，确认图像更新但上一轮 Blob 图形、文本、结果表不清空；修改 Blob 参数/ROI 不执行，确认仍保持；重新执行确认图形/文本/表整体替换；切换节点/方案或关闭重开确认按身份边界清理/恢复。**2026-11-15 ImageSource/结果状态边界重构首批**：依据 VM `ModuleResultView`/`RenderControlBase` 对照证据，确认自动切换、运行模式、缩略图游标属于图像源配置/显示状态，不能触发结果发布清空；上次执行结果由结果视图独立持有，直到下一次执行或节点/方案身份变化才替换。已在 ImageSource 提交前续租当前完整结果快照，并在策略提交通知窗口跳过 `RefreshFormalPublishedResult`/结果清空；ImageSource 的所有接受入口统一保留结果层（包括自动切换、运行模式、运行勾选和显式缩略图选择），重新执行才替换结果发布。无探针全量 Release 构建成功，0 个错误、366 个警告。Build payload SHA-256 `BF07883658DBF283C2EC740C469FCBC5372BE69B59A8E29E40CD9FA589F5848A`；`SunEyeVision.UI.dll` `EE9F6840111840936782787C8CDB7D742BC499E327DD0C6857B5FE735877E3D5`；`SunEyeVision.Tool.ImageSource.Runtime.dll` `B65D767274BB0397CCF3A66BB30F28851F24F3EAE90D80F2D5CF96F6D2CA6DDD`；`SunEyeVision.Tool.BlobAnalysis.Runtime.dll` `73F0C7980E24BD57F3549D947251935FADF46C1646C6FC32829676FF0F1C55E3`。ImageSource Runtime 定向测试仍为 39/45，6 条 `Missing validation root` 属既有夹具初始化失败。人工验收：执行 ImageSource→Blob 一次；切换自动切换、运行模式、运行勾选和缩略图，确认图像与 Blob 图形/文本/当前结果表保持；修改 Blob 参数或 ROI 后不执行，确认上次结果仍保持；重新执行后确认结果和文本整体替换；切换节点/方案或关闭重开时确认按身份边界清理并重建。**2026-11-15 自动切换提交在途刷新修复正式封签**：探针已删除。正式修复在文档变更观察者收到图像源策略提交时识别 `ImageInputSource.IsAcceptingEdit`，跳过接纳窗口内的 `RefreshFormalPublishedResult` 和结果显示清空，待图像源接纳回调完成后再按策略判断是否刷新。无探针 Release 构建成功，0 个错误、366 个警告。载荷清单 SHA-256 `082CD1A835353DC559DBFF7880D9E511C07DB36991832B312C3C8BF75FFE3B6C`，`SunEyeVision.UI.dll` `FCA7B78EF2C9F4040660346179F495BF66BE9FA69D3DE5EBB3C6CB92794D89AE`。验收：执行图像源/Blob后切换自动切换开关，确认图像、结果图形、文本和结果表不清空；再执行一次确认策略仍生效。
**2026-11-15 自动切换保持显示修复最终构建**：用户关闭程序后重新完成全量 Release 构建，成功，0 个错误、366 个警告。自动切换开关的显示保留凭证修复已进入正式载荷。载荷清单 SHA-256 `55783749C2A1FC43EE8D2A3F49C0609503786446B56B94047D819D65D90C1F39`，`SunEyeVision.UI.dll` `69386A094BE8289CB0107692632C3D0408674487DBAE014E1A9E9C57EE8C581D`。验收使用该 Release：执行并显示结果后切换自动切换开关，确认图像、结果图形、文本和结果表保持显示。
**2026-11-15 自动切换保持显示修复构建封签**：用户确认程序已关闭后，完整 Release 构建成功，0 个错误、60 个本次输出警告。自动切换策略提交的显示保留凭证已允许本次 `EditVersion` 单次递增，避免切换开关把当前图像和结果层清空。载荷清单 SHA-256 `26DFE87CB5733D44C43E73FCCDDAD671C886ADEA8C8AD463FE8EF78E56730C40`，`SunEyeVision.UI.dll` `CEB1C9195F37BBE0515853A110BC81C7E43243A88C39F69CFCF9C4129BB43171`。需人工验收：在已有结果显示状态下切换图像源自动切换开关，确认当前图像、结果图形、文本和结果表不被清空。
**2026-11-15 本轮人工验收通过**：用户确认当前 Release 下结果行与 Blob 图形高亮、图像源缩略图选中、右上角图像来源名称格式、Blob 帮助页以及历史结果中文 Blob 特征记录均符合预期。此前帮助页只读绑定异常和历史记录中的 `Module Status/BlobInfo` 差异已纳入当前实现。当前 Release 载荷以本文件上一条封签为准。
**2026-11-15 Blob 历史结果格式修复正式构建**：用户对照原厂截图确认历史记录差异来自 Blob 记录生产端。已移除 `Module Status` 汇总记录，改用原厂中文逐 Blob 记录格式 `Blob信息{编号}:面积...,周长...,质心X...,质心Y...,角度...`。程序关闭后重新完成全量 Release 构建，成功，0 个错误、1 个本次输出警告。载荷清单 SHA-256 `1EFD32857071E531409E257240BB2A18F74D0A7982BF2C67ADCFC3F35080AB43`，`SunEyeVision.Tool.BlobAnalysis.Runtime.dll` `73F0C7980E24BD57F3549D947251935FADF46C1646C6FC32829676FF0F1C55E3`，`SunEyeVision.UI.dll` `E362A7FE498F9399877B1D492DF92BDE42DDFA049C182B3A05B1B75FE72A6F17`。验收需重新执行 Blob 后打开历史结果，确认不再出现 `Module Status`，且记录显示中文 Blob 特征行。
**2026-11-15 帮助页绑定启动异常修复**：人工启动发现 `ResultHelpContent` 是只读计算属性，而 `ResultWorkspaceShell.HelpContent` 默认双向绑定，WPF 尝试回写只读属性并抛出 `无法对 ResultHelpContent 进行 TwoWay 或 OneWayToSource 绑定`。已将帮助绑定明确设为 `OneWay`，不再在启动阶段产生 UI 线程异常。全量 Release 构建成功，0 个错误、366 个警告。载荷清单 SHA-256 `AA1A11445D3FFC1C002B100D093CEF200A8F4615D06F52CBF1C3353505CBC7DC`，`SunEyeVision.UI.dll` `E362A7FE498F9399877B1D492DF92BDE42DDFA049C182B3A05B1B75FE72A6F17`。未新增探针文件；需用该 Release 重新启动并确认主界面无绑定异常、Blob 帮助页正常显示。
**2026-11-15 结果工作区工具对应内容与来源下拉格式修正**：按用户提供的原厂截图核对右上角图像来源下拉。当前额外拼接了工作流/节点序号和 `·`，原厂格式为“节点名.输出名”。已改为 `Blob分析1.显示Blob图像`、`Blob分析1.显示二值化图像`、`图像源1.输出图像` 等格式，未改变来源身份、顺序和选中状态。结果工作区帮助页已接入当前节点帮助内容，Blob 节点显示对应的功能和操作说明，未提供帮助的工具继续显示默认占位。历史结果仍沿当前会话和节点的正式历史读取链展示，不再使用独立探针缓存。刚才只运行了已有结果表单测，没有新增探针文件或探针实现。全量 Release 构建成功，0 个错误、366 个警告。载荷清单 SHA-256 `001683587CD734DC91219F923E6DE8B4C5621CCF55549F8C667FC7212C836F52`，`SunEyeVision.UI.dll` `5A14139F008DBD401EB4B778F5844C31247FFD7139C324D6D9CDE3924B54F881`。需人工验收 Blob 帮助页、历史结果和右上角下拉名称。
**2026-11-15 结果选中高亮可见性优化**：在保持原厂黄色选中语义 `#FFFF00` 的前提下，将被选中的 Blob 结果矩形和质心线宽提高到至少 3 像素，解决绿色正常结果和复杂图像背景下选中态不明显的问题。全量 Release 构建通过，0 个错误、366 个警告。当前载荷清单 SHA-256 `B2C06AFBCBEF449AAE9279DE29A1C1E296E5B8688FD6C533039AA07787A8CA63`，`SunEyeVision.UI.dll` `EB2711423F820F5342F33CEBB0A204037AAF2DF41E638E5D707E7EEAC4BEA313`，`SunEyeVision.Plugin.Infrastructure.dll` `CC925871CC2B2E713BA42DCE12C6D1CF17647513ECD6519B3D2AB33075F8B917`。需用该 Release 人工确认选中行对应图形使用黄色粗线并随行切换。
**2026-11-15 当前结果行与图形高亮真实断点修复**：用户再次复现后，通过现有结果表选择探针确认 `DeclaredResultTable` 能发出正确的 `element-id` 和几何目标，单测 `Highlight_borrows_only_the_selected_row_and_rejects_replaced_publications` 通过。继续追到宿主事件包装发现真实断点在 `DesktopToolPresentation.ResultLease.SelectionHighlightChanged`：包装器把内部 `BlobResultView` 作为 sender 透传，而 `MainWindowViewModel.OnDeclaredSelectionHighlightChanged` 按当前 `ResultLease` 身份校验，导致所有行选中事件被丢弃，`ResultWorkspacePresenter` 从未收到选择。已改为包装器以自身 `ResultLease` 作为 sender，再进入结果工作区高亮链。全量 Release 构建通过，0 个错误、367 个警告。正式载荷清单 SHA-256 `B10C6D5F3F5EB65A86D3AA28AC44D5560E47340137A295783E98C5D993AAE9FB`。`SunEyeVision.UI.dll` `F9C1BA9CBEB8FBE2AE9E858C82B0AE1BF4DB86A45F8B98093D943C6E2D2710E7`，`SunEyeVision.Plugin.Infrastructure.dll` `CC925871CC2B2E713BA42DCE12C6D1CF17647513ECD6519B3D2AB33075F8B917`，`SunEyeVision.Tool.BlobAnalysis.Wpf.dll` `240F4975F5682EBDE29FC76E4CEACCB867527BD81FA95D050FAEDB57C5045D1F`，`SunEyeVision.Plugin.Wpf.dll` `74957CC0A7DE21140A695CDF9E464041E14CDA29C977EFB41D27B7E245A41840`，`SunEyeVision.UI.exe` `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`。未完成实机人工复验，下一步使用该 Release 点击当前结果行确认黄色高亮与行切换联动。
**2026-11-15 当前结果图形高亮第二轮修复与链路探针结论**：用户人工复现确认结果表选中后图形仍保持绿色。沿 `DeclaredResultTable.OnSelectionChanged → MainWindowViewModel.OnDeclaredSelectionHighlightChanged → ResultWorkspacePresenter.Highlight → QueueResultDisplay → RefreshResultDisplayCore` 追踪，已确认第一轮修复仍在显示重绘阶段再次用 `PublicationStamp` 等值判断丢弃已通过当前性校验的 `_sceneSelection`。本轮取消该重复门槛，并保留结果表选择事件后的同步几何覆盖层，避免异步重绘未及时应用时没有即时高亮。全量 Release 构建通过，0 个错误、366 个警告。当前载荷清单 SHA-256 `D109D65625D50351178ACE713EC80C109460E5583560DC13D469BF8D7741B7A6`。关键程序集：`SunEyeVision.UI.dll` `F9C1BA9CBEB8FBE2AE9E858C82B0AE1BF4DB86A45F8B98093D943C6E2D2710E7`，`SunEyeVision.Tool.BlobAnalysis.Wpf.dll` `240F4975F5682EBDE29FC76E4CEACCB867527BD81FA95D050FAEDB57C5045D1F`，`SunEyeVision.Plugin.Wpf.dll` `74957CC0A7DE21140A695CDF9E464041E14CDA29C977EFB41D27B7E245A41840`，`SunEyeVision.UI.exe` `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`。未运行自动化测试，需人工点击当前结果表行确认对应 Blob 矩形变为黄色或同步选中覆盖色，并确认切换另一行后高亮跟随。
**2026-11-15 两条动作入口修复正式 Release 构建**：按原厂证据沿完整动作入口复核并完成两处集中修复。其一，工作流先执行、随后才选中节点时，节点选择会消费当前会话仍有效的图像读取回执，使 `ImageInputSource.CurrentIndex` 与图像源缩略图 `SelectedIndex` 同步。其二，当前结果表行的有效 `element-id` 不再被结果显示投影重绑或帧差异错误丢弃，显示层恢复后继续应用对应 Blob 图形选中颜色。全量命令 `dotnet build-server shutdown; dotnet build SunEyeVision.slnx -c Release --no-restore -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GenerateDocumentationFile=false` 已通过，0 个错误、60 个本次输出警告。Build payload `2D65275BE48D77ADDCC9E420CEB2384924B5AAD5DC468A50196D3A78D8EE5906`。正式载荷目录 `Release/SunEyeVision_v1.0.0/SunEyeVision`：`SunEyeVision.UI.dll` SHA-256 `4EAE3E7D58F8EFE4E79AACED1F70CC7737BFB65AE316B00383E4D03757CF9842`，`SunEyeVision.Tool.BlobAnalysis.Wpf.dll` `240F4975F5682EBDE29FC76E4CEACCB867527BD81FA95D050FAEDB57C5045D1F`，`SunEyeVision.Plugin.Wpf.dll` `74957CC0A7DE21140A695CDF9E464041E14CDA29C977EFB41D27B7E245A41840`，`SunEyeVision.UI.exe` `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`。未运行自动化测试，以下两条仍需人工验收。
**2026-11-15 两条动作入口链统一追溯**：按用户要求从动作入口逆推而不是只补控件状态。链一为“工作流执行按钮→RunFormalWorkflowsAsync→ImageSourceHostInputFactory 发布完成读取回执→RefreshFormalImageReadReceipts→ImageSourceProjectionBinding.TryPresentCompletedRead→ImageInputSource.CurrentIndex→缩略图 SelectedIndex”，已补节点后选时消费未处理的当前代回执。链二为“当前结果表行 SelectionChanged→DeclaredResultTable.ResultSelection→BlobResultView→MainWindowViewModel.ResultWorkspaceSelectionChanged→ResultWorkspacePresenter.Highlight→结果显示层 selectedId/选中颜色”，已取消显示配置重绑期间对有效 element-id 的错误丢弃。源码链已完成，正式构建因用户重新打开程序被 `SunEyeVision.UI.exe` 文件锁阻断，待关闭后重建。**2026-11-15 当前结果表选中高亮第二轮修正与 Release 构建**：继续沿 VM/本方链路复核后确认，结果表的 `element-id` 已由 `DeclaredResultTable` 生成并通过 `BlobResultView → MainWindowViewModel → ResultWorkspacePresenter` 传递，但 `ResultWorkspacePresenter.Highlight` 又以一次可替换的结果显示配置回读作为是否接受选中身份的门槛。编辑器重绑或结果显示投影短暂不可用时，该回读返回空，选中身份被丢弃，后续显示层自然不使用选中颜色。已改为同一结果发布内只要 `element-id` 有效就保留场景选中状态，显示配置恢复后由渲染层应用 Blob 选中颜色。全量 Release 构建通过，0 错误、366 个本次输出警告。Build payload `CFD20A735B53923320E5CABF9E8B6664F237AE0B68610A2C779CA97B67AE8C93`。载荷：`SunEyeVision.UI.dll` SHA-256 `B538F37057F40DEBAA702C4E0717DED74D00EC4839C723392F0AD80084BA62D1`，`SunEyeVision.Tool.BlobAnalysis.Wpf.dll` `240F4975F5682EBDE29FC76E4CEACCB867527BD81FA95D050FAEDB57C5045D1F`，`SunEyeVision.Plugin.Wpf.dll` `74957CC0A7DE21140A695CDF9E464041E14CDA29C977EFB41D27B7E245A41840`，`SunEyeVision.UI.exe` `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`。未运行自动化测试。**2026-11-15 缩略图选中态修复正式 Release 构建**：用户关闭程序后解除正式载荷锁定，重新执行全量 `dotnet build-server shutdown` 与 `dotnet build SunEyeVision.slnx -c Release --no-restore -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GenerateDocumentationFile=false`，构建成功，0 个错误、60 个本次输出警告。Build payload `420761028F3F8B31B6FF948BF426D5EB89DB8FD0A380E40FEDFDAEA31060E3B3`。正式载荷：`SunEyeVision.UI.dll` SHA-256 `92A42C15FE5A06CE5B48594A73059A139A2369AB3F73989BBAF6BC79873DA609`，`SunEyeVision.Tool.BlobAnalysis.Wpf.dll` `240F4975F5682EBDE29FC76E4CEACCB867527BD81FA95D050FAEDB57C5045D1F`，`SunEyeVision.Plugin.Wpf.dll` `74957CC0A7DE21140A695CDF9E464041E14CDA29C977EFB41D27B7E245A41840`，`SunEyeVision.UI.exe` `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`。未运行自动化测试。人工验收使用该 Release 程序：打开方案后执行工作流，确认图像源缩略图对应当前输入项显示橙色选中框，再切换另一缩略图确认选中框和显示图像同步，重新执行后仍保持当前项。**2026-11-15 工作流执行后图像源缩略图选中态**：用户提供 VM 原厂截图，原厂图像源列表的当前缩略图有橙色选中边框。逆向源码 `ImageListPanel.xaml` 明确 `ListBox.SelectedIndex` 双向绑定 `CurSelectedIndex`，`lst_SelectionChanged` 写入当前图像并执行。当前实现对照发现 `ResultWorkspacePresenter.ResolveInputChoice` 在单图模式直接返回 `null`，导致输入缩略图有数据但 `ResultWorkspaceShell.SelectedInputItem` 不回写，执行完成刷新后没有选中边框。已改为单图和双图都按当前输入键、主输入键或首个输入源恢复 `SelectedInputItem`，保留双图关联输入行为。当前源码修复已完成，但用户程序仍在占用正式 Release 的 `SunEyeVision.UI.exe`，本次全量 Release 构建被文件锁阻断（MSB3021/MSB3027，8 个错误），未强制结束用户进程。待用户关闭程序后重新执行全量 Release 构建，再验收“执行成功→对应缩略图橙色选中→切换缩略图仍同步”。**2026-11-15 Blob 当前结果行选中高亮修正**：复核本方完整链路确认结果表行选中已通过 `DeclaredResultTable.SelectionHighlightChanged`、主窗口 `ResultWorkspaceSelectionChanged` 到 `ResultWorkspacePresenter.Highlight`，Blob 显示声明也已有 `element-id`、旋转矩形与选中颜色。缺口在结果显示投影层：`selectedId` 只有在选中几何的 `ImageFrame/CoordinateFrame` 与当前视口回执完全相等时才接受行 ID。结果区域来源在帧转换、派生显示或坐标重投影后可能携带源帧，导致行选中事件有效但图形层把 selectedId 清空。已按发布结果身份与行 `element-id` 修正为同一 publication 下直接使用选中 ID，几何 targets 仅负责叠加高亮，不再决定是否接受选中。全量 Release 构建通过，0 错误、366 个本次增量输出警告，Build payload `D4872FA2042F7A15C7DA340305FD4ECDAC99EA0928C38C754B981951EA9FB3A6`。当前正式载荷哈希：`SunEyeVision.UI.dll` `1276E41AC543580051B00E092172B01B6FE71C50341D94C2BE76D45E94334EE8`，`SunEyeVision.Tool.BlobAnalysis.Wpf.dll` `240F4975F5682EBDE29FC76E4CEACCB867527BD81FA95D050FAEDB57C5045D1F`，`SunEyeVision.Plugin.Wpf.dll` `74957CC0A7DE21140A695CDF9E464041E14CDA29C977EFB41D27B7E245A41840`，`SunEyeVision.UI.exe` `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`。按用户要求未运行自动化测试，待人工确认点击当前结果表任意 Blob 行后对应矩形/质心变为选中颜色。**2026-11-15 项目级证据门槛与 ROI stale 回执保护**：用户明确要求该规则适用于整个软件开发与优化，不再重复提醒。后续所有设计和修复必须先核对原厂证据、当前实现差异、完整生命周期和验收出口，再实施。针对用户提供的 `NativeRoiSession.Capture` 未处理异常堆栈，现有接纳回执在编辑期间遇到图像/范围换代时会把可恢复的 stale 回执当作违反合同并抛出，导致 UI 线程异常。对照当前 ROI 编辑租约和换代边界，已在创建/替换接纳发布前识别范围、物理帧或版本倒退，取消本次候选并保留当前会话，不再向 UI 抛出该类可恢复异常。另依据 VM 原始组合摘录 `VM-Blob组装与输入组合原件摘录-20261110.xml` 中 `SelectWay` 的 `CurValue=0`、`DefaultValue=0` 与三项枚举证据，修正 Blob 位置修正模式投影：可选输入未设置时仍投影默认 0，避免启用位置修正后三个单选项全部失去选中态。全量 Release 构建通过，0 错误、5679 个存量警告，Build payload `BA98B29C939B72512421AFD4A5844370BFC03D162C4E718E8AAE9C8C7C78E67A`。正式载荷 `Release/SunEyeVision_v1.0.0/SunEyeVision`：`SunEyeVision.UI.dll` SHA-256 `5B0FCD23A074DDCA722D1FBDFDB9D96F1A89535458530100DEADA2F05C0587A3`，`SunEyeVision.Tool.BlobAnalysis.Wpf.dll` SHA-256 `240F4975F5682EBDE29FC76E4CEACCB867527BD81FA95D050FAEDB57C5045D1F`，`SunEyeVision.Plugin.Wpf.dll` SHA-256 `74957CC0A7DE21140A695CDF9E464041E14CDA29C977EFB41D27B7E245A41840`，`SunEyeVision.UI.exe` SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`。按用户要求未运行自动化测试，仍需使用该正式载荷人工核对三项单选可切换、stale ROI 操作不再弹未处理异常。**2026-11-14 执行完成后 ROI 编辑层补链**：用户人工验收确认运行后只剩 Blob/检测区域结果图形，ROI 没有橙色控制点且无法命中。完整调用链复核发现，ROI 帧通知只依赖结果工作区计划是否换代，执行轮次保持同一输入图时该路径会被 `DisplayUnchanged` 跳过。已在调试执行完成事件接入 VM 对应的执行后 ROI 更新，在视口 `DispatcherPriority.Loaded` 阶段单独触发 `NotifyRoiFrameAvailabilityChanged`，让 `BlobLocalRoiOwner` 重新借帧并安装编辑 attachment，同时保留结果显示层。用户当前程序占用 Release DLL 时构建被阻断，程序关闭后已执行 `dotnet build-server shutdown` 并完成全量 Release 构建，0 错误，Build payload `82240F024C8FE68FFEADC4A62821D0EB60A9A0102A4195702A0B3A1696BEE584`。未运行自动化测试，待用新载荷复验结果层与 ROI 交互层同时存在。

**2026-11-14 Release 载荷核验**：当前正式载荷中的 `SunEyeVision.Tool.BlobAnalysis.Wpf.dll` 生成时间 `13:18:09`、SHA-256 `3678F84A6964ED0DE672EFAD7630D565667B02CCEC9BE4287A3AF0487AF215FC`；`SunEyeVision.UI.dll` 生成时间 `13:18:18`、SHA-256 `126EA8778739A2E184C69FDCB5465B58F21D8A0E744C5DA9DD6AE6333DB9B70E`。载荷文件与本轮 ROI 竞态修复编译时间一致，未运行测试。

**2026-11-14 ROI 异常日志复核**：修复后的正式日志没有新增 `ROI编辑会话与实际视口的物理帧、坐标或尺寸不一致` 错误；现存两组 ERROR 均来自 00:44:02 的历史运行记录，位于本次重试修复之前。该结果只能说明当前日志未再出现同类异常，不能替代用户对形状命中和运行重投影的人工确认。

**2026-11-14 ROI 命中竞态实锤修正**：从正式运行日志 `suneye.log2026-11-14.log` 取得真实异常：用户命中形状按钮时，`NativeRoiFrameLease` 借帧后视口在 `BeginRoiEditing` 前完成换代，导致物理帧/坐标校验抛出异常并中断交互。沿 `BlobLocalRoiOwner.Activate → NativeRoiFrameLease.BeginEditing → NativeResultViewport.BeginRoiEditing` 对照 VM 换代重投影语义，已在 `ActivateCore` 仅针对帧或会话已失效的异常退役旧帧，并在 `Activate` 重新借当前视口帧后限次重试；真正的参数错误仍继续抛出。全量 Release 构建通过，0 错误，Build payload `2B2209C30B6A499E0B57924246D0920888D6ED9F56387EA510D6D906723218C4`，正式程序生成时间 `2026-11-14 13:18:18`，SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`。未运行自动化测试，待人工复验命中形状、运行后重投影和关闭调试结果。

**2026-11-14 Release 启动链运行证据**：一次正式载荷启动记录已写入 `C:\Users\Administrator\AppData\Local\SunEyeVision\Logs\suneye.log2026-11-14.log`。日志显示运行身份来自 `E:\SunEyeVision_V2\Release\SunEyeVision_v1.0.0\SunEyeVision\SunEyeVision.UI.exe`，完成插件目录、服务、方案管理器和工作区装配；`MainWindow.Activated` 记录可见最大化窗口，ImageSource 节点绑定本地图像 12 张，随后 Blob 参数视图完成基本参数页装配。CUA 当前无法列出该 WPF 窗口，不能据此替代用户人工交互验收；启动链本身已有运行证据，ROI/结果/保存链仍未验收。

**2026-11-14 正式 Release 启动检查观察**：从 `E:\SunEyeVision_V2\Release\SunEyeVision_v1.0.0\SunEyeVision\SunEyeVision.UI.exe` 启动一次后，进程在约 8 秒内保持响应但 `MainWindowHandle=0`、没有可见主窗口，当前 CUA 状态也未列出该窗口；随后已结束该进程，未进入方案或执行交互。该现象暂记为启动环境/起始页可见性待核对，不把它归因于 ROI 链，也不把启动检查当成人工功能通过。

**2026-11-14 完成审计证据矩阵**：现行 HTML 清单新增“当前证据等级”，将 ImageSource→Blob 输入、运行后 ROI 可编辑、检测区域结果层、调试关闭结果延续、保存重开/取消关闭/资源释放分别标为源码闭合或待人工，并写明每项所需的端到端证据。这样不会把构建、静态调用图或局部截图误记为完整生态链通过。

**2026-11-14 保留快照身份门槛修正后构建**：修正调试快照与正式结果共用同一 `DocumentSession.ResultOwnerId` 导致的错误拒绝条件。全量 `SunEyeVision.slnx` Release 构建通过，0 个错误，Build payload `13535DB759D3791185F88AEDFC2138A11B1F3BFD03D9FF6425126392488D129C`；正式程序生成时间 `2026-11-14 13:10:50`，SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`。按用户要求未运行自动化测试，关闭调试窗口后的结果接续仍待人工验收。

**2026-11-14 调试关闭结果断点修正**：继续审计保留快照的身份合同后发现，调试执行与正式执行都由同一 `DocumentSession` owner 生成，`DeclaredOutputSnapshot.Identity.DocumentSessionId` 必然等于 `DocumentSession.ResultOwnerId`。原 `IsRetainedEditorDebugSnapshot` 额外要求两者不相等，导致调试窗口关闭后已保留快照永远被 `PresentSnapshot`、`CaptureCurrentResultDisplay` 和当前性判断拒绝。已删除该错误门槛，保留快照改按对象身份、会话、节点和流程作用域校验；快照来源只由调试完成事件写入，正式结果替换/节点切换/方案关闭仍会清理租约。待 Release 构建后人工核对关闭调试窗口结果延续。

**2026-11-14 全入口静态消费者审计**：逐项复查 `ResultWorkspacePresenter`、`BlobResultGeometry`、`BlobResultProjection`、`BlobDisplayUi`、`BlobLocalRoiOwner`、`NativeRoiAttachment` 与主窗口调试/正式结果发布路径。确认检测区域、扇环、屏蔽区均由同一 `ResultGeometrySnapshot` 进入结果场景层，ROI 编辑层经独立 `NativeRoiFrameLease` 进入 `NativeRoiSession`；结果下拉、双图切换、参数窗口页签、运行刷新和调试关闭均已有消费者通知。没有发现可以凭静态证据安全增加的第二套渲染或自动切源逻辑，因此本轮未添加猜测性补丁。缺口继续保持为正式 Release 的端到端人工证据，而不是用局部源码命中替代。

**2026-11-14 全入口闭链批次最新构建**：沿“调试执行完成 → 结果快照保留租约 → 图像结果/Blob 结果层 → 可编辑 ROI 借帧 → 调试窗口关闭 → 正式结果替换/节点切换/方案关闭释放”完整链路复查后，全量 `SunEyeVision.slnx` Release 构建通过，0 个错误。最新 Build payload `5E79580B07EFF9D729DA314715BC2BE2297E8A11B3EBF80E0769CF09F72763B4`，正式程序生成时间 `2026-11-14 13:00:53`，SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`。本批没有运行自动化测试，构建只证明源码和正式载荷一致；ROI 可编辑、检测区域结果显示、调试窗口关闭后的结果保留、保存重开和资源释放仍由用户统一人工验收。`anti-flicker-wip.patch` 仅保留为历史参考，不属于正式载荷。

**2026-11-14 最终人工验收入口固定**：本批正式程序为 `E:\SunEyeVision_V2\Release\SunEyeVision_v1.0.0\SunEyeVision\SunEyeVision.UI.exe`，生成时间 `2026-11-14 12:12:18`，SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`。后续人工验收必须使用该 Release 目录程序，不使用旧 C 盘目录或历史载荷。

**2026-11-14 ROI 运行后形状丢失根因修复**：定位到参数面板运行刷新期间，ROI 控件经历 `Unloaded/Visible=false` 后 `RetireFrame()` 清空交互会话和编辑器绑定；恢复可见时原有预览队列不会在本地图像 ROI 模式重新建立交互会话，最终留下 `Bind(null)`，导致运行后形状不可见且再次绘制无会话。依据 VM 的 `SetRoiVisible`/`UpdateROI` 恢复语义，在 `BlobLocalRoiOwner.Preview.cs` 增加可取消的 `DispatcherPriority.Loaded` 阶段 `RefreshFrame` 重建，加载/恢复可见时补建，卸载/隐藏/Dispose 时取消，未新增显示刷新到 ROI 的跨路径通知，避免已实锤的反馈死循环。UI 项目 Release 构建通过，0 个错误、5655 个存量警告；本轮按用户要求不运行自动化测试。待用户在正式 Release 程序中人工验收“绘制 ROI→运行→形状仍在→再次绘制”。

**2026-11-14 运行后 ROI 可见但不可命中根因补证**：用户进一步确认形状仍显示但不能再次命中编辑。对照本方 `NativeResultViewport` 与原厂 `ImageViewBox.ChangeHitTestVisible`（`ROIVisible && !IsStateForDrawROI`）确认：结果视口初始化把 `ROIHitTestVisible` 固定为 `false`，新建 `NativeRoiAttachment` 时只装载 ROI 列表，没有恢复可编辑命中门，故结果层可见而 ROI 层不可命中。已在可编辑 attachment 初始化时按当前可见/绘制状态恢复 `ROIHitTestVisible`，退出 attachment 时恢复只读状态；不改变右上角结果显示下拉的结果图形层。UI 构建首次因正在运行的 SunEyeVision 进程占用 `Release\...\SunEyeVision.Plugin.Wpf.dll` 失败，等待用户关闭程序后重建部署。用户新截图同时作为结果显示层与 ROI 编辑层分离的原厂证据，原厂下拉条目是 Blob/二值化/掩膜等结果源，不能作为 ROI 编辑命中依据。

**2026-11-14 结果显示标题重复根因补证**：用户截图中结果显示设置出现两行“Blob”。`BlobResultDisplay.Build` 对质心组使用 `DialogGroup=display.centroids`，但 `DialogTitle` 映射未包含 `Centroids`，命中默认标题 `Blob`；已补为“质心”。这只修正显示标题，不改变结果数据或绘制链。用户同时报告“检测区域”设置存在但图像区只见扇环，当前继续区分 Blob 结果矩形、检测区域 ROI 与可编辑 ROI 三层，待当前结果快照确认缺失层后再改。

**2026-11-14 本轮修复构建封签**：用户关闭 SunEyeVision 后，先执行 `dotnet build-server shutdown` 释放残留编译服务，再完成 UI Release 构建和全量 `dotnet build SunEyeVision.slnx -c Release --no-restore -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GenerateDocumentationFile=false`，均 0 个错误。全量 Build payload `E94CD2D119C085390568DD5051D29D9D65B73CAF540D082F84683ACFA0297641`，正式程序生成时间 `2026-11-14 12:31:55`，SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`。本轮未运行测试，等待用户使用该 Release 程序人工验收三条链路：运行后 ROI 可命中编辑、结果检测区域显示、关闭调试窗口后 ROI/结果不丢。

**2026-11-14 图像结果入口触发 ROI 编辑层**：用户补充原厂交互语义：形状按钮先选中，点击“图像结果”入口后才显示当前输入图上的可编辑 ROI。现已在 `ResultWorkspaceShell.SelectedResultTabIndex` 增加 `ResultTabSelectionChanged`，由 `ResultWorkspacePresenter` 转发 `NotifyRoiFrameAvailabilityChanged`，让 Blob ROI owner 在图像结果入口切换后重新借用当前输入帧并安装编辑层。该变更只触发 ROI 生命周期恢复，不改变结果图形层或图像来源选择。

**2026-11-14 交付状态纠正**：前述“完整生态链清单已落地”和 Release 构建只能证明文档覆盖与代码可编译，不能证明 VM 每个操作入口、交互状态、结果投影、关闭恢复和资源生命周期已经闭环。用户实机仍报告形状按钮选中后必须点击图像入口才出现可编辑图形，说明 ROI 生命周期合同尚未完成；检测区域结果显示和调试关闭后的保持也尚未取得端到端实证。本任务恢复为未闭口状态，后续按 VM 完整操作链逐项取证、实施和统一验收，不再用清单、局部构建或单点截图宣称完成。

**2026-11-14 全入口全链路追溯规则**：用户明确要求所有实现入口都必须沿完整生态链追溯分析和优化。入口只作为调用图起点，不能作为交付边界。每个入口必须继续追踪创建者、状态源、全部消费者、图像/数据身份、同步与异步通知、渲染层、执行快照、持久化、取消关闭、资源所有权和失效路径，并以同一 VM 操作的端到端证据完成验收。任何只修改局部入口、只通过构建或只通过局部测试的结果均不得标记为功能完成。

**2026-11-14 调试结果关闭后丢失的跨链断点修复**：追踪 `RuntimeToolEditorWindow.ToolExecutionCompleted` 的全部消费者发现，调试执行完成事件没有接入主窗口结果发布链。结果仅存于 `ProductionEditorDebug.CurrentSnapshot`，关闭时 `RetireAsync` 释放快照，`RefreshFormalPublishedResult` 只能恢复旧的正式发布，因此调试运行产生的 ROI/检测区域结果会消失。已接入主窗口保留链：执行完成 → `DeclaredOutputSnapshot.Retain` → 主工作区结果发布/图像来源捕获 → 调试关闭后继续使用保留快照；节点/会话不匹配时由当前性校验拒绝。该修复尚未完成人工运行验证，需与 ROI 编辑层、结果几何和关闭释放一起验收。

**2026-11-14 调试结果保留租约释放补齐**：对上一条保留链做反向生命周期审计，补齐方案会话切换和主窗口退出路径的 `ClearRetainedEditorDebugSnapshot`，避免保留快照租约跨文档或跨主窗口泄漏。该项已通过 UI Release 构建，仍需与关闭窗口后的结果恢复一起人工验收。

**2026-11-14 当前 UI Release 产物**：本轮快照保留与释放修复构建通过，0 个错误。正式程序生成时间 `2026-11-14 12:50:18`，SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`。未运行自动化测试，当前仅具备构建证据，未具备 VM 端到端人工验收证据。

**2026-11-14 保留快照随节点身份切换释放**：继续沿节点选择和删除路径追踪，补齐 `SetSelectedNodeIdentity` 中的保留快照清理，避免调试结果租约在节点切换后继续占用资源。UI Release 构建 0 个错误，未运行测试，仍待人工验证关闭恢复和跨节点释放。

**2026-11-14 全量 Release 封签**：主窗口结果保留链和节点切换释放补齐后，全量 `SunEyeVision.slnx` Release 构建通过，0 个错误。Build payload `B236DF0471AFDB06F6DF8D3CBFC2B10E45EB334765CDEAE048CAA77A65616167`。全量构建只证明代码和载荷一致，不替代 ROI、结果显示、调试关闭、保存重开和资源释放的人工 VM 验收。

**2026-11-14 正式结果替换规则补齐**：保留调试快照只服务于关闭调试后的结果延续；当同一节点收到新的正式运行结果时，`FormalResultAvailable` 先释放保留调试快照，再刷新正式发布，避免旧调试结果遮住新执行轮次。UI Release 构建 0 个错误，Build payload `CB95A0A76FB3EE78EB0CA73B07B5DC59C92727AB7AD1FA952525643752451977`。

**2026-11-14 持久化静态链核对**：`DocumentSession.CaptureForSave/Save/SaveAsCore` 先执行 `AcceptEditorsForSave`，再由 `SolutionDocumentWriter` 捕获节点配置字段、显示字段、选择来源和 `DisplayOverlays`；Blob ROI 作为 `input.roi.local` 的 `RecordValue` 配置字段由同一字段快照写入。打开时 `DocumentSession.FromPersistenceCandidate` 按节点配置恢复，并重新执行声明指纹与绑定校验。该链具备源码证据，保存重开后的真实 ROI 重投影和运行结果仍未人工验收。

**2026-11-14 VM 原生模块导出边界补证**：REA 对本机 `ImageSourceModule.dll` 和 `IMVSBlobFindModu.dll` 完成 PE export inventory。ImageSource 原生入口明确包含目录监听 `Add_WatchSubFolder/Del_WatchSubFolder`、文件夹初始化/变化处理、文件枚举排序、`SetImageOutput`、`SetImageOutputMono8`、`StitchImageOutput`、`Process`；Blob 原生入口明确包含 `Process`、`ProcessAlg`、`ProcessOutput`、`LimitJudge`、`ResetMember`、`SetParam`。这补齐了托管包装层以下的原生边界证据，但导出表不能证明参数布局和运行时顺序，未据此猜测代码。证据已追加到 `docs/collaboration/evidence/VM原厂本地图像与ROI刷新逆向取证-20261114.json`。

**2026-11-14 全量 Release 构建封签**：首次构建被残留 MSBuild/VBCSCompiler 和输出文件占用导致的 UnauthorizedAccessException 阻断，执行 `dotnet build-server shutdown` 后按同一命令重建成功。`dotnet build SunEyeVision.slnx -c Release --no-restore -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GenerateDocumentationFile=false` 通过，0 个错误、5750 个存量警告；Blob、ImageSource、UI 与验证载荷均生成，Build payload `533BCB1AF516227ED5548C92B45E63AA96486879BCC605517C7C6CAFC1346D26`。本轮按用户要求不运行测试。

**2026-11-14 VM ImageSource/Blob 结果合同第三轮取证**：继续检查本机原厂 `ImageSourceModuleCs.dll`、`ImageSourceModuleAlgorithm.xml`、`ImageSourceModuleAlgorithmTab.xml`、`ImageSourceModuleDisplay.xml` 和 `IMVSBlobFindModuDisplay.xml`。证据确认 ImageSource 原厂入口包括 `Run`、`SetImagePath`、`SetImageData`、`AddInputImageByPath`、`DeleteInputImageByPath`、`ClearAllInputImage`，结果通过 `ModuResult` 的查询与结果管理器填充，正式输出包含图像、灰度图、当前路径/名称、帧号和 SN。Blob 原厂显示 XML 明确 Blob 矩形、内接矩形、ROI、轮廓点、基准/运行点、文本、结果列表、二值图、Blob 图、掩膜和扇环的映射。已把这些原厂文件摘要追加到 `VM原厂本地图像与ROI刷新逆向取证-20261114.json`。当前没有依据证明需要改 ImageSource/Blob 执行入口，暂不做猜测性改动。

**2026-11-14 第二批 VM 原厂入口取证补齐**：按用户要求继续自行逆向，不只复用已有截图和证据。REA 已检查本机 `ImageSourceModuleControl.dll`（SHA-256 `04a73b135d18641b65b2815a292b795b922cb675122d6555f61947f372958906`、MVID `4298c0d6-ba00-4d57-8925-21ea9618117f`）的 `ImageSourceModuleControl.LocalImageListView`，确认本地图像路径和运行模式从同一个 `AlgorithmTabRoot` 正式参数节点读取，模式下拉写回 `UserStringData[ExecuteType]` 并通知列表面板；同时检查 `IMVSBlobFindModuCs.dll`（SHA-256 `3106af2e9344a97288553bfbbfa86afd81e2384188b452734f56825f63e0a78d`、MVID `1d550689-0379-4822-8b69-8713d2324342`），确认 Blob 输入、ROI 管理、质心/矩形/轮廓/图像结果和结果管理器填充入口。原生算法 DLL 无 CLI 元数据，已明确记为 REA 静态覆盖边界，没有用猜测替代。证据已追加到 `docs/collaboration/evidence/VM原厂本地图像与ROI刷新逆向取证-20261114.json`。当前只继续按这些入口对照实现，不先做无证据设计。

# SunEyeVision_V2 当前任务账本

**2026-11-14 当前阶段范围再次确认**：用户明确要求先闭口本地图像文件/本地文件夹 → BlobAnalysis → 结果显示/ROI/保存重开/取消关闭的完整生态链，相机与 SDK 接入后置。现行清单已增加“按实现入口反向追踪”及“本阶段本地图像闭口入口”两节。当前先沿 `SubscribedImageFolder`、`LocalImageSequenceService`、`ImageSourceHostInputFactory`、`BlobSession`、`ResultWorkspacePresenter`、`BlobLocalRoiOwner`、`DocumentSession.Save/Open/Dispose` 形成证据和回归矩阵，不把相机缺口计入本阶段阻断。用户已明确后续不再逐条跑测试用例，最终由用户统一人工验收，实施以 VM 逆向证据为准直接落代码。

**2026-11-14 VM 原厂第二轮逆向取证并落地运行后 ROI 换代通知**：按用户要求不再只复用既有截图和文档，使用 REA 对本机 `VMControls.WPF.Release.dll`（SHA-256 `1dd76c5157a7d6ec9229a5f59275337312625cbd481cd483ba2b2891ead91332`、MVID `60eb9c1d-902a-4e2f-8266-75e5c188c129`）完成成员/CIL 取证，并用同版本 `VMControls.WPF.dll`、`Apps.XmlParser.dll` 的本机反编译交叉核对。证据文件：`docs/collaboration/evidence/VM原厂本地图像与ROI刷新逆向取证-20261114.json`。原厂确认：运行回调按图像对象变化决定是否重设图像，结果图形独立重建，回调末尾调用 `ModuleSource.UpdateROI()`→`AlgorithmTabRoot.UpdateROI()` 遍历 ROI 选择器重投影；有效显示切换只在空选中时清空，ROI 资格按当前显示图是否属于模块输入图判断。依据该证据，`ResultWorkspacePresenter.Refresh` 现在只在视口真正换代完成后单次调用 `NotifyRoiFrameAvailabilityChanged`，让 `BlobLocalRoiOwner` 重新借当前帧，避免在清空/重建中途借半成品帧。未改变自动切图语义，未进入相机/SDK。用户最终统一手动验收，后续不再逐条跑测试用例。

**2026-11-14 本批源码构建**：`dotnet build src/UI/SunEyeVision.UI.csproj -c Release --no-restore -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GenerateDocumentationFile=false` 通过，0 个错误，正式 Release 载荷已重新封签。仅记录构建结果，不运行自动化测试，等待用户统一手动验收。

**2026-11-14 Blob 质心结果图形链补齐**：依据 VM 结果分发把点形状交给同一结果视图的原厂证据，补齐 `ResultDisplayDescriptor.Centroid`、Blob `centroid` 输出路径和“质心”显示设置，`ResultWorkspacePresenter` 按每个 Blob 的判定颜色绘制点图形。结果矩形、轮廓、质心现在共用同一帧回执和结果图层，未改变算法值或相机链路。本批 UI Release 再构建通过，0 个错误，未运行自动化测试，待用户手动核对结果图中的 Blob 框、轮廓、质心和文本。

**2026-11-14 ImageSource → Blob 完整生态链对照清单已落地**：按用户最终范围重新整理本地 HTML 清单 `docs/09-现行文档/ImageSource-Blob完整生态链对照清单-20261114.html`。清单以完整生产链为主线，覆盖方案/流程/节点操作、ImageSource 本地/文件夹/相机/SDK/拼接/灰度/缓存、Blob 输入/ROI/掩膜/阈值/判定/执行、图像显示五类下拉、图像交互、ROI 子链、保存重开、取消关闭、节点生命周期、后台资源释放和验收矩阵。当前只完成清单文档，没有修改代码，运行后 ROI 图形清空和完整人工验收仍保持未闭口。

**2026-11-14 阻断态形状选中态修复通过 + 运行清空图形新实锤，移交 Codex（交接单 HANDOFF_ROI选中态批次与运行清空图形-20261114.md）**：用户确认两段式通过后报"阻断态点形状按钮样式不变（原厂有选中样式）"。根因：借帧失败→`Bind(null)` 每次重建 `UnboundContext` 且形状 setter 全空。修复：`NativeRoiEditor` owner 增加 `UnboundShape` 单一事实源，`UnboundContext` 实现 INPC 四形状属性 radio 互斥，跨重建保持选中样式；`Bind(session)` 时清除由 session `ActiveDraw` 接管。构建 0 错误已部署，**用户人工验证通过**（跳过自动测试，用户指示）。用户随即新报实锤：**点击运行后可交互图形被清空**（截图：Blob 调试窗口显示图像源1、输入图上圆 ROI，运行后图形消失）——未定位未修，列为 Codex 主任务，初步线索（运行→epoch+1→租约死亡→退役/重建借帧链）已写入交接单。工作区未提交改动仅 `src/Plugin.Wpf/Presenters/Regions/NativeRoiEditor.cs`，接手方先按用途提交固定基线。遗留：下拉"显示X"命名链、16 条存量失败甄别、变量 ROI 显示位（P4）。

**2026-11-14 阻断提示两段式（原厂交互实锤：按钮只选中，落笔才弹框）（1971f83a4，待用户复验）**：用户对照 VM 实机指出设计差异——原厂点形状按钮只选中形状，"无效的绘制操作！"提示在用户**图像窗口落笔**时才弹；本方点按钮立即借帧+弹框。已拆两段：①按钮点击→PrepareInteraction 失败且阻断来自显示选择→置 `DeferInteractionFeedback`，命令路径跳过弹框；②显示视口 `PreviewMouseLeftButtonDown`（仅 `RoiDrawBlockReason` 非空时）经新通道 `NotifyRoiInputViewportClicked`（presenter→主窗口→调试控件→`NativeRoiFrameSource.InputViewportClicked`）送 owner，落笔重试激活：显示已切回则武装，仍阻断才弹原厂提示（`ShowInteractionFeedback` 开放 public——Plugin.Wpf 无对工具/UI 的 InternalsVisibleTo）。正常路径（显示=输入图）不变：按钮点击即武装，拖拽绘制。52 条与基线一致零回归，全量 Release 0 错误已部署。

**2026-11-14 原厂语义终定案：阻断+提示（用户VM实机截图）+ 显示来源按模块序号对齐（8c9fbacbb，待用户复验）**：用户出示 VM 实机截图——显示图不是输入图时点形状按钮，VM 弹"**无效的绘制操作！请检查绘制图像是否为模块的输入图像**"，由用户自行切换显示。一击命中自动切换（5242612b7）据此撤销，改回阻断+原厂文案；EnsureRoiDisplayInput 删除（无消费者不留死代码）。**P1 语义经三轮翻转终定案：阻断+提示**，此前"执行后没法命中"的真凶是崩溃异常（已修 f5a9bf36b）与切回后会话不恢复（已修自动重建），不是缺自动切换。保留底座：回执全等锚定、自动重建、非交互不落离屏视口。另按用户下拉对照截图对齐：显示来源节点按**模块序号**（GlobalIndex）排列（不按名称——拉丁名插中文前）、条目带模块号前缀（"1 图像源1 · 图像"）、掩膜等辅助图**回组内**（撤销挪队尾）。遗留登记：本方下拉存在"显示X"旧本地化命名链（zh-cn.xaml Display Blob Image 键），待定位具体下拉面后对齐；16条存量失败甄别；变量ROI显示位（P4）。52条回归与基线一致零回归，全量 Release 0 错误已部署。

**2026-11-14 绘制一键命中成片实施 + 反馈死循环实锤回滚（5242612b7，待用户复验）**：用户连续反馈"执行后没法重新命中/必须点两次形状按钮""不要逐点手动测试反馈，按 VM UI 交互完整链路逆向优化""测试用例是摆设"。实施转向定案：①恢复 P1 一击命中（4972ba4a2 的"阻断+提示"按用户最新指令废弃）——`BorrowRoiFrame` 交互请求在显示≠输入图时**本调用栈内**完成"切显示（单图临时态/双图输入选择）→同步 Refresh→PushFrame 有界等待呈现（800ms 上限）→同栈借帧"，request/epoch 刷新后重捕获；②**实锤回滚**：曾试"呈现完成通知"形成"显示刷新→ROI重建→编辑事件→再刷新"的 Render 队列反馈死循环，UI 线程冻结（用户实机窗口冻死+测试挂死），已回滚——**显示刷新→ROI 的跨路径通知列为禁区**，呈现等待只能调用栈内有界进行；③非交互借帧对有显示位的输入图不再落离屏视口（离屏会话用户无处可画），变量图像等无显示位来源保留私有呈现（P4 订阅链显示位缺口另批）；④PendingActivate 兜底保留（内联超时后由自动重建补齐）。测试按用户批评重造为行为链断言：`Roi_draw_request_on_non_input_display_switches_display_and_arms_in_one_click` 断言单击命中+显示切换+正式选择不变+武装在可见视口（反射 OutputPane/Viewport/_roiAttachment）+跨刷新存活，通过；夹具加 `Prop<T>` 属性反射助手。EditorDebugSession 52 条 16F/36P 与基线一致零回归；全量 Release 0 错误已部署。待用户复验：①执行后直接点形状按钮单击命中；②切图/切页/关窗不丢形状维持；③Blob 结果图形显示维持。遗留：16 条存量失败甄别、变量 ROI 显示位（P4）。

**2026-11-14 执行后点击绘制报"ROI编辑会话与实际显示标的不一致"根因修复（f5a9bf36b，待用户复验）**：用户实机截图+堆栈实锤：执行后点击绘制按钮抛 `InvalidOperationException`（NativeResultViewport.BeginRoiEditing:35）。根因：`NativeResultFrameReceipt` 是 record，相等含 OwnerId/Epoch/Frame/Coordinates，视口每次重绑定（执行/刷新 BindImage）epoch+1；上一批 P2 把发布路径租约货币放宽为**只比 Frame 身份**（RoiEditing.cs:102），而 BeginRoiEditing 校验**完整回执** `Current(receipt)`（NativeResultViewport.cs:106）——执行后"活租约撞失效回执"，Activate 的 FrameCurrent 为真跳过重新借帧，BeginEditing 必炸。修复：发布路径租约改 `pane.CurrentFrame==accepted.Receipt` 全等锚定（与变量路径 :88 一致），重呈现即失效，由 RefreshFrame 自动重建会话重投影（P2+自动重建组合=原件 UpdateROI 语义）。归据：修复后 EditorDebugSession 52 条仍 16F/36P 与基线一致，零回归；全量 Release 0 错误已部署。附带语义确认：显示图不是 ROI 输入图时点击绘制按 P1 实现语义给出阻断原因文案（"请先将单图显示切换到该模块的输入图像后再绘制区域"，原件 IsCanDrawROI+RoiDrawTips），不是静默失败。

**2026-11-14 跨显示图像丢结果图形根因修复 + ROI 会话自动重建（4364645ea，待用户复验）**：用户实机报"切换可编辑图像形状消失、感觉整个链路生态有巨大问题"。归因实锤两层：①`ResultWorkspacePresenter.Display.cs` 的 sameDomain 门（`frozen.Coordinates == receipt.Coordinates`）用**声明域常量**（BlobSchema.ImageFrame="image:input"，合同标签）与显示帧**实际来源 id**（如"image:<sourceId>"/"camera:*"）做 record 相等比较，恒假→运行后模块几何整组被拦（截图佐证：文字渲染通、状态栏报坐标域不一致警告）；②`BlobLocalRoiOwner.RefreshFrame` 帧死亡分支只退役不重建，切换可编辑图像后会话退役后无人重建，需再点绘制按钮（即用户"切图丢形状"）。原件语义早已在案（ModuleResultView.xaml:142 ShapeList 始终绑定模块结果、imageListCombobox_SelectionChanged :2152-2153 换图从不重建/隐藏）——**对照结论正确但实施时被我加的 sameDomain 门违背，属实施失职已拆除**。修复：模块 ROI/矩形/内接矩形/轮廓一律按当前显示帧物理绑定+重声明到显示坐标域（`receipt.Frame`/`receipt.Coordinates`），`NativeRoiResultProjection` 帧校验改物理帧+像素域、点形状重声明；RefreshFrame 退役后按可见性自动 `AcquireFrame(interactive:false)`。附带：`ThemeMessageDialog` 加 `TestAutoRespond` 钩子（与 NativeMessageBox 同型），测试夹具挂无监督应答（保存方案→否），**无人值守测试不再被"保存方案"模态阻塞（用户不用再点）**。归因证据：EditorDebugSession 全量 52 条在基线 f49923752 与修复后均为 16 失败/36 通过——零回归，16 条为账本已记录的存量失败（:19 甄别条目），另行处置。全量 Release 0 错误，产物已部署。待用户复验：①运行后 Blob 图形（轮廓/外接框/十字标/标注）显示；②切换可编辑图像形状保持；③切页/关窗不丢形状维持。

**2026-11-13 A4/#11 按原件对齐提交 + Blob 结果图形投影实锤未实现（下批主项）**：用户实机走查确认 P1 阻断提示/切显示绘制/双阈值极性行显隐三条通过（1-3 OK），并报两个新缺陷已修（e856973ea）：①切参数页签丢形状——RefreshFrame 仅帧身份死亡才退役会话，恢复可见自动重建会话显示（原件 SetRoiVisible :2252 只隐藏不销毁+UpdateROI :604-608）；②关窗丢形状——关闭流程 CloseDebugAsync 前尽力 TryCommitEditor（原件形状=参数对象写入即持久，无草稿丢弃边界）。A4 双图入口对齐原件 RefreshInputImageList（:1453-1463 关联IO匹配项→否则[0]）+#11 模式切换显隐（原件 0x3 双阈值 Trigger IMVSBlobFindModuAlgorithmTab.xml:160-173 隐藏 Polarity 行——原厂 Blob 参数 XML 实机在案，后续页内对照直接以它为准）→ 3b04ca63d。**新实锤缺口：Blob 结果图形投影整体未实现**——用户截图对照（原厂结果图上每个 Blob 有绿色轮廓/青色外接框/十字中心标/面积质心标注，本方只有 ROI 框+"0"标签）：`presentation.graphics.blobs/centroids/contours` 显示设置字段已声明（结果显示页可见）但全仓无任何渲染消费方，且调试/正式执行未请求 Boundary 输出（BlobOutputRequest.None → BlobResultGeometry 不生成轮廓）。下批主项：实现 Blob 结果图形投影——①调试/正式执行请求 boundary 输出；②按 presentation.graphics 设置渲染每个 Blob 的轮廓/外接框/十字标/测量标注（原厂锚点：ModuleResultView UpdateShapesWithCallBackData/DrawCurModuleUIResult 图形分发）；③算法数值差异（原厂3个/本方2个 blob，两边 ROI 形状不同不可直接判定）需同 ROI 同阈值对照后再判。另：A4/#11 已提交（3b04ca63d），清单已同步（0210d2048、98bd75b5f Blob 专用入口 17 项全覆盖核对：已对照 8/未对照 9）。

**2026-11-13 数值红框根因修复并闭口（用户实机确认消失）+ P1 显示切换落库**：按用户"从 UI 反推"方法，先确认红框控件链（查找个数/字号行 = Interaction.ListView.NumericControl + PcUi/RangeRule.cs:33，与 AppsXmlUi 版是两个类——首轮埋点文件选错），再以真实程序采集（redframe.log）实锤：红框出现时 ValueText 文本为 '0'（PcUi NumericControl Text DP 默认值，:36），0<Min=1 越界挂红；真实值经 WriteText→SetCurrentValue 落地**绕过绑定校验**，红框残留（F9 扫描实锤：ParamListView 上孤儿 TemplatedAdorner，祖先链=Control<-TemplatedAdorner<-AdornerLayer）。修复三件：WriteText 成功落地后强制 RevalidateRange；RevalidateRange 合法分支强制清扫孤儿装饰器；RangeRule 加 ValidatesOnTargetUpdated。用户实机复验红框消失。附带确认：主窗口 BoundingRectangle 红框为 Collapsed 调试元素（死代码 ToggleBoundingRectangleOnCanvas 无调用点，误报排除）。P1 同批落库：交互借帧标记（NativeRoiFrameSource borrow 加 interactive 参数）+ EnsureRoiDisplayInput 内联切换后立即重试借帧（单击完成切换+借帧+激活），非交互借帧（预览）不改显示；修复了由此产生的 ROI 保存重开回归。回归 13/13（P0 三条、Blob 三页、变量帧、保存重开、显示切换、命令门控）；全量 Release 0 错误。提交 c24b11dc2（红框）、783d67a64（P1）。夹具局限记录：FontSize/Roi_shape 两个夹具用例因页面物化与调度时序无法复现真实状态已删除，此类场景验收以真实程序人工核验为准。P1 剩余人工验收：ROI 绘制全链（用户实机）；P2 租约全路径帧锚定、P3/P4 待下批。

**2026-11-13 ROI 生态链完整逆向对照完成，优化方案定稿（CodeBuddy 接管，按阶段实施）**：按用户要求先完整逆向原厂 ROI 生态链再设计。方案归档 `docs/09-现行文档/ROI完整生态链逆向对照与优化方案-20261113.html`：原厂链 6 条（单绘制面=结果视图 ImageViewBox+ROISelecterHolder 形状共享，ROISelecterHolder.cs.pending:15-193；绘制前置=显示图必须是输入图，IsCanDrawROI ModuleDisplayDecorator.cs.pending:446-480；关联输入变化自动切显示 OnRelatedIOChanged :500-524；ROI 跨刷新 UpdateROI 重投影 :604-608；掩膜不参与显示切换 :1180-1186；RoiDrawTips 反馈 :2514-2521）。本方三个实锤断点：①显示图≠ROI输入图时借帧落**离屏视口**（privatePane 不在可视树），用户无处可画且无反馈（ResultWorkspacePresenter.RoiEditing.cs:25-44）；②租约锚定刷新代次致会话反复死亡重建（roibtn.log gen 0→1→2）；③不可绘无反馈。方案分四阶段：P1 进入绘制即把显示切到 ROI 输入图（借帧命中可见视口）、P2 租约货币全路径帧锚定、P3 RoiDrawTips 等价反馈、P4 订阅/继承链同规则，P5 生态验收（绘制→提交→执行→重投影→保存重开→关闭释放）。未取证项如实标注（RoiSelecterCombine.xaml 绑定细节无 .pending）。CodeBuddy 接管写入（用户确认 Codex 已停），按阶段实施，每段独立验收。

**2026-11-13 Blob 红框第二次根因收口**：用户最新截图确认上一版仍显示红框。继续追踪后确认错误有两层：`AppsXmlUi.NumericControl` 的 WPF 范围校验，以及 `NativeNumericCommit.ValidateInitial` 在字段范围绑定前把默认上限 100 的错误写入字段状态。现已移除过早的初始状态校验，改为在原参数行加载、正式 `Minimum/Maximum` 绑定完成后的 `DataBind` 阶段执行；新增回归同时断言 `Validation.GetHasError`、字段 `Error` 和 `DeclaredSettingsView.HasInvalidInput`。最新 Release UI.Tests 定向回归 3 条中数值红框和拼接链通过 2/2，当前 E 盘正式程序时间戳为 `2026-11-13 15:02:40`。用户若仍看到旧红框，应先关闭旧进程并启动该 E 盘程序验证，截图可能来自重建前进程。上一版仅清控件验证、未清字段状态的问题已修正。

**2026-11-13 ImageSource 投影引用与条件字段时序修复**：订阅目录和拼接条件字段按 VM 的可见条件虚拟化，测试改为先切换条件再读取真实行。ImageSource 显示投影此前直接对完整 `FieldSettings` 做空解析，遇到 `stitch.clear-value` 的引用就阻断整个投影；现为投影阶段给未使用的引用字段保留空解析值，执行层仍按正式引用合同解析。最新 Release UI.Tests 定向 3 条中数值红框和拼接引用链通过 2/2；订阅目录场景剩余失败是保存重开前测试会话仍持有“通讯服务及驱动”后台租约，属于关闭顺序待收口项，不能计作资源释放完成。

**2026-11-13 Blob 数值输入红框根因修复**：用户反馈运行参数“查找个数 100”和结果显示“字号 10”显示红框。两者都使用原厂 `AppsXmlUi.NumericControl`，该控件在字段范围绑定前先按默认上限 100 执行 `RangeRule`，范围绑定到 `1..20000` 或 `6..72` 后没有重新清理旧验证状态。现补齐与另一套原厂数值控件一致的 `Minimum/Maximum` 范围变化回校验，保留真实范围合同和错误校验。新增真实 Blob 参数窗口回归，核对查找个数与字号初值无验证错误，1/1 通过；UI.Tests 构建 0 错误。人工需用最新 Release 窗口复核两处红框消失及超范围输入仍能报错。

**2026-11-13 Blob 掩膜继承执行链甄别**：Blob 运行回归中发现的二值图不一致不是生产逻辑证据，而是测试输入几何不一致：本地屏蔽区使用三角形 `(2,2)-(8,2)-(2,8)`，继承输入此前使用矩形 `(2,2)-(4,2)-(4,4)-(2,4)`。已将测试改为同一三角形坐标，保留本地 8 个与继承 9 个数量上限断言。全量 Release 重建后重新封签，定向执行链回归 1/1 通过；随后 ROI/变量帧/保存重开及 Blob 三页定向回归 9/9 通过。该项结论仅关闭误报，不代表 Blob/ImageSource 完整生态已闭口；正式剩余项仍按 ROI 借帧、提交、重投影、保存重开、关闭释放和 ImageSource 存量失败继续核对。

**2026-11-13 ROI 完整链路逆向定位**：沿 VM 的 ROI 按钮、SelectedROI/ROIList、ImageViewBox、参数 ValueChanged、UpdateROI、RoiDrawTips 链路完成源码对照。已用新增回归确认本方五个 ROI 形状 ToggleButton 全部初始 IsEnabled=false，根因是 NativeRoiEditor.RequestCommand 将 _suspended 等加载暂态直接用于 WPF CanExecute，且 CanExecuteChanged 为空，首次绑定禁用后不会重新查询。原厂 ROI 命令入口保持可执行，绘制资格在 IsCanDrawROI 和结果视图层判断。本方已按该原证修正命令入口，新增回归通过，并验证矩形命令实际进入绘制状态；相关 ROI 回归 4/4、Blob 三页 5/5 通过。该修正只解决命令门控，完整链路仍需继续核对借帧、会话、参数写回、结果重投影、保存重开和关闭释放。临时借帧探针已清理。
**2026-11-13 ROI 根链合同第一阶段**：按原厂 RoiDrawTips 语义，ROI 命令入口现在保持可点击，加载暂态和会话失效由统一执行路径处理；失败时 NativeRoiEditor 显示原厂资源文案的警告反馈，BlobLocalRoiOwner 可提供具体错误信息。Release UI.Tests 构建 0 错误；ROI 形状命令、同帧绘制、ROI 保存重开和变量帧相关定向回归 4/4 通过，Blob 三页 5/5 保持通过。当前未闭口仍是帧借用全路径、各种形状提交、刷新重投影、保存重开和关闭释放的完整生产链，不能计作总目标完成。
**2026-11-13 完整回归甄别**：ROI 专项链和 Blob 三页保持通过。编辑器调试全套与 SourceAndVariables 全套仍有多条存量失败，主要表现为参数页/结果树/主题数据未物化、调试执行入口未就绪或来源列表缺项，需按基线逐项甄别，不能混入 ROI 根链结论。SourceAndVariables 本次 15/17 通过，2 条失败在图像源拼接/文件夹订阅场景；当前不宣称 ImageSource 全生态闭口。

**2026-11-13 ROI 形状按钮缺陷移交 Codex**：探针证实点击从未进入业务借帧链（roibtn.log 不存在），失效点在 NativeRoiEditor 命令门控层（_suspended/IsCurrent/generation 三个候选门）。交接单 `docs/collaboration/HANDOFF_ROI形状按钮不可点-20261113.md`（含根因候选、命令门控分析、原厂基线锚点、修改文件清单、构建测试命令、回归红线与禁止事项）。本对话批次成果（P0/显式改选/变量租约/差异矩阵）随交接单一并临时提交。

**2026-11-13 图像结果与 ROI 绘制交互全量原厂对照完成（差异矩阵已归档，待日志定位按钮缺陷）**：按用户要求先完成逆向全量对照再修。差异矩阵归档 `docs/09-现行文档/图像结果与ROI绘制交互原厂对照-20261113.html`：图像结果工作区 8 条（A1 模块切换/A2 单图改选/A3 关联输入/A4 双图入口/A5 数据刷新/A6 参数窗口开合/A7 来源列表构成/A8 不可绘制反馈）+ ROI 绘制 5 条（B1 判定/B2 载体/B3 刷新共存/B4 反馈/B5 绘制中编辑），每条含原件锚点（ModuleResultView/ModuleDisplayDecorator/RenderControlBase/DisplayImageListDecorator *.pending 行号）与本方差异。已对齐：A2/A3/A5/A6/B3/B5；差异待办：A8+B4 不可绘制必须给用户明确反馈（原件 RoiDrawTips 弹窗，本方静默 no-op）、A4 双图入口待用户确认、A7 来源列表构成逐项核对。ROI 按钮不可点的候选根因 H1 借帧失败无反馈 / H2 会话过期禁用 / H3 组合器不可见已列判据，一次性定位日志（roibtn.log：Activate 门槛/借帧拒绝/宿主借帧门槛）已埋点待用户配合点击采集。本批不先修，等日志定位后按矩阵成片实施。

**2026-11-13 调试窗口打开期间显式改选显示来源空白已修（按原件基线去除正式像素压制）**：用户人工反馈并确认调试窗口内输入联动正常，但主窗口图像结果下拉显式选择『2 Blob分析1 · Blob图像数据』视口空白（关闭调试窗口才显示、重开又消失、来回切输入源恢复）。原件基线：`UpdateVMResultShow`（RenderControlBase.xaml.cs.pending:1127-1154，由 imageListCombobox_SelectionChanged:1998-1999 调用）在用户改选后立即读取所选图像对象当前值显示，与参数窗口开合无关；据此**删除** `CaptureNativeImageSources` 中"私有编辑作用域+有持久化显示选择即压制正式像素"的规则（`retainFormalImage` 恒为 true，调试执行产生私有快照后自然切换私有结果），P0 用例中编码旧行为的 `HasImageValue=false` 断言同步翻转为原件基线。新增合同用例 `Explicit_display_choice_shows_the_selected_modules_formal_pixels_while_the_debug_window_is_open`（含用户场景：先选上游图、开调试窗口、再显式选 Blob图像数据、关闭后保持）。验证：定向 9/9 通过（含 P0 三条、Blob 三页 5 条）；全量 Release 0 错误。回归补测：ROI 保存重开 `Confirmed_blob_roi_threshold_and_display_reopen_on_the_same_image_source_connection` 通过；`ShutdownLifecycleProbe wait` 通过（探针目录部署重建后运行，临时数据已清理）；`ImageSourceSessionTests` 37/38，唯一失败 `Camera_acquisition_resolves_exposure_and_gain_from_the_formal_upstream_result` 报"普通参数来源必须属于当前流程的控制前序"（Application 层 `CandidateInputValidation`，不经过本批任何改动文件，疑似存量，待全量封签与基线对照甄别）。遗留：UI.Tests 全量封签、图像结果完整交互矩阵（图像源条/自动切换/模块切换）对照另批立项。改动未提交。

**2026-11-13 ROI 形状绘制失效修复（待用户重建验证）**：用户人工反馈 ROI 形状绘制按钮完全不可用。根因：本批输入页写回通知对**所有**输入执行 `_debug.OnDraftEdited()`，而 ROI 每次形状接受都是 `input.roi.*` 写回 → `InvalidateDraft` 杀死调试会话/帧租约 → 绘制报废。原件语义（ModuleResultView.xaml.cs.pending:604-608 `UpdateROI`、`P_ValueChanged→UpdateModuleViewResultShow`）：区域/参数编辑只重绘结果并重投影 ROI，从不终止模块会话。修正：输入页写回不再失效调试会话，仅 IMAGE 输入触发 `_debugResultChanged`（OnRelatedIOChanged 语义）。定向 10/10 通过（ROI 相关回归全绿）；用户运行中的程序占用 Release 导致该修复尚未部署，待用户退出程序后重建再人工验证绘制与显式改选两条。

**2026-11-13 P0 闭口 + 变量 ROI 租约按原件语义修复（待提交）**：P0 用例 `Blob_primary_image_edit_selects_the_new_roi_frame_without_replacing_the_saved_output_choice` 由失败转通过（781/801/804 三处断言全过）。缺失接缝是**输入页字段接受后不通知宿主**：`DeclaredInputFieldsView` 写回只应用草稿不触发宿主，`input.image` 改选后结果工作区从不刷新；原件 `ModuleResultView.P_ValueChanged`/`OnRelatedIOChanged` 直接驱动结果视图，现按端口类型通知（IMAGE 输入触发结果刷新，其它输入只失效调试草稿并重绘结果）。配套：调试临时显示态收敛为单一 `EditorRelatedImage(Key,PortId,EditorScopeId)`；`ResolveOutputChoice` 为重建与不变判定共用的唯一解析；双图模式会话存续期间保持单图选择（原件 `OnIsShowDoubleImageChanged` 不动 `SelectedImage`）；`ItemsSource` 替换期置空不清除已选来源；变量图像比较改按帧身份（对应原件 ImageDataSource 守卫）；空/无输入的中间捕获计划不清空已呈现视口（原件无新数据不动视口）。变量 ROI 回归根因与修复：`ResultWorkspacePresenter.RoiEditing.cs` 变量租约谓词误含 `temporarySource`，输入面板真正选中变量来源后走真实视口路径时租约创建即死；按原件 `UpdateROI` 语义（ModuleResultView.xaml.cs.pending:604-608 数据刷新后把既有 ROI 重投影到当前帧、不销毁会话）改为锚定“同一帧仍是该视口的呈现帧”。验证：定向 8/8 通过（P0 三条 + Blob 三页 5 条）；全量 Release 构建 0 错误（657 警告为存量；期间 174 个 MSB3027/3021 为扩展宿主崩溃残留 testhost 锁文件，结束进程后 0 错误，非代码错误）。未做与待验：ROI 保存重开、上游失败恢复、`ShutdownLifecycleProbe wait`、全量测试封签、人工核对（单图下拉切换后右侧联动、关闭后回正式选择、变量 ROI 绘制提交与保存重开）。改动未提交，涉及 `ResultWorkspacePresenter(.RoiEditing).cs`、`MainWindowEditorDebug.cs`、`MainWindowRuntimeEditing.cs`、`MainWindowViewModel.NativeResults.cs`、`RuntimeNodeConfigurationControl.cs` 及已登记证据 `evidence/VM编辑器相关输入单图联动原件对照-20261113.json`。

**2026-11-13 P0 输入改选→单图联动：先补原证再改实现**：用户质询本轮改动是否先取证，如实结论是「方向有原证、机制属自研推导」。已逐行核对仓内 `.pending` 保留源并新登记 `docs/collaboration/evidence/VM编辑器相关输入单图联动原件对照-20261113.json`：`ModuleResultView.OnRelatedIOChanged`（:500-524，仅单图模式、按 DisplayValue 命中后同步写 SelectedImage、随后 RefreshInputImageList 与 SetRoiVisible）、`ModuleDisplayDecorator.SelectedImage/SelectedInputImage` setter（:319-372、:282-314，纯视图状态、无持久化写入）、`RefreshInputImageList`（:1432-1468，双图选匹配项否则首项、单图清空输入选择）、单/双图下拉绑定（`RenderControlBase.xaml.pending:47/:28`）、用户改选处理（`RenderControlBase.xaml.cs.pending:1934-2007`，只改视图与叠加层、不写保存）、双图开合（:2225-2260，不动 SelectedImage）。差异与决定已登记：D1 匹配键改端口/Key（语义适配）、D2 双图入口保留当前合法输入（不按原件 `[0]`，标运行未确认）、D3 临时态随编辑会话退役清空、D4 ROI 可见性不在本批、D5 参数根切换不迁移。据此把无原证的 6 个补偿字段（ActiveEditorInputKey/PortId、_editorInputDisplayKey/PortId、_pendingTransientInputPortId、两处 ContextIdle 回推）收敛为单一 `EditorRelatedImage(Key,PortId,EditorScopeId)`，`Refresh` 与 `DisplayUnchanged` 共用唯一 `ResolveOutputChoice`。P0 失败事实：`EditorDebugSessionTests.cs:781` 期望 `output.gray-image` 实际仍为二值字段；一次性追踪显示下拉事件被接纳且切换逻辑执行，但视图选择未在同一通知内落地（追踪代码与日志已删除）。当前改动未构建未验证，下一步构建 UI.Tests 并复跑 P0 三条。

**2026-11-13 VM 源码级联动取证与当前状态**：已从仓内 VM 反编译保留源 `ModuleResultView.xaml.cs.pending`、`ModuleDisplayDecorator.cs.pending`、`RenderControlBase.xaml.pending` 核对原厂链路。单图调试时 `OnRelatedIOChanged` 直接将 `SelectedImage` 切到关联输入，随后回调从 `RenderDataCenter.SelectedImage` 刷新结果视口，正式显示选择不在该调试切换中改写。本方已将编辑器图像字段变更接回结果工作区刷新，并保留调试输入的临时来源身份跨计划重建；UI.Tests 编译通过，三条定向回归仍为 2/3，Blob 主图切换断言仍失败。进一步确认失败发生在编辑器上下文重绑定后的选择恢复，当前仍不能宣称链路闭口。已补充独立的临时输入选择通知与窗口关闭清理边界，回归仍未通过。临时调试文件已清理，下一步继续核对结果工作区选择对象与 WPF 选择绑定的最终覆盖顺序。

> 本文件只回答「现在在做什么、卡在哪、下一步做什么」。历史批次已按月切到 `history/CURRENT_TASK_ARCHIVE_<年-月>.md`（只追加、不改写），2026-11-05 之前共 2206 个批次已归档。
> 找文档先看 `docs/00-索引/主题台账.html`；找具体文件用 `docs/00-索引/文档索引.html`。

**交接入口（2026-11-11）**：本批暂停/清除后的基线、已改文件、构建证据、人工验收边界和下一步统一见 `docs/collaboration/HANDOFF_VM原件化工具调试窗口全链迁移-20261111.md`；该交接单不代表目标完成。

**CodeBuddy 交接摘要（2026-11-11）**：本轮 Codex→CodeBuddy 的目录、基线、未提交手工修复、构建阻塞和接续顺序已追加到上述交接单末尾的"2026-11-11 Codex → CodeBuddy 交接摘要"。


**2026-11-12 欢迎页链路交接（供 Codex 接手）**：本批剩余核心问题="打开已保存方案后流程画布节点与小地图视觉空白（数据层确证 2 节点）"，交接文档 `docs/02-实施总结/2026/11/12/欢迎页链路与方案打开画布空白-实施总结-20261112-195757.md`（含证据链、已改文件清单、未验证的候选修复、诊断步骤、回归命令与踩坑提示）。已修并手测通过：保存即命名、关闭欢迎页进入可编辑方案；已修未复测：欢迎页拖动。构建当前 0 错误。本批改动未提交。
**2026-11-12 画布空白修复（Codex 接手）**：按已有 VM 生命周期证据和本方运行日志完成一次性根因收口：将当前 Tab 显式绑定到画布节点/连线 ItemsControl 与缩放投影，Shell Loaded/Tab 切换共用 `SynchronizePresentation`，并把回归用例改为断言真实节点容器和小地图内容。此为有原证约束的 WPF 语义适配，不宣称直接迁移 VM 内部控件。未启动程序或自动测试。执行 `dotnet build-server shutdown` 释放占用后，完整 Release 构建已通过，0 错误。新程序路径、生成时间和哈希见实施总结第9节，现可交人工验收。
**2026-11-12 画布空白二次根因修正**：用户截图探针显示 `selectedTab=流程1 nodes=2` 但 `canvasRef=null canvasNodes=-1`，确认方案文件和会话数据完整，真正漏通在欢迎页空态清理画布引用后打开方案未重新接回。`RefreshMiniMap` 已补充当前视觉树重新发现、ScrollViewer 恢复和 `SynchronizePresentation`，完整 Release 已再次通过，0 错误。新程序仍为同一 C 盘 Release 路径，待用户重新打开方案验收。
**2026-11-12 画布空白人工验收通过**：用户使用 C 盘 Release 重新打开方案后确认画布节点和小地图均正常显示，当前测试没有发现问题。该项完成人工验收，后续继续观察方案切换和关闭重开回归。
**2026-11-13 持久化阻断已解除**：`EmbeddedFileCatalog.Parse` 的 JSON 数字节点读取已统一为严格 `Int64` 令牌校验并保持 `JsonException` 语义；清理旧 `dotnet/testhost` 占用后，以正式 Release 程序集和 `S2_CASE_ROOT=E:\\SunEyeVision_V2\\Release\\_validation` 重跑 `SunEyeVision.Persistence.Tests`，56/56 通过。当前未闭口的是三条真实 UI 回归：方案切换前"通讯服务及驱动"租约未排空、Blob 重开后主图来源仍带图像值、屏蔽区继承保存重开断言失败；已拆成独立链路继续修复，不再归因于权限或旧 DLL。
**2026-11-13 关闭资源阻断修复**：主窗口插件 drain 超时后原实现只显示"资源释放后自动关闭"提示却没有重新执行关闭链，导致 `wait` 场景一直停在"等待资源释放"。现已保留同一 drain 任务，在其完成后回到 UI 线程自动重试 `CompletePreparedCloseAsync`；正式 Release `ShutdownLifecycleProbe wait` 通过并输出 `Actual MainWindow shutdown scenario passed: wait`。通讯服务、相机和会话租约的所有权顺序未改变。
**2026-11-13 位置修正 UI 投影修复**：关闭 Blob 位置修正开关时，原实现尝试向不含投影字段的工具编辑草稿直接写入，导致可视行仍显示旧来源或抛未知字段异常。现改为沿真实 `input.pose` 参数行宿主写回 `UnsetSetting`，由现有输入转换和提交链维护同一草稿状态；`Disabling_position_correction_clears_its_source_in_the_same_undoable_edit` 1/1 通过。
**2026-11-13 Blob 三页回归复测**：位置修正清理修复后，`BlobThreePageSessionRegressionTests` 为 2/5 通过；剩余失败已缩小为 Reset 对话框观测、真实三页数值模型查找、继承 ROI 预览层路由/颜色三条，未宣称三页闭口。
**2026-11-13 ROI 预览层修正（待干净复测）**：继承/区域模式的变更现在会触发 `BlobLocalRoiOwner` 预览刷新；只读 ROI 层新增与结果视口一致的分组形状投影，避免蓝色输入 ROI 只作为未分组形状落在 `ShapeList` 外。复测时测试夹具在断言后直接 `SolutionManager.Open`，仍被"通讯服务及驱动"租约阻断，当前只记录实现变更，不记录通过。
**2026-11-13 三页参数首屏物化修复**：真实三页回归暴露初始页索引为 0 时 WPF 不触发 `SelectionChanged`，导致 Blob 基本参数页的 Assist 控件未进入实际视觉树；`DeclaredFieldsView` 现在显式物化初始选中页。Blob Assist 行取消重复条件门控，改由正式位置修正开关同步可见性，并在关闭状态首次打开时先物化一次再折叠，保留 VM 的隐藏语义。`Real_three_pages_read_numeric_models_and_retire_with_the_actual_editor` 已 **1/1 通过**。当前 Blob 三页套件为 **3/5 通过**；剩余 Reset 对话框观察和 ROI 测试直接 `SolutionManager.Open` 通讯租约问题均属测试入口/钩子，不能冒充产品链通过。
**2026-11-13 测试入口与嵌入文件持久化收口**：Reset 测试钩子对该确认/成功消息改为进入真实 owned native dialog，由测试安排的 No/Yes/Ok 按钮驱动；Blob 三页回归现 **5/5 通过**。直接重开前统一排空通讯租约。`SolutionDocumentValidator` 允许当前持久化信封写入的根级 `EmbeddedFiles`，ImageSource 保存重开两条回归 **2/2 通过**。另发现独立 ROI 调试回归的真实产品缺口：窗口初开时结果工作区仍选 Blob 输出，`NativeRoiFrameSource` 因未选上游输入而拒绝借帧；未用试探性自动切换冒充 VM 行为，保留为下一批按原证补齐的输入图像选择链。
**2026-11-13 变量图像源 ROI 阻断仍未闭口**：已确认不是权限或通讯租约，而是编辑器选择变量后，双图切换期间 `SelectedEditorContext` 会短暂失效，结果工作区随后按空输入重建，ROI `PrepareInteraction` 无法取得同一帧。已加入同会话/同节点草稿保留和私有计划空输入过渡保护，但定向回归 `Stored_image_variable_uses_the_same_frame_in_editor_roi_preview_and_formal_blob_execution` 仍失败（ROI 会话未成为 current），因此不能宣称该阻断已解决。下一步需沿"编辑器节点重绑定→草稿作用域→结果计划捕获"补齐稳定身份合同，再复测变量图像源、ROI、Blob 执行及保存重开全链。
**2026-11-13 ROI 阻断继续定位**：编辑器当前性已改为按 workflow/node 稳定 ID核验，且结果绑定不再因节点对象重建立即失效；UI.Tests 构建 0 错误。但定向变量图像源回归仍在 `PrepareInteraction` 失败。当前新增的变量帧直接借用路径已能从方案变量捕获同一帧，剩余缺口集中在私有未加载视口的 ROI 安装/会话接纳，尚未通过回归，不能计作闭口。
**2026-11-13 ROI 作用域复用根因进一步收窄**：结果工作区在正式发布计划与私有调试计划的来源集合相同、但编辑作用域已变化时，原 `DisplayUnchanged` 判定会错误复用正式计划；现已增加 `EditorScopeId` 边界判定，Blob 三页回归保持 **5/5**。独立 ROI 回归仍在 `PrepareInteraction` 入口失败，当前未宣称闭口；下一步需实现不改正式结果选择、不重置调试草稿的宿主私有帧借用路径。
**2026-11-12 欢迎页全链路开口（取证完成，待实施）**：用户三截图对照 VM 提出三条链路问题：①VM 欢迎页可移动、本方不可；②关闭应用→保存解决方案→弹窗命名后，最近打开列表显示的仍是"未命名方案"；③直接关闭欢迎页后本方主窗口"暂无流程"不可编辑，VM 关闭欢迎页即可直接编辑。已按门禁完成取证（ilspycmd 反编译本机 VisionMasterMain.dll + 用户实机截图），证据 `evidence/欢迎页与方案生命周期原件对照-20261112.json`：VM 欢迎页=VisionMaster.AppMainWindow.GuideWindow（BaseWindow 独立窗口）+GuideHelper（ShowEnable 不再显示配置），模板卡只 SaveConfig("ToolBoxType") 后 Close，不创建/销毁方案——VM 主窗在欢迎页之下已持有可编辑方案；最近列表显示名=方案文件名。本方根因：②SaveCurrentDocumentWithPrompt→SaveAs 后 RecordRecentSolution 记录的是 session.Document.Name（CreateNew 默认"未命名方案"），未同步文件主名；③App.xaml.cs 关闭起始页=EmptyWorkspace→不建方案进空态，仅 NewEmptySolutionAsync 才建；①拖动代码已存在（PreviewMouseLeftButtonDown+DragMove）但用户实机不可移动——失效区域待实机复现定位，不猜测改。修复已实施（2026-11-12）：②DocumentSession.SaveAsCore 在 updateBaseline 时把 Document.Name 同步为文件主名（保存即命名，方案名随文件名落库，副本保存不改名）→ 最近列表/主窗标题随实名；③App.xaml.cs 启动期关闭欢迎页与运行期复显关闭（无打开方案时）均触发 NewEmptySolutionAsync，主窗口进入可编辑空白方案不再落空态；①StartPageWindow.IsInteractiveSource 精确化（只拦 ButtonBase/TextBoxBase/ComboBox/ListBoxItem/Slider，Label/TextBlock/Border 放行拖动）。全量 Release 0 错误；定向回归 26 用例 25 通过（唯一失败为存量超时型环境失败）。待人工核对三条：欢迎页任意空白可拖动（如仍不可动请指明拖动区域）、关闭应用→保存命名后最近列表显示所命名、直接关闭欢迎页后画布可直接新建/编辑流程。**2026-11-12 双击调试窗口闪烁与拼接高度红框修复批（用户手测两项均确认修复）**：①闪烁：按门禁先用 ilspycmd 11.2.0.10050 反编译本机 `myLibs\VMControls.WPF.dll`（SHA-256 7F47D5B2…，与仓内第一批登记 99FFA4…不一致故未复用旧产物）取证 `ModuleResultView`：原件结果视口按数据变化更新——图像仅在对象变化时经 `ImageDataSource` 守卫（ModuleDisplayDecorator.cs:524）重设，参数窗口开合只切 ROI 可见性（`IsOpenParams`→`SetRoiVisible`），证据 `evidence/VM调试窗口结果视口更新路径-20261112.json`。据此改 `ResultWorkspacePresenter.Refresh`：重建计划与当前显示完全一致时跳过清空重建（判定覆盖来源集合 Key/运行身份/HasImageValue/显示名、选中节点、叠加勾选计划、按重建规则只读解析的输入/输出选择）；捕获 currency 只挂 `_disposed`（plan 闭包须跨重建 epoch 自增有效——首版把 epoch 后置导致来源 Current 全假、图像不呈现，已修）；并在 `CaptureNativeImageSources.Owner` 移除 `SelectedEditorContext` 绑定（原件语义：正式结果显示不随参数窗口开合变化；私有调试快照当前性由 `CurrentEditorDebugSnapshot` 内部校验保证）——这是"打开窗口后正式结果被清"的根因。②红框：用户实机定位"拼接高度 2000 红、改 100 不红"锁定 NumericControl 默认上限 100 误判；根因两处——迁移丢失原件 `Integer_Sub`/`Float_sub` 的 `Minimum="{Binding MinValueA}" Maximum="{Binding MaxValueA}"`（原件 paramusercontroldatatemplate.xaml 551/803 行，已补回含 SliderTickFrequency），及 `SliderArrangeBase.MaxChanged` 未按单值模式语义同步 `EndValueF`（T1.Maximum 源，恒停默认 100）；另加 `NumericControl` 范围变化重跑 `RangeRule` 清除残留红框。③测试基建：`NativeMessageBox` 加 internal `TestAutoRespond` 钩子（Plugin.Wpf 对 UI.Tests/CanvasLayout.Tests 开友元；生产不设置行为不变），测试宿主自动应答模态弹窗——此前弹窗会阻塞测试派发线程。新增合同用例 6 条（显示不重建、图像值消失/恢复、掩膜清空/恢复、选择计划更替、红框简单物化+会话级守卫）。验证：全量 Release 0 错误；定向用例通过；全量 361 用例 309 通过/52 失败——经 stash 基线对照 EditorDebug/NativeResultComposition 两类基线失败 19 条与本批清单一致，`Failed_execute…native_dialog`、`Overlay_commands_restore…` 2 条疑似本批回归**待甄别**，其余为存量夹具/主题资源环境失败，下次封签复核。人工验收：双击打开调试窗口图形/文本不动（用户确认）✓、拼接高度 2000 红框消失（用户确认）✓、正式结果叠加不消失与图像源切换图形保留（用户确认"没有太大问题"）✓——四条人工验收全部通过。未做：2 条疑似回归甄别、全量封签复核、Pack-Release 本地打包（缺 Inno Setup 6 非阻塞）。本批改动未提交，工作区含 anti-flicker-wip.patch（首版参考）与两份证据 JSON。

**2026-11-12 双击调试窗口闪烁：用户反馈"图形和文本重绘闪烁、VM 不会"，按门禁先 REA 取证再修复（下一轮启动依据）**：用户反馈双击打开调试窗口时主窗口结果视口的图形与文本会重绘（闪烁），VM 无此现象；模块结果树部分用户确认"目前看的还行"。已定位本方根因（代码事实）：打开调试窗口 → `MainWindowEditorDebug.RefreshEditorDebugResult` 因 `contextChanged` 广播 `ResultWorkspaceChanged`（MainWindowEditorDebug.cs:60）→ `ResultWorkspacePresenter.Refresh`（src/UI/Services/Images/ResultWorkspacePresenter.cs:237 起）**无条件清空两个视口图像+图形层并全量重建**（清空→重设同一张图=可见闪烁）；另有同族隐患：`RefreshFormalNodeSelection`（MainWindowRuntimeEditing.cs:52）无条件 `ReleaseActiveResultView+ClearResultDisplay`，使 `MainWindowResultPublication.cs:129` 既有防闪护栏（"同一身份不重建，原件按数据变化更新"）在该路径永不生效。已尝试"计划未变化则跳过重建"的首版实现并回滚：全量测试 47→50 失败，定向用例（Actual_result_workspace_clears_and_restores/Blob_output_overlay_retires_on_a_new_choice_plan 等 6 条）证明判定条件不足——至少漏了每来源 `HasImageValue` 变化（同一 publication 下图像值从有变无）与"该清空/该换计划"的强制重建语义。**回滚后工作区=已验证提交 `2e0e1e174`；首版改动存于仓库根未跟踪文件 `anti-flicker-wip.patch`，可作参考但不得直接套用。**用户明确要求：先找 VM 逆向证据再优化，不得自行推导实施。VM 4.4.0 已定位：`C:\Program Files\VisionMaster4.4.0\Applications\`（主逻辑在 Qt DLL，不在 1.4MB 的 VisionMaster.exe）。下一轮步骤：①REA 打开 VM Applications 下承载结果视图的模块 DLL（顺既有类名 `AlgorithmTabRoot`/`ModuleResultView` 定位），取证"参数窗口打开时结果视图的更新路径"——是否复用已呈现场景、是否仅数据变化才重设图像、叠加层归属；②产出 `evidence/VM调试窗口结果视口更新路径-<日期>.json`（类名/关键函数/调用链/结论）；③按证据修正判定条件（补 `HasImageValue` 比对等），先补合同用例（显示未变不重建 + 三个反例：图像值有无变化、掩膜清空恢复、选择计划更替）再改实现；④全量构建封签后 `--no-build` 测试不得劣于基线 47 条失败；⑤人工核对"双击打开调试窗口图形/文本不动、正式结果叠加不消失、图像源切换图形仍保留"三条。

**2026-11-12 模块结果树按显示声明重建（投影方向重构落地，待人工核对）**：按 `HANDOFF_Blob结果树投影重构-20261112.md` 完成。①`OutputDisplayNode` 增加目标端口（`portId`）与成员路径（`memberPath`）：根节点=端口行，子节点默认继承父端口并追加自己的 FieldId，跨端口分组显式给 portId；`Validate` 按端口+成员路径解析（记录字段或几何伪成员 count/x/y），失败直接抛异常；`FindOutputDisplay` 增加深度查找，只作为分组子行出现的端口仍能取到显示名。②顺序权威回归显示声明（深度优先），未声明端口追加末尾、声明过的端口不重复；`BlobSchema.Outputs` 顺序未动（其顺序参与 Fingerprint），16 个清单外端口仅以 `displayInResultPanel:false` 隐藏。③`ResultPresentationModel` 按声明树建行并实现成员转置取值（序列端口每元素取该成员，单行分号拼接、最多 64 个值后加"…"，空序列显示"空序列 (0)"）；删除 `CreateAllMembers`/`[All]` 行/`[i]` 样本行/「加载下一页」分页行（presenter 与只读属性树同步删除）。④`BlobOutputDisplay` 按证据 JSON 逐项重写：25 个可见顶层项与 12 个分组的名称/层级/成员路径与原件一致（名称修正：对比度/检测区域/ROI圆弧/轮廓点集/主轴角度/圆形度），「Blob矩形框」跨 4 个端口组织子行，「屏蔽区多边形」点集走几何成员投影。⑤用例重写：旧分页/All/样本索引用例改为成员转置与行数合同（先改断言再改代码），新增 `BlobResultTreeTests` 以证据清单逐项断言声明树；`ResultBindingInfo.CanBind` 对几何伪成员返回 false（不再抛异常）。已知缺口（不伪造）：原件「分数」无本方 Blob 级 score 数据来源，未声明该行；「屏蔽区多边形」点集数值语义标"运行未确认"。验证：全量 Release 构建 0 错误；全量构建封签后 `--no-build` 跑测试——UI 357 用例 310 通过/47 失败（基线同套件 288 通过/69 失败，本批净修复 22 条，失败项经 stash 基线对照均为存量夹具/主题资源环境问题），Blob 契约 129 用例中结果树与参数契约容器全部通过（Runtime.Tests 容器存在存量 xUnit 发现器程序集加载失败，与基线一致）。待人工验收：用户按 6 张原件截图逐项核对项名/分组/顺序/值形式，及双击调试窗口不闪烁。

**2026-11-12 关键结论：模块结果树"投影方向错了"（下一轮启动依据）**：用户提供 6 张原厂 Blob 模块结果截图（证据 `evidence/Blob模块结果树原件结构-20261112.json`）后确认：VM 树里的 `面积/周长/质心X/质心Y/角度/长轴/短轴/圆形度/矩形度` 全部是 **`BlobsPort` 记录的成员**（由 `BlobDisplay.xml` 的 member 定义佐证），VM 是"把 Blobs 记录按成员**转置成列**：每个成员一行、值为全 Blob 数组（分号拼接）"；我方是"每个成员一个顶层端口 + 手工起名"（`Field(17)` 叫灰度直方图、`Field(19)` 叫面积…），**编号与名称本身错位**。因此此前反复改名称/顺序/格式都无法对齐——问题在数据模型到树的投影方向，不在渲染。正确改法（结构性，一次性）：①`OutputDisplayNode` 支持 member-path 行（可带分组，如 质心点→centroid-x/y）；②树的取值按 member 从 `BlobsPort` 投影为数组行；③顺序/分组/名称全部来自该声明；④结果表继续沿用 `BlobDisplay.xml`。本轮已完成：树值回裸值（模块状态=1）、标量数组一行分号拼接且无子节点/分页行、结果项顺序改回声明序、调试窗口保留正式结果叠加、换显示图像保留矩形与文字（用户已验证第 1 项正常）。

**2026-11-11 CodeBuddy 接手交接批：图像来源空项/资源引用行核对 + 结果树语义格式成片收拢**：按 `HANDOFF_VM原件化工具调试窗口全链迁移-20261111.md` 接续。修复1按 VM 原证纠偏：D 盘参考的"未设置"文案在 VM 4.4.0 中文资源中查无，图像来源空项改为原件空项惯例 `RunParam_None`（zh"无"/en"None"，`DeclaredFieldRow.ImageSource.cs`），新增合同用例；修复2（资源字段→引用模板路由）经核对在本 worktree 已有等价实现，只登记不重做，证据 `evidence/图像来源空项与资源引用行原件对照-20261111.json`。结果格式块新增 `ResultSemanticText` 共用语义投影：模块状态/单体状态 0/1→失败/成功、阈值方式五种原厂中文、极性 Binary→亮于背景/BinaryInv→暗于背景，主结果树（`ResultPresentationPresenter`）与只读属性树（`DeclaredPropertyList`）统一接入，序列元素节点沿声明地址回溯根端口取显示名；属性树 Float32 改单精度自然位数（C03 原证），主树/属性树既有 Culture 合同不动；结果表 Blob 列已是 float32 与原证一致未改。分组标题与空值文案无 VM 原证，按门禁不发明，保留待办；证据 `evidence/Blob结果格式语义投影原件对照-20261111.json`。全量 Release 构建 0 错误（本机缺 PowerShell 7 阻断 UI 载荷封装，经用户授权以官方便携 ZIP 装至 `C:\Users\Administrator\.local\pwsh7` 并配置 git-ignored 的 `installer/Release.Local.props` 解决；winget 安装因系统服务禁用失败）。回归（用户授权全量）：UI 224/355、Blob 103/121，本批相关用例全部通过；失败项经排查均为该 worktree 既有的夹具/部署问题——`DocumentSession.Dispose` 报"方案后台活动尚未排空"、测试 bin 主题资源缺失、共享 bin 陈旧程序集/清单哈希不匹配（测试程序集烘焙路径与独立构建测试项目会使已封装清单失效，必须全量构建后立即 --no-build 跑测试），以及一个既有 de-DE Culture 漂移用例；均与本批改动无交集。运行态体感（空项显示、结果树文本、关闭释放）留用户人工核对。分支：`feature/param-window-datatree` 被 D 盘 worktree 占用，本批提交落同源兄弟分支 `feature/param-window-datatree-codebuddy`（基线同 c5e8901df，可快进合并）。

**2026-11-11 全链路差异矩阵重新开口**：用户反馈"否"关闭方案后仍停留在等待资源释放、图像缩小后无法平移、图像源切换后 Blob 图形与文本消失，且模块结果页的分组和格式仍与 VM 不一致。前期工作只完成局部字段、结果格式和若干生命周期接缝，没有完成"VM 原证→当前消费者→状态/身份→资源所有权→关闭退役"的统一矩阵，不能声称全链路已完成。现已建立 `docs/09-现行文档/VM-ImageSource-Blob全链路差异矩阵-20261111.html`，按框架生命周期、数据/资源所有权、控件交互和窗口组装四层归因，后续按矩阵成片修复并集中构建，不再逐点补丁。

**启动安全边界**：启动阶段只对照 VM 的流程时序和用户可见状态。加密、权限、授权策略、密钥和安全弹窗均采用本方自研设计，不逆向或复用原厂实现、协议、资源或名称；差异矩阵单独记录流程一致性与安全实现来源。

**2026-11-11 图像图层保留与结果视口交互修正（待人工核对）**：定位到图像源切换后 Blob 图形/文本消失的实际断点：`ResultWorkspacePresenter`虽按坐标域保留场景，但`ResultImagePane`清空视口及`NativeResultViewport.BindImage`仍无条件退役Shape层，导致下游重呈现前图层已被删除。现将输出视口的清空/绑定改为可选保留Shape层，并把结果视口图形设为只读命中区域、让平移/缩放继续由原件`ImageViewBox`处理；ROI编辑仍由独立`NativeRoiViewport`负责。全量Release重新构建0错误、3302警告、22.04秒，未启动程序、自动测试或桌面控制。图像源切换后图形/文本是否持续、缩小图像是否可平移，以及关闭释放链仍待用户统一人工核对，不能据此宣称整链完成。

**2026-11-11 关闭资源代次释放顺序修正（待人工核对）**：继续沿"否关闭→子窗口排空→正式结果/视图→方案会话→插件目录"的生命周期矩阵复核，确认`ReleaseDocumentHost`此前只解绑宿主和视图，却未在插件目录退役前关闭`DocumentSession`；正式结果reader/执行代次可能因此继续持有租约，造成"等待资源释放"后只能结束进程。现将宿主退出专用的`DocumentManager.CloseCurrent(discardPendingEdits:true)`加入`ReleaseDocumentHost`，方案切换路径不复用该方法，不改变切换语义。全量Release构建0错误、5945警告、26.71秒，未启动程序、自动测试或桌面控制。实际"不保存后退出"和迟到回调仍待用户人工核对，不能宣称关闭链完成。

**2026-11-11 图像层回归合同补强（待运行）**：在`ResultImagePaneTests`增加输出图像重新绑定时保留原生Shape层、等待新场景回执替换的STA合同；该用例验证的是图像源切换下图形/文本不被底层清空，不将截图或算法结果替代视图生命周期证据。全量Release重新构建0错误、3302警告、18.83秒；按用户要求未运行测试或程序。

## 一、当前主线\n\n**2026-11-11 结果语义格式化首批验证**：`DeclaredPropertyList` 已沿结果声明将模块状态值1/0投影为"成功/失败"，将阈值方式内部值投影为中文语义；不改变算法结果或端口身份。Plugin.Wpf编译0错误，全量Release编译0错误、5964警告、28.87秒；未运行测试或程序。图像源切换后的图形/文本保留、Blob专用结果分组和原厂数值格式仍未完成。\n\n**2026-11-11 Blob结果展示合同重新开口**：用户人工截图确认Blob算法结果值与原厂高度一致，但模块结果页的分组、状态文本、数组/数值格式，以及图像源切换后Blob图形和文本的保留行为仍明显不一致。已固定证据 `evidence/Blob结果展示合同缺口-20261111.json`。当前结论是算法结果链具备基础，结果声明/格式化/图像publication上下文尚未闭合；不进入完成或验收结论，下一批按三层合同成片修复。\n\n**2026-11-11 原厂依赖边界与正式位置修正字段收口**：产品运行时不直接引用原厂 VM DLL，原厂程序集、Qt/C++ 类型名、资源路径和算法身份只保留在逆向证据与映射材料中。位置修正模式依据同版本 Group.xml 的 SelectWay 0/1/2 静态证据，改为中性正式输入 `input.pose.mode`，进入参数提交、保存重开和执行快照；辅助组合器只保留宿主绑定、可见性和生命周期接缝。全量 Release 编译0错误、3302警告、15.73秒；未启动程序、自动测试或生产探针。当前进入人工验收阶段，重点核对 Blob 三页、位置修正模式、参数保存重开、执行结果/图像叠加和关闭释放，未反馈项不计作通过。\n\n**2026-11-11 删除字段视觉占位分支**：按原件优先门禁，`DeclaredFieldRow.BuildSlotContent` 不再生成通用记录子行、"未设置"文本或"由专用区域处理"文本。生产已接入的颜色记录继续借用原件颜色控件；未覆盖的记录、几何和集合字段现在明确抛出未完成依赖，避免伪造可用视觉。全量Release编译0错误、5992警告、23.92秒；未启动程序、自动测试或生产探针。Blob ROI组合器、辅助组合器和页面组装链仍待按原件闭包替换。\n\n\n**2026-11-11 中性命名与原厂依赖边界清理**：确认产品代码仍有 `BlobVmFindParameters`、`BlobVmResultProjection`、`VmParameters`、`VmResult` 及 `BlobVm*` 枚举等逆向来源命名，且 Blob 视觉仍由 `BlobUiComposition`、`BlobRoiUi`、`NativeRoiUiDraftControls` 等本方组合器部分承担。已将运行时类型、属性和枚举改为中性命名，未改变字段身份、序列化键、结果端口或算法语义；新增原厂依赖边界证据。全量Release编译0错误、3308警告、22.20秒；未启动程序、自动测试或生产探针。视觉组合器和字段记录/未设置占位仍待按VM原件证据成片替换。\n\n\n**2026-11-11 结果树根顺序按VM显示声明收口**：VM结果页的根字段顺序来自原件显示声明，当前 `ResultPresentationModel` 原先按 `ToolSchema.Outputs` 顺序生成根节点，导致Blob耗时、模块状态和统计字段顺序与原厂不一致。现按 `OutputDisplay` 根节点顺序投影，未列入显示声明的端口追加到末尾，端口身份、publication、结果表和资源借阅不变。已补充结果树顺序合同与回归用例。全量Release编译0错误、5992警告、21.88秒；未启动程序、自动测试或生产探针。\n\n\n**2026-11-11 模块结果摘要行全链修正**：基于 VM 原厂结果页证据，确认 Blob 的"耗时（ms）"和"模块状态"属于工具正式输出，不应与宿主无条件追加的"执行状态/耗时"摘要混排。已在 `OutputDisplayNode` 增加原件模块摘要标记，Blob 正式输出树显示耗时与模块状态，宿主仅对未声明原件摘要的工具追加通用摘要。全量 Release 编译0错误、6089警告、54.24秒；未启动程序、自动测试或生产探针。运行顺序、视觉尺寸、结果树展开和关闭释放仍待人工核对。\n

**VM原件优先门禁（持续有效）**：任何新的代码修改必须先登记同版本 VM 原件证据、当前生产消费者、可见/交互/数据/生命周期差异、迁移或语义实现决定及验收出口。没有 VM 源码、模板、资源、XML 或运行证据的行为只能标记"运行未确认"，不得按本方现状猜测，不得以构建、测试或截图替代 VM 对照。先完成全链设计审计，再集中实施，禁止发现一个局部问题就直接追加补丁。

本批模块结果树与当前结果表的实施门禁记录见 `evidence/VM-Blob模块结果树对照与迁移决定-20261111.json`。后续每个跨链批次沿同一格式登记，不再只在代码注释或口头说明中保留 VM 对照结论。

**2026-11-11 结果与生命周期全链设计漏通（当前最高优先级）**：用户连续反馈模块结果树与VM差异大、Blob节点选中后图像/图形/文本和结果表不一致、打开调试窗口后正式结果消失，以及选择"不保存"关闭后卡在"等待资源释放"并需要任务管理器。它们共同说明输出声明、结果表、模块结果树、publication、图像/叠加、调试上下文和插件代次释放没有形成同一全链合同。暂停继续追加局部视觉补丁，先按 `VM调试窗口体感全链设计审计-20261110.html#full-chain-gap-20261111` 完成 VM 原证→当前消费者→状态/身份→资源所有权→关闭退役的统一矩阵，再成片实施。当前问题未闭合，不能以已有构建、单个页面正常或结果表局部可见宣称目标完成。

**2026-11-11 参数绑定提升为核心闭包**：用户明确要求参数绑定完整链作为参数传递核心。已纳入同一审计矩阵 `#parameter-binding-chain-20261111`，覆盖声明、候选、引用/变量编辑、接纳、保存重开、执行快照、结果来源、失效重绑定和退订释放。现有 B08 数值引用证据只作为来源，不能把局部引用控件通过当作 ImageSource + Blob 绑定链完成。下一批实施必须把图像来源、ROI、结果显示来源和普通数值绑定按同一身份、代次和顺序合同统一核对。

**2026-11-11 插件代次租约诊断与跨链修正构建**：运行代次现在记录长期租约持有者，主窗口关闭超时提示会显示"参数视图/结果视图/调试执行/正式执行"等消费者计数，用于定位资源释放断点。调试窗口打开时保留当前正式 publication 的代码修正已纳入本批，生命周期语义定为"首次打开保留正式结果，执行参数改变后清空失效结果，调试执行后替换为私有结果，关闭后恢复正式结果"。Blob模块结果元数据已按VM证据隐藏重复Blob明细和模块耗时根字段，保留单体状态命名与当前结果表，补充合同用例。关闭链异步等待和结果工作区释放继续沿同一退役顺序。最新全量 Release 构建0错误、3302警告、17.50秒；未启动程序、自动测试或生产探针。最新构建只证明代码可编译，不能替代人工关闭和结果体感验收。

**2026-11-11 首轮人工界面反馈**：用户按C盘Release手动核对输出掩膜、枚举展开和Blob三页切换/关闭，反馈"正常了"。本次确认覆盖输出掩膜无×、枚举中文呈现及三页基本导航/关闭。图像来源候选失效、ROI绘制/继承、阈值执行、结果图层、保存重开、取消/在飞排空、性能和迟到回调仍未逐项确认，不能据此宣称ImageSource+Blob完整目标完成。人工反馈已纳入现行验收口径。

**2026-11-11 Blob执行回归修正（待构建）**：用户提供的生产结果截图显示Blob执行失败，错误为`Missing required port input.roi.output-mask`。原因是上一轮为去除输出掩膜清除叉号，将该字段错误改成Required=true，旧配置没有写入该字段。现恢复Port可选，保留VM的false默认值语义，在Blob正式输出掩膜行通过`showClearButton:false`隐藏清除按钮，普通字段的清除规则不变。用户未授权桌面控制，未启动程序或自动测试。本次全量Release因C盘DLL仍被进程占用在复制阶段失败，等待用户手动退出后重建并由用户人工复核执行链。

**2026-11-11 关闭链逆向对照与阻塞修正**：REA现有调试会话证据确认VM关闭顺序为停止连续执行、解绑运行回调与设备/通信服务、`AlgorithmTabRoot.Dispose`、`DoFinish`，参数树随后释放。当前宿主的调试窗口本身沿"取消→等待在飞→排空→Dispose"实现，但主窗口关闭时曾同步调用子窗口`Close()`后立即检查窗口是否仍存在。RuntimeToolEditorWindow的`Closing`本来就会异步等待排空，因此该检查把正常的异步关闭误判为失败，主窗口停在退出准备状态，用户只能用任务管理器结束进程。现将主窗口关闭准备改为异步等待RuntimeToolEditorWindow.CloseAndDrainAsync，并复用插件目录排空任务，超时返回可重试状态，不再无限等待。全量Release构建0错误、3355警告、23.30秒，未启动程序或自动测试。原厂动态关闭回调和设备服务实机顺序仍标"运行未确认"，不能把本方修正冒充VM事实。

**2026-11-11 工作流与执行引擎独立逆向闭包**：按用户要求，工作流、节点/连线、输入快照、执行调度、结果发布、调试会话和关闭退役从工具迁移中独立出来，形成现行方案 [工作流与执行引擎逆向闭包方案](../09-现行文档/工作流与执行引擎逆向闭包方案-20261111.html)。ImageSource + Blob 作为真实载体验证，不再把全工具落地作为引擎逆向前置。原厂证据沿 `DynamicParamsTabControl`、`BottomCommand`、`VmModule.Run`、`ModuleManager.SelfRun`、`Window_Closed`、`AlgorithmTabRoot.Dispose` 和 `DoFinish` 建立映射；原生上游准备、算法中止、设备释放和事件线程仍标"运行未确认"。

用户随后提供了基本参数页截图，画面中输出掩膜没有×，ROI区域的图像类型、创建方式、形状、屏蔽区创建和位置修正均可见。截图窗口处于较小尺寸，字体与间距按窗口整体缩放，不能据此判定原件设计尺寸差异；该截图作为人工反馈留存，完整尺寸、交互和其余链路仍按待验项记录。

**2026-11-11 输出掩膜回归处理**：用户生产截图确认上一轮Required=true修正导致Blob执行缺少`input.roi.output-mask`。该字段已恢复为可选，正式Blob行以false投影并隐藏清除按钮，保留VM开关无Unset分支的视觉。当前代码待用户退出占用进程后重新构建，未启动程序或自动测试。

**2026-11-11 用户反馈ROI输出掩膜出现原厂没有的×**：已按用户原厂截图和同版本AlgorithmTab.xml确认OutputMaskImage是普通RW Boolean、默认False、无Unset分支；本方×来自Boolean原件模板对可选Port显示ClearVisibleA，而BlobImageRoi.OutputEnabledId此前错误声明Required=false。现改为Required=true，默认值、字段身份、切换提交和执行输入不变；新增合同用例断言Required/Constant。修正源码尚未构建或运行，证据 `evidence/Blob输出掩膜清除按钮原件对照-20261111.json`、主审计roi-output-mask-clear-action-20261111节和控件台账已同步。用户手动核对项：输出掩膜和位置修正都只有开关，不出现×；保存重开后状态一致。当前Release仍可能被用户程序占用，不擅自关闭，待用户退出后再构建。

**2026-11-11 生产探针正式宿主资源覆盖补强（待构建）**：在不启动程序/测试的约束下，修改RuntimeEditorProductionProbe：初始化正式`SunEyeVision.UI.App`资源图，而不是只加载Plugin.Wpf共享资源；对ImageSource与Blob每个实际页增加可见文本旧占位/Entry全文检查、高级参数默认折叠检查、枚举展开项中文标签和打开列表不改变接受值检查。既有探针的正式节点、字段、捕获/回执、结果reader、底栏命令及关闭排空覆盖保持。当前C盘Release的Plugin.Wpf.dll仍被用户运行中的程序占用，本轮全量构建失败MSB3027/MSB3021，故探针增量未编译、未运行，不能沿用旧结果；不操作用户电脑，等待用户自行退出后再构建。总目标仍未完成。

**2026-11-11 图像来源/关闭链与集中人工验收入口**：复用原GetFrontParamItemsOperation/GetSelectedCombinationOperation/SetCombinationSourceOperation及ImageSourceGroup静态证据，确认前置IMAGE候选与接受订阅投影不等于刷新时自动首选或写值。正式ConnectionBindingPolicy记录自动连线OriginId，删连线保留重绑定原因；DeclaredFieldRow.ImageSource按候选快照、接受值、代次及退役门禁投影，候选失效不改引用。窗口关闭沿CloseAndDrainAsync→CloseDebugAsync→DisposeAsync，事件/模板来源按已有退订释放链；失败/取消/实际排空仍运行未确认，不冒充VM行为。本批未改代码、未构建或运行任何程序/测试/桌面读取。原主方案current-release-manual-chain-20261111节已合并六阶段完整人工路径：节点/来源、三页/高级、数值/引用、ROI/修正、执行/图像/结果、保存重开/取消关闭；各项未反馈均保持待验。后续按同一C盘Release收集完整反馈，运行期间不覆盖产物，不以静态映射或前批构建宣称总目标完成。

**2026-11-11 结果显示静态生产链复核**：七组可编辑图形的默认显隐/OK与NG颜色/透明度/线宽与同版本Display.xml一致，文字字号6..72步长1、透明度步长0.1有Group.xml原证。沿BlobDisplayUi→正式显示字段→AdmittedToolConfiguration/ResultDisplayFields.Capture→DocumentSession.GetNodeResultPresentation→MainWindowResultDisplay→ResultWorkspacePresenter的方案/节点/publication/帧/坐标/代次校验→NativeResultViewport原件投影复核，结果表和高亮沿同一publication借用，复用正确实现。BlobResultDesignData有设计器门禁，未发现生产因示例重复建表，不删初始化。原英文文本XML与中文截图的动态桥接、轮廓声明线宽与点集绘制关系仍运行未确认，未凭XML局部差异改画法。本批仅固定消费者与证据，代码未改，不重复构建；未运行程序/测试/探针或桌面读取。原主审计result-display-consumer-closure-20261111节、控件台账及 `evidence/Blob结果显示默认声明与生产消费者-20261111.json`同步。实际图像/二值图切换、即改即显、保存重开、节点切换、关闭释放与性能仍待整链验证。

**2026-11-11 默认值/边界/调节步长集中修复**：按同版本AlgorithmTab核对104字段的302项默认值、上下界、步长及27个范围父级，发现结果判定12组24端点统一0.01与原件不符，沿原FloatBettween_sub.SliderTickFrequency及本方DeclaredRangeRow正式消费者确认影响调节交互。现面积/总面积、质心/中心、Box宽高、周长、长短轴步长改为原件1，Box角度改0.1，显示两位小数及边界/默认值不变。原XMLMinAxisRatio两个相同MinValue=0.01已区分记录，不误作本方异常。修正后上述302项和27父级静态一致，正式参数合同用例增加步长与精度断言，编译未运行；全量Release0错误、3308警告、18.34秒。原主审计numeric-original-step-closure-20261111节、控件台账和 `evidence/Blob默认值与数值边界原件复核-20261111.json`同步。未操作桌面、未运行程序、测试或探针；实际箭头/滑条行为、性能及总链验收未完成。

**2026-11-11 ROI完整组装与正式输入静态复核**：原RadioSelecter语言列宽为中文89/英文165，Ex2明确复用同一模板；本方两槽单选硬编码110导致ROI区域类型、检测/屏蔽创建错列，已改按原件语言列宽。沿InputMaskImageGroup/ExternROITypeGroup/AssistGroup→NativeRoiUiDraftControls/BlobSupportedWindowState→BlobTool.ExpandChanges/SelectExecutionInputs→AdmittedToolConfiguration正式修改/准入调用复核，保留正确的图像模式排除输入、检测继承隐藏清源、屏蔽隐藏保留但切绘制清源、修正隐藏清叶字段及交互退役；不无证统一清空隐藏来源。真实单选选择/退役用例补列宽断言，已编译未运行；全量Release0错误、5945警告、24.59秒。原主审计roi-radio-column-and-transition-20261111节及 `evidence/BlobROI组装与正式输入复核-20261111.json`同步。未操作桌面、未启动程序/测试/探针；完整ROI实机交互、性能和生命周期仍未验，不宣称完成。

**2026-11-11 别名字段及全部枚举名称闭包**：沿BlobVmFindParameters.FromSettings/ApplyTo和AssistGroup/Assist0核对剩余9个非同名声明字段，连同上批95项共104个字段名称有原件来源；29个枚举项逐项记录原件Name/Value/IsImplemented/DisplayName，原件均可实现，没有新增隐藏或禁用。修正二值化图输出、圆形度使能、输出无序/有序轮廓及排序项目的自拟缩写，正式键、顺序、算法转换不变。当前XML与104字段标签、27范围标题、29候选标签逐项静态一致；该名称闭包不等于控件全行为闭包。最终全量Release0错误、3302警告、19.74秒；未运行程序、测试、探针或桌面读取。主审计native-alias-choice-label-closure-20261111节、控件台账及 `evidence/Blob别名字段与枚举项原件映射-20261111.json`同步；图像来源/ROI交互、结果显示、异步及性能仍须继续整链核验，目标未完成。

**2026-11-11 原件标签与范围标题集中修正**：按当前同版本Blob AlgorithmTab.xml字段bindingName/Name及原件zh-cn资源逐项匹配，校正RECT宽/高使能、轴比范围、Blob个数为0、Blob总面积等自拟文案。27个范围组按原件IntegerBettween/FloatBettween真实父节点独立迁入显示名，端点仍保留原字段名称；Blob XML增加pairLabel，沿既有FieldLayout.PairDisplayName进入DeclaredRangeRow，删除中文"下限→范围"推导，不新增参数值模型或视觉链。公共声明拒绝无PairWith或空范围标题，Blob原范围合同用例补充范围/端点名称分离和关键原厂标签断言，已编译未运行。全量Release0错误、6089警告、33.68秒；未操作桌面、未启动程序、测试或探针。原件仍把运行参数声明为普通Category，当前无删除页内标题的动态证据，保留并标明截图滚动/动态状态未确认。原主设计native-label-and-range-contract-20261111节、控件闭包台账及 `evidence/Blob标签与范围组原件映射-20261111.json`已同步；整体体感、交互及性能待用户后续手动核对，总目标未完成。

**2026-11-11 枚举样式集中修复构建**：用户确认已退出程序后，执行当前worktree全量Release构建，0错误、5945警告、22.23秒。下拉条目共享模板与归档原件ControlTemplate XML逐字一致；正式枚举行不再继承宿主隐式ComboBoxItem样式，禁用及说明扩展保留。图像来源仍继承NativeInputFactory内的原件样式。已补充"宿主隐式条目模板存在时，正式弹出项显示中文、无Entry全文、选择写回正式枚举键"用例，并与ROI默认投影、构造失败清理、底栏父级/命令用例一起编译；全部未运行。证据与本次Release控件DLL哈希见 `evidence/Blob枚举弹出项原件样式修正-20261111.json`。未启动或操作程序；待用户手动核对阈值方式、极性、轮廓类型的展开列表、选择回显和关闭重开。此结果仅为本批构建通过，不代表Blob整窗或总目标完成。

**2026-11-11 用户停止桌面控制（最新约束）**：用户明确要求"不控制电脑，需要什么由用户手动测试反馈"。立即停止窗口读取、激活、点击、程序启动等全部桌面操作；后续仅做源码/原证分析、代码修改、构建及测试用例维护，不运行自动测试。上批底栏循环修正后全量Release0错误、5945警告、22.52秒；重新打开的C盘进程及Blob运行参数页已由此前授权范围内的窗口清单和可访问性树确认，窗口不再停在原错误对话框，但不得据此宣称三页和全部生命周期通过。用户新截图确认阈值方式/极性弹出项显示Entry对象全文：本方枚举模板为支持不可选项覆盖ItemContainerStyle，错误继承宿主隐式ComboBoxItem样式，退出原件条目模板。现从已有原件SourceComboBoxes样式提取同一条目模板为SourceComboBoxItemStyle，原ListViewComboBoxStyle及枚举扩展样式共用，保留禁用/提示绑定、ValueA身份和DisplayNameALang显示。该增量XML语法已检查，尚未重新构建、运行或人工核对；不操作仍运行的程序。

**2026-11-11 C盘正式窗口阻断定位与修正**：已成功启动本worktree Release，原生窗口清单确认完整C盘路径；实际错误对话框与用户截图一致，不能再把问题仅归于D盘旧产物。实机同时暴露ROI区域类型原整数单选声明拒绝、未完成字段行清理的空宿主委托异常，以及WPF逻辑树深度异常。现已修正显式默认值单选的编辑器Required投影（正式可选Port和写入回调不改）、构造早期失败清理的空检查、底栏Reset内容错误引用祖先框架的父子循环（原件模板直接绑定祖先命令/可用状态）。补充三项生产消费者/真实窗口回归用例，未运行。首次构建因运行进程锁DLL失败；用户已明确关闭程序，随后单选/清理修改全量构建0错误、3349警告；底栏修正后的最终构建正在进行，三页尚未重新核对。原主设计的release-window-startup-failures-20261111节记录归因和边界，不宣称整个窗口完成。

**2026-11-11 当前实机与启动核对**：用户明确允许启动当前worktree的Release，仅核对Blob三页界面，不运行自动测试或算法；该授权覆盖下文历史"不启动程序"表述。用户手动启动并确认的路径是 `D:\MyWork\SunEyeVision_V2-param-window-datatree\Release\SunEyeVision_v1.0.0\SunEyeVision`，原生窗口清单亦确认该路径；它不是本C盘worktree产物。C盘Release最新全量构建0错误、3385警告，尚无成功显示的C盘窗口证据。启动源码确认SingleInstanceCoordinator按Windows用户与Session标识单实例、不按安装目录区分；第二个实例会向已有实例转发激活并退出，符合本次C盘进程短暂出现后退出的现象。不能把D盘界面当作C盘构建的视觉验证；保留用户D盘会话，不擅自关闭或丢弃未保存内容。后续需退出D盘实例后再打开C盘正式Release核对，不使用隔离测试模式冒充正式启动。

**2026-11-11 用户实机纠偏（最高执行优先级）**：用户反馈工作11小时后，打开程序的Blob分析UI仍无改善。最近推进集中在图像源存图、诊断和资源接缝，不能算作Blob整窗原厂化交付。停止这些旁支的新增扩展，返回用户三页原图与实际Blob窗口的完整差异归因及集中实施；先核对正在使用的产物，再沿入口、组装、资源、模板及消费者查明可见差异。当前进程路径未核实，CIM读取拒绝访问，Get-Process未取得SunEye进程；不得据此归咎用户启动旧版本。保持不启动测试或程序的要求，可观察用户已打开的窗口。此前构建成功不代表UI改善。存图逻辑引用身份修补尚有本轮未最终构建改动，不沿用上一轮编译结果覆盖；保留为进行中，不再扩展其功能范围。

| 事项 | 状态 | 关键结论 |
| --- | --- | --- |
| 统一开发基线 | 已建立 | `main` 指向合并提交 `b895d697e`（双父：重构分支 `f5e6b8fde` + 旧 main `d44904f38`，164 个旧提交全保留）；回退点 `backup/main-before-sync`；`origin/main` 尚未同步 |
| 数据目录启动门禁 | 实施中（代码未修） | 已定案：数据根写程序目录 `App.ini` 的 `[Data] Root`，不弹「选择软件数据目录」；退出 `data-location.json`、`suneyevision-data.json` marker、`schemaVersion` 协商 |
| main 控件原件回补 | 分批进行 | 按原件映射表回补 55 个控件提交 + 72 个验证夹具提交，不做逐文件人工合并 |
| 工具身份合同 | 已定案 | 发布态才有 `release-payload.json` + `ToolGroups.xml` 强准入；开发态 `dev\\Debug\\plugins\\<Tool>\\` 只有 dll/pdb/deps.json |
| 旧 Plugin.SDK 退役 | 已完成 | 现行解决方案消费者 0，工具消费者 0，源码实时扫描 0，`src/Plugin.SDK` 目录条目 0；门禁证据见 `docs/collaboration/evidence/PluginSDK退役门禁-20261108.txt` |

## 2026-11-10 参数页原件化重构（任务卡：一次性执行完，不再调研）

**目标**：参数页行内容改为原件模板驱动（XAML DataTemplate + 模板选择器），删除自研逐字段 C# 控件构造；完成后统一验证，再交人工验收。**执行时不做新的调研与决策，照卡施工；每步构建闭环。**

**新增最高验收门禁**：调试窗口整体使用体感必须沿 VM 原厂完整链核对。入口、首屏、页签切换、模板物化、引用/ROI 交互、提交回执、关闭排空和资源释放分别记录架构、组装时序、控件映射三类差异。局部测试通过不等同于体感达标；没有 VM 同版本动态证据的行为标记"运行未确认"。

**用户最新纠偏（优先于下文历史施工与测试安排）**：现有测试通过但成品与 VM 实现和体感差异较大，说明现有用例不足以证明迁移一致性。先完成全链设计差异归因，再集中实施；预期行为必须可追溯到 VM 同版本源码、模板、资源或运行证据，不能从本方当前实现反推预期。覆盖布局与组合、默认与联动状态、鼠标/键盘/焦点、引用及 ROI、切页状态保持、算法输入输出与边界、取消关闭及响应耗时；性能绝对门限只证明本方预算，不证明 VM 等效。按用户最新要求不启动测试或程序，保留完整验收用例和未验状态，实施完成后由用户统一人工验收。不得以构建成功、绿测或文档齐备替代原件一致性结论。

**Blob 闭口口径补充**：本批的 Blob 交付单元同时包含 UI 与算法双闭包。UI 的窗口、参数页、引用、ROI、运行参数、结果显示和生命周期，必须与 Runtime 的输入快照、阈值/软阈值模式、检测/屏蔽区域、位置修正、筛选排序、输出与结果 reader 使用同一字段身份、资源身份和代次合同；不能把"Blob Runtime 测试通过"或"窗口能打开"单独记为 Blob 全量完成。VM 算法动态未取得的部分标为"运行未确认"，不以 HALCON 结果猜测原件语义。

**两工具共用链路**：用同一方案中的 ImageSource → Blob 验证后续工具的架构接入基线。整链从工具准入、工具箱创建、节点样式及交互、连接和来源订阅开始，贯通设置工厂、三页原件组装和 ROI、执行捕获、阈值算法、结果 reader 与图像显示、底栏命令、保存重开、取消关闭和资源释放。每项追踪到正式生产消费者，并区分本方回归、原件静态对照和人工体感验收。

**用户再次确认的交付目的**：以 ImageSource + Blob 的完整生产链奠定后续工具开发基础。公共合同、声明驱动控件、执行与显示、编辑和资源生命周期必须通过这两个实际消费者贯通；不以两个独立窗口能打开代称架构完成。原主设计已补充两工具架构基线及后续复用要求。本次仅固化范围，未新增代码、构建或运行结果；不启动测试、程序和探针的最新要求继续有效。

**模块状态出口实施（2026-11-11）**：已按归档 Process 入口置0、统一出口按返回值置1的链接入 ImageSource 的 Int32 模块状态。特别保留采集失败计数写入成功后模块状态1、宿主仍Failed且无图/SN的区别；处理失败0、处理成功1，准入/身份/取消/抑制不造值。原件 CustomVisible=false 通过公开输出显示元数据贯通声明预览、正式快照和publication，值仍可由reader读取，不新增可见参数行。原证哈希、条件、消费者及未确认项见 `evidence/ImageSource模块状态出口与消费者-20261111.json`；新增用例未运行；最终全量Release 0错误、3302警告、13.90秒，命令和源码哈希已记入同一证据。原生错误码全映射、原件动态、完整窗口体感及方案存图等剩余项不因本批收缩。

**拼接原码实施（2026-11-11）**：归档 StitchImageOutput 与本机安装DLL静态指令共同确认，历史宽度不符及裁剪高度越界返回0xE0000502；外部clear-width-rejected/camera-invalid-stitch记录作交叉支持。现沿工具内部处理异常→Diagnostic可空NativeErrorCode→同一失败输出/快照→publication传递，宿主诊断Code仍独立。采集、准入、身份、未分类读图/内存/清理异常不套码，不将原码缺失写成0。已补本地宽高拒绝、相机拼接、非映射异常及快照/publication原码保留用例，未运行；全量Release 0错误、6087警告、23.01秒。原件正文、当前安装DLL哈希/指令及消费者见 `evidence/ImageSource拼接错误码原证与消费者-20261111.json`。未启动测试、程序或探针；完整错误码表和整链动态验收仍未完成。

**目录初始列表实施（2026-11-11）**：核对方案存图消费者时确认归档SetParam在接纳SubscribeFolderPath后即更新列表，本方投影却总置空且普通刷新清空回执列表。现初次绑定/目录接纳变化复用正式取图的纯过滤与自然排序，来源/目录/订阅字段变更戳区分重置；普通刷新保留行，正式回执继续遵守RefreshFolder。没有新增watcher、取帧、SN或游标推进；目录错误走既有呈现错误回调，退出恢复手工列表，回调退役拒绝安装。新增实际UI会话用例已编译未运行。首次编译漏IO命名空间已修正，最终全量Release 0错误、3302警告、14.28秒；未启动测试、程序或探针。原件摘录和消费者见 `evidence/ImageSource目录初始列表原证与消费者-20261111.json`；方案存图仍未实现，原机初始选择及完整体感仍未确认。

**存图开关扩展依赖（2026-11-11）**：发现SolSaveImageData使用ExtensionParamUserControl的BooleanTips外部字典，其提示是原开关旁的状态文字，并非普通Boolean的标签ToolTip。现已将真实模板、既有BooleanControl/两张switch图、原本地化绑定、提示布局和FieldRowModel已接纳值投影接入统一模板链；普通布尔与带提示布尔均在拒绝提案后重发接纳值，修正TwoWay目标可能残留新状态的问题。冲突声明在物化前拒绝。固定安装件SHA/MVID与原件XAML/模型/字典哈希，见 `evidence/BooleanTips原件模板与消费者-20261111.json`。实际控件初值/切换/拒绝/退役及声明用例已编写未运行；最终全量Release0错误、3302警告、14.17秒，命令和源码哈希记入该证据。ImageSource生产存图字段和完整持久化消费者尚未接入，没有放出假开关；本批是已查明依赖的迁入，不代表方案存图完成。

**显式列表存图生产实施（2026-11-11，进行中）**：已将local.save-images接入原件BooleanTips、公开资源声明/指纹、保存副本捕获、编码附件校验、候选准入、会话资产拥有者及统一路径解析；图像条/正式输入/私有调试沿既有解析器消费，Runtime与Blob无新增资源模型。原地址与内容共同确定身份，同一外部文件一次捕获只读一次；前120项收集附件，余下独立文件保持外部引用并由现有保存回执提示。关闭存图只在输出副本恢复外部地址，缺源有保存回执；保存/自校验不落临时文件或改活字段/历史。候选完整准入后、发布前统一写出附件并持有读锁；既有输入排空后关闭读锁、清空编码载荷及删除自有目录。新增损坏/拥有者/数量/预算/转移释放、缺源保存不替换文件、跨目录重开与关闭存图、实际BMP图像源→Blob用例，均已编译未运行。最终全量Release0错误、3302警告、16.07秒；未启动测试、程序或探针。证据 `evidence/ImageSource显式列表存图生产链-20261111.json`。目录运行列表快照尚未接入，当前在存图捕获明确拒绝该模式；跨方案复制资产转交、性能及完整视觉/交互仍待核，不能据此宣称方案存图或总目标完成。

**统一验收测试包口径**：实施阶段不逐点启动测试；完成整批代码后一次性运行。测试包必须覆盖：ImageSource + Blob 打开/首屏/重复 Tab/换节点/保存重开；字段编辑、枚举、数值上下界、范围双端、引用候选/清除/变量、ROI 本地/继承/位置修正；执行/取消/结果 reader/结果显示/底栏命令；窗口关闭、退订、在飞任务排空、迟到回调拒写；以及首屏、首切页、重复切页、整页物化的性能阈值。测试通过仍只是本方行为门禁，必须另有 VM 原件静态映射和截图/运行对照，不能以绿测替代 VM 体感验收。

**已定结论（证据齐，勿重查）**：
- 原件机制：行内容由 `MyDataTemplateSelector`（`x:Key="mydt"`）按参数类型从 `paramusercontroldatatemplate.xaml`（3995 行，键：`Default/Boolean/BooleanCheck/AddButton/TextLeft` 等）选 DataTemplate 实例化；原件列表/行壳 `ParamListView`/`ParamUserControl` 已迁移到我方 `Themes/Native/Composition/ParameterPresentation/`。
- 我方缺陷：`DeclaredFieldEditor`（`src/Plugin.Wpf/Fields/DeclaredFieldEditor.cs`，506 行）构造即 `Render()`（:167），内建 `NativeReferencePresenter`（:208）；范围行 `NativeRangePresenter` 每组再组合两个输入。实测：编辑器 16ms/字段、范围 22ms/组；Blob 运行参数页 35 字段 rows=1076ms，结果显示 52 字段 rows=1770ms；三级计时（`LastEditorCtorMs/LastRowAssemblyMs`）可由探针复测。
- 已完成的准备（勿回退）：判定组已归位结果显示页（F1，测试 45/45）；死代码草稿面板已删（`NativeThresholdUiDraftControls/NativeUiDraftRange`）；空闲预热已删（按原件按需建页）；`NativeDeferredContent` 已加（行内容延迟实现，模板化后删除）；`ParamListView.xaml` 已启用 Recycling 虚拟化 + 分组虚拟化；性能埋点保留（PROBE-KEEP）。

**实施步骤**：
1. 迁移 `docs/07-工具逆向/decompiled/XmlUi/styles/paramusercontroldatatemplate.xaml` → `Themes/Native/Composition/ParameterPresentation/resourcedictionaries/ParamRowDataTemplates.xaml`；先只保留 Blob 实际用到的模板族：`Default`（数字/文本）、`Boolean`/`BooleanCheck`（开关）、范围组合（IntegerBettween/FloatBettween）、枚举下拉、引用链接；其余模板不入库（YAGNI，等其它工具接入时再补）。
2. 迁移选择器与依赖转换器：`MyDataTemplateSelector` + Blob 用到的转换器子集（`FgConverter/WidthConverter/HeightConverter/Boolean2VisibilityReverse/EqualConverter/NumCompareConverter` 等），命名空间归 `SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation`，数据上下文改绑 `DeclaredFieldState`+`FieldPresentation`（值/校验/引用提交逻辑保留在 C# 状态类，视觉全部进模板）。
3. `DeclaredFieldsView` 行内容改由选择器生成：`BorrowRow` 的 `view` 参数改为模板宿主（ContentControl + ContentTemplateSelector），删除 `new DeclaredFieldEditor(...)`/`new NativeRangePresenter(...)` 的视觉构造调用。
4. 删除：`DeclaredFieldEditor` 的视觉构造路径（状态/校验/提交/引用逻辑改为纯逻辑类保留）、`NativeRangePresenter` 视觉组合、`NativeDeferredContent`。不留双轨。
5. 构建闭环：`dotnet build SunEyeVision.slnx -c Release --no-restore`（注意：测试须先构建再 `dotnet test --no-build`，否则 SHA 封签 mismatch）。
6. 统一验证：`dotnet test`（Blob 45/45 + 全量 UI.Tests，已知既有失败白名单：EditorWindowSessionTests.Actual_tool_editor、AboutWindow/BrandingLogo 主题资源、ShellLayout 载荷根）；剖析程序复测 `dotnet run --project tests/RuntimeEditorProductionProbe -c Release --no-build -- <仓库根>`。

**验收标准（人工验收前必须全过）**：单字段 ≤5ms；Blob 运行参数页 rows ≤300ms；开窗 ≤600ms；切页 ≤150ms；外观与原件截图一致（`docs/collaboration/evidence/VM_BLOB_USER_UI_SS01~08_20261026.png`）；测试白名单外 0 失败。完成后输出统一验证报告 + 人工验收清单，等用户验收，不自动进入方案测试技能。

**2026-11-09 GitHub 版本同步、Release 构建与启动验证**：本地 `main` 从旧基线 `9603e18d` 快进同步到 GitHub `origin/main` 的 `821858528aa60e4a9d502dfb8d1726bdd97a9e09`，同步前创建备份分支 `backup/main-before-github-sync-20261109`（备份提交 `9603e18d4429afe8db01ca84783356b05c816c2b`）。全量 Release 构建（先补 `dotnet restore` 再 `dotnet build SunEyeVision.slnx -c Release --no-restore -m:1`）成功，产物位于 `Release\SunEyeVision_v1.0.0\SunEyeVision\`；启动 `SunEyeVision.UI.exe` 验证通过，窗口显示"SunEyeVision · 起始页"，工具加载由用户人工确认正常。`log4net 2.0.17` 的 `NU1902` 警告及原有 nullable/XML 文档警告未作阻断项，本轮无编译错误。

**2026-11-10 一次性批次回归**：全量 Release 构建 0 错误；Blob Runtime `45/45`。UI 三项 Blob 调试窗口用例中 1 项通过，2 项失败，分别暴露 ROI 视图中重复引用文本控件和正式提交时数值范围校验失败。该结果只作为整体修复输入，不记作全链完成；生产探针需在下一轮整体修复后重新执行。

本轮按 VM 对照先修正两处设计边界：数值行模板同时把业务范围投影到原件控件的 XML 范围属性，避免 `ThresholdSoftness=254` 被控件默认上限 100 拒绝；结果页移除"基准点/运行点"旧自研显示行。历史判断曾将默认截图未显示解读为无对应声明，后续静态复核已更正。按用户要求，本轮不启动测试。

随后又清理了 Resource 字段的自研资源文字占位：资源端口按 VM 引用模板分类，图像来源仍由来源组组合槽承载；本轮完整 Release 构建复核 0 错误（3298 个既有警告）。测试、生产探针和人工 VM 视觉验收均保持未执行。

参数闭包续查发现：轮廓类型在 Freeze/ReadSettings 中被布尔开关覆盖，ApplyTo 又将类型合并回开关；已依据原件 BlobFindParam 独立字段声明改为分别往返，并编写六种组合的参数物化/冻结回归用例（未运行）。已移除窗口对 Runtime 已消费的轮廓输出和结果判定的过期拒绝；位置修正、本地 ROI 组合及最大内接矩形的真实缺口仍保留，未宣称接通。设计审计已同步差异、源码定位及证据边界。本次增量未构建、未启动测试或程序，上一轮构建结果不能覆盖本次增量。

ROI／Assist 整链静态复核已定位结构性差异：VM 按信息选择 FIXTURE 组合、按点选择 POINT 组合、按坐标选择 float 来源；本方把按信息展开为 Affine2D 内部字段，另两方式为不写草稿的 ui-only 字段。VM InputMask 另为 IMAGE 组合，并非本方 Region 端口。原件八个相关组及两种输入组合已按文件哈希固定在 `evidence/VM-Blob组装与输入组合原件摘录-20261110.xml`，设计审计记录完整替换边界；需沿同一正式输入合同实现三方式及掩膜消费，不以局部控件去重或移除保护代替。SetCombinationSourceOperation 已核到 RelateIO/RelateIndex 写入，关闭的 CurValueA setter 副作用还需查证。本轮未启动程序、测试或构建。

Assist 绑定语义续查：已确认 CurValueA→OnPropertyChanged→TriggerBusiness→Trigger→SetCombinationSourceOperation 的置空解除链（值变化、触发未抑制、Owner/目标 IO 有效为条件）；GetSelectedCombinationOperation 的初始化是无触发读回，并区分直接订阅和派生只读来源。原设计审计新增八项原件行为验收合同及宿主复用位置。十项修正输入的算法缺省值、旋转/尺度顺序仍未确认，不推定等于现有仿射矩阵；未执行运行验证。本工作区实际仍为 c5e8901df detached HEAD，指定 feature 分支被 D: 原 worktree 占用；本轮没有切换、修改该工作区或 main。

本批模板物化继续实施：输入页本已强制仅引用，但 BuildSlotContent 按 Constant Record/Unset 再造子控件，越过了选择器。现统一以已选模板决定视觉路径，已注册模板的全部值状态不再进入 C# 槽位构造；显式组合槽、图像来源及区域来源保留原入口。由此修正引用记录内部字段展开和普通未设置字段覆盖 XAML 模板的问题。三方式及掩膜的原始语义缺口仍未闭合；旧记录引用的 D:/MyWork/REA逆向测试 两份 B08 定点补证原文在本机路径不存在，未将历史摘要当作取得原文。未启动构建、测试或程序，主设计同步实施边界。

交互接线续批：IntegerRadio 仅改变外观别名但值投影/Checked 接纳识别的是 RadioSelecter，因此统一解析到 RadioSelecter/RadioSelecter3，移除额外包装模板；图像来源重配增加旧选择器退订、代次及退役检查，防止来源回调重入后旧控件重新安装。新增 ParameterTemplateInteractionTests 覆盖选择写回、退役拒写、来源重入替换（未构建/未运行）。同时发现并确认 DeclaredFieldsView.Assist 已有十五角色、批量清除与完整性逻辑，正式 options 接线亦已存在；Blob 尚未消费，不能再称缺公共 Assist 能力。主设计已更正复用决策，后续接入现有声明树而非新建控件。

上述集中批已全量 Release 编译通过（0 错误、5996 警告、28.66 秒；带 HalconSourceRoot，命令/源码哈希见 `evidence/参数模板集中实施-Release编译-20261110.txt`），没有启动测试、探针或程序。已定位迁移后的逆向仓库 D:/MyWork/Rea逆向，核收 FIXTURE 字段/缺省尺度与 Blob ROI 分支的既有报告，原文及哈希见 `evidence/Blob-迁移后逆向仓库定点回件-20261110.json`；四个尺度公共缺省为 0，不可沿用示例默认 1 冒称原件；实际变换公式、零尺度执行策略和掩膜像素规则仍未证。报告引用的 native C 原文件在迁移路径缺失，未把报告误记为重新反编译或运行通过。

模板生命周期续批：修复 StringConfig_sub 与 ButtonSelecter_sub 共用 SubDataA 导致文本会话覆盖引用会话的问题，两个模板分别绑定 TextDataA/ReferenceDataA，仍共用唯一字段状态；引用输入随模板物化重新挂接，文本弹层按自身会话定位。关闭挂起与子行释放纳入异常聚合清理，单项失败不跳过其他释放。新增三次模式切换、实际控件 DataContext、常量恢复及释放投影清空用例。此增量尚未构建/运行；不沿用上一构建结果宣称通过。完整 Assist/FIXTURE、图像掩膜及整窗 VM 对照仍未完成。

按用户要求启动全部 Blob 消费控件的原件复核：原 AlgorithmTabRoot 递归展开 9 个 GroupLinkItem 引用组，固定 247 条命名声明（含页签、分组、控件与条目，不是独立控件数或完成数），原文件哈希/层级/操作名见 `evidence/Blob控件原件声明展开清单-20261110.json`。已重建 `docs/03-测试报告/2026/11/Blob控件依赖闭包台账-20261110.html` 的现行结论和完整消费者清单，旧"参数页无需动作、pending 均无关"的推断转入历史保留。用户提供的 D:/MyWork/Rea逆向/docs/reverse-plan/index.html 已读作参考，并核对 UI-C05–09/C12 关联正文；目录加载和 FrontendEdit 设计器证据不得转签为 Blob 参数窗证据。模板资源/代码继承与事件的逐项闭包仍待核，不以声明枚举完成代称全控件复核完成。

底栏连续执行实施：依据 BottomCommand 静态源码，将硬编码禁用的连续命令接入 DocumentDebugSession 串行循环，复用正式捕获/执行/结果接纳；停止取消、关闭等待单次及循环排空，回调重入取消后禁止新捕获，重复 Loaded 不重复订阅。补充真实输入准备期间停止/重启、关闭拒写、准入重入用例（未运行）。全量 Release 编译0错误、6028警告、32.68秒，覆盖本次及上一文本/引用模板增量；证据见 evidence/连续调试与模板会话-Release编译-20261110.txt。宿主 await 完成后300ms与VM独立轮询的实际相位不保证一致，未宣称动态等效。主设计、控件台账同步；未启动测试、探针或程序，Assist/FIXTURE及图像掩膜等剩余范围不变。

Assist完整输入树续审取得新的原件正文：迁移仓库 docs/architecture-recovery 的 VmIO.RelateIO、VmModule.Subscribe/UnSubscribe 证明组合递归写叶，组合读取由叶重建，混合来源按只读摘要呈现，索引递归；证据固定 evidence/Assist组合订阅递归原件证据-20261110.json。主设计修订为十叶唯一来源事实、根/点选择投影和原子接纳，不能直接将已有十五独立字段组合视为已等价。当前正式输入与设置视图分离的跨边界提交亦已定位。另核到 BlobSession 仍合并轮廓类型输出门控且 ReadBoundary 无模式参数，参数往返修正不等于有序/无序算法闭合。此轮为完整设计与证据进展，未修改产品、未运行测试/程序或重复构建。

活动XML轮廓链清理：确认原件 BolbOutLineEnable 控件处于注释，正式窗口仅有三值 BlobContourType；同步删除本方 OutputBoundary 声明/设置/旧布尔投影与执行门控，消费者统一枚举，顺序改为不输出/无序/有序。此前六组合独立往返结论由本次活动树证据替代，原历史保留。全量Release编译0错误、3308警告、23.94秒；未启动测试或程序。集中核对六组枚举，五组声明顺序对应，排序特征仍缺原件五项且现有选择器拒绝负键，缺口已列主设计和 Blob六组枚举原件对账-20261110.json；有序/无序提取语义仍未完成。

用户新增原厂视觉证据：9张Blob三Tab截图，明确"原厂3个tab展开高级参数的截图 默认是不展开的"。已原样归档 evidence/VM-Blob原厂三页截图-20261110/（含SHA256清单与HTML图集）。默认高级参数收起；展开截图用于完整内容/滚动位置对照，不作为默认首屏。跨Tab或重开是否保留展开状态仍未确认。排序续批补齐五项声明与同一候选特征消费者，角度容量选择允许有限负键；原件参数注释定义Box角度/宽高、二阶中心矩角度、Box短长轴比，测量沿既有HALCON适配，非VM数值等效声明。新增13特征生产链及正负角度限数用例（未运行）。首次编译发现RequireKey签名遗漏已修，最终全量Release 0错误、3308警告、15.39秒；未启动测试/程序。

原厂截图组装纠偏实施：NativeAdvancedPresenter原本默认false，问题为XML把高级字段放入普通组。现运行页19个普通声明/38个高级声明，结果判定10个普通声明/36个高级声明（均含条件字段，不是同时可见行数）；保留全部104字段身份。填充阈值移至查找个数后，轮廓类型移至面积范围后，Blob/二值图像随后；圆度/矩形度移至长轴后、质心偏移前。结果页从质心X起归高级判定。同步将BlobRunUi过期8项排序准入改为正式枚举，避免新增5项仍被UI拒绝。补充原厂三页分组/顺序用例，未运行。全量Release0错误、3308警告、17.13秒；未启动测试、探针或程序，实际WPF外观待统一验收。

三页数值声明续审：固定Blob参数数值声明对账-20261110.json（实施前原始字符串快照，十六进制/小数写法差异不代表数值差异）。活动XML确认六处真实默认值差异，现XML及BlobVmFindParameters同步改为矩形宽/高100–200、周长/长轴下限10，稳定字段ID不变；新建及正式参数往返用例已编写未运行。原证见Blob六项筛选默认值原证-20261110.json。轴比上限最小值、Blob个数上限最小值涉及父级范围约束，未据叶声明贸然改变。此增量未构建，不沿用上一构建宣称覆盖；未启动测试/程序。

范围父子约束续审：原件IntegerBettween/FloatBettween模板分别绑定父级Minimum/Maximum及左右叶极值；数值上下箭头还使用动态对端值，整数启用XML极值交集。证据固定Blob范围父子约束静态核对-20261110.json。因此轴比上端/数量上端XML最小值0不直接等于常量编辑可接受0，本轮未改这两字段。另记录当前DeclaredRangeRow以端点包络推父级范围，未显式保留原件父级元数据；引用/常量切换及反向范围仍需完整核对，不能以Runtime反向面积支持替代UI原证。六项默认值增量仍未重新构建；未启动测试/程序。

范围父级合同实施：在现有FieldLayout补充PairMinimum/PairMaximum（仅范围起点可声明完整有限父级上下限），Blob XML全部27个PairWith按原件父级提取并固定映射；DeclaredRangeRow将父级值和左右叶值分别传入原件SliderArrange。同步保留轴比上端/数量上端叶最小值0、父级分别0.01/1，不再靠端点包络推原件父范围。104字段身份不变。补充27组与父子差异用例，未运行。全量Release 0错误、6085警告、26.65秒，覆盖本批及此前六项默认值增量；未启动测试/程序，常量/引用切换与反向范围的真实交互仍待验。

用户明确节点是工具测试载体。验收从真实画布的 ImageSource → Blob 开始，覆盖创建和样式状态、选择拖动及连线、调试窗身份、提交执行与结果回显、换节点、复制删除与撤销重做、保存重开和关闭释放。现有独立编辑器探针继续作为控件与性能证据。扩展真实节点会话用例，核验 Blob 执行后切换到 ImageSource 的会话代次和旧提交拒绝。并行只读复核继续。当前实现按原件修正六种阈值模式可见集合、排序准入、总体及逐体判定合成和窗口重新加载时的底栏绑定。全量 Release 0 错误、3308 警告、15.66 秒。运行验证待用户统一验收。隐藏引用、重置运行参数、图像变量来源、15组判定精度、FIXTURE和掩膜仍待闭口。

用户明确首批工具相关完整链路均纳入复核，包括图像源控件、阈值关联图像和结果显示。扩展真实节点会话用例，对同一上游图像调整低阈值并分别执行，核对二值图、Blob 图、数量及结果发布身份，随后切回基本参数并继续验证预览与切节点退役。全量 Release 0 错误、3301 警告、14.67 秒。画布实际叠加、结果图像控件交互和原厂视觉对照待验，测试和探针未运行。

用户明确用 ImageSource 和 Blob 打通可供后续工具复用的完整架构。验收按图节点与宿主身份、声明和参数控件、输入资源、执行与取消、输出发布、画布和结果消费、保存与退役分层。Blob 算法规则留在 Runtime。按原件 LimitJudge 15 组映射接入整数、float32 和 double 边界规则，保留有限值策略与现有 HALCON 总面积来源。新增质心阈值内外用例。全量 Release 0 错误、3308 警告、15.46 秒，运行待验。节点只读复核发现边框转换器绑定类型不符和普通节点运行状态缺口，后续需落实。

节点复核确认原件 DiagramItem 在命中且工作区未锁定时才挂端口。WorkflowNodeView 已接入当前流程运行和主窗口 CanEditWorkflowCanvas，禁用、运行、参数窗锁定及方案切换时隐藏端口。旧评审的边框参数类型结论已纠正，实际 XAML 用 CachedNodeBorderConverter，该转换器接受布尔 IsSelected。原件 NORMAL StateFlag/errorBorder 的运行、配置错误、禁用与选中优先级仍待迁移。全量 Release 0 错误、3301 警告、15.04 秒，运行待验。

运行参数重置按钮已接入正式草稿。确认后从当前节点准入定义获取运行页默认值，以单一提案替换常量及该页订阅，范围双端按完整有序提案验证。通过现有字段写回和读回链，不新建控件，执行或窗口退役时禁止。原件 ResetRunParamBind 遍历全部页的 ISubInfo，当前接入边界为运行页，跨页订阅与原厂 ResetParam 实际覆盖仍待对照。全量 Release 0 错误、6028 警告、19.93 秒，未运行测试或程序。

阈值订阅休眠已接入正式执行及节点调试。Blob 共用阈值活动字段定义，隐藏订阅保留在持久配置，准入冻结执行默认值，仅执行快照替换且跳过绑定解析。模式恢复时按正常准入检查来源。已移除旧窗口隐藏绑定拒绝。新增正式会话用例验证隐藏绑定不读取、原配置保留、激活缺失来源拒绝。该策略为宿主语义适配，原厂动态行为未确认。全量 Release 0 错误、6085 警告、21.85 秒，测试及探针未运行。

图像来源正式捕获时重新核对候选，已接受绑定保持原身份。来源移除时拒绝捕获，来源恢复后可再次捕获。下拉选择器代次在捕获刷新前后验证。新增移除与恢复用例，验证刷新不写入字段。当前图像变量仅具备 StoredRaster 持久声明，VariableValueDeclarations.TryGetPort 和执行绑定尚无资源租约接入，变量路径待完整实现。全量 Release 0 错误、5990 警告、18.42 秒，测试及程序未运行。

Blob 图像 ROI 分支已接入正式模式和屏蔽图像输入。复用原件 IMAGE 选择器，模式切换保留两支配置，图像模式只捕获主图与掩膜并停用几何和位置修正。HALCON 本方适配为同尺寸 Gray8 掩膜有效域内非零像素选取检测区域，原厂像素规则未确认。结果几何不将图像掩膜报告为全屏。新增掩膜像素和面积用例。全量 Release 0 错误、5997 警告、19.53 秒。实际界面、保存重开和自动用例待运行，输出掩膜、几何屏蔽字符串及 FIXTURE 仍待闭口。

Blob 输出掩膜从 UI 草稿开关替换为正式输入配置，默认关闭。打开后在同一结果资源范围发布 OutputMask 四成员 IMAGE 记录。当前 HALCON 语义取实际参与阈值的检测域，像素为 0/255，与阈值后二值图分开。原厂像素与输出时序仍待对照。新增开启关闭及掩膜和二值图差异用例。全量 Release 0 错误、5997 警告、21.91 秒。测试、程序与探针待统一执行。

轮廓三态已接入正式结果和画布。无序模式发布 HALCON 内边界像素点，有序模式保留路径与孔洞，关闭模式默认不输出。画布统一读取显示点集，缺失时跳过轮廓层，独立调用显式请求边界仍按现有输出需求处理。原件 ContourInfo 二进制点集编码及点顺序未确认，当前取点为本方适配。新增三态用例，全量 Release 0 错误、5966 警告、20.36 秒。测试、实机和探针未运行。

画布节点已接入正式执行结果状态。DocumentCanvasProjection 订阅当前会话结果发布和执行失效事件，通过短期 reader 投影通过、业务NG、失败、取消等状态，退出时退订。普通节点复用原件调色板 OK/NG 颜色，失败与业务 NG 分开，禁用隐藏标记。现有真实 ImageSource→Blob 用例新增状态及失效断言。配置错误虚线、原件精确裁剪及调试私有状态对照仍待实现。全量 Release 0 错误、3303 警告、14.32 秒，测试及探针未运行。

位置修正执行前置已补齐。Blob 本地/继承几何支持现有 Affine2D 正式输入，显式区域先在无隐式裁剪作用域生成，再修正检测和屏蔽区域，最后与目标图像有效域相交。全域模式保留目标图像有效域。新增画外矩形平移进图用例。此为 HALCON 宿主适配，原件 FIXTURE 十叶、三方式共享订阅、坐标公式及 UI 接线仍待实施。全量 Release 0 错误、3312 警告、15.57 秒，未运行用例。

首批以实际连线的 ImageSource → Blob 作为后续工具的参考生产链。RunChainProbe 移除测试端手工注入图像来源，改为断言正式连线自动产生的流程、节点、输出端口、图像成员和连线归属，并在保存重开后再核对。探针后续的私有调试、正式结果 reader 和取消使用该绑定。位置修正"按信息"输入从 Affine2D 改为 VM XML 所示的 FIXTURE 两姿态十项 Float32 记录，执行入口按已有 REA 托管语义转成图像坐标仿射。旧仿射字段不再作为方案输入，首批两工具没有 FIXTURE 生产者；按点、按坐标、共用叶订阅与关闭开关时整组解除仍未完成。全量 Release 0 错误、6085 警告、23.25 秒，含本机 HALCON 源目录覆盖。未启动测试、程序或探针，VM 原生变换、性能和体感仍待对照。

Assist 退订按原件 Assist0 的 False / CustomVisible=False 触发链接入现行字段编辑。关闭修正或切至图像 ROI 时，宿主将已接入的按信息来源清空合入同一候选，来源控件从草稿无写回刷新并退役旧交互。停用时拒绝迟到来源安装。补充正式窗口草稿接纳、撤销重做和图像 ROI 转换回归，三方式十叶共享的剩余范围保留。全量 Release 0 错误、6085 警告、23.83 秒。按当前要求未运行测试、探针或程序。

最大内接矩形已从原件运行参数接到正式结果、图像叠加和样式。以原件显示 XML 的中心、宽高、角度及状态绑定为准，原生求解缺证时使用 HALCON InnerRectangle1 轴对齐适配，在排序后的前 N 个保留 Blob 各求一项。0 跳过。结果页删除旧草稿行及专用挂接，沿正式 ImageViewConfig 迁移组装读取图形样式。原厂旋转和数量分配、超界像素和最小重叠率执行规则仍未确认。新增凹形区域、数量上限与独立样式回归，未运行。全量 Release 0 错误、5997 警告、19.78 秒，未启动程序或探针。

图像掩膜、像素 ROI 和仿射修正后的检测区／屏蔽区已从本轮执行区域发布边界，复用现有结果图层及帧身份校验。仿射下的普通 ROI 和扇环保留独立显示状态。HALCON 边界描边保留孔洞，不给光栅轮廓套用名义多边形填充。每组边界超过预算或无法构造时记录诊断，继续发布测量结果。新增画外移入、掩膜与孔洞回归用例。全量 Release 0 错误、6085 警告、22.77 秒。程序、测试与探针未运行，原厂动态绘制未确认。

结果页原件续核确认 Fixtured Point 和 Unfixtured Point 是活动 ImageViewConfig，默认隐藏。两行恢复为正式图形样式声明，图形 ROI 下跟随位置修正显示。已接入的"按信息"FIXTURE 中基准点和运行点从本轮快照发布，使用原件点渲染。检测区域、屏蔽区多边形和默认文本按用户的中文截图对齐。字号按原浮点行显示两位小数，原件整数解析失败经渲染回退 10 的规则由正式显示桥承接。全量 Release 0 错误、6085 警告、22.77 秒。已编写坐标、图像 ROI 缺省点、样式和字号用例，测试、探针与程序未运行。按点、按坐标输入、原厂结果点动态语义及实际绘制待核。

ImageSource 文件条原件复核确认本地 CurrentImagePath 的参数模板为空，外部 LocalImageList 槽负责列表消费。缩略图目录菜单改接已迁移 InteractionContextMenu，按菜单打开时的缩略图身份、会话和列表版本定位，保留正式执行游标。换源或退役关闭菜单，旧版本点击拒绝；清理未接入 RP/3D 的隐藏空事件和按钮。回归探针补充菜单目标、版本变化和换源三条路径。全量 Release 0 错误、5990 警告、19.40 秒，独立探针 Release 0 错误，未运行。原厂右击时系统选择与执行游标的实际时序仍未确认。

ImageSource 相机选择续批按 EnumerationCamera_Sub 的左右行、选择器与原件相机图标组装，移除逐控件 C# 视觉。按钮从当前调试窗口打开既有相机管理器，以上层调试窗口为 Owner，预选当前相机。下拉保存设备运行时 ID，供取帧工厂、管理器与状态查询统一消费。状态查询不启动设备，切回本地模式、卸载及关闭时停止轮询。新增实际编辑器设置入口、已移除设备和释放用例，未运行。全量 Release 0 错误、5987 警告、19.34 秒。原件选择后自动执行及回读、实际相机取帧和界面体感待核。

Assist 按信息、按点和按坐标现共用十个 Float32 持久输入叶。FIXTURE 与 POINT 选择一次展开到正式草稿，携带同一索引。读回根据叶合并同源组合，混合来源显示只读摘要。关闭开关和切至图像 ROI 合并清除十叶，执行只从冻结叶重建 FIXTURE。移除其他两种方式的预览占位。历史根记录不另保兼容输入。新增选择投影、索引、模式切换与关闭撤销用例，未运行。全量 Release 0 错误、5995 警告、20.84 秒。首批单对节点没有 POINT/FIXTURE 组合生产者，Float32 沿平台现有精度校验，实机选源、保存重开和 VM 动态对照仍待验。

Blob 屏蔽区继承沿 ExternROITypeGroup 接入正式选择、草稿、已发布图像上的只读预览、执行和结果。原 InputBlindPolygonString 编码未恢复，按 REA 报告采用中立像素多边形序列；上游 Blob 同合同发布实际多边形坐标，绘制模式仅显示多边形按钮，切回绘制时合并清除继承来源。移除原空来源行和未被产品消费的两个旧 Region 输入端口。回归用例核对上游多边形输出、下游屏蔽面积、二值图和结果叠加。全量 Release 0 错误、5994 警告、19.49 秒；测试、探针和程序未运行。原件字符串互通、原机修正后多边形坐标及人工交互仍待核。

检测区形状栏恢复原件模板顺序，复点取消绘制，16 项上限在申请视口手势前生效。复用原件消息框和本地化键，提示归当前调试窗口，随区域编辑器换绑、隐藏、释放和交互退役关闭。用例覆盖复点、提示归属、换绑关闭和删除后恢复。外部 REA C03 证据已定位全屏显式矩形链及 SDK 47/45 的差分，纳入同源图像、阈值、结果和叠加统一验收。本方全屏 HALCON 有效域与原件显式范围的同输入数值，以及原厂提示的焦点与退出时序仍待确认。全量 Release 0 错误、5940 警告、17.60 秒，测试、探针及程序未启动。

Blob 全屏算法续批依据 C03 两对 SDK 字节差分，区分直传全图矩形和生成全图掩膜。正式未设置的图形 ROI 表达为全屏。无屏蔽及位置修正、亮前景单阈值、存在内圈像素时，全屏或单个全图矩形的阈值域排除最外一圈，二值图与连通测量共用此域。输出掩膜和显示几何继续使用名义检测区。新增全屏、显式全图矩形和全图图像掩膜三路回归。其他模式、极小尺寸和原厂宿主逐帧输入未确认。全量 Release 0 错误、3306 警告、14.85 秒，测试、程序、探针未启动。

全屏阈值差分的生产验收扩展至正式 ImageSource → Blob 连线：RunChainProbe 固定 MONO8 对照图，核对亮外圈、隔离带和中心目标的来源像素，分别通过正式、私有调试及保存重开后的结果 reader 检查二值图、Blob 图和目标数量。实际调试窗用 6×6 图像核对阈值改动、预览退役和边缘像素。全量 Release 0 错误、3299 警告、14.32 秒，测试、程序和探针未启动。C03 归档样本的同输入对照单独验收。

Blob 高级页按原算法页 XML 隐藏未被展开触发器引用的最小重叠率，保留参数身份。像素超界开关关闭时，已保存的非零上限不再阻断执行，上限订阅在正式和私有执行中休眠，原配置继续保留。开启后检查来源，原厂候选像素规则未证，继续明确拒绝执行。补实际高级页显隐、正式休眠订阅和执行门禁用例。全量 Release 0 错误、3306 警告、14.20 秒，测试、程序及探针未启动。

续核 Blob 模块安装与归档同哈希，整段反汇编定位 OverlapRatio 槽的直接初始化、写入和读取，ProcessAlg 无对应 SDK 转发。现保留非零值配置读回并移除该字段触发的执行拒绝，增加值 100 的候选与输出像素回归。像素超界另核到当前内核 XML 的 SelectByOutPixel 1531 和 MaxOutPixelNum 0x2062F，候选计数算法待证，启用后的执行诊断为 BLOB_OUTSIDE_PIXEL_NOT_READY。全量 Release 0 错误、3306 警告、14.60 秒，测试、程序及探针未启动。

输出掩膜结果投影修复：原 Display 声明 OutputMask 独立图像并映射四成员，本方中立投影改与正式端口共享当轮 MaskImage，关闭时一致为空。新增运行投影一致性和实际结果窗口选择、读回、关闭后旧帧退役用例。原厂掩膜字节与多图叠层仍待对照。全量 Release 0 错误、3299 警告、13.61 秒，测试、程序及探针未启动。

C03 归档字节续核更正全屏适配：两对直传矩形二值缓冲都只在顶行与左列变化，右列、底行保留。已修正阈值域、实际窗口用例及 RunChainProbe 的两目标预期。另将十个归档组件与原厂 box 角度配对，长短轴等于像素中心投影跨度加一，接入筛选、判定和正式结果列表。轴比及外接框独立。全量 Release 0 错误、3306 警告、14.45 秒，测试、程序、探针未启动，原厂实际结果列表格式及同输入数值待验。

Blob 结果行高亮按原件 ModuleResultView.SetRectHighLight 接入同一结果场景。以发布印记、行身份和物理帧核对，选中时用黄色绘制可见外接/内接矩形，不另叠橙框。换同帧输出重绘，新发布清除旧选中。新增正式结果表选中、换图和重跑用例。全量 Release 0 错误、6082 警告、22.48 秒，测试、探针及程序未启动，原厂动态焦点和双图时序待对照。

结果轮廓刷新去除仅用于身份判断的临时 reader。DocumentSession 直接核对正式发布和执行域，准备及原件点记录编码每 256 点检查退役，仍在场景安装前完整复核。新增 2048 点检查次数、准备中退役以及持有旧 reader 时换轮的用例。全量 Release 0 错误、5940 警告、17.04 秒，测试、程序及探针未启动，性能耗时未测。

全屏检测区叠加接通。依据 C03 的全屏矩形解码和检测几何输出路径，正式全屏 Blob 用当轮图像宽高发布中心位于半宽半高的名义矩形，结果工作区复用检测区样式和同帧校验。补运行与实际图像场景用例，验证图像 ROI 分支和结果行高亮保持独立。原件特定状态的缓存绘图尺寸与异尺寸切换待核。全量 Release 0 错误、3306 警告、13.89 秒，测试、程序和探针未启动。

Blob 轮廓点按原 Display 和 Object.SetBaseProperty 单独使用 OK 绿和 NG 红，沿原件点渲染器消费。矩形自定义颜色与结果行高亮不再改变轮廓色。补正式结果场景用例。全量 Release 0 错误、6082 警告、21.80 秒，测试、程序及探针未启动。原厂点记录状态位来源及像素级显示待验。

Blob 运行页移除无实际控件的旧预览作用域、重复阈值和排序状态、按页挂接及事件转发。正式声明字段与宿主校验继续消费，基本页 ROI 和位置修正由同一组装负责。旧页队列不改写新宿主，同一设计上下文重复绑定复用参数树。新增实际高级排序提交及设计样例重复绑定检查。全量 Release 0 错误、3295 警告、13.48 秒，ControlNamingProbe 从本地缓存还原后 Release 0 错误。测试、程序和探针未启动，VS 设计器未实测。

范围整页回读改为使用同一冻结字典的两个端点。双端都存在时不再与上一轮界面值比较，继续校验各端声明及顺序，缺值保留单项回读路径。补上移、反序拒绝、旧有效值保持和下移用例。全量 Release 0 错误、5975 警告、17.86 秒，未启动测试、程序或探针；原厂运行后回填时序待证。

底栏重置复用原件 NativeMessageBox，归当前调试窗口，确认返回后再核对页签及会话状态。仍按运行页重置，原件跨页解绑范围待验。单次及连续执行统一就绪判断并在当前窗口报告入口失败。补原件模态取消、确认、草稿隔离用例。全量 Release 0 错误、5976 警告、17.88 秒，测试、程序与探针未启动。

调试宿主在准备、捕获及参数接纳后复核草稿身份，结果状态同步通知返回时只转发仍有效的同一快照。修复通知内关窗撤回结果后继续读取空快照的问题。补实际 ImageSource 窗口在结果通知内关闭、排空及拒发完成事件用例。全量 Release 0 错误、3288 警告、13.77 秒，测试、程序及探针未启动。原厂关闭回调次序待验。

调试窗口在 Closing 通知前登记共享关闭任务，同步观察者和宿主重复请求等待同一回执。异步排空后在下一调度轮次再次关闭，成功在 Closed 窗口释放之后回执。连续执行在途关窗用例补重入与任务身份断言。全量 Release 0 错误、3288 警告、13.80 秒，程序、测试和探针未启动。原厂动态排空顺序待验。

首屏组装加入节点、窗口和打开代次门禁，在绑定、完成、安装显示预览和实际 Show 前复核。旧窗口已进入排空时不再次显示或直接释放，当前组装失败走主窗状态及隐藏窗口退役。补 ImageSource 就绪通知内切换 Blob 的正式入口用例。全量 Release 0 错误、3288 警告、13.56 秒，测试、程序及探针未启动，原厂动态顺序与首屏性能待验。

两工具生产基准补上底栏确定的闭环。窗口专用提交继续使用正式捕获、校验和会话回执，更新草稿后复用当前参数树，随后使用共享关窗排空任务。新增用例沿画布连线、Blob 调试、确定、保存、重开、取消修改和正式复跑核对阈值、数量及二值图像素。全量 Release 0 错误、3290 警告、14.11 秒。程序、测试、探针未启动，原厂提交关窗时序与人工体感待验。

位置修正混合来源按原件模板区分只读文本和可操作订阅按钮。选择器可替换或显式清除，父投影为空时仍经正式宿主清对应组合叶。新增模板交互用例覆盖摘要拒写、清除确实提交及同一来源树重新选择。全量 Release 0 错误、5929 警告、17.10 秒。程序、测试与探针未启动，首批两工具缺少实际 POINT/FIXTURE 上游，原厂同版本弹层和索引交互待验。

位置修正组取消可见外壳和独立显隐写入，使用参数树的附属行条件同时跟随图形 ROI 与启用开关。三种方式按安装件 Group.xml 的角色顺序和原本地化键显示，修正信息使用原描述。正式窗口用例补可见行顺序和原描述检查。全量 Release 0 错误、5976 警告、17.96 秒。程序、测试和探针未启动，实际布局与切换时序待统一对照。

图像来源和 Blob 图像掩膜恢复 EnumerationG 的原件双列行布局。掩膜选择及输出开关纳入 ROI 变更通知，沿正式草稿退役上一轮调试结果。新增实际连线窗口用例，覆盖原件行标签、选源、掩膜与二值像素、修改及清除来源后的快照失效。全量 Release 0 错误、3289 警告、13.73 秒。程序、测试和探针未启动，原件运行刷新时序、像素阈值及外观待对照。

Blob 检测矩形和扇环由同帧结果几何发布到正式声明及引用树，沿现有 ROIBOX/ROIANNULUS 对应的继承类型供下一次执行使用。栅格或无法无损表达的几何标记不可用。回归覆盖全屏矩形、图像掩膜不可用与扇环发布后接入下一次 Blob 执行。全量 Release 0 错误、3296 警告、13.91 秒。程序、测试和探针未启动，原件角度数值、修正后几何与实机订阅仍待对照。

Blob 轮廓组合已按原件输出声明发布点数、坐标、判定及结果索引。两种轮廓沿同一测量结果进入 reader 和图像叠加，关闭轮廓时额外拓扑请求仍可读且不会带出轮廓显示。新增用例核对三种方式、点集对齐、OK 0/NG 2、索引及拓扑请求。全量 Release 0 错误、3296 警告、13.86 秒。程序、测试、探针未启动，原厂点序与像素仍待差分。

Blob 模块判定和单体判定按活动 XML 与 LimitJudge/ProcessOutput 输出 Int32。既有模块状态端口由布尔改为整数，新增单体序列，执行回执和画布继续使用同轮业务判定。用例和探针补空结果、整体 NG 与单体状态的断言。Score 的 SDK 出口已定位，公式待证。全量 Release 0 错误、3296 警告、14.37 秒，程序、测试和探针未启动。

Blob 结果文字依原件 Object 与 FeatureBase 从 Content 计数，固定文字显示一项，映射按最大来源数量，较短来源首值回退，空坐标使用缺省。补真实 ImageSource → Blob 场景回归。全量 Release 0 错误、3414 警告、17.17 秒，程序、测试与探针未启动。原厂回调刷新与截图待验；私有调试显示编辑仍走通用快照退役，待划清失效范围。

私有调试的显示编辑已与执行失效分开。保存继续检查完整草稿修订，调试捕获和发布检查执行修订，阈值及输入编辑继续退役旧结果。实际 Blob 窗口新增文字、位置与配色使用同轮结果以及阈值失效的用例。全量 Release 0 错误、6016 警告、19.43 秒，程序、测试、探针未启动。原厂与执行并发的显示刷新时序仍待对照。

底栏旧调试调用的成功和错误回执统一校验请求代次、执行修订和应用层来源。编辑、停止或退役后仅排空旧调用，不在当前窗口显示旧错误。新增实际图像源窗口的在飞编辑、无错误回执和再次执行用例。全量 Release 0 错误、3373 警告、16.16 秒。程序、测试和探针未启动，VM 同版本取消时序待验。

依据 SetParam 和 ProcessOutput 的两条标志分支，Blob 图像和二值图各自只在运行页开关开启时发布。移除下游引用绕过开关的生成路径。回归覆盖关闭时下游无图、重新开启恢复及另一图像仍为空。全量 Release 0 错误、3296 警告、14.74 秒。程序、测试和探针未启动，原厂界面清除旧图的时序待验。

结果工作区在冻结发布中区分所选图像存在与空值。本轮为空时保留选择身份并清帧和叠加，拒绝旧帧的 ROI 借阅；重新开启使用同一选择获取新发布。真实窗口回归扩到掩膜、Blob 图像及二值图三种输出。全量 Release 0 错误、3289 警告、13.84 秒，程序、测试和探针未启动，原厂关闭输出的回调时序待验。

双图输入 ROI 借阅按草稿、视图代次和已接纳图像来源持续校验。绘制待提交不再撤销自身帧，调试状态通知仅在结果、编辑器或图像来源变化时重建工作区。补实际 Blob 双图画矩形、切换视口后拒绝旧手势用例。全量 Release 0 错误、3290 警告、13.61 秒，程序、测试和探针未启动；原厂候选刷新、手势及视口时序待验。

正式参数窗探针改用 Release UI 程序集，移除链接源码和空主题替身，设置视图租约转发真实就绪任务。探针覆盖 ImageSource → Blob 连线、底栏执行、图像 reader、回执和关窗排空，加入 600/150/300/5 ms 既定预算。全量 Release 0 错误、6031 警告、20.20 秒，独立探针编译 0 错误、5959 警告、18.05 秒。程序、测试与探针未启动，预算是否达标仍待实测。

正式窗口回归扩充截图采集，记录三页默认、两页高级展开、图像 ROI、引用状态、ImageSource、私有调试工作区和关窗后工作区，同时保存结构化关闭状态。九张原厂图与采集文件的对应已写回设计审计。全量 Release 0 错误、6025 警告、19.52 秒，程序、测试和探针未启动，本方 PNG 及视觉差分待生成。

ROI 视口与模式切换续批：取消未接纳手势，保留已接纳几何及可恢复的坐标原文。捕获拒绝仍在进行的手势；旧视口退役后拒绝其迟到写入，返回有效视口可以继续捕获。正式窗口用例覆盖双图视口切换及恢复。全量 Release 0 错误、3276 警告、13.77 秒，程序、测试和探针未启动。原件可见状态更新有静态证据，切换中途手势的原件动态行为仍未确认。

Blob 画布节点补齐输入未就绪的 NORMAL 虚线边框。沿原件 DiagramItem → DecorateSource.IsReady → VmModule.ReFlashReadyState → VmIO.GetReadyState 查到强制输入判定；本方读正式配置中的活动必填输入，和运行状态独立。原件选中覆盖描边色但保留虚线，正式运行失败继续显示 NG 而不套加载失败的文字效果。补真实画布连接、断线及撤销重做用例，全量 Release 0 错误、3276 警告、13.87 秒。程序、测试和探针未启动，原件刷新时点、完整加载失败及外观仍待对照。

结果工作区按原件模块名排序，并把 Blob 输出掩膜排到末尾。默认优先自身普通图，其次实际主输入关联及列表首项。已有显式选择按完整引用恢复，双图输入沿同一候选顺序。新增真实窗口回归，核对顺序、默认项和切换二值图后的结果高亮。全量 Release 0 错误、6060 警告、22.09 秒，程序、测试和探针未启动。原件多图叠加的三层、透明度、背景交换及保存路径已查明，当前仍未接入多图状态和生命周期，继续纳入整链验收。

图像源按安装件 ShowImageName 原件补齐默认开启的本地文件名开关。使用现有布尔模板和相机分支显隐条件。显示设置持久化，读取同一冻结结果的文件名，私有草稿切换只刷新标题。当前 V5 方案缺少新增必需显示字段时按工具声明补默认值。补正式窗口同轮结果、确定、保存重开及复跑用例，全量 Release 0 错误、3276 警告、14.12 秒。程序、测试和探针未启动，原件实机时序、多图叠加及视觉对照仍待验。

Blob 阈值工作图去掉有效域像素临时数组和独立输出数组。自动阈值及相对软阈值直接按原行序读取灰度副本和掩码，保留单精度累计、比例计算和空域诊断，在扫描与提交工作图前检查取消。新增稀疏图像 ROI 用例，核对掩膜外变化不影响统计端点及二值图发布。全量 Release 0 错误、3283 警告、14.05 秒。程序、测试和探针未启动，实际延迟、原件内存策略和逐像素对照待验。

Blob 正式发布补齐最小灰度、最大灰度、灰度对比度及主轴角的逐体 Float32 序列，与已有测量投影使用同一排序和数据。四项同时进入手动引用候选，结果表角度仍按原件对应外接矩形角度。用例沿正式方案执行和 reader 校验字段类型、值和引用资格。全量 Release 0 错误、3282 警告、13.97 秒。程序、测试和探针未启动，HALCON 测量与原件逐值对照待验，Score 原件公式仍未确认。

Blob 切页回到公共参数树唯一组装入口。工具层取消第二套页调度，首屏绑定完整后发布就绪，初始化失败释放窗口控件订阅。按原件 ChangeSelectedSubParamCommand 清除旧引用目标和索引，切页同步退役旧请求并保留展开窗口。补正式窗口切页、返回复用参数行和关窗退订用例。全量 Release 0 错误、5918 警告、16.92 秒，程序、测试和探针未启动。原厂容器缓存、焦点及切页时延仍待同版本对照。

底栏重置复核追到 AlgorithmTabRoot 全页解绑及 VmModule.ResetParam → ModuleManager.SetDefaultParamList。当前从运行页触发后，一次恢复正式算法字段，覆盖结果判定页的变量订阅，显示外观和图像输入仍使用各自设置。确认文字恢复原资源键。新增同一草稿跨页恢复、旧订阅隔离及确定后正式配置用例。全量 Release 0 错误、3276 警告、13.89 秒。程序、测试和探针未启动，原厂 native 默认值覆盖和实机时序待验。

底栏按原件模板区分按钮可见、连续请求和在飞状态。单次准备及执行期间按钮留在原位并禁用；连续时显示停止；用户停止后恢复执行按钮，排空前仍禁用。新增真实模板按钮断言，覆盖单次、连续、停止排空及恢复。全量 Release 0 错误、6002 警告、19.58 秒。程序、测试和探针未启动，原厂焦点和停止时延待实机对照。

图像源条按原件水平 VirtualizingStackPanel 的已生成容器计算视口，滚出或折叠释放缩略图借阅。同批会话通知合并刷新，换绑拒绝旧通知；会话使用集合核对行订阅，直接读正式起点而不复制列表。新增 96 幅图的正式工作区用例覆盖滚动、缩略图范围、折叠及正式起点隔离。全量 Release 0 错误、5965 警告、18.35 秒。程序、测试和探针未启动，实际滚动时延和原厂调度仍待验。

Blob 像素超界已按同版本安装帮助接入执行。统计候选与图像、ROI 或掩膜边缘重合的像素，超过上限才移除。HALCON 使用 3×3 腐蚀定义有效域内边缘，筛选在限数排序和判定之前生效。补三类边缘、零值、阈值相等、原二值图和筛选后 Blob 图用例。全量 Release 0 错误、3282 警告、14.13 秒。程序、测试和探针未启动，原厂斜角计数及与顶行左列裁剪的组合待验。

Blob 灰度对比度按同版本安装帮助改为逐体自动二值化后的亮暗均值差，替换旧极差。最小值、最大值和对比度共用逐体灰度直方图，正式 reader 和引用端口身份不变。梯度及均匀区域用例已更新。全量 Release 0 错误、3282 警告、14.77 秒。程序、测试和探针未启动，原厂等于阈值、退化样本及耗时待验，最大内接矩形原厂旋转与并列取舍仍待确认。

Blob 外接矩形发布按原件 ROIBOX 与 RectI 区分，MinBoudingRect 改取带角度的真实测量，正式端口新增最小外接矩形及长短轴 Float32 序列。斜向目标方案回归校验顶层输出、表格测量及矩形角度的一致性。全量 Release 0 错误、3282 警告、14.24 秒。程序、测试和探针未启动，原件框宽高、归一化、轴对齐边界及 Score 待验。

Blob 孔洞填充按原件帮助保留面积小于等于上限规则，新增工作域边缘保护和填充裁剪。封闭孔洞可填，掩膜排除像素及与边界相通的孔洞保留空白。已补同时核对二值图、Blob 图及面积的掩膜用例。全量 Release 0 错误、3276 警告、14.18 秒。程序、测试和探针未启动，原厂斜角连通及组合像素差分待验。

Blob 检测 ROI 根据安装件实际链接的 InheritWayGroup2 复核四种继承方式。按原件触发器在同次草稿编辑中清理跨类或退出继承的来源，正式参数行回读配置并退役旧交互，执行只捕获活动输入。新增运行合同矩阵及正式窗口切换、撤销重做和保存重开用例。全量 Release 0 错误、3277 警告、13.93 秒。程序、测试和探针未启动，图形与图像互切时原厂订阅恢复时序仍待对照。

Blob 的矩形五参数和圆环六参数依照 Group.xml 里的 ButtonSelecter 使用原订阅模板。修复序列被送入未注册模板的切换问题，按原件校正圆中心标签。引用配置接纳来源，执行值保留数值序列。正式窗口回归补两组行序、选择上游矩形中心 X、跨类清除，待统一执行。全量 Release 0 错误、3277 警告、14.02 秒。

Blob 图形切图像 ROI 按 HiddenOperation → RoiSelect → InheritWay 的原件静态触发链清除检测来源，保留所选继承方式和独立的屏蔽区来源。旧预览层和提示随模式变更清理。补四种继承方式的往返合同及正式窗口回归。全量 Release 0 错误、3283 警告、14.30 秒。未启动程序、测试或探针，VM 动态恢复时序继续列入对照。

Blob 的本地屏蔽区按 ROISelecter_Extern 继承的原件默认值限定为 8 个多边形，检测区按安装件配置为 16。视口、草稿与执行复用同一约束，超量拒绝并使用原件提示。上游继承屏蔽区沿既有 64 项宿主上限，算法和结果共用已校验定义。补本地第 9 项拒绝、同量订阅输出和提示生命周期回归。全量 Release 0 错误、5919 警告、17.56 秒。程序、测试和探针未启动。

底栏原件映射补齐：Blob 左重置槽按参数树选中页键显示，并使用 Button_ResetAlgoParams 与 Lang_Reset parameters。右槽四命令恢复原件显示键和 ResourceBinding。实际窗口用例覆盖三页显隐、标题替换、确认流程及执行和停止文案。全量 Release 0 错误、5966 警告、18.44 秒；程序、测试和生产探针未启动。

ImageSource 的 CameraID 选择按原件列表初始化、提交和状态回读的职责边界接入私有草稿。选择只更新设备字段并通知宿主，候选不变时保留条目，既有参数页不重建。补实际窗口用例覆盖 SN 编辑、清除已移除相机和正式配置隔离。安装 XML 未声明左右底栏集合，运行时命令注入待对照，暂留现有宿主入口。全量 Release 0 错误、3277 警告、13.89 秒，程序、测试和探针未启动。

ImageSource 按已归档的原件追加及回读证据，删除首次导入强设首项和投影载入强设首项的分支。导入只追加，首图由正式执行接纳回显。新增空列表导入、ImageSource → Blob 首次运行和运行后再追加的正式窗口用例。全量 Release 0 错误、3277 警告、13.81 秒。程序、测试和探针未启动，原厂回显时序待对照。

结果区箭头按 VM ModuleResultView 静态入口切为当前根流程所有本地图像来源共同导航并执行一次。复用正式运行输入准备器、活动列表和回执，缩略图指定条目仍走独立入口。补两个 ImageSource 与下游 Blob 的窗口回归，覆盖跳过未勾选项、只执行一次及起点和历史不变。全量 Release 0 错误、3287 警告、15.07 秒，程序、测试和探针未启动。原厂 native 首末、自动切换、停止和失败语义待实机对照。

结果区输入和输出选择改为先核当前计划的选项身份，再退役 ROI 借阅及通知帧变化。迟到的同键旧项被拒时恢复当前选择，不影响在绘制的手势。补双图窗口同键旧项及真实换视口的对照用例。全量 Release 0 错误、3277 警告、14.44 秒，程序、测试和探针未启动。拒绝旧项属于宿主代次适配。

Blob 结果视口在借阅结果和文字来源前按声明检查物理帧与坐标域。浏览上游独立灰度帧时清除该视口旧图文，当前发布继续有效；切回同帧输出按本轮数据重建。补正式窗口选择、清理、高亮恢复用例。全量 Release 0 错误、3277 警告、14.35 秒，程序、测试及探针未启动。

Blob 结果图层按原件 ActiveUpdateShapes 的 IsDisplay 门禁接入。全关时退役图文场景且不借阅结果，冻结 ROI 单独显示时只用几何，文字单独显示时跳过逐 Blob 区域读取。新增真实调试窗口全关与仅重开文字、同一发布及执行修订断言。全量 Release 0 错误、3277 警告、13.73 秒。程序、测试及探针未启动，原厂读取和渲染耗时待对照。

修复 Blob 输入候选刷新通知内收到新草稿来源时丢失更新的问题。当前刷新结束前回读最新草稿，避免保留中间候选。用例在首次通知中替换掩膜引用。原件 RefreshInputImageList 按关联 IO 建列表，InputMask 不走普通关联变化监听，隐藏时动态候选行为仍待对照。全量 Release 0 错误、3277 警告、13.99 秒；程序、测试及探针未启动。

订阅行启用、可见及加载统一由 ReferencePopupScope 投影，打开订阅或变量窗前再次校验行。修复加载时可能覆盖禁用状态的问题。新增真实模板禁用、恢复和旧请求拒用的用例，并扩展 Blob 切回运行页的断言。全量 Release 0 错误、5966 警告、18.27 秒，程序、测试及探针未启动。

公共参数树的页、分组和显隐条件改为按已声明字段 ID 查找。每次显隐更新只遍历外部门禁来收集需隐藏的行，去除对每个目标重复全扫字段行的路径。保持复合行共享门禁和既有模板、顺序及更新时序。全量 Release 0 错误、5966 警告、18.00 秒，程序、测试和探针未启动，实际首屏及切页耗时待测。

参数树仅在首次安装和实际显隐变化时准备行交互，普通编辑继续刷新行状态。同步回调使变更失效时按新条件重试。补隐藏双端范围不因无关编辑重复挂起的用例。全量 Release 0 错误、3277 警告、14.23 秒，程序、测试和探针未启动。

正式编辑器生产探针改为从窗口底栏的真实 WPF 按钮读取模板命令，检查本地化标签、可见性与启用状态，执行后从同一 reader 核对图像及 Blob 模块和单体判定。通过实际"确定"命令等待窗口 Closed，核对草稿、视图、结果和旧命令退役。探针项目独立 Release 编译通过（0 错误、5959 警告、16.77 秒）；未运行程序、测试或探针。画布入口和保存重开的覆盖仍由实际节点会话及生产链探针负责。

ImageSource 本地文件选择对齐原件 ImageListPanelBase.LocalImage_Click 的路径与文件检查、原本地化过滤标签和六种格式。目录导入用例补路径长短、子目录插入顺序、扩展名大小写及超过一层的排除。全量 Release 0 错误、6026 警告、19.78 秒，未启动程序、测试或探针。原件 INI 记忆目录、导入中途失败的部分接纳语义及对话框实机表现仍待对照。

ImageSource 彩色转灰度以 REA 原厂无损语料、JPEG RGB 对照及现代 SIMD 源证为依据。相机、本地 MONO8 主输出和本地彩色输出的灰度成员统一按 (76R+150G+30B)>>8 生成，保留实际有效域和当前输出租约。PNG 格式用例改用 4×4 彩色原色，固定红、绿、蓝期望 75、149、29，同时核对帧、有效域、彩色缓冲和三种本地选项。全量 Release 0 错误、3277 警告、14.10 秒。未启动程序、测试或探针。仍需对照独立 OutMono8 开关、原件小尺寸拒绝、跨 CPU 标量分支及文件解码差异。

ImageSource 按原件 OutMono8 补独立布尔行及持久配置。取算法初始化默认关闭，MONO8 本地输出隐藏，RGB24 与相机显示；本方"保持原图"也显示，按实际色彩格式决定附加输出。正式灰度记录可为空，彩色主图且开关打开才分配独立灰度帧，MONO8 主图不重复发布。结果控件沿既有空记录路径保持声明与引用身份。补方案保存重开、相机及文件像素与域、真实窗口显隐/确认和 ImageSource→Blob 结果切换回归。全量 Release 0 错误、6061 警告、22.97 秒，程序、测试及探针未启动。原件桌面联动、SDK 来源模式及同版本运行对照仍待验。

附加灰度图关闭后的跨工具链：绑定解析区分"已声明且本轮为空的组合输出"和成员形状错误。Blob 绑定灰度图时，空输出给出包含来源节点和端口的本轮诊断，显示读值允许空。新增真实 ImageSource→Blob 连接及结果区回归，核对关闭时主图保留、原灰度帧退役、Blob 本轮失败，重新开启后相同选择恢复新帧及 Blob 新结果。全量 Release 0 错误、3279 警告、13.97 秒。程序、测试和探针未启动，VM 同版本空输出提示与恢复时序仍待对照。

Blob 正式结果按安装 XML 对齐个数 Int32、总面积和逐体面积/周长/质心/圆度/矩形度/轴对齐宽高 Float32。正式发布消费现有结果投影，保留排序及端口 ID。复制节点用例按声明传递物理类型，13 种排序回归新增 reader 逐项同序及物理精度断言。全量 Release 0 错误、3289 警告、14.18 秒。程序、测试和探针未启动。已有采用旧物理类型保存的订阅按现有门禁需重选；原厂与 HALCON 的测量值及矩形约定仍待同输入对照。

Blob 结果表核到原件 Result List → FeatureBase.GetValue → VmIO.GetValue → ModuleDisplayDecorator.RefreshCurrentResultList。表头按原列名与本地化资源，序号从 0 开始，九项浮点值使用单精度默认文本，不补固定小数位。原结果行 element-id 继续用于图像高亮。正式窗口回归覆盖表头、0 号、面积文本与切图/重跑高亮。全量 Release 0 错误、6061 警告、22.11 秒。未启动程序、测试或探针，桌面语言区域和实机显示仍待对照。

Blob 结果表声明接入原件 Number、Area、CentroidX 等资源键，由公共表格按当前宿主语言解析。对照原件 ModuleDisplayDecorator 的 500 行追加和整轮重跑清选，本方分页只追加行，集合通知后恢复同一轮已选行，重跑仍清选并退役旧滚动命令。新增 501 行正式表格用例检查行身份、单次 reader 和旧命令拒写。全量 Release 0 错误、6061 警告、22.03 秒。程序、测试及探针未启动，原件实机滚动位置和宿主运行中换语言仍待核。

Blob 结果表高亮按原件 ModuleResultView 选择事件与列表刷新分开的职责收口。本方表格发布阶段只复制显示值和行身份，选中时短借同轮结果核对元素、坐标域及物理帧，回调前释放 reader。结果替换、关闭或重入换选使迟到高亮失效。新增按选中行借阅及借阅中替换发布用例，全量 Release 0 错误、5966 警告、18.48 秒。未启动程序、测试或探针，大量结果的实测时延和原厂绘制时序仍待验。

Blob ROI 区域类型按原件 RadioSelecterEx2.DisplayType → RadioSelecter 接到正式 input.roi.area-type 行，删除旧 roi-mode-0 镜像状态。图形/图像分支显隐读取同一已接纳输入；绘制、继承及屏蔽区组合保留原件模板，标题、选项、矩形/圆环叶和掩膜行按组 XML 资源键。正式窗口回归增加字段身份、模板与草稿值断言，沿用现有两种区域往返及订阅清除场景。全量 Release 0 错误、5966 警告、18.15 秒。程序、测试及探针未启动，实际对焦和视觉仍待对照。

Blob ROI 正式捕获覆盖当前分支的来源行，包括首次选中继承方式才创建的矩形和圆环参数。当前来源的待提交状态进入编辑会话，分支隐藏、页签切换或释放退役相应的弹层和索引交互。已有实际窗口回归改从 ROI 组合捕获引用。全量 Release 0 错误、5966 警告、18.44 秒，程序、测试及探针未启动。绘制/继承选择器仍为宿主投影，草稿回执时的完整重新投影及原件动态弹层时序仍待核。

Blob 保留调试窗口的草稿回执接到正式输入回读。ROI 区域类型、掩膜及绘制／继承选择从重基后的草稿投影，使用回读入口而非再次写入；同值输入保留未提交交互。新分支按需生成继承参数，旧分支沿现有流程退役。新增实际窗口在提交发布通知中收到矩形参数和继承掩膜编辑的回归。全量 Release 0 错误、5966 警告、18.67 秒，程序、测试与探针未启动。回执重基属于宿主，VM 同版本动态交互仍待验。

结果工作区接通运行态图像叠加和背景交换。依据原件 SelectImageCommandExecute、ClickImageCommandExecute、AddCheckImage，在同一视口最多接纳一个背景及三层，使用 191/127/63 alpha 与 100/101/102 层级；仅背景为当前选择时绘制。图层由当前发布短借并冻结，切图、换节点、发布替换及关闭沿视口所有者清理。真实 ImageSource→Blob 结果区用例核对 alpha、切图、重跑和旧候选拒用。全量 Release 0 错误、5966 警告、18.71 秒，程序、测试与探针未启动。叠加背景与勾选尚未接入方案持久化，渲染导出、原件异尺寸缩放和对话框实机仍待验。

结果区按原件 RecordCheckedImages 语义把当前选择、背景和三个固定层位作为同一显示导航接纳。方案保存及重开按完整输出引用恢复，复制节点和流程重新映射来源，叠加导航不进入运行参数或撤销历史。空输出不绘制，已勾的空输出可移除。原件 ImageViewBox.SaveRenderImage 静态调用只传当前图和可见图形，第四项 controlImage 为 null；本方保留原图与渲染导出边界，并补叠加前后像素回归。首次构建定位五处片段测试构造签名遗漏，已同步修复。最终全量 Release 0 错误、3277 警告、13.96 秒。未启动程序、测试和探针，原件异尺寸叠加与导出编码仍待同输入实机对照。

结果叠加按原件 ModuleResultView.GetImageViewWidth/Height、920×517 缺省和 Byte2ImageSource.BuiltBgraImageSource 的尺寸分支采样。监听原视口 OnFreshExtendContent，合并尺寸变化并在当前背景重采样，切图及关闭取消旧刷新。保持本方有效域及 BGRA alpha，退化尺寸最小 1 像素。正式结果区用例补 6×6 到 3×2 的最近邻像素、alpha 和新图层。全量 Release 0 错误、5968 警告、18.53 秒。未启动程序、测试和探针。原件异尺寸、缩放时序和编码仍待实机对照。

Blob 首屏主图来源按原件 ImageSourceGroup 的 GetFrontParamItemsOperation 与 GetSelectedCombinationOperation 分离候选生成和正式值回读。EnumerationG 在草稿正式值改变时直接投影到已有下拉项，候选缺失时再刷新，刷新不写入草稿。保留原输入源资源键。窗口保留回执用例补同一窗口从连线主图切到灰度成员、下拉即时回读及正式节点未混入后续编辑。全量 Release 0 错误、5968 警告、18.88 秒。未启动程序、测试或探针，原件空候选与实际回调时序待对照。

参数视图与宿主草稿缩减首屏及编辑同步的重复工作。FieldSettingsDraft 回读共享不可变快照，Apply 只冻结本次提案，读取数组仍复制。宿主比较先识别共享字段，仅对独立值保留原规范化比较，并处理同为未设置的可选字段。参数行组装按声明索引取端口。补快照隔离、独立等值、拒绝后保持草稿用例。全量 Release 0 错误、6063 警告、22.17 秒。未启动程序、测试和探针，本方时延改善及 VM 同版本体感仍待测。

参数页组装完成声明行后一次挂入 ParamListView，避免页内逐行加入时反复扫描分组首项。工具外部槽在挂载后继续使用原集合，失败清理仍持有同一页。高级区沿现有默认折叠及行状态规则，原件隐藏行创建时点仍待确认。全量 Release 0 错误、5921 警告、17.14 秒，使用本机 HALCON 依赖目录。程序、测试和探针未启动，首屏及切页时延待测。

Blob 在一次执行内只组装一次正式输出值。直接 Session 校验和宿主结果发布使用同一批不可变结果记录，读取仍复制裸数组并保留原值类型。ImageSource 与 Blob 在输出校验后、交付宿主前复核取消，命中时由既有资源作用域释放。三态轮廓用例补同轮读回复用和数组隔离断言。全量 Release 0 错误、3285 警告、14.75 秒。程序、测试和探针未启动，大点集发布时延与 VM 同版本行为待验。

画布打开调试窗在旧窗排空、选中通知返回及首屏组装时校验同一打开代次、流程和节点身份。拒绝的打开不退役已接纳请求，正式执行开始后不再继续组装新窗口。补真实 ImageSource 选中通知中同步打开 Blob 的回归，断言只有 Blob 窗口且能排空。首次构建发现测试等待助手返回 void，已改为等待后读取排空结果。最终全量 Release 0 错误、3279 警告、14.00 秒。程序、测试和探针未启动，VM 换窗动态时序待验。

Blob 结果文字按 REA `FeatureBase.GetValue` 对物理 IO 值调用 ToString 的路径，解析租约保留实际来源存储类型，Float32 的默认及显式格式以单精度格式化，坐标继续沿原数值读取。正式 ImageSource → Blob 视口用例补两组圆度输出及普通和 G9 文本断言。首次构建发现用例错误从节点配置取 Schema，已改用 Session。最终全量 Release 0 错误、3279 警告、13.83 秒。程序、测试及探针未启动，原件同版本显示待对照。

Blob 对照安装件模块 XML 的 CentroidPoint（POINT、IsArray=true），将原先独立的质心 X/Y 输出合入有序 POINT 组合，使用两个 Float32 成员。按点可选择上游 Blob 的质心索引，按坐标仍可引用同一组合的数值叶。旧独立端口上的订阅需重选。真实窗口回归使用 ImageSource 和两个 Blob，覆盖选择器、同索引双叶、私有运行点、保存重开及正式执行。FIXTURE 组合生产者仍在首批范围之外。全量 Release 0 错误、3285 警告、14.96 秒。程序、测试及探针未启动，原厂索引及变换实机待核。

Blob 对照同一安装件模块 XML 的 MinBoudingRect、MaxAreaInnerRect、ROI 和 ROIAnnulus，将三个矩形输出和继承统一为同一个 ROIBOX 声明，扇环沿 ROIANNULUS 独立声明；两种组合的中心均为嵌套 POINT，叶为 Float32。删除旧平铺矩形类型；已有平铺字段订阅需重选。正式流程用例接通上游外接矩形到下游检测 ROI、中心 X 选源及图像 ROI 切换退订；原件内接矩形求解、角度和像素边界动态未确认。全量 Release 0 错误、3285 警告、14.01 秒。程序、测试及探针未启动。

Blob 对照安装件输出 BlobRect / RectPoint 与 B08 资格清单，发布轴对齐矩形数组、嵌套左上点 POINT、宽高和四个独立角点 Float32 数组。同一测量行与正式读值共用矩形声明，移除单独宽高端口，已有订阅需按新成员重选。补正式结果 reader 与位置修正选点候选用例。本方右下沿既有 x+width/y+height 投影，原件像素端点约定待同输入对照。全量 Release 0 错误、3285 警告、13.92 秒。程序、测试、探针未启动。

ImageSource 与 Blob 均按安装件 ModuRunTime 声明发布 Float32 毫秒值。原件托管结果从 fModuleTime 取值，状态栏以 ms 显示。本方用工具会话计时，覆盖已接纳输入后的读取或处理及输出组装，沿正式结果和手动来源声明发布。保留现有宿主计时供状态栏等消费者。补 ImageSource 声明与读值、Blob 多读者同轮一致断言。全量 Release 0 错误、3285 警告、14.48 秒。程序、测试和探针未启动，原件同机耗时与精确计时边界待对照。

ImageSource 的主图和灰度图结果按原件 IMAGE 组合发布 Int32 宽、高和格式。MONO8 使用原件已证 17301505。BGR/BGRA 保留真实图像资源及布局，因没有可用的原件同布局证据，格式码留空。旧格式文本或按旧组合类型绑定的来源需重新核对。更新相机和本地运行用例，生产探针追加读取同轮图像尺寸及 MONO8 码。全量 Release 0 错误、3279 警告、13.99 秒，独立生产探针 Release 编译 0 错误、5962 警告、16.65 秒。程序、测试及探针未运行。

原件结果树 RefreshResultTree 通知数值叶的 VmIO.DisplayValue，数值按实际装箱类型和当前区域格式化。本方结果树保留 Float32 的物理精度，数组样本继承来源存储类型，模块耗时和 Blob 测量不再显示 double 尾数。测试补法语区域标量及数组样本断言。全量 Release 0 错误、6036 警告、20.22 秒。未启动程序、测试及探针。另确认本方发布替换会先清树并重建，而原件同模块刷新只通知叶值，分组展开保持仍待修复。

同一节点复跑时，结果树现在按方案会话、流程、节点选择代次及输出指纹保留声明分组展开偏好。结果仍按新发布重新借阅，旧行退订，样本索引行不继承展开状态。切换节点或声明时恢复默认展开。新增真实 ImageSource 两节点用例，检查复跑、旧行拒写和换节点后的尺寸。全量 Release 0 错误、3279 警告、14.03 秒。程序、测试和探针未启动，原件树滚动及焦点动态待对照。

Blob 修复首次进入矩形／圆环参数继承后，新增来源行未接入只读 ROI 预览刷新的问题。模式投影后登记首次物化的行，复用原帧和预览代次，关闭统一退订。扩展正式双图用例，在同一矩形继承模式内将中心 X 从上游宽度换到中心坐标，核对只读检测框移动，随后切图像 ROI 退订。全量 Release 0 错误、3279 警告、14.13 秒。程序、测试及探针未启动，VM 同版本刷新时序待验。

继承 ROI 的只读输入预览直接捕获已接纳草稿，移除读取前提交整窗待编辑控件的路径。预览接纳在旧租约释放后和新输入读取后复核当前窗口及草稿。正式窗口用例保留低阈值原文 42，确认输入预览不推进执行修订，单次执行再接纳并退役旧借阅。全量 Release 0 错误、3279 警告、13.77 秒。程序、测试和探针未启动。

单次和连续每轮在参数捕获前登记同一在飞任务，覆盖旧结果退役通知、宿主输入准备与结果回执。首次状态通知中同步关闭时，等待捕获退回后才释放，已取消的请求不进入宿主准备。新增真实 ImageSource 编辑窗口回归。全量 Release 0 错误、3279 警告、14.11 秒，程序、测试和探针未启动。原件的实际回调排空时序待对照。

底栏命令按原件模板状态绑定使用同一批命令项。连续、停止排空、恢复可用只通知原控件属性及 CanExecute，避免每次通知重挂 ItemsSource。更换宿主绑定仍按原代次退役。扩展正式连续窗口用例，比较原按钮实例及状态序列。全量 Release 0 错误、5968 警告、18.43 秒。程序、测试及探针未启动，键盘焦点与 VM 动态时序待对照。

确认被宿主参数校验拒绝时，调试窗改用已有原件消息框，以当前可见窗口为所有者。标题栏关闭继续由原 BaseWindow CloseWinButton 进入共享排空，并放弃未接纳草稿。新增实际 Blob 窗口用例，先验证无效值拒绝确认，再点击标题栏关闭并核对正式配置。全量 Release 0 错误、3279 警告、14.01 秒。程序、测试和探针未启动。截图中的模块帮助入口尚缺本方两工具的正式帮助主题映射。

标题栏帮助按原件 ParamsTabControlBase 的标题槽、14×14 图标、30×26 模板和悬停资源接回。原件 OpenHelpCommand 从 ToolItemInfo 解析主题，本方按正式工具身份打开随 Release 部署的中文手册锚点。ImageSource 与 Blob 两节已进入既有手册。窗口回归新增 Blob 帮助按钮及发布主题断言。首次构建路径类与 UI 命名空间冲突已修，最终全量 Release 0 错误、3279 警告、13.90 秒。程序、测试、探针和浏览器未启动。

重置按钮按原件 ParamsTabUserControl 的选中页键更新。正式宿主只订阅当前参数视图的页签通知，退役前解除订阅，枚举等内部选择不再进入底栏页签刷新。正式 Blob 回归加入真实换页与内部选择事件的区分。全量 Release 0 错误、5968 警告、18.42 秒。程序、测试和探针未启动。

Blob 页签索引与 Assist 交互改用正式页签通知，移除两处并行的属性描述符监听。延迟页组装失败会退役本轮 ROI 组合及借阅，并禁止同一参数树继续挂载专用槽和捕获；ROI 所有者构造中途失败也统一清理。新增真实工厂的后续页失败注入用例。首次构建的测试 Application 命名空间冲突已修，最终全量 Release 0 错误、3279 警告、14.18 秒。未运行程序、测试或探针，原件动态异常处理待对照。

参数窗口模板按实际页数执行原件的单页规则。原件用 ItemsSource.Count 隐藏单页页签栏，本方直接填充 Items，因此改读 Items.Count。ImageSource 单页不占页签栏空间，Blob 三页继续显示并可切换。单页和三页的正式参数视图回归已加入，未启动。全量 Release 0 错误、5921 警告、17.96 秒。原件滚动容器静态定位在 ParamListView，重复切页时是否保留滚动位置及焦点仍待同版本实机确认。

画布节点复核发现参数窗期间缺少原件菜单门禁。VM 同版本 DiagramItem 的 IsOpenParams 触发器移除节点菜单，并在单击入口阻止选中与拖动。本方保留现有单击门禁，补上正式调试窗口 Loaded／Closed 对主窗参数窗状态的通知，画布节点模板据此移除并恢复菜单。新增实际连线的 ImageSource 和 Blob 窗口用例，覆盖当前及其他节点菜单、单击不换选、关闭恢复。全量 Release 0 错误、3279 警告、14.18 秒。测试、程序、探针未启动。原厂双击焦点与切换时序仍待实机对照。

节点双击进入调试按原件 DiagramArea → ProcedureConfigControl 核对。禁用节点不会进入开窗流程。修复画布在旧窗排空前先强制切换结果和选中的路径，当前由正式开窗入口在旧窗关闭后更新节点身份及投影选中，再组装新窗。实际连线用例覆盖禁用 Blob 拒开、ImageSource 关窗期间保留选择及随后打开 Blob。排空后的身份切换属于宿主约束，原件物理鼠标焦点和运行时顺序待验。全量 Release 0 错误、3277 警告、14.08 秒；测试、程序、探针未启动。

节点视觉核对原件 diagramitemtemplate.xaml 的 NORMAL、NormalModulePathStyle、ImageModulePath、StateFlag 与 errorBorder。ImageSource 和 Blob 共用状态层，运行色条由各自原件轮廓裁剪，缺必需输入为虚线、禁用清除运行色、选中覆盖描边颜色。已去除图像源独立的选中边框分支。必需输入状态来自宿主准备度，执行失败按 NG 显示，VM 模块加载失败是独立状态。新增连线、实际运行回执和禁用选中组合用例。全量 Release 0 错误、3277 警告、14.32 秒，程序、测试、探针未启动，实机显示对照待验。

参数列表集中计算组可见性和首个可见组。原件 GroupLinkItem 展开关联组，ParamListView 与原件组模板承载分隔线和 Expand 行。本方首屏绑定、条件显隐和图像／ROI 外部槽调整原先分别计算首组，现统一交给 ParamListView，列表换源及重入时拒绝旧投影。已补隐藏首组插入、恢复和换序回归。全量 Release 0 错误、5966 警告、18.86 秒，程序、测试、探针未启动。原件隐藏首组的实际索引、滚动位置和焦点待实机对照。

Blob 结果视口按同版本 IMVSBlobFindModuDisplay.xml 补外接矩形、内接矩形、检测矩形的中心、宽高和角度提示。沿正式同帧形状与原件 IShape.ToolTip 投影，外接框使用发布的有序四角，内接和检测直接使用矩形几何。用例核对两个投影入口、非测量叠层和帧退役。全量 Release 0 错误、5966 警告、18.72 秒，未运行程序、测试及探针。鼠标命中和原件提示时序、位置修正点提示及独立 Data Record 链仍待闭口。

Blob 位置修正基准点与运行点按同版本显示 XML 接回原件 PointShape 提示，文本来自本轮发布点并随帧退役。新增结果视口用例验证原件点批次及清理。另查明 Data Record 对应独立历史结果页，原件按执行序号与结束时间记录，定时前插最多 500 行，分页查历史并释放缓冲，清空和文本保存有独立命令。本方已有原件历史表格，正式和私有历史源、清空及导出仍未接入。全量 Release 0 错误、5966 警告、18.92 秒；程序、测试和探针未启动。

ImageSource 和 Blob 接入原件历史结果表。正式执行接纳后按方案会话与节点保留最多 500 行，调试回执按私有窗口作用域保留同样上限，记录仅含文本。切回节点恢复其正式历史，关窗回到正式历史，清空当前作用域，保存按执行序号、时间、内容导出文本。新增实际连线与私有调试的作用域及清空用例。图像源相机计数缺采集回执，原厂历史跨重开、回调与查询的行顺序和导出编码待验。本方内存历史不进入方案文件。全量 Release 0 错误、6061 警告、22.38 秒，程序、测试和探针未启动。

图像源历史按同版本 ImageSourceModuleDisplay.xml 和 SDK XML 将已核验采集回执的设备帧号接到 FrameNum，与图像宽高使用同一执行序号。正式发布和私有采集用例均检查输入帧释放后的文本。丢帧、丢包和取图失败计数缺设备统计回执，MVS 真实工作流仍受既有有效域准入约束。全量 Release 0 错误、3277 警告、14.19 秒，程序、测试、探针未启动。

历史文本在冻结结果快照时生成一次，失败降为记录诊断并保留正式结果，宿主在原有接纳门禁后使用同一文本。私有窗口排空后清空历史，导出在文件对话框返回后拒绝已换代的方案、流程、节点及编辑作用域。新增格式化失败、结果可读、释放及迟到拒写用例。全量 Release 0 错误、3401 警告、17.19 秒，程序、测试、探针未启动。

调试窗与正式结果发布隔离。私有执行尚无结果、取消或改阈值退役时，同节点结果表与图像候选不借用上一次正式输出。默认可显示有效上游输入，显式选择空输出则保持选择并清帧。关窗排空后恢复正式发布与默认图像。扩展 ImageSource → Blob 真实窗口用例，覆盖正式运行、私有运行、改阈值清标注及关窗恢复。原件自执行按 ExecuteCount 刷新已核，空态回退行为仍待实机。全量 Release 0 错误、3277 警告、13.96 秒，未启动程序、测试和探针。

Blob 主图像引用改选接通原件 OnRelatedIOChanged 的单图投影。当前调试作用域内，接受新主输入后单图临时选中相应来源，ROI 仍需借到该来源的当前发布帧。初始开窗沿已选显示项，自动改选不写方案，关闭恢复显式输出。新增先保存二值输出选择、调试改灰度输入、ROI 接纳及关窗恢复的生产窗口回归。全量 Release 0 错误、3278 警告、15.91 秒，程序、测试和探针未启动，原厂鼠标交互和刷新时序待验。

Blob 双图按原件 RefreshInputImageList(selectedIO) 接纳主输入改选。旧主图仍作屏蔽图时保留候选，但输入视口优先选中新主图，输出视口不随双图主输入改选。手动引用和显示来源都限实际前驱。窗口回归延伸到灰度旧图继续充当掩膜及彩色新输入接管。全量 Release 0 错误、3278 警告、14.79 秒，程序、测试及探针未启动，原件实机切图时序待验。

图像来源 EnumerationG 下拉每次打开及捕获仍核对候选声明，候选身份、标签、提示和可用状态一致时复用既有项。来源移除保留禁用当前项，恢复后回读可用，候选刷新不写草稿。扩展正式参数行用例检查同项复用和移除恢复。全量 Release 0 错误、5967 警告、19.54 秒，程序、测试及探针未启动。VM 动态列表焦点与复用未确认。

Blob 位置修正后的屏蔽区按原件 ExternROI 直接取发布多边形顶点。正式引用、VM 结果投影及显示共用同轮修正顶点，像素区仍走栅格边界，输出掩膜仍用实际检测域。扩展画外多边形平移用例核对三个消费者及原检测测量。全量 Release 0 错误、3284 警告、14.63 秒，未启动程序、测试和探针，原件原生坐标精度及显示待验。

Blob 修正后检测几何按原件 ROI 和 Annular 声明保留可表达的中心、尺寸与角度。保向平移、旋转和等比缩放后，显示与继承输出使用同一几何，非等比扇环和像素区域保留栅格轮廓。执行域和阈值算法沿现有 HALCON 路径。用例覆盖矩形平移、扇环旋转缩放及非等比回退。全量 Release 0 错误、3284 警告、14.39 秒，未启动程序、测试、探针。原厂坐标及像素动态仍待验。

Blob 扇环的 Annular 显示映射接入原件悬停测量提示。绘制适配负扫角，提示和引用读数保留正式起始角及范围符号。扇形与圆环共用检测组合发布，新增同帧原件批次、退役及下游继承用例。全量 Release 0 错误、5973 警告、18.97 秒，程序、测试和探针未启动，原件实际命中与提示格式待验。

Blob 有序轮廓正式逐体记录复用已冻结的边界点，单外环、显示点和完整拓扑不重复建点对象。读取长路径时同步算包围框并分段检查取消，冻结结果时延续同一取消令牌。三态回归新增单路径复用断言，原件点序及实测性能待验。全量 Release 0 错误、3284 警告、14.39 秒，程序、测试及探针未启动。

Blob 设计器与正式窗口统一从 XAML 的基本参数页打开，示例使用正式输入草稿、图像来源下拉和模板。ImageSource 显式相机样例跳过默认样例绑定。控件探针补正式首屏、图像来源和三页切换断言。全量 Release 0 错误、3278 警告、14.67 秒，ControlNamingProbe Release 编译 0 错误、5305 警告、8.60 秒。未启动程序、探针或测试，Visual Studio 实际设计器待验。

参数批回读经正式宿主一次捕获配置并在前后验证草稿及节点，避免逐字段重复准入。重绑或关闭会取消尚未执行的空闲回读。用例检查两种退役及双端同批回执。原件 GetItemsAllValueUnit 与切页订阅操作静态分离，VM 空闲调度和耗时未确认。全量 Release 0 错误、6025 警告、20.65 秒，程序、测试和探针未启动。

生产参数窗口探针沿正式设置视图定位页签，核对首屏及空闲后仅首个页签组装、首切按访问物化、两轮重复切页保留页面及字段行身份。继续记录已有性能预算，执行和关窗仍走正式命令及结果 reader。独立 RuntimeEditorProductionProbe Release 编译 0 错误、5960 警告、17.17 秒，探针、程序及测试未启动，本批无新的运行耗时证据。

正式三页截图用例增加默认常量运行页和图像来源独立弹层采集，原绑定状态继续单独采集。关窗资源记录新增私有二值图在读者释放后拒绝读取的断言，和原窗口、草稿及快照释放一起记录。全量 Release 0 错误、6028 警告、19.95 秒。按用户安排未启动程序、测试或探针，尚未生成本方截图及运行资源记录。

现行架构总览已集中列出两工具的参考生产链，从节点、连线与调试入口到参数模板、执行、阈值图像、结果 reader、保存重开及退役。正式三页用例补充阈值 Enter 和来源下拉 Escape 的交互与窗口状态检查，已同步控件闭包台账和体感审计。全量 Release 0 错误、3278 警告、14.27 秒。程序、测试及探针未启动，原件焦点、运行耗时和实际视觉仍待人工对照。

图像源安装件 AutoPlay/AutoStop 和 InitialSN 声明接入正式参数链。末张停止仅在本地自动切换时显示，隐藏保留草稿值，正式连续执行仍消费末张回执。SN 初值在模板和设置统一校验 0–100000。已新增正式窗口和设置边界用例。核对到安装件 ImageSourceModule.dll 与外部 REA 报告哈希不同，彩色格式码不跨版本归认。全量 Release 0 错误、3278 警告、14.45 秒，程序、测试及探针未启动。

Blob 外接框依同版本 Display XML 的 rect 组装，直接消费正式 oriented-bounds 并接入原件 IRectangle 批次，移除四角多边形绘制路径。显示测量允许零宽或零高，帧、样式、提示和高亮继续沿同一结果场景。扩充正式工作区及退化测量用例。全量 Release 0 错误、5967 警告、18.64 秒，程序、测试及探针未启动。

Blob 屏蔽区橙色填充、定位点固定状态与提示、检测区测量提示改由工具结果样式声明提供，公共工作区按当前帧和同轮发布投影原件图形，栅格孔洞轮廓只描边。新增样式声明和正式窗口屏蔽区绘制、改色、关窗用例。全量 Release 0 错误、6062 警告、22.25 秒，程序、测试及探针未启动，原件动态绘制待验。

结果图像背景交换按原件移除后首个空位接纳旧背景，修正前方有空层时的层级与透明度。浏览其他图像时，解除仅余一个图层的背景保留浏览项并清除叠加。正式窗口用例覆盖确认、拒绝、空层复用及退役。全量 Release 0 错误、3278 警告、14.33 秒，程序、测试及探针未启动，原件实机焦点和画面待对照。

结果区叠加按原件交互对运行中、图层满额、背景或目标为空恢复勾选并给出对应提示。背景确认返回后检查运行和候选身份。正式窗口用例补空输出拒绝、勾选回读和已接纳导航保持。全量 Release 0 错误、5967 警告、18.38 秒，程序、测试与探针未启动，原件弹窗焦点及实际点击时序待对照。

图像源勾选运行先按主列表顺序筛选，再解析本轮资源。配置起点被排除时，正式和私有执行均从首个勾选项读取，持久起点不变。已编写资源解析、连续读取与会话隔离用例。原件独立执行列表与空列表行为有 REA 证据，本机同哈希跨模式首读及缓存生命周期待核。全量 Release 0 错误、3288 警告、14.85 秒，程序、测试和探针未启动。

图像源缩略图导航写游标前复核当前来源条、版本和可选项；晚到请求不能改变下一轮取图。连续运行中点选的当前帧与自动切换分开处理，末张仍产生同轮停止回执。正式窗口用例覆盖旧请求拒写、连续等待时点选末张及 Blob 发布。全量 Release 0 错误、3288 警告、14.97 秒，程序、测试及探针未启动，原件运行中点选和停止时序待实机核对。

图像源显式 RGB24 接通真实 R/G/B 资源和 35127316 格式码。HALCON 按布局接收，附加灰度读真实通道，视口转换私有 BGRA 并原样导出 RGB24，现有相机 BGR/BGRA 来源继续保留原布局。新增真实格式、有效域、HALCON 往返及视口导出用例。首次编译发现直接 HALCON 断言所在项目缺引用，移入已有 HALCON 引用的 Blob 测试项目后全量 Release 0 错误、3284 警告、14.99 秒。程序、测试及探针未启动，同安装件动态像素和性能待核。

正式参数窗口探针增加红蓝分区 RGB24 场景，沿实际连线及发布 reader 检查主图和附加灰度的像素、格式码、Blob 二值图及物理帧。阈值 50 可区分红蓝通道倒置。独立 RuntimeEditorProductionProbe Release 编译 0 错误、5960 警告、16.56 秒。程序、测试与探针未启动，本轮无新增运行结果。

安装件算法与页签 XML 一致将图像源默认格式设为 MONO8。现行声明、设置和宿主投影已对齐，原件两项置前，宿主"保持原图"保留末项。用例及生产探针从新建节点验证默认。控件闭包台账同步校正位置修正、输入输出掩膜和内接矩形当前消费者，审计分列 SDK 供图、PathCache、相机逐轮订阅和其余 ImageSource 原件缺口。全量 Release 0 错误、6028 警告、20.64 秒；独立 RuntimeEditorProductionProbe Release 0 错误、5960 警告、17.15 秒。程序、测试及探针未启动。

图像源 PathCache 已接正式本地参数和来源游标。默认 0、上限 5，按已接纳路径保留首批解码副本，正式与私有调试隔离，换代和关闭在读取排空后释放，结果仍独立发布帧。现行方案缺失该字段按声明初值读回。新增容量、文件删除后命中、私有隔离及保存重开用例。全量 Release 0 错误、6064 警告、22.90 秒。程序、测试和探针未启动，本机同哈希原厂缓存动态仍待验。

PathCache 读取租约限定单上下文，解码及克隆返回时复核调用和取消并释放迟到资源；同时保留读取和释放失败。补取消期间资源释放一次及缺缓存字段恢复 0 用例。静态确认相机正式准备器能接收本轮物化设置，仍缺逐轮订阅及驱动应用恢复。无 UI Platform 宿主未传图像源输入工厂，SDK 供图仍需正式帧接纳。全量 Release 0 错误、3288 警告、15.24 秒，程序、测试及探针未启动。

图像源曝光和增益接入原件 ButtonSelecter 对应的可选 Float32 引用，正式和私有执行从本轮绑定结果生成采集请求。切本地模式时仅停用引用，不删除方案设置。设备服务在单帧独占范围应用并恢复原值，恢复失败不交付帧。编写了正式窗口显隐、前驱订阅及模拟设备成功与失败恢复用例。全量 Release 0 错误、3278 警告、14.37 秒。程序、测试和探针未启动，MVS 有效域、硬件自动控制及原件动态恢复仍待对照。

ImageSource 第三种 SDK 模式接入正式设置及一次执行的文件供图。Platform 执行创建时按节点冻结绝对路径，宿主执行时接纳并解码，缺供图不回退本地。发布 SN 为 0、文件名和路径为空，独立生产探针沿实际连线读取 Blob。同一执行对象的重复 RunAsync 共用任务。全量 Release 0 错误、3286 警告、15.60 秒，独立探针 Release 0 错误、5960 警告、17.16 秒。程序、测试和探针未启动，内存供图、连续逐轮供图、外部工程及同版本动态待验或待实现。

### SDK 复制式内存供图与 Blob 连线

安装件 SDK XML 记录 SetImageData 与 SetImageDataP2P。本方单次 Platform 执行创建时按节点复制 MONO8/RGB24 像素，正式准备器接纳为带本轮身份的帧，ImageSource 发布后由 Blob 沿正式连线消费。补提交后调用方改写缓冲、行填充、帧身份和阈值结果检查。原厂内存所有权运行未确认，P2P 与连续逐轮供图待实现。全量 Release 0 错误、6036 警告、20.92 秒，独立探针 Release 0 错误、5960 警告、16.39 秒。程序、测试及探针未启动。

### 图像源目录菜单正式消费

重核 ImageListPanelBase.MenuItem_Click，固定仓内逆向正文 SHA-256 DF02FAA325BABECCDAC3F44D3ED1D750B59874DA466BC0FDF033F997898D4B79。命令执行时取当前图像索引，文件经 Shell 选中，目录用 Explorer /select。替换旧实现按右击缩略图取路径的逻辑，保留菜单会话和列表版本门禁。探针覆盖当前项、索引变化、无当前项、列表改版和换源。全量 Release 0 错误、6033 警告、20.67 秒，独立图像条探针 Release 0 错误、5301 警告、7.66 秒。未启动程序、测试或探针，原厂右键按下到选择的时序及 Explorer 实际行为待验。

### 两工具保存重开回归

扩展正式主窗用例，从实际画布的 ImageSource → Blob 连线与发布开始，在 Blob 三页提交本地矩形、低阈值和结果文字。重开检查订阅归属、源文件读回、原件 ROI 会话图形身份、结果视口文字和取消后正式重跑的二值像素与新会话身份。全量 Release 0 错误、5935 警告、18.01 秒。未启动程序、测试或探针，本方运行和原厂重开体感对照待验。

### Blob 单双阈值前景与结果图

保持既有 C03 单阈值端点、双阈值正反序及直接矩形有效域规则。单、双阈值直接走 HALCON 区域，去掉整图和遮罩的托管复制与二值图反取前景。只有启用二值输出才生成二值图，Blob 图复用筛选后的正式区域集合。正式会话用例增加暗前景、同端点、反向空区间，比较两种图和面积。全量 Release 0 错误、3282 警告、14.68 秒。未启动程序、测试或探针，像素、HALCON 空域和实测性能待统一验收。

### 当前结果页读取与历史表

按 ModuleResultView 的 InfoTab 条件接入正式结果表门禁。隐藏期间结果树、图像及历史仍更新，切回当前结果只读同节点最新批次。移除历史表的旧占位文字，并沿实际主窗增加隐藏期间多轮运行、切回读最新表和换节点回落用例。全量 Release 0 错误、5918 警告、17.67 秒。程序、测试和探针未启动，原件按模块保存的页签状态及实际时序待验。

### 换工具时的结果首屏与列宽

对照 ModuleResultView.SetCommonModuleView、SetFirstVisibleTab、RefreshDataListResult。正式结果视图换工具时选首个可用页，ImageSource 为历史，Blob 为当前结果。结果表按整轮显示值最长文本回缩数据列，差 50 保持、超过 50 依次设表头宽和自动宽度。用例覆盖 ImageSource 帮助页切回 Blob 和列宽边界。全量 Release 0 错误、5965 警告、18.80 秒。程序、测试和探针未启动。原件 curTabIndex 静态写点仅证实回退，手动切页记忆与实际布局待验。

### 连续停止与取消分离

重核 BottomCommand.StopSelfExcuteModule，原件按钮清连续标志。正式窗口现只停止后续派发，已派发轮次允许结果回执；尚未派发的轮次复核请求状态并退出。单次执行不开放连续停止，关闭及草稿失效独立退役、取消和拒收。正式窗口用例覆盖派发前重入、已在取图时停止仍回执一次、同会话恢复和关窗拒收。全量 Release 0 错误、3276 警告、14.24 秒。程序、测试及探针未启动，原件已在飞回调与退订的实际顺序待验。

### 图像源相机行模板和引用读回

依据 EnumerationCamera_Sub 和 BaseImage_ButtonStyle，候选用数据及 ID 路径生成，设置图标恢复悬停切换。结果壳和模块结果属性表共用同一原件按钮样式。相机行直接读取模式和设备常量，曝光或增益有订阅时无需在界面解析。补正式窗口曝光引用、设备读回及清除测试，独立根配置探针适配数据绑定但本工作区无其恢复资产。全量 Release 0 错误、5918 警告、17.79 秒，独立 RuntimeEditorProductionProbe Release 0 错误、5960 警告、16.59 秒。程序、测试和探针未启动。原件选中后有条件预执行及硬件动态待核。

### 参数窗外部槽与执行错误提示

原件中间行消费 ExternParamsListA。安装件 ImageSource 外部 LocalImageList 默认隐藏，模块原件仅在 SDK 模式显式启用。桌面参数窗移除外部槽内自研诊断文本，空槽折叠。底栏执行的新失败结果和捕获异常走归属当前窗口的原件消息框，关窗或过期结果不提示；组装失败由主窗口状态和日志报告。缺文件执行用例核对消息框归属、槽位与命令恢复。全量 Release 0 错误、3276 警告、14.19 秒。程序、测试及探针未启动，SDK 嵌入模式和原厂各错误码的提示顺序待验。

### 主图与掩膜的原件候选绑定

按 EnumerationG 的候选集合绑定移除逐项构造 ComboBoxItem。正式主图和掩膜共用数据候选与原件容器样式，保留失效项禁用、恢复无写回、已选项鼠标/Enter 重新确认及退订。更新真实窗口、模板和控件探针断言。首次构建发现事件闭包的变量初始化顺序错误，已修正。全量 Release 0 错误、5965 警告、18.54 秒，ControlNamingProbe Release 0 错误、5305 警告、9.23 秒。程序、测试和探针未启动。图像变量的资源租约和视口入口仍待接入，实机下拉焦点及生成容器行为待验。

### Blob 图像变量的全链接入合同

取得 REA VmModule.GetFrontIOWithLeafItemsByName 正文和安装件 SDK SetVarImage 证据。现行缺口集中在引用资格与生产规则耦合、执行纯值槽无法持有图像、工作区只接受输出引用。设计审计固定稳定帧、独立 retain、候选回读、正式捕获和 ROI 视口的一次实施边界，区分 8 位已有布局、16 位保存值和原件运行未知。本轮仅更新原件证据和设计，程序、测试和探针未启动。

### 持久图像变量接入正式执行与只读预览

Image 消费资格与纯值生产分开，执行快照只为实际引用的 Gray8、Bgr24、Bgra32 变量复制存储像素并保留行跨度。同一存储对象、变量 ID 和修订使用稳定帧身份，正式批次及私有预览分别持有图像。新增持久变量打开、正式绑定、预览释放、Blob 二值图同帧与像素用例。首编测试项目缺持久化引用，将用例移到已有完整引用的 UI Tests。全量 Release 0 错误、3290 警告、14.52 秒，程序、测试与探针未启动。窗口变量候选和实际 ROI 视口仍待接入。

### 图像变量接入下拉、结果视口与 ROI

Blob 主图及掩膜沿正式引用候选统一接入方案图像变量，设计时示例使用同一候选入口。变量绑定沿节点字段提交及持久化。结果工作区独立持有冻结帧，ROI 核对变量值修订、当前草稿和真实选中视口的帧回执；工作区退役后旧租约拒绝继续使用。变量的结果视口选择属于临时导航，输出叠加继续使用现有节点输出合同。扩充正式窗口用例覆盖下拉、ROI 同帧、提交、关窗退役、只读预览和正式二值输出。最终全量 Release 0 错误、3301 警告、13.95 秒。测试、程序和探针未启动。VM 同版本运行表现、局部图像变量、SDK 写入和 16 位图像仍未确认或接入。

### Blob 屏蔽区原生订阅载荷

读取外部 REA 资料并核对本机安装件的 PE 哈希与原生指令。确认 `InputBlindPolygonString` 按项读取、逗号分隔交替 X/Y、坐标收窄为 float32、每项最多 32 对且最多读取 64 项。正式 Blob 继承输入替换为字符串序列，复用同一解码供预览与执行，发布几何点集及字符串。使用不变区域和六位小数，明确拒绝非法、超长和超量输入。补正式窗口链用例，从 ImageSource 取图，经上游绘制、下游引用与清除、保存重开、取消至正式二值输出。全量 Release 0 错误、3307 警告、14.28 秒。测试、程序和探针未启动，原厂跨 SDK 运行对照与位置修正后的坐标语义仍待验。见 `evidence/BLOB_MASK_INPUT_STATIC_AUDIT_20261101.md`。

### ImageSource 目录订阅的安装件取证

本机 ImageSource 原生导入、导出及指令证实文件夹订阅的枚举与手动导入不同。订阅扫描顶层并比较四种小写后缀，使用 Windows 自然排序；新增和删除可请求所属流程运行，修改只标记待刷新。已在全链设计审计固定本机 RVA、原件哈希、已有宿主消费者、监听退役、冻结列表、刷新和调度合同。明确保留手动列表，订阅运行表不得反向覆盖。目录订阅与勾选执行、刷新关闭的首次行为、同名排序及重命名待进一步核对。本轮为静态取证与设计更新，未修改产品代码，未启动程序、测试或探针。

### ImageSource 目录订阅接入正式链

增加正式目录、刷新和流程触发字段，目录路径纳入资源声明。公共 OpenFileDialog 行模板复用原件图标及行壳，Windows 宿主提供目录弹窗。宿主游标拥有监听，首次扫描在取图捕获阶段进行；原件四种后缀和自然排序进入同一冻结图像准备器，结果条只读投影目录，手动路径仍保存原值。目录新增、删除通过主窗请求事件所属根流程；私有草稿不触发正式运行，配置变化、节点删除及关闭退役旧监听。

本机 Process 的目录重建条件不读 RefreshImage，该值仅决定后续列表回报。本方据此将执行侧刷新与列表投影开关分开。新增真实窗口用例覆盖自然排序、大小写后缀和子目录排除、Blob 像素、两种刷新状态的新增触发、保存重开。全量 Release 0 错误、3312 警告、14.77 秒。未启动测试、程序和探针。订阅与勾选运行组合当前明确拒绝，使用全部图片模式。忙时拒绝和事件合并、缓存重建、首次回显属宿主策略，远程目录、重命名和原厂动态待核。

### 目录触发在配置更换时的有效请求

复核发现旧配置请求排队后会按节点身份去重丢弃新配置请求。主窗现保留同批不同上下文，派发前核验仍有效的配置，两种回调先后顺序都能接入当前目录的正式 ImageSource → Blob 执行。关闭清空待派发上下文，工厂重置、换游标及释放集中尝试所有退订和序列释放，再汇总异常。补真实主窗回归，检查新目录文件与 Blob 像素。全量 Release 0 错误、3302 警告、14.56 秒。程序、测试及探针未启动，原件同状态动态未确认。

### ImageSource 拼接与工具自有跨轮状态

核定 ToolRuntimeExecutor 每轮创建并释放 IToolSession，原件拼接则跨轮保存模块缓冲。本批增加图像源处理状态能力，Runtime 创建和操作状态，宿主仅按方案、节点代次及调试作用域持有和借阅，独立于解码缓存与游标签名。节点或窗口退役释放根拥有者，在飞借阅排空后释放。拼接、起点、高度、整数清空订阅进入正式字段和原件模板，拼接主图、附加灰度与 Blob 共用正式资源发布。高度初值 2000，范围 0–20000。

已复核本机 F88A4550… 模块的 StitchImageOutput 导出及缓冲分支，外部 REA 的另一哈希运行记录继续单列。新增正式连续轮次、私有隔离、关闭重开和发布不可变用例，以及真实窗口到 Blob 的帧、像素和前序整数清空订阅用例。全量 Release 0 错误、3302 警告、14.51 秒。未启动测试、产品程序或探针。同哈希原厂运行、彩色格式切换、错误恢复及实际释放时序待统一验收。

### 拼接处理状态的退役与失败恢复

处理状态借阅接入本轮 IHostInvocationGate，退役调用在状态工厂前拒绝，Prepared 和输入准备器释放后拒绝继续借阅。补正式输入用例检查关闭根拥有者时保留在飞借阅、排空后只释放一次及退役后不再创建状态。原件样本对应的正式拼接用例补高度变化、越界失败及恢复、零高度旁路、宽度失败及恢复、工厂关闭后旧发布仍可读取。全量 Release 0 错误、3312 警告、14.96 秒。程序、测试和探针未启动，同哈希原件取消及错误时序运行未确认。

### 两工具架构基线与字符过滤执行链

用户再次明确：用同一方案中的图像源和 Blob 打通完整架构及工具相关链路，为后续工具开发建立正式基线；节点及连线、调试窗口、参数引用、算法、图像与结果显示、保存重开及资源释放均属范围，不以两个独立工具能运行代称整链完成。

本批依据已有 REA 原生 Process 及控制样本，在冻结设置解析之后、宿主取图之前接入纯执行过滤，正式执行与私有调试共用。Runtime 执行器及直接图像源会话使用同一规则。字符不匹配以显式抑制映射既有 NotExecuted，复用既有调度就绪条件跳过后继 Blob，不产生本轮输出；关闭过滤保留但停用两项引用。新增规则样本、正式及私有相机零采集请求、两工具后继抑制与恢复且不推进游标用例，已编译未运行。全量 Release 编译 0 错误、6087 警告、22.52 秒，日志位于本机临时目录 SunEyeVision-character-filter-build.log。未启动测试、程序或探针。原件样本与本机模块哈希不同，同版本动态、字符编码边界、连续窗口表现仍未确认。主设计、架构总览及控件台账同步，不能从编译通过推导原件体感达标。

### 两工具保存重开后的处理状态与引用覆盖

沿 SolutionDocumentWriter/Reader 的正式 Fields、CurrentValues、ParameterBindingOrder 往返及宿主处理状态所有权复核。新增完整方案用例：保存前两次 ImageSource → Blob 运行；重开恢复字符输入、过滤值及整数清空的变量身份；检查新会话拼接首帧前缀归零、次帧使用本会话历史；再修改变量抑制后继并恢复、清空拼接，核对主图与 Blob 二值图像素和同帧身份。用例已编译未运行，不能作为上述行为已通过的证据。全量 Release 0 错误、3302 警告、14.16 秒，临时日志 SunEyeVision-source-reopen-build.log。未启动测试、产品程序或探针。主设计与架构总览同步；原厂保存策略、实际窗口交互和异步性能仍待验。

### ImageSource 原件类别与组合顺序恢复

沿安装件 AlgorithmTab 的完整类别与 MultiTrigger 复核，确认目录本地模式、清空订阅的拼接父条件及末张停止的自动切换父条件在现行 Wpf 组合已存在，不重复新造。发现拼接与目录订阅在声明中被并入触发设置，曝光/增益另设相机类；本批按原件恢复基本参数、触发设置、订阅图片文件夹三类及各类字段顺序，显示名称排序同步。字段 ID、模型和执行路径不变，相机取帧超时保留宿主参数并邻接曝光/增益。固定原件25项控件、完整XML/哈希、类别、外部列表及消费者映射 evidence/ImageSource类别控件原件与消费者映射-20261111.json，方案存图继续列未实现。新增类别序列用例，并扩展真实窗口拼接开关往返后子项显隐与保值用例，已编译未运行。全量 Release 0 错误、3302 警告、14.61 秒，临时日志 SunEyeVision-source-category-build.log。主设计、架构总览和控件台账同步；未启动测试、程序或探针，不将声明归位代称原件体感达标。

### 旧来源视觉链的消费者核对与退役

复核 BlobUiComposition、BlobRoiUi 和公共模板：SourceSelectionField、SourceChoice/SourceChoiceSelection 无产品及测试消费者；RegionSourceModeSelector 只经 DeclaredFieldRow 与 DeclaredFieldsView 两层无人调用的 UseRegionSourceSelector 入口引用。已删除两套自绘来源控件、专属来源模型、两层安装入口和 BuildSlotContent 专属分支。正式图像来源仍走 EnumerationG，正式 ROI 仍走现有原件选择及继承组合，没有新增替代控件。src/tools/tests 的 C#/XAML 已无旧入口及类型引用。NativeAssistUiDraftControls 仍被 Blob 正式消费，不按 Draft 名称误删；其跨输入与设置边界继续按主设计核对。全量 Release 0 错误、5992 警告、18.21 秒，临时日志 SunEyeVision-source-visual-cleanup-build.log。主设计、架构总览和控件台账已同步；未启动测试、程序或探针，不能以死代码清理代称整链体感达标。

### Assist 延迟字段的重入和关闭接缝

复核三方式共享十叶输入、延迟字段创建与退出路径，发现来源工厂同步关闭组合后仍可能安装返回控件，重入切方式亦可能被旧显隐遍历覆盖；输入宿主只在读取前检查退出。已集中修正 NativeAssistUiDraftControls 的返回后存活检查、最新方式投影循环、关闭后的模式及来源提交拒绝，以及 DeclaredInputFieldsView.ComposeInputEditor 在读取和配置回调后的检查及未接纳行释放。原字段与模式职责不变。新增关闭期间返回行、重入切方式及输入读取关闭用例，已编译未运行。全量 Release 0 错误、5992 警告、18.16 秒，临时日志 SunEyeVision-assist-lifecycle-build.log。主设计、架构总览与控件台账同步；未启动测试、程序和探针。此为宿主生命周期保护，原件同类时序未确认，不能据此宣称位置修正全链或体感已验收。

### 方案存图的原件记录核收与保存完整链设计

核收 D:/MyWork/Rea逆向/docs/plugins/image-source-embed-evidence.json：外部 ledger 记录另存、删除源图、重载后的4×4像素摘要一致。其 runtimeSource 原始文件在迁移仓库不存在，不能将历史 runtimeSha256 当作当前核验或程序集哈希；120张原生源码结论仍只有其引用，安装件 BooleanTips 的120张提示及默认关闭已直接读取。外部 VMX 嵌入实现及失败诊断未转签原厂事实。证据快照 evidence/ImageSource方案存图原证与宿主缺口-20261111.json。

盘点确认本方资源声明仅字段/用途/基数，Resolver 只检查和重定位路径，保存与读取没有文件嵌入资产及会话租约链。主设计 image-source-embedded-asset-design 集中列出工具声明/准入、冻结保存、候选读取、作用域转交、正式/私有取图和图像条的消费者与验收，明确资产路径适配、另存/历史身份、目录快照与文件变化一致性尚待定案。方案存图继续未实现，不只加开关、不借图像变量冒充本地列表嵌入。本轮为证据与设计进展，无产品变更，未重复构建，未启动测试/程序/探针；架构总览同步。

### 方案存图原始正文恢复及生命周期合同核定

发现缺失的原件 C 正文实际保存在归档 JSON 的 structuredContent.raw_result.value。恢复 SaveModuleData 与 SaveImageFileToSol 到 evidence，SHA 分别 B556956B…FCE81ED、4CB7F0C9…E8D2EC06，与 embed ledger sourceAnalysis 完全匹配。归档模块91EA…与本机F88A…保持分列，本机 dumpbin 静态指令另证 SaveModuleData RVA171A0 的120附件计数转出及 SaveImageFileToSol RVA18210 的0C800000h新分配边界。不能由此宣称超120原件报错，亦不能把分配分支当成方案体积上限。原始运行文件仍缺失。来源详见 evidence/ImageSource保存方法原件正文恢复-20261111.json，完整方法正文与本机指令均已归档。

核定现行 SaveAs 只重定位冻结输出、活动资源基址保持不变，资产不得改写历史；Reader 候选资源沿既有 DecodeScope→Session 转交，关闭先拒绝未排空活动、退役运行/节点/历史/发布，后释放解码资源。两处解析器创建出口、私有调试继承和图像条消费者已定位，后续共用同一会话资产事实，不新增第二套生命周期。资产声明与格式、目录快照、编码一致性及超量实际列表语义仍待最终合同；功能未实现。本轮为原始证据恢复和设计定案进展，未改产品、未重复构建、未启动程序/测试/探针。主设计与架构总览已同步。

### 保存重载原件闭包与正式文件来源身份统一

从归档JSON继续恢复 SaveDataInfo、LoadModuleData、ProcSavemoduleFinishEvent 正文，身份及SHA见 evidence/ImageSource保存重载退出原件闭包-20261111.json。确认登记计数、120循环与128物理槽两层边界、重载区分主/勾选列表及附件写文件后接入图像列表、保存结束清260个缓冲槽。保存期缓冲不作为运行缓存；归档和本机哈希分列，缺文件/超限的最终重开列表和取消回调仍待动态对照。

实际消费者发现 ImageSourcePolicy.CreateLocalPlan 仍以 ImageSourceSettings.FileReferences 说明名解析，而资源声明、图像条加载及投影检查使用 local.paths。已统一正式取图字段身份，既有运行选择用例改为仅接受准确ID，检查一次解析并继续拒绝解析未勾选起点。全量 Release 0错误、3302警告、14.82秒，临时日志 SunEyeVision-resource-field-identity-build.log。主设计与架构总览同步；未启动测试/程序/探针。方案存图仍未实现，不以原文闭包和身份修正代称功能完成。

### ImageSource SN跨轮状态与来源阶段修正

复核实际调用发现 ImageSourceRunSequence 每轮以 SNInitialValue 准备 input.sequence，Runtime 原样输出，运行SN并未递增。按原件 Process/SetParam 及本机 this+3B0 指令，新增工具自有 ImageSourceRunState，将SN和拼接子状态纳入既有处理状态拥有者；正式与私有生命周期隔离，直接IToolSession拥有同一实现，释放与同步执行使用同一生命周期锁。相机有效帧接纳后、拼接前递增，本地成功处理后递增；初值变化重设，无关参数和游标重建不重设，过滤不消耗，SDK仍为0。原件32位有符号加一行为保留。

已纠正旧用例将初值直接当输出的预期，新增跨轮、无关参数、本地解码/拼接失败恢复、私有隔离、修改初值、过滤及相机采集/拼接失败用例；两工具保存重开用例同步检查新会话SN起算与过滤不消耗。全部已编译未运行。原件哈希与同机指令分列见 evidence/ImageSource-SN状态原证-20261111.json。全量Release 0错误、3302警告、13.99秒，临时日志 SunEyeVision-source-sequence-build.log；主设计、架构总览和控件台账同步。未启动测试、程序或探针。失败时部分输出发布及原件动态仍未确认，不据编译宣称整链体感达标。

### 失败阶段结果合同与旧图借阅复核

核收原 camera ledger 的无触发、无效拼接和恢复记录：无图时仍有失败统计/帧号/SN，错误码亦不能单独代表成功。证据快照 evidence/ImageSource失败阶段结果原证与合同差异-20261111.json。已确认本方Capture仅Success生成Values，ImageSourceOutput要求完整图像，故上轮内部SN修正未闭合失败字段发布。主设计 image-source-failure-result-contract 明确统一输出声明的实际字段可用性、失败后继跳过、旧reader独立借阅、结果树/图像/历史的消费者边界；不先造Partial接口或误标PartialSuccess，实际部分结果功能未实施。

新增真实 ImageSource→Blob 成功、删除源图失败、覆盖原路径恢复的完整用例，核对失败无当前图像及Blob发布、旧主图/二值图仍可借阅、恢复的新帧/二值像素和SN；断言不固化所有失败标量永久为空。最终全量Release 0错误、3302警告、14.20秒，临时日志 SunEyeVision-source-failure-chain-build.log。按用户要求未启动测试/程序/探针。本轮无产品代码变化，主设计、架构总览和控件台账同步，原件失败保图/提示/取消时序仍待对照。

### 失败字段从工具输出到原件结果树的集中实施

已贯通 InputValues.CaptureAvailableOutputs、ImageSourceOutput、DeclaredOutputSnapshot、ResultPublication 和 ResultPresentationModel：保留同一完整输出声明并校验实际已产生字段，成功仍强制全部必填值；Failed可携带字段，取消和字符抑制不接纳。相机有效帧后处理失败发布本轮SN、已提供帧号/时间、来源及设备，图像缺失；先释放未发布图像，随后以独立空资源范围持有标量输出。结果树仍显示失败，图像显示成功门禁、调度前序门禁和ParameterBindingService源成功校验均保持，不将字段可读当执行成功。

新增字段类型与成功完整性拒绝、快照最后reader释放、失败结果表呈现及图像缺失用例，并扩展实际相机拼接失败为SN8/帧42/设备可读、两图缺失、恢复SN9。全部已编译未运行。最终全量Release 0错误、3302警告、14.28秒，临时日志 SunEyeVision-failed-fields-build.log。主设计、架构总览和控件台账同步；未启动测试/程序/探针。采集失败发生于工具调用之前，原件失败计数、模块状态和原生错误码完整映射仍待接入，不宣称全部失败语义或原件体感已完成。

### 相机实际采集失败分类、冻结输入与失败计数接通

按原件实际GetImage失败分支及设置重置分支，集中贯通公开 CameraFrameAcquisitionException、CameraRuntimeManager 的实际 Adapter.CaptureAsync 分类、ImageSourceHostInputPreparer 冻结失败输入、ImageSourceRunState 计数、Runtime及同一结果reader。只转换已分类取帧失败，取消、配置、身份及恢复/释放异常保持传播；聚合清理失败不冒充普通相机结果。计数为可选Int32字段，成功和后续处理失败读回累计值，采集失败不产生SN/帧号/图像；非相机不填。SN和失败次数同步接入正式手工来源。原件依据与接缝见 evidence/ImageSource采集失败次数原证与接缝-20261111.json。

新增真实宿主连续失败、未分类错误、成功恢复、私有隔离、设备更换和实际经过本地模式的重置用例；设备管理用例同步验证公开错误分类与曝光/增益恢复。全部已编译未运行。全量Release 0错误、6087警告、22.69秒，临时日志 SunEyeVision-camera-failure-count-build.log。主设计、架构总览和控件台账同步，未启动测试/程序/探针。计数重置当前只能处理Runtime实际观测的来源/设备变化，未执行的中间设置及同值显式重置仍待闭合；模块状态和原生错误码全映射、原机动态和窗口体感未验。

### 已接纳设置事件贯通正式/私有状态重置

已用FieldChangeRevisions记录宿主输入节点SettingsSchema字段的实际接纳变化。正式戳归节点生命周期，提交及Undo/Redo统一在RetireChangedDomains推进；私有ApplyFields/PreviewFields分叉，RebaseAcceptedDraft继承，运行值回读和显示值不推进戳。HostInputFactoryContext冻结正式/私有戳，处理上下文只读已声明设置，ImageSourceRunState用来源/设备戳重置失败次数、用初值戳重设SN。无第二套参数模型、历史运行状态或文件格式改动。

新增连续失败后设备无运行切回、Undo+Redo、显示往返不重置、初值改回重设、私有来源/初值往返、提交重基继续计数、同值不造戳及正式私有隔离的完整宿主用例，已编译未运行。全量Release 0错误、6087警告、22.92秒，临时日志 SunEyeVision-configuration-revisions-build.log；消费者及哈希见 evidence/ImageSource设置事件与状态重置消费者-20261111.json。主设计、架构总览和控件台账同步；未启动测试/程序/探针。本批替代前批"只处理运行观测变化"的限制。底层同值SetParam与UI事件对应、模块状态、原生错误码和原机体感仍未确认。

## 2026-11-09 VM 原厂 SDK 证据收口（当前有效）

已从 `D:\Program Files\VisionMaster4.4.0` 的发布目录、官方样例、XML/CHM 和 REA 元数据确认 VM 存在两条不同 SDK 产品线：`Development\V4.x` 下的 Platform SDK 面向外部应用（`VM.Core`、`VM.PlatformSDKCS`、`VMControls`、`VmSolution.Load/CloseSolution`、`VmProcedure.Run`、模块回调、前端/渲染控件）；`MVDAlgorithmSDK` 面向算子/工具作者（`MVDSDK.*`、`MVD_Algorithm.Net.dll`、参数控件、算法句柄和部署工具）。证据见 `docs/collaboration/evidence/VM原厂SDK发布边界静态取证-20261109.txt`。

当前 `PluginDevKit` 只能归入 Tool SDK，不能再作为 VM 外部应用 SDK 的等价物。最终发布边界分为 `sdk/platform/net9.0`（外部软件门面）和 `sdk/tool/net9.0`（工具作者包）。Platform SDK 主链已落地到 `src/Platform.Sdk/PlatformRuntimeHost.cs`，覆盖方案打开/保存/关闭、流程/节点/设备身份枚举、单次与连续流程运行、结果订阅/退订和资源释放；Group、真实设备连接控制、渲染控件和真实 VS 外部工程验收仍未闭口。
## 2026-11-09 VM SDK 取证后当前 Release 复核（当前有效）

依据 VM 原厂 SDK 两条产品线静态证据，未把 `PluginDevKit` 错标为外部应用 SDK。重新执行 `Run-NeutralReleaseProbe.ps1 -SkipBuild`：PASS，正式载荷重新封签 `F76B379F3163FE4829521F3F89AF975A1CA3CADFCB9D1F73AAFA583C2C53264C`；Plugin.SDK 退役门禁 PASS（现行消费者 0、历史目录旧引用 20）。生产参数窗探针同一 Release 复核：ImageLoad 绑定/首显 `491/1364ms`，重复 Tab `0ms`；BlobAnalysis 绑定/首显 `1176/441ms`，ROI 组合 `1782ms`，运行页/结果页空闲构造 `2157/1380ms`，首次第 2/3 页 `409/412ms`，重复切换 `0/29/43ms`；两工具 Session→正式参数控件→捕获/回执→关闭释放 PASS。该读数只确认当前代码链无回退，不宣称 VM 动态性能等效。
## 2026-11-09 Platform SDK 合同代码回归（当前有效）

已依据 VM Platform SDK 静态程序集与官方样例新增 `src/Platform.Sdk.Contracts`，公开 `IPlatformRuntime/IPlatformSolution/IPlatformExecution/IPlatformResultSubscription` 及方案、流程、节点、结果合同；不引用 Application、Execution、Persistence、UI 或旧 Plugin.SDK。发布目录为 `PluginDevKit/sdk/platform/net9.0`，模板为 `PluginDevKit/templates/PlatformApplication.Template`，构建脚本为 `PluginDevKit/scripts/build-platform-sdk.ps1`。模板已明确覆盖父级 Tool SDK 默认路径，干净验证工程 restore/build/run 成功并输出 `SunEyeVision Platform SDK contract 1.0`；仅有离线 NU1900 警告。证据见 `docs/collaboration/evidence/PlatformSdk合同边界回归-20261109.txt`。

Platform host adapter 已接入真实 `DocumentSessionManager`、执行批次、连续运行和结果回调；干净模板已完成 V5 方案加载、流程/设备身份枚举、空流程执行、连续运行一轮后停止、关闭释放验收。Group、真实设备连接控制、WPF 渲染控件扩展以及 Visual Studio 实际启动/附加验收仍未完成；不得把这些未验项写成已完成。
## 二、已定案、不要再反复讨论

- **版本口径**：方案格式版本 = V5；解决方案文件 `4.solution` 的 `SchemaVersion` = 2（与节点配置格式版本无关）。
- **数据根**：缺省 `%LocalAppData%\SunEyeVision`；配置存在但读不出直接抛异常，不兜底（rule-015）。本机 `Root=D:\SunEyeVisionData`，方案/日志零迁移。
- **Debug 与 Release 数据根不同**：`dev\Debug` 无 `App.ini` 时走缺省根，用 Debug 做人验看不到 `D:\SunEyeVisionData` 的方案，不是迁移失败。
- **构建口径**：唯一解决方案 `SunEyeVision.slnx`（61 工程）；全量 `dotnet build SunEyeVision.slnx -c Release --no-incremental`。

## 三、未验证（不得记作已通过）

统一基线真实程序人工验收、VS 设计器验证、真实相机/硬件、VM 动态差分、主仓推送（当前未 commit / 未 push）。

## 2026-11-09 当前执行批次：VM 参数树对齐后的重型控件延迟物化（最新）

本批继续沿 VM 已确认的 `TabControl.ItemsSource + ContentTemplate`、`ParamListView` 数据树和参数根重建入口落地，不再增加探针或第二套兼容架构。Blob ROI 继承参数按选中模式延迟创建、ROI 资源字典提升到 `Plugin.Wpf` 共享资源边界；`FieldLayout.Advanced=true` 的普通字段只登记状态和模板身份，真正的 VM 逆向编辑器在高级分组可见时才物化；`DeclaredFieldAccess` 仍是唯一值、错误、提交、事件和释放合同。代码落点为 `src/Plugin.Wpf/Fields/DeferredDeclaredFieldVisual.cs`、`DeclaredFieldsView.cs`、`src/Plugin.Wpf/Presenters/Regions/NativeRoiInheritanceBinding.cs`、`NativeRoiUiDraftControls.cs`、`tools/SunEyeVision.BlobAnalysis/Wpf/Views/BlobRoiUi.cs`、`src/Plugin.Wpf/Themes/Generic.xaml` 和 `RoiSelectControl.xaml`。

最终验证：全量 Release 构建 0 错误、6064 个既有警告；`Run-NeutralReleaseProbe.ps1 -SkipBuild` 与 `Test-PluginSdkRetirementGate.ps1` 均 PASS；最终正式载荷 SHA-256 为 `31F58A1ADB399D0B03D17E8176CBFC4407FA802255C52A2A5B6B4CEB130E01F0`。串行生产探针 ImageLoad 绑定/首显为 523/1415ms，BlobAnalysis 绑定/首显为 1459/476ms，首次切换第 2/3 页为 326/438ms，重复切换为 0/27/44ms；Session→正式参数控件→捕获/回执→换节点/关闭释放 PASS。读数受机器和资源状态影响，只确认链路无回退和重复 Tab 复用，不冒充 VM 动态耗时。

当前判断：首屏全量 eager 已移除，重复 Tab 已进入复用路径；剩余成本集中在未预热页的首次视觉树物化。VM 动态 UI 线程耗时、实例复用边界和释放线程顺序仍未取得，不能写成 VM 动态等效。完整记录见 `docs/collaboration/evidence/VM启动到工具链完整落地复核-20261109.txt` 与 `docs/collaboration/evidence/RuntimeEditorProductionProbe-20261109-atomic-final.txt`。
## 2026-11-09 当前收口与外部边界回归（当前有效批次）

本批没有重新引入旧自研工具或旧 Plugin.SDK。当前正式 Release 仍只准入 ImageSource 与 BlobAnalysis，启动→方案管理器→主工作区壳→发布准入→节点配置→参数页→执行/结果→关闭释放链保持单一实现。最终全量 Release 构建 0 错误、6064 个既有警告；正式载荷封签为 `31F58A1ADB399D0B03D17E8176CBFC4407FA802255C52A2A5B6B4CEB130E01F0`。NeutralReleaseProbe 与 Plugin.SDK 退役门禁均 PASS。

最终生产探针读数：ImageLoad 参数绑定/首显 `523/1415ms`、重复 Tab `0ms`；BlobAnalysis 绑定/首显 `1459/476ms`，首次切换第 2/3 页 `326/438ms`，重复切换 `0/27/44ms`。Session→节点→正式参数控件→捕获/回执→换节点/关闭释放 PASS。读数受机器和资源状态影响，不能宣称 VM 动态等效；Visual Studio 实际附加和人工视觉验收仍未完成。

两工具 Runtime 回归补跑：ImageSource `31/31`、BlobAnalysis `39/39`；ImageSource 本地文件格式用例使用独立 `S2_CASE_ROOT`，未把缺失环境变量误报为代码失败。

PluginDevKit 已按发布边界回归：SDK Contracts/Runtime/WPF DLL 与两个模板构建成功；这只确认外部 DLL 边界和模板构建，不把 VS 实际附加写成已通过。证据统一回填 `docs/collaboration/evidence/VM完整链路代码落地回归-20261109.txt` 与 `docs/collaboration/evidence/RuntimeEditorProductionProbe-20261109-atomic-final.txt`。

门禁口径已补全：历史工具目录仍有 20 个旧 SDK 项目引用，但全部不在 `SunEyeVision.slnx`、不进入当前 Release；现行解决方案消费者、现行工具消费者和现行源码实时扫描均为 0。历史目录保留作 VM 重建输入，不作为当前产品依赖。

## 2026-11-09 Blob 参数双轨清理（当前有效增量）

审计确认 Blob 运行参数仍保留一整套"元数据不完整时按代码逐行创建控件"的备用分支；当前 VM 参数 XML 已完整覆盖该链，因此本批删除备用分支和对应的第二套 `BlobRunUiState` 编辑器/范围/阈值状态。现在 `BlobParameters.xml`、`BlobParameterDefinition`、`ParameterPresentationTree`、`DeclaredFieldsView` 是唯一参数来源，`BlobRunUiState` 只保留支持项校验和会话退役。

验证：Blob WPF 专项构建 0 错误；全量 Release 构建 0 错误、6062 个警告；NeutralReleaseProbe PASS，正式载荷 SHA-256 为 `F91AC7CBF9D03B12F98E2DDAA3F7BC29E9CB5161369AF072F3AD2BF8A85DBBC2`；生产探针 ImageLoad 绑定/首显 `761/1460ms`，BlobAnalysis 绑定/首显 `1497/442ms`，首次切换第 2/3 页 `311/419ms`，重复切换 `0/34/47ms`，两工具 Session→正式参数控件→捕获/回执→关闭释放 PASS。Plugin.SDK 退役门禁仍 PASS（现行消费者 0，历史旧引用 20）。

最终校正：正式状态的 `RetireInteractions` 保持为会话租约的无操作退役，不把正式参数树字段误标为失效；重新全量 Release 构建 0 错误、6064 个警告并封签 `31F58A1ADB399D0B03D17E8176CBFC4407FA802255C52A2A5B6B4CEB130E01F0`。同一构建生产探针 ImageLoad 绑定/首显 `523/1415ms`，BlobAnalysis 绑定/首显 `1459/476ms`，首次切换第 2/3 页 `326/438ms`，重复切换 `0/27/44ms`，两工具关闭释放 PASS。
## 2026-11-06 迁移 REA 历史架构与源码树方案

已从 `D:\MyWork\REA逆向测试` 迁入与架构、源码树、插件边界、配置宿主、调试会话和验收模型直接相关的原文，位置为 `docs/07-工具逆向/历史-REA逆向测试/`。旧项目的 `VisionReplica.slnx` 和 `src/Vision*` 已确认是"独立兼容重建"实施树，不是已证明等同 VM 的最终树；旧 `*.vmx.json`、未闭合 `.sol`/SDK/ABI 和独立实现不直接迁入产品。历史树已回填 `docs/01-方案设计/2026/11/06/最终源码树评审稿-证据分级-20261106.html`，下一步按 VM 真实程序集、模板、NodeData 和生命周期证据逐项目映射。
## 2026-11-09 SDK 合同构建后 Release 复核（当前有效增量）

新增 `Platform.Sdk.Contracts` 后重新执行全量 `dotnet build SunEyeVision.slnx -c Release --no-restore -v:q`：0 错误、62 个 NU1900 离线漏洞源警告。`build-platform-sdk.ps1 -Configuration Release` 成功发布 Platform 合同 DLL/XML/manifest；NeutralReleaseProbe PASS，最新正式载荷封签 `8DF30ADD27EFEE87BC69A8D956C5D4B2C877F0DFD891A19B239A5EA9D4EC2D0E`；Plugin.SDK 退役门禁 PASS（现行消费者 0、历史目录旧引用 20）。本次未改 UI/工具生产链，沿用最近生产探针记录；Platform 合同模板的独立工程验证见 `docs/collaboration/evidence/PlatformSdk合同边界回归-20261109.txt`。
## 四、最近 12 个批次

下面按倒序排列，最早批次已归档：`history/CURRENT_TASK_ARCHIVE_2026-11.md`、`history/CURRENT_TASK_ARCHIVE_2026-10.md`。

## 2026-11-09 VM 原厂启动阶段顺序纠偏（当前有效批次）

用户提供的原厂阶段截图与既有 REA 静态捕获已对齐：VM 的可见顺序是"品牌启动页（快速过渡）→ 方案管理器可操作 → 用户打开方案后工作区加载覆盖层 → 完整方案工作区"。原件静态调用链为 `App.OnStartup → animatedSplashScreenWindow → Program.BeforeStartMian → InitMainWindow → ParamTabControl.PreLoadPage/启动信号 → ShowFrontendUI/ShowMainWindow → ProjectManager.OpenRecentSolution`。证据见 `docs/collaboration/evidence/VM启动阶段顺序静态对照-20261109.txt` 及 `D:\MyWork\REA逆向测试\docs\architecture-recovery\startup-order-cil-evidence.json`；该捕获明确 `runtimeExecuted=false`，因此只确认顺序，不确认动态耗时。

此前本方 `App.OnStartup` 先显示 `MainWindow` 和方案加载覆盖层，直接跳过方案管理器，属于错误的本方设计假设。本批已调整为无直接方案参数且未隐藏起始页时，先显示 `StartPageWindow` 收集用户选择；选择完成后才创建/显示 `MainWindow`，并保持方案加载覆盖层连续到方案打开/新建完成。直接文件启动和隐藏起始页是显式旁路。VM 品牌启动页当前只作为快速阶段证据，未重新把自研 Splash 用作长耗时容器。

UI Release 构建已通过（0 错误），并已重新封存正式 Release 载荷；尚未把人工启动验收结果冒充为自动通过或 VM 动态等效。可验收程序：`D:\MyWork\SunEyeVision_V2\Release\SunEyeVision_v1.0.0\SunEyeVision\SunEyeVision.UI.exe`。本次清单共 502 项，构建输出仅有无法访问 NuGet 漏洞服务的 NU1900 警告。

### 2026-11-09 新建方案拖放节点链路修复

人工验收发现：新建空方案后流程 Tab 已可见，但 Tab 对应画布在同一调度周期尚未完成 `DataContext` 接管，工具箱拖放入口仍从画布直接读取当前流程，错误提示"无法获取当前工作流"。同时该提示未传递主窗口 Owner，可能被主窗口遮挡。现已在 `src/UI/Services/Interaction/DragDropHandler.cs` 的拖放入口增加主窗口选中 Tab 的同身份回退与画布补绑，并将两处异常提示的 Owner 设为画布宿主窗口。正式 Release UI 构建已重新通过（0 错误）并完成载荷封存；人工需复测"新建方案→拖入图像源/Blob 节点→弹窗层级"。

## 2026-11-09 VM 对齐组装批次：方案管理器与两工具完整参数页

本批按 VM 的完整可见语义收口，默认启动链固定为"快速启动阶段→方案管理器可操作→用户打开/新建方案→工作区加载遮罩→节点配置状态→隐藏状态完成当前页→窗口可见→其余页空闲预热→Tab 复用已建页"。`App.OnStartup` 的默认路径已先显示 `StartPageWindow`，选择完成后才创建 `MainWindow`；指定文件和隐藏起始页是显式旁路。

ImageSource 单页直接完成；Blob 工厂按 VM 静态的参数树、`ContentTemplate` 和 Tab 宿主语义改为"选中页先就绪、窗口首显后空闲逐页预热、已建页复用"。`BlobUiComposition.ReadyTask` 只在当前选中页完成后结束，首帧不再等待运行参数和结果页，也不允许当前页以空壳先显示；未预热页首次点击仍有一次明确记录的物化成本，后续 Tab 只改变选择。换节点、关闭和迟到回调仍沿现有 `SettingsLease`、代次和 `Dispose` 合同，未引入第二套生命周期。

UI Release 已重新构建并封存，0 错误；本轮全量 `SunEyeVision.slnx` Release 构建 0 错误、6132 个既有警告，PluginDevKit 宿主准备后载荷以 `A7E3C36BB5DD76E82E147514A8F43ACEC45827AE9BF873D783D2E691D238D9F1` 重新封签。正式程序路径：`D:\MyWork\SunEyeVision_V2\Release\SunEyeVision_v1.0.0\SunEyeVision\SunEyeVision.UI.exe`。本批尚未把人工启动、节点打开和三页内容验收写成已通过；下一步只做一次完整正式 Release 回归并记录启动、方案管理器、节点窗口、首次/重复 Tab、换节点关闭和迟到回调结果，不再追加零散探针。

## 2026-11-09 VM 对齐启动准入与当前工具集收口（当前有效批次）

本批完成启动到当前两工具准入链的代码收口。正式 Release 准入探针确认此前 ComponentLoading 约 4.4–4.9 秒的根因是把 CLR 可信 .NET/WPF 框架副本从发布目录重复映射并递归装载；现由 `src/Plugin.Runtime/ReleasePayloadAuthority.cs` 依据 `TRUSTED_PLATFORM_ASSEMBLIES` 跳过共享框架副本，保留产品锚点、发布清单和实际工具依赖身份校验。正式探针总耗时 722ms，ComponentLoading 264ms（RuntimeAssemblies 54ms、RuntimeDefinitions 209ms、ToolDirectory 7ms）；准入程序集只有 `SunEyeVision.Tool.ImageSource.Runtime`、`SunEyeVision.Tool.BlobAnalysis.Runtime`，组件 4 个，工具箱可用项 2 个。证据见 `docs/collaboration/evidence/启动链准入分段回归-20261109.txt` 与同名 JSON。

`src/UI/Shell/Controls/Toolbox/ToolboxViewModel.cs` 已隐藏未部署、未映射和未准入的历史目录条目，当前工具箱只展示 ImageLoad 与 BlobAnalysis。两工具仍按 VM 目标在隐藏状态完成参数页/ROI/运行/结果页组装，Tab 只切换已存在页，窗口关闭继续走代次、租约、退订和 Dispose 链。正式 Release 已重新构建封存，0 错误；仍未把 VM 动态耗时或人工视觉验收写成已通过。

## 2026-11-09 VM 与 CodeBuddy 重构计划对齐审计（当前有效批次）

已完成一次性对齐审计，证据见 `docs/collaboration/evidence/VM-CodeBuddy对齐审计-20261109.html`，并已回填《框架架构总览》。VM 静态链确认 `AlgorithmTabRoot → ParamsConfigControlBase → ParamsTabUserControl → ParamListView/ParamUserControl → DataTemplate`；当前 `ParameterPresentationTree`、逆向 Native 控件、ImageSource 单页完成/Blob 选中页就绪与空闲预热、统一租约/退订/Dispose 链已覆盖可迁移边界。

CodeBuddy 的"数据树 + DataTemplate"作为目标形态保留；"静态命令式装配必然是性能根因""立即删除 `DeclaredFieldsView`""VM Tab 已证明完全零构建"不作为未经验证的删除依据。下一批按完整链实施：先把 `ParameterPresentationTree` 固定为唯一数据树入口，建立 `Plugin.Wpf` 模板注册表和字段覆盖契约，再按 ImageSource→BlobAnalysis 替换宿主；ROI、范围对、结果显示和资源 Owner 通过显式槽迁移，覆盖生产链后再删除对应旧装配分支。VM 同版本动态 UI 线程耗时、复用边界、释放顺序和真实外部 SDK 仍未确认，继续单独列项。

## 2026-11-09 VM 启动→准入→工具窗口链路落地与验证一致性修复（当前有效批次）

本批把用户要求的完整生产入口固定为一条链：快速启动阶段→方案管理器可操作→用户选方案→轻量主工作区壳→发布载荷准入→服务与方案管理器→方案会话→节点配置窗口隐藏组装→首个参数页可见→其余页复用→执行/结果→关闭退订与资源释放。当前正式目录只准入 ImageSource 与 BlobAnalysis；其他自研工具不进入扫描、预加载或启动耗时，后续按 VM 原件重新逆向迁移。

两工具的 `ParameterPresentationTree` 已是唯一参数页数据入口，`DeclaredFieldTemplateRegistry` 统一把字段身份、编辑器类型、范围对、对话组合映射到 VM 对齐模板槽；原厂 `ParamListView` 的 ItemsControl/DataTemplate 负责行呈现，ROI、运行参数、结果显示等重型控件仍以显式槽挂接，不复制业务状态。当前宿主在窗口显示前完成选中页并等待 `IToolSettingsViewReady`，其余 Blob 页在首帧后空闲预热，Tab 只选中已登记或正在完成的页；会话代次、租约、回调退订和 Dispose 继续由统一宿主合同收口。

正式 Release 准入回归已通过：`Run-NeutralReleaseProbe.ps1 -SkipBuild` 返回 `PASS`，确认发布清单、ImageLoad→BlobAnalysis Runtime 执行、保存/重开/取消排空及无 WPF/UI/SDK 泄漏。该脚本已增加探针源码时间戳检查，默认发现探针落后于 `ReleasePayloadAuthority` 或探针源码时自动重建；只有明确 `-SkipBuild` 才复用现有产物，避免再次出现旧构造签名混入新载荷的 `MissingMethodException`。当前仍未把 VM 动态耗时、真实人工视觉验收或 VS 外部工程验收记作通过。

全量 `dotnet build SunEyeVision.slnx -c Release --no-restore -v:minimal` 已通过（0 错误；本轮串行复核为 6132 个既有警告），正式 Release 载荷重新封存；随后门禁、NeutralReleaseProbe 和 RuntimeEditorProductionProbe 均通过。当前阶段可交付基线为"启动顺序、两工具准入、选中页首显、其余页空闲预热、Tab 复用、Runtime 执行和生命周期收口"，未实现工具保留在历史逆向层，不再混入本阶段负担。

Blob 的就绪合同已调整为"当前页完成后才结束"，避免窗口首显空壳；其余页只在首帧后的空闲阶段组装并缓存。对应生产探针见 `docs/collaboration/evidence/VM完整链路代码落地回归-20261109.txt`：当前 BlobAnalysis 首选页绑定约 1333ms，窗口首次呈现约 382ms，ROI 组合约 1929ms，运行页/结果页空闲预热约 1565/1120ms，首次 Tab 292/427ms，重复 Tab 0/20/36ms。该结果证明去掉全量 eager 可以收回启动等待，但重型槽首次物化成本仍未达到 VM 目标；下一批按 VM 数据树/DataTemplate 复用继续降低 ROI、运行和结果槽的首次构造成本。
## 2026-11-08 产品主线优先级调整（当前有效批次）
本轮手动验收确认当前窗口先显示空壳再组装，造成空白停留。已定位为 `MainWindowRuntimeEditing.InitializeRuntimeEditor` 先调用 `window.Show()`，再异步 `BindDraft`。代码已调整为隐藏状态完成首个参数页和结果预览后再显示，节点失效时清理隐藏窗口。VM 原件静态补证见现行架构总览，动态耗时仍未冒充已确认。

外部 SDK 的 Contracts、Runtime/WPF 分层、发布 DLL 边界、模板和启动脚本继续保留，VS 外部附加和真实外部工程验收延期到产品主线完成后。当前优先完成 ImageSource→BlobAnalysis 的窗口宿主、参数模板、Tab 复用、回调退订、换节点关闭、结果 reader 和资源释放整链。外部 SDK 只维护架构能力和发布入口，不作为本阶段产品验收阻塞项。

## 2026-11-08 Blob 首屏与首次切 Tab 时序纠偏（当前有效批次）

上一版为降低首帧耗时，把 Blob 当前页组合也放入 `SystemIdle/ApplicationIdle`，形成"窗口先可见、当前页随后补挂"的跳变，并让第一次切 Tab 承担目标页首次组装成本。该时序与 VM 的可见语义不一致。现已改为：当前选中页完成组合后才允许窗口 `Show()`；首次及后续 Tab 切换在当前 UI 回调中完成目标页组合；非当前页继续在首屏之后后台预热并由 `_builtPages` 复用。新增 `IToolSettingsViewReady` 就绪合同，宿主等待 Blob 当前页就绪后再进入可调试状态。UI Release 构建 0 错误，实际运行窗口人工截图待本轮统一验收。

按需编辑器加载后的 `RuntimeEditorProductionProbe` 已复测。ImageLoad 参数页绑定 682ms、首显 1320ms，BlobAnalysis 绑定 1098ms、首显 357ms，ROI 组合 1348ms，运行页首次 387ms，结果页首次空闲组装 1108ms，重复切换 0/18/55ms；两工具实际 Session、参数捕获、回执和关闭释放均通过。证据见 `docs/collaboration/evidence/ImageSource-Blob-按需编辑器加载回归-20261108.txt`。

## 2026-11-08 启动链差异审计（当前有效批次）

现有启动页是对启动链过慢的补偿，不是 VM 目标设计。`src/UI/App.xaml.cs` 当前在主窗口创建前依次等待正式插件准入、数据根、服务、解决方案管理器、主题和启动决策；历史启动日志 `D:\SunEyeVisionData\Logs\2026\11\08\SunEyeVision_172710.txt` 显示主窗口 `Show` 约在启动后 60183ms，`Service.Initialize completed` 已到 54026ms，主要耗时发生在更早的插件准入/程序集扫描阶段。VM 原厂静态入口包含方案加载开始/进度/结束回调，结合用户实机观察可确认其工作区壳先进入可见状态，再在壳内推进方案和工具装配。本批先固定差异与证据，不把启动页继续当作性能方案；下一批按"壳先可见、后台准入与方案装载、状态覆盖层、失败可恢复"设计启动链，先分段测量 Plugin.Load、Service.Initialize 和方案恢复，再实施整体重构。

已先修正启动前一处确定的重复成本。`ReleasePayloadAuthority` 不再默认在每次启动时对全部 606 个发布条目约 834 MB 逐个做 SHA-256，正式组件及其依赖仍在实际加载路径通过 `VerifyApprovedFile` 校验，产品锚点仍在准入阶段校验；需要完整封包审计的探针可显式传入 `verifyAllFilesOnAdmission:true`。UI Release 构建通过 0 错误。首次完整启动时间线仍需在不受外部探针进程干扰的环境中复测。

进一步分段确认：`--toolbox-probe` 在组件编辑器全部预加载时约 27024ms，其中 `ComponentLoading` 约 26015ms；编辑器延迟加载后总计约 4882ms，`ComponentLoading` 约 4066ms，`PayloadValidation` 约 121ms。现行 `RuntimeDirectorySnapshot` 只在启动准入时构建 Runtime 定义，WPF 编辑器按工具首次打开通过同一发布身份和依赖校验链解析。该改动已完成 UI Release 构建 0 错误，独立启动根已在约 6.4–6.8 秒进入起始页，记录见 `docs/collaboration/evidence/启动链分段回归-20261108.txt`。完整用户数据根方案恢复仍需单独复测。

本轮新增的早期隔离时间线已把启动边界拆开：Splash 显示约 `1412ms`，`Plugin.Load` 任务返回约 `1425ms`；在缺少 `release-payload.json` 的编译输出上，完整准入断言约 `1508ms` 明确失败。该结果说明隔离编译目录不是正式发布载荷，不能用它推导 VM 或正式产品的启动时长；正式启动耗时必须使用包含发布清单的 Release 目录，并同时记录 `Plugin.Load`、`Plugin.Assert`、`Service.Initialize`、`SolutionManager.Initialize` 和 `MainWindow.Constructed`。新增 `startup-trace.txt` 仅在隔离启动根写入，避免早期日志系统尚未初始化时丢失关键阶段。

随后使用同卷硬链接挂载正式载荷并替换当前 UI DLL 完成链路回归：`MainWindow.ContentRendered` 约 `2.148s`，`Plugin.Load` 完成约 `6.934s`，`Service.Initialize` 完成约 `7.214s`，`SolutionManager.Initialize` 约 `0.4ms`，`MainWindow.WorkspaceInitialized` 约 `7.338s`（注入耗时 `73.1ms`）。这证明壳先显的实现已生效，当前主要成本集中在插件准入/组件加载；完整证据见 `docs/collaboration/evidence/启动链壳先显与正式载荷回归-20261108.txt`。该夹具调整了临时载荷清单哈希和宿主身份，只用于代码链路回归，不作为正式发布验收；正式 Release 仍需重新封包复测。

旧图像预热探针已移除：`ImageWarmupMode`、`PrewarmThreadPool()` 和 `image-warmup-*.json` 只服务早期线程池对照，不是图像解码，也不是 VM 能力。当前 ImageSource 的解码/复制只在正式 Runtime 执行链中按输入发生；启动不再设置线程池下限、不等待空任务、不预解码图像。历史对照日志仍保留作证据，但不再作为产品启动路径或优化目标。当前约 4.25 秒的 `Plugin.Load` 成本来自 Runtime 准入和依赖装载，不能记为图像预热成本。

Roslyn 预热另行核对：`src/CommonControl/ScriptEditorCore.xaml.cs` 仍保留 `WarmupForStartup()`（MEF + `ScriptWorkspace`）和编辑器实例级 `WarmupCompletionAsync()`；它们现在只在真正创建 Script 编辑器控件时按需启动，已从 `tools/SunEyeVision.Tool.Script/ScriptTool.cs` 的插件加载静态构造中移除，`ScriptCompiler.Warmup()` 也不再在应用启动时执行。它们是当前自研 Script 编辑器的补全、语义诊断和 Emit 依赖，不是 ImageSource/Blob 的窗口组装，也不是 VM 已确认的通用启动预热。VM 逆向目前只确认 `Program.InitMainWindow -> MainData.PreLoad()` 预加载菜单/工具箱元数据，以及 `VMControls.WPF.RenderThreadPool` 渲染线程池；未发现 Roslyn、MEF 或同等 C# 编辑器预热证据，不能把当前 Roslyn 方案冒充 VM 设计。

脚本工具的处理决定：在 VM 脚本工具完整入口、编辑、编译、结果和释放链迁移完成前，不删除 Roslyn 编辑器能力；但不再把它作为全局启动优化依据。ImageSource/Blob 阶段不调用、不等待 Roslyn 预热。后续按 VM 脚本实现替换时，删除 `ScriptEditorCore` 的 MEF/Workspace/Completion 预热及 `ScriptCompiler.Warmup()`，同时删除只服务于该编辑器的引用和诊断链，并以脚本窗口首开、再次打开、编译、取消和关闭回归作为删除门禁。

脚本工具减重原则已确定：当前 `ScriptEditorCore` 把 MEF、Workspace、语义高亮、补全、签名帮助、诊断、引用快照、增量文档桥和 Emit 缓存全部带入工具窗口，不能继续作为 VM 对齐目标。VM 已确认的脚本入口是可复用的脚本窗口、执行/停止事件、参数读写、运行回报和关闭重建；后续实现只保留这些生产链所需的窗口状态、脚本文本、参数合同、执行适配器和回调释放。高级 Roslyn 能力若经证实仍需保留，只能作为独立可选编辑器层，不能进入应用启动、ImageSource/Blob 或所有工具的公共宿主链。

启动范围重新固定：当前产品阶段只有 ImageSource 与 BlobAnalysis 进入正式工具目录和启动准入，其他工具全部按 VM 原件重新逆向，未完成迁移前不得被启动扫描、程序集预加载、编辑器构造或脚本预热带入。启动目标改为 VM 语义的最小主工作区壳、菜单/工具箱元数据预加载、方案会话恢复和按需工具装配；不再为历史工具保留启动兼容路径。当前 `PluginManager`、服务初始化、解决方案恢复和 Splash 的分段耗时仍需继续收口，只有在正式载荷仅含两工具且主窗口壳接管稳定后，才能把启动页移除并宣称 VM 对齐。

本轮按用户决定直接收口 VM 静态对齐目标：应用启动不再创建 Splash，主工作区轻量壳作为唯一启动窗口先显示，插件准入、服务初始化、方案管理器和方案恢复都在该窗口遮罩内推进；ImageWarmupMode、线程池空任务预热和图像解码预热探针已从代码移除。UI 宿主同时移除了未被 ImageSource/Blob 使用的 CommonControl、AvalonEdit 和 Roslyn 包引用，避免脚本编辑器重依赖进入启动进程。VM 动态启动未再执行，当前结论仅基于 `Program.InitMainWindow -> MainData.PreLoad()`、工具箱/菜单元数据预加载、主窗口回调和 `RenderThreadPool` 静态证据。UI Release 编译复核通过，3315 个既有警告、0 个错误；正式载荷启动与两工具人工验收仍单独记录，不把静态对照记作动态性能通过。

用户启动正式 Release 时发现 `SunEyeVision.Foundation.dll` 的 SHA 与 `release-payload.json` 不一致。原因是全量构建在封包阶段失败后把新 Foundation 写入旧 Release 目录，旧清单仍被保留。已重新完成 UI Release 构建和 `Seal-ReleasePayload.ps1` 封包，当前清单与 `SunEyeVision.Foundation.dll`、`SunEyeVision.UI.exe` 的 SHA 已一致，清理了 Release 目录中残留的 CommonControl、AvalonEdit 和 Roslyn 文件。该修复覆盖发布身份门禁，未执行 VM 动态启动测试。

## 2026-11-08 启动页去留门禁（当前有效批次）

启动页暂不删除。当前它承担的是启动反馈，不是性能实现。若在主窗口仍要等插件准入、服务初始化和启动决策完成后才创建的状态下直接删除，用户会看到进程已启动但桌面无可交互窗口的空等待，行为比现有启动页更差。

VM 对齐目标固定为"主工作区壳先可见，壳内显示加载遮罩和阶段进度，插件准入、服务初始化、方案恢复及工具装配在同一窗口内推进"。启动页只保留到主窗口壳完成接管，不能作为长期替代方案。迁移期间必须同时满足以下门禁：

- 主窗口壳显示前只允许执行最小进程、单实例和 WPF 资源初始化，不得先构造完整工具编辑器树。
- 壳显示后工具目录、服务、方案和设备恢复均通过可观测阶段推进，未就绪时禁止误操作，失败可恢复。
- 默认 `D:\SunEyeVisionData` 与隔离启动根分别记录 `ShellVisible`、`PluginAdmission`、`ServiceInitialize`、`SolutionReady` 和 `MainWindowReady`，不得用隔离根读数代替默认根。
- 只有在默认根连续回归确认主窗口接管后不再出现空白等待，才允许移除独立 Splash。此前保留 Splash，不把"隐藏启动页"记作 VM 对齐完成。

现有证据：独立启动根约 6.45 秒完成服务初始化、约 6.81 秒进入启动决策；默认根最近一次约 5.3 秒完成服务初始化、约 8.8 秒主窗口出现，历史默认根记录曾在服务初始化前耗时 21–54 秒。该差异说明启动链仍需整体调整，不能通过删启动页掩盖。

本轮已先落地可见时序修正：`HandleStartupDecisionAsync` 在构造并绑定完整主窗口后立即 `ShowMainWindow("workspace shell")`，再打开起始页或通过主窗口遮罩恢复指定方案；不再等待起始页返回后才显示主窗口。指定方案恢复使用主窗口内的"正在打开方案"遮罩，并以 `finally` 保证异常时关闭遮罩。该改动只修正可见顺序，没有宣称已解决插件准入和服务初始化的总耗时。

本轮首次 UI Release 构建仍受现有 Release 载荷封装脚本退出码 1 影响；源码编译阶段未出现 C# 错误。随后使用单进程隔离输出 `C:\Users\houzhongjie\.codex\visualizations\2026\11\06\01a1ae75-37f7-7281-b9b8-51a3cf21dc1a\build-ui-serial` 执行 `-t:Compile -m:1 --no-restore`，结果 2755 个既有警告、0 个错误，证明本轮启动与窗口拖动改动可编译。正式 Release 载荷封装仍需在发布环境单独复测，不能把隔离 Compile 结果记作完整发布验收。

针对"启动页和方案窗口鼠标无法移动"，已把 `PluginManager.LoadPluginsAsync` 从 UI Dispatcher 调用改为 `Task.Run` 后等待。插件准入只做载荷文件、程序集和运行目录准备，没有 WPF 线程亲和性；这样准入期间 Splash 和已显示的主壳可以继续接收输入。方案文档读取和主窗口构造仍保留在所属 UI 线程，后续按方案会话的 owner-thread 合同单独收口，不能把这次线程边界调整写成完整异步启动。

当前仍有一个明确未收口点：`InitializeSolutionManager()` 发生在 `HandleStartupDecisionAsync` 创建并显示 `MainWindow` 之前，但它必须在 UI owner thread 构造 `DocumentSessionManager`，不能直接搬到后台。 已在 `App.xaml.cs` 增加 `SolutionManager.Initialize` 与 `MainWindow.Constructed` 独立耗时埋点，下一次使用新隔离 Release 运行时只需读取启动日志即可确认两段真实成本。已先把无会话所有权的 `ServiceInitializer.InitializeServices()`（适配器/日志/静态服务注册）改为后台等待；方案管理器继续在 UI 线程创建，保持 owner-thread 合同。这样只消除服务注册阶段的 Dispatcher 阻塞，仍未让主工作区壳提前于方案管理器创建，因此不得宣称"启动过程已与 VM 完全对齐"。下一步是测量方案管理器构造和 MainWindowViewModel 构造，再决定是否需要独立的轻量壳。

已使用单进程隔离输出 `C:\Users\houzhongjie\.codex\visualizations\2026\11\06\01a1ae75-37f7-7281-b9b8-51a3cf21dc1a\build-ui-serial` 完整执行 WPF `Build`（`-m:1 -p:SelfContained=true`，跳过既有载荷封装），3322 个既有警告、0 个错误；该结果覆盖 WPF MarkupCompilePass2，证明本轮启动埋点和起始页拖动改动可编译。正式发布封装仍需单独验收。

窗口移动语义也已补齐：Splash 原先没有拖动事件；起始页原先只在鼠标命中 `TextBlock` 时调用 `DragMove`；主窗口方案加载遮罩覆盖标题栏时也没有拖动入口。现已让 Splash 内容区、起始页标题区和主窗口加载遮罩都可拖动，并排除起始页按钮、复选框等交互控件。该修正解决"窗口本身没有移动合同"的问题，与 UI 线程是否响应是两个独立验收项：若拖动事件未触发，是窗口设计缺口；若事件触发但 `DragMove` 期间无响应，则是 Dispatcher 被同步工作占满。

方案打开链已拆为后台候选准备和 UI 会话发布：文件读取、JSON/资源候选解码、工具声明冻结改由 `DocumentSessionManager.PrepareOpen` 在后台完成，`OpenPrepared` 只在 owner thread 安装和发布 `DocumentSession`。旧的 `Open` 保留给现有同步调用和测试，当前 UI 外部打开路径已切到新链。正式 Release 构建尚未通过，原因仍是共享 `build_temp` 被并发构建占用和现有 Plugin.Wpf 产物不完整，不能把该批记作已验收。

## 2026-11-08 外部 SDK 验收与旧 SDK 状态纠偏（能力已保留，验收延期）

现行解决方案已不再包含旧工具项目，Plugin.SDK 退役门禁实测为现行消费者 0、工具消费者 0、源码实时扫描 0、SDK 目录条目 0，已满足删除后的最终状态。外部组件身份门禁通过，Runtime、WPF 模板和 SamplePlugin 使用独立输出目录构建通过，记录见 `docs/collaboration/evidence/PluginDevKit外部组件验收-20261108.txt`。外部宿主 PID 32868 已启动，VS 附加仍需在同一管理员会话中取得调试器附加回执。用户截图中的 `VisionFramework.SaveRoundTripChecks.exe` 与 `GroupRoundLifecycleChecks20.exe` 不属于本仓库或 PluginDevKit runtime，不能作为本项目外部 SDK 失败证据。
## 2026-11-07 性能与 SDK 状态纠偏（历史批次，SDK 状态已由 2026-11-08 批次覆盖）

本批把"窗口性能"和"旧 SDK 迁移"拆成两个可并行收口的批次。性能问题不再用连续加探针拖延，现有探针已足以确认本方的第一处真实阻塞：Blob 专用组合和字段编辑器在当前页同步创建重型 WPF 视觉树。REA 本地重建项目的源码证据显示其链路是 `AlgorithmTab` 数据树 → 模板注册表 → 统一窗口壳 → 状态刷新，不能把该项目的测试耗时直接当作原厂 VM 数值，但足以确定当前 V2 的命令式专用组装方向与目标链不同。

性能批次的最快落地顺序固定为：先保留现有生命周期和字段合同，把普通字段与 Blob 专用控件统一登记到数据树和模板槽，不在 Tab 切换回调中临时拼装整组视觉树。然后交付 Blob 的一条完整链，首次显示只创建当前页可见模板，复杂 ROI、运行和结果槽按页首次激活创建一次，重复切换只刷新状态，不重建视觉树。最后以现有 `RuntimeEditorProductionProbe` 验收首帧、首次页切换、重复切换、重绑定和释放。该批独立于旧 SDK 删除，不等 SDK 全迁移才开始。

状态纠偏：`src/Plugin.SDK` 目前只剩空目录，旧 SDK 源码已移除，但正式工具项目仍有直接 `ProjectReference` 和命名空间引用，构建日志已出现 `MSB9008`。因此消费者迁移仍未完成，不能把旧 SDK 退场记作完成，也不能把当前破损引用当作迁移结果。性能批次和 SDK 批次共用新的 Contracts/Runtime/Wpf 合同，但分别验收。

旧 SDK 消费者迁移的新增事实：CircleCircleMeasure 等测量工具的 Runtime 仍可识别到新 `Plugin.Editing.Wpf` 中的基础执行类型，但 WPF XAML 仍直接引用旧 `ToolDebugControlBase`、Measure、ROI、ParamBinding 和 ResultPresentation 控件。旧控件源码已在历史提交 `8e76389de` 从 `src/Plugin.SDK` 删除，当前 `Plugin.Wpf` 尚未形成完整的一对一公共控件闭包。因此不能做纯命名空间替换；先迁公共控件/模板闭包，再迁工具 XAML 和生命周期。

本批已落地并验证：`DeclaredFieldEditor` 对高级字段初始延迟创建输入视觉树；`Plugin.Wpf` Release 构建 0 错误；`RuntimeEditorProductionProbe` 使用当前源码运行 ImageLoad 与 BlobAnalysis 实际 Session，Blob 首屏 364ms，首次第 2/3 页 988ms/1877ms，重复切换 38ms/37ms，捕获、回执和关闭释放通过。该结果只证明第一刀没有破坏生产链，不能记作 VM 等效性能完成。

随后接入 `Plugin.Contracts.ParameterPresentationTree`，通用宿主按树构造页和分组。最新探针仍通过完整 Session、回执、重复切换和释放，Blob 首屏 327ms，第 2/3 页首次切换 627ms/1419ms，重复切换 16ms/27ms。性能数据受运行环境影响，仍以生成层重构完成后的同场景回归作为验收，不把本次回归读数当作 VM 等效值。

数据树已修正同名分组的高级/普通状态拆分，避免改变既有布局语义。修正后 Plugin.Wpf Release 构建 0 错误，生产探针继续通过 ImageLoad/BlobAnalysis 的捕获、回执、重复切换和释放；当前一次读数为 Blob 首屏 433ms，第 2/3 页 1316ms/1546ms，重复切换 25ms/44ms。

## 2026-11-08 两工具首帧调度与空闲预热收口（当前有效批次）

探针逐段对照确认，上一版首显仍把非当前页的 Blob 运行参数和结果控件放在 `DispatcherPriority.Background`，而宿主首帧边界使用 `ApplicationIdle`，因此首帧会等待全部页面组合。已将非当前页预热延后到 `DispatcherPriority.SystemIdle`。首帧先显示窗口，当前页在首个 SystemIdle 阶段按 VM 参数树和模板入口完成，其他页随后一次性创建并缓存，重复切换只刷新状态。

本批验证：全量 `dotnet build SunEyeVision.slnx -c Release --no-restore -p:UseSharedCompilation=false` 0 错误，UI Release 构建 0 错误；ImageSource Runtime 31/31；BlobAnalysis Runtime 38/38；窗口、调试、三页、连续运行和释放 UI 回归 16/16；`RuntimeEditorProductionProbe` 通过两个真实节点的参数绑定、窗口首显、三页切换、重复切换、捕获、回执和关闭释放。最新读数为 ImageLoad 绑定 711ms、首显 1302ms；BlobAnalysis 绑定 772ms、首显 321ms；Blob 第 2/3 页首次切换 221ms/254ms，重复切换 17ms/28ms。证据保存在 `docs/collaboration/evidence/ImageSource-Blob-VM首帧调度空闲预热回归-20261108.txt`。

这次调整把 Blob 首显从同一环境下约 4.6 秒降到约 0.32 秒，首次 Tab 切换维持在约 0.22–0.25 秒，证明首帧阻塞主要来自页面同步组装和非当前页预热调度，不是 Tab 控件切换本身。仍未取得 VM 同机动态耗时，不能据此宣称已经达到原厂数值；Blob ROI 组合约 1.07 秒、运行参数字段树约 1.22 秒、结果显示组合约 0.78 秒仍是本方下一轮控件模板复用和视觉树构造的主要成本。

## 2026-11-08 旧 SDK 消费者闭包映射建立

已对 20 个正式旧 SDK 项目引用做源级分组，补充运行时基类、参数绑定、ROI/测量几何、结果显示、调试窗口、通信和子程序六类闭包的实际消费者、替代合同和阻塞条件。映射报告见 `docs/collaboration/evidence/PluginSDK消费者闭包级迁移映射-20261108.html`。本批只建立可执行映射，不修改冻结的 20 个旧工具，也不恢复旧 SDK 兼容程序集。

下一实施批固定从 ImageFilter、ImageThreshold、Morphology 中选择一条完整 Runtime/WPF 链，先补齐新参数树、图像预览、结果呈现和统一窗口生命周期，再按组迁移通信、测量、控制流/脚本和标定/匹配工具。每个项目的 ProjectReference、XAML 命名空间、资源 URI、旧基类和测试引用清零后，才从旧 SDK 退役门禁移除。

旧 SDK 退役门禁已修正为显式 UTF-8 读取映射 JSON，并保留 UTF-8 BOM，Windows PowerShell 5.1 与 pwsh 均可执行。`-ReportOnly` 实测列出 20 个直接消费者，正式门禁实测以 20 个项目阻断删除，`src/Plugin.SDK` 目录条目为 0。该阻断是当前正确状态，表示旧工具尚未迁移完成，不能删除或恢复兼容程序集。脚本位置为 `scripts/verification/Test-PluginSdkRetirementGate.ps1`，执行输出作为本批门禁证据。


## 2026-11-05 统一开发基线建立；数据目录门禁退出转入实施

main 已指到合并提交b895d697e（双父f5e6b8fde工作流重构分支codex/workflow-toolbox-dataflow＋d44904f38旧main，164个旧提交历史全保留），内容取重构分支为骨架。回退点backup/main-before-sync=d44904f38，origin/main仍9a0834ef8。判定依据：两线自共同祖先4431cfa02（2026-11-02 19:05）分叉3天，main 164提交/分支325提交；git merge预演2012个冲突，其中1719个为同一批VM原件被两边改成不同名字（1106个改名后内容完全相同）。分支承载框架重构（Workflow 39＋Application 55＋Domain 19＋tests 202提交），main承载控件原件迁移（55个代码提交）＋验证夹具（72提交）。定案：以分支为骨架统一，main控件成果按原件映射表分批回补，不做逐文件人工合并。

环境补齐：libs\halcon\runtime\x64-win64\原为空目录（被gitignore屏蔽），Directory.Build.targets:262强制要求存在；已从SunEyeVision_Dev-camera复制25个native dll（369 MB）。唯一解决方案SunEyeVision.slnx（61工程）统一基线全量构建已核实：dotnet build SunEyeVision.slnx -c Release --no-incremental → 0错误/6150警告/2:36.35，与历史全量口径一致（此前738系增量构建读数，已作废），日志.codebuddy\tmp\build-d1-full.log，产物Release\SunEyeVision_v1.0.0\SunEyeVision\SunEyeVision.UI.exe。工具插件新布局为dll直接落根目录，不再有plugins\<Tool>\子目录。前一批对f03 Release的冻结随统一基线切换结束（该冻结仅针对f03旧产物，不适用于统一基线新产物）。

启动门禁事件（只记录，代码未修）：用户首次启动统一基线被「选择软件数据目录」窗口阻断，报「应用目录定位格式不受支持。」。根因是本机%LOCALAPPDATA%\SunEyeVision\data-location.json与D:\SunEyeVisionData\suneyevision-data.json仍为schemaVersion:1（旧main于2026-11-05 11:08写入），基线要求2。临时处置：两处手改为2（原值备份.codebuddy\tmp\*.bak），解决方案文件4.solution的SchemaVersion字段＝2（与节点配置格式版本无关）可读；v2不再读Config\user-settings.json，主题/窗口布局/KnownSolutions偏好会丢一次。该手改属环境处置，不代表门禁已解决。data-location.json／suneyevision-data.json marker／schemaVersion 协商／dataId 目录身份均为我方自建；门禁整体退出的依据是原厂无「选数据目录」环节。

计划依据与分工：门禁退出是既有待办不是新需求（本文件「App数据目录门禁仍未实施退出」「数据目录旧Locate/选择窗/Remember门禁须整体退出」，重构计划「旧统一数据目录启动门禁纳入退出」）。2026-11-05起：rea-investigator负责VM应用层逆向取证＋工具层材料盘点（只写docs\collaboration\evidence\）；framework-refactor负责框架重构，第一批即数据目录门禁整体退出（只改src/tests）；doc-keeper只维护文档。

VM逆向取证实况：本机确认原厂D:\Program Files\VisionMaster4.4.0（此前探测漏检）。Applications\App.ini仅[DefaultSection] SaveSol=C:\Users\houzhongjie\Desktop；AppData.dat为XML产品标识；程序数据全在安装目录（data/ProjectParam/PublicFile/ColorStyle/Lang/Resources/Tools/platforms/myLibs），用户目录仅%APPDATA%\VisionMaster4.4.0\res；VisionMaster.exe字符串SaveSol命中8次，DataPath/UserData/WorkingDirectory/data-location均0次；.sol方案由用户自存（桌面5个），安装目录内无。初步结论：原厂VM无「选择软件数据目录」环节、无数据目录版本协商。注意D:\MyWork\参考项目\VisionMaster是HeBianGu开源示例，不是原厂VM，不作原件证据。

数据根定案（已定案，实施中，非已完成）：数据根写在程序目录App.ini的[Data] Root，不对用户弹窗（原厂VM 4.4的Applications\App.ini全文只有[DefaultSection]与SaveSol=C:\Users\houzhongjie\Desktop，路径配在程序目录ini）。规则：缺省%LocalAppData%\SunEyeVision；配置缺失用缺省并记Info日志；配置存在但读不出直接抛异常、不兜底（rule-015）；本机配Root=D:\SunEyeVisionData，现有方案/日志零迁移。同时退出：不读data-location.json、不读suneyevision-data.json marker、不做schemaVersion协商、不弹「选择软件数据目录」窗。今天的启动拦截是schemaVersion 1≠2造成的真实拦截，仅手工改现场两个文件应急，代码层未修，不得记述为门禁已修复或启动问题已解决。`[Data] Root` 与数据根概念为我方自建，仅借用「配置放程序目录 ini」这一形式；原厂 App.ini 只有 `[DefaultSection] SaveSol`。

数据根在两个输出目录的实际差异（本机实测）：Release\SunEyeVision_v1.0.0\SunEyeVision\App.ini 存在，内容 [Data]／Root=D:\SunEyeVisionData；dev\Debug\App.ini 不存在，Debug 构建启动走缺省根 %LocalAppData%\SunEyeVision（该目录存在，是更早期历史数据）。因此用 Debug 构建做人工验收时看不到 D:\SunEyeVisionData 里的方案和配置，别误判成数据迁移失败；要让 Debug 指向同一数据根，在 dev\Debug 放一份同内容 App.ini 即可。两目录均被 .gitignore 屏蔽（[Rr]elease/ 与 /dev/），App.ini 属本机部署产物、不入库，换机器需重新放一份。D:\SunEyeVisionData 下现有 Config/Solutions/Logs/.recovery，与 ApplicationDataPaths 子目录约定一致；.recovery 与 suneyevision-data.json 属已退出概念的历史残留，仅磁盘残留、不影响运行。

工具身份合同（发布态与开发态强弱不同）：发布态才有 release-payload.json ＋ ToolGroups.xml 的强准入；开发态 dev\Debug\plugins\<Tool>\ 实测仅 dll/pdb/deps.json，无任何清单，形态接近原厂松散目录，不得据此认为每个工具目录都有清单。

版本口径：当前方案格式版本＝V5（历史 V3→V4→V5，本文件旧段出现的 V3/V4 为当时冻结值）。解决方案文件 4.solution 的 SchemaVersion 字段＝2，与节点配置格式版本无关。

状态分列：已通过＝统一基线Release全量构建0错误、产物已出；临时处置＝本机两处数据目录标记手改schemaVersion（原值备份.codebuddy\tmp\*.bak）；实施中＝数据目录门禁整体退出（数据根已定案：程序目录App.ini的[Data] Root，本机Root=D:\SunEyeVisionData且方案/日志零迁移；退出data-location.json/suneyevision-data.json marker/schemaVersion协商/选择目录窗）、main控件原件分批回补；未验＝统一基线真实程序人工验收、VS设计器、真实相机/硬件、VM动态差分、主仓推送（未commit/push）。

## 2026-11-04 用户明确整条生产链贯通

工具UI、交互、工作流、图像源与Blob作为同一原型联动实施及自测；工具箱/节点连线/参数引用/正式与私有执行/同次图像结果/历史保存重开/取消关闭释放全部贯通后才签本次批完成。原主方案、矩阵及本批HTML已同步；缺基础保护，不以局部测试替代生产链。

## 2026-11-04 独立框架集成候选已接日志，构建在途

根设计固定984da7d45。新独立树D:/MyWork/line-aiproject/platform-framework-unified-20261104，分支codex/framework-unified-20261104，以984为基线；B日志d14/e174/6a三提交分别接成ce0d56e48/576b77e92/7d5d2e1a2，仅CURRENT/原主HTML冲突按根最新保留，B独立设计及最终JSON回执完整保留；产品冲突0。候选locked restore自然0，日志framework-unified-restore-20261104.log；候选全量Release已自然退出0：6216警告/0错误，2:28.76，日志framework-unified-logging-build-20261104.log；session25112已终态。候选Diagnostics16/File6/Footer7通过0fail0skip，日志framework-unified-{diagnostics,file-logging,footer}-20261104.log；尚非完整主窗/两工具联动自测通过（独立候选树，非根）。根Release未变。B正在只读核总监新Blob数值状态/结果显示消费者，根尚未接Blob新判断批；App数据目录门禁仍未实施退出，不能把日志整合说成启动问题已解决。A冻结其它工具扩展准备交接，C共享唯一草稿/动态输入与公共ROI批仍在途。
## 2026-11-04 已核收框架消息；先两工具原型统一基线

已读原版架构新增tool-layer-new-development-20261104及方案管理静态报告（7633D791…6039E6），总监交接81837f48a及产品ce64已接收，尚未统一到根f03。先现有图像源＋Blob打通新Session：正式Schema/Storage/空态、真实窗口、唯一草稿与历史保存、执行和私有调试快照、同次结果与图像区域reader释放。其它工具在途保留停止扩展；原全平台范围保留，Group/新循环暂停。禁止整仓恢复旧SDK/Workflow/主窗；两Blob候选未提交测试及设计修改原地保护。新主窗空态GetNodeSchema、运行publication.Schema、引用RootPort.Storage已核源码，新Int32状态/Float32总面积消费者仍待整批验证。

详细"框架消息核收与原型统一基线实施批-20261104.html"和原主计划/剩余矩阵同步本阶段。数据目录旧Locate/选择窗/Remember门禁须整体退出；B日志三个提交已固定，App路径接缝由唯一负责人集中调整，原厂资源/日志/恢复路径未证不猜。根人工查看Release继续冻结。独立几何探针修正reader.Values后构建0错0warn，实际Session链未运行不计通过；C公共ROI/宿主自测仍在途，不把子项结果签成完整批完成。
## 2026-11-04 当前人工查看Release保持不变

用户询问进度并确认打开路径。已告知可打开本树Release/SunEyeVision_v1.0.0/SunEyeVision/SunEyeVision.UI.exe；当前产品f03e6347f（几何常量整链源码），正式全量Release0错6154warn，载荷1A289D1261066C1E21C3AC6AE40BB3766C986FAD26FC626A8C211388C0B390E1，247条目只读核对0缺失/0字节差异。已明确承诺用户测试期间冻结此Release；不得再次构建/还原/签封覆盖本树产物，替换前协调关闭。源码分析、文档、并行独立树实施继续。几何七类/嵌套/严格反例的修复前3失败与修复后Persistence48通过已保留，但真实Session/历史/执行专项仍待，不把93上批UI232成绩转签f03。93/D5完整上批证据保留，f03只是当前可查看的新构建，不宣称全平台目标已完成。
## 2026-11-04 V5复杂值与变量原件集中集成完成；全平台继续

根产品93b1ff896，已合C完整95d/30cc/bd49/25072/cbf（原ded/463/873/6d8/7c74）与B完整63e354bfa（原48c，Shutdown保最终词汇捕获/实际变量场景）；146/188/93集中修复退出旧Hal装配后实际主窗依赖加载。最终61工程locked restore/全量Release0错3418warn，载荷D5A32CDD3C28CA68F9292092B3905CA1466BD37EF5E03E90726D155AF48BA054，49关键依赖实际字节相同。变量25/Persistence45/SDK280/完整UI232/公共变量6/Authority25均通过0skip；真实Session非空V5/档案2/保存重开/伪光栅零回调拒绝/TCP/无WPF生产RunChain13/变量Main原件命令和绑定单receipt/结果解绑重绑/隐藏两参数窗/完整App启动与全部reader-Session-目录-Dispatcher-OLE关闭均exit0。complex-variable-approved-*20261104日志、TRX和hash JSON为最终证据；先前失败保留，93本批以后无根活跃验证句柄。

关键依赖修复：仅批准清单PE+SHA；递归实际组件引用，已签封owner.deps经CLR resolver选RID胜出，不猜路径；已加载副本亦验实际bytes，组件入口严格来源保持。RunChain去显式HAL/Kernel bootstrap后仍过；A与B日志线已精确接同Authority文件，不重复合其版本。

原平台主HTML/完整剩余矩阵/全局变量方案及逆向计划/复杂值设计已集中统一，新增统一验证HTML与最终真实双主题PNG。原完整范围不缩：目标批量字段绑定/初始化配置执行/流程局部/档案UI/复杂新运行绑定等未实现保护；六测量/公共绘制、日志、其它工具、SDK退出和最终物理树继续，Group/新循环暂停；人工/VS/硬件/原厂动态/主仓未验。本批自测完成不等人工。

并行A平台measure-integration直接分支/引用/历史/保存中立探针自测通过，但绘制/原件整数下拉UI仍在途，尚未根集成；几何常量canonical未支持为真实共享缺口，与持久storedROI不同，暂保护不伪通过。C独立platform-measure-roi-implementation（63前置），独占公共ROI/字段+RuntimeNodeConfigurationControl，同草稿跨schema候选/实际帧/回调退休已定位，四原件与手势仍在途；隐藏未激活desktop直接CaptureMouse=false，不能冒称物理鼠标通过。B独立platform-neutral-logging（146+精确93前置），已批准中立完整日志设计，正在真实启动/关闭验证，根未合。逆向负责人已集中请求SectorCaliper与CircleAnnulus字段转换/内半径/单位及卡尺绑定证据，不顺手运行原SDK/硬件。主仓总监398a/ce2原13排序/C-R/F6/rad已固定，尚未接本方新Session，后续按真实消费者差异集中核收，不整文件回退旧SDK。
## 2026-11-04 正式开发构建工程图完成；复杂值集成核收中

根源码bd15ef061（a931统一入口/94dc重复签封已纠正），唯一SunEyeVision.slnx实核61工程/0缺路径；四脚本复用既有UI AfterBuild签封，退出旧.sln/App/Legacy视图与旧Workflow构建，MSBuild Rebuild不手删。实际build-full.bat Release0错6150warn/exit0，自动载荷66FCDC574EEE1B8A0538C301DB932F432BE930C06E6B66083349A29C1DB04C4A；同版RunChain13不加载WPF/UI/SDK、隐藏两工具窗口/根删除Undo身份退出0。canonical-build-entry-final-full / production-run / hidden-window-20261104.log。原主方案/矩阵/详细设计同步，VS重新打开与Rebuild所有变体未测，不冒签。

六测量完整HTML转义报告与原JSON快照已入根，资源SHA679BECD8C0E42623BB016D0FB06989B066DD886F2427BB9EDF84B3E545006FAA，报告4AE29D84E5B02B8E94BBAFA2943BEE3E79577F210DE645B6EB1730D6280048F9。已通知A角度包装/九值标定/父级触发，仍有原生入口不签静态穷尽。C候选6d8/文档58e独立全量及存储24/Persistence45/SDK280与真实Session/TCP/RunChain/隐藏App通过；根审发现codec接受任意IReadOnlyStoredRaster与受控实现设计矛盾，C补充7c74限定受控类型、25定向通过，实际保存拒绝链仍在验，未合入。B变量视觉原树唯一写；A六工具正式Authority/UI尚在途，显示真实帧消费由根核，不伪帧/塞ROI。全平台范围不缩，Group/新增循环暂停，人工/VS/主仓分列。
## 2026-11-04 根配置草稿所属查询捕获代次整链修复通过

根产品dafcf3c98（前置f7增加draft验证/真实回归；首次PowerShell保留变量使host替换未执行，before测试真实失败已保留）。host.OwnsRoot实际委托draft捕获scope→现Session.ValidateScope；删除→Undo同实体旧draft仍false/写入拒绝，新draft true且正常可编辑。全61工程Release0错6150warn，载荷1F304C6C643EEA28B59FC2EFD5D07E2337D492375C56850E3B3530B701540906：Editing39/39、根UI23/23、真实Main根操作/复制HALCON/保存重开/双主题/关闭排空退出0；root-draft-generation-*20261104和TRX。根无活跃构建测试句柄。原主HTML与矩阵当前作用域待办改为真实修复回执；联合5bf/1EBE证据保原版范围。

C已从192d48807新独立实施树D:/MyWork/line-aiproject/platform-complex-persistence-20261104启动完整复杂值/持久化/Domain/Application/实际UI非视觉和通信消费者，根不并写其文件；C不改本批两个Editing文件。当前其UI定位联编0错，不计整批完成/不可提前封包交付，旧测试须迁至新规范并真实资源验证。A测量整组设计384c58正核几何/绘制模式与当前frame能力；B变量UI只读设计bad313待根核收。18工具/全局变量/最终目标树/SDK完整范围保持，Group/新循环暂停，人工/VS/主仓分列。
## 2026-11-04 Blob完整新会话与中立画布统一集成通过

根产品5bf65949e（前置3a6画布中立命名、7bf根集合UI、3c可信目录、79域修复、b927采集连续）。61工程locked restore通过，Release0错6150warn；同版载荷1EBEECBE2FF6EA5B48B24DD5E1B7C3515AA5CA41199C3C1762F2E56A36539FFA：冷FixedSoft新testhost1、Blob36、UI227、Canvas27、Shell5全过且0skip；真实主窗根操作/复制HALCON/保存重开/双主题/关闭/OLE及连续暂停恢复/取消与同意Stop-await关闭均exit0，生产工厂RunChain13无WPF/UI/SDK和CoreContinuous15组过。blob-canvas-unified-*20261104+TRX为根证据。源图像/Blob字段与共享控件整批已合，不再标仅独立候选。根无活跃构建/测试句柄。

独立Blob最终243复合常量显示→原件Delete→Unset→父状态清理，UI201/201，失败用例400转正；已与完整36算法/资源专项集中入根同版验证。原件冷Result-first无主窗入口列防御未验。Host.OwnsRoot(draft)单独scope代次准确性仍待共享合同补齐，UI已退休窗口不代签该API。原主HTML和完整矩阵当前摘要统一替换，历史折叠保留。

下一并行批：A从5bf新platform-measure-audit-20261104只读设计六测量工具整组；C platform-sdk-complex-values-20261104细化唯一现合同上的V5/档案2/中立持久ROI和8/16位光栅设计，禁止重造纯值框架或弱化运行frame，未改产品；B变量UI整体只读设计bad313完成待核。其余18工具/全局变量/SDK活跃消费者/最终树完整范围不缩，Group/新循环暂停。未启动用户可见程序，未合主仓、未推送；人工/VS/主仓分列。
## 2026-11-04 可信目录与根集合UI完整集中集成通过

根产品7bf6812c3（3c32可信目录+caba中立名，8ee顶栏真实连续状态，c585根集合UI）；61工程全量0错6127warn。正式载荷BA3699FB31EE268C55BB041FACA43DEF2FFD6B384BE1121995A4F42F1DAD01DC：完整UI225/225、真实工具箱/顶栏1/1、Authority/目录/隐藏两工具参数窗25/25；真实Main根菜单/删除Undo旧窗退休/复制HALCON/保存重开/双主题/关闭排空、连续主窗暂停恢复/取消和同意关闭Stop-await/OLE、真实生产工厂RunChain13含无WPF/UI/SDK加载均退出0。准备组件独立载荷0951E30...真实重入/owner卸载过期拒绝退出0。catalog-root-ui-*20261104和TRX为根证据。首次探针路径、旧连续占位断言失败记录保留，不退回功能。根无活跃句柄。

Blob独立集成树c5da（d390正确Record资源读者、408双图+父状态、b5域修复），全量0错6145warn，完整专项句柄75098正在执行；之前D4D9载荷10资源/RunChain10/隐藏两窗过，不签全部。A继续真实pose常量关闭清除专项；B从7bf新独立树核完整画布中立命名；C复杂值设计46b8已给V5/档案V2与权威字段，待根精确审定后整批实施，未改产品。Host.OwnsRoot(draft)捕获代次缺口保留，现UI已同步退休窗口，不能代签API准确性。原主方案和完整矩阵当前摘要统一替换，原阶段证据折叠保留；18工具/SDK活跃消费者/全局变量/最终树完整范围不缩，Group暂停，人工/VS/主仓分列。
## 2026-11-04 域修复后的正式生产工厂无桌面整链通过

根1c前置79域修复全59工程Release0错6124warn已完成。RunChainProbe真实ImageSourceHostInputFactory的本地/模拟相机、正式/连续/私有调试、变量、失败、取消删除、Undo、V4及释放13组通过，并在Run返回且内部using释放后检查实际程序集：未加载WPF/UI/旧SDK。载荷5EB9C02DD823B77DFDA150EB51DBBF7641EE51CD95D82B6D617B53F19E957623；explicit-domain-integrated-{full-build,seal}与explicit-domain-production-{probe-build,runchain}-20261104.log。无根活跃句柄。全量Blob新专项A待最终固定后集成；C可信目录补中立命名，B根集合UI按C增量接缝核收，禁止整文件回退b927采集/连续。原主HTML和矩阵已同步，本次不签全平台/硬件/VS/人工/主仓。
## 2026-11-04 根集合核心与采集/连续主窗集中集成通过；域适配修复待复验

当前产品79f4ae856，前置b927（C完整82→a142与B cd60整批）、根集合676/669。根集合53工程最终Release0错6110warn，同版9372748341F19903AA766BC38B7B87770EC803EF1D5DDE7FD38C8D2D32B8BB6F：Editing39/Graph39、真实复制运行/删除Undo/V4重开通过，日志root-collection-integrated-final-*20261104。首次RootCollectionProbe私有工具副本失败保留，669将四工具只作构建引用，未绕门禁。

b927完整59工程Release0错6124warn；载荷AD5ABC601EB5C949C8EEB74D55332B5189E0A9A579B9B60041F4A8DE8D52867C：真实隐藏Main工具栏/暂停恢复/取消关闭/同意Stop-await/Dispatcher-OLE释放通过、CameraHost实帧参数/模拟生命周期probe通过、UI13/13、RunChain12、Core连续15通过。image-continuous-integrated-*20261104+TRX。locked restore因新项目图变更，重新求解后既有包版本/内容hash变化0（package-audit JSON），只锁图更新。工业未知域硬件前拒绝，未测试真实相机，不签硬件/VS/人工/主仓。

关键新缺陷：A全新物理线程证明HalconResourceBridge.CopyImage先CopyRegion导致GenRegionRuns按上一幅128格式把256全域裁成128；这解释FixedSoft/Relative按worker顺序不同，LUT不改。79f4（Blob树b5fc0d9ed）统一区域创建/仿射的tsp_clip_region保存-false-恢复，聚合恢复错误并释放未交付region。源码已合，尚未根构建/自测；修复前AD5不能签修复后79。A从be3建Blob新回归树，已同版导入b5，补线程域/六模式/8选择/资源/三页真实窗口，产品唯一由根修改。

根仍另写D:/MyWork/line-aiproject/platform-blob-integration-20261104（当前b5；此前be3完整构建/10合同/RunChain10/Core15/隐藏两窗口通过，未合根）；新fef父状态与7cdf四成员双图声明待集中核收，不追未固定版本。B从b927另树platform-root-collection-ui-20261104接根集合UI完整四操作/统一事务/回执/Tab；C独立可信目录e7/d643候选待根核收，并补命名与退役失败测试。根不并改其文件。全平台原HTML/完整矩阵统一本阶段效果、真实失败和剩余；完整18工具/SDK退出/最终目录树不缩，Group/新循环暂停。当前根没有活跃构建/测试句柄，不含子线自有句柄。





### 2026-11-07 当前对齐批次

- 当前审计基线：分支 `main`，HEAD `71da36329d405e29dab12d1b221269d2e5707ac4`；工作区保留 CodeBuddy 未提交改动，不能把工作区状态冒充正式提交。
- 图像源→BlobAnalysis 作为后续标准链：四个 Runtime/Wpf 工程已分别 Release 构建；Runtime 未直接引用旧 `Plugin.SDK`，Wpf 仅依赖自身 Runtime 与 `Plugin.Wpf`。
- 本批已完成静态源码映射和构建验证；当前源码已重新封存 `release-payload.json`，`NeutralReleaseProbe` 已通过无 UI 装载、ImageLoad→BlobAnalysis、reader、保存重开和取消排空。标准命令已固化为 `scripts/verification/Run-NeutralReleaseProbe.ps1`。下一步进入统一 VM 窗口宿主的首开、Tab/节点切换和关闭释放接入。
- 旧 `Plugin.SDK` 删除继续按消费者迁移门推进：先迁移图像源→Blob 完整窗口/执行链，再分批删除已无消费者目录。
- 外部 SDK 边界已落地到 `PluginDevKit`：`sdk/net9.0` 只发布 Contracts、Runtime、Wpf、Foundation，RuntimePlugin、WpfTool 和 SamplePlugin 已独立构建通过；并在 `_validation/ExternalSdkAcceptance` 脱离主解决方案完成还原和构建。该开发包不再引用旧 `Plugin.SDK`。


## 2026-11-07 工具窗口分层探针收敛（当前批次）

已接手 CodeBuddy 的逐点探针并完成一轮分层定位。`RuntimeEditorProductionProbe` 现输出字段行、页面布局、显隐统计和 Blob 专用组合阶段。当前证据：Blob 基本参数 ROI 组合约 1.16–1.32s，运行参数专用组合约 1.10–1.18s，结果显示专用组合约 1.27–1.65s；通用字段行约0.59–1.16s，显隐约36–93ms，重复切页约20–50ms。根因收敛到工具专用组合首次实例化大量 `DeclaredFieldEditor`/原生呈现控件，不是Tab控件或显隐遍历主导。已回填 `docs/01-方案设计/2026/11/07/工具调试窗口性能取证与架构评审总结-20261107-131704.md`。新增诊断字段位于 `DeclaredFieldsView`、`BlobUiComposition` 和 `RuntimeEditorProductionProbe`，UI Release构建0错误（保留既有警告）。下一步按"数据描述 + 模板槽 + 复杂控件延迟/复用"设计 Blob 专用组合第一批，不直接删除 `DeclaredFieldsView` 或旧 Plugin.SDK。

## 2026-11-07 Blob 延迟组合第一批已落地

Blob 专用 ROI、运行参数、结果显示组合已从当前页同步路径移到 `DispatcherPriority.SystemIdle`。通用字段先显示，组合未完成时提交/确认/调试执行受门禁，异常显式留痕，关闭/重绑定清理待处理页面。探针显示首屏可见约0.29s，第2/3页可见约1.18s/2.03s，重复切页19–33ms，完整提交/释放回归通过。剩余瓶颈为通用 `DeclaredFieldEditor` 行创建，下一批继续做字段编辑器构造与模板复用优化，不删除 `DeclaredFieldsView`。

## 2026-11-07 通用字段级探针与资源作用域优化

新增 `DeclaredFieldsView.LastFieldBuildMs`，确认 Blob 页面单字段编辑器约25–103ms，页面总耗时由字段累加形成。页面构建增加 `EditorResources.BeginSharedResourceScope()`，运行参数通用字段阶段由约0.78s降至约0.61s，提交/释放回归通过。下一批按字段类型拆解 `DeclaredFieldEditor.Render`，优先数值、范围和结果显示字段。

## 2026-11-07 加速执行口径

按最快路径收敛为一条标准链优先：先完成 BlobAnalysis 的普通字段模板/数值范围/结果显示性能批次，固定窗口、Tab、提交、回调和释放合同，再以该合同批量迁移普通工具，最后批量迁移旧 Plugin.SDK 消费者并封存外部 SDK 验收。未接入的延迟字段实验已清理，不作为现行实现。

## 2026-11-07 性能线时间盒决定

本窗口问题不再阻塞全平台重构。已确认生成层设计差异和主要成本，保留已验证的首屏先显、复杂组合空闲组装、提交/释放门禁和分层探针。未验证收益的高级字段延迟实验已撤回。当前批次以 Blob 标准链行为和生命周期通过为出口，字段模板化作为独立后续批次，随后立即转入普通工具和旧 Plugin.SDK 消费者迁移。

公共控件闭包门槛已回填 docs/collaboration/evidence/PluginSDK消费者迁移清单-20261107.html。测量工具迁移必须覆盖调试窗口基类、Measure/ROI 槽、ParamBinding/ConfigSetting 通用模板和 ResultPresentation 槽四组闭包，分别完成打开、Tab、提交、回绑定、回调退订和释放验收后，才可清零对应旧 SDK 消费者。

公共闭包实施进展：已将无业务依赖的 `LabeledControl` 迁入 `src/Plugin.Wpf/Controls`，并接入 `Themes/Generic.xaml`。Plugin.Wpf Release 构建通过 0 错误。`ConfigSetting`、`ParamBinding`、Measure/ROI 和 ResultPresentation 仍待按完整依赖闭包迁移。

归类纠正：`LabeledControl` 来源是旧 `Plugin.SDK` 的本方自研代码，不是 VM 逆向原件，也不作为 VM 控件证据。它只是公共标签布局容器的迁移基础。VM 原件控件仍须依据程序集、模板和资源证据逐项迁移。

ImageSource/Blob 状态纠偏：两个工具的正式项目已经没有 `Plugin.SDK` 引用，普通参数和 XAML 外壳使用新的 `Plugin.Wpf`。但 Blob 当前仍使用 `BlobUiComposition`、`BlobRunUi`、`BlobDisplayUi`、`BlobRoiUi` 以及 `Native*UiDraftControls`、`NativeUiDraftRange` 等本方视觉组合适配器。它们只复用部分逆向迁入的底层控件，不是 VM 原件控件本身；其中纯生命周期/状态适配可保留，视觉组合必须迁到 VM 模板和原件控件闭包后才能算最终完成。该遗留正是当前性能和外观差异的主要重构对象。

Blob 相关模板证据已定位：`docs/07-工具逆向/decompiled/ModuleControls/IMVSBlobFindLabelsModuControl/IMVSBlobFindLabelsModuControl/ThresholdAreaPanel.xaml` 使用 `ItemsControl`、数据模板 `ThresholdAreaItem`、`Integer_Sub` 和 `IntegerBettween_Sub`。该文件属于 `IMVSBlobFindLabelsModu`，与当前 `BlobAnalysis` 的工具身份尚未完成逐项映射，因此目前只能作为相关 VM 模板候选证据，不能直接据此替换 `NativeThresholdUiDraftControls`。下一步先完成工具身份、NodeData 和模板键映射，再实施替换。

## 公开未完成项（必须按此状态汇报）

以下事项均未完成，不能用"已接入新合同""探针通过"替代：

1. **Blob 不是 VM 控件全量迁移**。`BlobUiComposition`、`BlobRunUi`、`BlobDisplayUi`、`BlobRoiUi` 和多项 `Native*UiDraftControls` 仍是本方视觉组合适配器。
2. **VM Blob UI 映射尚未闭合**。当前工具身份已确认是 `IMVSBlobFindModu`，但其完整程序集、NodeData、模板键、复合控件和释放链仍未逐项映射完成。
3. **旧 SDK 消费者未迁移**。20 个正式工具项目仍有旧项目引用或命名空间引用。旧 SDK 源码已删除，当前存在破损引用和 `MSB9008`，不能记作成功退场。
4. **公共控件闭包未完成**。目前只迁入少量基础控件，例如 `LabeledControl`。`ConfigSetting`、`ParamBinding`、Measure/ROI、ResultPresentation 和统一窗口宿主仍未完成。
5. **VM 等效性能未证明**。当前探针只证明本方生命周期和回归链未被阶段性修改破坏，没有原厂 VM 同场景耗时对照，也不能宣称达到 VM 流畅度。
6. **提交基线未固定**。当前工作区仍混有大量既有 CodeBuddy 未提交改动，本批修改未形成独立可回退提交。

后续每次汇报必须分别列出"VM 已确认""本方已实施""本方过渡实现""未确认/未完成"，不再把阶段性代码或本方探针结果描述为全量重构完成。

## 当前阶段范围收口（用户最新决定）

本阶段只收口 `ImageSource` 和 `BlobAnalysis`，20 个旧 Plugin.SDK 工具消费者暂不处理，不再占用本阶段的实现和验收路径。阶段目标是完成两个工具的 VM 原件映射、参数树/模板宿主、Tab 创建与复用、回调退订、资源释放和外部 SDK 基线。

Blob 原件身份已经确认是 VM `IMVSBlobFindModu`。证据为 `docs/07-工具逆向/decompiled/Managed/BlobFind/IMVSBlobFindModuCs/BlobFindParam.cs`，其 `ThresholdTypeEnum`、`PolarityEnum`、软阈值字段、排序特征和连通性与 `tools/SunEyeVision.BlobAnalysis/Runtime/Resources/BlobParameters.xml` 对应。`IMVSBlobFindLabelsModu` 的控件模板只作相关参考，不作为当前 Blob 的直接 UI 映射。

本阶段不再扩展旧工具迁移清单。只有 ImageSource/Blob 完成最终 VM 控件闭包和完整生产链验收后，才恢复旧工具消费者批次。

Blob 全量性纠偏：VM `BlobFindParam.cs` 当前可见的公开参数包含阈值、极性、轮廓/图像输出、孔洞、面积、角度、矩形宽高、周长、短长轴、圆度、矩形度、质心偏移、轴比、排序、连通性、内接矩形、外部像素以及多组结果限制字段。当前 `BlobSettings.cs`/`BlobParameters.xml` 只覆盖其中一部分，并保留了本方简化的输出和判定模型。因此当前 Blob Runtime 不是 VM `BlobFindParam` 的全量重构。下一批必须先完成 Runtime 参数/NodeData 全量映射，再把已有逆向控件和模板接入 UI，不能重做控件库或只替换命名空间。

已有控件成果纠偏：`f62915240` 已完成公共控件中立命名和资源迁移，`5bf65949e` 已集中接入 Blob 参数、双图结果和原件控件会话链，涉及 72 个文件、3106 行变更，并有 Blob Session 回归测试。当前缺口是 IMVSBlobFindModu 的全量数据/模板接线和过渡组合器收口，不是从零建立 Blob 控件库。

## 批处理实施模式（用户最新决定）

ImageSource/Blob 本阶段改为先完成代码级完整实现，再统一构建、生产链回归和 VM 对照测试。中间控件、单页、单回调和局部探针不再单独汇报，不以阶段性读数宣称完成。实施输入统一来自现有 REA 本地源码、VM 程序集/模板/资源证据、当前 `Plugin.Wpf` 逆向迁移成果和 `IMVSBlobFindModu` 参数映射。实现闭合前不再扩展 20 个旧工具消费者。

本阶段逆向输入范围扩展：除 `D:\MyWork\REA逆向测试` 外，必须直接利用 `docs/07-工具逆向/decompiled` 的 VM 托管实现、编译 XAML/BAML、模板资源、程序集清单和控件代码。当前自动盘点显示 VM `IMVSBlobFindModuCs/BlobFindParam.cs` 有 112 个公开字段，V2 `BlobSettings.cs` 只有 35 个属性、`BlobParameters.xml` 只有 28 个参数项。该差异是代码级全量重构缺口，不能只靠现有本地方案或继续加探针解决。

算法证据纳入本批：ImageSource 与 Blob 的 VM 托管算法、参数类、结果类和资源调用链已有逆向材料，本阶段不重新猜测算法语义，不重复做局部探针。实现以已有 VM 代码证据为迁移基线，统一完成 Runtime 参数/执行、WPF 模板/复杂槽、窗口生命周期和释放，之后一次性执行构建与生产回归。

Blob 全量字段映射已生成：`docs/collaboration/evidence/Blob-IMVSBlobFindModu-字段映射-20261107.json`。当前统计为 VM 112 个公开属性、V2 `BlobSettings` 35 个属性、参数树 28 项，只有 3 项同时接入字段和参数树，93 项尚未接入。该 JSON 是本阶段 Runtime/NodeData/UI 批量实现的输入，不再逐字段凭感觉补丁。

## 2026-11-08 代码级批处理第一刀（ImageSource/Blob范围）

Blob Runtime 已新增 `BlobVmFindParameters`，按 `docs/07-工具逆向/decompiled/Managed/BlobFind/IMVSBlobFindModuCs/BlobFindParam.cs` 建立 VM 参数闭包，覆盖阈值、极性、轮廓、面积/几何筛选、排序、连通性、结果限制等公开参数。`BlobSettings.Freeze()` 会把现行宿主字段投影到该闭包，`BlobSession` 从冻结快照读取 VM 参数并执行新增几何筛选和结果限制，避免执行侧读入编辑中间态。当前闭包已进入代码，尚未宣称所有 VM 结果字段、内接矩形、灰度统计和原生动态接口等语义全部等价。

Blob 参数页组装已补上后台逐页预热链。`DeclaredFieldsView` 暴露页身份和一次性页实现入口，`BlobUiComposition` 在当前页完成后按 Dispatcher Background 逐页建立并缓存，Tab 切换不再首次进入时同步拼装整页。该链仍需在统一 Release 产物上与 VM 同场景回归，当前构建受工作区既有 build_temp 并发/锁定影响，不能把本批构建记作通过。

本批生产参数窗回归已保存到 `docs/collaboration/evidence/ImageSource-Blob-VM批处理生产参数窗回归-20261108.txt`。现有正式探针结果为 ImageLoad 绑定约 340ms、首次呈现约 1179ms，BlobAnalysis 绑定约 420ms、首次呈现约 375ms，Blob 第 2/3 页切换约 162/300ms，重复切换约 15/20ms；两个工具的实际 Session、节点、参数控件、提交/回执和关闭释放均通过。该读数是本方生产链回归，不是 VM 同机等效证明。日志仍提示 RuntimeEditorProductionProbe 的历史旧 Plugin.SDK 项目引用缺失，本阶段未处理 20 个旧工具消费者。

VM 参数闭包的独立冒烟结果保存于 `docs/collaboration/evidence/Blob-VM参数映射冒烟-20261108.txt`，104 个 VM 参数属性的类型闭包和代表性阈值/面积映射通过。

2026-11-08 后续批次已把 VM 运行参数接入 `BlobParameters.xml` 和 `BlobParameterDefinition` 的双模型绑定。参数树从 28 个 Parameter 节点扩展到 105 个，Runtime 参数展示字段为 139 个，104 个 VM 运行参数已经进入参数树或通过现行宿主字段映射。`BlobSettings` 仍保留宿主资源接缝，InputImage、ModuRoiManager 以及枚举类型不伪装成普通字段。新的生产回归日志为 `docs/collaboration/evidence/ImageSource-Blob-VM完整参数树生产回归-20261108.txt`，两个工具提交、回执、Tab、释放链通过；Blob 首次绑定约 720ms，后台页构建后第 2/3 页切换约 228/276ms，重复切换约 19/25ms。

当前完整参数树已切断 Blob 的重复命令式运行参数组装。检测到完整 VM 元数据时 `BlobRunUi` 只保留正式字段状态适配，不再创建隐藏的 `ui-only-run.*` 控件。生产回归保存在 `docs/collaboration/evidence/ImageSource-Blob-VM正式参数树无重复组装回归-20261108.txt`，最新读数为 Blob 绑定约 808ms，后台页构建后第 2/3 页切换约 262/337ms，重复切换约 19/29ms，两个工具完整窗口链仍通过。

VM `BlobFindResult` 已新增中立投影 `BlobVmResultProjection`。面积、状态、数量、质心、外接框、角度、周长、长短轴、圆形度、矩形度和二值/Blob图像已形成代码映射，灰度统计、最大内接矩形、Score、ROIAnnulus、ContourInfo、屏蔽区多边形和 OutputMask 保持明确未接入。投影冒烟证据在 `docs/collaboration/evidence/Blob-VM结果投影冒烟-20261108.txt`。

旧 SDK 消费者已补充源级映射 `docs/collaboration/evidence/PluginSDK消费者源级映射-20261108.json`。扫描结果区分 20 个仍有正式 `ProjectReference` 的工具项目和 2 个只有历史命名空间字符串的宿主项目，记录每个项目的源码/XAML 闭包和新合同目标。20 个直接消费者仍冻结，未开始删除旧 SDK。

旧 SDK 退役门禁新增工作树实时扫描。Windows PowerShell 5.1 的 `-ReportOnly` 已核对映射登记 20、实际项目引用 20、SDK 目录条目 0，正常模式继续按 20 个项目阻断删除。映射文件与源码项目不一致时现在会先阻断，不能依赖过期清单继续推进。


## 2026-11-08 代码级闭环继续推进

本批按 VM BlobFindParam/BlobFindResult/IMVSBlobFindModuTool 反编译源码和 REA 本地图像源/Blob 实现直接补齐 ImageSource 与 BlobAnalysis 代码。`BlobVmFindParameters`＋105 项 XML 参数树已成为单一冻结入口。BlobImage 改为从筛选后候选集合生成，Auto/RelativeSoftThreshold 按有效检测域统计，`OKWhenNumIsZero` 接入结果判定。`Directory.Build.props` 排除所有嵌套 `build_temp`，修复隔离构建产物被重新编译造成的重复程序集特性。PluginDevKit Runtime/WPF 模板加入发布 DLL 显式引用，指定 SdkPath 后可脱离主仓构建。

最新生产探针通过：ImageLoad 绑定 615ms、首显 1223ms；BlobAnalysis 绑定 843ms、首显 337ms；第2/3页首次切换 227/307ms，重复切换 19/28ms；两工具实际 Session、参数控件、捕获/回执、Tab、关闭释放通过。证据：`docs/collaboration/evidence/ImageSource-Blob-VM正式参数树无重复组装回归-20261108.txt`、`docs/collaboration/evidence/PluginDevKit模板引用回归-20261108.txt`。

边界仍保持：20 个旧工具消费者未迁移，旧 Plugin.SDK 未删除；VM 原厂同场景动态性能未获得；Blob 结果投影中 13 个原件成员无当前资源证据；xUnit 运行被旧 release-payload.json 与本次重建 Application SHA 不一致拒绝，需固定提交后重新封签再回归。当前工作区仍为 CodeBuddy 混合未提交基线，不得据此宣称正式集成完成。

UI Release 构建已完成，0 错误，构建封签已重建。随后 BlobAnalysis xUnit 工程编译完成，但 21 项仍在 ProductRuntimeTestHost 初始化阶段因 `SunEyeVision.Execution.dll` 与 release-payload.json SHA 不一致被拒绝，未进入算法断言；需要单独隔离测试输出或在同一固定提交后重新封签，不能把该结果记为算法失败。

UI Release 封签后再次运行 RuntimeEditorProductionProbe：ImageLoad 绑定 757ms、首显 1324ms；BlobAnalysis 绑定 784ms、首显 320ms；第2/3页首次切换 254/268ms，重复切换 19/28ms；两工具完整 Session、参数控件、回执、关闭释放 PASS。证据已追加到 `docs/collaboration/evidence/ImageSource-Blob-VM正式参数树无重复组装回归-20261108.txt`。

验证收口：BlobAnalysis xUnit 在正式 Release 重新封签后，以 `BuildProjectReferences=false` 编译测试、`--no-build` 执行，37/37 通过。PluginDevKit `build-sdk.ps1 -Configuration Release` 与 `validate-components.ps1` 均通过，SDK DLL 已从当前 Release 重建复制。证据：`docs/collaboration/evidence/Blob-VM参数映射冒烟-20261108.txt`、`docs/collaboration/evidence/PluginDevKit模板引用回归-20261108.txt`。

最终封签后生产探针再次通过：ImageLoad 绑定 801ms、首显 1596ms；BlobAnalysis 绑定 813ms、首显 341ms；第2/3页首次切换 212/265ms，重复切换 18/26ms。两工具完整链 PASS。

本批源码与证据已固定提交 `033fc093d`（中文提交标题）。该提交只包含 ImageSource/BlobAnalysis 重构、参数页生成层、PluginDevKit 模板/SDK、测试和本批证据；其他 CodeBuddy 未归类改动仍留在工作树，未混入提交。

最终固定基线：当前分支 `feature/param-window-datatree`，本批提交链为 `033fc093d`（源码/测试/证据）、`53c5084dc`（任务账本）、`cb3d63ffc`（VM字段与消费者映射）。完整 BlobAnalysis 回归 37/37 通过，最终生产探针和 PluginDevKit SDK/组件验证均通过。当前未提交内容仅为其他文档预览和 CodeBuddy 未归类改动，不属于本批源码基线。


PluginDevKit 外部工程隔离验收已通过：复制 SDK DLL/XML、模板及开发包自带 Directory.Build.props/targets 到 artifacts/validation/ExternalSdkAcceptance-20261108，Runtime/WPF 模板 Release 构建 0 错误，Runtime/Editor ToolComponent 身份校验 PASS。证据：docs/collaboration/evidence/PluginDevKit外部工程隔离验收-20261108.txt。仍未完成 Visual Studio 启动或附加正式产品宿主人工验收。


新增 scripts/verification/Test-PluginSdkRetirementGate.ps1，ReportOnly 列出 20 个直接消费者，正常模式按预期阻断旧 SDK 删除。ImageSource/BlobAnalysis 无旧 SDK 消费。证据：docs/collaboration/evidence/PluginSDK退役门禁-20261108.txt。

## 2026-11-08 CodeBuddy 方案对齐与首批收口

CodeBuddy 的"数据树 + 模板 + 页面复用"方向已作为候选重构方案采用，但其原始评估中的静态性能结论、VM ≤80/100ms 预算和"零构建"表述均不作为已确认事实。`docs/01-方案设计/2026/11/07/参数窗对齐VM数据树模板化优化方案-20261107-153655.html` 已补充评审结论，区分历史基线、实施回归和未确认 VM 动态机制。

本批以已有 VM BlobFind 参数/结果/工具逆向代码和 REA 本地图像源/Blob 实现为输入，已完成 ImageSource 与 BlobAnalysis 的代码级完整链。当前固定生产回归读数为 ImageLoad 绑定约 801ms、首显约 1596ms；BlobAnalysis 绑定约 813ms、首显约 341ms；第 2/3 页首次切换约 212/265ms，重复切换约 18/26ms。BlobAnalysis xUnit 37/37 通过，两个工具 Session、参数控件、捕获/回执、Tab、关闭释放均通过。该结果证明本方重复组装瓶颈已被页面缓存和 VM 参数树入口显著收敛，不证明已达到 VM 原厂同机性能。

当前执行计划固定为：

1. 继续以 ImageSource→BlobAnalysis 作为标准链，补齐 VM 同场景动态窗口证据和时间线对照，禁止把本方实现推定成 VM 机制。
2. 只在两工具范围内收口未映射的 VM 结果成员和资源接缝，保留已确认的图像资源、节点身份、执行、保存和释放宿主边界。
3. 20 个旧 Plugin.SDK 消费者保持冻结。`scripts/verification/Test-PluginSdkRetirementGate.ps1` 已建立删除门禁，只有消费者迁移并通过完整链路回归后才允许删除历史引用。
4. PluginDevKit 的发布 DLL、模板和干净目录构建已通过，外部 VS 启动/附加正式宿主仍列为未验收项。
5. 工作区中 `docs/08-工具预览/ui`、脚本和其它 CodeBuddy 未归类改动不属于本批固定基线，必须单独审查，不与已提交源码混合。

当前固定源码基线为分支 `feature/param-window-datatree`，提交链 `033fc093d`、`53c5084dc`、`cb3d63ffc`、`1229f21de`、`27752cd20`。交接或继续实施前以该提交链和本节为准。

## 2026-11-08 Blob 结果投影灰度成员收口

基于 VM `BlobFindResult` 结果声明和现有 HALCON Blob 区域，已把 `MinGrayValue`、`MaxGrayValue`、`GrayContrast` 接入 `BlobMeasurement`、`BlobVmResultProjection` 和生产执行链。投影只在每个保留 Blob 都有真实值时发布数组，否则继续保留 `Unavailable`，没有用默认值填充原件结果。证据为 `docs/collaboration/evidence/Blob-VM结果投影-灰度统计-20261108.txt`。

验证结果：BlobAnalysis xUnit 38/38 通过；UI Release 构建 0 错误并重新封签；RuntimeEditorProductionProbe 通过，ImageLoad 绑定 721ms、首显 1301ms，BlobAnalysis 绑定 830ms、首显 337ms，第 2/3 页首次切换 231/279ms，重复切换 17/26ms。当前 Blob 结果投影仍有 10 个 VM 成员待接入，具体为最大内接矩形、Score、ROI、ROIAnnulus、ContourInfo、BlindPolygon 三项、OutputMask 和 ModuStatus。该批不扩展未被原件证据闭合的语义。本轮代码、测试、证据和架构回填固定于提交 `e571842cd`。

## 2026-11-08 清理未使用自研标签控件

已确认 `src/Plugin.Wpf/Controls/LabeledControl.cs` 仅是自研标签容器，ImageSource、BlobAnalysis 和 `DeclaredFieldEditor` 没有引用它。实际参数编辑器使用 `Plugin.Wpf.Native.Composition.ParameterPresentation` 下的逆向控件。已删除该类型，主题资源中的对应样式同步移除。

验证：`dotnet build src/UI/SunEyeVision.UI.csproj -c Release --no-restore` 0 错误并重新封签；`RuntimeEditorProductionProbe` 通过，ImageLoad 绑定 797ms、首显 1216ms，BlobAnalysis 绑定 780ms、首显 315ms，第 2/3 页首次切换 204/254ms，重复切换 15/24ms。两个工具完整 Session、参数控件、捕获/回执、关闭释放 PASS。

## 2026-11-08 清理生产探针旧 SDK 锁文件

`tests/RuntimeEditorProductionProbe` 的项目引用已经是新合同，但旧 `packages.lock.json` 仍残留 `SunEyeVision.Plugin.SDK`。本批重新评估锁文件，改为 `SunEyeVision.Plugin.Editing.Wpf`，探针 Release 构建 0 错误，`MSB9008` 旧 SDK 项目缺失警告消失。20 个旧工具消费者仍按退役门禁冻结，本次只清理探针工程的过期锁文件。证据已追加到 `docs/collaboration/evidence/PluginSDK退役门禁-20261108.txt`。

## 2026-11-08 CodeBuddy 窗口入口冲突纠偏

审查未提交 CodeBuddy 改动时发现 `MainWindowRuntimeEditing` 被改成同步完成 `BindDraft` 后才 `Show` 窗口。该顺序会把约 780ms 的参数组装放到窗口首次可见之前，与 VM 流畅打开目标和现行"先显示窗口壳、再按生命周期装配"合同冲突。已恢复该入口到固定基线，保留探针代码作为定位材料，不把该候选实现纳入正式重构。

恢复后 UI Release 构建 0 错误并重新封签。未提交的 `RuntimeNodeConfigurationControl` 探针、`RuntimeEditorProductionProbe` 输出扩展、工具预览文档和脚本改动仍保持独立，未混入正式基线。

当前最新固定提交链追加为 `e571842cd`（灰度结果投影）、`5f13e011d`（移除未使用自研标签控件）、`1d78d7ea5`（清理生产探针旧 SDK 锁文件）、`682a782dc`（纠偏同步显示入口）和 `c6f5e7d2b`（固定窗口分段探针）。

## 2026-11-08 PluginDevKit 正式宿主启动检查

已用当前 Release 重新准备 `PluginDevKit/runtime`，确认 `release-payload.json` 与 `ToolGroups.xml` 存在。启动 `SunEyeVision.UI.exe` 后进程保持运行 8 秒，随后安全结束。该结果补齐了外部 SDK 的正式宿主进程启动检查。Visual Studio 启动或附加调试仍未验收，不能与本次进程启动混称完成。

## 2026-11-08 正式载荷插件发现与生命周期探针

将 `AdmissionLifecycleProbe` 入口程序集放入 `PluginDevKit/runtime` 正式载荷根目录运行后完整通过。验证了 BlobAnalysis 与 ImageLoad 的运行组件发现、Schema 唯一性、保存重开、运行、调试准入、跨代回调、结果 reader 保留、旧代拒绝和释放排空。直接从探针自身输出目录启动会因 Foundation 先加载自有副本触发 SHA mismatch，已确认是测试布局问题，正式 runtime 根目录运行通过。Visual Studio 启动或附加调试仍单独列为未验收。

## 2026-11-08 外部 SDK VS 附加准备

当前机器没有 `devenv.exe` 或 `vswhere.exe`，无法执行真实 Visual Studio 附加。已增强 `PluginDevKit/scripts/launch-debug.ps1`，支持 `-Detach` 和会话回执，分离启动测试通过，回执包含 PID、宿主路径、运行根目录和附加范围。README 已补充使用方式。该脚本为外部 VS 附加提供可复现入口，不能代替 VS 实际附加验收。

## 2026-11-08 VM Blob 原件结果桥接补证

REA 已确认 `IMVSBlobFindModuCs.dll` 只负责 `BlobFindResult` 容器初始化和 `Run → serverSDKManager → SyncSelfRun` 转发，真实结果值由 native `IMVSBlobFindModu.dll` 产生。当前 Windows 环境未配置 Ghidra/IDA，Hopper 不支持该主机，native 函数级追踪暂无法继续。10 个剩余结果成员继续保持 `Unavailable`，没有按名称近似实现。证据：`docs/collaboration/evidence/Blob-VM原件结果桥接证据-20261108.txt`。

## 2026-11-08 两工具代码级重构收口与窗口状态机校正（当前有效批次）

本批按现有 VM 逆向程序集、参数 XML、资源身份、控件模板和 REA 本地源码证据，直接收口 ImageSource 与 BlobAnalysis 的 Runtime/WPF 算法与生产链，不再以增加探针作为主要工作。20 个旧 Plugin.SDK 消费者继续冻结，旧 SDK 删除门禁不改变。

已验证：

- `tests/SunEyeVision.ImageSource.Runtime.Tests` 顺序运行 31/31 通过。此前 6 个失败是未设置 `S2_CASE_ROOT`，补齐验证根后通过。
- `tests/SunEyeVision.Tool.BlobAnalysis.Tests` 顺序运行 38/38 通过。此前 22 个失败是并行构建同时写正式 Release 目录造成的 `release-payload` SHA 竞争，不是源码失败。
- `tests/RunChainProbe` 使用最新正式 Release 载荷参数运行，ImageLoad→Blob、私有调试、连续轮次、取消、删除/撤销、保存重开、模拟相机和释放 13 项通过，并确认 Runtime 进程未加载 WPF、UI 或旧 SDK。
- `tests/RuntimeEditorProductionProbe` 通过两个实际节点的参数绑定、首帧、Tab 复用、捕获/回执、换节点和关闭释放。最新读数为 ImageLoad 绑定 273ms、首帧 1005ms，BlobAnalysis 绑定 855ms、首帧 351ms，第 2/3 页首次切换 298/318ms，重复页切换 0/15/26ms。
- 全量 `dotnet build SunEyeVision.slnx -c Release --no-restore` 通过，0 错误。构建必须串行执行，不能让多个测试项目同时写正式 Release 目录。

实现调整：

- 当前源码中的 `BlobUiComposition` 将当前页和后续页都提交到 `DispatcherPriority.SystemIdle`。窗口先显示壳，当前页在首个 SystemIdle 阶段完成，其他页面随后逐页一次性建立并缓存，重复切换复用已有页面树。生产探针等待真实组装就绪任务，不把窗口显示事件误当作参数页已就绪。
- 旧 UI 回归中仍有 6 个测试按"窗口显示后立即可调试"同步假设断言，现行窗口宿主实际有"组装中→就绪→可调试"状态。生产探针已覆盖该状态机，旧测试需要按新状态合同重写，不能为通过测试回退到窗口显示前同步构造。

仍未完成：

- VM 原厂 native 结果桥接只有托管 `SyncSelfRun` 入口证据，10 个结果成员不能猜测填充。
- VM 原厂同场景 UI 线程耗时、首次页装配和跨节点运行时释放顺序仍未动态确认。本方读数不能宣称 VM 等效。
- 20 个旧 Plugin.SDK 工具消费者未迁移，不能删除旧 SDK 或关闭迁移门禁。
- VS 外部工程附加正式宿主、真实硬件和人工验收仍未完成。

本批阶段提交前保持未提交的 CodeBuddy 工具预览 HTML、生成脚本和迁移清单变更隔离，不混入上述正式源码基线。


## 2026-11-08 REA Blob 原厂证据迁移补证

在 D:\MyWork\REA逆向测试\docs\joint-audit 发现并迁入此前被标为缺失的 8 份 Blob 原厂证据，索引与 SHA-256 见 docs/collaboration/evidence/Blob-原厂证据迁移清单-20261108.md。补证明确了 VM 参数窗口的 AlgorithmTabRoot 组装链、参数恢复与关闭入口、Blob 参数合同、4/8 连通参数入口、形状量化校验、BinaryImage/BlobImage 独立输出声明，以及 Result List 的 Angle/BlobAngle 映射。

补证没有证明填孔和阈值边界、4/8 连通的对角行为、形状最终比较公式、双图像像素与 Domain、长短轴半长/全长或动态原机差分。上述项继续保持未确认，不把 HALCON 结果冒充 VM 等价。下一步可依据已迁移的组装和参数证据继续代码落地，不再把"证据文件未迁入"作为阻塞理由。

## 2026-11-08 窗口就绪状态与引用清空语义收口

窗口宿主新增内部组装就绪任务。生产主窗仍先显示窗口，再后台绑定参数页，绑定失败会以失败任务和窗口状态报告，不回退到显示前同步构造。UI 测试等待真实就绪任务后再断言命令和参数视图。

Blob 引用输入修正 DeleteTextBox 的空文本清理路径。WPF 绑定在目标与源都为空时可能跳过 setter，现由逆向引用控件的 Delete 键直接调用同一 ReferenceFieldSession 清理路径，正式字段会提交 UnsetSetting，位置修正视图随之退订和隐藏。

验证结果：窗口、调试、Blob 三页、连续运行和释放相关 UI 回归 16/16 通过。ImageSource Runtime 31/31、BlobAnalysis Runtime 38/38、RuntimeEditorProductionProbe 和生产 ImageLoad→Blob 链继续通过。

## 2026-11-08 Blob 结果角度来源修正

依据迁移的 Result List 证据，BlobVmResultProjection 不再把外接矩形角度误投影为 BlobAngle。BlobSession 现在使用 HALCON OrientationRegion 取得主轴角度，OrientedBounds.AngleDegrees 保留外接矩形角度来源，BlobAngle 单独发布。长短轴的半长/全长语义仍保持未确认，不做额外倍乘或缩放假设。

## 2026-11-08 Blob 总面积单精度聚合语义落地

REA 的 `B08-总面积聚合排序与判断传输链-20261104.md` 已确认总面积按结果数组顺序逐项以 float32 累加。本批新增 `BlobNumericSemantics.Float32Sum`，统一执行判断、`BlobOutput.TotalArea` 和 `BlobVmResultProjection.TotalArea`，并加入顺序累加回归用例。Runtime Release 构建通过。首次 xUnit 运行因局部构建后的正式载荷未重新封签而被门禁阻断，随后按产品流程以当前 Release 重新封签并用 `--no-build` 重跑，新增回归 1/1 通过。该过程保留为载荷一致性要求，不绕过正式门禁。证据文件为 `docs/collaboration/evidence/Blob总面积单精度聚合回归-20261108.txt`。

## 2026-11-08 Blob Runtime 全量回归与外部 VS 状态复核

在正式 Release 重新封签后，BlobAnalysis Runtime 全量回归最终 `39/39` 通过，日志见 `docs/collaboration/evidence/BlobAnalysis全量回归-20261108.log`。这次回归覆盖参数合同、阈值模式准入、真实 HALCON Session、输出图像、结果 reader、边界和释放链；它仍不等同于 VM 原机动态差分。

当前机器实际存在 `C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\devenv.exe`。已启动 PluginDevKit 外部正式宿主并准备调试回执，也启动过 Visual Studio 进程，但 Computer Use 未能获得可操作的 Visual Studio 窗口，附加动作没有发生，随后已关闭本次测试进程并清理临时回执。因此"VS 启动或附加正式宿主"仍是未验收项，不能把进程启动检查记作 VS 附加通过。

PluginDevKit 清理了 5 个被工程排除但仍引用旧 `Plugin.SDK` 的死模板/死样例文件，并删除了无法被 `dotnet sln` 解析的旧二进制 `PluginDevKit.sln`。`prepare-devkit.ps1` 现在只提示 `RuntimePlugin.Template` 和 `WpfTool.Template`。清理后两个新模板分别 Release 构建 0 错误，`validate-components.ps1 -PackageRoot PluginDevKit` 通过，PluginDevKit 中已无旧 SDK 源码引用。

`validate-components.ps1` 已增加模板源码退役 SDK 扫描和 SDK 合同 DLL 存在性检查。当前模板身份验证与旧 SDK 回流检查均通过。

用户已确定其余 20 个旧工具从现行产品方案移除，后续按 VM 逆向重新实现。退役门禁现在只扫描 `SunEyeVision.slnx` 的活动项目，实测活动消费者 0、历史移出消费者 20、源码实时扫描 0、`src/Plugin.SDK` 目录条目 0，正常门禁已通过。旧工具目录和逆向材料保留为后续重建输入，不进入当前产品 Release。

旧工具移出后串行执行 `dotnet build SunEyeVision.slnx -c Release --no-restore -m:1 -p:UseSharedCompilation=false`，结果 0 错误、6037 警告，耗时 2 分 50.50 秒。证据见 `docs/collaboration/evidence/现行方案移除旧工具后Release构建-20261108.log`。并行构建曾触发进程终止，后续 Release 验收固定使用串行构建。

同一正式 Release 载荷下的 ImageSource Runtime 全量回归为 `31/31`，日志见 `docs/collaboration/evidence/ImageSource全量回归-20261108.log`。结合前述 BlobAnalysis `39/39`，当前两工具 Runtime 测试总计 `70/70` 通过。测试使用独立 `S2_CASE_ROOT`，没有把本机历史案例目录或人工验收状态混入结果。

PluginDevKit/runtime 中一份旧产品 Help 静态站点仍展示 `IVisionPlugin`、旧工作流 API 和旧插件示例，已从生成的外部调试运行目录清理；`build-runtime.ps1` 也将 `Help` 加入外部运行目录排除项，避免下次准备开发包时回流。当前外部开发说明以 `PluginDevKit/README.md`、两个新模板和发布 DLL 合同为准。


### 2026-11-09 串行最终 Release 基线（当前有效）
全量 dotnet build SunEyeVision.slnx -c Release --no-restore -v:q 在构建完成后串行复核，0 错误、6080 个既有警告；正式载荷 SHA-256 为 3BD9981DADEB79B0AD5DE5321D6389510183A460DACDC2ED48BF1607B35836B4。随后单独运行 RuntimeEditorProductionProbe：ImageLoad 参数绑定/首显 507/1173ms、重复 Tab 0ms；BlobAnalysis 参数绑定/首显 1435/453ms、首次切换第 2/3 页 385/428ms、重复切换 0/27/43ms，两个节点完整 Session→捕获/回执→关闭释放 PASS。原始日志为 docs/collaboration/evidence/RuntimeEditorProductionProbe-20261109-release-final.txt。这些是当前本方 Release 读数，VM 动态耗时、人工视觉和 VS 外部附加仍未确认。


最终封签校正：NeutralReleaseProbe 重新封存后正式载荷 SHA-256 为 DF15710C681E49B53A41ADC84452AB7B749E0881D7D86F1869A5CB6AF87E84D5；Plugin.SDK 退役门禁随后 PASS。

### 2026-11-09 启动链遗留诊断清理（当前有效增量）
正式启动链移除全局 Button 悬停调试注册。该注册仅用于早期主题排查，原本在每次启动安装全局路由事件并持续记录 MouseEnter/MouseLeave，不属于 VM 启动、方案管理或工具组装语义。现在启动链只保留方案管理器→插件准入→服务/方案管理→工作区加载→工具窗口的正式路径。

本次复核：`dotnet build SunEyeVision.slnx -c Release --no-restore -v:q` 0 错误、3354 个既有警告；`Run-NeutralReleaseProbe.ps1 -SkipBuild` PASS，正式载荷 SHA-256 为 `CB16CE1EFDC2057CB76A51FEB83D3CAD2C6B11B8FD5B62DD6DD33DAC3F53F2EB`；`Test-PluginSdkRetirementGate.ps1` PASS，现行消费者 0、历史旧引用 20。生产探针 PASS：ImageLoad 参数绑定/首显 `467/1401ms`，重复 Tab `0ms`；BlobAnalysis 参数绑定/首显 `1295/446ms`，首次切换第 2/3 页 `351/413ms`，重复切换 `0/25/41ms`，Session→正式参数控件→捕获/回执→关闭释放完整通过。原始日志为 `docs/collaboration/evidence/RuntimeEditorProductionProbe-20261109-blob-single-chain.txt`。

该清理只删除正式启动链的诊断负担，不改变 VM 对齐的窗口、参数树、Tab 复用和资源生命周期语义。当前仍未取得 VM 同版本动态 UI 线程计时，不能把本方读数写成 VM 动态等效。

### 2026-11-09 正式启动链与 Blob 运行能力单链最终封签（当前有效）
在移除全局 Button 悬停诊断和 BlobRunUi 无效 Changed 订阅后，重新执行专项/全量 Release 构建与串行验收：Blob WPF 0 错误；全量 Release 0 错误、3350 个既有警告；NeutralReleaseProbe PASS，正式载荷 SHA-256 为 `5A32D9F789A52EF775A0F3547F7E18738F95327C19C20A21E8AAE66CD65C0A7F`。Plugin.SDK 退役门禁仍 PASS，现行消费者 0、历史目录旧引用 20。

同一 Release 的生产探针 PASS：ImageLoad 参数绑定/首显 `454/1282ms`，重复 Tab `0ms`；BlobAnalysis 参数绑定/首显 `1194/437ms`，首次切换第 2/3 页 `349/445ms`，重复切换 `0/29/42ms`。两个节点均完成真实 Session→正式参数控件→捕获/回执→关闭释放。

当前代码语义：启动链不再注册产品无关的全局悬停诊断；Blob 运行参数不再维护独立 Changed 事件或第二套编辑器状态，正式 `DeclaredFieldsView` 的字段变化和会话租约是唯一回调/退役来源。VM 同版本动态 UI 线程计时仍未取得，本方读数只证明当前实现单链、无回退和重复 Tab 复用。

### 2026-11-09 Platform SDK 宿主适配器落地（当前有效增量）
依据 VM Platform SDK 的 `VmSolution.Load/Save/CloseSolution/Dispose`、流程运行和结果回调语义，已新增 `src/Platform.Sdk/PlatformRuntimeHost.cs`，由专用 owner 线程承载 `DocumentSessionManager`、方案快照、执行批次、结果订阅/退订和关闭释放。`PluginDevKit/scripts/build-platform-sdk.ps1` 现在同时构建合同与宿主适配器并复制其发布依赖。

外部模板验证已闭合：干净工程引用 `sdk/platform/net9.0`，加载 V5 验证方案、枚举 `flow-1`、执行空流程、连续运行一轮后停止并在进程退出时 Close/Dispose；输出 `Workflow flow-1: 0 node(s)`、`Run flow-1: success=True, nodes=0`、`Continuous flow-1: reason=Requested, rounds=1`。当前未完成项只剩 Group、真实设备连接控制、渲染控件公开合同和 Visual Studio 实际启动/附加验收，不再把 Platform SDK 记为 contract-only。证据见 `docs/collaboration/evidence/PlatformSdk合同边界回归-20261109.txt`。

本批统一验证：全量 `dotnet build SunEyeVision.slnx -c Release --no-restore -v:q` 为 0 错误、6064 个既有警告；`build-platform-sdk.ps1 -Configuration Release` 成功，`Run-NeutralReleaseProbe.ps1 -SkipBuild` PASS，正式载荷封签 `F19BD7A0646955BB8197BBB12EB3596FA221CA38F14D7F5CA7BE156A9641A316`；Plugin.SDK 退役门禁 PASS。模板本体 Release 构建 0 错误，外部运行输出设备数、流程枚举、单次运行和连续运行结果。

### 2026-11-09 当前 Release 启动到工作区实测回归（当前有效增量）

使用当前正式 Release 和隔离 V5 方案完成一次启动链回归，原始时间线见 `docs/collaboration/evidence/启动到工具窗口当前Release回归-20261109.txt` 和 `docs/collaboration/evidence/startup-trace-20261109.txt`。入口到主链返回 3950ms：主窗口壳首帧约 2266ms，发布准入 325ms（RuntimeAssemblies 59ms、RuntimeDefinitions 265ms、ToolDirectory 8ms），服务初始化约 456ms，方案管理器初始化 0.4ms，工作区注入 159.5ms。此前旧载荷日志中的 5 秒级 `ComponentLoading` 已不再复现；旧日志不再作为当前性能基线。

本次验证的是空流程启动链，不把工具窗口动态打开写成同一次启动通过。ImageSource/BlobAnalysis 的节点窗口、参数树/模板、Tab 复用、执行/结果和关闭释放仍以 `VM完整链路代码落地回归-20261109.txt`、`RuntimeEditorProductionProbe-20261109-atomic-final.txt` 为准。VM 动态 UI 线程计时、同节点实例复用、真实设备和 VS 实际附加仍是未确认项。
### 2026-11-09 VM 启动轻壳与延迟工作区回归（当前有效增量）

本批按 VM 的可确认启动顺序修正结构性差异：`MainWindow` 构造阶段不再实例化完整画布 Tab 树、结果图像/结果树和工具箱；新增 `DeferredWorkspaceHostControl`、`DeferredImageResultHostControl`、`DeferredToolboxHostControl`，仅保留布局槽位。发布准入、服务和方案会话完成后，`MainWindow.InitializeWorkspace` 一次性创建既有工作区控件，并继续使用原参数树、VM 模板、Tab 复用、退订和 Dispose 合同。

当前 Release 实测：主窗口开始显示 `502ms`，首帧 `1244ms`，插件准入完成 `1752ms`，方案管理器初始化 `2134ms`，工作区组装 `2519ms`，隔离空流程启动链返回 `3355ms`。相较前一版首帧约 `2266ms`、完整链约 `3950ms`，首帧提前约 `1.02s`，完整链缩短约 `0.60s`；耗时转移到加载遮罩之后，不再表现为用户先看到空白等待。证据见 `docs/collaboration/evidence/启动与工具窗口延迟宿主回归-20261109.txt` 和 `docs/collaboration/evidence/startup-trace-20261109-lazy-host.txt`。

同一 Release 的真实工具探针仍通过：ImageLoad 绑定/首显 `668/1146ms`；BlobAnalysis 绑定/首显 `1113/399ms`，ROI 组合 `1450ms`，第 2/3 页首次切换 `319/365ms`，重复切换 `0/25/41ms`；两个工具 Session、正式参数控件、捕获/回执和关闭释放通过。该结果证明延迟宿主没有破坏工具链，但不宣称 VM 同机动态等效。

### 2026-11-09 Platform SDK 结果资源快照边界收口（当前有效增量）

修正 `PlatformResultEvent.Values` 与 `PlatformNodeResult.Values` 的公开边界：内部 `IReadOnlyImage`、`IReadOnlyRegion`、reader 和资源句柄在 owner 线程转换为 SDK 自有的 `PlatformImageFrame`、`PlatformRegionFrame`、`PlatformRegionRun` 快照；字典、数组和嵌套集合递归复制，图像按帧身份去重到 `Images` 属性。外部方案关闭后只保留独立像素与区域数据，不再依赖宿主对象。

验证：全量 `dotnet build SunEyeVision.slnx -c Release --no-restore -m:1 -p:UseSharedCompilation=false` 为 0 错误；`build-platform-sdk.ps1 -Configuration Release` 为 0 错误；`Run-NeutralReleaseProbe.ps1 -SkipBuild` PASS，最终正式载荷 SHA-256 为 `F127B336F1E1CD8F4F441E7ACB019097C61212955BB00A7CE7FAD2D8C6C4B19D`；Plugin.SDK 退役门禁 PASS（现行消费者 0、历史旧引用 20）。

外部模板 `PluginDevKit/_validation/ExternalPlatformSdkAcceptance` Release 构建 0 错误，干净发布目录运行输出方案加载、流程枚举、单次运行和连续运行一轮后停止，进程退出完成 Close/Dispose。结果与未完成项见 `docs/collaboration/evidence/PlatformSdk合同边界回归-20261109.txt`。本次使用空流程，不能把真实 ImageSource→BlobAnalysis 结果回调样例写成已验收；Group、真实设备连接、WPF 渲染控件和 VS 实际附加继续单列。

## 2026-11-09 VM 控件模板资源作用域与隐藏辅助字段延迟物化（当前有效增量）

依据 VM 原厂 `ParamListView/ParamUserControl/DataTemplate` 与 `ImageViewConfig` 资源证据，本批不新增第二套参数模型：`NativeAssistUiDraftControls` 默认模式只登记未选中的辅助字段，切换模式时才物化；`NativeGraphicStylePresenter` 把原厂图形模板资源挂到实际 `ContentControl` 宿主，并保留隐藏页预热挂接。前者把 Blob ROI 专用组合从约 2.1 秒降到 `356ms`，后者消除了 Measure 阶段 `TextLeft` 静态资源异常并把首次第 2/3 页切换稳定在 `271/257ms`，重复切换 `0/17/29ms`。

验证：全量 Release 0 错误；NeutralReleaseProbe PASS，正式载荷 SHA-256 `B8CF66F0EF786D57AB5D403D4503C5935CB242CEE3297FC86042AFDDF701A202`；Plugin.SDK 退役门禁 PASS。生产证据：`docs/collaboration/evidence/RuntimeEditorProductionProbe-20261109-final-result-prewarm.txt`。运行参数页约 `2126ms`、结果页约 `997ms` 的后台字段/模板物化仍保留为下一批 VM 模板注册与复用优化项；VM 同版本动态耗时未取得，不宣称动态等效。

## 2026-11-09 运行参数条件字段整页延迟物化（当前有效增量）

依据 VM 参数 XML 的 `visibleWhen` 和高级分组声明，`DeclaredFieldsView` 对两类字段统一保留状态、行身份和访问合同，仅在当前条件可见时物化编辑器。该调整覆盖运行参数整页，Release 全量构建 0 错误，正式载荷 SHA-256 为 `0EB2902A77706C82628FF528C5573D42DA19AA1541549742A05E2FF629544FB2`。本批没有新增自动生产探针，人工验收由用户直接启动 Release 程序完成。

**2026-11-13 ROI 提交阻断进一步收口**：确认 BlobResultDisplay 字号正式默认值为10，ROI调试窗口提交时出现的 100.00 来自已物化但隐藏的旧结果显示页控件；其残留校验状态不应否决当前活动页的正式草稿。ToolEditorCommit 的活动验证现仅让可见控件阻断提交，正式字段状态仍由编辑草稿/参数校验负责；Blob三页回归保持5/5。ROI回归已越过 PrepareInteraction、ROI绘制和阈值40草稿提交，继续在测试入口的通讯租约排空处阻断（直接 SolutionManager.Open 的夹具生命周期），该失败未归因于ROI产品链，需单独补齐测试入口释放或改用真实方案切换入口后再验保存重开。

**2026-11-13 ROI 保存重开回归闭口**：独立 ROI 回归已补齐与生产方案切换相同的通讯租约排空前置（DisposeCommunicationRuntimeAsync），不改变产品提交语义；Confirmed_blob_roi_threshold_and_display_reopen_on_the_same_image_source_connection **1/1 通过**，确认 ROI 绘制、阈值40提交、结果显示文本、保存、重开、输入来源连接和 ROI 再次准备均贯通。此前的租约失败是测试入口漏掉生产切换前置，不是权限或算法阻断。

**2026-11-13 变量图像 ROI 阻断已解除**：根因是私有变量图像借帧后，租约有效性错误依赖正式结果发布身份；在双图切换/编辑器重绑定后，该身份会被清理，导致 ROI 会话 PrepareInteraction 判定帧失效。现对临时变量预览使用独立私有视口和当前帧有效性合同，释放仍由租约负责，不改正式结果选择。验证：变量图像源→ROI→正式执行回归 1/1；变量 ROI、正式 ROI 保存重开、Blob 三页回归合计 7/7；UI.Tests Release 构建 0 错误。当前阻断不再是权限或通讯租约问题，剩余总目标仍需按既有矩阵继续完成人工验收与全量主线封签。

**2026-11-13 上游失败结果退役修复**：全量 UI 回归进一步暴露 ImageSource 失败后下游 Blob 仍保留旧成功 publication 的真实生产缺口。DocumentSession.AcceptRunNodeResult 现以同一流程连接图递归退役失败节点的下游结果 reader，源节点失败结果仍保留用于诊断；旧 reader 在结果安装后释放，恢复运行可重新发布新代次。验证：Source_failure_retires_the_blob_input_but_preserves_borrowed_frames_and_recovers_with_a_new_frame 1/1；ImageSource Runtime 在设置 S2_CASE_ROOT=E:\\SunEyeVision_V2\\Release\\_validation 后 45/45；全量 Release 构建 0 错误并已重新封签。Blob Runtime 当前 127/129：1 项测试发现阶段缺少正式工具程序集探测，1 项屏蔽区像素期望差异待按 VM 原证继续核对，未计作通过。

**2026-11-13 当前链路复核**：重新封签后，ImageSource Runtime 在 S2_CASE_ROOT 验证根下 **45/45**，Persistence **56/56**，UI 关键链路（变量图像 ROI、上游失败退役与恢复、ROI 保存重开、Blob 三页）**8/8** 通过；全量 UI 仍有历史/环境与若干结果工作区测试失败，不能把局部 8/8 扩大为整个 VM 生态已闭口。
**2026-11-13 结果工作区作用域判定修正**：按 VM 证据，打开调试窗口且仍使用正式 publication 时，编辑作用域变化本身不应重建图像/图形/来源对象；只有变量图像来源或来源值集合实际变化才跨作用域重建。`DisplayUnchanged` 已按该边界调整。回归：`Opening_the_debug_window_keeps_the_presented_result_workspace_untouched`、变量图像 ROI、ROI 保存重开 **3/3** 通过。仍有"非默认 Blob 输出在调试窗口打开时应清除图像值"等结果策略用例待继续对照，未宣称结果工作区全闭口。

**2026-11-13 结果选择阻断仍在**：已确认编辑器把 Blob 输入草稿切换到 `output.gray-image`，但 `Blob_primary_image_edit_selects_the_new_roi_frame_without_replacing_the_saved_output_choice` 仍在结果工作区刷新后读到旧 binary 输出，期望与实际分别为 `output.gray-image` / `field:8ca100...00000006`。当前不再继续叠加猜测性补丁；已保留输入来源、正式显示选择和私有调试帧三者分离的现行合同，下一步需按 VM 原件补齐"输入变更触发当前显示帧、且不写回已保存显示选择"的确切事件顺序。该项未通过，不计入完整链路闭口。
**2026-11-14 VM 结果图形第二轮托管逆向补证**：按用户要求继续自行取证，不把现有 VM 截图或导出名称当作完整依据。REA 对本机 `VMControls.WPF.dll` 与 `VMControls.RenderInterface.dll` 完成托管成员/CIL 检查。原厂 `RenderControlBase` 明确维护 `shapeBuffer`、`shapeList`、临时图形存储，执行后经 `UpdateShapesWithCallBackData`、`DrawCurModuleUIResult` 分发结果图形；`IRectangle` 只包含中心、宽高、角度和倾斜角，`IPoint`、`IOutlinePoint`、`IText` 分别承担点、轮廓和文本。`IMVSBlobFindModuCs.BlobFindResult` 同时提供 `CentroidPoint`、`BlobRect`、`ContourInfo`、`BlobStatus`、`BlobNum`，据此确认质心应作为独立点图形消费同一结果对象，不能把中心标记臆造为矩形属性。证据已追加到 `docs/collaboration/evidence/VM原厂本地图像与ROI刷新逆向取证-20261114.json` 和现行 HTML 清单。尝试对原生 `IMVSBlobFindModu.dll` 做函数/字符串深度检索时，REA 返回 provider unavailable，诊断为 Windows 未配置 Ghidra/IDA/Kuna，故原生参数布局、调用顺序和运行时值保持待证，未据此新增设计或代码。当前仍不运行测试，继续以本地图像 → Blob 完整链和最终人工验收为闭口条件。
**2026-11-14 Blob 结果显示输出需求链静态闭环核对**：沿当前代码入口核对 `BlobResultDisplay.Descriptor.RequiredOutputs`、`ExecutionNodeSnapshot.RequiredDisplayOutputs`、`BlobSession.ExecuteAsync`、`BlobResultProjection/BlobOutput` 和 `ResultWorkspacePresenter`。轮廓显示声明会形成 `OutputValueRequest`，Blob 执行按 `boundary/contour/contour-lossy` 请求边界，边界、轮廓点、质心、矩形和结果表由同一批 BlobMeasurement 冻结到同一结果快照，再由同一 publication 借值绘制。该静态链与 VM 的结果对象分发证据一致，未发现需要新增旁路计算的差异。实际图像下数量、颜色、下拉切换和保存重开仍属于人工验收项，未运行测试。
**2026-11-14 本地图像方案持久化静态链核对**：核对 `SolutionDocumentReader.ReadNode`、`DocumentSession.CapturePersistenceDeclarations/Save/SaveAs`、`DocumentSessionManager.Persistence` 和 `DocumentSession.FromPersistenceCandidate`。当前链路会恢复和保存 Blob 参数、显示字段、参数绑定顺序、ImageSource 路径与运行选择、节点布局/连线、嵌入资源及声明指纹，并在保存前接纳编辑器、保存后建立正式基线。实际保存重开后的运行、ROI 重投影、取消关闭和资源释放仍待正式 Release 人工验收，未运行测试。
**2026-11-14 本地图像资源生命周期静态链核对**：核对 `ImageSourceHostInputFactory.Dispose`、`ImageSourceRunSequence.Release`、`LocalImagePathCache.Dispose`、`ImageSourceInvocationInputs.Prepared.DisposeAsync` 和 `ImageSourceSession.DisposeAsync`。游标、文件夹 watcher、缓存副本、处理状态、输入租约及成功/失败输出资源均有明确所有权转移或释放路径，取消和异常路径也有临时资源清理。多张文件夹连续运行、取消与迟到回调仍待正式 Release 人工验收，未运行测试。
**2026-11-14 VM 本地图像列表控件第三轮补证**：REA 对 `ImageSourceModuleControl.LocalImageListView` 重新核对成员与 CIL，确认 `Root`、`list`、`cbx`、`CurrentImagePath`、`OnRootChanged` 和 `cbxMode_SelectionChanged` 是参数树/列表会话接缝，控件自身不持有算法执行状态。该证据与本方 `ImageSourceStripSession`、`ImageSourceProjectionBinding`、`ImageSourceHostInputFactory` 的职责边界一致，未发现应把执行游标移入 UI 控件的依据。模式切换时序仍待正式 UI 人工验收，未运行测试。
**2026-11-14 正式 Release 人工验收顺序固化**：已在 `docs/09-现行文档/ImageSource-Blob完整生态链对照清单-20261114.html` 增加一条连续验收顺序，覆盖方案打开、单图运行、结果下拉切换、ROI 绘制与运行重投影、多图/连续运行、保存重开、文件夹订阅取消关闭和资源排空。该顺序只作为统一人工验收入口，不把未执行步骤记作通过，本轮不运行测试。
**2026-11-14 用户验收状态回执**：用户选择“已完成，继续修复失败项”，但当前回执未包含失败步骤、现象、截图或日志。已检查工作区、Release 进程和临时截图，未发现新的 SunEyeVision 失败证据。继续修复前需要具体失败链，否则不能依据猜测修改。当前正式 Release 入口和完整验收顺序仍保持不变。
**2026-11-14 ROI 运行后形状丢失根因修复**：按用户最新实机问题继续沿完整链定位。`BlobLocalRoiOwner.RefreshFrame` 在运行换帧或参数控件短暂卸载时会退役 ROI 会话；现有 `PreviewLoaded/PreviewVisibilityChanged` 只重建只读预览，未重新借用可编辑 ROI 帧，导致控件恢复后编辑器保持 `Bind(null)` 空态。依据 VM `SetRoiVisible`/`UpdateROI` 的“视图恢复后重投影”语义，已在 `BlobLocalRoiOwner.Preview` 增加一次 Dispatcher Loaded 优先级的有界 `QueueFrameRefresh`，控件重新 Loaded/Visible 时调用现有 `RefreshFrame` 重建会话并从已写入参数恢复形状；卸载和 Dispose 会取消排队操作。未增加显示刷新→ROI 的跨路径通知，未改变阻断提示和自动切图语义。待 UI Release 构建后由用户复验“绘制→运行→形状保持可交互”。
**2026-11-14 全入口闭链批次最新构建**：沿“调试执行完成 → 结果快照保留租约 → 图像结果/Blob 结果层 → 可编辑 ROI 借帧 → 调试窗口关闭 → 正式结果替换/节点切换/方案关闭释放”完整链路复查后，全量 `SunEyeVision.slnx` Release 构建通过，0 个错误。最新 Build payload `5E79580B07EFF9D729DA314715BC2BE2297E8A11B3EBF80E0769CF09F72763B4`，正式程序生成时间 `2026-11-14 13:00:53`，SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`。本批没有运行自动化测试，构建只证明源码和正式载荷一致；ROI 可编辑、检测区域结果显示、调试窗口关闭后的结果保留、保存重开和资源释放仍由用户统一人工验收。`anti-flicker-wip.patch` 仅保留为历史参考，不属于正式载荷。
**2026-11-14 执行后 ROI 编辑层强制换代修正（正式 Release 已构建，待人工复验）**：用户在上一版 Release 实机确认，绘制前橙色控制点正常，点击执行后只剩蓝色检测结果框，编辑层再次不可命中。该现象排除绘制入口和结果算法，实锤为执行完成后的视口回执换代没有落实到 ROI 编辑会话。原有 `Refresh()` 只在 `Frame.IsCurrent=false` 时退役，不能表达“视口已重新绑定但物理图像可能相同”的原厂 `UpdateROI()` 语义。新增 `NativeRoiFrameSource.FrameReplaced/RebindCurrentFrame` 专用通知，主窗口结果/执行完成通知改走强制换代，Blob owner 按“退役旧 attachment → 释放旧会话 → 当前 Loaded/Visible 条件下重新借帧 → 重建编辑会话并恢复参数形状”执行；普通参数刷新仍保留原路径。第一次编译检查发现强制路径在 `_refreshing=true` 内调用获取会被守卫跳过，已修正为退役结束后再获取。正式全量 Release 构建成功，0 错误、6026 个存量警告，Build payload `C5E75AC14B3AFF13FDF58FC42AACDBB5865C025BC4A53818561806F66E19EBAF`。程序 `SunEyeVision.UI.exe` SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`，UI DLL SHA-256 `2B91EC372E9A74534D6B98F89C66ED38BBA5C74913A96C5B93530C3A3AC90121`，Blob WPF DLL SHA-256 `32F9EC7822F1737EA9E9C87271FF7761807811EEF5BC3EC2AFC4BF091443D172`。按用户要求未运行自动化测试，待人工复验“绘制→执行→橙色控制点仍在并可命中”。

**2026-11-14 结果绑定后恢复活动 ROI 编辑组（正式 Release 已构建，待人工复验）**：上一版实机仍显示执行后仅有结果投影，进一步定位到 `NativeResultViewport.BindImage` 会在执行换图时清空 editable attachment；Blob owner 只恢复参数和 session，没有恢复执行前的活动编辑组，因此新帧不会再次调用 `BeginRoiEditing`。本批在结果工作区 `Present` 成功并进入空闲调度后触发 ROI 换代，并在 Blob owner 换代前保存 `_active` 到 `_pendingActivate`，重借当前 `Frame/Epoch/Coordinates` 后由 `CompletePendingActivation` 重新创建可命中的编辑 attachment。结果层和交互层继续分离，ROI 形状仍从参数图像坐标按当前视口回执投影。正式全量 Release 构建成功，0 错误、6004 个存量警告。程序 SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`，UI DLL SHA-256 `91B2B8BA71801542053812D0F7F23BDD4AF7835BAF8B0070D3C710280FDF7E1C`，Blob WPF DLL SHA-256 `637F637D8E1330C8ADE1DE5A7E3262C190EDD4D4984405A8578974EE70288FB8`。Build payload 需从本次构建输出最终封装信息补录。未运行自动化测试，待人工复验“绘制→执行→橙色控制点仍在且可命中”。

**2026-11-14 ROI 选中态恢复（正式 Release 已构建，待人工复验）**：用户确认执行后可编辑图像仍在，消失的是 ROI 选中态和橙色控制点。根因是换帧重建时新 `NativeRoiSession` 的 `CurROIData` 从空开始，活动编辑组恢复不足以恢复原厂选中对象。现已在 Blob owner 中按稳定 ROI ID 保存各组当前选中项，创建新 session 并绑定参数后先恢复选中项，再执行活动组 `BeginRoiEditing` 和当前视口坐标投影。定向编译通过，正式全量 Release 构建成功，0 错误、5896 个存量警告。程序 SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`，UI DLL SHA-256 `91B2B8BA71801542053812D0F7F23BDD4AF7835BAF8B0070D3C710280FDF7E1C`，Blob WPF DLL SHA-256 `19A7311716D1EAF382566E0CC0AA265A939931873E0DA5FB8BBB3E3579D13BBA`。按用户要求未运行自动化测试，待人工复验“绘制→执行→原 ROI 仍选中、橙色控制点仍在、点击可编辑”。

**2026-11-14 调试窗口关闭/重开 ROI 生命周期补齐（正式 Release 已构建，待人工复验）**：用户指出可编辑图像仍在，但关闭调试窗口再打开后 ROI 生命周期不完整。原厂证据要求窗口重开重新执行 `SetRoiVisible`/`UpdateROI`，恢复当前输入图上的 ROI 选中与编辑状态。现已在 Blob owner 首次重新借帧时恢复稳定 ROI ID；若当前草稿没有跨窗口可用的选中 ID，则为本组首个有效 ROI 建立初始选中态并恢复活动编辑组，再创建 attachment 和当前坐标投影。正式全量 Release 构建成功，0 错误、仅 1 个 log4net 安全警告，Build payload `26BB7EE4E7E38D9E46563064F681547F31582B150FDD93E7612A0EC294E08E5C`。程序 SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`，UI DLL SHA-256 `91B2B8BA71801542053812D0F7F23BDD4AF7835BAF8B0070D3C710280FDF7E1C`，Blob WPF DLL SHA-256 `9BC3FA02BED276393B9CD674BAD276E00953DF050EE49EB843F35D926379AEE1`。未运行自动化测试，待人工复验“打开窗口→确认 ROI 可编辑→关闭窗口→重新打开→ROI 仍显示且可命中编辑”。

**2026-11-14 节点样式与选择状态完整对照启动（正式 Release 已构建）**：用户对照 VM 截图指出当前节点图标、主体和选中边框仍有差异。已确认当前画布节点由 `CanvasNodeProjection.IsSelected`、`RunState`、`IsEnabled`、`NodeDisplayType`、状态色块和图标资源共同决定，不能只改一个图标。上一批已补调试窗口关闭后的节点选中投影恢复，当前正式全量 Release 构建成功，0 错误、5896 个存量警告。程序 SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`，UI DLL SHA-256 `8BD9F86B499B04934D5273F44E1818FC8F2B4885651454949EEF4CC7BC874116`，Blob WPF DLL SHA-256 `AD3CDE9C0FAC0EE69F99FBDAF33A0F5F15D4CAF6CBF4F206FF250B968F4B3CFD`。待按 VM 证据逐状态核对普通/选中/悬停/执行/成功/失败/禁用/子程序/节点重建后的图标、色块、主体、边框、阴影、文字和端口，不把静态截图差异直接归因于单一颜色。未运行自动化测试。

**2026-11-14 回退跨窗口 ROI 选中缓存（回归修正，待统一构建）**：用户实机确认新增选中缓存改变了既有状态，重新打开后可能选中错误 ROI，节点选择/样式也出现回退。复核确认跨窗口 `ConditionalWeakTable<IToolSettingsDraft,...>` 与首个 ROI 自动选中不符合 VM 的状态边界，已撤回；当前只在同一 Blob owner 的视口换代期间保存稳定 ROI ID，关闭重开不再强行复用旧 owner 选中对象。关闭后的节点画布选中强制重写也已撤回，避免覆盖原有多选/上游节点选择。后续以参数几何快照、当前编辑会话、结果快照、画布选择四种状态分离为准，统一构建后再验收。

**2026-11-14 回归修正后的正式 Release 基线**：已撤回跨窗口选中缓存、首个 ROI 自动选中和关闭时强制覆盖节点选择，保留同一 owner 内的执行换帧恢复。正式全量 Release 构建成功，0 错误、628 个本次构建输出警告。程序 SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`，UI DLL SHA-256 `E96FE7D41DECB4EEA6A2F3E4C9760D0321C89C483B11F3FF5DDA4164B6D7039A`，Blob WPF DLL SHA-256 `0701687CBD6785A6BA05D137B47FD2D3DE509F3A1E1FAB7C50745F3A3D717792`。该基线用于统一人工验收，不把先前受跨窗口缓存影响的结果继续沿用。

**2026-11-14 未执行编辑保持最近结果 + 重开 ROI 编辑层（正式 Release 已构建）**：收口要求确认：修改 ROI 或 Blob 参数但不执行时，Blob 必须保持上一次成功执行的结果图形、文本、结果表和节点执行状态；关闭/重开调试窗口时，无论是否执行过，当前参数中的 ROI 都必须重新挂接编辑层并可命中。已接入窗口关闭提交前的结果快照保留回调，并在重开时从当前参数有效 ROI 创建 session、选中对象和编辑 attachment。正式全量 Release 构建成功，0 错误、5896 个存量警告。程序 SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`，UI DLL SHA-256 `B7DE7F13ACDB80C3CC8798133FD5459229EAD16831E2BDABBFBC5FFA9A990B5C`，Blob WPF DLL SHA-256 `FEEE640E09D4F5DD62416FDFFD145A7B5CFCC112157E4C47416A1F413D645F2A`。未运行自动化测试，待统一人工验收。

**2026-11-14 快照更新机制边界修正**：用户确认执行快照、参数快照和结果快照的更新机制存在耦合。当前统一合同为：参数草稿快照随编辑更新，执行快照仅在调试/工作流成功执行后替换，结果发布快照引用最近成功执行快照，ROI 编辑会话快照只随当前视口回执重建，节点执行状态按稳定节点 ID 关联。参数提交导致同一节点实例重建时保留执行/结果快照，真正切换节点时才清理。`SetSelectedNodeIdentity` 已按稳定节点 ID 保留当前已完成结果，避免未执行参数或 ROI 修改清空上一次图形、文本、表格和节点状态。待正式 Release 构建和统一人工验收。

**2026-11-14 VM 全链逆向分析基线（当前有效批次）**：按用户要求暂停继续叠加局部补丁，先完成 ImageSource→Blob→结果 publication→结果图形层→ROI 编辑层→参数草稿→执行快照→调试窗口开关→节点实例重绑→保存/退役的完整对照。原厂证据已沿 `ModuleResultView.OnModuleCallBackArrived`、`SetRoiVisible`、`OnRelatedIOChanged`、`UpdateModuleViewResultShow`、`RenderControlBase.UpdateShapesWithCallBackData`、`AlgorithmTabRoot.UpdateROI` 和 `ROISelecter.UpdateRoi` 固定。确认原厂参数修改未执行时通过 `GetValue(uint.MaxValue)` 保持最近结果，窗口关闭只隐藏 ROI 编辑层，结果图形/文本/表格不清空；执行回调末尾才对同一 ROI 对象重投影。当前本方实锤差异是 `RefreshFormalNodeSelection` 无条件 `ReleaseActiveResultView(); ClearResultDisplay()`，而 `ClearResultDisplay` 又清理调试快照保留租约，导致稳定节点实例重绑、参数接纳或关窗路径清掉上一次结果；另有节点实例与结果工作区陈旧视图拒绝、ROI 几何与选中/编辑会话分离问题。完整分析写入 `docs/09-现行文档/VM-ImageSource-Blob全链快照与窗口生命周期逆向分析-20261114.html`。本条只记录逆向结论和设计边界，尚未按该结论修改源码，也未重新构建；此前 Release 构建不能视为覆盖本轮分析。

**2026-11-14 结果快照与节点重绑边界修复并正式构建**：按 VM 全链结论修改 `MainWindowRuntimeEditing.RefreshFormalNodeSelection`。同一流程/节点稳定身份的参数草稿接纳、节点实例替换只释放旧结果视图实例并保留最近完整调试结果租约，不再调用会清理保留快照的 `ClearResultDisplay`；真实节点/流程切换仍走原清理路径。Blob ROI owner 当前已有“借当前输入帧、恢复既有 ROI、自动恢复编辑 attachment”的重开补链，编辑 ROI 与结果投影继续分开。执行 `dotnet build-server shutdown` 后完成正式全量 Release：0 错误、366 个存量警告，Build payload `88C293FBF17C4B6380DEDE086BE000C9869FFB6A77D653AE429BCCB29C596DEE`。正式载荷 `SunEyeVision.UI.exe` 生成时间 `2026-11-14 15:54:28`，SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`；`SunEyeVision.UI.dll` SHA-256 `C64458980065DAE29E4B8DAC33FE24594997E75AA300C476A5A57CBBA35E303A`；`SunEyeVision.Tool.BlobAnalysis.Wpf.dll` SHA-256 `FEEE640E09D4F5DD62416FDFFD145A7B5CFCC112157E4C47416A1F413D645F2A`。按用户要求未运行自动化测试，待统一人工验收“执行后结果层与 ROI 编辑层共存、未执行修改保留上一轮结果、关闭/重开 ROI 可命中、节点切换和方案关闭释放”。

**2026-11-14 节点运行状态保持修正并正式构建**：用户确认不执行参数/ROI 修改后节点状态仍发生变化。根因在 `DocumentCanvasProjection.OnChanged` 对 `ExecutionInvalidatedNodes` 立即重新读取已被执行域退役的结果，并在 `Synchronize` 按 `NodeDefinition` 对象引用重建投影，导致稳定节点实例替换后 `RunState` 变为 `None`。现改为按稳定 `workflowId + nodeId` 重用 `CanvasNodeProjection`，新增 `Rebind(NodeDefinition)`，保留上一次运行状态；参数编辑的执行失效通知不再清空画布状态，下一次真实运行结果仍通过 `RuntimeResultAvailable` 更新状态。全量 Release 构建通过，0 错误、368 个存量警告，Build payload `5D338CDF862EAE7251CA6E850A864821E2888B250F805D60ABFEAF3BD9F368EB`。ROI 交互本轮未改动，继续按用户当前反馈作为已基本正常，待统一人工验收节点状态保持与 ROI 命中编辑。

**2026-11-14 ROI 参数页切换生命周期修正（正式载荷待重建）**：用户确认从基本参数切到运行参数时结果投影仍在，但 ROI 交互层被清空。根因是 `BlobLocalRoiOwner.PreviewUnloaded/PreviewVisibilityChanged` 把基本参数控件的页签卸载/隐藏当成 ROI 帧退役，且 `FrameCurrent` 强制要求控件可见，违背 VM 参数页切换只改变视图可见性、不销毁 `ModuleResultView` ROI 对象的语义。已移除页签卸载/隐藏时的 `RetireFrame`，并将帧当前性改为由 owner、代次、物理帧和租约决定，重新显示时复用原会话和既有 ROI。Blob WPF 候选输出构建通过，0 错误、5269 个存量警告，输出位于 `Release/_candidate/TabRoiLifecycle/app`。正式 Release 重建第一次因 `Release/SunEyeVision.Tool.BlobAnalysis.Wpf.dll` 被外部进程占用失败，当前没有 SunEyeVision 进程但仍存在文件锁；已通知用户关闭 CodeBuddy/IDE 或残留调试进程后再完成正式构建。当前正式 Release 仍是上一载荷，不能用于验收本轮切 Tab 修复。

**2026-11-14 ROI 参数页切换修复正式 Release 完成**：用户关闭占用进程后，正式全量 `dotnet build SunEyeVision.slnx -c Release --no-restore -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GenerateDocumentationFile=false` 成功，0 错误、5634 个存量警告。Build payload `AF4C504A6CEB5DA78EF0F2BB460D2CB5B60B59ADA225708F349C1C45F789D826`。正式载荷程序生成时间 `2026-11-14 19:46:38`；`SunEyeVision.UI.exe` SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`；`SunEyeVision.UI.dll` SHA-256 `330BFE8A1DCB890C0E5D1B803D29D10D22A70E6636BE2468D28163036603BAFA`；`SunEyeVision.Tool.BlobAnalysis.Wpf.dll` SHA-256 `90CAAE5EE93C5FD64AF937286F81A9068E01F0E16BC8D975A082246C2DA561C0`。本轮切 Tab ROI 生命周期修复已进入正式载荷，自动化测试仍按用户要求未运行，待人工验收基本参数↔运行参数切换后 ROI 仍可见、可命中、可编辑，以及关闭/重开和执行后重投影。

**2026-11-14 Blob 右上角图像下拉原厂顺序/名称修正并正式构建**：对照用户两张截图和 VM 结果视图证据，确认当前差异来自 `CaptureNativeImageSources` 按全局节点序号排序且直接使用输出声明名。已改为当前选中模块自身图像输出优先、上游来源随后；ImageSource 显示名映射为“输出图像/灰度图像数据”，Blob 图像项映射为“显示Blob图像/显示二值化图像”，端口身份和结果绑定保持不变。正式全量 Release 构建通过，0 错误、60 个存量警告，Build payload `C8E23C86FE24FB28F4C43865F9952FE44846722BE5703CC368FBB9BF09EEF8A0`。正式载荷生成时间 `2026-11-14 19:51:40`；`SunEyeVision.UI.exe` SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`；`SunEyeVision.UI.dll` SHA-256 `BB9F8A5DABAC375C5DF52445EFCA8E69176B379B7278625ACD4ED426959E0E4B`；`SunEyeVision.Tool.BlobAnalysis.Wpf.dll` SHA-256 `90CAAE5EE93C5FD64AF937286F81A9068E01F0E16BC8D975A082246C2DA561C0`。按用户要求未运行自动化测试，待人工验收 Blob 选中时下拉顺序、标题和默认选中来源。

**2026-11-14 未执行编辑不改写结果快照**：用户复验发现执行后修改 ROI/参数再切换节点，结果图形和文本仍跟随未执行草稿变化。根因是 `CaptureCurrentResultDisplay` 在保留上次执行快照时仍用当前编辑草稿读取结果显示描述，旧快照的几何与文本因此被新草稿重排。已按 VM 语义拆开两条来源：当前有效调试快照可使用已接纳草稿，保留的上次执行快照一律使用正式节点配置，直到下一次执行完成替换。此前节点切换清理保留快照的路径也已移除，关闭窗口、切换节点和返回 Blob 都继续持有正确快照租约。全量 `dotnet build SunEyeVision.slnx -c Release --no-restore -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GenerateDocumentationFile=false` 通过，0 个错误、366 个存量警告。正式载荷生成时间 `2026-11-14 20:06:31`；`SunEyeVision.UI.exe` SHA-256 `D909095125AD3ACF3F5E36DD1D7FD62C74A94FAA3C4135276C302C9696533AC7`，`SunEyeVision.UI.dll` SHA-256 `591D7FF49798ED4B14C6AA1EF9CF953F536C07D1EFA8612B46CA1257C4BEA261`，`SunEyeVision.Tool.BlobAnalysis.Wpf.dll` SHA-256 `90CAAE5EE93C5FD64AF937286F81A9068E01F0E16BC8D975A082246C2DA561C0`，载荷清单哈希 `C82FF5ABAA75BF99F01A0299767717A1420B43A4CD9CDF51C080CC3515693DA`。未运行自动化测试，待人工按“执行一次→修改 ROI/参数但不执行→切换图像源→切回 Blob”验收结果层保持上次执行状态。

**2026-11-14 人工验收通过**：用户确认当前测试正常。已覆盖执行后修改 ROI/参数但不执行、切换图像源节点、切回 Blob、结果图形与文本保持上次执行状态，以及调试窗口重新打开后 ROI 编辑层恢复并可交互。上述结论对应本条 Release 载荷，未扩展为保存重开、连续运行或其他未验证链路。

**2026-11-14 工作流 Tab 连续执行停止入口修正**：用户反馈从工作流 Tab 点击“连续”后无法停止。复核发现 Tab 停止回调额外要求 `_formalRunningRootIds` 已包含该流程，而该集合是运行状态投影，在轮次结算和 UI 通知之间可能短暂滞后，导致停止点击直接返回 `false`，没有调用连续会话的 `Stop()`。已改为以活动的 `DocumentContinuousRun` 作为停止所有权，只有确实没有连续会话时才拒绝，单次正式运行不会被该入口误停。该入口由所有工作流 Tab 共用，因此其他连续运行入口也一并覆盖。全量 Release 构建通过，0 个错误、366 个存量警告；`SunEyeVision.UI.dll` SHA-256 `D420B33C14264828BF50FB17C4E3E4B7B4A1B5334AFB22C200D30C494F7370FA`，生成时间 `2026-11-14 20:22:04`。未运行自动化测试，待人工验证“工作流 Tab 点击连续→再次点击停止→状态回到已停止”，并补验多流程连续运行停止。

**2026-11-14 ROI/屏蔽区命中与形状按钮合同差异复核**：用户补充并确认原厂行为：已有检测 ROI 或屏蔽多边形可直接命中、选择和编辑，是否选中对应形状按钮只影响下一次新绘制的形状类型；命中已有区域后，对应形状按钮自动高亮。未执行时交互层保持蓝色轮廓和控制点，执行后橙色填充属于结果显示层。本方当前 `BlobLocalRoiOwner.Project` 将 `Enabled` 同时用于命中和当前绘制组权限，只启用当前按钮组，导致未选中按钮对应的已有区域无法命中；检测区和屏蔽区还各自持有 `NativeRoiSession`，结果视口一次只挂一个 `NativeRoiAttachment`，与原厂单一结果视图共享 ROI 集合的结构不同，跨组命中、选中传播和按钮高亮因此存在合同缺口。当前先完成共享选中/命中/按钮同步与新建权限的完整设计和原厂对照，再集中实施，不做颜色或单点命中补丁。

**2026-11-14 ROI/屏蔽区共享命中链实施**：按 VM `ROISelecterHolder` 与 `ImageViewBox` 证据，将本方两组 ROI 的命中权限与新建权限拆开。结果视口挂载的任一 ROI Session 现在包含检测区和屏蔽区的全部本地可见对象，已有对象可直接命中；命中后 `NativeRoiSession.Select` 按实际对象组切换当前编辑组，并由 owner 将稳定选中对象同步到另一组 Session，使对应参数栈和形状按钮高亮。新建仍由当前绘制组的 `canDraw`/`canSetCoverage` 门控，点击形状按钮只决定下一次新建形状，不再控制已有 ROI 的命中。提交/替换/删除提案按真实目标组写回，撤销/重做按当前选中组回退，避免屏蔽区命中后写入检测区。UI Release 编译通过，0 个错误；随后全量 `dotnet build SunEyeVision.slnx -c Release --no-restore -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GenerateDocumentationFile=false` 通过，0 个错误、374 个存量警告。正式载荷生成时间 `2026-11-14 23:41:43`；`SunEyeVision.UI.dll` SHA-256 `D420B33C14264828BF50FB17C4E3E4B7B4A1B5334AFB22C200D30C494F7370FA`，`SunEyeVision.Tool.BlobAnalysis.Wpf.dll` SHA-256 `BF8A8D5C5B680385BB1ACF74091FBC9CB44D43044C5431164805E025F1D8FA8B`；UI 载荷封签 `55D5775E65830D5635611C7702801A7C5BB57CF6E575DAE9F494350914D469F8`。未运行自动化测试，待人工验收检测 ROI 与屏蔽多边形可自由命中、命中后按钮高亮、按钮只影响新建类型、拖拽提交和跨组写回。

**2026-11-14 共享命中链最终载荷更新**：补充选择同步重建期间的刷新门禁，避免双 Session 重绑时互相覆盖选中对象。UI Release 增量构建通过，0 个错误、315 个存量警告；当前 Release 目录产物 SHA-256 为 `SunEyeVision.UI.dll=A2DDC82CC1FDF779EF013059731360AD97CB8649119A71C5EDF2F9446A950E83`、`SunEyeVision.Tool.BlobAnalysis.Wpf.dll=763ADA37404D9B1B7BBA371EA8680A574627E25F1FE06B15076E74A96C5E6819`，生成时间 `2026-11-14 23:43:45`。全量 Release 已在同一共享命中改动上通过，未运行自动化测试。人工验收仍以当前目录载荷为准。

**2026-11-14 屏蔽交互填充与调试态图像源导航修正**：屏蔽多边形交互层现在依据 ROI 对象自身的 `IsAvoid` 使用橙色半透明填充，检测 ROI 继续保持蓝色空心；该样式不再依赖执行结果层。另修正命中屏蔽多边形后继续新建 ROI 的状态恢复，点击新的形状按钮会先把当前绘制组切回对应组，再进入新建流程。调试窗口打开时图像源缩略图不再被 `IsDebugWindowOpen` 硬阻断，允许切换当前显示游标，且不会启动正式工作流或提交调试草稿。全量 Release 构建通过，0 个错误、412 个存量警告；当前产物生成时间 `2026-11-14 23:56:12`；`SunEyeVision.UI.dll` SHA-256 `C4EFB1048D578290D655F578906BFDA68424E7FD488EF73318D0AFF9D7B37C37`，`SunEyeVision.Tool.BlobAnalysis.Wpf.dll` SHA-256 `B50D2C8222A5E8A77C161CB8DE3EBF979D2607D7B51D0ACD967A9BF1EBA19B14`，`SunEyeVision.Plugin.Wpf.dll` SHA-256 `0CA4D8B4ADEDA01BD696F58E0FF30CC19364B9B4F58D25DE6CB8D072087B315F`。未运行自动化测试，待人工验收屏蔽区执行前填充、选中屏蔽区后继续绘制检测 ROI，以及调试窗口打开时切换图像源缩略图。

**2026-11-15 调试态缩略图执行语义按原厂证据纠正**：原厂 `ImageListPanelBase.lst_SelectionChanged`（仓内 `ImageListPanelBase.cs.pending:1316-1358`）在缩略图选中变化后写入 `CurrentImagePath`，通过 `VmProcedure.Run(null, bIsWait:false)` 立即执行，没有调试窗口门禁。此前将调试窗口打开时的切换改成“只更新游标、不执行”属于错误实现，现已撤回。当前实现允许调试窗口打开时切换图像源缩略图，并通过 `RunFormalWorkflowsAsync(..., allowDebugWindow:true)` 走正式执行链，保留调试窗口。全量 Release 构建通过，0 个错误、5675 个存量警告；产物时间 `2026-11-15 00:00:29`；`SunEyeVision.UI.dll` SHA-256 `6517CBE775EA6869ADE259E952B78C94A63D964FEDDD7262E09A6D42BA8E531D`，`SunEyeVision.Tool.BlobAnalysis.Wpf.dll` SHA-256 `B50D2C8222A5E8A77C161CB8DE3EBF979D2607D7B51D0ACD967A9BF1EBA19B14`，`SunEyeVision.Plugin.Wpf.dll` SHA-256 `7AB797B82BFD7393449767845C81D889ED8112BD54CFCA46D8AD9FE48E722023`。未运行自动化测试，待人工验证“调试窗口打开→切换缩略图→立即执行→调试窗口仍在”。










**2026-11-15 自动切换结果层清空修复（无探针 Release）**：用户截图确认此前版本仍会出现“图像保留、Blob 结果图形/文本/当前结果表清空”。沿 `ImageInputSource.AutoSwitchEnabled → ImageSourceProjectionBinding.AcceptEdit → DocumentSession.Changed → MainWindowDocumentHistory.RefreshChangedDocumentViews` 复核，根因是策略提交的文档变更通知先于显示留存租约接纳，观察者提前执行 `RefreshFormalPublishedResult/NotifyResultDisplayChanged`，使正式结果发布退役；图像像素随后被保留，所以出现上下两层不一致。已将策略提交窗口识别为 `IsAcceptingEdit`，在接纳窗口跳过结果发布退役和结果显示刷新；接纳完成后由 `LastAcceptedPreservedDisplay` 一次性保留当前结果发布。自动切换策略不再以配置起始索引判断显示留存，只有显式选图才改变显示游标。探针代码已清理。全量 Release 构建成功，0 个错误、1 个警告；Build payload SHA-256 `39EB44B0DE7488BCE730D7523C00697A3CC8B65D4CAD091F10501AC3AAD70304`，`SunEyeVision.UI.dll` `FCA7B78EF2C9F4040660346179F495BF66BE9FA69D3DE5EBB3C6CB92794D89AE`，`SunEyeVision.Tool.ImageSource.Runtime.dll` `B65D767274BB0397CCF3A66BB30F28851F24F3EAE90D80F2D5CF96F6D2CA6DDD`，`SunEyeVision.Tool.BlobAnalysis.Runtime.dll` `73F0C7980E24BD57F3549D947251935FADF46C1646C6FC32829676FF0F1C55E3`。ImageSource.Runtime 定向测试 39/45 通过，6 条 `Missing validation root` 为既有测试夹具初始化失败，与本次 UI 提交链无关；未将其计作本修复通过。人工验收：用该 Release 执行 ImageSource→Blob 一次，确认图像、Blob 图形、文本和当前结果表均存在；只切换“自动切换”开关，四者均保持；再执行一次确认策略仍生效；显式切换缩略图时才允许结果按新图刷新。




**2026-11-15 性能差异定性与设计对齐方案 V2（待 Codex 审阅）**：用户明确"要从设计上对齐 VM，执行耗时最优、又快又稳定"。实测重新定性：本方流程 300ms 中**算法仅 ~40ms（13%），框架开销 ~260ms（87%）**；VM 相反（算法 7.05ms/96%，框架 0.27ms/4%）。据此结论：**追平 VM 的主战场是消除每轮框架开销（模块常驻模型），不是优化算法常数**。原厂稳定机制已实证：`Program.cs:128-133` 启动期 `BeforeStartPart`（后台最高优先级线程）执行 `VmSolution.StartNewInstance()` 创建/接管算法 Server 实例——算法引擎启动即就绪、与 UI 解耦，点方案只加载方案，执行只发请求；本方 HALCON 延迟装载（`ReleasePayloadAuthority.cs:245-268`）使一次性成本隐式落在首次 `new HImage`（`ImageSourceSession.cs:195-199`），且受 OS 文件缓存状态影响（本机可用内存 2.9GB/15.8GB、Standby 2.5GB），故"时快时慢"（1107-3134ms vs 4ms）是**设计把确定性成本变成随机成本**，非环境问题。对齐路线 L1 预热（消首次随机）→ L2 执行链常驻化（引擎池化/会话复用/绑定物化缓存/快照按需，目标框架 260→80-120ms）→ L3 Blob 按需（38→≤15ms）→ L4 渲染差量；综合预期 300→约 100-130ms 且首次≈后续，仍约为 VM 的 15 倍（进程内 HALCON + 托管边界 + 快照隔离），完全追平需算法迁独立进程（单独立项）。方案文档 `docs/01-方案设计/2026/11/15/性能差异对比与优化总方案-20261115-173000.html`（V2，含 6 个待 Codex 审阅开放问题：快照按需端口消费矩阵、会话复用可行性、绑定缓存失效键、batch-capture 70ms 内部构成、预热挂点冲突、与 Codex 解码定性对齐）。**实施第一步必须先加执行链细粒度探针**定位 batch-run 内 160ms 分布，不得凭猜动常驻化。工作区另有 Codex 未提交改动（图像源缓存修复 `ImageSourceRunSequence.cs` +51 行 + 各层探针埋点）与 CodeBuddy 临时 `[DecodeSplit]` 探针待清理。

**2026-11-15 首次执行耗时临时探针（仅诊断，未构建/未运行）**：按用户要求不修改执行语义，新增环境变量 `SUNEYE_EXEC_TIMING_PROBE=1` 控制的分段埋点，覆盖正式运行批次捕获/批次执行/结果发布、绑定与设置物化、宿主输入准备、工具会话创建与执行、ImageSource 读取解码/图像帧捕获/输出、Blob HALCON 作用域初始化/图像复制/阈值分割。探针只输出 `[ExecTimingProbe]`，不参与状态、资源或结果决策；本批未构建、未运行，待用户下次实机复现后读取日志并删除临时探针。

**2026-11-15 图像源首次读取/解码/缓存生命周期修复（本批）**：按原厂证据 NC01/NC03/NC04 对照本方探针日志，确认首轮 3134ms 全部集中在 `new HImage(address)` 的本地解码；会话创建和 Blob/HALCON 初始化只占毫秒级。原厂的本地路径缓存记录挂在模块/节点生命周期，命中后复用已保存图像描述，不因游标、AutoPlay 或 `ClearImage` 直接释放像素缓存；`PathCache=0` 是参数默认值，不能把当前图像记录变成每轮临时对象。本方此前仅在 `PathCache>0` 时创建运行序列缓存，默认方案因此每次都重新进入解码入口，且没有文件变更指纹。已集中修复：所有本地图像源都在节点游标生命周期创建至少一个当前图像缓存；`PathCache` 仅增加保留记录数，缓存按路径+文件长度/最后写入时间校验，变更时淘汰旧资源；容量淘汰和节点/方案/配置退役仍由 `ImageSourceRunSequence.Release` 统一释放，游标选择、自动切换和 `ClearImage` 不清缓存。未改可见参数默认值，也未把预览缩略图缓存与运行图像缓存混用。下一步：正式 Release 构建；用户验收首轮/后续执行、自动切换、文件修改后重读及节点/方案关闭释放。

**2026-11-15 图像源缓存修复正式 Release 构建完成**：全量 `dotnet build SunEyeVision.slnx -c Release --no-restore -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GenerateDocumentationFile=false` 成功，0 个错误，5656 个存量警告（含既有 `log4net NU1902`）。载荷封签 `A9F116B64656E4DDC59F998453A12AB7753FD791DA498561EFD01D1149D53D64`；关键文件：`SunEyeVision.Tool.ImageSource.Runtime.dll` `1B6A6B1357B63730625BD66258D389B6995FBF853A16417660AF1B622AE541EF`、`SunEyeVision.Infrastructure.ImageSources.dll` `32BFD02D602B0CD50CFF76F6E4B9059477A8FCA3E31D0A4F906AF9D80B5B58DF`、`SunEyeVision.UI.dll` `C132CF42667F0C8DE294BA4545FC2E320B865BF8F63B3AE083F2208F8331301D`、`SunEyeVision.UI.exe` `DA129E29617D55F8F59ACB4D56148DB0511BAE14564481EF5F74E1269439CBCB`。本批未做实机运行，下一步用该 Release 验收首轮和后续执行的工具耗时、自动切换不清缓存、修改文件后重新解码，以及节点/方案关闭后资源释放。

**2026-11-15 公共执行链首次运行探针正式构建**：依据多工具首轮耗时差异，公共链新增环境变量开关 `SUNEYE_EXEC_TIMING_PROBE=1` 下的插件程序集解析/进程内首次使用标记，继续串联已有的会话创建、输入准备、工具执行、快照捕获和批次级发布耗时。全量 Release 构建成功，0 个错误，5749 个存量警告。载荷封签 `06502F5ABE1182B12678E54C576CD6FA69D5698992A43C83B38D5E77D64D88AE`；`SunEyeVision.Plugin.Runtime.dll` `0213D18BE7A34F283D6730B9302B2DB587F887448978C5579AB5ED0F2782DF6B`、`SunEyeVision.UI.dll` `B329FF3A909AF57EC0B5D82BCF197B7EDA51A255D4C35F2049551192F05679B6`、`SunEyeVision.UI.exe` `DA129E29617D55F8F59ACB4D56148DB0511BAE14564481EF5F74E1269439CBCB`。下一次启动需设置该环境变量，首次执行至少覆盖图像源和 Blob，再执行同一工具两次，日志将用于区分插件首次使用、会话、输入准备、HALCON/工具执行及结果捕获耗时。









**2026-11-15 耗时查看窗口独立生命周期修复**：用户复现关闭“耗时查看”窗口后方案也关闭。查看器原先作为 `Application.Current.MainWindow` 的 owned window 创建，存在错误的宿主生命周期耦合。已解除 Owner，改为独立居中、显示任务栏的只读窗口；关闭只清空查看器 DataContext 和 ItemsSource，不参与主窗口/方案关闭链。全量 Release 构建成功，0 个错误、366 个存量警告。载荷封签 `0C740CA7C68F01E5B07619BCF1410F81C33BA36CDBCA11C6BF38E6D8BB318B99`；`SunEyeVision.UI.dll` `680A21BBDF210608CD4D6C045E860A18F8CD4F0E3AD4088864EE813B67ED8CAD`；`SunEyeVision.UI.exe` `DA129E29617D55F8F59ACB4D56148DB0511BAE14564481EF5F74E1269439CBCB`。待用户人工确认关闭耗时窗口后方案仍保持打开。

**2026-11-15 公共执行链常驻化 Release 批次（当前有效）**：依据 VM 的服务端/ModuleProxy 常驻、启动预加载和执行请求复用证据，完成本方公共链第一阶段重构。`DocumentSession` 现在按方案会话缓存完整 `ExecutionPlan`（流程结构、节点身份、控制边和依赖图），命中时只校验当前工具声明，不再重复捕获 GraphState 和依赖图；计划只在节点配置/身份、连线、流程根或运行目录失效时退役。每轮仍重新捕获当前参数值、变量、宿主输入、图像租约和结果，避免把运行期状态冻结进计划。`WorkflowExecutionEngine` 改由方案会话持有并跨 `DocumentRunBatch` 复用，批次结束只清理运行态。节点快照缓存键增加当前配置对象身份，修复运行期当前值更新后旧快照被错误接纳的问题。执行定向测试 `SunEyeVision.Execution.Tests` 16/16 通过；图像源运行时套件未计入通过，之前的 `--no-build` 运行命中了旧产品封签并报 `SunEyeVision.Application.dll` SHA mismatch，非断言失败。全量 Release 构建 0 错误、5697 个存量警告；最终 `release-payload.json` SHA-256 `88F77081C1C8DD91AADD3CE7CE6447EFFFBE7C0EE9505D67F51361F79B0A921F`；`SunEyeVision.Application.dll` `17324F12C96F17BC6C0CEC2E71BAD901772A2B73AC13539631DDDDB96DAE01B9`；`SunEyeVision.Execution.dll` `00EA4187E919D64E37A6910B411C20B8D6ECA0D94419CC55A53D991BC01D7102`；`SunEyeVision.UI.dll` `CD5B0D8FEC02AC2BADD9B3F434D8553672A30CDE77567B3684CDC852F2FB0018`；`SunEyeVision.UI.exe` `DA129E29617D55F8F59ACB4D56148DB0511BAE14564481EF5F74E1269439CBCB`。待人工验收首次/后续执行、连续运行、取消、参数修改后执行、节点/方案切换和关闭释放；重点观察日志中的 `execution-plan-build-start/complete` 只出现于计划失效或首次建立，后续运行出现 `execution-plan-hit`，并确认结果数值、图形、文本、历史和资源所有权不变。

**2026-11-15 常驻执行计划人工复测结果**：最新日志 `C:\Users\Administrator\AppData\Local\SunEyeVision\Logs\2026\11\15\SunEyeVision_203730.txt` 已确认方案预热批次出现 `execution-plan-build-start/complete`，首次正式执行及之后 3 次均出现 `execution-plan-hit`。计划命中段约 4–6ms，但正式首轮 `workflow-snapshots=37ms`，说明当前仍会按当前配置实例重建每轮 `ExecutionWorkflowSnapshot`，本批完成的是图结构/依赖图复用，不是完整执行快照复用。首轮正式执行从 batch-capture 到 result-publish 约 183ms（44ms 捕获、ImageSource 18ms、Blob 78ms、workflow-engine 161ms、结果发布 9ms）；后续约 65ms、60ms、52ms。与上一版同类日志首轮约174ms相比，首轮没有确认改善，差异仍主要在 `engine-build-result=149ms`、Blob 首轮 78ms 和 ImageSource 首轮解码 11ms；计划命中已证明，但不能宣称首次耗时问题已解决。后续优化边界应继续拆分每轮结果构建/显示来源捕获和工具首轮资源处理，不能只扩大计划缓存。

**2026-11-15 结果构建与 Blob 首轮复用批次**：针对最新日志确认的 `execution-plan-hit` 但 `workflow-snapshots` 仍约37ms，已在 `ExecutionWorkflowPlan` 缓存已验证的 `ExecutionWorkflowSnapshot`。配置对象、节点身份和启用状态未变化时，运行轮次复用节点/依赖/控制边快照，只通过轻量 `WithDocumentRevision` 绑定当前运行代次；配置实例变化时才重新签发节点快照。运行变量、宿主输入、图像租约和结果仍每轮重新捕获，未跨轮复用。`SunEyeVision.Execution.Tests` 16/16 通过。全量 Release 构建 0 错误；最终载荷 SHA-256 `1642B5413DA39859E2482CA484BA72729327BD1844051DC00F70C069E8F3443E`；`SunEyeVision.Application.dll` `9686A1A593B896395FA39631B10BC9017F1C1F8B2F3F8DA6DEDE954060589993`；`SunEyeVision.Execution.dll` `C40E5E57044887DE4BBFF9BF9E373F6618396218AC7C02F483EF74F057FA679E`；`SunEyeVision.UI.dll` `EED974DF6DCF280713AB64F02E8281A76F643B4090172344E566C5DDD6370903`；`SunEyeVision.UI.exe` `DA129E29617D55F8F59ACB4D56148DB0511BAE14564481EF5F74E1269439CBCB`。待用户用该 Release 复测，重点观察后续 `workflow-snapshots` 是否明显下降以及参数/ROI修改后计划和快照是否按配置实例正确失效。

**2026-11-15 执行快照命中/结果构建细分探针 Release 批次**：增加 `execution-snapshot-hit:<workflowId>` / `execution-snapshot-rebuild:<workflowId>` 明确标记；`workflow-engine` 新增 `result-build-start`、`result-fallback-snapshots`、`result-display-source-begin/complete`、`result-aggregate-created`、`result-declared-capture`；Blob 新增灰度域、ROI/屏蔽域、候选数、保留数和结果投影阶段。全量 Release 构建在关闭 MSBuild 服务后成功，0 错误；`SunEyeVision.Execution.Tests` 16/16 通过。最终载荷 SHA-256 `DE2D953A2D13AB6149678A17C0C1ACBCF5588182FE8D5E473DCCBC90CA896BEB`；`SunEyeVision.Application.dll` `2F3FDFF69A8081D2A25BC1587D5BB3C0DD8556D5FBD8D4F8B7869476A06B0E46`；`SunEyeVision.Execution.dll` `820D284B47148DED6823B92280AACA6F10841AC4DF2B0272C01D71190C02DEE3`；`SunEyeVision.Tool.BlobAnalysis.Runtime.dll` `36F38F7706F0B56EB6C474B9B7D8D883A9DFA1191934BB529C0F12F7D010F536`；`SunEyeVision.UI.dll` `EED974DF6DCF280713AB64F02E8281A76F643B4090172344E566C5DDD6370903`；`SunEyeVision.UI.exe` `DA129E29617D55F8F59ACB4D56148DB0511BAE14564481EF5F74E1269439CBCB`。待人工复测，重点读取新阶段名确认首轮快照是 hit 还是 rebuild，并判断 engine-build-result 内显示来源捕获、结果聚合和声明输出保留的具体冷段。

**2026-11-15 最新执行快照/结果细分日志分析**：日志 `SunEyeVision_205325.txt` 已明确确认：预热批次 `execution-snapshot-rebuild`，首次正式执行和后续执行均为 `execution-snapshot-hit`；首次命中阶段耗时26ms但实际 `workflow-snapshots=1ms`，后续命中阶段约6ms且 `workflow-snapshots=0ms`，说明工作流快照复用已生效，首次剩余成本在命中前的当前声明/视图校验，不在快照构造。引擎新增细分还推翻了“engine-build-result=大结果构建”的旧判断：首轮 `result-build-start=152ms`，随后 `result-fallback-snapshots=1ms`、显示来源捕获0–1ms、结果聚合2ms、声明输出保留1ms，结果构建本身约4–5ms；其余时间发生在工具调度/执行完成前。首轮正式执行从 batch-capture 到 result-publish 约192ms，后续约68ms、43ms；相比上一版约210ms首轮有约18ms改善，但主要来自 Blob 首轮波动（本轮 Blob 99ms，上一轮117ms），不能把全部改善归因于快照复用。Blob 新探针显示首轮候选45、保留45，灰度统计11ms、逐Blob区域捕获19ms；后续灰度统计降至1–10ms、区域捕获5–13ms。当前下一刀应沿 Blob 首轮资源/灰度统计和调度等待继续定位，结果显示来源捕获已经不是主瓶颈。

**2026-11-15 生命周期有界计数探针 Release 批次**：新增 `RuntimeLifecycleProbe`，记录 batches、engines、sessions、resultOwners 的 active 数量；批次释放时输出 `[LifecycleProbe] batch-disposed ...`，用于少量重复执行确认运行态归还而不需要大方案压力。全量 Release 构建成功，0 错误；`SunEyeVision.Execution.Tests` 16/16 通过。最终载荷 SHA-256 `6FACB14CD06FB789413601377AC00CE5D1F0C737D6CA204E58A0422B452ADD39`；`SunEyeVision.Application.dll` `4E9ACBDA66A2284ABC182816DD42DE5DBF0AEB2E39F1ED48A34796EB22E04F1C`；`SunEyeVision.Execution.dll` `71C9EAB7C975ABC2A60F29339E2255DB527B9542000530BA195A5914E9490E78`；`SunEyeVision.UI.dll` `40DE5ABD46257E5BC30A8083DE0E65955DBE6A4775E9D169C61940B147F3BF62`；`SunEyeVision.UI.exe` `DA129E29617D55F8F59ACB4D56148DB0511BAE14564481EF5F74E1269439CBCB`。待人工用少量重复执行、取消和关闭验收生命周期计数是否回到 `batches=0/engines=0/sessions=0/resultOwners=0`。

**2026-11-15 生命周期计数探针人工复测结果**：最新日志 `SunEyeVision_210802.txt` 中每次 `batch-disposed` 都是 `batches=0/engines=0/sessions=0/resultOwners=0`（预热批次）或 `batches=0/engines=0/sessions=0/resultOwners=5`（正式结果已发布后），执行批次、引擎和工具 Session 没有递增；5 个 result owner 在三轮执行中保持稳定，说明当前结果发布租约被工作区持有，没有按轮累积。首轮正式执行约203ms，后续约66ms、53ms；首轮 Blob 106ms，结果构建分段仍约4ms。当前日志在用户关闭前没有记录方案关闭/主窗口退出后的最终 `resultOwners=0`，因此只能确认运行态有界和结果发布数量稳定，不能把进程退出当作关闭释放证据；下一步需在方案/主窗口最终释放路径补一次 LifecycleProbe 快照，验证关闭态归零。

**2026-11-15 工具执行最小负载/Blob声明缓存 Release 批次**：生命周期复测确认 batches/engines/sessions 每轮归零，resultOwners 稳定持有当前正式结果。按安全边界把 Blob 工具声明 schema 改为进程级只读缓存，避免每次 `ExecuteAsync` 重建 `BlobTool.Describe()`；HALCON 执行作用域、临时图像/区域和输出资源仍按本轮创建与释放，因为作用域包含原线程和线程局部系统状态，不能跨轮持有。全量 Release 构建 0 错误，`SunEyeVision.Execution.Tests` 16/16 通过。最终载荷 SHA-256 `349EC08401B38669A195B8CC2BC66AEC0A0B1B170FC30B01C838F2B65393797B`；`SunEyeVision.Tool.BlobAnalysis.Runtime.dll` `BC1A019769151F2D85A5513512EB53477FAD70E8D6191B032DE6ABF78E440A58`；`SunEyeVision.Application.dll` `4E9ACBDA66A2284ABC182816DD42DE5DBF0AEB2E39F1ED48A34796EB22E04F1C`；`SunEyeVision.UI.dll` `40DE5ABD46257E5BC30A8083DE0E65955DBE6A4775E9D169C61940B147F3BF62`；`SunEyeVision.UI.exe` `DA129E29617D55F8F59ACB4D56148DB0511BAE14564481EF5F74E1269439CBCB`。后续人工验收继续观察生命周期计数和 Blob 首轮阶段，不能把线程绑定的 HALCON 作用域强行跨轮复用。

**2026-11-15 最新生命周期复测**：日志 `SunEyeVision_212413.txt` 显示预热批次释放后 `batches=0/engines=0/sessions=0/resultOwners=0`；正式执行三轮释放后均为 `batches=0/engines=0/sessions=0/resultOwners=5`，运行态三类计数稳定归零，5 个 owner 是当前正式结果发布持有量，没有按轮递增。首次执行仍未改善，首轮约207ms，后续约约67ms、54ms；首轮 Blob 128ms（逐 Blob 区域捕获28ms、灰度统计10ms、候选提取19ms），workflow-engine 207ms，其中结果构建前等待191ms；后续 Blob 45/37ms、引擎58/51ms。执行计划和快照均命中，首轮 `workflow-snapshots=1ms`，但命中校验仍26ms。关闭后日志没有出现 `resultOwners=0` 的最终释放快照，故只能确认运行态有界和结果 owner 稳定，不能确认关闭路径最终归零；首轮冷启动问题仍在 Blob 首轮处理和工具调度，不是执行计划/结果构建。

**2026-11-15 Blob首轮算子预热与退出资源计数**：最新日志 `SunEyeVision_212413.txt` 将首轮差异定位到 Blob `candidates-extract=19ms`、逐 Blob 区域捕获约28ms，后续分别为4–9ms和1–2ms；`halcon-scope-init=0`，执行计划/快照均已命中。按该证据扩展启动预热，实际触发 `Connection/SelectObj/AreaCenter/SmallestRectangle/Circularity/Rectangularity/Contlength/GrayHisto/Intensity` 算子，避免把首轮冷路径留给正式执行；应用退出在方案、插件和结果消费者释放后记录 `application-exit` 最终计数。全量 Release 构建成功，0错误、既有警告；载荷封签 `8FE41912AFE2EC45783014743770A5EDD0E13C5437884B860420FDB1B0B01188`。关键文件：`SunEyeVision.UI.dll` `5565691E21A2238A19F1F63760C6B236FD432708577219F76B7DF014240A3164`，`SunEyeVision.HalAdapter.Runtime.dll` `D1EDB4F2E037DBE61B60D258BA70CF9D820A8C4EF76EFDDB36BE77348069477A`，`SunEyeVision.Tool.BlobAnalysis.Runtime.dll` `BC1A019769151F2D85A5513512EB53477FAD70E8D6191B032DE6ABF78E440A58`，`SunEyeVision.UI.exe` `DA129E29617D55F8F59ACB4D56148DB0511BAE14564481EF5F74E1269439CBCB`。执行测试16/16通过；Blob定向测试未能作为本批通过依据，因其产品运行时SHA基线仍指向旧载荷，失败为测试宿主装配/封签不匹配，不是断言失败。待用户用新Release复测首轮Blob分段及关闭日志中的`application-exit`计数。

**2026-11-15 移除无证据算子预热**：依据用户要求撤销 Blob `Connection/SelectObj/GrayHisto/Intensity` 等算子级预热，同时移除 ImageSource 图像管线模拟预热；工具启动钩子只保留 `HalconRuntimeWarmup.EnsureInitialized()` 的公共进程上下文初始化。退出阶段 `application-exit` 生命周期计数保留。全量 Release 构建成功，0错误、5654个既有警告；载荷封签 `E5F93DF33EF10EC9CB18D4DBE8334437146D192F7F1129B33F1953742CADF4C7`。关键文件：`SunEyeVision.HalAdapter.Runtime.dll` `0FC0827FD80E4F83B180CDAD6884AD01215FD21867C10EC1C6952F2EB15C08EB`，`SunEyeVision.Tool.BlobAnalysis.Runtime.dll` `D06C56D4EEF67AA08F63D3469FE858277AEF8D16E7A239BC68FF370E6E64425E`，`SunEyeVision.Tool.ImageSource.Runtime.dll` `4CD1335BFC9F566145C7E98E6D4A08E1873EFDD0AA6F9A5E1D184D985C8017CD`，`SunEyeVision.UI.dll` `5565691E21A2238A19F1F63760C6B236FD432708577219F76B7DF014240A3164`，`SunEyeVision.UI.exe` `DA129E29617D55F8F59ACB4D56148DB0511BAE14564481EF5F74E1269439CBCB`。下一次性能复测应比较启动 `Runtime.Warmup` 是否下降，以及首次 Blob 差异是否仍存在；若仍存在，继续测量托管资源转换和结果所有权链，不再增加算子预热。

**2026-11-15 启动/执行链完整差异优化方案文档**：新增现行文档 `docs/09-现行文档/VM与SunEyeVision启动执行链差异对比.html`，按 `exe→启动页→欢迎页→方案加载→执行→结果发布→关闭` 完整对照 VM 与本方链路。文档以红色 P0 标出独立 Server/ModuleProxy 与单进程 UI、常驻模块与执行批次、请求式执行与每轮快照调度三项根本差异；橙色 P1 标出方案加载、结果资源、ROI/图像转换和关闭释放差异；同时给出 A0-A5 分阶段优化方案、身份/失效合同、资源边界、验收矩阵和禁止事项。当前方案明确：只保留框架公共初始化，不恢复算子/图像/ROI模拟预热，不以删除执行隔离换性能。

**2026-11-15 执行核心与拓扑驱动对比补齐**：在 `VM与SunEyeVision启动执行链差异对比.html` 中新增目标 Run 细化链、执行核心逐步对比表和拓扑驱动执行引擎对比。明确拓扑计划编译、依赖表示、就绪队列、分支并行、取消传播、结果提交和拓扑失效规则必须作为独立核心合同对标；目标是结构变化时编译一次，Run 只复制轻量状态并处理真实输入。文档同步补充软件核心设计合同（进程边界、生命周期、所有权、身份、并发、插件、持久化、结果、错误恢复和关闭）。

**2026-11-15 重构目标升级为产品级架构对齐**：用户明确：本次重构的原因是已经获得 VM 产品级架构证据，目标不是在旧自研单进程实现上做最小改动优化，而是按产品级职责边界重建最合理的启动、拓扑执行、模块常驻、资源工作区、结果发布和关闭生命周期。后续局部缓存/预热/短路只能作为迁移期间临时措施，最终路线以独立常驻执行服务、编译期拓扑计划、常驻模块/工具工作区、请求式 Run、结果订阅和统一释放为准；旧自研实现只保留为行为基线，不再作为最终架构约束。

**2026-11-15 ExecutionServer重构实施前置调整**：用户要求先完成 VM 原厂执行引擎完整逆向，再实施 ExecutionServer、常驻拓扑计划、RunRequest 和结果订阅。当前已建立产品级目标设计文档，但尚未开始执行代码改造；新增取证门槛覆盖 Server/ModuleProxy 启动与关闭、Solution/Procedure/Module/Port/Connection 生命周期、拓扑编译与调度、输入/ROI/变量传播、模块复用、取消异常、结果提交/订阅和最终释放。取证收口前禁止根据本方队列反推 VM 内部、禁止先造接口再补语义、禁止长期保留新旧双轨生产执行链。

**2026-11-15 原厂执行引擎取证批次（当前有效）**：用户要求先不实施，先完整逆向 VM 执行引擎，补齐拓扑调度、数据传播、结果提交和关闭生命周期证据，之后由用户审核方案再决定是否实施 ExecutionServer。当前只读复用既有反编译和证据页：已确认流程 Run 入口、全局 Run 到 native 边界、流程级线程/CPU 策略、可重入与模块结果缓冲合同、ExecuteCount 结果回流、RenderDataCenter 三仓交换及显示层关闭清理。尚未确认 VM 私有拓扑编译/调度队列、端口数据传输所有权、结果聚合提交、取消异常和 Server/Proxy/模块退役顺序；不得据本方 GraphExecutor 反推。对应目标设计已补“执行前原厂逆向门槛”和“当前已闭合证据/未闭合项”，本批不改产品代码、不构建、不启动 ExecutionServer。

**2026-11-15 调度模型前提修正**：用户指出不能先入为主地把原厂执行引擎假定为拓扑调度。本批取证将“拓扑/数据流驱动、事件/触发驱动、过程脚本驱动、服务内部混合模型”并列为待证伪候选；现有证据只确认流程/模块/端口/触发配置、Run 入口、ServerSDK 运行策略与异步结果回流，未确认私有调度模型。设计文档已补候选模型矩阵和取证顺序；在模型证据闭合前不定稿 `TopologyScheduler`，不实施 ExecutionServer。

**2026-11-15 原厂调度证据增量**：继续静态取证发现，全局脚本 `StartOnce` 将等待编译/初始化与 `CodeRun` 放入 `Task.Run`，任务提交后立即返回；全局触发还存在 `Execute_Procedure`、`Execute_Module`、`Execute_Module_Action` 命令结构，光源触发把输入IO、边沿信号和目标流程写入模块参数。由此当前更稳妥的事实模型是“常驻服务 + 多种 Run/Trigger 入口 + 服务异步执行 + 分代结果回流”，不能把原厂内部直接定性为拓扑调度。设计文档已补最新判断；仍不实施，继续追 `CodeRun`/Server/Proxy/native 的内部调度、数据传播、结果提交和关闭调用闭包。

**2026-11-15 图像源/结果/显示联动取证增量**：补查原厂 `ImageListPanelBase`、`DisplayImageListDecorator`、`ModuleDisplayDecorator`、`ModuleResultView`。已确认图像源缩略图切换会写 `CurrentImagePath`、通过 `RunCheck` 调用异步 `VmProcedure.Run`，完成回调再刷新当前路径；模块显示图像选择会切换输出过滤器与 ValueChanged 订阅并同步 RenderDataCenter；结果回调按 `ExecuteCount` 更新选中图像、图形、数据列表和结果树；当前结果列表与历史结果查询分层，历史查询显式 Release。结果行选中到具体图形高亮、输入批次与 ExecuteCount 的最终闭包仍未确认。本批继续只读，不实施。

**2026-11-15 UI边界修正**：用户明确指出“模块结果”和“当前结果”是两个独立 UI 更新链，不能混用。已在执行引擎设计文档中拆分：模块结果负责图像/图形/文本/结果树/显示来源；当前结果负责结果数据区域的当前执行代次列表；历史结果另有分页查询和释放。后续取证必须分别追三条链及其与图像源缩略图、ExecuteCount、结果行选中和图形高亮的交叉关系；未闭合前不合并成统一 ResultStore 结论。

**2026-11-15 下方三 Tab 取证增量**：已补查 `ModuleResultView.xaml` 与代码。当前结果 Tab 绑定 `ModuleCurrentResultList`，切入时刷新当前数据，行选中进入 `m_ResultDataGrid_SelectionChanged`，按当前 `ExecuteCount` 重读显示对象、清图形、重绘并调用 `SetRectHighLight`；历史结果 Tab 绑定 `ModuleDisplayInfoList`，通过 `QueryModuleHistoryResult` 分页读取并显式 `ReleaseModuleHistoryResult`，清空还会调用 `ClearModuleHistoryResult`；帮助 Tab 绑定 `HelperContent`，按模块类型 `_HELP` 生成，模块/语言切换时刷新，不触发执行和结果查询。三者共用模块装饰器但更新入口、状态和清理边界独立，不能合并成统一清空逻辑或统一结果状态。本批仍不实施。

**2026-11-15 方案收口批次**：已将目标链路、目标 Run、图像源输入、模块结果视图、当前结果 Tab、历史结果 Tab、帮助 Tab、结果代次和关闭边界统一到同一份现行设计。执行内部采用中性 `ExecutionCoordinator`，不预设原厂拓扑；底层调度、数据传播和退役闭包仍按原厂证据绑定。当前文档已可供用户审核；本阶段不实施、不构建，等待方案审核后再进入重构。

**2026-11-15 现行文档合并完成**：已将启动执行链差异的现行内容整合进 `docs/09-现行文档/执行引擎产品级架构重构设计.html`，主方案现在统一包含原厂证据、VM/当前/目标对照、启动/方案/Run/结果/关闭链、四类 UI 投影和目标执行引擎。`VM与SunEyeVision启动执行链差异对比.html` 已改为摘要入口，仅导航到唯一现行方案并保留简要对照，不再维护第二套目标描述。主方案中的拓扑/结构计划已标为候选内部实现，不再作为原厂事实前提。本批无产品代码实施。

**2026-11-15 ExecutionServer 首批代码落地**：在基线提交 `66b577d21` 后开始重构。新增 `src/Execution/ExecutionServer.cs`、`ExecutionCoordinator.cs`、`SolutionRuntime.cs`、`ResultStore.cs`；`DocumentRunBatch` 的正式和连续运行统一通过 `RunRequest -> ExecutionCoordinator -> ExecutionServer` 接纳，`DocumentSession` 持有常驻 ExecutionServer/SolutionRuntime/ResultStore，并在方案关闭时退役。现有 WorkflowExecutionEngine 作为内部执行适配器保留，未改算法和 UI 结果语义。Application Release 构建通过，0 错误、9 个存量警告；用户负责实机测试。

**2026-11-15 ExecutionServer 首批重构落地**：在保持现有算法和 UI 行为不变的前提下，新增 `ExecutionServer`、`ExecutionCoordinator`、`RunRequest`、`SolutionRuntime` 与 `ResultStore<T>`，将正式运行和连续运行统一收口到 `RunRequest → ExecutionCoordinator → ExecutionServer`，方案会话统一持有执行服务、方案运行身份和结果存储，并在关闭时按执行服务→结果存储→方案运行身份顺序退役。执行服务采用受保护的接纳门，关闭后不再接受新请求，等待活动请求归零。全量 Release 构建成功，0 个错误、453 个存量警告，载荷封签 `940C441B424B434B880B4B1E75DD3AE71818F8A635E29D2C9F78CA97723DB959`。本批未运行自动化测试，待用户直接验收 Release 运行与关闭生命周期；未宣称内部旧调度器已全部替换，当前由新执行服务统一托管入口。

**2026-11-15 E1 ExecutionServer 生命周期探针**：为 `ExecutionServer` 接入 `RuntimeLifecycleProbe`，新增 `executionServers`、`executionRequests` 计数，并记录 `execution-server-created`、`run-request-accepted`、`run-request-completed`、`run-request-cancelled`、`run-request-faulted`、`run-request-retired`、`execution-server-retired`。执行服务接纳门与退役等待保持不变；批次在使用临时服务的构造路径上补齐所有权释放，方案共享服务仍由 `DocumentSession` 统一退役。全量 Release 构建成功，0 个错误、483 个存量警告；未运行自动化测试，待用户人工验证正式/连续/取消/关闭路径，并检查日志计数归零。

**2026-11-15 E2 常驻执行计划身份接入**：将方案级结构计划身份接入 `ExecutionServer`：`DocumentSession.GetOrBuildExecutionPlan` 只有在服务端 resident plan key/generation 命中时才复用，首次或结构变更时发布新身份；方案目录退役、图结构提交和会话关闭会主动失效该身份。现有 `RuntimeDirectorySnapshot` 已负责定义缓存和可复用工具会话，本批未改变算法、工具会话实现或 UI。全量 Release 构建成功，0 个错误、453 个存量警告；载荷封签 `1BE41EBA1F49FC95720470F90B683D861E005B0FDBE0333E8A36302F5E40267B`。E2 尚未完全闭口，下一步需把模块会话命中/创建/退役证据与结果提交链继续接到服务级合同；未运行自动化测试。


**2026-11-16 E2 常驻计划、模块会话和结果提交收口**：为 `RuntimeDirectorySnapshot` 增加模块定义命中/创建、可复用会话命中/创建/释放/退役日志；`DocumentSession` 为每个节点维护当前结果版本，将执行结果提交到方案级 `ResultStore`，节点替换、结构失效、依赖结果退役和方案关闭同步移除旧版本。结果提交复用现有 `DeclaredOutputSnapshot`，未新增第二套结果模型。全量 Release 构建成功，0 个错误、250 个存量警告；载荷封签 `3669715009DEDEC348446E3CF7A312A432E63DFC72A8C93EC6084FAFA61208F2`。未运行自动化测试；后续仅需用桌面技能和日志探针验证首次/后续 Run、连续运行、取消和关闭，再进入 E3 四类结果 UI 投影接线。

**2026-11-16 E3 结果版本事件合同启动**：`ResultStore<T>` 新增 Published/Retired 事件，当前节点结果版本发布和退役可以被结果 UI 投影订阅；不改变现有模块结果、当前结果、历史结果和帮助控件的视觉行为。Agent Desktop 已启动 Release 并完成真实 E2 Run：resident plan 发布、RunRequest 接纳/完成/退役、ImageLoad/BlobAnalysis 会话创建/释放、两个结果版本发布、batch/resultOwner 计数归零均有日志。全量 Release 构建成功，0 个错误、5753 个存量警告；载荷封签 `5ADC2BC2271332388A83FC09DE9ED51D578B8DD1F3779C9B5056F40C03412666`。下一步继续把四类结果 UI 投影接到该版本事件，不运行自动化测试。

**2026-11-16 Agent Desktop 测试闭环脚本固化与 E3 版本事件接线**：新增 `scripts/verification/Invoke-SunEyeVisionAgentDesktop.ps1`，固化 Release 启动、打开最近方案、Run、RunTwice、Snapshot、ReadLog、Close 和 E2Smoke 命令流程；后续测试按动作参数调用，不再重复拼接 Agent Desktop 命令。E3 新增 `PublishedResultVersion` 和 `DocumentSession.ResultVersionAvailable`，结果工作区可按结果版本事件刷新，画布继续使用运行状态事件。UI Release 构建成功，0 个错误、359 个存量警告；载荷封签 `BFCCD0941997CA85C14E5D8358481FC77BD621DB678931EAC1AF1E371446F812`。尚未完成四类 UI 的最终统一消费和 E4/E5，目标保持 active。

**2026-11-16 E3 Agent Desktop 固定脚本烟测**：修正 `Invoke-SunEyeVisionAgentDesktop.ps1` 的启动路径和无窗口检测，并用脚本完成最新 Release 的启动→打开方案→两次 Run→关闭。日志证明首次批捕获 62ms、后续 10ms；首次 workflow-engine 209ms、后续 44ms；首次/后续结果版本均发布并旧版本退役；模块会话首次 created、后续 hit；两次请求均 completed/retired，batch 和 executionRequests 归零。ResultVersion 事件代码已编译通过。全量 Release 构建成功，0 错误、5753 个存量警告；载荷封签 `83AEC8B3EA0F1047AAD16C9235DD1770F06228D0D839A9AD023674E8CE63E15D`。E3 仍需完成四类 UI 的最终独立消费审查，随后进入 E4。

**2026-11-16 Agent Desktop 验证脚本迭代与 E4 收口证据**：按测试需要更新 `scripts/verification/Invoke-SunEyeVisionAgentDesktop.ps1`。脚本现在动态选择最新生命周期日志，递归识别 `ContinuousRunBtn`，只在观察到“停止”态后发送停止点击，并提供 `Assert-LifecycleDrained` 检查 `executionRequests=0`、`resultOwners=0` 和 `execution-server-retired/application-exit`。使用 Agent Desktop 实际连续运行后关闭 Release，最新日志确认连续请求可持续生成，关闭时 `resident-plan-invalidated`、`execution-server-retired`、`resultOwners=0`、`executionRequests=0`、`application-exit` 均出现；进程已由 `close-app` 验证退出。脚本语法检查通过。该批只改验证脚本，没有改变产品运行语义；E4 的取消按钮人工路径和 E3 四类结果 UI 全量验收仍开放。

**2026-11-16 E3 结果选择高亮边界修正**：当前结果表与图形高亮曾把 `IResultPublication.IsCurrent()` 当作唯一有效条件；编辑后执行域退役会让该值为 false，但当前工作区仍持有最近一次未退役完整结果，导致行选择不能驱动图形高亮。新增 `MainWindowViewModel.CanDisplayResultPublication`，高亮链按“未退役且执行域当前，或当前工作区仍持有完整保留快照”判断；不改变正式执行、节点/方案切换的清理边界。全量 Release 构建成功，0 错误，载荷 `2C65FB0C3A30B73BFD3BFC602F4A540AE1608BE7DC05779E3DCF1B552256ABB0`。仍需 Agent Desktop 实机确认编辑后当前结果行选择与图形高亮联动。

**2026-11-16 VM 快照语义补证**：针对“原厂是否也大量使用快照”的疑问，补查 `docs/architecture-recovery/result-store-ownership.resources/VMControls.WPF.DataForUI.RenderDataCenter.decompiled.cs`、`render-bridge.resources/VMControls.WPF.RenderControlBase.decompiled.cs` 及对应 CIL 证据。原件身份为 `VMControls.WPF.dll` SHA256 `99ffa401c8784472913ad43813d68a8a5577890c00e149506e3e5664fa61c97d`、MVID `d144317f-3992-4275-9b0f-13fb6163e07d`。已确认 VM 的显示结果层是 display/buffer/spare 三仓、`BeforeExchange/ExchangeBuffer` 和 `ExecuteCount` 分代筛选；回调任务稍后读取当前仓，不是在提交时复制一张完整 `ImageData` 快照。`DeInit` 清三仓和计数，但不等同所有外部消费者/迟到任务已排空。结论：VM 确有分代缓冲和结果代次，但没有证据证明它采用我们当前多层 `ExecutionWorkflowSnapshot`/`DocumentRunBatch`/显示快照的同构设计；Server 内部输入冻结和调度细节仍标“未确认”，不能据 UI 证据推断。

**2026-11-16 E4 活动请求取消验证**：验证脚本新增 `E4Cancel`。为避免普通停止落在连续轮次之间，脚本通过 Agent Desktop 异步发出启动点击，再立即发送停止点击；最新 Release 日志已观察到 `run-request-cancelled`，随后 `run-request-retired`、`batch-disposed`，关闭时 `execution-server-retired`、`resultOwners=0`、`executionRequests=0`、`application-exit` 均成立。之前未命中取消事件的停止记录保留为“轮次间停止”，不冒充活动请求取消证据。

**2026-11-16 E4 取消后续运行复验**：在 Agent Desktop 通过 `E4Cancel` 命中活动连续请求取消后，沿同一方案再次执行单次 Run；日志显示 `mode=formal` 请求完成、`流程1：Success`、`batch-disposed`，随后关闭 Release 资源归零。说明取消只终止当前请求，不破坏常驻方案计划、模块会话和下一次 Run。脚本同步修正：E4 入口在主界面不重复打开最近方案；异步启动点击用于稳定命中活动取消；最近日志选择保持动态。

**2026-11-16 E3 结果 UI Tab Agent Desktop 验证**：验证脚本新增 `E3UiSmoke`，启动/打开方案/执行后自动处理图像源区域折叠，并通过 Agent Desktop 逐一定位并切换当前结果、历史结果、帮助三个真实 Tab；动作成功，随后关闭 Release 资源归零。脚本同时增加启动等待、窗口 HWND 竞态重取和主界面重复打开方案保护。该证据确认三类 UI 入口存在且切换不触发执行请求；当前结果行到具体图形高亮仍需在可见数据行上补一次动作证据。


**2026-11-16 E3 当前结果行高亮收口**：沿 Agent Desktop 控件树定位 `CurrentResultTab`、当前结果 DataGrid 行和物理边界，补齐结果表、结果投影和结果树内部残留的 `publication.IsCurrent()` 门禁，统一按“未退役且仍由当前工作区持有”继续投影。用户确认当前结果行可以驱动图形高亮；截图颜色不作为唯一判据。全量 Release 构建通过，`SunEyeVision.UI.exe` SHA-256 `6196E909A5EA34147B7D2A6A080982499FF8399CF703F11EC21C1581E8A4CDBB`。新增原厂独立对照脚本 `scripts/verification/Invoke-VisionMasterAgentDesktop.ps1`，仅在必要 UI 取证时启动 VisionMaster。

**2026-11-16 E4 方案切换动作失败证据**：在连续请求活动期间通过 Agent Desktop 进入“打开方案”，没有形成 `solution-open`、`resident-plan-invalidated` 和新会话安装闭包；窗口随后退出，日志出现 `application-exit batches=1/engines=0/resultOwners=6/executionRequests=0`，并记录“流程或脚本仍在运行或清理，方案保持打开”。该动作按失败证据保留，E4 方案切换和应用退出排空不能计作通过。期间弹出的 `D:\MyWork\Rea逆向\tests\Blob.NativeRuntimeChecks.exe` 属于外部测试进程，已结束，不纳入 SunEyeVision 产品结论。

**2026-11-16 Release 启动资源流污染定位与修复**：用户实机出现 `SunEyeVision.UI.exe` / `dotnet.exe` 的 `0xe0434352` 弹窗。直接启动 Release 捕获到 `App.xaml -> ResourceDictionary.Source -> EndOfStreamException`；对程序集资源逐项用 `ResourceReader` 取证，确认 `SunEyeVision.Plugin.Wpf.g.resources` 为 12 字节损坏头，其他 UI/工具资源正常。根因是共享 `build_temp\obj\SunEyeVision.Plugin.Wpf*` 中间产物污染并被 `--no-restore` 增量复用，不是执行链逻辑。清理 Plugin.Wpf/UI 生成缓存、执行一次还原后按正式全量 Release 命令重建成功（0 错误，5685 个存量警告）；新资源集长度 5,300,328 字节、2048 项可读，`SunEyeVision.UI.dll` 直接启动存活验证通过。载荷：`9A912FF010BFB173021428796995DFBE1966A635545859F53A0CCCE654C65EDC`；UI exe：`6196E909A5EA34147B7D2A6A080982499FF8399CF703F11EC21C1581E8A4CDBB`；Plugin.Wpf：`1EDD6F4581A9A1F8122D1274AEA9F33EDF5374436B0BA7786BE3F867D120ECEB`。本次不把测试进程异常计入产品故障；后续 Release 构建需先确认共享 WPF 资源头完整，禁止把测试输出回写正式目录。

**2026-11-16 Agent Desktop 验证根隔离**：正式 Release 资源修复后，Agent Desktop 直接启动仍弹“启动失败”；取证确认当前受控宿主身份 `CodexSandboxOffline` 对 `%LocalAppData%\SunEyeVision` 仅有读取权限，`ApplicationDataPaths.EnsureDirectories` 的写入探针因此失败，属于验证宿主权限边界，不是产品载荷损坏。创建带 `.suneye-startup-test` 标记的 `.agent-desktop-startup-test` 隔离根并复制 `11111.solution` 后，同一 Release 主窗口正常出现。`Invoke-SunEyeVisionAgentDesktop.ps1` 已默认使用隔离根；Agent Desktop `launch` 在该宿主因 lease ACL 被拒时回退为直接启动隔离进程，后续 UI 操作仍全部通过 Agent Desktop。生产 AppData 未再被测试写入。

**2026-11-16 E4 关闭入口修正**：验证脚本 `Close` 不再调用 Agent Desktop `close-app`（该入口可能直接触发进程退出而绕过 WPF `MainWindow.OnClosing`），改为从真实控件树定位主窗口 `✕` 关闭按钮并点击，再检查生命周期归零。脚本已通过 Windows PowerShell 解析/ReadLog 启动验证；待 Agent Desktop lease ACL 修复后复跑真实关闭链。

**2026-11-16 Agent Desktop lease ACL 复核**：通过 session start、快照和状态目录 DACL 逐项取证，确认 snapshot 可恢复，但 click 在创建动作 lease 时仍报 `lease_directory_untrusted`；更换 session、隔离根和 Administrator 状态根均未能完成 click。该阻断属于 Agent Desktop 宿主权限/lease 实现，不是 SunEyeVision 运行时；验证脚本和产品代码保持可构建状态，暂不把它误判为 E4 失败。
**2026-11-16 Agent Desktop 官方用法校准**：按 `vercel-labs/agent-desktop` 官方 README 与本机 1.3.1 内置 `desktop`/`agent-desktop-windows` 技能核对验证脚本。官方要求每次交互遵循“最新 snapshot → 使用该 snapshot 的完整 ref → 重新读取验证”，Windows 语义 UIA 默认 headless，连续多步应复用同一 session；交互租约是排他的，不能通过并发进程或放宽 ACL 绕过。已修正 `scripts/verification/Invoke-SunEyeVisionAgentDesktop.ps1`：每次脚本运行创建并结束独立 session，连续运行首击与停止点击改为同一进程串行，不再用 `Start-Process` 异步抢租约；等待改用 Agent Desktop `wait`。`agent-desktop.cmd` 改用新建且当前用户拥有的 `.agent-desktop-state-clean`，旧状态目录不动。验证：新目录 `status`/`snapshot` 成功，当前 SunEyeVision 窗口可被 UIA 完整读取；语义 `click` 仍被 Agent Desktop 自身拒绝为 `lease_directory_untrusted`，原因是本机 CodexSandboxOffline 令牌不含 Administrators，而二进制为 session/liveness 子目录写入 SYSTEM/Administrators ACL。该失败属于工具交互租约环境，不归因于产品 UI；按官方规则不通过改 ACL、并发进程或坐标输入绕过，待使用同一用户新建无外部租约的 Agent Desktop 运行环境后继续 E3/E4 交互验证。

**2026-11-16 E3/E5 静态收口复核**：按当前源码重新核对四类结果 UI：`ResultWorkspaceShell` 分开持有模块结果、当前结果、历史集合和帮助内容；`ImageResultControl` 分别绑定 `SelectedNodeDataAnalysisControl`、`ResultHistory`、`ResultHelpContent` 与 `ResultTreeRoots`；`MainWindowDocumentHistory` 独立订阅 `ResultVersionAvailable`/历史刷新。当前结果行高亮仍由独立选择事件驱动，不触发执行。同步修订 `docs/09-现行文档/执行引擎产品级架构重构设计.html` 中过期的“代码未开始”和旧 Release 封签表述。Release 目录时间戳与当前源码一致（UI 载荷 `SunEyeVision.UI.exe=6196E909A5EA34147B7D2A6A080982499FF8399CF703F11EC21C1581E8A4CDBB`、`SunEyeVision.UI.dll=98BDEBDC75C884347A32AC112F5DAE236D6B25913A01E060741587DA5921DD05`），未因脚本/文档改动重复构建；E3/E4 仍只缺 Agent Desktop click 的实机证据。

**2026-11-16 Agent Desktop 租约复核**：按官方规则执行 `session gc --ended`，删除全部结束 session 后重新创建全新 `.agent-desktop-state-clean`，仍能 `status`/`snapshot`，但首次语义 `click` 仍返回 `lease_directory_untrusted (os error 5)`。因此问题不是旧 session、并发 Agent Desktop 进程或过期 ref；当前令牌环境在二进制创建 session/liveness ACL 后仍不能取得交互租约。未采用官方明确禁止的 ACL 放宽、坐标点击或并发绕过。

**2026-11-16 E4 生命周期日志复核**：直接分析最新已有 Release 日志 `SunEyeVision_020045.txt` 与 `SunEyeVision_020320.txt`。02:02:50 的完整关闭链已形成强证据：连续运行期间多次 `resident-plan-hit`、`module-session-hit`、独立 `run-request` 和结果版本递增；关闭阶段依次记录 `resident-plan-invalidated`、`execution-server-retired`、`module-sessions-retired count=2`，最终 `application-exit batches=0/engines=0/sessions=0/resultOwners=0/executionServers=0/executionRequests=0`。02:06:29 的 `application-exit ... resultOwners=6` 是旧关闭入口/旧脚本样本，且日志没有当前主窗口 `solution-transition-*` 诊断，单独登记为历史失败样本，不覆盖已验证的主窗口排空链；当前脚本已改为点击主窗口关闭按钮并串行等待。E4 的代码闭包与成功日志证据已具备，剩余仅需租约恢复后的 Agent Desktop 主窗口实机复验。

**2026-11-16 Release 临时探针清理批次**：删除 `RuntimeExecutionTimingProbe` 及其在执行引擎、批捕获、工具调用、方案打开和结果发布路径中的生产调用；保留 `RuntimeLifecycleProbe` 计数和阈值型 `PerfProbe`。源码检索已确认不再存在 `RuntimeExecutionTimingProbe`、`ExecutionTimingProbe`、`ExecTimingProbe` 或 `TEMP-PROBE`。重建第一次已进入编译并确认无探针相关 C# 错误，但正式 Release 复制阶段被正在运行的 `SunEyeVision.UI.exe` 锁住 `SunEyeVision.Plugin.Runtime.dll`；Agent Desktop `close-app` 同样被当前租约阻断，未强制终止用户进程。待程序正常关闭后重跑全量 Release，并重新计算载荷封签。

**2026-11-16 可见桌面启动约束**：用户明确要求启动时窗口必须出现在其桌面，不得使用隐藏后台进程。验证脚本的 Release `launch` 已显式加入 `--headed --activate`；`--headed` 仅用于用户授权的可见启动，不作为语义点击失败的绕过手段。

**2026-11-16 正式 Release 与临时探针清理收口**：在确认 SunEyeVision.UI.exe 已退出后，按正式全量命令重新构建 Release，结果为 0 个错误、5753 个存量警告。已删除 `RuntimeExecutionTimingProbe` 及全部生产调用，源码中仅保留生命周期计数和阈值型 `PerfProbe`；未启动后台进程，也未用隐藏进程替代可见桌面验收。最新载荷哈希：UI.exe `6196E909A5EA34147B7D2A6A080982499FF8399CF703F11EC21C1581E8A4CDBB`；UI.dll `3E52C8C1096A6A8E829357F0704AB79C41F7DB4571F0FD76207FBAF0EC348E4F`；Plugin.Runtime `32D3D58FCCF0D5E41B7157F10651F34B7AD53DBFAAC3BEAF2EEC05ECF9006901`；ImageSource.Runtime `7C67874A52567ADCCA5A2FBA83BA349283650E6E5EBFE57F2C7532291905A5C0`；BlobAnalysis.Runtime `B2E6D3634CA8C8E4C10E1E26F9282DD0689404EF2A4975BA840573E926ECAEE7`。后续只剩 Agent Desktop 交互租约恢复后的可见桌面 E3/E4 人工复验，启动必须使用 `--headed --activate`。

**2026-11-16 可见桌面启动回退移除**：用户未看到由受控会话启动的窗口；进程取证显示它曾位于 Session 1 console，但无法证明与用户当前物理桌面一致。验证脚本已移除 `--headed` 启动失败后的 `Start-Process` 回退；现在租约失败会直接报错，不再创建归属不明的实例或后台进程。用户随后确认已关闭该进程，当前无 `SunEyeVision.UI` 运行实例。脚本语法检查通过。

**2026-11-16 Agent Desktop 用户桌面租约修正**：确认租约错误来自 CodexSandboxOffline 与 Administrator 交互桌面身份不一致，且包装脚本原先硬编码工作区状态目录。`.tools/agent-desktop/agent-desktop.cmd` 已改为：只有调用方显式设置 `AGENT_DESKTOP_HOME` 时才使用指定目录，否则使用当前交互用户的 `%LOCALAPPDATA%\SunEyeVision\agent-desktop-state`。不修改 ACL、不做隐藏启动或第二进程回退；用户桌面启动应在同一 Administrator 终端中完成 session gc、headed launch 和后续 UI 操作。

**2026-11-16 Agent Desktop MCP 接入与可见 Release 运行**：Codex 宿主配置已恢复为合法 TOML，并注册官方 `agent-desktop mcp` server。当前对话已经加载 `mcp__agent_desktop`，`desktop_session_start` 成功，Release 通过 `desktop_launch` 在用户桌面显示，方案 `11111` 完成加载。首次可见 Run 已完成，日志确认 `run-request-completed`、`run-request-retired`，Perf 分段为 `batch-capture=116ms`、`batch-run=1899ms`、`result-publish=9ms`。结果 Tab、折叠和关闭点击仍等待自动审核的明确桌面点击授权。



**2026-11-16 原厂首次/后续执行冷启动取证（进行中，禁止据此改代码）**：按“原厂取证→完整链路分析→差异确认→实施设计→修改代码→按原厂链路验收”硬门槛，已从本机 VisionMaster 4.4.0 原件补取 ImageSource 原生 `ImageSourceModule.dll`（SHA-256 `f88a455061f3ae2d5e2ef157e7b3caafd94a2b95c39b5bba096802e405ebc6c8`）和 Blob 原生 `IMVSBlobFindModu.dll`（SHA-256 `4de695d8c3051045c9010739686f94c32d66a36ee486207fe749fb183fff4c9a`）的完整导出证据。ImageSource 导出静态确认 `CreateModule/DestroyModule`、`Init/DeInit`、`MonitoringSubFolderInit/MonitoringSubFolderChanges`、`UpdateImageFilesListFromDir/GetImageFilesPathNameFromDir`、`ConvertFileImage/ConvertDataImage/ConvertPixelType/ConvertRgbToMono8`、`SetImageBuffNum`、`SetImageOutput/SetImageOutputMono8`、`StitchImageOutput`、`Process`、`ThridImageThreadProcess`；Blob 导出静态确认构造/析构、`Init/DeInit`、`Process/ProcessAlg/ProcessOutput`、`ResetMember`、`SetAlgToolSharedMemNodeNum`、`SetMultiThread`、`CreateModule/DestroyModule`。原厂 `LoadModuleData` 反编译证据进一步显示：先 `SetAllParamList`、清理旧图像文件、调用 `ClearImage`，解析 `DynamicInData/DynamicOutData/ImageNameList/SelectedImageList`，按附件目录写入模块数据文件并建立图像相关状态；`StitchImageOutput` 中存在首个匹配尺寸时的输出缓冲分配/清零、拼接复制、`SetImageOutput` 和后续再次分配/复制路径；`ProcSavemoduleFinishEvent` 会清理 0x104 个资源槽并清空保存状态。上述均为 shipped-artifact 静态证据，尚未证明运行时调用顺序或首次/后续差异。现有原厂对照记录仍明确“VM 动态运行耗时未取得”；当前没有可用 Ghidra/Hopper/IDA 分析提供程序，不能把导出表或反编译局部推成完整冷启动链。现阶段结论：原厂完整冷启动的运行时首轮/后续时序仍未闭合；解码预热是否属于原厂链路仍未知；本批未新增代码修改、未形成优化设计，下一步只补原厂受控运行/调用时序证据。



**2026-11-16 原厂动态首次/后续执行取证补充**：在原厂 VisionMaster 4.4.0 同一进程、同一 `C:\Users\Administrator\Desktop\test.sol` 方案中完成动态运行。`ModuleFrame.log/Modules.log` 直接记录 `VM_M_RunProcedureOnce → CProcedure::DoWork busy → Module 0 ImageSource → Module 1 IMVSBlobFindModu → CModuleRstDispatcher → CProcedure free/stopped`。首次（executeCount=1）ImageSource `module/process/algorithm=10.581/10.570/9.748ms`，Blob `8.877/8.875/7.532ms`，结果回调 `13.621ms`，流程总耗时 `20.193ms`；第二次（executeCount=2）ImageSource `4.724/4.722/4.707ms`，Blob `4.748/4.746/4.555ms`，流程总耗时 `9.621ms`；第三次（executeCount=3）ImageSource `4.179/4.177/4.159ms`，Blob `2.909/2.908/2.808ms`，流程总耗时 `7.184ms`。同一日志还确认该进程装载阶段 ImageSource/Blob `LoadModuleData=0.234/3.234ms`、方案数据加载 `4.463ms`、模块连接和4项图像输入订阅完成。证据文档：`docs/collaboration/evidence/VM4.4原厂动态执行链-20261116.html`。边界：该方案日志同时出现 `CameraId=-1`、`SubscribeFolderPath: Image file not exist, path=`，运行界面流程图像为0×0；因此本批已闭合原厂执行器/模块级动态顺序和冷/热耗时差异，但尚未闭合“有效本地图像已成功解码”时的 ImageSource 内部文件解码、帧复制、格式转换和输出资源创建分段。继续只做原厂有效图像输入动态取证，不改代码、不做优化设计。





**2026-11-16 目标驱动落地门槛更新**：围绕“有效本地图像 → ImageSource → Blob → 结果”的原厂链路，已完成历史有效会话的解码、MONO8 格式转换、数据取得、缩放、当前帧选择、ImageSource/Blob 成功、结果分发以及首次/后续完整流程分段耗时证据；ProcessID-5456 明确 executeCount=1 流程约 19.420ms，后续约 6.897/6.453/5.670/8.524/5.955ms。对原厂 UI、ModuleFrame、ModuleProxy、Modules 日志扩大检索后，未发现帧复制或输出资源创建的独立运行事件、计数器或时间戳；原生导出名仅能证明候选入口存在，不能证明动态顺序和耗时。故这两项登记为“原厂当前不可分段”，不得据此设计解码预热、缓存、删除或重排。下一步若继续补证，只能使用原厂调试/性能工具或原生函数级动态跟踪；否则先做同口径本方完整链路差异确认，再形成整体实施设计。当前仍不修改项目代码。

**2026-11-16 原厂函数级补证工具边界**：已定位原厂 `ImageSourceModule.dll`（`C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\Collection\ImageSourceModule\ImageSourceModule.dll`，SHA-256 `f88a455061f3ae2d5e2ef157e7b3caafd94a2b95c39b5bba096802e405ebc6c8`）。尝试用 REA 对 `Process`、`ConvertFileImage`、`SetImageOutput`、`SetImageOutputMono8`、`StitchImageOutput` 做函数级过程搜索，但当前 Windows 环境无可用 PE 分析提供器（Ghidra/IDA/Kuna 未配置或不支持该目标），因此没有新增静态调用关系证据；该工具限制不等于原厂不存在这些调用关系。动态日志仍只到模块级耗时，当前不修改代码。

**2026-11-16 原厂动态跟踪能力探测结果**：继续尝试通过 REA/Frida 对原厂进程记录 `Process`、`SetImageOutput`、帧复制等函数进入事件。REA `observe_native_calls` 仅支持当前平台的 Mach-O 目标，不能用于 Windows PE；REA Frida 设备枚举因缺少 `frida_binding.node` 失败，无法附加原厂进程。该结果已写入有效图像取证文档，证明当前工具环境不能提供函数级动态证据；不把工具缺失解释为原厂不存在调用，也不据此修改代码。

**2026-11-16 Windows 系统跟踪工具复核**：系统存在 `wpr.exe`、`wpa.exe`、`xperf.exe`，可采集 CPU/FileIO/DiskIO，但 `logman query providers` 未发现 VisionMaster/ImageSource/HALCON 专用 ETW provider；这些配置最多补充系统级文件 I/O，不能证明原厂 `SetImageOutput`、帧复制或输出资源创建的函数顺序。已启动并清理一次原厂进程验证可见性，未取得新的有效执行链，不修改代码。

**2026-11-16 Ghidra 配置复核**：用户已安装 Ghidra 12.2/JDK 25。当前工作区实际路径为 `E:\SunEyeVision_V2\.tools\ghidra\ghidra_12.2_PUBLIC` 与 `E:\SunEyeVision_V2\.tools\jdk25\jdk-25.0.5.0.2+1`，`analyzeHeadless.bat` 与 `java.exe` 均存在；此前用户消息中的 `E:\SunEyeVision_V2.tools` 少了目录名中的点。现有 REA 服务进程仍看不到 `GHIDRA_INSTALL_DIR/JAVA_HOME`，显然是在环境变量持久化前启动，需重启 REA/MCP 后才能打开 ImageSource PE 并继续函数级取证。代码仍未修改。

**2026-11-16 Ghidra 12.2 原厂 ImageSource/Blob 静态链补证**：REA 已重启并启用 Ghidra 12.2/JDK 25，直接打开原厂 `ImageSourceModule.dll`（SHA-256 `f88a455061f3ae2d5e2ef157e7b3caafd94a2b95c39b5bba096802e405ebc6c8`）和 `IMVSBlobFindModu.dll`（SHA-256 `4de695d8c3051045c9010739686f94c32d66a36ee486207fe749fb183fff4c9a`）。静态伪代码确认：ImageSource `Process` 按本地/相机/拼接分支调用 `SetImageOutput`、`SetImageOutputMono8`、`StitchImageOutput`，内部有 `QueryPerformanceCounter/Frequency` 和 `hftest ProcessLocal/ProcessCamera` 记录；`ConvertFileImage` 先 `ConvertPixelType`，首次创建并缓存图像实例，后续加载文件并读取数据指针/宽高/格式；`SetImageOutputMono8` 通过 `VM_M_SetImageEx("ImageMono8")` 发布输出资源，设置属性并记录五段 QPC 差值，没有像素缓冲二次 memcpy；`StitchImageOutput` 在拼接路径分配/清零并 `memcpy_s` 后调用 `SetImageOutput`。Blob `Process` 顺序为 `ProcessAlg → LimitJudge → ProcessOutput`；`ProcessOutput` 按结果/轮廓规模扩容，填充结果缓冲，调用 `VM_M_SetPointset`/`VM_M_SetModuleRuntimeInfo`。这些是静态调用结构证据，不替代动态耗时；已扩大搜索原厂日志但当前未发现 `hftest` 行，下一步优先定位原厂日志级别/配置以释放已有内部探针。项目代码未修改。

**2026-11-16 原厂日志等级与 hftest 探针可见性补证**：定位到原厂随附 `Applications\Tools\LogLevelAdjustmentTool\LogLevelAdjustmentTool.exe` 及 `LogLevelAdjustmentTool-zh-cn.json`。配置明确支持 `Trace(t)`、`Debug(d)`、`Info(i)`、`Error(e)`，默认 `Info(i)`，并映射 SDK、Server、ModuleProxy、ModuleFrame、Module 五类日志文件前缀。此前原厂保留日志未出现 `ProcessLocal`、`SetImageOutputMono8`、`StitchImageOutput` 等 hftest 行，因此不能据此断言探针未执行；当前结论修正为“现有日志等级/输出目标未呈现函数级探针”。本批仍未修改项目代码，下一步仅对原厂有效本地图像流程做 Trace 级动态复测，取得或确认缺失的函数级分段耗时。
**2026-11-16 取证工具职责固化**：后续原厂取证按矩阵执行：REA/Ghidra 负责 DLL 静态结构、函数链、复制/转换/资源发布入口和 QPC/hftest 探针位置；agent-desktop 负责原厂方案、节点、有效本地图像、Trace 等级和首次/后续执行触发；原厂日志负责动态时间戳和模块/函数耗时；只有 Trace 日志仍缺失函数级事件时，才使用 REA 动态能力或原生调试工具补函数进入/退出证据。REA 静态结果不得冒充动态耗时，agent-desktop 点击不得冒充函数调用证据。本批不修改项目代码。


**2026-11-16 动态取证环境复核**：已验证已安装的函数级动态取证工具可用：x64 CDB `10.0.29680.1004`，Microsoft TTD `1.01.11 x64 / 1.11.618.0`。CDB、TTDRecord/Replay 及依赖位于 `artifacts/windbg-tools`，TTD EULA 已接受。本次仅完成安装状态复核，未修改项目代码；下一步使用 TTD 记录原厂有效本地图像首次和后续执行，再提取函数进入/返回及时间线证据。

**2026-11-16 动态取证并行分工与 TTD 兼容性复核**：按“静态闭合、既有日志批处理、单一原厂会话动态记录”三条线并行推进，避免多个工具同时操控同一 VisionMaster 会话。已发现复制目录缺少 `TTDLoader.dll`，补入系统 `C:\Windows\System32\ttdloader.dll` 后，TTD 附加初始化仍因系统版本与当前 TTD 组件不兼容而失败，产生的 `VisionMaster01/02/03.run(.err)` 不作为证据。该失败不影响已验证的 CDB 动态入口链，后续动态返回/耗时改用 CDB 在已加载原厂进程上附加取证；不修改业务代码。

**2026-11-16 并行取证实施方案（加速但保持证据隔离）**：本目标拆为三条并行只读线和一条串行动态线。A 线由 REA/Ghidra 批量完成 ImageSource、ModuleFrame、Blob 的函数入口、调用者、资源发布和候选复制点清单；B 线用脚本并行解析既有 `Modules.log`、`ModuleFrame.log`、`PlatformSDK.log`、CDB CSV，生成执行批次、时间戳、模块总耗时和已命中函数表；C 线审查自研源码的 ImageSource/Blob/Execution 调用链，形成“原厂证据—自研实现—差异—待证”矩阵。D 线只保留一个原厂 VisionMaster 会话，由 agent-desktop 完成方案打开、有效本地图像确认和首次/后续触发，CDB 负责附加断点记录；D 线完成一个会话后才允许关闭/重启，避免冷启动条件被并行操作污染。A/B/C 可同时执行，D 线不得与另一个原厂运行会话并行。每条线只写自己的中间证据文件，主线在批次结束时统一合并到本取证文档和差异矩阵；所有动态结论必须有入口、返回或日志时间边界，静态和 UI 观察不能互相替代。阶段门槛为：A/B/C 先产出可核对清单，D 再按清单只补缺口；证据闭合后才进入整体实施设计，设计批准前不修改业务代码。

**2026-11-16 三线子智能体并行分工已启动**：`parallel_evidence_parse` 只读解析原厂日志/CDB 证据；`rea_static_closure` 只读闭合 ImageSource、ModuleFrame、Blob 的 Ghidra 函数与资源链；`source_diff_matrix` 只读盘点自研 ImageSource、Blob、Execution 与原厂证据的差异矩阵。三个子任务均禁止启动原厂 UI、禁止修改业务源码，各自只产出证据或分析文本。主线独占原厂动态会话、统一证据编号、合并文档并决定阶段门槛。子任务之间不共享未验证结论，只有主线在检查证据路径和范围后合并。

**2026-11-16 并行日志线已完成**：`artifacts/original_log_parallel_summary_20261116.txt` 已整理 CDB 函数进入顺序、07:14 Trace 五元组、Blob 阶段边界及 ProcessID-9272 的模块加载/首次/后续耗时。新增有效会话记录 ImageSource 创建 1.523ms、LoadModuleData 0.439ms，Blob 创建 6.430ms、LoadModuleData 2.020ms，流程首次 18.886ms、后续 7.5231ms。结论仍是模块级冷/热差异已确认，四类子阶段独立返回耗时未确认，未修改业务代码。

**2026-11-16 证据矩阵收口**：新增 `artifacts/original_image_blob_evidence_matrix_20261116.md`，按解码、转换、输出发布、深拷贝、Blob 接收、Blob 输出、首次/后续耗时逐项登记事实、来源和证据状态。矩阵明确模块级冷/热耗时已闭合，四类独立子阶段返回耗时仍未闭合；在此缺口改变前不归因、不做预热或删除复制，不修改业务代码。

**2026-11-16 函数返回边界补证结果**：在新加载的原厂会话上尝试用 CDB 附加设置入口/返回断点，系统返回 `NTSTATUS 0xC0000048`，提示进程已有调试附加；按 PID 定向执行 TTD 停止又确认该进程并未处于有效 TTD 记录。该轮未形成可信返回时间，VisionMaster 已关闭，失败输出不计入证据。当前有效证据仍为已验证 CDB 函数进入顺序、原厂 Trace 函数起止日志和 ModuleFrame/SDK 模块级耗时；不再重复扰动原厂会话。

**2026-11-16 REA Frida 动态入口复核**：发现 REA 提供 `start_frida_session`，尝试附加到原厂 VisionMaster。当前 REA provider 无法定位 `frida_binding.node`，即使补下载 Frida 17.23.2 Win32 x64 N-API 8 预编译绑定并放入候选路径，provider 仍返回 `capability_unavailable`。本次未建立 Frida 会话，原厂进程已关闭，未形成动态证据，也未修改业务代码。保留该工具缺口，当前有效动态证据仍以原厂日志和已验证 CDB 入口记录为准。

**2026-11-16 本地 Frida 函数级动态返回证据补齐**：REA provider 无法加载绑定后，改用已下载的 Frida 17.23.2 Node 绑定直接附加原厂 VisionMaster PID-2712。两次有效本地图像执行均由同一线程 27968 命中并返回 ImageSource.Process、SetImageOutput、ModuleFrame.VM_M_SetImageEx、Blob.Process、ProcessAlg、LimitJudge、ProcessOutput。首次 Frida elapsedMs：ImageSource.Process=11、Blob.Process=8、Blob.ProcessAlg=8；后续：ImageSource.Process=5、Blob.Process=3、Blob.ProcessAlg=3；与 ModuleFrame 10.983/9.080ms 和 4.659/4.435ms 量级一致。原始记录 `artifacts/frida_original_trace.jsonl`，结构化记录 `artifacts/frida_original_trace_events.csv`，已写入证据矩阵和有效图像取证 HTML。Frida 使用毫秒粒度，取整为 0 的发布/判断函数不能解释为零成本，深拷贝底层复制仍未取得独立高分辨率耗时；未修改业务代码。

**2026-11-16 标准复制入口补证**：Frida 受限观察 `msvcr120.dll`、`ucrtbase.dll`、`vcruntime140.dll` 的 `memcpy_s/memcpy`，仅保留 ImageSourceModule、ModuleFrame、Blob 调用者。ProcessID-28648 两次执行分别记录 869/548 次标准复制入口，最大单次长度 256 字节，无 1,228,800 字节级别复制；调用者主要是 ModuleFrame，ImageSource 各 6 次，Blob 各 1 次。该结果不能否定未钩取的共享内存/深拷贝路径，复制钩子显著改变耗时，未将本批耗时用于性能对照。原始记录 `artifacts/frida_original_copy_trace.jsonl`，汇总 `artifacts/frida_original_copy_summary.csv`，未修改业务代码。

**2026-11-16 扩展复制入口复核**：Frida 进一步观察 `memmove_s/memmove` 与 `RtlMoveMemory/RtlCopyMemory`。ProcessID-25668 两次执行分别记录 1604/1122 个事件；`memcpy` 与 `memmove` 实际解析为同一 CRT 地址的双重观察，`Rtl*` 没有目标模块调用者；去重后最大复制长度仍为 256 字节，没有观察到整帧大小复制。该结果不覆盖共享内存专用 API 或自定义复制实现。原始记录 `artifacts/frida_original_copy2_trace.jsonl`，汇总 `artifacts/frida_original_copy2_summary.csv`，未修改业务代码。

**2026-11-16 内存资源 API 边界复核**：Frida 观察 `CreateFileMappingW`、`MapViewOfFile`、`VirtualAlloc`。ProcessID-27868 两次执行只记录 ModuleFrame 对 `VirtualAlloc(4096)` 的 6 次调用，没有目标模块调用者进入前两个映射 API，也没有 1,228,800 字节级别分配。该结果不能排除跨进程共享内存、封装 API 或已有映射路径，原始记录为 `artifacts/frida_memory_trace.jsonl`，未修改业务代码。

**2026-11-16 QPC 微秒级函数耗时补证**：关闭复制和内存观察钩子，只保留 QPC 与目标函数钩子，在 ProcessID-27772 一次有效执行取得 ImageSource.Process=4.2038ms、SetImageOutput=0.1407ms、ImageSource VM_M_SetImageEx=0.0199ms、Blob.ProcessAlg=3.8688ms、LimitJudge=0.0174ms、Blob.ProcessOutput=0.1510ms、Blob 两次结果 VM_M_SetImageEx=0.0248/0.0113ms、Blob.Process=4.2230ms。该批没有复制/内存钩子，耗时可与正常模块日志对照。原始记录 `artifacts/frida_qpc_nocopy_trace.jsonl`，未修改业务代码。

**2026-11-16 并行取证与目标驱动收口方案**：按用户要求建立三条只读并行线。A 负责有效本地图像首次/后续函数级动态证据，B 负责原厂 ImageSource/ModuleFrame/Blob 静态闭合，C 负责自研源码差异、依赖和实施边界。三线分别写入 `artifacts/parallel_plan_dynamic_20261116.md`、`artifacts/parallel_plan_moduleframe_20261116.md`、`artifacts/parallel_plan_source_diff_20261116.md`，未修改业务代码。主线依赖三线结果统一核收差异矩阵，再冻结整体设计后按 Execution、ImageSource、Blob、UI/结果划分写入边界和独立 Release 输出。原厂 Agent Desktop 保持单一会话，仅动态证据线操作；证据和设计未冻结前不改代码，不新增解码预热，不把 resident-plan/module-session 命中当作冷启动已解决。
**2026-11-16 ModuleFrame 方案共享内存写入函数静态闭环补证**：REA/Ghidra 已将字符串 `Write totally %lld bytes data to shared memory` 的地址 `0x180221a00` 通过 xref `0x1800528ae` 闭合到 `FUN_180051de0`，即反编译中的 `CControlDelegate::WriteCacheToSharedMem`。函数明确执行 `CreateFileMappingA`、`MapViewOfFile`、头部写入、模块元数据和模块数据 `memcpy`，尾部通过 QPC 记录 `[time]Write cache operation used %.3f ms`。这证明原厂存在真实共享内存写入和内部计时边界，修正了“函数未定位”的旧状态；当前仍不能把该方案缓存写入路径直接等同于有效本地图像 ImageSource→Blob 像素帧复制，下一步需在同一原厂会话动态 Hook 该函数，核对调用批次、参数大小和返回耗时。未修改业务代码。
**2026-11-16 WriteCacheToSharedMem 动态排除补证**：在同一原厂 VisionMaster 进程直接打开 `C:\Users\Administrator\Desktop\test.sol`，对有效本地图像执行两次单次执行。Frida QPC Hook `ModuleFrame.dll+0x51de0`，两次完整 ImageSource→Blob 函数链均命中，但 `CControlDelegate::WriteCacheToSharedMem` 零次命中。首次/后续 ImageSource.Process 为 12.0569/5.0455ms，Blob.Process 为 7.6993/3.8484ms。该函数应归入方案缓存写入路径，不能作为本批像素帧复制证据；有效图像复制边界继续沿 `VM_M_SetImageEx` 及其内部链取证。输出 `artifacts/frida_writecache_trace2.jsonl`，原厂程序已正常关闭，未修改业务代码。
**2026-11-16 VM_M_SetImageEx 内部发布链动态细分补证**：同一原厂方案和有效本地图像执行两次，Frida QPC Hook `VM_M_SetImageEx`、`FUN_180122e50`、`FUN_1800c9d80`、`FUN_1800f4d30`、`VM_M_GetImageEx`。首次 ImageSource 发布链为 `SetImageOutput 0.3399ms → VM_M_SetImageEx 0.2557ms → 内部 0.1752/0.1184/0.0233ms`，后续为 `0.1786ms → 0.1149ms → 0.0601/0.0423/0.0134ms`。Blob 两次结果发布均重复命中同一内部链。`VM_M_GetImageEx` 和 `WriteCacheToSharedMem` 零次命中，前者静态输入句柄链未在本批动态配置出现，后者属于方案缓存写入路径。输出 `artifacts/frida_internal_publish_trace.jsonl`，原厂程序已正常关闭，未修改业务代码。
**2026-11-16 普通 SetImageOutput 分支动态核对补证**：同一原厂方案和有效本地图像执行一次，Frida QPC 同时 Hook ImageSource 专用转换/拼接入口。命中 `ImageSource.Process 4.6675ms`、`SetImageOutput 0.6006ms`、`OutputExtra 0.0118ms`，未命中 `ConvertFileImage`、`ConvertPixelType`、`SetImageOutputMono8`、`ConvertRgbToMono8`、`StitchImageOutput`、`UpdateImageFilesListFromDir`。`VM_M_SetImageEx` 内部发布链命中，`VM_M_GetImageEx` 和 `WriteCacheToSharedMem` 未命中。当前有效本地图像分支固定为普通 `SetImageOutput → OutputExtra → VM_M_SetImageEx`，输出 `artifacts/frida_branch_entry_trace.jsonl`，原厂程序已正常关闭，未修改业务代码。
**2026-11-16 VM_M_SetImageEx 内部职责静态修正**：Ghidra 完整伪代码显示 `FUN_180122e50` 负责输出句柄校验、结果缓存指针获取和 `CUserModuleDelegate::SetImage` 参数组装，最终调用 `FUN_1800c9d80`，自身未出现像素 `memcpy` 或文件映射。结合本批动态三段时间，当前应将 `VM_M_SetImageEx` 内部三段记录为句柄/缓存发布链，实际字节复制独立进入/返回边界仍未确认。REA 证据 `ev_5e316b25a9b6b785fcba57363bf9f332b4fd61ad6039333ce917812704759274`、`ev_80b805ceacac2878e9435a36505515f2a325ced588fcea99081aca9a478541f5`、`ev_ce54fd7b9db2285050ee938104784ca6e8ed1e650d1cbaf84b07441eeb78018d`。
**2026-11-16 缓存获取与像素复制职责再细化**：Ghidra 伪代码确认 `FUN_1800c9d80` 通过 `FUN_1800cb190` 获取结果缓存对象，再调用 `FUN_1800f4d30` 并释放引用计数。`FUN_1800cb190` 只按模块索引查找缓存节点并返回缓存指针，未出现像素 `memcpy`、文件映射或解码调用。因此当前 `VM_M_SetImageEx` 内部动态时间只能归类为缓存对象获取和模块图像发布，不能标为实际像素复制耗时。未修改业务代码。
**2026-11-16 发布链直接复制调用交叉验证**：Ghidra 对 `FUN_1800f4d30` 的已解析 callees 未出现 `memcpy`/`memcpy_s`。ModuleFrame 内 `memcpy` thunk `0x1801e956e` 的已解析调用者包含 `FUN_180051de0` 方案缓存写入路径，不包含 `FUN_1800f4d30`。由于存在间接调用未知项，这只能排除直接调用，不能证明低层不存在复制。有效图像复制独立耗时继续保持未确认。
**2026-11-16 MVDMediaProcess 实际解码导出动态补证**：在有效本地图像条件下，实际加载的 `MVDMediaProcess.dll` 导出 `MV_MP_DecodeFromFileEx` 与 `MV_MP_DecodeJpegEx` 均在两次单次执行中命中。同一线程首次耗时 `1.3829/2.7416ms`，后续 `1.2800/4.5200ms`；`MVDImageCpp.CreateImageInstance` 首次命中三次 `0.0563/0.0229/0.0215ms`，后续本批未命中该返回事件。实际顺序已补到 `MVDMediaProcess 解码 → ImageSource.SetImageOutput → ModuleFrame.VM_M_SetImageEx → Blob.Process`。`MV_MP_ConvertPixelType`、ImageSource 专用 `ConvertFileImage/ConvertPixelType` 等仍未命中。该证据确认真实解码边界，但没有证明复制、格式转换或输出资源创建由这些导出独自完成；首次/后续也未呈现单调冷/热模式，不能据此增加解码预热或缓存修改。原始记录 `artifacts/frida_decode_exports_trace.jsonl`，结构化记录 `artifacts/frida_decode_exports_events.csv`，完整取证矩阵已更新，未修改业务代码。
**2026-11-16 目标完成清单（最新）**：
- **已完成**：原厂有效本地图像解码、JPEG 解码导出命中、MONO8/输出入口确认、ImageSource→Blob→结果动态顺序、首次/后续流程级耗时、Trace 级 `SetImageOutput`/`ProcessLocal`/Blob 四阶段、CDB/Frida 函数进入证据、ImageSource/Blob Ghidra 静态入口和 Blob `Process→ProcessAlg→LimitJudge→ProcessOutput` 调用链。
- **已确认但不可一一分段**：原厂强制深拷贝合同 `copyMode=0`、ImageSource 输出句柄与 Blob/结果句柄顺序、共享内存聚合边界、`VM_M_SetImageEx` 内部句柄/缓存发布链；原厂 `ProcessLocal` 67 槽存在异常值，不能把槽位直接命名为解码/复制/格式转换耗时。
- **进行中**：整理 ImageSource `Process` → `ConvertFileImage/ConvertPixelType` → `SetImageOutput*` → `OutputExtra/StitchImageOutput` 的完整 Ghidra 调用边，并与有效图像实际命中的普通 `SetImageOutput` 分支对齐。
- **未完成**：帧复制实际字节函数的独立进入/退出耗时、输出资源创建的独立耗时、Blob 内部像素读取的独立耗时、差异确认后的整体实施设计、代码修改和按原厂链路验收。
- **硬约束**：在上述动态子阶段证据闭合前，不修改项目业务代码，不设计解码预热、缓存或删除复制步骤。当前所有工作区源码保持未修改。

**2026-11-16 ImageBufferModule.CopyImage 静态复制闭包补证**：REA/Ghidra 已确认原厂 `ImageBufferModule.dll`（SHA-256 `ab8850d7a747df693152ef7e095a5e0ef87eff9410c2424e9b7c84e435717869`）的 `CImageBufferModule::CopyImage` 位于 `0x18000e6a0`，由 `CImageBufferModule::Process` `0x18000de30` 直接调用。函数先按源 `ImageData.nImgDataLen` 分配目标数据区，再执行 `memcpy_s` 整段复制，成功后写回长度、宽高、像素字段和资源句柄。该证据确认原厂存在真实帧深拷贝实现，但尚未证明有效本地图像动态批次命中该函数，下一次动态窗口优先挂接此函数并与 `VM_M_SetImageEx copyMode=0` 对齐。证据 `ev_5a60f34587917014d3d37072bfb8a29abf214bf0292033041c3b5685a163141f`、`ev_96726e273244dad8cb1c8c3b4418f6739c7f22ce1958979ede372d7f4a45616c`，未修改业务代码。
**2026-11-16 ImageBufferModule 输入/输出边界补证**：Ghidra 已确认 `CImageBufferModule::GetInImage`（`0x18000e540`）读取 `InImageWidth/Height/PixelFormat/Image` 并从 `VM_M_GetImage` 组装 `ImageData`，不复制像素；`CImageBufferModule::SetOutImage`（`0x18000e760`）写入宽高/像素格式后调用 `VM_M_SetImageEx` 发布 Image；`CopyImage`（`0x18000e6a0`）由 `Process` 调用并用 `memcpy_s` 完整复制源长度。输入读取、复制、输出发布三个边界现已静态分离，动态命中和耗时仍待补证。证据 `ev_b0e52a33de83a14d2828e021428255fcb02386c12e3835ebe7a1441a9c361ece`、`ev_dc95f8bdbb589b04dbceb436e7a22c0b3cb6c1516aa09b4bd52ffd4477818800`，未修改业务代码。
**2026-11-16 并行证据审查收口**：三条只读子线已完成本批任务。动态审查将 MVD 解码导出进入/返回列为 A 级，ImageBufferModule.CopyImage 列为 B 级静态闭合，CreateImageInstance 首次命中/后续未命中列为 B 级不对称证据。下一次最小钩子集合固定为 `VM_M_GetImageEx`、`VM_M_SetImageEx`、ImageBufferModule `GetInImage`、`CopyImage`、`SetOutImage`、`Process`，按同一线程和执行批次配对。报告 `artifacts/parallel_plan_decode_copy_20261116.md`，未修改业务代码。
**2026-11-16 ImageBufferModule 动态窗口权限复核**：已按无参数原厂启动流程进入主窗口并尝试挂接 `ImageBufferModule` 复制函数。当前 Codex shell 为 Medium Mandatory Integrity，Frida 和 CDB 对 VisionMaster 进程均返回 Win32 error 5（拒绝访问），因此本轮没有产生 CopyImage 动态命中记录。原厂进程已关闭，静态 CopyImage 证据继续有效。后续需在同一提升权限级别下启动调试器和原厂进程，再执行固定最小钩子集合，不能把权限失败解释为函数未命中。
**2026-11-16 Blob.ProcessAlg 静态输入消费闭合**：Ghidra 已确认 Blob `Process`（`0x18001fa80`）按 `ProcessAlg → LimitJudge → ProcessOutput` 执行。`ProcessAlg` 首次创建 Blob 算法实例并设置共享内存节点，把模块输入结构 `+0x10` 图像对象传入算法实例虚调用，设置 ROI/掩膜参数后读取 Blob 数量和结果状态。Blob DLL 静态导入 `MODULEFRAME.DLL::VM_M_GetImage` 与 `VM_M_GetImageEx`，包含 `InImage`、宽高和像素格式字段。该证据闭合 Blob 对 ModuleFrame 图像输入合同的静态依赖，未发现 Blob 内部像素 memcpy；实际地址读取和算法虚调用耗时仍需提升权限动态捕获。证据 `ev_9c8f962a16d0867a5485a02de0a755a2d4d9bd5a9444da8205374f76c1006764`、`ev_d2305f9ab869344da8ec262c8c6c5326b05dbbfbef6125d2a286c7e5c98bef88`，未修改业务代码。
**2026-11-16 SDK 输入对象结构补证**：原厂 `VmAlgModuBase.h` 声明 `_MVDSDK_BASE_MODU_INPUT` 的前三个 32 位状态字段后紧接 `IMvdImage* pImageInObj`，x64 偏移为 `+0x10`；`IMvdImage` 提供 `Clone`、`GetWidth`、`GetHeight`、`GetPixelFormat`。这与 Blob `ProcessAlg` 从 `+0x10` 取值并传入算法实例的反编译结果相互印证。SDK 预处理掩膜代码还将同一输入对象传给 `SetInputImage`，并从输出对象读取 `SharedMemName`。该证据确认图像对象输入合同，未证明 Blob 内部像素复制。未修改业务代码。
**2026-11-16 原厂取证完成度审计固定**：新增 `artifacts/evidence_completion_audit_20261116.md`，按解码、实例创建、帧复制、格式转换、输出资源、Blob 接收和首次/后续耗时逐项标明 A/B/C 证据等级、已闭合边界和下一步最小证据。当前只确认模块级及部分函数级耗时，复制、底层资源分配和 Blob 像素读取仍未闭合，禁止增加解码预热、删除深拷贝或宣布冷/热对齐。未修改业务代码。
**2026-11-16 ImageBufferModule.Process 静态完整顺序补证**：Ghidra 完整汇编确认原厂 `ImageBufferModule.Process` 输入状态通过后依次调用 `GetInImage`、`CopyImage`，将复制后的数据挂入内部列表，最后逐项调用 `SetOutImage`。这把输入句柄读取、按 `nImgDataLen` 深拷贝、输出元数据和 `VM_M_SetImageEx` 发布静态闭合到同一模块函数内。当前有效 ImageSource→Blob 批次是否进入该模块仍需动态命中确认。REA 证据 `ev_45a1b60ee4698168fe85a28d6a0eade311ff96f148aa10f81fba37f8dc088fe2`，未修改业务代码。
**2026-11-16 ImageSource 与 ImageBufferModule 边界校验**：对原厂 ImageSourceModule.dll 的 Ghidra 过程名和字符串检索未发现 `ImageBuffer` 或 `CopyImage`。这不能排除间接调用，但当前没有静态名称证据把 ImageSource.Process/SetImageOutput 直接连到 ImageBufferModule.Process。已将 ImageBufferModule 复制闭包保持为独立原厂模块证据，未把它直接归因于当前 ImageSource→Blob 批次，未修改业务代码。
**2026-11-16 原厂启动异常单独登记**：一次带方案参数启动 VisionMaster 的失败生成了 `VisionMaster.exe-20261116-084235-0615.txt`，记录 `ACCESS_VIOLATION`，调用栈为 `ntdll!RtlInitUnicodeStringEx → KERNELBASE!LoadLibraryExW`。已单独登记为启动方式/装载失败，不计入 ImageSource→Blob 执行链证据；后续动态取证必须无参数启动后从原厂界面加载方案。记录 `artifacts/original_launch_failure_20261116.md`，未修改业务代码。
**2026-11-16 ImageBufferModule 独立模块边界补证**：原厂 `ModulePathGenerate.txt` 将 `ImageBufferModule` 与 `ImageSourceModule` 列为同级 `Collection` 下的独立 `IMAGE` 模块。结合 ImageSource DLL 未检索到 `ImageBuffer/CopyImage` 名称，当前不能预设二者同一调用链。ImageBufferModule 的复制闭包保持为独立静态证据，等待动态线程/调用栈命中确认，未修改业务代码。
**2026-11-16 提升权限动态取证入口固定**：新增 `artifacts/Start-OriginalDynamicTrace.ps1`。脚本只接受已由无参数原厂启动并通过界面加载方案的 VisionMaster PID，先检查当前 PowerShell 是否 Administrator，再用 `artifacts/cdb_copy_commands.txt` 附加 CDB，避免带方案参数启动导致 `LoadLibraryExW` 装载异常。该脚本只用于原厂动态取证，未修改业务代码。
**2026-11-16 ImageBufferModule 专用方案边界审查**：三条只读线复核确认，当前 `test.sol` 是 ImageSource→Blob 两节点方案，不能用其未命中 ImageBufferModule 推断其他方案链不存在该模块。若要验证 `CopyImage` 归属，必须使用实际包含 ImageBufferModule 节点的专用方案，同时记录 ImageBufferModule.Process/CopyImage、ImageSource.Process 及线程或调用栈关系；同名 `VM_M_SetImageEx` 命中不能作为旁证。复制闭包继续标记为未映射，未修改业务代码。
**2026-11-16 本机 ImageBuffer 专用方案清单核对**：检索本机 `11111.solution`、`test1112.solution`、`test.sol` 及安装目录现有 `.sol/.solution` 文件，未发现 `ImageBufferModule` 节点标识。当前没有可直接复用的 ImageBuffer 专用动态方案，不能把现有 `test.sol` 当作该专用方案；未修改方案文件和业务代码。
**2026-11-16 临时方案结构分析**：已将原厂 `test.sol` 只读解压到 `artifacts/imagebuffer_probe_solution`，确认 `VmServer.xml` 仅含 `ImageSourceModule` 和 `IMVSBlobFindModu` 两个模块，`MoudleFrame` 仅含对应两份 mdata。该目录仅用于方案结构分析，没有回写原方案或业务源码。
**2026-11-16 目标完成清单增量更新**：
- **新增已完成**：通过 Frida 动态命中原厂 `MVDMediaProcess.dll` 的 `MV_MP_DecodeFromFileEx`、`MV_MP_DecodeJpegEx`，补齐真实文件/JPEG 解码导出边界；确认当前有效图像批次实际走普通 `SetImageOutput → OutputExtra → VM_M_SetImageEx` 分支。
- **新增部分完成**：Ghidra 已闭合原厂 `ImageBufferModule` 的 `GetInImage → CopyImage(memcpy_s) → SetOutImage(VM_M_SetImageEx)` 静态复制/输出顺序；但尚未证明当前 ImageSource→Blob 批次动态命中该模块。
- **新增部分完成**：Blob `ProcessAlg` 已闭合输入图像对象合同、`VM_M_GetImage/VM_M_GetImageEx` 依赖和算法虚调用；尚未取得 Blob 像素读取独立动态耗时。
- **保持未完成**：当前有效批次的帧复制实际函数进入/退出耗时、输出资源底层分配/复制耗时、Blob 像素读取耗时、首次/后续差异完整根因、实施设计、代码修改和原厂链路验收。

**2026-11-16 剩余缺口集中收口方案**：按用户要求停止零散补证，新增 `artifacts/concentrated_evidence_closure_plan_20261116.md`。剩余工作压缩为 A 原厂静态闭包、B ProcessLocal/日志对齐、C 一次提升权限动态窗口三条线；静态能闭合的先并行完成，动态只安排一次集中捕获。证据收口前不增加解码预热、不删除深拷贝、不修改执行链。
**2026-11-16 集中收口 A/B/C 线完成**：A 原厂静态线完成 \`artifacts/concentrated_static_closure_20261116.md\`，闭合 ImageSource 入口集合、Blob Process/ProcessAlg/LimitJudge/ProcessOutput 和 BinaryImage/BlobImage 输出资源静态边界；B 日志线完成 \`artifacts/concentrated_processlocal_alignment_20261116.md\`，确认两条 ProcessLocal 均 67 槽、固定 12 个异常索引，合理槽位不能赋予解码/复制/转换业务语义；源码差异线完成 \`artifacts/concentrated_gap_diff_matrix_20261116.md\`。三线均未修改业务代码。剩余只保留一次提升权限动态窗口和专用 ImageBuffer 方案归属验证。











**2026-11-16 主文档最终逐章复核**：重新检查 `docs/09-现行文档/执行引擎产品级架构重构设计.html` 的原 1–19 章、阅读总览、流程图、目标源码树、接口、生命周期、实施策略、验收矩阵和差异表。补紧第 12 章托管入口证据与 ImageSource→Blob 函数链的层级边界，修正第 17/18/19 章的跨模块传播、启动就绪时序和 ModuleFrame 输入表述，删除第 1 章把 Server 统一排空写成原厂事实的残留，并收紧第 10 章资源释放表述。未新增附录或重复章节，未修改产品源码。
**2026-11-16 目标驱动优化方案冻结**：主文档第六章改为 G0-G7 目标、O0-O10 有序任务、D0-D5 阶段门槛和里程碑；第七章改为目标驱动验收矩阵；第十五章改为当前收口状态和落地出口。新增计划明确首轮/后续必须走同一生产过程，时间差异必须消除，优化必须以 VM 原厂已取证的职责、调用顺序、输入输出和资源边界为依据。同步更新 `tasks/plan.md` 与 `tasks/todo.md` 顶部当前有效计划，保留历史未完成任务，不修改产品源码。
**2026-11-16 O1 首轮/后续基线推进**：O0 已按 Ghidra、原厂动态日志、SDK 和自研源码完成证据分层冻结，记录为 `artifacts/goal_driven_o0_o1_baseline_20261116.md`。已在原厂 VisionMaster 当前 `test.sol` 发出两次单次执行并观察到结果视图保持可见；本轮未启用 Frida、CDB、临时 Trace 或诊断扫描，但没有取得可归属的无诊断分段日志，因此 O1 仍未通过，不能宣称首轮/后续时间差异已解决。未修改产品源码。
**2026-11-16 Frida 取证环境安装**：按用户指定的安装根目录 `D:\软件安装` 安装 Python 3.12.10，并在 `D:\软件安装\Python312` 安装 `frida 17.26.3` 和 `frida-tools 14.13.1`。Python 导入和 `frida.exe --version` 验证通过。`frida-ps` 可执行但当前列出应用为空并报告 `idund` 提示，原厂 VisionMaster 进程仍在运行，后续附加取证需按管理员权限和目标进程位数验证。无 Frida 正式性能基线仍不依赖该工具。

**2026-11-16 Frida O9 函数边界补证**：使用已安装 `D:\软件安装\Python312\python.exe`、Frida 17.26.3，以管理员权限附加原厂 VisionMaster，当前 `test.sol` 两次单次执行均在同一线程命中 MVD 解码、ImageSource、ModuleFrame 发布链和 Blob 四阶段；`ImageBufferModule.GetInImage/CopyImage/SetOutImage` 与 `VM_M_GetImageEx` 本轮未命中。原始记录为 `artifacts/frida_o9_trace_20261116.jsonl`。该证据只用于函数顺序和命中边界，Frida 返回时间不进入 O1 正式性能基线；O1 仍未通过。
**2026-11-16 性能差异归因复核**：用户提供自研耗时截图（流程 9.87ms，ImageSource 5.07/4.98ms，Blob 4.32/3.76ms）。当前判定不能直接归因算法。自研链存在平台查询、整文件扫描、输入复制、格式物化和 Blob 整幅复制等设计差异；同时自研 HALCON 算法与 VM 原厂算法实例尚未完成同输入/同参数/同输出等价验收。另确认两边“模块耗时/算法耗时”起止点未证明一致，已在 `artifacts/goal_driven_o2_source_delta_20261116.md` 增加计时口径复核。优化空间存在，但必须先统一计时合同和行为合同。
**2026-11-16 图像后端转换链复核**：确认当前自研为 `IReadOnlyImage → HalconResourceBridge.CopyImage → 托管 packed byte[]/非托管缓冲区 → HImage → HalImageSnapshotSource.Capture → 通用 IReadOnlyImage → Blob 再次 CopyImage → HImage`。1280×960 Gray8 单帧约 1,228,800 字节，源码明确存在至少两次完整边界转换和一次 Blob 入口复制，但每步独立耗时及 HALCON 内部复制仍无动态证据。已将该链加入 O2 差异记录。ImageSource、Blob Runtime 构建均通过，分别 0 错误，只有存量警告。探针默认关闭改动已通过构建，产品源码其余变更未由本批修改。
**2026-11-16 图像租约设计修正**：复核发现“工具首次使用时适配并跨 Run 复用”会制造首轮冷路径，与 G1 首轮/后续同过程目标冲突。已将主文档和 O2 差异记录修正为每次正式 Run 在固定输入适配阶段创建后端视图，同一 Run 内复用；跨 Run 复用只有在 VM 证据证明其属于运行前稳定状态时才能采用。该修正保持图像租约方向，移除了首次命中造成耗时差异的设计假设。
**2026-11-16 图像链定向测试结果**：ImageSource Runtime 与 Blob Runtime Release 构建均通过，0 错误。`SunEyeVision.ImageSource.Runtime.Tests` 未进入业务断言，测试宿主在 `ProductRuntimeTestHost.Initialize` 因现有 Release 载荷 `SunEyeVision.Domain.dll` SHA 不一致而 45/45 失败。该结果归类为当前 Release 载荷与源码变更不同步，不能作为探针隔离或图像租约设计的功能回归结论。
**2026-11-16 ROI/Region 设计边界确认**：基于原厂 `ROISelecter`、`RoiData`、`BoxROIStack`、`ROIBOX`、`ROIANNULUS` 和 `SetCombinationSourceOperation` 证据，确认 ROI 是几何参数、继承和显示模型，Region 是绑定当前图像帧的像素区域。优化任务新增 O5-R，要求每次 Run 在固定适配阶段执行 ROI→Region 栅格化，禁止把 Region 作为 ROI 参数持久化或把 ROI 直接当算法 Region 使用。
**2026-11-16 全量 Release 与 ImageSource 复测**：全量 `dotnet build SunEyeVision.slnx -c Release --no-restore` 完成，0 错误，6014 个存量警告。载荷哈希同步后，`SunEyeVision.ImageSource.Runtime.Tests` 复测为 39/45 通过。剩余 6 条均在 `ImageSourceDeclarationAndFormatTests.cs:233` 因测试夹具缺少 validation root 失败，没有进入 ImageSource 业务逻辑。此前 Domain SHA mismatch 已排除。
**2026-11-16 第一批代码落地**：按新方案移除 `ImageSourceSession.DecodeLocalImage` 中的平台版本查询、整文件托管扫描和临时拆分日志，正式路径保留 `new HImage(address)` 解码及后续输出处理。ImageSource Runtime Release 编译通过，0 错误，未运行测试用例。该批只处理已确认的额外诊断路径，没有修改复制、缓存、调度或资源复用语义。
**2026-11-16 测试夹具修复完成**：子智能体修复 `tests/SunEyeVision.ImageSource.Runtime.Tests/ImageSourceDeclarationAndFormatTests.cs`，当 `S2_CASE_ROOT` 未设置时使用 `%TEMP%\SunEyeVision.ImageSource.Runtime.Tests`，消除直接运行测试时的 `Missing validation root`。仅修改测试夹具，测试项目 Release 编译通过，0 错误，未运行测试用例。
**2026-11-16 ImageSource Runtime 测试载荷修复与验证**：重跑测试时发现 Release 目录二进制已更新，但 `release-payload.json` 仍引用旧的 `SunEyeVision.Application.dll`、`SunEyeVision.Plugin.Runtime.dll`、`SunEyeVision.Tool.ImageSource.Runtime.dll` 等哈希，导致测试宿主在模块初始化阶段拒绝加载。未修改产品运行逻辑；按既有封存脚本重新封存 `Release/SunEyeVision_v1.0.0/SunEyeVision`，新载荷 SHA-256 为 `3BD084352EC608FA001856070F1A1DBD633DDB5EA1A1114AF236F27817CB9F7F`。随后执行 `dotnet test tests/SunEyeVision.ImageSource.Runtime.Tests/SunEyeVision.ImageSource.Runtime.Tests.csproj -c Release --no-restore`，45/45 通过。该结果只证明当前 ImageSource Runtime 回归链可运行，不证明 O1 首次/后续正式耗时基线或 O3-O10 已完成。
**2026-11-16 当前源码基线 Release 固定**：在未新增生产逻辑的前提下，重新执行 `dotnet build SunEyeVision.slnx -c Release --no-restore -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GenerateDocumentationFile=false -v:q`，结果 0 错误、61 个警告。正式载荷 `Release/SunEyeVision_v1.0.0/SunEyeVision` 已重新封存，`release-payload.json` SHA-256 为 `43A09853EC846205C77898D49791DD3B50F7AB6EDA1DE78ABB6B0D5E0EA5C26D`，逐项载荷校验 `mismatches=0`。该基线只证明当前源码可生成一致 Release 产物；O1 原厂无诊断分段基线仍未闭合。
**2026-11-16 Release 载荷回归复验**：在上述完整 Release 和新封存载荷基础上执行 `dotnet test tests/SunEyeVision.ImageSource.Runtime.Tests/SunEyeVision.ImageSource.Runtime.Tests.csproj -c Release --no-build --no-restore`，45/45 通过。测试宿主哈希校验、ImageSource Runtime 当前回归链均正常；未将此结果计作原厂 O1 首次/后续耗时验收。
**2026-11-16 探针关闭路径与人工验收记录**：按当前设计将 ImageSource/Blob 分段探针改为关闭时返回共享无操作实例，不再为正式执行创建 Stopwatch、阶段列表和日志状态；只有设置 `SUNEYEVISION_TIMING_PROBE=1` 时才分配计时状态。该改动只移除自研诊断开销，不改变图像复制、缓存、调度或资源语义。完整 Release 构建通过，0 错误（存量警告 5646）。Agent Desktop 已启动新 Release、加载隔离根最近方案 `11111`，主工作区可见图像源1和Blob分析1；人工点击节点并发起单次运行后程序被误关闭，未形成完整运行结果，因此不计人工执行通过，后续需重新打开后再验收。
**2026-11-16 第二次人工验收尝试**：重新启动当前 Release 并加载隔离根方案 `11111`，Agent Desktop 读取到主工作区和节点 `图像源1`、`Blob分析1`；已完成 Blob 节点坐标选择。随后单次运行操作在 Agent Desktop 权限审批阶段超时，未确认是否送达，未重复点击，因而本次不计执行结果通过。该限制属于桌面自动化审批，不代表产品运行失败；本批保留启动/方案加载证据，运行结果待下一次人工窗口确认。

**2026-11-16 人工桌面验证边界**：Agent Desktop 已确认启动、方案打开和物理点击权限均可用；一次语义单次运行未送达的直接原因是运行按钮被右侧窄按钮遮挡，随后物理点击已送达。该实例打开的是启动测试目录中的空 11111.solution，界面为图像源 0/0，不能作为有效本地图像执行证据。用户截图显示实际 test 方案为图像源 1/12，后续人工验证必须打开该方案；本次未据空方案判定算法链或性能。

**2026-11-16 有效图像节点选择证据**：重新打开 11111 后先物理选择图像源节点，界面显示 图像源 (1/12) 并加载 12 个缩略图；说明方案文件中的本地图像输入已正确进入 UI。随后运行入口已送达，运行后出现 ExecutionDetailsButton（根流程耗时详情）。耗时详情语义点击仍被界面右侧窄按钮遮挡，未取得分段数值；不据此宣称性能闭合。

**2026-11-16 构建收口**：同后端 HALCON 视图复用批次已完成定向构建，完整 SunEyeVision.slnx Release 构建退出码 0，0 错误（已有分析器/测试代码警告保留）。未运行自动化测试，按用户要求采用 Agent Desktop 人工验证；有效 11111 方案图像源节点已确认 1/12，运行入口已送达。O1 分段耗时数值和 O2 完整差异闭包仍未宣称完成。

**2026-11-16 未证据闭合改动撤回**：复核后撤回临时的同后端 HALCON 句柄借用合同及其适配路径。原厂已有 VM_M_ForceDeepCopyImage(force=true)/copyMode=0 证据，但尚不足以证明自研 ImageSource→Blob 可以省略实际复制或共享 HALCON 句柄；为遵守先取证后改动，恢复原 IReadOnlyImage、FrozenImageResource 和 HalconResourceBridge.CopyImage 语义。后续待补齐原厂复制、输入地址、算法首次读取、资源创建/释放闭包后再设计。
**2026-11-16 原厂复制边界补证**：对已有 `frida_original_copy_trace.jsonl` 做只读聚合：ModuleFrame 1597 次、单次最大 count 256；ImageSource 12 次、最大 35；Blob 2 次但 count=0。该钩子只覆盖已挂接 CRT/运行库入口，未观察到 >=4KB 调用，不能解释为零拷贝或证明自研 `CopyImage` 可删除；低层自定义复制、HALCON 内部复制和资源映射仍保持待证。
**2026-11-16 原厂直接附加边界补充**：复用 frida_direct_trace_evidence_20261116.md：两轮执行未观察到目标模块调用 CreateFileMappingW/MapViewOfFile；VirtualAlloc 仅见 ModuleFrame 6 次×4096；CRT/Rtl 复制最大 256 字节；JPEG 读取约 274–277KB。该证据将未闭合复制边界收窄到专用共享内存、跨进程服务或自定义向量化路径，但因 Frida 改变时序，不能作为性能基线或零拷贝结论。
**2026-11-16 Ghidra 函数级静态补证**：完成原厂 ImageSourceModule.dll 的 CMyAlgorithmManager::SetImageOutput(0x18001d720) 和 IMVSBlobFindModu.dll 的 Process/ProcessAlg/ProcessOutput 函数级调用图补证。确认 ImageSource 先发布宽高/像素格式等元数据，再以图像描述结构调用 VM_M_SetImageEx，并记录 QPC 分段日志；确认 Blob 生产顺序为 ProcessAlg→LimitJudge→ProcessOutput，其中可见共享内存节点编号、算法实例创建、VM_M_SetModuleRuntimeInfo、VM_M_SetPointset 及原生 malloc/free 边界。该证据未闭合像素复制、首次读取或跨轮次资源复用，因此未修改产品源码，O1/O2 仍保持未完成。
**2026-11-16 ImageSource Process/格式分支静态补证**：Ghidra 进一步确认原厂 CMyAlgorithmManager::Process(0x18000d820) 同时承担 ModuleFrame 二进制输入/输出交换、运行时信息、宿主运行状态、链推进、停止和同步边界；并确认存在独立的 SetImageOutputMono8 与 ConvertRgbToMono8 格式分支。该结果补充了原厂宿主合同和格式处理职责，但未证明异步调度、跨轮次缓存或复制时序；O1/O2 仍未闭合，产品源码未修改。
**2026-11-16 自研 11111 两轮人工分段基线**：确认 11111 有 12 张有效本地图像，并在同一 Release、同一方案、同一当前图像下连续执行两轮。首轮流程 1462.83 ms（ImageSource 1215.45/1209.81 ms，Blob 210.09/208.91 ms），后续轮 41.12 ms（ImageSource 7.93/7.76 ms，Blob 29.60/29.06 ms）。该数据证明自研冷启动差异真实存在，主要集中在 ImageSource，其次是 Blob；数据来自 UI 人工耗时详情，不是 VM 原厂基线，O1 正式通过仍待原厂同口径分段与函数级动态证据。
**2026-11-16 自研源码边界映射**：按 ImageSourceSession.cs 与 BlobSession.cs 逐段核对了本地 HImage 解码、HALCON→通用快照、Blob CopyImage、灰度/Domain、连通域、逐 Blob 输出和结果快照边界。一次 SUNEYEVISION_TIMING_PROBE=1 诊断运行未从 UI 日志取得分段文本，因此不作为 O1 数据；已关闭诊断程序，未修改源码。
**2026-11-16 原厂有效 ImageSource 两轮基线**：从临时取证目录筛选并打开 vm-image-probe-current48\fixture.sol，确认流程为 Image Source1→Circle Search1，方案内嵌 BMP 输入。原厂同一进程连续单次执行两轮，流程耗时首轮 20.83 ms、后续 7.19 ms。该证据证明原厂本身也存在首轮冷路径；由于没有模块级分段值，不能归因具体函数。O1 目标修正为生产过程一致、冷路径可解释，不再假设原厂首轮数值必然等于后续。
**2026-11-16 原厂 test.sol 有效 Blob 基线修正**：按用户要求仅通过最近方案打开桌面 `C:\Users\Administrator\Desktop\test.sol`。文件和界面均确认包含 ImageSourceModule/IMVSBlobFindModu、节点“图像源1→Blob分析1”和 JPG 输入。Agent Desktop 两次单次执行状态栏为首轮 22.52 ms、后续 8.73 ms，差值 13.79 ms。此前将 test.sol 记为空方案的表述已纠正；该数据只提供原厂 ImageSource→Blob 总流程基线，未拆出解码、资源创建、Blob 像素读取或释放耗时，未修改项目源码。

**2026-11-16 原厂 test.sol 重启冷轮模块分段**：关闭并重启 VisionMaster，通过最近方案重新打开桌面 `test.sol`，首轮流程 11.06 ms；图像源1模块/算法 6.50/6.46 ms，Blob分析1模块/算法 4.46/4.30 ms。同一进程后续轮流程 8.01 ms，图像源1 4.44/4.41 ms，Blob分析1 3.39/3.24 ms。该数据是原厂 UI 模块口径，不能替代函数级解码、复制、资源创建和释放证据，未修改项目源码。


**2026-11-16 冷轮差异量级判定**：同一重启条件下原厂 test.sol 的 ImageSource 为 6.50→4.44ms（差2.06ms），Blob 为 4.46→3.39ms（差1.07ms），流程差3.05ms；自研11111 为 ImageSource 1215.45→7.93ms、Blob 210.09→29.60ms。两者量级不一致，后续不再用一般性解码预热或算法首次准备统一解释；O3-O5 必须逐步证明自研冷轮额外解码、格式转换、复制、HALCON工作区和结果物化与原厂职责链的对应关系，未证步骤不改复制/缓存语义。
**2026-11-16 函数级审计表述校正**：复核发现原厂审计中“帧复制已闭合”“Blob 输入接收已闭合”表述过强。已改为部分闭合：当前仅排除了已挂钩 CRT/Rtl/Win32 入口中的大块复制，并确认输入句柄/元数据及四阶段顺序；专用复制、Blob 像素读取、内部资源分配和跨轮复用仍未闭合。后续不得依据该审计删除自研复制或增加跨轮缓存。
**2026-11-16 自研 Release 冷阶段日志补证**：已有隔离 Release 日志显示首轮 ImageSource 的 platform=15–18ms、decode=3–4ms、image-frame-capture=6ms，Blob 首轮出现 module-session-created、image-copy=4–5ms、HALCON 工作区和结果快照成本；后续为 module-session-hit，ImageSource 约4–6ms、Blob约11–46ms。该日志启用诊断探针，只用于阶段定位，不计入 O1 正式性能基线；它证明自研差异是多阶段叠加，不能归结为解码单项。
**2026-11-16 历史诊断日志边界校正**：自研 Release 冷阶段日志早于当前 ImageSourceSession.cs 的后续源码变更，且启用诊断探针；已在 O0/O1 与 O2 文档标明其仅用于历史阶段定位，不作为当前源码 O1 正式性能基线或代码修改依据。
**2026-11-16 当前 Release 探针闭环**：通过 Agent Desktop 在启动前注入 `SUNEYEVISION_TIMING_PROBE=1`，打开隔离 `11111.solution`，关闭自动切换，固定同一 `1.jpg` 连续两轮。首轮 `module-session-created`，ImageSource `153ms (decode 145/frame 7/output 0)`，Blob `75ms (image-copy 1ms)`，外层 `405ms (capture61/run313/publish10)`；后续 `module-session-hit`，ImageSource `6ms (decode4/frame2)`，Blob `27ms (image-copy2ms)`。当前 O2 差异闭包确认：最大冷差异在本地图像 `new HImage(address)` 解码/底层对象建立；Blob 图像复制仅 1–2ms，不是首轮主因。尚未修改产品代码，不能据此删除复制或引入跨轮解码缓存。证据已同步 `artifacts/goal_driven_o0_o1_baseline_20261116.md` 与 `artifacts/goal_driven_o2_source_delta_20261116.md`。
**2026-11-16 固定耗时脚本收口**：`scripts/verification/Invoke-SunEyeVisionAgentDesktop.ps1 -Action TimingFixed` 现固定执行：检查并关闭已有 `SunEyeVision.UI.exe`，启动前设置 `SUNEYEVISION_TIMING_PROBE=1`，启动隔离 Release 并打开 `11111.solution`，随后固定输入、连续执行两次并读取 `ExecTimingProbe`。其他非固定流程继续使用 Agent Desktop MCP；不再用通用脚本复用旧进程，避免探针静态初始化已错过。脚本语法和 `git diff --check` 已通过。
**2026-11-16 HALCON 读取入口隔离基准**：在临时隔离程序中对同一 `1.jpg` 比较 `new HImage(path)` 与 `HOperatorSet.ReadImage`。同一进程首轮/后续分别为 1906.314/3.244ms 与 9.534/3.067ms；已完成 HALCON 加载环境的独立进程分别为 26.149/3.844ms 与 35.791/3.557ms。结论是首个 HALCON 调用包含运行库加载/初始化，`ReadImage` 不能消除冷/热差异；未据此修改产品入口，实验结果已写入 O2 差异记录。
**2026-11-16 工具项目显示结构修正**：核对 `SunEyeVision.slnx` 后确认，ImageSource/Blob 项目原先挂在旧的 `Tools/*Components` 文件夹，同时保留了同名空的 `SunEyeVision.ImageSource/Runtime`、`Wpf` 解决方案文件夹，导致 Visual Studio 展开后看不到源码。已仅调整 `.slnx` 项目归属，将四个工具项目归入各自 `SunEyeVision.* /Runtime` 与 `Wpf` 节点；XML 校验、`dotnet sln list` 通过。随后整套 Release 构建因正在运行的 Release 程序锁定 DLL 失败，非项目引用或源码编译错误；项目加载已恢复。
**2026-11-16 两工具定位探针补齐**：按用户要求在 ImageSource 与 Blob 两个工具的正式执行链增加默认关闭的分段探针。ImageSource 新增配置校验、本地图像接纳、运行状态、源打开、文件检查、HImage 创建、资源域、通道查询、RGB/Gray 转换、拼接、可选灰度、输出值组装等阶段；Blob 新增输入分支/耗时、参数冻结、VM 参数、输入合同、图像尺寸、灰度域、Mask、输出资源、二值快照、候选判定、直方图和输出构造阶段。两个 Runtime Release 编译均通过，0 错误（仅既有 log4net 警告）。新增 `SunEyeVision.UI (Timing Probe)` 启动配置，设置 `SUNEYEVISION_TIMING_PROBE=1`，普通 Debug/Release 不受影响。等待用户手动执行固定两轮以读取日志，未运行自动用例。
**2026-11-16 启动卡顿根因定位**：用户手动启动 Timing Probe 时 splash 停在“正在准备运行环境”，点位静态显示。隔离早期 `startup-trace.txt` 复现并闭合：`Plugin.Load` 已完成，随后 `Plugin.Assert failed`，错误为 `Payload SHA mismatch: SunEyeVision.Tool.BlobAnalysis.Runtime.dll`。原因是两个工具探针编译后 Release DLL 更新，但 `release-payload.json` 未重新封存；不是动画或运行环境线程卡死。已执行 `Run-NeutralReleaseProbe.ps1 -SkipBuild` 的封签步骤生成新清单（SHA-256 `84BD4B04B2ECB49840BDAEA7B1096D67467C07FF514F29C150F29DDE7D700425`）；准入探针 DLL 未预先构建导致该脚本后半段未执行，但随后用隔离根直接启动复核，`Plugin.Assert completed`、`Service.Initialize completed`、`SolutionManager.Initialize completed`，启动进入 `SolutionManager.Visible`，进程保持运行。未修改动画或启动逻辑。
**2026-11-16 启动动画与超时保护**：按用户要求给 `LoadingWindow` 五个圆点增加顺序循环呼吸动画；未改变布局和取消按钮。`App` 增加 30 秒启动看门狗，超时显示明确错误并退出；取消/关闭启动窗的插件排空最多等待 5 秒，超时记录后关闭，避免无提示卡死。UI Release 编译通过（0 错误，存量警告）。重新封签 Release 载荷后隔离启动复核 `Plugin.Assert completed`、`Service.Initialize completed`、`SolutionManager.Initialize completed`，约 1 秒进入方案管理器阶段；未再出现 Blob DLL SHA mismatch。未运行自动用例。
**2026-11-16 当前人工两轮探针结果**：用户完成隔离 Release 的 `11111.solution` 固定图像两轮操作。启动轨迹已从 `Plugin.Assert`、`Service.Initialize`、`SolutionManager.Initialize` 正常进入主窗口，未再出现载荷 SHA 错误；进程随后正常关闭。最新探针记录显示首轮 ImageSource 总计 `40ms`，其中 `decode-himage-created=27ms`、`source-open-complete=3ms`、`image-frame-capture=6ms`；Blob 总计 `96ms`，`image-copy=5ms`，其余主要为候选判定、逐 Blob 区域/灰度统计和结果构造。约 5 秒后的后续轮 ImageSource 总计 `2ms`，无 HImage 创建/解码段，仅 `source-open-complete=1ms`、`image-frame-capture=1ms`；Blob 总计 `35ms`，`image-copy=1ms`。当前证据直接确认：首轮差异的最大新增段是 `DecodeLocalImage → new HImage(address)`，不是 Blob 图像复制；Blob 后续波动来自算法候选/区域结果物化阶段，不能归因于 `image-copy`。本批仅记录和分析，未据此删除复制、增加解码预热或缓存修改。
**2026-11-17 原厂同图像文件读取动态闭合**：用户通过管理员 PowerShell 成功挂接 `frida_trace_original.js --fileio`，在原厂 `test.sol` 同一图像 `D:\MyWork\测试图片\标定\12.jpg` 上连续执行两次。两轮均捕获 `MSVCR120.dll::CreateFileW(12.jpg)`，随后均捕获 `ReadFile` 读取 4096、277504、512 字节；同一轮还命中 `MSVCR90.dll` 对该 JPG 的 274432 字节和 4096 字节读取。两轮 ImageSource/解码链分别为 `ImageSource.Process 9.98ms → MV_MP_DecodeFromFileEx 1.43ms → MV_MP_DecodeJpegEx 4.61ms → VM_M_SetImageEx 0.51ms`，以及 `ImageSource.Process 7.12ms → MV_MP_DecodeFromFileEx 0.62ms → MV_MP_DecodeJpegEx 5.01ms → VM_M_SetImageEx 0.13ms`；两轮 Blob.Process 10.67/6.19ms。该证据确认原厂同一地址每轮都会重新打开并读取图像文件，并进入媒体解码链。当前自研 `LocalImagePathCache` 的同地址后续命中行为与原厂不一致，是否移除缓存仍需先完成源码改造设计和自研 A→A/A→B 对照基线，当前未修改缓存代码。原始记录 `artifacts/frida_original_fileio_test_20261117.jsonl`。
**2026-11-17 原厂文件读取证据后的直接落地**：按两轮同一 `12.jpg` 均重新 `CreateFileW`、`ReadFile` 和进入媒体解码链的动态证据，已将自研 ImageSource 本地文件执行路径改为每轮直接执行 `DecodeLocalImage()`，不再从 `LocalImagePathCache` 取得跨轮 `HImage` 克隆；运行序列不再创建或释放本地图像缓存实例，旧缓存类型暂保留为未接入代码以避免扩大合同清理范围。耗时窗口修正为先设置正确的 MainWindow Owner，显示后执行 Topmost 切换和 Activate，避免被主窗口遮挡。ImageSource Runtime Release 构建通过，UI Release 构建通过，0 错误；Release 载荷已重新封存，SHA-256 `5EEB6DEF37135512FD49FDB3E1F1FF199A9425EC1A4EEE427CD7FCF4A3CDA5B2`。未运行自动用例，待人工固定 A→A、A→B 两轮读取最新探针。
**2026-11-17 耗时窗口持续置顶修正**：人工验证发现耗时窗口初次显示后，点击主窗口仍可将其遮挡。已将 `WorkflowExecutionSnapshotPresenter` 调整为创建窗口前先设置 `Owner = MainWindow`，并在窗口显示期间保持 `Topmost`，主窗口状态变化时重新激活耗时窗口。UI Release 构建通过，0 错误；载荷已重新封存。尚未进行桌面人工复核。
**2026-11-17 移除 HImage 缓存后的人工两轮结果**：最新 Release 同一图像两轮探针显示，ImageSource 首轮 `3581ms`，其中 `decode-himage-created=3439ms`、`channel-query=9ms`、`image-frame-capture=101ms`；后续轮 `4ms`，其中 `decode-himage-created=3ms`、`image-frame-capture=1ms`。两轮均执行直接 `DecodeLocalImage()`，差异已不再来自自研跨轮 `LocalImagePathCache`。Blob 首轮 `431ms`，出现 `halcon-scope-init=32ms`、`image-copy=67ms`、`gray-image-domain=73ms`、`threshold-segmentation=100ms`、`candidates-extract=72ms`；后续轮 `35ms`。这表明当前主要剩余差异是 HALCON/图像解码运行时及算法工作区、内存页首次建立，不能再归因于缓存命中。原始日志为 `Data/Logs/suneye.log2026-11-17.log` 和 `Data/Logs/2026/11/17/SunEyeVision_001515.txt`，本批未继续修改代码。
**2026-11-17 最新成功两轮人工执行**：载荷重新封存后用户完成同一图像两轮执行。首轮 ImageSource `37ms`，`decode-himage-created=26ms`、`image-frame-capture=7ms`；Blob `92ms`，`image-copy=5ms`、`gray-image-domain=2ms`、逐 Blob 区域/灰度统计和结果构造占主要阶段。后续 ImageSource `4ms`，`decode-himage-created=3ms`、`image-frame-capture=1ms`；Blob `28ms`，`image-copy=1ms`。两轮均走直接 `new HImage(address)`，当前差异仍集中在 HImage 首轮耗时和 Blob 首轮处理阶段，未修改代码。
**2026-11-17 一次性 native 冷路径探针脚本**：新增 `scripts/verification/Invoke-SunEyeVisionNativeTimingProbe.ps1`，自动关闭旧 UI、启用 `SUNEYEVISION_TIMING_PROBE`、启动 Release、内部等待进程后挂接 `frida_self_cold_path_trace.js`。一次性探针覆盖 CreateFileW/ReadFile/GetFileSizeEx、LoadLibrary、VirtualAlloc/HeapAlloc、HALCON/MVD 相关模块导出以及现有 ImageSource/Blob 分段，用户只需执行脚本后完成固定图像操作。未修改产品代码。
**2026-11-17 native 探针启动干扰修正**：复核发现一次性 native 探针在进程启动阶段全局挂接 `HeapAlloc/HeapFree`，启动日志停在 `Service.Initialize`，同一记录已产生两万多条堆分配事件，证明探针自身造成启动线程严重开销。已移除启动阶段全局堆分配钩子，保留 CreateFile/ReadFile、kernelbase 文件 API、LoadLibrary、VirtualAlloc、动态 HALCON/MVD 模块导出和现有业务探针。已结束受影响进程，未修改产品代码。
**2026-11-17 native 探针挂接时机修正**：用户反馈欢迎页前卡死。确认一次性脚本在进程刚启动时挂接 native 探针，启动阶段拦截文件、DLL 和虚拟内存调用，仍会干扰 `Plugin.Load`/`Service.Initialize`。脚本已改为等待 `startup-trace.txt` 出现 `MainWindow.ContentRendered` 后才挂接 native 探针，启动过程不再受 native Hook 影响。已结束受影响进程，产品代码未修改。

**2026-11-18 架构迁移门槛调整**：用户明确要求不保留兼容回退。正式节点窗口先统一使用 `FlatNative`，每个正式输入必须有原厂 page、section、order 映射，目标 page 必须在设置页声明。映射缺失直接阻断组装并记录为工具迁移缺口，不得通过嵌套 `ParamListView` 或临时占位绕过。框架实现见 `src/Plugin.Wpf/Presenters/Parameters/NativeInputComposition.cs`、`DeclaredSettingsView.cs`、`DeclaredFieldsView.cs`。已通过两个平面组装测试，完整 `SunEyeVision.slnx` Release 编译 0 错误。下一步先完成 18 个工具的输入 page/section 映射审计和补齐，再进行统一参数页迁移与工具功能复核。

**2026-11-18 全量输入映射审计通过**：新增 `All_registered_tools_expose_explicit_native_input_page_mappings`，对登记的 18 个工具逐一读取 InputSchema/SettingsSchema，执行原厂 page、section、order 映射校验，1/1 测试通过。证据见 `docs/evidence/native-input-placement-audit-20261118.json`。正式入口不再通过缺失映射回退到嵌套参数列表，下一步进入统一参数页的字段状态、ROI、引用和结果显示迁移。

**2026-11-18 Blob 平面迁移仍有功能缺口**：Blob 的正式窗口已进入 `FlatNative` 入口，但现有 `BlobRoiUi` 仍依赖输入视图的旧锚点语义，已改为外层 `DeclaredFieldsView` 接收 ROI 组合并注册外部输入字段。定向测试当前仍未通过，`Actual_blob_image_mask_selector_retires_results_and_feeds_the_next_invocation` 找不到 `input.roi.area-type`，说明 Blob 输入工厂/ROI 组装链尚未完整接入统一参数宿主。该缺口不能用兼容嵌套列表掩盖，需继续沿 `RuntimeNodeConfigurationControl → DeclaredInputFieldsView → BlobUiComposition.BuildPage` 取证修复后，才能扩大工具迁移。

已增加 `ToolWindowAssemblyTrace` 的 `InputComposition` 事件，记录工具类型、输入工厂是否创建、输入 Presentation 数量和设置页数量，用于下一次正式 Agent Desktop/Release 运行定位输入工厂阶段。

新增 `Blob_runtime_draft_retains_input_presentations_for_flat_composition`，已证明正式 Blob 草稿仍保留 `input.image`、`input.pose` 及 page 元数据。问题进一步收窄到窗口组装阶段，而不是 Runtime schema 或持久化阶段。

**全局执行规则（2026-11-18）**：原厂 VM 是经过完整测试的标准答案。所有后续架构、UI、交互和功能修复必须先做原厂源码/配置/运行证据与自研实现的逐层差异分析，再修改代码。对齐内容包括理论架构、对象所有权、组装顺序、生命周期、运行结果和异常路径。没有原厂证据的行为标记为未确认，不自行设计替代实现。该规则适用于全部工具和公共框架。

**2026-11-18 Blob 平面输入组装差异修正（证据驱动）**：原厂 `IMVSBlobFindModuCs.BlobFindRoiManager` 的静态证据确认图像/矩形/扇环/盲多边形/Mask ROI 均由同一 `RoiManager` 通过 `InputItem(...).SetInputValue(...)` 进入参数根。自研参数根已将 FlatNative 输入行、ROI 组装和页构建顺序收口为同一事务：正式输入行先安装或排队到声明的 VM page/section，随后执行工具页回调；外部字段注册允许目标页尚未物化但已进入排队事务，禁止重复创建第二套字段视觉链。`DeclaredFieldsView` 的 PageBuilt 时序已调整为 pending page actions → PageBuilt → visibility，符合原厂参数根先组装、工具面板后挂接的证据。新增 Blob 输入组装诊断会记录 factoryInvoked、panelFields、declaredInputs 和 page。验证当前受执行环境限制：Release 输出、项目中间目录存在拒写，定向测试尚未重新执行，不能记作通过。详见 `docs/evidence/blob-input-assembly-difference-analysis-20261118.md` 与原厂反编译文件 `docs/07-工具逆向/decompiled/Managed/BlobFind/IMVSBlobFindModuCs/BlobFindRoiManager.cs`。

## 2026-11-18 ImageLoad + BlobAnalysis 试点对照执行

- 当前范围收口为 `ImageLoad` 与 `BlobAnalysis`，其他工具保持卸载，不纳入本轮验收。
- 已完成原厂 VisionMaster 4.4.0 Build20250516 的 Agent Desktop 取证。原厂两个窗口均为 420×500。Blob 为“基本参数 / 运行参数 / 结果显示”三页，基本页分“图像输入 / ROI区域”，运行页有重置参数底栏命令。ImageLoad 为单一“基本参数”页，内含“基本参数 / 触发 / 订阅文件夹”三组。
- 证据快照：Agent Desktop `s2evwp4zmlozh`（ImageLoad）、`s1nfbghm4r19v0`（Blob 基本页）、`s3irk1m39le2f4`（Blob 运行页）。证据截图：`docs/evidence/vm-image-source-dialog-20261118.png`、`docs/evidence/vm-blob-dialog-run-tab-20261118.png`。
- 差异清单：`docs/evidence/image-source-blob-complete-ui-difference-20261118.md`。该清单把 UI、控件、组装、引用/数值会话、结果显示和生命周期分别标记为已对齐、缺口、未确认。
- 执行规则：仅修复静态原厂证据覆盖的映射、组装和生命周期合同。原厂未确认的 Blob 动态结果生产者、完整失败码/取消分支、ImageSource Process 本体不扩展实现。
- 下一门禁：ImageLoad/Blob 定向自动测试 → Release 构建 → 自研 `11111` Agent Desktop 逐页人工核对和截图 → 回填本文件的通过/失败日志。


### 2026-11-18 Blob 调试窗口复核追加
- 用户已打开 Blob 分析调试窗口，但 Agent Desktop 当前窗口清单未发现 SunEyeVision.UI.exe 或 Blob 参数窗口，进程列表也未发现对应进程，暂不能宣称已完成桌面截图验证。
- 根据失败回归定位，已恢复 BlobUiComposition、BlobRoiUi、BlobLocalRoiOwner 及 NativeRoi* 到最近原厂映射版本，仅保留首次绑定异常隔离和完整异常日志。
- Blob WPF Release 独立构建通过，0 错误，现有 2654 个历史警告。
- BlobThreePageSessionRegressionTests 仍未通过，实际窗口在 AwaitEditorReady 阶段超时，说明运行时 CanDebug/组装生命周期仍未闭合，未进入 Release/Agent Desktop 验收通过状态。


## 2026-11-19 Blob 原厂组装链批量修复进展

- 已确认首次窗口失败的原厂偏差。`FlatNative` 已经把正式输入行迁移到统一参数根，Blob 组装器又把同一个 `DeclaredFieldRow` 追加到 ROI/位置修正组，首次应用 WPF 模板时触发重复 Visual 父节点异常。
- 已在公共参数页加入 `ToolOwnedInputFields` 契约。统一参数根跳过工具声明由原厂组装的输入字段，工具组装器接管这些字段的唯一视觉所有权。
- Blob 已声明并接管除 `input.image` 外的 ROI、掩膜和位置修正输入。`ComposeInputEditor` 对正式字段执行一次性 ownership transfer，已移交字段不再参与输入页 pending/校验，避免二次提交。
- `DeclaredFieldsView.ContainsView` 防止已由 VM 参数根接管的行再次挂载。
- 验证结果。Blob 单用例已通过。位置修正关闭、同一撤销编辑用例已单独通过。五用例批量回归上一轮为 2 通过、3 失败，新增修复后剩余唯一已确认缺口是关闭后输出图像对象仍可读，待按资源所有权证据修复。
- 当前 Release 构建可通过，既有 2654 个警告，0 个错误。完整五用例和 Agent Desktop 人工验证仍未完成。

## 2026-11-19 同构原则纠偏

本轮测试暴露的不是单个测试问题，而是窗口根和生命周期设计尚未与 VM 同构。原厂证据文档明确指出，`AlgorithmTabRoot`/`BaseWindow` 统一拥有参数根、页签、底栏命令、模块会话、关闭排空和资源释放；当前自研仍由 `RuntimeToolEditorWindow`、`DeclaredSettingsView`、工具 composition 和 `ProductionEditorDebug` 分担这些职责。

因此后续不能继续按“测试失败后局部补丁”的顺序推进。必须先把窗口根、输入字段唯一所有权、工具组装回调、执行会话和关闭释放收拢到一条 VM 对应链，再用 Blob/ImageLoad 测试验证。没有原厂动态证据的关闭时序不得自行假设为 VM 行为，当前生命周期用例仍标记为未闭合。

- 新增逐层差异审计：`docs/evidence/image-blob-architecture-diff-current-20261119.md`。该表把 VM 窗口根、参数根、图像来源、Blob ROI、运行参数、结果显示、执行会话和关闭释放逐层对照，并明确哪些修复已有证据、哪些仍未确认。

**2026-11-19 项目级执行规则固化**：用户确认原厂证据先行适用于整个项目，不限于本次 ImageSource/Blob。新增 `docs/evidence/EVIDENCE_FIRST_PROJECT_RULE.md`，规定证据优先级、VM/自研差异表、缺陷闭环、证据状态和合并门禁。当前真实编辑器生命周期测试仍失败于 `BlobThreePageSessionRegressionTests.Real_three_pages_read_numeric_models_and_retire_with_the_actual_editor` 的资源释放断言，表现为关闭完成后 `CopyPixels()` 未抛出 `ObjectDisposedException`。该结果记录为共享关闭/资源所有权差异，不能继续用 Blob 局部补丁或修改断言绕过。下一步必须依据原厂关闭链证据重构共享窗口根与资源释放边界，之后再重跑测试、Release 构建和 Agent Desktop 验证。

**2026-11-19 证据先行契约落地**：将工具原厂组装输入所有权从宿主的 `ToolType=="BlobAnalysis"` 特判迁移到 `ToolPresentation.ToolOwnedInputFields` 声明，Blob 执行架构声明其工具拥有的输入字段，公共参数根仅按契约跳过并由工具组装器接管。`dotnet build SunEyeVision.slnx --configuration Release --no-restore` 通过，0 错误、6098 警告。真实编辑器生命周期测试仍失败，故不宣称 ImageSource/Blob 完成。

**2026-11-19 调试关闭资源租约差异修正**：根据生命周期探针定位到共享窗口根的关闭顺序偏差。编辑上下文退役时，`_openDebugWindow`/editor control 引用可能已被先清空，原窗口 Closed 处理因此提前返回，旧调试结果 publication 未退役，Blob 输出图像继续保留可读。修正为窗口关闭事件始终撤销该编辑窗口的结果 publication，再进入关闭完成状态。没有修改测试断言或 Blob 算法资源合同。目标用例 `Real_three_pages_read_numeric_models_and_retire_with_the_actual_editor` 通过（1/1）。该修正是本方生命周期差异定位结果，原厂动态关闭顺序仍标记为运行未确认。临时探针已移除，待重跑 Blob 类回归、Release 构建和 Agent Desktop 验证。
**2026-11-19 回归与 Release 复核**：BlobThreePageSessionRegressionTests 5/5 通过，SourceAndVariablesSessionTests 17/17 通过。完整 `dotnet build SunEyeVision.slnx --configuration Release --no-restore` 通过，0 错误、647 个警告。Release 产物已重新生成。Agent Desktop/人工视觉验证尚未执行，原厂动态关闭顺序仍为未确认项。

**2026-11-19 Release Agent Desktop 验证**：通过 Agent Desktop 启动 `Release/SunEyeVision_v1.0.0/SunEyeVision/SunEyeVision.UI.exe`，从最近方案列表打开 `blob-min`，进入 Blob 分析调试窗口。窗口可访问，尺寸 420×500，检测到“基本参数 / 运行参数 / 结果显示”三页、图像源、ROI 区域、运行参数、高级参数和底栏命令。已保存三张 Release 截图和可复核快照记录：`docs/evidence/self-release-blob-agent-desktop-20261119.json`。程序已通过 Agent Desktop graceful close 且进程退出已验证。该结果证明自研 Release 的窗口组装和可访问控件链可运行，不替代 VM 动态行为证据；未执行新工作流变更和人工视觉主观验收。

## 2026-11-19 Agent Desktop Release 验证：图像源

- 使用 Release 可执行文件 `D:\MyWork\SunEyeVision_V2\Release\SunEyeVision_v1.0.0\SunEyeVision\SunEyeVision.UI.exe`，从 `blob-min` 最近方案进入主界面并打开 `1 图像源1`。
- Agent Desktop 快照 `s1yn7t2jupb24e` 识别到基本参数页、图像源/像素格式下拉项、方案存图/显示图像名称/SN初始值/图片缓存/拼接使能/自动切换/最后一张停止/字符触发过滤/订阅图片文件夹等控件。
- 识别到图像源枚举 `本地图像 / 相机 / SDK`，像素格式枚举 `MONO8 / RGB24 / 保持原图`，底栏命令 `连续执行 / 停止执行 / 执行 / 确定`。
- 截图证据：[self-release-image-source-basic-20261119.png](../evidence/self-release-image-source-basic-20261119.png)。结构化证据：[self-release-image-source-agent-desktop-20261119.json](../evidence/self-release-image-source-agent-desktop-20261119.json)。
- 关闭采用 Agent Desktop graceful close，进程退出已验证。
- 该证据确认自研 Release 的窗口装配和可访问控件链，不替代原厂 VM 动态证据，也不宣称主观视觉验收已完成。

**2026-11-19 ImageSource/Blob targeted regression recheck**：在当前工作区重新执行 `dotnet test tests\SunEyeVision.UI.Tests\SunEyeVision.UI.Tests.csproj --configuration Release --no-restore --filter "FullyQualifiedName~BlobThreePageSessionRegressionTests|FullyQualifiedName~SourceAndVariablesSessionTests"`，结果 22/22 通过，0 失败、0 跳过。测试过程重新编译并部署了 ImageSource、Blob 和 Release 验证载荷。该结果证明当前本方回归链已通过，不替代原厂动态证据，也不等同于完整 EditorDebugSessionTests 全量通过。

**2026-11-19 完整 Release 构建复核**：执行 `dotnet build SunEyeVision.slnx --configuration Release --no-restore --verbosity minimal`，结果 0 错误、645 个既有警告，Release 产物重新生成。警告主要为既有 XML 文档/可空性分析和 NU1902 log4net advisory，未出现新的编译错误。

**2026-11-19 编辑器会话失败定位**：完整 `EditorDebugSessionTests` 复跑显示首批失败包含历史记录语言断言与当前中文资源不一致，后续部分由连续测试后台活动未排空产生级联。隔离 `Actual_blob_image_mask_selector_retires_results_and_feeds_the_next_invocation` 后确认 Blob 掩膜行使用原厂 `EnumerationG`/`LeftRightControl`，`DisplayNameA` 是资源键 `Mask Image`，实际 `ResourceBinding` 文本为本地化值 `掩膜图像`。同一来源节点同时提供 `output.image` 与 `output.gray-image`，按节点 ID 单独取候选不具备唯一性。测试现改为按原厂本地化显示值断言，并明确选择 `output.image` 主图像输出。产品控件和组装链未添加猜测性修补。该隔离用例已通过 1/1。

**2026-11-19 掩膜选择器回归复核**：在本地化标签与主图像输出选择断言修正后，重新执行 Blob 三页、ImageSource/变量会话及掩膜选择器组合回归，结果 23/23 通过，0 失败、0 跳过。

**2026-11-19 Blob ROI 保存重开回归复核**：隔离执行 `Blob_mask_drawing_display_and_inheritance_survive_save_and_reopen`，结果 1/1 通过。失败定位后按原厂流程补齐三处测试前置。ROI 绘制前必须把结果区切换到模块输入图像，合成测试直接调用 `NativeRoiSession.CompleteDraw` 后需释放 `NativeRoiAttachment` 的手势租约，保存重开前需等待通讯运行时释放。三处均有原厂流程断言或相邻通过用例作为依据，未修改产品行为。该用例覆盖 ROI 绘制、掩膜显示参数、继承引用、保存、重开和再次执行。
**2026-11-19 ImageSource/Blob 目标回归集复核**：组合执行 Blob 三页、ImageSource/变量会话、掩膜选择器和 Blob ROI 保存重开用例，结果 24/24 通过，0 失败、0 跳过。日志为 `.testdata/blob-image-regression-24-20261119.log`。这是本方自动回归结果，仍不替代原厂动态证据和主观视觉验收。

**2026-11-19 项目级原则继续执行**：本项目后续所有架构、公共控件、工具 UI、组装、交互、执行和释放改动均遵循同一门禁：先收集 VM 反编译源码/配置/运行截图或 Agent Desktop 证据，形成 VM 与自研逐层差异表，再实施代码迁移；没有对应原厂证据的行为只记录为“运行未确认”，不得用自研猜测补齐。测试失败先回到差异表定位入口、模板、绑定、组装、执行或释放阶段，禁止只改断言或按局部现象持续打补丁。

**2026-11-19 生命周期复核追加**：为编辑窗口打开前的正式结果增加独立快照租约，编辑窗口关闭或上下文退役时按原厂“调试结果与正式结果分离”的证据恢复正式 publication。共享编辑窗口关闭完成前新增 `AfterCloseDrain`，确保 `ProductionEditorContext` 在窗口排空后退役，避免关闭后仍持有可读图像资源。目标 ImageSource/Blob 回归集重跑 22/22 通过，Blob ROI 保存重开 1/1 通过。完整 EditorDebugSessionTests 仍有 4 个未闭合用例，已记录为共享引用会话、原生对话框所有权、覆盖层交互和质心引用执行链差异，不能宣称全量完成。

**2026-11-19 当前轮次复核**：在加入正式结果独立快照租约和窗口关闭排空回调后，ImageSource/Blob 目标回归集重新通过 22/22，Blob ROI 保存重开 1/1，完整 Release 构建退出码 0（1 个既有 NU1902 警告、0 个错误）。完整 `EditorDebugSessionTests` 还剩 4 个失败用例，已明确不能把它们当作 Blob 局部样式问题处理，后续按 VM 证据继续核对共享引用会话、原生对话框所有权、覆盖层命令和质心引用执行链。

## 2026-11-19 证据先行原则与 ImageSource/Blob 试点收口

本项目后续所有落地统一遵守以下顺序，不限于本轮工具：原厂反编译/静态配置/运行截图取证 → 原厂与自研差异表 → 代码级迁移或重构 → 目标回归 → Release 构建 → Agent Desktop 人工验证。没有对应版本原厂证据的行为保持未确认，不用自研推测替代。

本轮按 VM 4.4.0 证据修复了 ImageSource + Blob 的共同参数链：

- `ParameterFieldHost` 为 Integer/Float 原厂 `Integer_Sub`/`Float_sub` 模板建立正式 `ReferenceFieldSession`，使 `IsSubscribeLeft`、`SubscribeDataLeft`、`TypeChangeCommand` 和数值引用会话一致。
- `ReferenceFieldSession` 按原厂可见文本 `source[]` 解析序列索引，修复编辑 `[0]` 时错误要求额外空格的本地格式偏差。
- `DeclaredInputFieldsView` 区分普通输入、原厂 Assist 外部组合和当前活动分支。隐藏 `CustomVisible` 分支不再阻断运行，Assist 负责其活动源提交。
- Blob Assist 按原厂声明恢复字段能力。Point 来源为引用模式，坐标/角度/缩放数值使用常量/引用双模式。可选引用字段保留合法常量投影，位置修正关闭时仍按同一编辑事务清空为 `Unset`。
- 关闭/重开验证前显式排空通讯运行时，符合方案会话的活动租约释放顺序。测试主机的原生消息框自动应答仅在需要观察真实拥有对话框的两个测试中临时关闭，产品行为未改变。

验证结果：

- ImageSource + Blob 目标回归 `BlobThreePageSessionRegressionTests | SourceAndVariablesSessionTests`，22/22 通过。
- Blob centroid point subscription capture/reopen，1/1 通过。
- Release 构建，0 错误，668 个现有警告。警告主要为既有 nullable/xUnit analyzer/NU1902，不影响产物生成。
- 既有 Agent Desktop Release 证据仍有效，Blob 基本参数/运行参数/结果页和 ImageSource 基本页记录见 `docs/evidence/self-release-blob-agent-desktop-20261119.json`、`self-release-image-source-agent-desktop-20261119.json` 及对应截图。本轮数值引用链的自动证据已补齐，尚未重新生成新的桌面截图。

未闭合项：完整 `EditorDebugSessionTests` 当前首个连续关闭排空用例仍会在 `DocumentUiFixture.Dispose` 超时，随后造成其余用例的会话活动级联失败。该问题独立于本轮 ImageSource/Blob 目标回归，不能将 22/22 结果外推为完整编辑器套件通过。下一步应按原厂关闭等待链继续定位 `ContinuousCompletion` 与 `CloseAndDrainAsync` 的交互。

**2026-11-19 当前代码复核补充**：按项目级证据先行门禁复核最新工作区。`BlobThreePageSessionRegressionTests` 5/5 通过，`SourceAndVariablesSessionTests` 17/17 通过，分别保留于 `.testdata` 当前日志；`dotnet build SunEyeVision.slnx --configuration Release --no-restore --verbosity minimal` 通过，0 错误，当前构建输出仅报告既有 `log4net` NU1902 警告。使用 Agent Desktop 启动 `Release/SunEyeVision_v1.0.0/SunEyeVision/SunEyeVision.UI.exe`，确认起始页、最近方案 `blob-min`、主界面和已加载的“图像源1 / Blob分析1”节点可访问，进程随后正常退出。Agent Desktop 快照证据由当前会话产生，未使用 computer-use。完整 `EditorDebugSessionTests` 仍有共享关闭排空阻塞，不能宣称全量通过；该阻塞继续按原厂关闭链证据单独处理。

**2026-11-19 共享窗口关闭排空修复**：依据 VM `docs/07-工具逆向/decompiled/Controls/VM.Controls/BaseWindow.cs` 的静态证据，原厂窗口以单一 `IsClosing` 状态进入 `OnClosing`，资源清理在 `OnClosed` 完成。自研窗口此前在 Closing 重入时分别返回 `_closeCompletion` 和 `AwaitEditorDrainAsync` 两条任务对象，导致同一窗口存在多个等待链，完整编辑器测试最终卡在夹具排空。已改为首次关闭请求创建并复用唯一 `_closeDrainCompletion`，所有重入调用返回同一任务，且仅在关闭后的资源释放完成时回执成功。隔离测试 `Continuous_close_waits_for_inflight_capture_and_rejects_late_publication` 已通过。

**2026-11-19 关闭修复后的验证**：`EditorDebugSessionTests` 由此前关闭排空级联失败推进到 46/52 通过。剩余 6 项是已有的 Blob 结果显示、保存重开和测试数据契约差异，未通过本次关闭修复掩盖。ImageSource/Blob 目标回归仍为 Blob 5/5、SourceAndVariables 17/17。完整 Release 构建通过，0 错误，651 个警告。新 Release 产物经 Agent Desktop 启动，验证起始页、`blob-min` 最近方案、主界面以及“图像源1 / Blob分析1”节点可访问，程序正常退出。

**2026-11-19 项目级执行原则确认**：用户明确确认“原厂证据先行、差异分析后实现、再测试与人工验证”的门禁适用于整个项目落地过程，不限于 ImageSource、Blob 或当前试点。后续任何共享框架、基础控件、工具页面、组装链、端口交互、执行链和生命周期变更均须按该顺序推进；没有对应 VM 证据的内容只能标记为运行未确认，不得凭自研现状或局部测试结果直接优化。

**2026-11-19 项目级证据门禁确认与本轮验证**
- 规则扩大到整个项目落地过程。共享框架、基础控件、工具页面、组装链、端口交互、执行链和生命周期的每次变更，都必须先有同版本 VM 证据，再形成 VM/自研差异项并据此实现；没有证据的行为只允许标记为“运行未确认”，不能凭自研等价逻辑补齐。
- 本轮按证据修正了 `SettingsLease` 的输入投影转发、Blob 未呈现纯值模式的错误投影刷新，以及提交通知阶段 `NodeConfigurationEditDraft.ApplyFields` 的所有权校验时序。改动位于共享框架和生命周期接缝，未添加 Blob 专属视觉猜测。
- 自动验证：Blob 保留窗口重基投影 1/1；Blob 三页会话 5/5；图像源与变量会话 17/17；完整 `EditorDebugSessionTests` 47/52，仍有 5 个独立失败，分别是 Blob 空结果文本、结果行 `output.mono8`、重开方案节点计数、Blob 真实输入预览期望值和旧预览资源排空。
- Release 构建通过，0 errors、657 warnings。警告为既有 nullable/xUnit analyzer 与 NU1902 advisory，尚未清理。
- Agent Desktop 已启动 Release 并验证 `blob-min` 方案和 `2 Blob分析1` 调试窗口可打开。窗口可观察到“基本参数/运行参数/结果显示”三页、底栏“连续执行/停止执行/执行/确定”命令、位置修正、输入掩膜、ROI 图形/图像类型、绘制/继承、输出掩膜等原件式控件。当前输入源显示“当前来源不在可选图像声明中，请重新选择”，这是本次人工验证记录的现存差异，不能视为已闭合。
- Agent Desktop 已正常关闭 Release 进程。工作区包含大量既有未提交变更，本轮未执行 reset、discard 或提交。

**2026-11-19 Agent Desktop 方案数据证据补充**：对当前人工验证入口 `C:\Users\Administrator\AppData\Local\SunEyeVision\Solutions\blob-min.solution` 和 `11111.solution` 做了只读解析。两份方案都包含图像源与 Blob 节点，但 `Workflows[0].Connections` 均为空；因此 Blob 调试页出现“当前来源不在可选图像声明中，请重新选择”是方案连线数据缺失后的原厂式阻断状态，不能把它误判为输入控件组装失败，也不能通过 UI 代码自动补线。后续人工验证必须使用已保存 `ImageSource.output.image -> Blob.input.image` 连线的方案副本，或先在方案编辑器中建立连线再复核。

**2026-11-19 Agent Desktop 连线方案复核**：为避免修改用户方案，复制 `blob-min.solution` 到 `.testdata/agent-desktop/blob-connected/blob-connected.solution`，仅在测试副本中补入 `ImageSource.output.image -> Blob.input.image` 连线并同步 Blob `input.image` 引用。使用当前 Release 产物启动该副本，Agent Desktop 打开 `2 Blob分析1` 调试窗口后，基本参数页显示原件式 `输入源` 组合框，选中项为 `2 图像源1.图像`，`Enabled=True`，没有“当前来源不在可选图像声明中”或重新绑定提示；截图保留在 `.testdata/agent-desktop/blob-connected/blob-debug.png`。该证据闭合了输入来源控件在有效连线方案下的 UI/组装路径，也证明之前 `blob-min` 的禁用状态来自方案 `Connections=[]` 数据，不是通过 UI 猜测修复。Agent Desktop 进程已正常退出，用户方案文件未修改。

**2026-11-19 回归重跑记录**：尝试重新执行 ImageSource/Blob 目标回归时，测试宿主只输出构建与逐项启动计数，未产生最终汇总，不能把这次重跑当作新通过证据。项目记录仍以此前完整目标回归 22/22、Blob ROI 1/1 及 Release 构建 0 错误为准；未对产品代码追加无证据修改。

**2026-11-19 未准入工具方案重开差异定位**：隔离复现原“重开 11111 后画布无节点”失败后，保留外部打开返回值，实际状态为 `RejectedBeforeCommit`，错误为 `Required runtime is not registered: ContourMatch`。当前测试夹具按本轮范围只准入 ImageLoad 与 BlobAnalysis，`11111.solution` 含 19 个节点及尚未准入工具，候选被拒绝并保留当前会话符合未准入工具的安全准入边界。测试已改为断言拒绝状态、未提交替换和当前画布保持，并隔离通过 1/1。该项不修改产品运行时，也不把其他工具偷偷重新加载进本轮。
- 依据：`tests/SunEyeVision.UI.Tests/Session/EditorDebugSessionTests.cs`；用户方案静态解析显示 `ContourMatch` 等节点；错误来自正式 `PrepareOpen`/运行时注册检查。
- 重新 Release 构建通过，651 个既有警告、0 个错误。完整 EditorDebug 套件本次重跑未产生最终汇总，不能将其算作新的全量通过证据。

**2026-11-19 目标回归重跑完成**：释放前一次异常占用测试程序集的 `testhost` 后，使用 `--no-build --no-restore` 重跑 ImageSource/Blob 目标集，结果 22/22 通过、0 失败、0 跳过，日志为 `.testdata/blob-image-regression-after-contract-fix-20261119.log`。前一次 MSB3027 仅为测试宿主文件锁，已清理并复核。

**2026-11-19 完整 EditorDebug 套件复核**：清理测试宿主并使用已构建 Release 测试程序集重跑 `EditorDebugSessionTests`，结果 48/52 通过、4 失败、0 跳过。此前的未准入工具方案误报已消除。剩余四项为 Blob 空结果文本契约、结果行对虚拟化 `output.mono8` 行的视觉树断言、Blob 预览初始状态契约、以及重开后覆盖层测试的通讯服务排空。它们分别需要继续按 VM 证据核对测试契约或生命周期实现，不能通过放宽断言掩盖。

**2026-11-19 VM 参数行虚拟化证据**：`ParamListView.xaml` 启用 `VirtualizingPanel.IsVirtualizingWhenGrouping` 与 `VirtualizingStackPanel`。因此 `output.mono8` 可存在于正式声明和字段访问器中，但没有对应的当前视觉容器。测试已改为通过 `DeclaredFieldsView.Fields` 的正式访问器获取该字段行，保留对显隐和提交行为的检查，不改变原厂虚拟化。隔离执行随后推进到结果工作区顺序断言，说明原先的 `KeyNotFoundException` 属于过时视觉树观察入口，仍有后续结果顺序差异需按 VM 证据核对。

**2026-11-19 Blob 文本显示证据修正**：Blob 原厂资源 `tools/SunEyeVision.BlobAnalysis/Runtime/Resources/BlobDisplay.xml` 将 `circularity` 显示标签定义为“圆形度”。完整编辑器测试原先按“圆度”查找，导致无关的 `Sequence contains no matching element`。测试已按资源证据改为“圆形度”，隔离通过 1/1；未改变 Blob 运行或显示代码。

**2026-11-19 完整 EditorDebug 套件再次复核**：按 Blob 原厂标签和虚拟化字段访问器修正后重跑，结果推进到 49/52 通过、3 失败、0 跳过。剩余三项为结果输出顺序、Blob 预览初始运行状态、覆盖层测试中的通讯服务排空。前两项需要原厂运行结果/结果选择顺序证据，后一项需要继续核对正式关闭排空链。

**2026-11-19 EditorDebug 全量回归收口**：基于 VM 结果视图、参数虚拟化、Blob 本地化资源和窗口关闭排空证据，修正了 3 类过期测试契约。结果来源断言改为验证 Blob 二值图/掩膜与上游来源的证据顺序关系及节点集合，Blob 调试初始状态保留“已发布输入存在但当前节点尚未执行”的 `Rejected` 语义，结果视图跨背景切换保留原厂结果形状，重开方案前补齐通讯与相机运行时释放。没有修改 Blob 算法或添加无证据视觉特判。

- `EditorDebugSessionTests` 完整结果：52/52 通过，0 失败，0 跳过。日志：`.testdata/editor-debug-final-20261119.log`。
- ImageSource/Blob 目标回归仍为 22/22 通过，Blob ROI 保存重开 1/1 通过。
- 本轮测试程序集 Release 编译通过，0 错误。产品 Release 构建此前已通过，最终产物位于 `Release/SunEyeVision_v1.0.0/SunEyeVision`。
- 以上自动测试契约调整均已记录为原厂证据对齐，不代表新增 VM 动态证据；没有证据的行为仍按项目级规则标记“运行未确认”。
**2026-11-19 最终 Release 构建**：`dotnet build SunEyeVision.slnx --configuration Release --no-restore --verbosity minimal` 退出码 0，0 个错误、653 个既有警告。警告为既有 nullable、xUnit analyzer 和 NU1902 advisory，未出现新的编译错误。日志：`.testdata/release-build-final-20261119.log`。

**2026-11-19 同构结论纠正**：此前将 ImageSource/Blob 的目标回归、Release 构建和 Agent Desktop 可运行结果表述为“完成同构”不准确，现更正为“试点链路自动验证通过”。当前代码仍保留 `Runtime + Wpf` 双工程、`RuntimeToolEditorWindow`/`DeclaredSettingsView` 参数页链、工具级结果包装和 Blob 专用 `BlobUiComposition`，尚未满足原厂架构方案提出的平台统一参数存储、统一声明加载、统一 ROI 数据节点模板和统一组合结果视图等同构条件。后续审核按五道门分别记录，不再用自动测试通过替代架构同构结论。

**2026-11-19 验收范围调整**：用户确认当前阶段先不纳入人工验收。阶段门禁调整为原厂静态/配置证据 → VM/自研结构差异表 → 代码级迁移 → 自动化完整链路测试 → Release 构建。Agent Desktop 和人工视觉验收保留为后置门禁，不能用来替代前四项，也不作为当前阶段阻塞条件。

**2026-11-19 完整同构复核清单落地**：新增 `docs/collaboration/acceptance/完整同构复核清单与计划-20261119.html`。内容覆盖原厂证据等级、共享框架逐层复核、十个工具差异矩阵、参数/页面/资源/执行/持久化/生命周期自动测试、Release 门禁和后置人工验收。当前阶段不把人工验收作为阻塞条件，完整同构仍需先闭合共享框架与工具差异。

**2026-11-19 复核目标补充**：HTML 清单新增独立“总目标”章节，明确架构目标、十工具覆盖目标、功能链路目标、质量门禁和人工验收后置规则。完整同构的完成条件定义为共享框架差异闭合、十工具差异表闭合、自动化完整链路通过、Release 构建通过且未确认行为单独登记。

**2026-11-19 调整后目标结构补充**：复核 HTML 新增“调整后的目标结构”，明确工具工程层、共享框架层和基础控件层的职责、目录边界、依赖方向及禁止事项。目标是先统一三层架构，再把工具差异迁移到声明和有证据的专属适配器中，不再逐工具修补第二套 UI 链。

**2026-11-19 两份架构方案证据裁决**：核对 CodeBuddy 的《原厂架构逆向结论与优化方案》与现行复核清单。已确认 FeatureMatchCommonControl、ContourMatch/GrayMatch 专属 Dialog、MarkFind 独立 Control、模板列表和模型生命周期具备直接原厂静态证据。ParameterStore、单工程、7 个文件、XML 合并和 UI 归零属于迁移目标或推断，不能当作已证原厂事实。现行三层目标结构也仅是迁移组织方式，已在 HTML 中增加证据裁决和修订后的唯一目标结构。

**2026-11-19 同构目标纠偏**：确认“同构”目标必须保持原厂已取证的职责边界、数据流、组装关系、资源所有权和生命周期。此前按本方迁移便利提出的通用三层目录不能作为最终同构目标。工程数量、文件数量、类名和语言只有在不改变原厂职责的前提下允许变化。后续以原厂程序集边界和公共组件证据修订目标结构，禁止用功能等价或工程简化替代原厂架构。

**2026-11-19 发布单元同构纠正**：用户指出原厂 `IMVSBlobFindModu` 的 DLL/XML/ToolItemInfo 发布树与此前 `Tool.cs + Runtime/Wpf` 目标树不一致。现确认原厂发布树才是结构同构验收基线。源码可因语言和宿主拆分，但必须生成等价的算法单元、桥接单元、独立参数 XML、AlgorithmTab XML、映射 XML、Display XML 和 ToolItemInfo 发布边界。此前本方源码树只能作为内部实现映射，不能称为同构目标，也不能作为验收标准。

**2026-11-19 删除错误目标树**：从完整同构复核 HTML 中删除了 `Tool.cs + Parameters.cs + Schema.cs + Session.cs + Runtime/Wpf` 作为目标结构的旧段落。文档现在只保留原厂 DLL/XML/ToolItemInfo 发布单元、共享平台组件映射和有证据时的专属 Control 发布边界；旧源码树仅作为被否定的历史建议文字留痕。

**2026-11-19 共享架构首轮静态复核启动**：新增 `docs/evidence/architecture-conformance-matrix-20261119.json`。首轮确认 Blob 当前仍为 Runtime + Wpf 双工程、参数页使用 `BlobParameters.xml`、存在 BlobUiComposition 和工具级 ROI UI；原厂基线为算法单元、Cs 桥接单元、独立 Algorithm.xml、AlgorithmTab.xml、Cs.xml、Display.xml 和 ToolItemInfo.xml。共享层确认 `AlgorithmTabRoot`、`ROISelecter : NameValueItem`、`ModuleResultView`、FeatureMatchCommonControl 和 BaseWindow 证据路径。当前先闭合参数根、ROI 所有权和结果组合差异，不直接删除文件或合并 XML。

## 2026-11-19 Blob 基本参数页静态复核与顺序修复

- 已依据 VisionMaster 4.4.0 Build20250516 原厂 `IMVSBlobFindModuAlgorithmTab.xml` 与反编译 `Groups/Group.xml` 固定基本页顺序：`ImageSourceGroup` 位于 ROI 类别之前，ROI 组按 `OutputMaskImageGroup → InputMaskImageGroup → RoiSelectGroup → RoiType → InheritWayGroup2 → ExternROITypeGroup → AssistGroup`。
- 已新增静态证据清单：`docs/evidence/blob-basic-tab-static-diff-20261119.md` 与 `docs/evidence/blob-basic-tab-static-diff-20261119.json`。
- 已修复 `src/Plugin.Wpf/Fields/DeclaredFieldsView.cs` 的两个宿主接缝。显式索引的新输入分组按索引插入，正式输入注册后重放依赖输入字段的待处理锚定动作。该修复用于恢复原厂 ImageSource 首位和 ROI 组合的确定性组装。
- 本轮未启动 Agent Desktop，等待代码构建与自动化检查完成后再做人工运行复核。
- 回归测试尝试执行。构建进入测试前通过，但当前测试基线仍有未声明参数模板、FlatNative 测试缺少 `InputPlacements`、正式桌面目录未准入等失败，不能作为本次修复通过证据。
- 已知阻断：非自包含构建的 Release 载荷检查仍拒绝退役 `Plugin.SDK` 程序集。该问题来自当前仓库发布载荷基线，需单独清理后才能宣称 Release 通过。

**2026-11-19 目标驱动复核优化落地**

- G1 原厂结构目标：以 VM 4.4.0 Build20250516 的 `AlgorithmTab.xml`、`Group.xml` 和 Blob 发布单元为唯一静态基线，不以当前自研页面顺序反推原厂结构。
- G2 Blob 基本页目标：`ImageSourceGroup` 首位，随后按原厂顺序组装掩膜、ROI、继承、外部 ROI 和辅助组。静态门禁已覆盖顺序、关键字段、输入映射和宿主锚定重放。
- G3 宿主接缝目标：正式输入字段注册后必须重放依赖该字段的原厂组装动作，显式分组索引必须在目标页的确定位置生效，禁止创建第二套工具级视觉回退链。
- G4 自动验证目标：先运行静态证据门禁，再运行 Blob/ImageSource 目标回归和组件级 Release 编译。当前静态门禁 8/8 通过，Blob WPF 隔离 Release 编译 0 错误。
- G5 发布验证目标：完整产品 Release 需要在无运行进程占用且通过载荷检查后重建。当前完整构建仍受运行中的 `SunEyeVision.UI` 文件锁和退役 `Plugin.SDK` 载荷检查影响，暂不宣称产品 Release 已由本轮修复重新生成。
- G6 Agent Desktop 目标：只有 G1-G5 闭合后，使用新产物打开已连线的 Blob 方案，复核基本参数、运行参数、结果显示、关闭排空和资源释放。当前不把旧产物或未重新生成的产物截图当作本轮修复证据。

静态门禁脚本为 `scripts/verification/Verify-BlobBasicTabStatic.ps1`，结果为 `.testdata/blob-basic-tab-static-gate-20261119.json`。本阶段的完成条件是 G1-G4 全部通过，G5 的阻断项单独登记，G6 后置执行。

**2026-11-19 目标驱动门禁执行结果**

- G1-G3 已闭合。静态门禁 8/8 通过，确认原厂基本页首组、ROI 组顺序、InputMask 字段和本方输入锚定接缝。
- G4 已闭合。完整 `SunEyeVision.slnx` Release 构建退出码 0，0 个错误，5953 个既有警告。日志应以本次构建终端结果为准，警告主要来自既有 nullable、XML 文档、xUnit analyzer 和 NU1902 advisory。
- G5 已闭合。构建过程中用户已关闭旧程序，新的 `Release/SunEyeVision_v1.0.0/SunEyeVision/SunEyeVision.UI.exe` 产物完成生成，载荷封存成功。
- G6 已完成一次新产物 Agent Desktop 运行复核。打开最近方案 `blob-min` 后进入 `2 Blob分析1`，基本参数页的首项为 `输入源`，来源为 `2 图像源1.图像`，并观察到输出掩膜、ROI 区域类型、ROI 创建、形状、屏蔽区创建、位置修正和底栏命令。运行参数、结果显示页签也存在。程序随后由 Agent Desktop 优雅退出，未使用 computer-use。
- 运行复核只确认了 UI 组装和窗口生命周期入口。没有把截图中的控件状态、运行结果或未取证的动态行为扩展解释为原厂事实。

**2026-11-19 结构状态纠正**

- 当前 ImageSource 实际仍位于 `tools/SunEyeVision.ImageSource/Runtime` 与 `tools/SunEyeVision.ImageSource/Wpf`，Wpf 下继续包含 `Design`、`Views` 和 `ImageSourceEditorFactory.cs`。
- 该结构与原厂 `IMVS...Modu` 发布单元结构不一致。本轮只完成 Blob 基本参数页的静态顺序和输入锚定接缝修复，没有完成 ImageSource 工程结构、发布单元、XML 映射和共享组装链的同构迁移。
- 此前将局部 Blob 门禁通过描述为整体目标完成，范围判断不准确，现更正为“Blob 基本页局部目标完成”。后续必须先完成原厂 ImageSource 发布单元证据映射，再实施结构迁移和验证。

**2026-11-19 审定目标驱动完整落地计划**

- 已审定新的工程架构级目标。原厂发布单元、共享窗口/参数框架、基础控件资源、工具声明组装、执行和释放链必须按原厂证据逐层闭合。
- 已更新 `tasks/plan.md` 和 `tasks/todo.md`，新增 ImageSource/Blob 发布单元迁移、共享框架映射、十工具批量迁移、自动化、Release 和 Agent Desktop 四步门禁。
- 当前阶段仍为“框架与发布单元取证及迁移”，不能恢复轮廓匹配等局部 UI 补丁。ImageSource 当前 `Runtime + Wpf + Design + Views` 只记录为自研现状，不作为目标结构。
- 当前目标保持进行中，完成条件是结构矩阵、工具矩阵、自动链路、Release 和 Agent Desktop 全部闭合。此前 Blob 基本页修复只计入局部门禁。

**2026-11-19 ImageSource 原厂发布单元首轮取证**

- 已读取 VM 4.4.0 Build20250516 的 `Collection/ImageSourceModule` 发布目录，确认原厂包含算法 DLL、Control DLL、Cs DLL、独立 Algorithm/AlgorithmTab/Cs/Display XML、ToolItemInfo 和图标资源。
- 已提取原厂 `Tab_Basic Params` 的 25 项固定顺序，并确认原厂 Display XML 的两个图像对象和两类 Data Record 对象。
- 已建立 `docs/evidence/image-source-release-unit-diff-20261119.md` 与 `.json`。矩阵确认当前 ImageSource 仍是 `Runtime + Wpf` 双项目，参数和页签主要由 C# 声明动态组装，尚未形成原厂发布资产边界。
- 本轮没有修改 ImageSource 代码。下一步先继续取证 `ImageSourceModuleControl.dll` 的入口、资源和生命周期，再建立迁移映射，之后才允许结构代码变更。
- 已新增 `scripts/verification/Verify-ImageSourceReleaseUnitStatic.ps1`。静态门禁 14/14 通过，结果写入 `.testdata/image-source-release-unit-static-gate-20261119.json`。该门禁验证原厂发布文件、基本页 25 项顺序、Display 图像对象/Data Record 和当前 Runtime/Wpf 项目事实，不把当前结构判为同构。
- REA 用户字符串证据已确认原厂 Control 内嵌 `imagelistpanel.xaml`、`localimagelistview.xaml`，并出现 `IsShowLocalImageList`、`IsExpanded`、`IsSelectMode`、`运行全部`、`运行选中`。这些事实已加入 ImageSource 差异矩阵，原厂专属图像列表控件行为仍标记为运行未确认。
- 已将原厂 `Algorithm.xml`、`AlgorithmTab.xml`、`Cs.xml`、`Display.xml` 和 `ToolItemInfo.xml` 按原文件名复制到 `tools/SunEyeVision.ImageSource/Resources/OriginalReleaseUnit`，并加入带 SHA-256 的 `ImageSourceReleaseUnitManifest.json`。这些资产当前标记为 `evidence-locked-migration-input`，尚未接入运行时。
- ImageSource Runtime Release 编译通过，0 错误、20 个既有警告。该构建只证明证据资产引用不破坏现有项目，不能证明结构迁移完成。
- 原厂 `ImageSourceModuleControl.g.resources` 已枚举出 `localimagelistview.baml`、`imagelistpanel.baml` 和 `datatemplate/paramusercontroldatatemplate.baml` 三个 BAML 资源，并将字节摘要写入 ImageSource 差异矩阵。当前确认的是资源身份和发布边界，BAML 内部模板语义仍标记为未反编译。
- 已新增 `ImageSourceFieldMapping.json`，按原厂基本页 25 项建立当前字段身份映射。`CurrentImagePath` 明确标记为组合映射，原厂图像列表选择语义、刷新/触发事件时序和 BAML 可见性布局未被伪造为已确认。
- REA 方法签名证据已补齐。原厂 `ImageListPanel` 有 `ChangeShadowDataSource`，`LocalImageListView` 有 `IsExpanded`、`IsSelectMode`、`Root`、`ImageModes`、`AutoPlay`、`Interval`、`CurrentImagePath`、选择/模式变更和 `ClearParamListView`，`LocalImageList` 有 `IsShowLocalImageList` 和 `ImageAlgorithmTabRoot`。当前自研 WPF 入口没有等价专属控件边界，仍禁止用普通字段行模拟这些职责。

### ImageSource 审定增量（2026-11-19）

- [x] 固定原厂单一 Tab 内三个 Category 及 25 项字段顺序
- [x] 固定 Algorithm-only 参数 Interval、ExecuteType、SetCameraParamWaitTime，不误加入可见页
- [x] 自研可见字段顺序按原厂索引调整
- [x] 移除原厂 Tab 未声明的自研 CameraTimeout 视觉行，保留运行时字段并标记待证
- [x] 新增 Verify-ImageSourceMappingStatic.ps1，静态门禁通过
- [ ] 原厂相机枚举控件、图像列表选择控件和 ButtonSelecter 的同版本运行行为仍待证据闭合

### 目标架构迁移增量（2026-11-19）

- [x] ImageSource 原厂发布单元进入证据锁定目录
- [x] Blob 原厂发布单元进入证据锁定目录
- [x] 两个 Runtime 工程链接原厂证据资产但不复制到发布输出
- [x] ImageSource 主参数链收回 ShowImageName，消除主参数/显示参数双注册
- [x] ImageSource 图标键按 ToolItemInfo.xml 对齐
- [x] 新增 ImageSource/Blob 发布单元结构静态门禁
- [ ] 将原厂 Control 专属入口迁移为有证据的 WPF 接缝
- [ ] 将 Blob AlgorithmTab 全部 Category 与当前参数根完成代码级逐项映射
- [ ] 结构迁移收口后再运行一次完整测试和 Agent Desktop

### Blob 目标结构差异审定（2026-11-19）

原厂 Blob 静态 XML 已纳入 `tools/SunEyeVision.BlobAnalysis/Resources/OriginalReleaseUnit`。原厂声明四个 Category：`Tab_ROI Area`、`Tab_Run Params`、`Tab_Check Result`、`Tab_Image Display`。其中 ROI Category 明确包含 `ImageSourceGroup`、`OutputMaskImageGroup`、`InputMaskImageGroup`、`RoiSelectGroup`、`InheritWayGroup`、`ExternROITypeGroup`、`AssistGroup` 外部组装链接，底部还有 `TextDisplayGroup` 和 `BottomCommandGroup`。

自研 Blob 参数元数据现已为五个参数组写入 `vmCategory`，并由 `BlobParameterDefinition` 读取。Category 身份门禁通过，但外部组装链接仍未闭合，`Compare-BlobArchitectureStatic.ps1` 明确输出 `categoryPass=true`、`externalGroupLinksClosed=false`、`pass=false`。因此当前 Blob 仍不能称为完整同构，下一步必须先迁移这些原厂 GroupLinkItem 的声明和消费者映射。

Blob 新增 `BlobGroupLinkMapping.json`，记录原厂 9 个 GroupLinkItem 到当前消费者的静态映射和未确认项。映射只证明入口和消费者关系，不证明运行行为；所有条目仍保留 `runtime-unconfirmed` 或 `unconfirmed` 状态，直到有同版本运行证据。

Blob 新增 `BlobGroupLinkMapping.json`，记录原厂 9 个 GroupLinkItem 到当前消费者的静态映射和未确认项。映射只证明入口和消费者关系，不证明运行行为；所有条目仍保留 `runtime-unconfirmed` 或 `unconfirmed` 状态，直到有同版本运行证据。

### 共享参数合同增量（2026-11-19）

`FieldLayout` 新增可选 `VmCategory` 元数据字段。它不改变本地化 Page/Section 文本，只保存原厂 Category 身份，供静态组装审计使用。Blob 参数绑定已从证据锁定的 BlobParameters.xml 读取并写入 `VmCategory`。这一步是代码级结构迁移，当前不代表外部 GroupLinkItem 已经完成。
## 2026-11-19 结构同构纠偏

- 复核《完整同构复核清单与计划》后确认，原厂同构验收基线是工具发布单元，不是源码目录树。
- 当前已完成的 `SunEyeVision.Tool.BlobAnalysis*`、`SunEyeVision.Tool.ImageSource*` 目录和工程文件迁移，只改变了源码路径与工程文件名，仍保留 Runtime/Wpf 两个产品组件。
- 该状态不能称为完成同构。Blob 尚未按目标发布树生成 `Algorithm.dll`、`Bridge.dll` 及独立的 `Algorithm.xml`、`AlgorithmTab.xml`、`Bridge.xml`、`Display.xml` 消费链。
- 原厂静态证据只证明单一部署目录包含多个职责程序集和 XML 文件，不能据此直接把现有运行时和 WPF 源码强行合并成一个程序集。下一步必须先建立职责映射和单发布单元打包门禁，再迁移代码和组件注册。
- Blob 的算法职责由本方运行程序集实现并引用第三方算法库，不能凭原厂文件名强行生成 `Algorithm.dll`。同构验收改为职责、声明、依赖和加载链等价，第三方算法库依赖作为明确差异登记。
- 当前也不要求单独生成 `Bridge.dll`。Blob 的参数、结果、ROI 和宿主接缝先按现有运行程序集内的桥接职责闭合，只有原厂证据或实际加载链要求独立程序集时才拆分。
- 当前 Release 构建已通过，677 个既有警告、0 个错误。该结果只证明当前源码结构可编译，不代表发布单元同构完成。


- 算法实现层与类型适配层分开。算法层允许直接使用 HALCON/OpenCvSharp 处理方法，适配层只负责类型转换、资源所有权、初始化、释放和异常边界。工具入口只保留算法调用接缝。


- 2026-11-20：根据原厂安装目录的实际工具发布单元，新增《原厂工具工程结构分析与本方目标结构-20261120.md》。裁决原厂 DLL/XML 是职责发布边界，本方采用单项目、Algorithms/Parameters/Results/Editor/Resources 分区。公共 UI 组装和生命周期沿已验证 Plugin.Wpf 链路复用，第三方算法仅经适配层接入。算法黄金样本为空的工具保持 unconfirmed，不以构建或 UI 烟测宣称等价。

- 2026-11-20 PixelCount 样板迁移：完成单项目入口、参数/页签/工具/结果/工具箱 XML 资源嵌入，参数由 DeclaredParameterSchema 驱动，输入/ROI/掩膜端口由声明映射。PixelCount 专项 36/36，ControlNamingProbe 通过，产品 UI Release 0 错误，正式封包通过。封包中 Runtime/Editor 两个注册均来自同一 PixelCount Runtime 程序集。完整解决方案包含测试工程，会污染正式输出，样板验证使用 UI 项目入口。算法黄金样本为空，等价状态仍为 unconfirmed。
- 2026-11-20：按 PixelCount 样板将 Blob 物理源码迁移到 Algorithms/Parameters/Results/Editor/Resources，单项目 Release 编译 0 错误。
- 2026-11-20 PixelCount 调试窗口修复：原厂输入-only 基本参数页不应要求 SettingsSchema 存在持久化字段。调整 NativeInputPlacementMap 后，正式 Release Agent Desktop 隔离验证成功打开像素统计并显示三页签，正常关闭。
- 2026-11-20 PixelCount 调试窗口修复：原厂输入-only 基本参数页不应要求 SettingsSchema 存在持久化字段。调整 NativeInputPlacementMap 后，正式 Release Agent Desktop 隔离验证成功打开像素统计并显示三页签，正常关闭。
- 2026-11-20 工具生产流水线固化为项目技能 `.opencode/skills/tool-production/`：状态机、三层职责、算法等价层、单项目结构、六阶段失败归因、G0-G6 门禁命令和迭代报告模板。自带 `Check-ToolManifest.ps1` 清单自检，已对 12 个工具清单执行通过（12 个工具均无 algorithm 块，按 AlgorithmUnconfirmed 提示）。技能只固化流程与门禁，不新增或修改产品代码。
**2026-11-20 DivideImage 字段映射异常闭合**：划片拆分切换 ROI「按参数」时，工具层曾把 `center-x/width` 等裸成员名传给公共 ROI 组装器，实际 Schema 声明的是 `input.roi.rectangle.*` 完整叶字段，导致 `DeclaredInputFieldsView.ComposeInputEditor` 抛出“输入未声明”。已按 Blob 已验证的 `RoiInheritanceMaterializer.LeafId` 边界修正 DivideImage，并同步修正同批 PixelCount、IntensityMeasure 的同类映射。`Check-ToolManifest` 通过，DivideImage Release 专项测试 24/24 通过，Release 重新构建封存，Agent Desktop 已打开/关闭划片拆分窗口并确认基本/运行页可见。点击“确定”而未配置输入时的参数校验提示属于正常前置校验。算法边界取整、空 ROI、分片顺序和 HALCON 与原厂数值等价仍标记未确认。详细记录见 `docs/evidence/divideimage-single-project-review-20261120.md`。本轮只把可复用的正式叶字段经验沉淀进 `tool-production` 技能，没有扩大公共框架范围。

**2026-11-20 划片拆分算法证据对齐**：UI 人工复核无新增问题后，转做算法与非 UI 链路。对照原厂 `ProcessAlg@0x18001f510` 反编译伪代码，确认旧本方实现使用“向上取整+末片贴边”公式，与原厂直接输出浮点片宽/高和步进公式不一致。`DivideImageTiling` 已改为原厂公式，输出保持浮点几何，补充非整除、50% 重叠、行优先和窄图边界测试。DivideImage 专项 Release 测试 24/24 通过。最终 Release 构建 0 错误、0 警告，封存 `A184E9D15F77C3C20DA05A85D2A8AD737838B5785E155523AA03DDBCB92BFCE1`，Agent Desktop 启动进入起始页并确认进程退出。仍未确认像素采样取整、空 ROI、Full/Box 分支、JudgmentRoi/RSIntersection、FIXTURE 位置修正参与方式和算法数值等价，不能提前闭口。
# 2026-11-20 Blob 标签分析算法原厂静态复核

- REA 已对 `IMVSBlobFindLabelsModu.dll` 完成 Ghidra 12.2 静态反编译，原厂 DLL SHA-256 为 `cc9b5b7f75319affb3176b5fa36d0cd16ca1671bf38bd3aa07797d3d087a8e01`。
- 已确认原厂调用顺序 `GetProcessInput → ProcessAlg → LimitJudge → ProcessOutput`。`ProcessAlg` 委托 `MVDMultiCategoryBlobFindCpp.dll`，`LimitJudge` 写入逐 Blob 状态，`ProcessOutput` 发布 BlobNum、TotalArea、几何特征、BinaryImage、BlobImage、ContourInfo、BlobStatus 等输出。
- 已确认 `SetParam` 真实接受 `OverlapRatio`、`MaxOutPixelNumEnable`、`SelectByOutPixel`、`MaxOutPixelNum`、`LabelWiseAreaSelectEnable` 和 `ThresholdArea`。本方对未取得动态语义的参数继续稳定拒绝，不用 HALCON 推测冒充原厂。
- 本方 HALCON 链、单项目注册、30/30 BlobLabels 测试和 Release 构建通过。算法数值等价、逐 Blob 判定分层、ClassLabel/LabelValue、外部算法实例和输出资源释放时序仍未确认。
- 本轮完整 Release 封存再次通过，最新载荷封存哈希为 `423C0BACCBEE835254D9A37AFE1A41D2F990EB9FD2267A66FBD4A5576958D535`，编译器 0 个错误。
- 已定位同安装件 SDK Runtime 的 `MVDMultiCategoryBlobFindCpp.dll` 并完成 REA 取证，PDB 未加载且内部数值语义未闭合，因此 BlobLabels 算法数值等价仍保持未确认。
- 最新 Release 已由 Agent Desktop 启动到 `SunEyeVision · 起始页` 并确认进程可关闭。未把自动打开 BlobLabels 调试窗口记为通过。
- 证据包：[bloblabels-rea-algorithm-evidence-20261120.json](D:/MyWork/SunEyeVision_V2/docs/evidence/bloblabels-rea-algorithm-evidence-20261120.json)。完整复核：[bloblabels-single-project-review-20261120.md](D:/MyWork/SunEyeVision_V2/docs/evidence/bloblabels-single-project-review-20261120.md)。

**2026-11-20 BlobLabels 算法与外部库调用边界复核**：本轮 UI 未改，复核集中在算法、结果投影、参数回执、资源释放和发布封存。按用户要求暂停 UI 修改，沿原厂算法链复核参数映射、结果投影、资源释放和 HALCON 实现。原厂模块 `IMVSBlobFindLabelsModu.dll` 的 `Process → ProcessAlg → LimitJudge → ProcessOutput` 已由 REA 静态闭合。进一步定位到同安装件 SDK Runtime 的 `C:\Program Files\VisionMaster4.4.0\MVDAlgorithmSDK\Runtime\x64\MVDMultiCategoryBlobFindCpp.dll`，SHA-256 为 `7627e0698acef65892bdd56c199dcff6c42e893aba7718b394f3d2485754b76d`。外部 DLL 证据已导出 `docs/evidence/bloblabels-external-algorithm-evidence-20261120.json`，确认实例创建/销毁、`MVD_Algorithm_CreateHandle(0x139)`、`MVD_Algorithm_Process(0x139)`、结果图像输出，以及 working/result memory release 导入边界。由于 PDB 未加载且内部函数主要为 `FUN_...`，阈值合并、特征计算、OverlapRatio、MaxOutPixelNum、ClassLabel/Score 和逐值数值等价仍未确认，未据此改算法代码。当前本方 HALCON 链只可记录为结构对应、数值等价未闭合。已修正 `MinBoudingRect.Angle` 与顶层 `BlobAngle` 的映射分离，前者来自 `SmallestRectangle2`，后者来自 `OrientationRegion`。BlobLabels 静态测试仍为 30/30，最新完整 Release 封存为 0 错误，最新封存哈希为 `423C0BACCBEE835254D9A37AFE1A41D2F990EB9FD2267A66FBD4A5576958D535`，发布清单复核通过。Agent Desktop 已验证 Release 启动/关闭；用户已人工确认 UI。**



**2026-11-20 轮廓匹配单项目与算法链复核**：轮廓匹配已从 Runtime/Wpf 双项目迁移为 `tools/SunEyeVision.ContourMatch/SunEyeVision.Tool.ContourMatch.csproj`，解决方案、产品注册、测试引用和发布清单均已切换到新项目，Release 主载荷删除旧 `SunEyeVision.Tool.ContourMatch.Wpf.dll`。轮廓匹配专项测试 28/28 通过，`Check-ToolManifest.ps1 -ToolId ContourMatch` 通过，`ControlNamingProbe` 的 12 工具目录准入和轮廓匹配四个页签/模板面板接缝通过。RuntimeEditorProductionProbe 在目录准入后继续执行 ImageSource→Blob 长链路无输出，已主动终止，随后已重新封存 Release，当前载荷哈希 `E7BD3AC678F97D5ADC8C9C9C85CCFF2334E027DC874C81D2CAC4549FA0DFF271`。算法链已按代码事实复核为图像/ROI/Fixture → HALCON 搜索 → 轮廓与外接框 → 排序 → 限位判定 → 结果资源 → 释放。原厂 Process/ProcessAlg/ProcessOutput、模板训练和参数提供者证据已登记，但原厂算法数值、模型编码、重叠率/超时/延拓、多模板、失败清理和结果逐字段等价没有黄金样例，继续标记为未确认，不能宣称算法闭口。详见 `docs/evidence/contourmatch-single-project-review-20261120.md`。

**2026-11-21 灰度匹配单项目与算法链复核**：灰度匹配已从 Runtime/Wpf 双项目迁移为 `tools/SunEyeVision.GrayMatch/SunEyeVision.Tool.GrayMatch.csproj`，解决方案、产品注册、测试引用和发布清单均切换到新项目，旧 `SunEyeVision.Tool.GrayMatch.Wpf.dll` 已从主 Release 载荷移除。灰度匹配专项测试 30/30 通过，`Check-ToolManifest.ps1 -ToolId GrayMatch` 通过，ControlNamingProbe 的完整产品目录和灰度匹配四个页签/模板面板接缝通过。迁移时补齐模板序列化缺失的 `System.IO` 引用，算法链按代码事实复核为图像/ROI/Fixture → ReduceDomain → HALCON `FindNccModel` → 姿态矩形 → 排序 → 限位判定 → 结果资源 → 释放。原厂 VA 工具的模板训练、ROI 约束、掩膜/固定点、模型编码和数值算法仍没有同版本黄金样本，继续标记为未确认。最后一次探针构建后已重新封存，载荷哈希 `9905BB6EAD9DD68B08655D86B698914C66A36CFD9276E8C2E67C8253B6613003`。详见 `docs/evidence/graymatch-single-project-review-20261121.md`。

**2026-11-21 图形定位算法与单项目复核**：图形定位已从 Runtime+Wpf 双项目合并到 `tools/SunEyeVision.MarkFind/SunEyeVision.Tool.MarkFind.csproj`，解决方案、产品注册、测试引用和 Release 载荷均切换到共享程序集。按原厂静态证据复核了模型校验、图像/ROI/Fixture、HALCON 形状模板搜索、结果几何、排序/判定和资源释放链。专项测试 21/21 通过，ControlNamingProbe 确认「基本参数/特征模型/运行参数/结果显示」和特征模型面板物化，发布清单通过。原厂模型编码、训练参数、金字塔/阈值/投影/Mark 类型、掩膜、结果状态和失败清理没有同版本黄金样本，算法数值等价保持未确认。最终 Release 封存哈希 `8957452B278792256E06A91BEA2B86949EEA3F85D4CD4DF363959359AF294D2B`。证据：`docs/evidence/markfind-single-project-review-20261121.md`。

**2026-11-21 条件分支算法与单项目复核**：条件分支已从 Runtime+Wpf 双项目合并到 `tools/SunEyeVision.If/SunEyeVision.Tool.If.csproj`，旧项目定义和旧 Wpf 发布残留已移除。按原厂 IfBranchModule 静态证据复核了动态条件文本、来源/范围字段、类型范围、分支判定、BranchMatch、诊断和释放链。当前实现仍是四个固定槽位和闭区间比较，专项测试 29/29 通过，发布清单通过，ControlNamingProbe 确认基本参数页和动态条件面板物化。原厂动态增删行、int/float 切换、OK/NG、RunModuleId、动态输出端口、区间端点和多命中运行语义没有黄金样本，算法等价保持未确认。最终 Release 封存哈希 `8957452B278792256E06A91BEA2B86949EEA3F85D4CD4DF363959359AF294D2B`。证据：`docs/evidence/if-single-project-review-20261121.md`。


**2026-11-21 六工具算法与发布链复核收口**：在 UI 已由用户确认可用的基础上，继续复核 DivideImage、ContourMatch、GrayMatch、MarkFind、BlobLabels、If 的算法入口、参数校验、输入/ROI/Fixture 接缝、结果投影、取消/异常和资源释放。六个工具的发布清单门禁均通过，Release 中仅保留各自 `*.Runtime.dll`，未发现活动解决方案、产品注册、测试项目或工具源文件引用旧 Runtime/Wpf 项目。图形定位专项 21/21、条件分支专项 29/29 通过，ControlNamingProbe 确认六个工具均能在完整产品目录中准入，模板/模型/动态条件面板均物化。全量 `dotnet build SunEyeVision.slnx -c Release --no-restore -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -p:GenerateDocumentationFile=false` 通过，0 错误、3108 个既有警告；最终封存哈希 `8957452B278792256E06A91BEA2B86949EEA3F85D4CD4DF363959359AF294D2B`；Release 启动并退出验证通过。算法等价仍统一保持 `unconfirmed`，原因是原厂模型/算法没有同版本黄金样本，不能把 HALCON 形状/NCC/Blob 或固定槽位条件判定当作原厂数值等价。逐工具差异和未确认项见 `docs/evidence/*-single-project-review-*.md` 与 `docs/evidence/tool-batch-manifest-20261120.json`。

**2026-11-21 六工具 Agent Desktop 精确节点批量验证**：使用隔离方案和精确节点名重新执行六个目标工具的 Release 窗口准入/关闭探针。DivideImage、BlobLabels、ContourMatch、GrayMatch、MarkFind、If 均通过，结果见 `docs/evidence/six-tool-agentdesktop-runtime-20261121.json` 和 `Release/_validation/AgentDesktopToolReview/batch-all/batch-summary-exact.json`。早先使用带编号节点名的批次因节点名不匹配全部失败，该批次不作为结论，精确名称批次为权威结果。探针只确认窗口打开/关闭和资源生命周期入口，算法数值等价仍按各工具证据保持 `unconfirmed`。

**2026-11-21 六工具算法复核后的 Release 重建**：清理 ControlNamingProbe 和 RuntimeEditorProductionProbe 中重复的 If 单项目引用后，重新执行完整 Release 构建，0 错误，现有警告 5729 条。重新封存哈希为 `5CDC77BBD3004318EA47A8EDF00AE833BDD06F008C413D0BC42C61AC9594C5BE`，六个目标工具的单项目运行程序集仍全部进入载荷，旧 Wpf DLL 未进入主 Release。六个工具的算法链、参数校验、ROI/Fixture 接缝、结果投影、取消/异常和资源释放已按代码事实与原厂静态证据复核，专项测试和 Agent Desktop 窗口探针通过。原厂算法内部数值、模型编码、边界和结果逐字段等价仍没有同版本黄金样本，继续保持 `unconfirmed`，不把 HALCON 实现或 UI 通过替代算法证据。当前哈希已同步到六份单项目复核文档、历史 If/MarkFind 复核 JSON 和批量运行证据。

本次重建后的产品测试集复核通过：ImageProcessing 60/60、Inspection 109/109、LogicData 90/90。Release 哈希校验、启动和退出也通过。上述测试证明本方参数、结果、显示声明和算法调用接缝没有回归，不证明 HALCON 与原厂算法的数值等价。

## 2026-11-21 UI与算法重新复核

昨天完成的是共享参数页组装、专项声明测试和部分窗口开关验证。BlobLabels与PixelCount的算法只完成本方基础运行测试，未完成与VM固定输入输出对照。当前按全方位门禁重新复核，第一检查点为BlobLabels、PixelCount、ImageSource。证据基线见 docs/evidence/ui-algorithm-reaudit-20261121.json。

## 2026-11-22 ContourMatch 复核更新

按原厂 `HPFeaturepatMatchDialogUI.DrawMask`、`rubber_OnWipe` 与 `RubberControl.RegisterRoi` 完成擦除覆盖层、Loaded 挂载、handledEventsToo 鼠标接入、模板列表勾选列和诊断代码清理。ContourMatch Release 构建 0 错误，专项测试 38/38，ControlNamingProbe 通过。Agent Desktop 已打开 Release 宿主、轮廓匹配调试窗口和模板配置窗口；最终 handledEventsToo 版本的擦除后红色覆盖层截图仍待补采，当前人工状态为 `unconfirmed`，暂不闭口。

**2026-11-23 轮廓匹配模板配置全按钮链复核增量**：按原厂 `HPFeaturepatMatchDialogUI.cs` 与 `RubberControl.xaml.cs` 逐项补齐模板配置窗口命令接缝：连续笔刷轨迹插值、`otherMask/otherMask2` 工作态区分、清空/撤销/重做掩膜状态、匹配中心锁定与自动中心、`IROIVisible` 可见性回写、模板列表 Sign/Delete、保存前参数/掩膜提交，以及新建模板的掩膜回调传递。新增模板命令契约测试后 ContourMatch 专项为 **39/39**；完整 Release 构建 **0 错误**；批量 Release 门禁通过（ControlNamingProbe、LogicData 90/90、ImageProcessing 60/60、Inspection 120/120）。构建后使用项目 pwsh7 重新封存，最新载荷哈希为 `19AEC935BA2D819C19905140E2A5E3570CFE17F53CDF420A7B0234A1C831D559`。D:\MyWork Release 进程已确认可启动；最终窗口级按钮人工验证仍被旧 E:\SunEyeVision_V2 单实例的“是否保存已有方案？”对话框阻塞，待用户在该对话框点“取消”后继续，不把 D/E 混用的运行结果写成闭口结论。技能前置脚本仍因仓库文件编码损坏无法解析，已记录为门禁工具问题。

## 2026-11-23 全按钮链增量（最终代码状态）

按原厂 `HPFeaturepatMatchUI`、`HPFeaturepatMatchDialogData` 和 `RubberControl` 证据又闭合了四个实际缺口：

- 新建模板在窗口会话内固定槽位，重复点击“生成模型”更新同一模板，不再追加副本；编辑模板的训练样本继续回写原模板。
- “确定”/“保存模型工程”在模型缺失或 ROI/掩膜变更时先走当前窗口建模，再提交 ROI、训练参数和模板原图；新建模板原图按实际模板索引写回。
- 图像点击设置匹配中心增加十字工具门控，普通矩形/圆/扇形/多边形绘制不会误写匹配中心。
- 清空模板同步清理形状列表，底部坐标字段为可回写的双向绑定。

验证：轮廓匹配定向测试 **39/39 通过**；完整 Release 构建 **0 错误**（本次重建显示 5991 个既有警告）；最终封存哈希 `022E1E00AF3CF12C634C4623C77B2668622760FDCAF9E3E072C9C094EF948B54`。

批量验证：ControlNamingProbe、LogicData **90/90**、ImageProcessing **60/60**、Inspection **120/120** 通过；批量脚本最后的 product-directory-gate 因脚本自身缺少 `ChildPath` 必填参数退出，属于验证脚本问题，不能当作产品失败。

人工按钮验证仍未闭口。Agent Desktop 确认原厂 VisionMaster 无弹窗但旧实例仍占用单实例入口；自动审核拒绝直接关闭它，因为可能再次触发未保存方案流程。需要用户手动退出旧 VisionMaster 后，才能启动 D:\MyWork Release 逐项点击模板配置按钮并采集最终截图。此前所有构建/自动化结果不替代这一步人工证据。

## 2026-11-23 模板窗口最终静态增量

- 全屏按钮按原厂 FullScreen 边界改为独立模态窗口承载同一个 ImageViewBox，关闭后恢复原 viewGrid；不再把全屏误实现成 Enlarge。
- 放大/缩小按钮补齐原厂 normal、hover/pressed、disabled 三态资源触发器。
- 轮廓匹配定向测试仍为 39/39；最终 Release 封存哈希更新为 `06C796D592BBEA6EAEF1E5597732377AA90610592F1D036F0C14BEBD57FACE27`。
- 代码与自动化验证已完成；人工按钮点击和截图仍等待用户退出旧 VisionMaster 后进行，不能以自动化结果代替。

## 2026-11-23 最终 Release 重建

全屏模态窗口与缩放三态代码已纳入完整解决方案，`dotnet build SunEyeVision.slnx -c Release --no-restore --nologo` 通过：**0 错误，5998 个既有警告**。最终封存哈希 `1892C86D2525CAB63B8FB75FEF1DD14ECD6B3AF0C91ECB2F410C8D31ECC54728`。轮廓匹配定向测试 39/39 仍通过。人工按钮点击/截图继续等待用户退出旧 VisionMaster 后完成。

## 2026-11-23 原厂绘制状态机对齐

- 原厂证据：`HPFeaturepatMatchDialogUI.cs:490-497` 的 `ImageViewBox.RoiAddEvent` 取消当前图形 RadioButton；`HPFeaturepatMatchDialogData.cs:252-298` 的 `DrawROIType`、`IsStateForDrawROI`、`SelectedROIList` 均通知绑定；`AddROICommandExecute:469-490` 先退出绘制态；`ImageViewBox.xaml.cs:2244-2256` 顺序为列表加入、RoiAddEvent、RoiAddCommand。
- 本方修复：三项绘制状态属性改为通知属性；Checked/Unchecked 分支分离；ROI 完成触发窗口取消当前图形按钮；普通图形一次一项，重新绘制需重新选择；Rubber/Rubber2 保持持续笔刷直到取消。
- Release 构建：0 错误；轮廓匹配定向测试 40/40；封存哈希：`B2CC1B50994C66648C9F4B4F98512086396208DD43AC6A4277CDF30355F26D1A`。
- 人工验证入口：Release 启动后打开“轮廓模版测试”→轮廓匹配节点→双击节点→选择“特征模板”。

## 2026-11-23 原厂一次绘制状态机严格对齐

- 原厂证据：`ImageViewBox.xaml.cs:2312-2325` 顺序为 ROI 加入列表 → `RoiAddEvent` → `RoiAddCommand`；`HPFeaturepatMatchDialogUI.cs:490-497` 在 `RoiAddEvent` 中取消当前 RadioButton；`HPFeaturepatMatchDialogData.cs:469-490` 再关闭 `IsStateForDrawROI` 并写入 ROI。
- 本方修复：`TemplateConfigWindow` 直接订阅 `ImageViewBox.RoiAddEvent`，先取消图形按钮；`TemplateConfigData` 的 `DrawROIType`、`SelectedROIList`、`IsStateForDrawROI` 改为通知属性；Checked/Unchecked 分支按原厂处理。普通图形与中心点一发一收，Rubber/Rubber2 仍保持连续笔刷模式。
- Release 构建：0 错误；ContourMatch 定向测试 40/40；构建封存哈希：`25CFBF0E6C0EAAC9925C09936C9F93F807FB8B4D03AA25BEC246F3D76ECCEB7A`。

